"""Offline structural checks for one portrait Unity capture run. Python 3.9+, stdlib.
The program never writes. Success does not certify art quality or provenance.
"""
import sys
import math
import struct
import zlib
import json
import hashlib
from pathlib import Path

BASE = Path(__file__).resolve().parents[1]
ROOT = BASE.parent
errors, missing = [], []

def load(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def number(v):
    return type(v) in (int, float) and math.isfinite(v)

def check(ok, msg):
    if not ok:
        errors.append(msg)

def local(folder, name):
    if not isinstance(name, str) or not name.strip():
        missing.append('Dosya adı eksik')
        return None
    file = (folder/name).resolve()
    if Path(name).is_absolute() or folder not in file.parents:
        errors.append('Koşu dışı dosya')
        return None
    if not file.is_file() or file.stat().st_size == 0:
        missing.append('Dosya eksik veya boş: ' + name)
        return None
    return file

def png(folder, name, size, forbidden):
    p = local(folder, name)
    if p is None:
        return None
    if p.suffix.lower() != '.png' or p.stat().st_size > 64*1024**2:
        errors.append('PNG yolu veya 64 MB sınırı: '+str(name))
        return None
    b = p.read_bytes()
    try:
        if b[:8] != b'\x89PNG\r\n\x1a\n':
            raise ValueError()
        at, sections = 8, []
        while at < len(b):
            n,k = struct.unpack_from('>I4s',b,at)
            end = at+8+n
            if (end+4 > len(b) or zlib.crc32(b[at+4:end]) != struct.unpack_from('>I',b,end)[0]):
                raise ValueError()
            if not sections:
                if k != b'IHDR' or n!=13:
                    raise ValueError()
                check(list(struct.unpack_from('>II',b,at+8)) == size, 'Yanlış PNG ölçüsü: '+name)
            sections.append(k)
            at=end+4
            if k==b'IEND':
                break
        if not sections or sections[-1]!=b'IEND' or b'IDAT' not in sections or at!=len(b):
            raise ValueError()
    except (ValueError, struct.error):
        errors.append('Bozuk PNG: '+name)
        return None
    digest=hashlib.sha256(b).digest()
    check(digest not in forbidden, 'Hedef görsel ile aynı dosya: '+name)
    return digest

def targets(view, spec, expected, min_dp):
    boxes={}
    w,h=spec['px']
    left,top,right,bottom=spec['safeLTRB']
    unit=spec['scalePxPerDp']
    for t in view.get('targets',[]):
        key,rect=t.get('id'),t.get('xywhPx',[])
        if not isinstance(key,str) or not key or not isinstance(rect,list) or len(rect)!=4 or not all(map(number,rect)):
            missing.append('Hedef adı veya alanı eksik: '+str(key))
            continue
        check(key not in boxes, 'Yinelenen hedef: '+key)
        x,y,a,b=rect
        check(min(a,b)>=min_dp*unit,'Küçük hedef: '+key)
        check(x>=left and y>=top and x+a<=w-right and y+b<=h-bottom,'Güvenli alan dışında: '+key)
        for other,(u,v,c,d) in boxes.items():
            check(min(x+a,u+c)<=max(x,u) or min(y+b,v+d)<=max(y,v),'Çakışma: '+key+' / '+other)
        boxes[key]=rect
    for key in sorted(expected-set(boxes)):
        missing.append('Ölçülmemiş hedef: '+key)

def main(path):
    ui=load(BASE/'Veri/arayuz.json')
    motion=load(BASE/'Veri/hareket.json')
    info=load(path)
    folder=path.parent
    sid=info.get('screen')
    if sid not in {v['id'] for v in ui['screens']}:
        raise ValueError('Bilinmeyen ekran')
    if folder.parent != (ROOT/'GorselKanit'/sid).resolve() or ROOT not in folder.parents:
        raise ValueError('Proje içindeki GorselKanit/NN/koşu/kanit.json gerekli')
    check(info.get('run')==folder.name,'Koşu kimliği uyuşmuyor')
    for key in ('build','source'):
        if not isinstance(info.get(key),str) or not info[key].strip():
            missing.append('Boş alan: '+key)
    if info.get('scope') not in ('probe','runtime'):
        missing.append('Kapsam gerekli')
    local(folder,info.get('report'))
    fps=info.get('fps')
    if fps not in motion['sampleFps']:
        raise ValueError('fps 30 veya 60 olmalı')
    ref=next(v for v in ui['screens'] if v['id']==sid)
    avoid={hashlib.sha256((ROOT/ref['ref']).read_bytes()).digest()}
    required={'menu':{'ticket',*['nav'+str(n) for n in range(5)]},
              'choice':{'card0','card1','card2'},
              'combat':{'stick'} if sid=='07' else {'pause','stick'}}[ref['type']]
    views=info.get('views',[])
    if len(views)!=2:
        missing.append('İki test boyutu gerekli')
    for spec in ui['previewSizes']:
        label=spec['id']
        matches=[v for v in views if v.get('id')==label]
        if len(matches)!=1:
            missing.append('Tek görünüm gerekli: '+label)
            continue
        v=matches[0]
        initial=png(folder,v.get('image'),spec['px'],avoid)
        second=png(folder,v.get('stateImage'),spec['px'],avoid)
        if initial and second:
            check(initial!=second,'İki durum aynı dosya: '+label)
        targets(v,spec,required,ui['layout']['minTargetDp'])
    if sid!='06':
        return
    frames=info.get('frames',[])
    if [f.get('poseMs') for f in frames]!=motion['test']['poses']:
        missing.append('Yedi poz sırasıyla isteniyor')
    hashes=set()
    last=-1
    for f in frames:
        actual,goal=f.get('observedMs'),f.get('poseMs')
        if not number(actual) or not number(goal):
            missing.append('Poz zamanı gerekli')
        else:
            check(actual>=0 and actual>last,'Poz sırası')
            check(abs(actual-goal)<=1000/fps+.001,'Poz sapması '+str(goal))
            last=actual
        digest=png(folder,f.get('file'),ui['previewSizes'][0]['px'],avoid)
        if digest: hashes.add(digest)
    if len(hashes)<3:
        missing.append('Ayırt edilebilir pozlar gerekli')
    events=info.get('events',[])
    names=[e.get('name') for e in events]
    if names!=['primary','holdEnd','echo']:
        check(False,'Birincil temas, model bırakma ve yalnız bir yankı beklenir')
    elif all(number(e.get('ms')) for e in events):
        hit,end,echo=(e['ms'] for e in events)
        check(abs(hit-motion['hammer']['hit'])<=1,'Temas zamanı')
        check(abs(end-hit-motion['hammer']['holdOnHit'])<=1,'Modelin tutma süresi')
        check(abs(echo-hit-motion['twin']['offset'])<=1,'Yankı gecikmesi')
    else:
        missing.append('Olay zamanı eksik')
    if not number(info.get('echoPower')) or type(info.get('echoRecursive')) is not bool:
        missing.append('Yankı izi eksik')
    else:
        check(abs(info['echoPower']-motion['twin']['power'])<1e-6,'Yankı güç katsayısı')
        check(info['echoRecursive'] is False,'Yankı bir daha tetiklenmiş')

if __name__=='__main__':
    if len(sys.argv)!=2:
        sys.exit(2)
    try:
        main(Path(sys.argv[1]).resolve(strict=True))
    except (OSError,ValueError,TypeError,AttributeError,KeyError,OverflowError,RuntimeError) as exc:
        missing.append('Girdi okunamadı: '+str(exc))
    for error in errors:
        print('DÜZELT |',error)
    for problem in missing:
        print('EKSİK KANIT |',problem)
    if not (errors or missing):
        print('Ön kontrol uygun. Sanat, davranış, kaynak ve hareket denetimi ayrıca gereklidir.')
    sys.exit(1 if errors else 2 if missing else 0)
