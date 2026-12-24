using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Kor Halkası: dönen fenerlerin yörüngede bıraktığı sıcak amber alev izi noktası.</summary>
    public sealed class KorIziNoktasi
    {
        public SimVektor2 Konum;
        public float Kalan;
    }

    // Yükseltme Ağacı Adım 3: Ateş Yolu (A1..A3 + Ateş Çemberi), 2 Tepkime (Buhar Patlaması, Buz Kırığı)
    // ve 2 Yeni Birleşim (Şimşek Kulesi: EZ, Kor Halkası: FA).
    // Sayılar TasarimVerisi/kurallar.json "fire", "reactions" ve "fusions" ile aynıdır (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const float YanmaSuresi = 3.0f;
        public const float YanmaAraligi = 0.5f;
        public const int YanmaHasari = 6;
        public const int SicrayanKorAdedi = 2;
        public const float SicrayanKorYaricapi = 2.6f;
        public const int HarlamaYuku = 3;
        public const int HarlamaHasari = 28;
        public const float HarlamaYaricapi = 2.2f;
        public const float AtesCemberiPeriyodu = 3.2f;
        public const float AtesCemberiYaricapi = 3.1f;
        public const int AtesCemberiHasari = 18;

        public const float TepkimeBeklemeSuresi = 0.35f;
        public const int BuharHasari = 34;
        public const float BuharYaricapi = 2.6f;
        public const int BuzKirigiHasari = 24;
        public const float BuzKirigiYaricapi = 3.2f;
        public const int BuzKirigiAdedi = 3;

        public const int SimsekKuleSicramaAdedi = 2;
        public const float SimsekKuleSicramaYaricapi = 3.2f;
        public const int SimsekKuleSicramaHasari = 12;

        public const float KorIziAraligi = 0.22f;
        public const float KorIziSuresi = 1.6f;
        public const float KorIziYaricapi = 0.85f;
        public const int KorIziHasari = 8;
        public const float KorIziVurusBekleme = 0.5f;
        public const int KorIziTavan = 18;

        public List<KorIziNoktasi> KorIzleri { get; } = new List<KorIziNoktasi>(24);
        public bool SimsekKulesiAktif { get; private set; }
        public bool KorHalkasiAktif { get; private set; }

        private float _atesCemberiSoguma;
        private float _korIziSoguma;
        private readonly Dictionary<int, float> _korIziBekleme = new Dictionary<int, float>(24);
        private readonly List<int> _korIziSil = new List<int>(24);
        private readonly List<int> _korIziGuncelle = new List<int>(24);
        private readonly HashSet<int> _simsekGorulen = new HashSet<int>();

        private void AtesSifirla()
        {
            KorIzleri.Clear();
            SimsekKulesiAktif = false;
            KorHalkasiAktif = false;
            _atesCemberiSoguma = AtesCemberiPeriyodu;
            _korIziSoguma = 0f;
            _korIziBekleme.Clear();
            _korIziSil.Clear();
            _korIziGuncelle.Clear();
            _simsekGorulen.Clear();
        }

        private void AtesKartUygulandi()
        {
            if (AtesCemberiAktif)
                _atesCemberiSoguma = Math.Min(_atesCemberiSoguma, 0.25f);
        }

        /// <summary>Düşmanı yakar. Zaten soğuk işaretliyse Buhar Patlaması tepkimesini tetikler.</summary>
        private void YanmaUygula(DusmanVarligi d, List<DalgaOlayi> olaylar, bool harlamaSay = true, bool tepkimeKontrol = true)
        {
            if (d == null || !d.Hayatta || d.Gomulu) return;
            if (tepkimeKontrol && d.IsaretKalan > 0f && d.TepkimeBekleme <= 0f)
            {
                BuharPatlamasiTetikle(d, olaylar);
                return;
            }
            if (d.YanmaKalan <= 0f) d.YanmaSayac = YanmaAraligi;
            d.YanmaKalan = YanmaSuresi;
            if (!harlamaSay || !KartSecildiMi("A3")) return;
            d.YanmaYuku++;
            if (d.YanmaYuku < HarlamaYuku) return;
            d.YanmaYuku = 0;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.HarlamaPatladi, d.Id, d.Konum, d.Konum, HarlamaHasari, true));
            AlanHasari(d.Konum, HarlamaYaricapi, HarlamaHasari, null, olaylar);
        }

        /// <summary>Yanan + Soğuk tepkimesi: temiz beyaz-açık mavi buhar patlaması ve alan hasarı. Düşman saldırı uyarılarını bozmaz.</summary>
        private void BuharPatlamasiTetikle(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            if (d == null || d.TepkimeBekleme > 0f) return;
            d.YanmaKalan = 0f;
            d.YanmaYuku = 0;
            d.IsaretKalan = 0f;
            d.KiragiDarbe = 0;
            d.TepkimeBekleme = TepkimeBeklemeSuresi;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BuharPatlamasi, d.Id, d.Konum, d.Konum, BuharHasari, true));
            AlanHasari(d.Konum, BuharYaricapi, BuharHasari, null, olaylar);
        }

        /// <summary>Soğuk işaretli düşmana aktif skil isabet edince tetiklenir: yakındaki 3 düşmana buz kıymıkları saplanır.</summary>
        private void BuzKirigiTetikle(DusmanVarligi d, SimVektor2 merkez, List<DalgaOlayi> olaylar)
        {
            d.IsaretKalan = 0f;
            d.KiragiDarbe = 0;
            d.TepkimeBekleme = TepkimeBeklemeSuresi;

            var secilen = new List<DusmanVarligi>(BuzKirigiAdedi);
            for (int k = 0; k < BuzKirigiAdedi; k++)
            {
                DusmanVarligi enYakin = null;
                float enKisa = BuzKirigiYaricapi;
                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    DusmanVarligi aday = Dusmanlar[i];
                    if (!aday.Hayatta || aday.Gomulu || aday == d || secilen.Contains(aday)) continue;
                    float mesafe = SimVektor2.Mesafe(merkez, aday.Konum);
                    if (mesafe <= enKisa) { enKisa = mesafe; enYakin = aday; }
                }
                if (enYakin == null) break;
                secilen.Add(enYakin);
            }

            if (secilen.Count == 0)
            {
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BuzKirigi, d.Id, merkez, merkez, 0, true));
                return;
            }
            for (int i = 0; i < secilen.Count; i++)
            {
                DusmanVarligi hedef = secilen[i];
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BuzKirigi, hedef.Id, merkez, hedef.Konum, BuzKirigiHasari, i == 0));
                DusmanaHasarVer(hedef, BuzKirigiHasari, merkez, false, olaylar, 0f);
            }
        }

        /// <summary>Aktif skil darbesi: hasarı verir ve hedef soğuk işaretliyse Buz Kırığı tepkimesini tetikler.</summary>
        private void SkilVurusu(DusmanVarligi d, int hasar, SimVektor2 kaynak, bool kritik, List<DalgaOlayi> olaylar, float itme = 0f)
        {
            if (d == null || !d.Hayatta || d.Gomulu) return;
            bool buzKir = d.IsaretKalan > 0f && d.TepkimeBekleme <= 0f;
            SimVektor2 yer = d.Konum;
            DusmanaHasarVer(d, hasar, kaynak, kritik, olaylar, itme);
            if (buzKir) BuzKirigiTetikle(d, yer, olaylar);
        }

        /// <summary>Sıçrayan Kor (A2): yanarken ölen düşman ateşi yakındaki 2 komşusuna geçirir.</summary>
        private void YanmaSicrat(DusmanVarligi olen, List<DalgaOlayi> olaylar)
        {
            if (olen == null || olen.YanmaKalan <= 0f || !KartSecildiMi("A2")) return;
            var secilen = new List<DusmanVarligi>(SicrayanKorAdedi);
            for (int k = 0; k < SicrayanKorAdedi; k++)
            {
                DusmanVarligi enYakin = null;
                float enKisa = SicrayanKorYaricapi;
                bool yanmayanBulundu = false;
                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    DusmanVarligi aday = Dusmanlar[i];
                    if (!aday.Hayatta || aday.Gomulu || aday == olen || secilen.Contains(aday)) continue;
                    float mesafe = SimVektor2.Mesafe(olen.Konum, aday.Konum);
                    if (mesafe > SicrayanKorYaricapi) continue;
                    bool yanmiyor = aday.YanmaKalan <= 0f;
                    if (yanmayanBulundu && !yanmiyor) continue;
                    if ((yanmiyor && !yanmayanBulundu) || mesafe < enKisa)
                    {
                        yanmayanBulundu = yanmiyor;
                        enKisa = mesafe;
                        enYakin = aday;
                    }
                }
                if (enYakin == null) break;
                secilen.Add(enYakin);
            }
            for (int i = 0; i < secilen.Count; i++)
            {
                DusmanVarligi komsu = secilen[i];
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KorSicradi, komsu.Id, olen.Konum, komsu.Konum, YanmaHasari));
                YanmaUygula(komsu, olaylar);
            }
        }

        /// <summary>Şimşek Kulesi (EZ): Cep Kulesi isabetinden yakındaki düşmanlara mor şimşek arkı sıçrar.</summary>
        private void SimsekKulesiSicrat(DusmanVarligi ilkHedef, List<DalgaOlayi> olaylar)
        {
            if (ilkHedef == null) return;
            _simsekGorulen.Clear();
            _simsekGorulen.Add(ilkHedef.Id);
            SimVektor2 oncekiKonum = ilkHedef.Konum;

            for (int s = 0; s < SimsekKuleSicramaAdedi; s++)
            {
                DusmanVarligi hedef = null;
                float enKisa = SimsekKuleSicramaYaricapi;
                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    DusmanVarligi aday = Dusmanlar[i];
                    if (!aday.Hayatta || aday.Gomulu || _simsekGorulen.Contains(aday.Id)) continue;
                    float mesafe = SimVektor2.Mesafe(oncekiKonum, aday.Konum);
                    if (mesafe <= enKisa) { enKisa = mesafe; hedef = aday; }
                }
                if (hedef == null) break;
                _simsekGorulen.Add(hedef.Id);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.SimsekKulesiSicradi, hedef.Id, oncekiKonum, hedef.Konum, SimsekKuleSicramaHasari));
                SimVektor2 bas = oncekiKonum;
                oncekiKonum = hedef.Konum;
                DusmanaHasarVer(hedef, SimsekKuleSicramaHasari, bas, false, olaylar, 0f);
            }
        }

        private void AtesIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                if (d.TepkimeBekleme > 0f) d.TepkimeBekleme = Math.Max(0f, d.TepkimeBekleme - dt);
                if (d.YanmaKalan <= 0f) continue;

                d.YanmaKalan -= dt;
                d.YanmaSayac -= dt;
                if (d.YanmaSayac <= 0f && !d.Gomulu)
                {
                    d.YanmaSayac += YanmaAraligi;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YanmaHasari, d.Id, d.Konum, d.Konum, YanmaHasari));
                    DusmanaHasarVer(d, YanmaHasari, d.Konum, false, olaylar, 0f, true);
                }
                if (d.Hayatta && d.YanmaKalan <= 0f)
                {
                    d.YanmaKalan = 0f;
                    d.YanmaYuku = 0;
                }
            }

            if (AtesCemberiAktif && !Gizli)
            {
                _atesCemberiSoguma -= dt;
                if (_atesCemberiSoguma <= 0f)
                {
                    _atesCemberiSoguma = AtesCemberiPeriyodu;
                    int isabet = 0;
                    for (int i = 0; i < Dusmanlar.Count; i++)
                    {
                        DusmanVarligi d = Dusmanlar[i];
                        if (!d.Hayatta || d.Gomulu) continue;
                        if (SimVektor2.Mesafe(d.Konum, OyuncuKonum) - d.Yaricap > AtesCemberiYaricapi) continue;
                        isabet++;
                        DusmanaHasarVer(d, AtesCemberiHasari, OyuncuKonum, true, olaylar, 0f);
                        if (d.Hayatta) YanmaUygula(d, olaylar);
                    }
                    olaylar?.Add(new DalgaOlayi(
                        DalgaOlayTuru.AtesCemberiYayildi,
                        isabet,
                        OyuncuKonum,
                        OyuncuKonum,
                        (int)Math.Round(AtesCemberiYaricapi * 100f),
                        true));
                }
            }

            KorIziIlerlet(dt, olaylar);
        }

        private void KorIziIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = KorIzleri.Count - 1; i >= 0; i--)
            {
                KorIzleri[i].Kalan -= dt;
                if (KorIzleri[i].Kalan <= 0f) KorIzleri.RemoveAt(i);
            }

            if (_korIziBekleme.Count > 0)
            {
                _korIziSil.Clear();
                _korIziGuncelle.Clear();
                foreach (KeyValuePair<int, float> kv in _korIziBekleme)
                {
                    if (kv.Value - dt <= 0f) _korIziSil.Add(kv.Key);
                    else _korIziGuncelle.Add(kv.Key);
                }
                for (int i = 0; i < _korIziGuncelle.Count; i++) _korIziBekleme[_korIziGuncelle[i]] -= dt;
                for (int i = 0; i < _korIziSil.Count; i++) _korIziBekleme.Remove(_korIziSil[i]);
            }

            if (KorHalkasiAktif && DonenFenerAktif && !Gizli)
            {
                _korIziSoguma -= dt;
                if (_korIziSoguma <= 0f)
                {
                    _korIziSoguma = KorIziAraligi;
                    int adet = DonenFenerAdedi;
                    for (int f = 0; f < adet; f++)
                    {
                        KorIzleri.Add(new KorIziNoktasi { Konum = DonenFenerKonumu(f), Kalan = KorIziSuresi });
                        if (KorIzleri.Count > KorIziTavan) KorIzleri.RemoveAt(0);
                    }
                }
            }

            if (KorIzleri.Count == 0) return;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || _korIziBekleme.ContainsKey(d.Id)) continue;
                bool degdi = false;
                for (int k = 0; k < KorIzleri.Count; k++)
                {
                    if (SimVektor2.Mesafe(d.Konum, KorIzleri[k].Konum) <= KorIziYaricapi + d.Yaricap)
                    {
                        degdi = true;
                        break;
                    }
                }
                if (!degdi) continue;
                _korIziBekleme[d.Id] = KorIziVurusBekleme;
                DusmanaHasarVer(d, KorIziHasari, d.Konum, false, olaylar, 0f, true);
                if (d.Hayatta) YanmaUygula(d, olaylar);
            }
        }
    }
}
