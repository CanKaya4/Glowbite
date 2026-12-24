using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed partial class SavasVfxYoneticisi : MonoBehaviour
    {
        [SerializeField] private GameObject efektKatmani;
        [SerializeField] private LineRenderer igneIzi;
        [SerializeField] private LineRenderer petIzi;
        [SerializeField] private Material xpKristalMat;
        [Tooltip("Menü 18: kristalin zemindeki ışıltısı ve Mira'ya akarken bıraktığı iz.")]
        [SerializeField] private Material xpIsiltiMat;
        [SerializeField] private Material xpIzMat;
        [SerializeField] private TMP_FontAsset hasarFont;

        private static readonly Color HilalNane = new Color32(0x35, 0xE8, 0xAE, 0xFF);  // #35E8AE
        private static readonly Color NaneRenk = new Color32(0x67, 0xE5, 0xC8, 0xFF);   // #67E5C8
        private static readonly Color SafranRenk = new Color32(0xFC, 0xB8, 0x2D, 0xFF); // #FCB82D
        private static readonly Color BakirRenk = new Color32(0xE0, 0x78, 0x32, 0xFF);  // #E07832
        private static readonly Color KabukMurdum = new Color32(0x5B, 0x3A, 0x5E, 0xFF);
        private static readonly Color KabukKrem = new Color32(0xE8, 0xDC, 0xC4, 0xFF);

        private readonly Transform[] _mermiler = new Transform[8];
        private int _sonrakiMermi;
        private Material _mermiMat;
        private float _igneKalan;
        private float _petKalan;
        private readonly List<GameObject> _aktifEfektler = new List<GameObject>();
        private Material _unlitSaydamMat;
        private Material _kabukMurdumMat;
        private Material _kabukKremMat;
        private Material _elmasVarsayilanMat;
        private Mesh _elmasMesh;

        private void Awake()
        {
            if (petIzi != null) petIzi.enabled = false;
        }

        public void EfektKatmaniAyarla(bool acik)
        {
            if (efektKatmani != null)
            {
                efektKatmani.SetActive(acik);
            }
            if (!acik)
            {
                if (igneIzi != null) igneIzi.enabled = false;
                if (petIzi != null) petIzi.enabled = false;
            }
        }

        public void CekicYayiGoster(Vector3 merkez, Vector3 yon, float yaricap, float aci)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            yon.y = 0f;
            if (yon.sqrMagnitude < 0.0001f) yon = Vector3.forward;
            yon.Normalize();

            if (Savurma(merkez, yon, 0.5f, yaricap, aci, NaneRenk)) return;

            // Halka dış kenarı çekiç menzilidir: görülen yay vurulan alandır.
            VfxHalka yay = VfxHalka.Olustur("VFX_CekicYayi", EfektEbeveyni());
            yay.transform.position = ZeminYuksekligi.Oturt(merkez, 0.55f);
            yay.transform.rotation = Quaternion.LookRotation(yon);
            Color ic = NaneRenk; ic.a = 0f;
            Color dis = NaneRenk; dis.a = 0.55f;
            yay.Ciz(yaricap * 0.42f, yaricap, aci, ic, new Color(0.93f, 1f, 0.97f, 0.95f), dis);
            _aktifEfektler.RemoveAll(o => o == null);
            _aktifEfektler.Add(yay.gameObject);
            yay.Oynat(0.12f, 0.9f, 0.45f);
        }

        /// <summary>Yay Bıçağı: bakır yay; Hilal turunda nane ve bakır iki halka tam çember süpürür.</summary>
        public void YayBicagiGoster(Vector3 merkez, Vector3 yon, float yaricap, float aci, bool tamTur)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            if (!tamTur)
            {
                if (Savurma(merkez, yon, 0.44f, yaricap, aci, BakirRenk)) return;
                HalkaCiz("VFX_YayBicagi", merkez, yon, 0.48f, yaricap * 0.62f, yaricap, aci, BakirRenk, 0.16f, 0.5f);
                return;
            }
            if (Savurma(merkez, yon, 0.48f, yaricap, 360f, HilalNane))
            {
                Savurma(merkez, -yon, 0.44f, yaricap * 0.72f, 360f, BakirRenk);
                return;
            }
            HalkaCiz("VFX_HilalDis", merkez, yon, 0.52f, yaricap * 0.72f, yaricap, 360f, HilalNane, 0.34f, 0.55f);
            HalkaCiz("VFX_HilalIc", merkez, -yon, 0.5f, yaricap * 0.46f, yaricap * 0.7f, 360f, BakirRenk, 0.3f, 0.6f);
        }

        /// <summary>İkiz Darbe: ilk yayın izi ile karşıdan gelen yankı kısa an birlikte parlar.</summary>
        public void IkizDarbeBirlesmesi(Vector3 merkez, Vector3 yon, float yaricap, float aci)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            if (Savurma(merkez, yon, 0.52f, yaricap, aci, BakirRenk))
            {
                Savurma(merkez + yon * yaricap, -yon, 0.56f, yaricap, aci, SafranRenk);
                return;
            }
            HalkaCiz("VFX_IkizIz", merkez, yon, 0.56f, yaricap * 0.78f, yaricap, aci, BakirRenk, 0.26f, 0f);
            HalkaCiz("VFX_IkizYanki", merkez + yon * yaricap, -yon, 0.6f, yaricap * 0.78f, yaricap, aci, SafranRenk, 0.26f, 0.45f);
        }

        private void HalkaCiz(string ad, Vector3 merkez, Vector3 yon, float yukseklik, float ic, float dis, float aci, Color renk, float sure, float supurme)
        {
            yon.y = 0f;
            if (yon.sqrMagnitude < 0.0001f) yon = Vector3.forward;
            VfxHalka yay = VfxHalka.Olustur(ad, EfektEbeveyni());
            yay.transform.position = ZeminYuksekligi.Oturt(merkez, yukseklik);
            yay.transform.rotation = Quaternion.LookRotation(yon.normalized);
            Color icRenk = renk; icRenk.a = 0f;
            Color disRenk = renk; disRenk.a = 0.8f;
            Color orta = Color.Lerp(renk, Color.white, 0.12f); orta.a = 1f;
            yay.Ciz(ic, dis, aci, icRenk, orta, disRenk);
            _aktifEfektler.RemoveAll(o => o == null);
            _aktifEfektler.Add(yay.gameObject);
            yay.Oynat(sure, 0.9f, supurme);
        }

        public void PirpirYankiYayiGoster(Vector3 pirpirKonum, Vector3 hedefKonum, float sureSn = 0.19f) =>
            IziCiz("VFX_PirpirYankiYayi", pirpirKonum, hedefKonum, sureSn, SafranRenk, 1f, 1f);

        /// <summary>Sürü Bağı yavrusu: Pırpır izinin ters yana kıvrılan ince nane eşi.</summary>
        public void YavruIziGoster(Vector3 pirpirKonum, Vector3 hedefKonum, float sureSn = 0.24f) =>
            IziCiz("VFX_YavruIzi", pirpirKonum, hedefKonum, sureSn, HilalNane, -1f, 0.6f);

        private void IziCiz(string ad, Vector3 pirpirKonum, Vector3 hedefKonum, float sureSn, Color renk, float kavisYonu, float kalinlik)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            const int segmentSayisi = 20;
            Vector3 delta = hedefKonum - pirpirKonum;
            delta.y = 0f;
            float yatayMesafe = delta.magnitude;
            Vector3 yon = yatayMesafe > 0.05f ? delta.normalized : Vector3.forward;
            // Kamera 55° üstten baktığı için belirgin kıvrımlı safran yay oluştur
            Vector3 sol = Vector3.Cross(yon, Vector3.up).normalized;
            float yanKavis = Mathf.Clamp(Mathf.Max(yatayMesafe, 1.35f) * 0.72f, 0.95f, 1.55f);
            float tepeYukseklik = Mathf.Max(pirpirKonum.y, hedefKonum.y) + 0.55f;
            Vector3 orta = Vector3.Lerp(pirpirKonum, hedefKonum, 0.48f);
            Vector3 kontrol = new Vector3(orta.x, tepeYukseklik, orta.z) + sol * (yanKavis * kavisYonu);
            Vector3 bas = new Vector3(pirpirKonum.x, Mathf.Max(pirpirKonum.y, ZeminYuksekligi.Al(pirpirKonum.z) + 1.05f), pirpirKonum.z);
            Vector3 son = new Vector3(hedefKonum.x, Mathf.Max(hedefKonum.y, ZeminYuksekligi.Al(hedefKonum.z) + 0.42f), hedefKonum.z);

            GameObject go = new GameObject(ad);
            go.transform.SetParent(EfektEbeveyni(), false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = segmentSayisi + 1;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = UnlitSaydamMateryal();

            lr.widthCurve = new AnimationCurve(
                new Keyframe(0f, 0.06f),
                new Keyframe(0.35f, 0.24f),
                new Keyframe(0.68f, 0.30f),
                new Keyframe(0.92f, 0.16f),
                new Keyframe(1f, 0.05f));
            lr.widthMultiplier = kalinlik;

            Gradient sGrad = new Gradient();
            sGrad.SetKeys(
                new[] { new GradientColorKey(renk, 0f), new GradientColorKey(Color.Lerp(renk, Color.white, 0.22f), 0.58f), new GradientColorKey(renk, 1f) },
                new[] { new GradientAlphaKey(0.42f, 0f), new GradientAlphaKey(1.0f, 0.55f), new GradientAlphaKey(0.50f, 1f) });
            lr.colorGradient = sGrad;

            for (int i = 0; i <= segmentSayisi; i++)
            {
                float t = i / (float)segmentSayisi;
                float inv = 1f - t;
                Vector3 p = inv * inv * bas + 2f * inv * t * kontrol + t * t * son;
                lr.SetPosition(i, p);
            }

            _aktifEfektler.Add(go);
            if (sureSn > 0.001f)
            {
                float guvenliSure = Mathf.Max(0.05f, sureSn);
                DOTween.To(() => 1f, a =>
                {
                    if (lr == null) return;
                    lr.widthMultiplier = Mathf.Lerp(0.18f, 1.0f, a) * kalinlik;
                    Gradient g = new Gradient();
                    g.SetKeys(
                        new[] { new GradientColorKey(renk, 0f), new GradientColorKey(renk, 1f) },
                        new[] { new GradientAlphaKey(0.35f * a, 0f), new GradientAlphaKey(1.0f * a, 0.5f), new GradientAlphaKey(0.35f * a, 1f) });
                    lr.colorGradient = g;
                }, 0f, guvenliSure).SetEase(Ease.OutQuad).OnComplete(() => EfektKaldir(go));
            }
        }

        public void KabukSicramaEfekti(Vector3 konum)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            int adet = OyuncuProfili.AzHareket ? 2 : 5;
            Transform ebeveyn = EfektEbeveyni();
            if (_kabukMurdumMat == null) _kabukMurdumMat = UnlitOpakMateryal(KabukMurdum);
            if (_kabukKremMat == null) _kabukKremMat = UnlitOpakMateryal(KabukKrem);

            for (int i = 0; i < adet; i++)
            {
                GameObject parca = GameObject.CreatePrimitive(PrimitiveType.Cube);
                parca.name = "VFX_Kabuk_" + i;
                Collider col = parca.GetComponent<Collider>();
                if (col != null) Destroy(col);
                parca.transform.SetParent(ebeveyn, false);
                parca.transform.position = konum + Vector3.up * 0.45f;
                parca.transform.rotation = Random.rotation;
                float olcek = Random.Range(0.08f, 0.14f);
                parca.transform.localScale = new Vector3(olcek * 1.2f, olcek * 0.55f, olcek);

                Renderer r = parca.GetComponent<Renderer>();
                if (r != null)
                {
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.receiveShadows = false;
                    r.sharedMaterial = (i % 2 == 0) ? _kabukMurdumMat : _kabukKremMat;
                }

                float aci = (i / (float)adet) * Mathf.PI * 2f + Random.Range(-0.35f, 0.35f);
                Vector3 hedef = konum + new Vector3(Mathf.Cos(aci), 0f, Mathf.Sin(aci)) * Random.Range(0.55f, 1.15f);
                hedef = ZeminYuksekligi.Oturt(hedef, 0.08f);

                _aktifEfektler.Add(parca);
                parca.transform.DOJump(hedef, Random.Range(0.45f, 0.85f), 1, 0.34f).SetEase(Ease.OutQuad);
                parca.transform.DORotate(new Vector3(Random.Range(120f, 300f), Random.Range(120f, 300f), 0f), 0.34f, RotateMode.FastBeyond360);
                parca.transform.DOScale(Vector3.zero, 0.14f).SetDelay(0.24f).OnComplete(() => EfektKaldir(parca));
            }
        }

        public void Temizle()
        {
            _igneKalan = 0f;
            _petKalan = 0f;
            _havuz.Temizle();
            KabukTemizle();
            if (igneIzi != null) igneIzi.enabled = false;
            if (petIzi != null) petIzi.enabled = false;
            foreach (Transform m in _mermiler)
            {
                if (m == null) continue;
                m.DOKill();
                m.gameObject.SetActive(false);
            }

            for (int i = _aktifEfektler.Count - 1; i >= 0; i--)
            {
                GameObject go = _aktifEfektler[i];
                if (go != null)
                {
                    go.transform.DOKill();
                    if (go.TryGetComponent(out TMP_Text yazi)) DOTween.Kill(yazi);
                    Destroy(go);
                }
            }
            _aktifEfektler.Clear();
        }

        public void IgneIziGoster(Vector3 baslangic, Vector3 hedef)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            if (igneIzi == null) return;
            igneIzi.enabled = true;
            igneIzi.SetPosition(0, baslangic);
            igneIzi.SetPosition(1, hedef + Vector3.up * 0.55f);
            igneIzi.widthMultiplier = 0.1f;
            _igneKalan = 0.13f;
            MermiFirlat(baslangic, hedef + Vector3.up * 0.55f);
        }

        /// <summary>Hedefe dönük, uzatılmış ışık mermisi. Hasar simülasyonda zaten verildi; bu yalnız görsel.</summary>
        public void MermiFirlat(Vector3 baslangic, Vector3 hedef)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            Vector3 yon = hedef - baslangic;
            if (yon.sqrMagnitude < 0.01f) return;

            Transform m = _mermiler[_sonrakiMermi];
            if (m == null)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "VFX_Mermi";
                Destroy(go.GetComponent<Collider>());
                m = go.transform;
                m.SetParent(EfektEbeveyni(), false);
                if (_mermiMat == null) _mermiMat = UnlitOpakMateryal(SafranRenk);
                Renderer r = go.GetComponent<Renderer>();
                r.sharedMaterial = _mermiMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                _mermiler[_sonrakiMermi] = m;
            }
            _sonrakiMermi = (_sonrakiMermi + 1) % _mermiler.Length;

            m.DOKill();
            m.gameObject.SetActive(true);
            m.position = baslangic;
            m.rotation = Quaternion.LookRotation(yon);
            m.localScale = new Vector3(0.14f, 0.14f, 0.48f);
            m.DOMove(hedef, 0.1f).SetEase(Ease.Linear).OnComplete(() => m.gameObject.SetActive(false));
        }

        public void PetIziGoster(Vector3 baslangic, Vector3 hedef)
        {
            if (petIzi != null) petIzi.enabled = false;
            PirpirYankiYayiGoster(baslangic, hedef, 0.19f);
        }

        private static readonly Color AltinVurgu = new Color32(0xFF, 0xCA, 0x45, 0xFF);

        private readonly Transform[] _sonSayilar = new Transform[8];
        private int _sonSayiSira;

        // Ekran düzleminde rastgele kayar; havadaki sayılara yapışan aday atlanır ("2" ve "5" yan yana "25" okunmasın).
        private Vector3 AyrikSayiYeri(Vector3 merkez, Transform cam)
        {
            const float yatay = 0.72f, dikey = 0.42f;
            Vector3 secilen = merkez;
            float enIyi = -1f;
            for (int i = 0; i < 9; i++)
            {
                float acilma = 1f + i * 0.12f;
                Vector3 aday = merkez + cam.right * Random.Range(-0.6f, 0.6f) * acilma + cam.up * Random.Range(-0.22f, 0.42f) * acilma;
                float ayrim = float.MaxValue;
                for (int k = 0; k < _sonSayilar.Length; k++)
                {
                    if (_sonSayilar[k] == null) continue;
                    Vector3 fark = _sonSayilar[k].position - aday;
                    ayrim = Mathf.Min(ayrim, Mathf.Max(Mathf.Abs(Vector3.Dot(fark, cam.right)) / yatay, Mathf.Abs(Vector3.Dot(fark, cam.up)) / dikey));
                }
                if (ayrim > enIyi) { enIyi = ayrim; secilen = aday; }
                if (ayrim >= 1f) break;
            }
            return secilen;
        }

        public void HasarSayisiGoster(Vector3 konum, int deger, bool kritik, bool vurgulu = false, bool ayrik = false)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            GameObject go = new GameObject("Hasar_" + deger);
            go.transform.SetParent(EfektEbeveyni(), false);
            go.transform.position = konum + new Vector3(Random.Range(-0.5f, 0.5f), 1.1f, Random.Range(-0.2f, 0.35f));
            Camera cam = Camera.main;
            if (cam != null)
            {
                go.transform.rotation = cam.transform.rotation;
                if (ayrik) go.transform.position = AyrikSayiYeri(konum + Vector3.up * 1.1f, cam.transform);
            }
            if (ayrik)
            {
                _sonSayilar[_sonSayiSira] = go.transform;
                _sonSayiSira = (_sonSayiSira + 1) % _sonSayilar.Length;
            }

            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            if (hasarFont != null) tmp.font = hasarFont;
            tmp.text = deger.ToString();
            bool altinVurgu = vurgulu || kritik;
            tmp.fontSize = vurgulu ? 3.2f * 1.35f : (kritik ? 4.2f : 3.2f);
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = vurgulu ? AltinVurgu : (altinVurgu ? SafranRenk : Color.white);
            tmp.alignment = TextAlignmentOptions.Center;

            _aktifEfektler.Add(go);
            // Ekranda yukarı süzülür, sönerken Mira'nın üstünde oyalanmaz.
            Vector3 yukari = cam != null ? cam.transform.up : Vector3.up;
            go.transform.DOMove(go.transform.position + yukari * (vurgulu ? 1.05f : 0.8f), vurgulu ? 0.56f : 0.5f).SetEase(Ease.OutCubic);
            if (vurgulu && !OyuncuProfili.AzHareket)
            {
                go.transform.localScale = Vector3.one * 0.55f;
                go.transform.DOScale(1.28f, 0.08f).SetEase(Ease.OutBack)
                    .OnComplete(() =>
                    {
                        if (go != null) go.transform.DOScale(1.0f, 0.12f).SetEase(Ease.InOutQuad);
                    });
            }
            else
            {
                go.transform.localScale = Vector3.one * 0.6f;
                go.transform.DOScale(vurgulu ? 1.05f : (kritik ? 1.15f : 1.0f), 0.1f).SetEase(Ease.OutBack);
            }
            DOTween.To(() => tmp.alpha, a => tmp.alpha = a, 0f, 0.3f).SetDelay(vurgulu ? 0.26f : 0.2f).SetTarget(tmp).OnComplete(() => EfektKaldir(go));
        }

        public XpKristalGorunumu XpKristaliOlustur(Vector3 konum, bool fiskir = false)
        {
            Material mat = xpKristalMat;
            if (mat == null)
            {
                if (_elmasVarsayilanMat == null) _elmasVarsayilanMat = UnlitOpakMateryal(NaneRenk);
                mat = _elmasVarsayilanMat;
            }
            return XpKristalGorunumu.Olustur(konum, ElmasMesh(), mat, xpIsiltiMat, xpIzMat != null ? xpIzMat : UnlitSaydamMateryal(), fiskir);
        }

        private void Update()
        {
            _havuz.Guncelle();
            if (_igneKalan > 0f && igneIzi != null)
            {
                _igneKalan -= Time.deltaTime;
                igneIzi.widthMultiplier = 0.22f * Mathf.Clamp01(_igneKalan / 0.13f);
                if (_igneKalan <= 0f) igneIzi.enabled = false;
            }
            if (_petKalan > 0f && petIzi != null)
            {
                _petKalan -= Time.deltaTime;
                petIzi.widthMultiplier = 0.14f * Mathf.Clamp01(_petKalan / 0.12f);
                if (_petKalan <= 0f) petIzi.enabled = false;
            }
        }

        private Transform EfektEbeveyni()
        {
            return efektKatmani != null ? efektKatmani.transform : transform;
        }

        private void EfektKaldir(GameObject go)
        {
            _aktifEfektler.Remove(go);
            if (go != null) Destroy(go);
        }

        private Material UnlitSaydamMateryal()
        {
            if (_unlitSaydamMat != null) return _unlitSaydamMat;
            // LineRenderer colorGradient (nane #67E5C8 / safran #FCB82D) vertex color okuyan URP uyumlu shader
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            _unlitSaydamMat = new Material(sh);
            _unlitSaydamMat.name = "M_VFX_ArcTransparent";
            _unlitSaydamMat.color = Color.white;
            return _unlitSaydamMat;
        }

        private static Material UnlitOpakMateryal(Color renk)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            Material m = new Material(sh);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
            if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
            return m;
        }

        private Mesh ElmasMesh()
        {
            if (_elmasMesh != null) return _elmasMesh;
            _elmasMesh = new Mesh { name = "XP_Elmas" };
            Vector3 ust = new Vector3(0f, 1f, 0f);
            Vector3 alt = new Vector3(0f, -1f, 0f);
            Vector3 on = new Vector3(0f, 0f, 1f);
            Vector3 arka = new Vector3(0f, 0f, -1f);
            Vector3 sag = new Vector3(1f, 0f, 0f);
            Vector3 sol = new Vector3(-1f, 0f, 0f);

            _elmasMesh.vertices = new[]
            {
                ust, sag, on,
                ust, on, sol,
                ust, sol, arka,
                ust, arka, sag,
                alt, on, sag,
                alt, sol, on,
                alt, arka, sol,
                alt, sag, arka
            };
            int[] tris = new int[24];
            for (int i = 0; i < 24; i++) tris[i] = i;
            _elmasMesh.triangles = tris;
            _elmasMesh.RecalculateNormals();
            return _elmasMesh;
        }
    }
}
