using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Modeli olmayan üç sınıf silahı: fener tüfeği, tohum asası ve ışık eldivenleri. Parçalar torna mesh'leriyle
    /// bir kez kurulur; Mira'nın el kemiklerini izler. Kural içermez, yalnız poz ve ışıltı gösterir.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class MiraSilahGorunumu : MonoBehaviour
    {
        [SerializeField] private Material pirinc;
        [SerializeField] private Material ahsap;
        [SerializeField] private Material safranIsik;
        [SerializeField] private Material yesilIsik;
        [SerializeField] private Material buzIsik;

        private const float TepmeSuresi = 0.26f;
        private const float TufekOlcek = 1.25f, AsaOlcek = 1.15f;

        private readonly List<Mesh> _meshler = new List<Mesh>(12);
        private Transform _sagEl, _solEl;
        private Transform _tufek, _asa, _eldivenSag, _eldivenSol, _tufekUc, _asaUc, _asaKure, _isikSag, _isikSol;
        private SilahTuru _silah = SilahTuru.KokCekici;
        private float _tepme = -1f, _parlakSag, _parlakSol;

        public void Kur(Transform solEl, Transform sagEl)
        {
            if (_tufek != null || solEl == null || sagEl == null || pirinc == null) return;
            _solEl = solEl;
            _sagEl = sagEl;
            TufekKur();
            AsaKur();
            _eldivenSag = EldivenKur(sagEl, out _isikSag);
            _eldivenSol = EldivenKur(solEl, out _isikSol);
            Sec(_silah);
        }

        public void Sec(SilahTuru silah)
        {
            _silah = silah;
            _tepme = -1f;
            if (_tufek == null) return;
            _tufek.gameObject.SetActive(silah == SilahTuru.IgneTufegi || silah == SilahTuru.TohumYayi);
            _asa.gameObject.SetActive(silah == SilahTuru.TohumAsasi);
            _eldivenSag.gameObject.SetActive(silah == SilahTuru.IsikEldiveni);
            _eldivenSol.gameObject.SetActive(silah == SilahTuru.IsikEldiveni);
        }

        public bool UcKonumu(out Vector3 uc)
        {
            Transform t = _silah == SilahTuru.TohumAsasi ? _asaUc : _silah == SilahTuru.IgneTufegi || _silah == SilahTuru.TohumYayi ? _tufekUc
                : _silah == SilahTuru.IsikEldiveni ? _isikSag : null;
            uc = t != null ? t.position : Vector3.zero;
            return t != null;
        }

        public void Ates() => _tepme = 0f;

        /// <summary>Daha kısa, daha sert geri tepme; silah yerine sönümlü döner.</summary>
        public bool Keskin { private get; set; }

        /// <summary>Vuran elin ışığı kabarır; üçüncü yumrukta ikisi birden.</summary>
        public void Yumruk(int adim)
        {
            if (adim != 1) _parlakSag = 1f;
            if (adim != 2) _parlakSol = 1f;
        }

        private void LateUpdate()
        {
            if (_tufek == null) return;
            float dt = Time.deltaTime;
            float tepme = 0f;
            if (_tepme >= 0f)
            {
                _tepme += dt;
                float u = _tepme / TepmeSuresi;
                tepme = u < 0.2f ? u / 0.2f : 1f - Mathf.SmoothStep(0f, 1f, (u - 0.2f) / 0.8f);
                if (Keskin)
                {
                    float v = Mathf.Clamp01((u - 0.14f) / 0.86f);
                    tepme = u < 0.14f ? u / 0.14f : Mathf.Exp(-4f * v) * Mathf.Cos(v * Mathf.PI * 1.5f);
                }
                if (u >= 1f) { _tepme = -1f; tepme = 0f; }
            }

            Quaternion govde = transform.rotation;
            float geri = Keskin ? 0.20f : 0.12f, kalkma = Keskin ? 13f : 7f;
            if (_tufek.gameObject.activeSelf)
            {
                // Namlu her klipte fener yönüne bakar; el kemiği yalnız yeri verir.
                _tufek.SetPositionAndRotation(_sagEl.position + govde * new Vector3(-0.12f, 0.06f, 0.10f - geri * tepme),
                    govde * Quaternion.Euler(-kalkma * tepme, 0f, 0f));
            }
            else if (_asa.gameObject.activeSelf)
            {
                _asa.SetPositionAndRotation(_sagEl.position + govde * new Vector3(0f, 0f, 0.05f + 0.10f * tepme),
                    govde * Quaternion.Euler(14f + 34f * tepme, 0f, -8f));
                _asaKure.localScale = Vector3.one * (1f + 0.35f * tepme + (OyuncuProfili.AzHareket ? 0f : 0.05f * Mathf.Sin(Time.time * 5f)));
            }
            else if (_eldivenSag.gameObject.activeSelf)
            {
                _parlakSag = Mathf.MoveTowards(_parlakSag, 0f, dt * 5f);
                _parlakSol = Mathf.MoveTowards(_parlakSol, 0f, dt * 5f);
                _isikSag.localScale = Vector3.one * (1f + 0.55f * _parlakSag);
                _isikSol.localScale = Vector3.one * (1f + 0.55f * _parlakSol);
            }
        }

        // ---- Parçalar ----

        private void TufekKur()
        {
            _tufek = Kok("FenerTufegi", transform, TufekOlcek);
            // Torna ekseni +Y'dir; namlu +Z'ye yatırılır.
            Transform g = Kok("Govde", _tufek, 1f);
            g.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Parca("Dipcik", g, ahsap, new Vector3(0f, -0.30f, 0.02f), P(0f, -0.14f), P(0.085f, -0.13f), P(0.075f, 0f), P(0.045f, 0.16f), P(0.04f, 0.24f), P(0f, 0.24f));
            Parca("Namlu", g, pirinc, Vector3.zero, P(0f, -0.08f), P(0.062f, -0.07f), P(0.062f, 0.02f), P(0.038f, 0.05f), P(0.036f, 0.46f), P(0f, 0.46f));
            Parca("Tup", g, safranIsik, new Vector3(0f, 0.14f, -0.075f), P(0f, -0.10f), P(0.040f, -0.08f), P(0.046f, 0f), P(0.040f, 0.08f), P(0f, 0.10f));
            Parca("Bilezik", g, pirinc, new Vector3(0f, 0.26f, -0.04f), P(0f, -0.018f), P(0.085f, -0.016f), P(0.085f, 0.016f), P(0f, 0.018f));
            Parca("Huni", g, pirinc, new Vector3(0f, 0.44f, 0f), P(0.036f, 0f), P(0.055f, 0.03f), P(0.105f, 0.13f), P(0.115f, 0.15f), P(0.095f, 0.15f), P(0.05f, 0.06f));
            Parca("Mercek", g, safranIsik, new Vector3(0f, 0.55f, 0f), P(0f, 0f), P(0.088f, 0.01f), P(0.06f, 0.045f), P(0f, 0.06f));
            _tufekUc = Kok("Uc", _tufek, 1f);
            _tufekUc.localPosition = new Vector3(0f, 0f, 0.64f);
        }

        private void AsaKur()
        {
            _asa = Kok("TohumAsasi", transform, AsaOlcek);
            Parca("Sap", _asa, ahsap, Vector3.zero, P(0f, -0.62f), P(0.026f, -0.60f), P(0.034f, -0.30f), P(0.028f, -0.05f), P(0.036f, 0.20f), P(0.030f, 0.46f), P(0.060f, 0.60f), P(0f, 0.62f));
            Parca("Halka", _asa, pirinc, new Vector3(0f, 0.50f, 0f), P(0f, -0.02f), P(0.058f, -0.018f), P(0.058f, 0.018f), P(0f, 0.02f));
            // Üç kök pençesi tohumu tutar.
            for (int i = 0; i < 3; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 120f, 0f);
                Transform p = Parca("Pence" + i, _asa, ahsap, new Vector3(0f, 0.58f, 0f) + q * new Vector3(0f, 0f, 0.05f), P(0f, 0f), P(0.026f, 0.01f), P(0.020f, 0.16f), P(0f, 0.28f));
                p.localRotation = q * Quaternion.Euler(24f, 0f, 0f);
            }
            _asaKure = Parca("Tohum", _asa, yesilIsik, new Vector3(0f, 0.76f, 0f), Kure(0.105f));
            _asaUc = _asaKure;
        }

        private Transform EldivenKur(Transform el, out Transform isik)
        {
            Transform k = Kok("IsikEldiveni", el, 1f);
            Parca("Manset", k, pirinc, new Vector3(0f, -0.05f, 0f), P(0.075f, -0.06f), P(0.100f, -0.05f), P(0.092f, 0.02f), P(0.108f, 0.06f), P(0.085f, 0.07f));
            Parca("Yumruk", k, pirinc, new Vector3(0f, 0.07f, 0f), Kure(0.105f));
            isik = Parca("Isik", k, buzIsik, new Vector3(0f, 0.155f, 0f), P(0f, -0.05f), P(0.095f, -0.03f), P(0.105f, 0f), P(0.075f, 0.05f), P(0f, 0.07f));
            return k;
        }

        private static Vector2 P(float yaricap, float y) => new Vector2(yaricap, y);

        private static Vector2[] Kure(float r)
        {
            var p = new Vector2[8];
            for (int i = 0; i < p.Length; i++)
            {
                float a = Mathf.PI * i / (p.Length - 1f);
                p[i] = new Vector2(r * Mathf.Sin(a), -r * Mathf.Cos(a));
            }
            return p;
        }

        private static Transform Kok(string ad, Transform ebeveyn, float olcek)
        {
            Transform t = new GameObject(ad).transform;
            t.SetParent(ebeveyn, false);
            t.localScale = Vector3.one * olcek;
            return t;
        }

        private Transform Parca(string ad, Transform ebeveyn, Material mat, Vector3 yer, params Vector2[] profil)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ebeveyn, false);
            go.transform.localPosition = yer;
            Mesh m = Torna(ad, profil);
            _meshler.Add(m);
            go.GetComponent<MeshFilter>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = mat == pirinc || mat == ahsap ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        // Profil (yarıçap, yükseklik) Y ekseninde döndürülür.
        private static Mesh Torna(string ad, Vector2[] profil)
        {
            const int Dilim = 12;
            int n = profil.Length;
            var kose = new Vector3[Dilim * n];
            var ucgen = new int[Dilim * (n - 1) * 6];
            int t = 0;
            for (int i = 0; i < Dilim; i++)
            {
                float a = i * Mathf.PI * 2f / Dilim;
                float c = Mathf.Cos(a), s = Mathf.Sin(a);
                int sonraki = (i + 1) % Dilim;
                for (int j = 0; j < n; j++)
                {
                    int v = i * n + j;
                    kose[v] = new Vector3(profil[j].x * c, profil[j].y, profil[j].x * s);
                    if (j == n - 1) continue;
                    int y = sonraki * n + j;
                    ucgen[t++] = v; ucgen[t++] = v + 1; ucgen[t++] = y;
                    ucgen[t++] = y; ucgen[t++] = v + 1; ucgen[t++] = y + 1;
                }
            }
            var m = new Mesh { name = "Silah_" + ad, vertices = kose, triangles = ucgen };
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private void OnDestroy()
        {
            foreach (Mesh m in _meshler) if (m != null) Destroy(m);
        }
    }
}
