using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Seferin çevre nesneleri: yaylı mantarların ezilip uzaması, köprünün çatırdayıp düşmesi, lanetli sandığın sızan ışığı
    /// ve risk/ödül satırı, fenerle parlayıp inen yosunlu kapı. Kural simülasyondadır; burada yalnız durum okunur.
    /// </summary>
    public sealed class CevreSilahlariGorunumu : MonoBehaviour
    {
        [Tooltip("SektorHaritasi.Mantarlar ile aynı sıra")]
        [SerializeField] private Transform[] mantarlar = System.Array.Empty<Transform>();
        [Header("Köprü")]
        [SerializeField] private Transform kopruSaglam;
        [Tooltip("Çökerken tek tek düşen tahtalar; sağlamken kapalı")]
        [SerializeField] private Transform[] tahtalar = System.Array.Empty<Transform>();
        [Header("Lanetli sandık")]
        [SerializeField] private Transform sandik;
        [SerializeField] private Transform sandikKapak;
        [SerializeField] private Renderer sandikSizinti;
        [Header("Gizli köşe")]
        [SerializeField] private Transform koseKapi;
        [SerializeField] private Renderer koseSizinti;
        [SerializeField] private GameObject koseZula;

        private const float YaySuresi = 0.9f, DususSuresi = 1.25f, KapakSuresi = 0.55f, KapiSuresi = 0.9f, KapiInis = 1.75f;
        private const float EtiketMenzili = 9f, SporMenzili = 7.5f, EtiketYuksek = 2.25f, KenarPayi = 0.03f;
        private static readonly int RenkId = Shader.PropertyToID("_BaseColor");
        private static readonly Color Eflatun = new Color(0.95f, 0.42f, 1.35f), Altin = new Color(1.70f, 1.05f, 0.34f);
        private static readonly Color SatirRenk = new Color(1f, 0.93f, 0.78f), RiskRenk = new Color32(0xC9, 0x8C, 0xFF, 0xFF);

        private float[] _yay, _solgun;
        private Vector3[] _tahtaYer;
        private Quaternion[] _tahtaDon;
        private Vector3 _kopruYer, _sandikYer, _kapiYer;
        private Quaternion _kapakDon;
        private MaterialPropertyBlock _blok;
        private TextMeshPro _etiket;
        private Material _etiketMat;
        private Camera _kamera;
        private float _dusus = -1f, _kapak = -1f, _kapi = -1f, _etiketGuc, _dolum;
        private bool _hazir;

        /// <summary>Zıplayan gövdenin yerden yüksekliği: iki ucun zemini arasında tek yay.</summary>
        public static float UcusYayi(Vector3 bas, Vector3 son, SimVektor2 simdi, float t) =>
            Mathf.Lerp(bas.y, son.y, t) + 2.7f * 4f * t * (1f - t) - ZeminYuksekligi.Al(simdi.Y);

        private void Hazirla()
        {
            if (_hazir) return;
            _hazir = true;
            _blok = new MaterialPropertyBlock();
            _yay = new float[mantarlar.Length];
            _solgun = new float[mantarlar.Length];
            _tahtaYer = new Vector3[tahtalar.Length];
            _tahtaDon = new Quaternion[tahtalar.Length];
            for (int i = 0; i < tahtalar.Length; i++) { _tahtaYer[i] = tahtalar[i].localPosition; _tahtaDon[i] = tahtalar[i].localRotation; }
            if (kopruSaglam != null) _kopruYer = kopruSaglam.localPosition;
            if (sandik != null) { _sandikYer = sandik.localPosition; _kapakDon = sandikKapak.localRotation; }
            if (koseKapi != null) _kapiYer = koseKapi.localPosition;
        }

        private void OnDestroy()
        {
            if (_etiketMat != null) Destroy(_etiketMat);
        }

        /// <summary>Koşu başı ve ışıktan devam: her nesne simülasyondaki durumunda açılır.</summary>
        public void Kur(DalgaSavasSimulasyonu sim, TMP_FontAsset font)
        {
            Hazirla();
            _kamera = Camera.main;
            for (int i = 0; i < mantarlar.Length; i++) { _yay[i] = YaySuresi; _solgun[i] = 0f; mantarlar[i].localScale = Vector3.one; Solgunluk(i, 0f); }
            bool saglam = sim.Kopru != KopruDurumu.Coktu;
            _dusus = -1f;
            if (kopruSaglam != null) { kopruSaglam.localPosition = _kopruYer; kopruSaglam.gameObject.SetActive(saglam); }
            foreach (Transform t in tahtalar) t.gameObject.SetActive(false);
            _kapak = sim.SandikAcildi ? KapakSuresi : -1f;
            _kapi = sim.KoseAcildi ? KapiSuresi : -1f;
            _dolum = 0f;
            if (sandik != null) { sandik.localPosition = _sandikYer; KapakYaz(); }
            if (koseKapi != null)
            {
                koseKapi.gameObject.SetActive(!sim.KoseAcildi);
                koseKapi.localPosition = _kapiYer;
                koseZula.SetActive(false);
            }
            if (_etiket == null && sandik != null)
            {
                _etiket = new GameObject("SandikEtiketi").AddComponent<TextMeshPro>();
                _etiket.transform.SetParent(transform, false);
                if (font != null) _etiket.font = font;
                _etiket.fontSize = 2.7f;
                _etiket.fontStyle = FontStyles.Bold;
                _etiket.alignment = TextAlignmentOptions.Center;
                _etiket.textWrappingMode = TextWrappingModes.NoWrap;
                _etiket.sortingOrder = 5;
                // Risk satırı ağaç ya da kahraman arkasında kesilmez; ortak font materyaline dokunulmaz.
                _etiketMat = _etiket.fontMaterial;
                _etiketMat.SetFloat("unity_GUIZTestMode", (float)UnityEngine.Rendering.CompareFunction.Always);
                _etiketMat.renderQueue = 4000;
                int dar = Mathf.RoundToInt((1f - sim.Sabitler.LanetFenerCarpani) * 100f);
                _etiket.text = $"+{sim.Sabitler.SandikPoleni} POLEN + KART  <color=#{ColorUtility.ToHtmlStringRGB(RiskRenk)}>•  FENER %{dar} DAR</color>";
            }
            _etiketGuc = 0f;
            if (_etiket != null) _etiket.enabled = false;
        }

        public void MantarFirlat(SimVektor2 a)
        {
            int en = -1;
            float yakin = 1.5f;
            for (int i = 0; i < mantarlar.Length; i++)
            {
                float m = Vector2.Distance(new Vector2(mantarlar[i].position.x, mantarlar[i].position.z), new Vector2(a.X, a.Y));
                if (m < yakin) { yakin = m; en = i; }
            }
            if (en >= 0) _yay[en] = 0f;
        }

        public void KopruCok()
        {
            _dusus = 0f;
            if (kopruSaglam != null) kopruSaglam.gameObject.SetActive(false);
            for (int i = 0; i < tahtalar.Length; i++)
            {
                tahtalar[i].SetLocalPositionAndRotation(_tahtaYer[i], _tahtaDon[i]);
                tahtalar[i].gameObject.SetActive(true);
            }
        }

        public void SandikAc() => _kapak = 0f;

        public void KoseAc()
        {
            _kapi = 0f;
            if (koseZula != null) koseZula.SetActive(true);
        }

        public void Guncelle(DalgaSavasSimulasyonu sim, VurusIsiklari isiklar, float dt)
        {
            if (!_hazir) return;
            MantarlariCiz(sim, isiklar, dt);
            KopruCiz(sim);
            SandikCiz(sim);
            KoseCiz(sim);
        }

        // Düşen tahta, açılan kapak ve inen kapı kart paneli açıkken de tamamlanır.
        private void Update()
        {
            if (!_hazir) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (_dusus >= 0f) TahtalariDusur(dt);
            if (_kapak >= 0f && _kapak < KapakSuresi) { _kapak = Mathf.Min(KapakSuresi, _kapak + dt); KapakYaz(); }
            if (_kapi >= 0f && _kapi < KapiSuresi)
            {
                _kapi = Mathf.Min(KapiSuresi, _kapi + dt);
                float u = _kapi / KapiSuresi, titre = OyuncuProfili.AzHareket ? 0f : 0.03f * (1f - u) * Mathf.Sin(Time.time * 70f);
                koseKapi.localPosition = _kapiYer + new Vector3(titre, -KapiInis * u * u, 0f);
                if (_kapi >= KapiSuresi) koseKapi.gameObject.SetActive(false);
            }
        }

        private void MantarlariCiz(DalgaSavasSimulasyonu sim, VurusIsiklari isiklar, float dt)
        {
            Vector3 mira = ZeminYuksekligi.Yer(sim.OyuncuKonum);
            for (int i = 0; i < mantarlar.Length && i < sim.Mantarlar.Count; i++)
            {
                YayliMantar m = sim.Mantarlar[i];
                _yay[i] = Mathf.Min(YaySuresi, _yay[i] + dt);
                _solgun[i] = Mathf.MoveTowards(_solgun[i], m.Hazir ? 0f : 1f, dt * 4f);
                float u = _yay[i] / YaySuresi;
                // İlk anda yere yapışır, sonra sönen bir yayla uzayıp oturur; beklemede hafif çökük durur.
                float yay = u >= 1f ? 0f : -0.52f * Mathf.Cos(u * Mathf.PI * 5f) * Mathf.Exp(-4.2f * u);
                if (OyuncuProfili.AzHareket) yay *= 0.4f;
                float nefes = OyuncuProfili.AzHareket || _solgun[i] > 0f ? 0f : 0.022f * Mathf.Sin(Time.time * 2.3f + i);
                float boy = 1f + yay + nefes - 0.16f * _solgun[i], en = 1f - yay * 0.42f - nefes * 0.5f;
                mantarlar[i].localScale = new Vector3(en, boy, en);
                Solgunluk(i, _solgun[i]);

                // Nereye fırlatacağını yayda süzülen birkaç spor gösterir; yalnız yakındayken.
                Vector3 a = ZeminYuksekligi.Yer(m.A), b = ZeminYuksekligi.Yer(m.B);
                if (isiklar == null || !m.Hazir || sim.UcusSuruyor || (a - mira).sqrMagnitude > SporMenzili * SporMenzili) continue;
                for (int k = 0; k < 4; k++)
                {
                    float t = Mathf.Repeat(Time.time * 0.42f + k * 0.25f, 1f);
                    Vector3 p = Vector3.Lerp(a, b, t);
                    p.y = Mathf.Lerp(a.y, b.y, t) + 0.6f + 2.7f * 4f * t * (1f - t);
                    isiklar.SporIsigi(p, Mathf.Sin(t * Mathf.PI));
                }
            }
        }

        private void Solgunluk(int i, float s)
        {
            Renderer r = mantarlar[i].GetComponent<Renderer>();
            if (s <= 0f) { r.SetPropertyBlock(null); return; }
            float g = 1f - 0.5f * s;
            _blok.Clear();
            _blok.SetColor(RenkId, new Color(g, g, g, 1f));
            r.SetPropertyBlock(_blok);
        }

        private void KopruCiz(DalgaSavasSimulasyonu sim)
        {
            if (kopruSaglam == null || sim.Kopru != KopruDurumu.Catirdiyor) return;
            float guc = 0.35f + 0.65f * (1f - sim.KopruKalan / sim.Sabitler.KopruGecikme);
            float s = OyuncuProfili.AzHareket ? 0f : 0.028f * guc;
            kopruSaglam.localPosition = _kopruYer + new Vector3(Mathf.Sin(Time.time * 61f) * s, -0.05f * guc + Mathf.Sin(Time.time * 83f) * s * 0.6f, 0f);
        }

        private void TahtalariDusur(float dt)
        {
            _dusus += dt;
            for (int i = 0; i < tahtalar.Length; i++)
            {
                // Ortadan kıyılara doğru kopar.
                float orta = Mathf.Abs(i - (tahtalar.Length - 1) * 0.5f) / tahtalar.Length, t = Mathf.Max(0f, _dusus - 0.05f - orta * 0.55f), yan = i % 2 == 0 ? 1f : -1f;
                tahtalar[i].SetLocalPositionAndRotation(_tahtaYer[i] + new Vector3(0.25f * yan * t, -5.2f * t * t, 0.12f * yan * t),
                    _tahtaDon[i] * Quaternion.Euler(70f * t * yan, 24f * t, 95f * t * yan));
            }
            if (_dusus < DususSuresi) return;
            _dusus = -1f;
            foreach (Transform t in tahtalar) t.gameObject.SetActive(false);
        }

        private void KapakYaz()
        {
            float u = _kapak < 0f ? 0f : _kapak / KapakSuresi;
            // Hızlı kalkar, az taşıp geri oturur.
            float a = u <= 0f ? 0f : 1f + 1.9f * Mathf.Pow(u - 1f, 3f) + 0.9f * (u - 1f) * (u - 1f);
            sandikKapak.localRotation = _kapakDon * Quaternion.Euler(-112f * a, 0f, 0f);
        }

        private void SandikCiz(DalgaSavasSimulasyonu sim)
        {
            if (sandik == null) return;
            float oran = sim.SandikAcildi ? 0f : sim.SandikDolum / sim.Sabitler.SandikSuresi;
            _dolum = Mathf.MoveTowards(_dolum, oran, Time.deltaTime * 4f);
            float uzak = SimVektor2.Mesafe(sim.OyuncuKonum, sim.Harita.Sandik);
            if (!sim.SandikAcildi)
            {
                float s = OyuncuProfili.AzHareket ? 0f : 0.022f * _dolum;
                sandik.localPosition = _sandikYer + new Vector3(Mathf.Sin(Time.time * 47f) * s, Mathf.Abs(Mathf.Sin(Time.time * 39f)) * s, 0f);
                // Beklerken kapağın arasından sızan ışık kabarır.
                sandikKapak.localRotation = _kapakDon * Quaternion.Euler(-7f * _dolum, 0f, 0f);
            }
            float nefes = OyuncuProfili.AzHareket ? 0.5f : 0.5f + 0.5f * Mathf.Sin(Time.time * 2.1f);
            Sizdir(sandikSizinti, Color.Lerp(Eflatun, Altin, _dolum), sim.SandikAcildi ? 0f : 0.34f + 0.12f * nefes + 0.6f * _dolum);

            _etiketGuc = Mathf.MoveTowards(_etiketGuc, !sim.SandikAcildi && uzak < EtiketMenzili ? 1f : 0f, Time.deltaTime * 5f);
            _etiket.enabled = _etiketGuc > 0.01f && _kamera != null;
            if (!_etiket.enabled) return;
            Color c = Color.Lerp(SatirRenk, new Color(1f, 0.82f, 0.42f), _dolum);
            c.a = _etiketGuc;
            _etiket.color = c;
            // Kenardaki sandığın satırı ekran içinde kalır.
            Transform k = _kamera.transform;
            Vector3 yer = sandik.position + Vector3.up * EtiketYuksek, v = _kamera.WorldToViewportPoint(yer);
            float yariBoy = v.z * Mathf.Tan(_kamera.fieldOfView * 0.5f * Mathf.Deg2Rad), en = 2f * yariBoy * Mathf.Max(_kamera.aspect, 0.2f);
            float yari = Mathf.Min(0.5f, _etiket.preferredWidth * 0.5f / en + KenarPayi);
            _etiket.transform.SetPositionAndRotation(yer + k.right * ((Mathf.Clamp(v.x, yari, 1f - yari) - v.x) * en), k.rotation);
        }

        private void KoseCiz(DalgaSavasSimulasyonu sim)
        {
            if (koseKapi == null) return;
            float oran = Mathf.Clamp01(sim.KoseIsik / sim.Sabitler.KoseIsikSuresi);
            float nefes = OyuncuProfili.AzHareket ? 0.5f : 0.5f + 0.5f * Mathf.Sin(Time.time * 1.6f);
            // Uzaktan yalnız soluk bir çatlak; ışık tutuldukça çatlak dolar.
            Sizdir(koseSizinti, Altin, sim.KoseAcildi ? 0f : 0.10f + 0.07f * nefes + 0.95f * oran * oran);
            if (sim.KoseAcildi) return;
            float s = OyuncuProfili.AzHareket ? 0f : 0.018f * oran;
            koseKapi.localPosition = _kapiYer + new Vector3(Mathf.Sin(Time.time * 53f) * s, 0f, 0f);
        }

        private void Sizdir(Renderer r, Color renk, float guc)
        {
            if (r == null) return;
            r.enabled = guc > 0.01f;
            if (!r.enabled) return;
            renk.a = Mathf.Clamp01(guc);
            _blok.Clear();
            _blok.SetColor(RenkId, renk);
            r.SetPropertyBlock(_blok);
        }
    }
}
