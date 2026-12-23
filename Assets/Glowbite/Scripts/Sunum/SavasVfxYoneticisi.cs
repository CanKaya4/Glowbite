using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class SavasVfxYoneticisi : MonoBehaviour
    {
        [SerializeField] private GameObject efektKatmani;
        [SerializeField] private LineRenderer igneIzi;
        [SerializeField] private LineRenderer petIzi;
        [SerializeField] private GameObject hitEfektPrefab;
        [SerializeField] private GameObject olumEfektPrefab;
        [SerializeField] private Material xpKristalMat;
        [SerializeField] private TMP_FontAsset hasarFont;

        private static readonly Color NaneRenk = new Color32(0x67, 0xE5, 0xC8, 0xFF);   // #67E5C8
        private static readonly Color SafranRenk = new Color32(0xFC, 0xB8, 0x2D, 0xFF); // #FCB82D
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

        public void CekicYayiGoster(Vector3 merkez, Vector3 yon, float sureSn = 0.24f)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            yon.y = 0f;
            if (yon.sqrMagnitude < 0.0001f) yon = Vector3.forward;
            yon.Normalize();

            const int segmentSayisi = 20;
            const float toplamAci = 140f;
            const float yaricap = 1.65f;
            float yukseklik = 0.85f;

            Vector3 bazMerkez = new Vector3(merkez.x, yukseklik, merkez.z);
            float ortaAci = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
            float basAci = ortaAci - toplamAci * 0.5f;

            GameObject go = new GameObject("VFX_CekicYayi");
            go.transform.SetParent(EfektEbeveyni(), false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = segmentSayisi + 1;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = UnlitSaydamMateryal();

            AnimationCurve genislik = new AnimationCurve(
                new Keyframe(0f, 0.08f),
                new Keyframe(0.50f, 0.56f),
                new Keyframe(0.85f, 0.28f),
                new Keyframe(1f, 0.08f));
            lr.widthCurve = genislik;
            lr.widthMultiplier = 1f;

            Gradient grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(NaneRenk, 0f), new GradientColorKey(Color.Lerp(NaneRenk, Color.white, 0.28f), 0.65f), new GradientColorKey(NaneRenk, 1f) },
                new[] { new GradientAlphaKey(0.35f, 0f), new GradientAlphaKey(1.0f, 0.60f), new GradientAlphaKey(0.45f, 1f) });
            lr.colorGradient = grad;

            for (int i = 0; i <= segmentSayisi; i++)
            {
                float t = i / (float)segmentSayisi;
                float rad = (basAci + toplamAci * t) * Mathf.Deg2Rad;
                Vector3 p = bazMerkez + new Vector3(Mathf.Sin(rad) * yaricap, Mathf.Sin(t * Mathf.PI) * 0.14f, Mathf.Cos(rad) * yaricap);
                lr.SetPosition(i, p);
            }

            _aktifEfektler.Add(go);
            if (sureSn > 0.001f)
            {
                float guvenliSure = Mathf.Max(0.05f, sureSn);
                DOTween.To(() => 1f, a =>
                {
                    if (lr == null) return;
                    lr.widthMultiplier = Mathf.Lerp(0.20f, 1.0f, a);
                    Gradient g = new Gradient();
                    g.SetKeys(
                        new[] { new GradientColorKey(NaneRenk, 0f), new GradientColorKey(Color.Lerp(NaneRenk, Color.white, 0.28f), 0.65f), new GradientColorKey(NaneRenk, 1f) },
                        new[] { new GradientAlphaKey(0.30f * a, 0f), new GradientAlphaKey(1.0f * a, 0.60f), new GradientAlphaKey(0.40f * a, 1f) });
                    lr.colorGradient = g;
                }, 0f, guvenliSure).SetEase(Ease.OutQuad).OnComplete(() => EfektKaldir(go));
            }
        }

        public void PirpirYankiYayiGoster(Vector3 pirpirKonum, Vector3 hedefKonum, float sureSn = 0.19f)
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
            Vector3 kontrol = new Vector3(orta.x, tepeYukseklik, orta.z) + sol * yanKavis;
            Vector3 bas = new Vector3(pirpirKonum.x, Mathf.Max(pirpirKonum.y, 1.05f), pirpirKonum.z);
            Vector3 son = new Vector3(hedefKonum.x, Mathf.Max(hedefKonum.y, 0.42f), hedefKonum.z);

            GameObject go = new GameObject("VFX_PirpirYankiYayi");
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
            lr.widthMultiplier = 1f;

            Gradient sGrad = new Gradient();
            sGrad.SetKeys(
                new[] { new GradientColorKey(SafranRenk, 0f), new GradientColorKey(Color.Lerp(SafranRenk, Color.white, 0.22f), 0.58f), new GradientColorKey(SafranRenk, 1f) },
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
                    lr.widthMultiplier = Mathf.Lerp(0.18f, 1.0f, a);
                    Gradient g = new Gradient();
                    g.SetKeys(
                        new[] { new GradientColorKey(SafranRenk, 0f), new GradientColorKey(SafranRenk, 1f) },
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
                hedef.y = 0.08f;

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

        public void IsabetEfekti(Vector3 konum)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            if (hitEfektPrefab == null) return;
            GameObject fx = Instantiate(hitEfektPrefab, konum + Vector3.up * 0.55f, Quaternion.identity, EfektEbeveyni());
            _aktifEfektler.Add(fx);
            Destroy(fx, 1.2f);
        }

        public void OlumEfekti(Vector3 konum, bool buyuk)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;
            GameObject pref = olumEfektPrefab != null ? olumEfektPrefab : hitEfektPrefab;
            if (pref == null) return;
            GameObject fx = Instantiate(pref, konum + Vector3.up * 0.5f, Quaternion.identity, EfektEbeveyni());
            fx.transform.localScale = Vector3.one * (buyuk ? 2.1f : 1.15f);
            _aktifEfektler.Add(fx);
            Destroy(fx, 1.6f);
        }

        public void HasarSayisiGoster(Vector3 konum, int deger, bool kritik)
        {
            if (efektKatmani != null && !efektKatmani.activeSelf) return;

            GameObject go = new GameObject("Hasar_" + deger);
            go.transform.SetParent(EfektEbeveyni(), false);
            go.transform.position = konum + new Vector3(Random.Range(-0.25f, 0.25f), 1.35f, Random.Range(-0.15f, 0.15f));
            Camera cam = Camera.main;
            if (cam != null) go.transform.rotation = cam.transform.rotation;

            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            if (hasarFont != null) tmp.font = hasarFont;
            tmp.text = deger.ToString();
            tmp.fontSize = kritik ? 7.2f : 5.4f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = kritik ? SafranRenk : Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            _aktifEfektler.Add(go);
            go.transform.DOMoveY(go.transform.position.y + 1.25f, 0.52f).SetEase(Ease.OutCubic);
            go.transform.localScale = Vector3.one * 0.5f;
            go.transform.DOScale(kritik ? 1.25f : 1.0f, 0.12f).SetEase(Ease.OutBack);
            DOTween.To(() => tmp.alpha, a => tmp.alpha = a, 0f, 0.22f).SetDelay(0.30f).OnComplete(() => EfektKaldir(go));
        }

        public GameObject XpKristaliOlustur(Vector3 konum)
        {
            GameObject go = new GameObject("XP_Kristal");
            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = ElmasMesh();
            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            if (xpKristalMat != null)
            {
                mr.sharedMaterial = xpKristalMat;
            }
            else
            {
                if (_elmasVarsayilanMat == null) _elmasVarsayilanMat = UnlitOpakMateryal(NaneRenk);
                mr.sharedMaterial = _elmasVarsayilanMat;
            }

            go.transform.position = konum + Vector3.up * 0.42f;
            go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            go.transform.localScale = new Vector3(0.18f, 0.28f, 0.18f);
            return go;
        }

        private void Update()
        {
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
