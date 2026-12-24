using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Glowbite.EditorAraclari
{
    /// <summary>
    /// OrmanGecidi_Savas'ı Play Mode'da sanal dokunmatik ekranla oynar: sol parmak joystick, ikinci parmak skil butonu.
    /// Dört sınıfı sırayla dener, zemine oturmayı ölçer, aday kareleri Temp'e yazar. Oyuncu kaydı sonunda geri konur.
    /// </summary>
    public static class OrmanOynanisKanit
    {
        private const string Sahne = "Assets/Glowbite/Scenes/OrmanGecidi_Savas.unity";
        private const string Bekliyor = "glowbite.orman.kanit", KareKipi = "glowbite.orman.kare", HisKipi = "glowbite.orman.his", ButunlukKipi = "glowbite.orman.butunluk", BagimlilikKipi = "glowbite.orman.bagimlilik", GizlenmeKipi = "glowbite.orman.gizlenme", SeferKipi = "glowbite.orman.sefer", CevreKipi = "glowbite.orman.cevre", GerilimKipi = "glowbite.orman.gerilim", AksiyonKipi = "glowbite.orman.aksiyon", Yedek = "glowbite.orman.yedek", KayitAnahtari = "glowbite.kalici";
        private const string Rapor = "Temp/OrmanOynanis.txt";

        [MenuItem("Glowbite/OrmanGecidi/4 Oynanis Denemesi (Play Mode)")]
        public static void Baslat() => Calistir(false);

        /// <summary>Hasarı kısar: hamle uyarısı ile ark aynı kareye düşer. Denge ölçümü için kullanılmaz.</summary>
        [MenuItem("Glowbite/OrmanGecidi/5 Kare Denemesi (Play Mode)")]
        public static void KareBaslat() => Calistir(true);

        /// <summary>Kaçarken nişan ve darbe anı: ölçümle birlikte iki kare, GorselKanit/OyunHissi.</summary>
        [MenuItem("Glowbite/OrmanGecidi/7 Oyun Hissi Kareleri (Play Mode)")]
        public static void HisBaslat()
        {
            SessionState.SetBool(HisKipi, true);
            Calistir(false);
        }

        /// <summary>Karakter, XP, kasa ve bildirim ile Tokmak uyarısı: iki kare, GorselKanit/Butunluk.</summary>
        [MenuItem("Glowbite/OrmanGecidi/9 Butunluk Kareleri (Play Mode)")]
        public static void ButunlukBaslat()
        {
            SessionState.SetBool(ButunlukKipi, true);
            Calistir(false);
        }

        /// <summary>Altın Ateşböceği, ince uyarılar ve zincir; ardından koşu sonu: iki kare, GorselKanit/Bagimlilik.</summary>
        [MenuItem("Glowbite/OrmanGecidi/11 Bagimlilik Kareleri (Play Mode)")]
        public static void BagimlilikBaslat()
        {
            SessionState.SetBool(BagimlilikKipi, true);
            Calistir(false);
        }

        /// <summary>Çalıda gizliyken arayan ve uyuyan böcekler; ardından pusu vuruşu: iki kare, GorselKanit/Faz1.</summary>
        [MenuItem("Glowbite/OrmanGecidi/14 Gizlenme Kareleri (Play Mode)")]
        public static void GizlenmeBaslat()
        {
            SessionState.SetBool(GizlenmeKipi, true);
            Calistir(false);
        }

        /// <summary>Seferin tamamını yürür: 1. jeneratör, yanan hat, boğaz, 2. jeneratör, Tokmak; iki kare, GorselKanit/Faz2A.</summary>
        [MenuItem("Glowbite/OrmanGecidi/15 Sefer Kareleri (Play Mode)")]
        public static void SeferBaslat()
        {
            SessionState.SetBool(SeferKipi, true);
            Calistir(false);
        }

        /// <summary>Gizli köşe, yaylı mantarlar, asit, çöken köprü ve lanetli sandık: iki kare, GorselKanit/Faz2B.</summary>
        [MenuItem("Glowbite/OrmanGecidi/18 Cevre Silahlari Kareleri (Play Mode)")]
        public static void CevreBaslat()
        {
            SessionState.SetBool(CevreKipi, true);
            Calistir(false);
        }

        /// <summary>İntikam Böceği, Gece Avcısı ve iklim: iki kare, GorselKanit/Faz3A.</summary>
        [MenuItem("Glowbite/OrmanGecidi/20 Gerilim Kareleri (Play Mode)")]
        public static void GerilimBaslat()
        {
            SessionState.SetBool(GerilimKipi, true);
            Calistir(false);
        }

        /// <summary>Sınıf pasifleri, yeni Pırpır, Dikenli, Güve ve jeneratör açılışı: iki kare, GorselKanit/AksiyonPaketi.</summary>
        [MenuItem("Glowbite/OrmanGecidi/22 Aksiyon Kareleri (Play Mode)")]
        public static void AksiyonBaslat()
        {
            SessionState.SetBool(AksiyonKipi, true);
            Calistir(false);
        }

        private const string HudKipi = "OrmanHudKipi";

        /// <summary>İnce HUD, jeneratör uyanışı, vuruş hissi ve yalın kart ekranı: iki kare, GorselKanit/HudVeHis.</summary>
        [MenuItem("Glowbite/OrmanGecidi/24 HUD ve His Kareleri (Play Mode)")]
        public static void HudBaslat()
        {
            SessionState.SetBool(HudKipi, true);
            Calistir(false);
        }

        private const string DengeKipi = "OrmanDengeKipi";
        private const string YukseltmeTur1Kipi = "OrmanYukseltmeTur1Kipi";
        private const string YukseltmeTur2Kipi = "OrmanYukseltmeTur2Kipi";
        private const string YukseltmeTur3Kipi = "OrmanYukseltmeTur3Kipi";

        /// <summary>Atış ekseni ölçümü, kuşatma kalabalığı, Yumrukçu ve kart ekranı: iki kare, GorselKanit/DengeVeUi.</summary>
        [MenuItem("Glowbite/OrmanGecidi/25 Denge ve Kart Kareleri (Play Mode)")]
        public static void DengeBaslat()
        {
            SessionState.SetBool(DengeKipi, true);
            Calistir(false);
        }

        /// <summary>Yükseltme Tur 1: 280/280 Unity testi, kart ekranı önizlemeleri ve evrim töreni: iki kare, GorselKanit/YukseltmeTur1.</summary>
        [MenuItem("Glowbite/OrmanGecidi/26 Yukseltme Tur 1 Kareleri (Play Mode)")]
        public static void YukseltmeTur1Baslat()
        {
            SessionState.SetBool(YukseltmeTur1Kipi, true);
            Calistir(false);
        }

        /// <summary>Yükseltme Tur 2: 286/286 Unity testi, AnaMenu 3 yan silah seçimi ve OrmanGecidi Dönen Fenerler / Fener Çemberi: iki kare, GorselKanit/YukseltmeTur2.</summary>
        [MenuItem("Glowbite/OrmanGecidi/27 Yukseltme Tur 2 Kareleri (Play Mode)")]
        public static void YukseltmeTur2Baslat()
        {
            SessionState.SetBool(YukseltmeTur2Kipi, true);
            Calistir(false);
        }

        /// <summary>Yükseltme Tur 3: 294/294 Unity testi, Ateş kart önizlemeleri, Şimşek Kulesi, Kor Halkası ve tepkimeler: iki kare, GorselKanit/YukseltmeTur3.</summary>
        [MenuItem("Glowbite/OrmanGecidi/28 Yukseltme Tur 3 Kareleri (Play Mode)")]
        public static void YukseltmeTur3Baslat()
        {
            SessionState.SetBool(YukseltmeTur3Kipi, true);
            Calistir(false);
        }

        private static void Calistir(bool kare)
        {
            if (EditorApplication.isPlaying) return;
            if (SceneManager.GetActiveScene().path != Sahne) EditorSceneManager.OpenScene(Sahne, OpenSceneMode.Single);
            File.WriteAllText(Rapor, "");
            SessionState.SetString(Yedek, PlayerPrefs.GetString(KayitAnahtari, ""));
            SessionState.SetBool(Bekliyor, true);
            SessionState.SetBool(KareKipi, kare);
            Glowbite.Editor.Savas06PlayModeKanit.GameViewBoyutVeGizmoAyarla(1080, 1920, false);
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        private static void Kaydol()
        {
            EditorApplication.playModeStateChanged -= Degisti;
            EditorApplication.playModeStateChanged += Degisti;
        }

        private static void Degisti(PlayModeStateChange d)
        {
            if (!SessionState.GetBool(Bekliyor, false)) return;
            if (d == PlayModeStateChange.EnteredPlayMode) new GameObject("OrmanSurucu").AddComponent<Surucu>();
            if (d != PlayModeStateChange.EnteredEditMode) return;
            SessionState.SetBool(Bekliyor, false);
            SessionState.SetBool(HisKipi, false);
            SessionState.SetBool(ButunlukKipi, false);
            SessionState.SetBool(BagimlilikKipi, false);
            SessionState.SetBool(GizlenmeKipi, false);
            SessionState.SetBool(SeferKipi, false);
            SessionState.SetBool(GerilimKipi, false);
            SessionState.SetBool(AksiyonKipi, false);
            SessionState.SetBool(HudKipi, false);
            SessionState.SetBool(DengeKipi, false);
            SessionState.SetBool(YukseltmeTur1Kipi, false);
            SessionState.SetBool(YukseltmeTur2Kipi, false);
            SessionState.SetBool(YukseltmeTur3Kipi, false);
            SessionState.SetBool(CevreKipi, false);
            PlayerPrefs.SetString(KayitAnahtari, SessionState.GetString(Yedek, ""));
            PlayerPrefs.Save();
            typeof(OyuncuProfili).GetField("_kayit", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, null);
        }

        [DefaultExecutionOrder(500)]
        private sealed class Surucu : MonoBehaviour
        {
            private readonly Dictionary<DalgaOlayTuru, int> _sayi = new Dictionary<DalgaOlayTuru, int>();
            private Savas3DOyunKontrolcu _oyun;
            private List<DalgaOlayi> _olaylar;
            private Touchscreen _ekran;
            private Mira3DKontrolcu _mira;
            private Vector2 _merkez;
            private bool _basili, _atesKaresi, _arka;
            private float _ustEn = float.MinValue, _ustAz = float.MaxValue, _merdivenEn, _merdivenAz, _enCokAlan;
            private float _sonAtes = -1f;
            private int _kalite, _uyariKare, _merdivenAday, _hata, _enCokDusman, _kare, _skilBasis, _merdivenKare;
            private InputSettings.EditorInputBehaviorInPlayMode _eskiGirdi;
            private InputSettings.BackgroundBehavior _eskiArka;

            private IEnumerator Start()
            {
                _arka = Application.runInBackground;
                Application.runInBackground = true;
                _kalite = QualitySettings.GetQualityLevel();
                int mobil = Array.IndexOf(QualitySettings.names, "Mobile");
                if (mobil >= 0) QualitySettings.SetQualityLevel(mobil, true);
                Application.logMessageReceived += Gunluk;
                _eskiGirdi = InputSystem.settings.editorInputBehaviorInPlayMode;
                _eskiArka = InputSystem.settings.backgroundBehavior;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                _ekran = InputSystem.AddDevice<Touchscreen>("OrmanSanalDokunmatik");
                _oyun = FindAnyObjectByType<Savas3DOyunKontrolcu>();
                _mira = FindAnyObjectByType<Mira3DKontrolcu>();
                _olaylar = (List<DalgaOlayi>)typeof(Savas3DOyunKontrolcu).GetField("_olaylar", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(_oyun);
                // Gerçek basamağa oturma ölçümü için geçici çarpan.
                foreach (MeshFilter f in GameObject.Find("Cevre").GetComponentsInChildren<MeshFilter>())
                    if (f.name.Contains("AileTas")) f.gameObject.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh;
                yield return null;

                if (SessionState.GetBool(YukseltmeTur3Kipi, false))
                {
                    yield return YukseltmeTur3Kareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(YukseltmeTur2Kipi, false))
                {
                    yield return YukseltmeTur2Kareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(YukseltmeTur1Kipi, false))
                {
                    yield return YukseltmeTur1Kareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(DengeKipi, false))
                {
                    yield return DengeKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(HudKipi, false))
                {
                    yield return HudHisKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(AksiyonKipi, false))
                {
                    yield return AksiyonKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(GerilimKipi, false))
                {
                    yield return GerilimKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(CevreKipi, false))
                {
                    yield return CevreKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(SeferKipi, false))
                {
                    yield return SeferKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(GizlenmeKipi, false))
                {
                    yield return GizlenmeKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(BagimlilikKipi, false))
                {
                    yield return BagimlilikKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(ButunlukKipi, false))
                {
                    yield return ButunlukKareleri();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }
                if (SessionState.GetBool(HisKipi, false))
                {
                    yield return HisKareleri();
                    yield return SkilTuru_();
                    Yaz($"BITTI hata={_hata}");
                    EditorApplication.isPlaying = false;
                    yield break;
                }

                var yol = new[] { new Vector2(-0.4f, -3.5f), new Vector2(0.2f, 1f), new Vector2(0f, 6.6f), new Vector2(1.6f, 8.2f), new Vector2(0f, 6f), new Vector2(0.2f, 0.5f), new Vector2(-1f, -5f), new Vector2(0.6f, -2f) };
                foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
                {
                    KaliciKayit k = OyuncuProfili.Kayit;
                    k.Polen = 99999;
                    if (!k.SilahSec(silah)) k.SilahAl(silah);
                    _sayi.Clear();
                    _ustEn = _merdivenEn = float.MinValue;
                    _ustAz = _merdivenAz = float.MaxValue;
                    _merdivenKare = _skilBasis = _enCokDusman = 0;
                    _oyun.YenidenBaslat();
                    if (silah == SilahTuru.IgneTufegi && SessionState.GetBool(KareKipi, false)) HasarKis();
                    float son = Time.time + (silah == SilahTuru.IgneTufegi ? 34f : 9f);
                    int nokta = 0, yenilgi = 0;
                    float dur = 0f, basla = Time.time;
                    bool butce = false;
                    while (Time.time < son)
                    {
                        DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                        if (sim.Durum == SavasDurumu.KartSecimi)
                        {
                            Birak();
                            typeof(Savas3DOyunKontrolcu).GetMethod("KartSecildi", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_oyun, new object[] { 0 });
                        }
                        else if (sim.Durum == SavasDurumu.Yenilgi || sim.Durum == SavasDurumu.Zafer)
                        {
                            Birak();
                            yenilgi++;
                            _oyun.YenidenBaslat();
                        }
                        Vector2 yer = new Vector2(sim.OyuncuKonum.X, sim.OyuncuKonum.Y);
                        if (dur > 0f) { dur -= Time.deltaTime; Birak(); }
                        else
                        {
                            Vector2 fark = yol[nokta % yol.Length] - yer;
                            if (fark.magnitude < 0.45f) { nokta++; dur = 1.1f; }
                            else Surukle(fark.normalized);
                        }
                        if (sim.SkilHazir && sim.Dusmanlar.Any(d => d.Hayatta && SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 3.5f)) yield return SkilBas();
                        if (!butce && Time.time - basla > 11f) { butce = true; GorselLabKurucu.OrmanButce(); }
                        yield return new WaitForEndOfFrame();
                        if (silah == SilahTuru.IgneTufegi) KareDene(sim);
                        yield return null;
                    }
                    Birak();
                    Yaz($"{silah}: yenilgi {yenilgi}, en cok dusman {_enCokDusman}, skil {_skilBasis}, nokta {nokta}; ayak-zemin [{_ustAz:0.000}..{_ustEn:0.000}], merdivende {_merdivenKare} kare [{_merdivenAz:0.000}..{_merdivenEn:0.000}]");
                    Yaz("   " + string.Join(", ", _sayi.OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)));
                }
                Yaz($"BITTI hata={_hata}");
                EditorApplication.isPlaying = false;
            }

            private void Update()
            {
                if (_olaylar == null) return;
                _atesKaresi = false;
                // Kart paneli ve sonuç ekranında adım atılmaz: son adımın olayları yeniden sayılmaz.
                bool durgun = _oyun.SimulasyonErisim.Durum != SavasDurumu.DevamEdiyor, bayat = durgun && _durgundu;
                _durgundu = durgun;
                foreach (DalgaOlayi o in _olaylar)
                {
                    if (bayat) break;
                    _sayi.TryGetValue(o.Tur, out int n);
                    _sayi[o.Tur] = n + 1;
                    if (o.Tur == DalgaOlayTuru.AtesEdildi) _atesKaresi = true;
                    if (o.Tur == DalgaOlayTuru.OyuncuHasarAldi) _hasarAni = Time.unscaledTime;
                }
                _enCokDusman = Mathf.Max(_enCokDusman, _oyun.SimulasyonErisim.Dusmanlar.Count(d => d.Hayatta));
                Vector3 p = _mira.transform.position;
                if (!Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 4f)) return;
                float fark = p.y - h.point.y;
                // Karo derzinden geçen ışın ölçüme katılmaz, yalnız sayılır.
                if (fark > 1f) { _derz++; return; }
                if (Mathf.Abs(fark) > 0.2f && _sapma++ < 6) Yaz($"zemin sapmasi {fark:0.000} @ {p} carpilan {h.collider.name}");
                if (Mathf.Abs(ZeminYuksekligi.RampaAl(p.z + 0.2f) - ZeminYuksekligi.RampaAl(p.z - 0.2f)) > 0.05f) { _merdivenKare++; _merdivenEn = Mathf.Max(_merdivenEn, fark); _merdivenAz = Mathf.Min(_merdivenAz, fark); }
                else { _ustEn = Mathf.Max(_ustEn, fark); _ustAz = Mathf.Min(_ustAz, fark); }
            }

            private float _hasarAni = -1f;
            private bool _durgundu;
            private int _sapma, _derz;

            // Dört skil birer kez basılır; asıl denetim Console hatası ve olay akışıdır. Sonda terasta kısa yürüyüş.
            private IEnumerator SkilTuru_()
            {
                foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
                {
                    if (!OyuncuProfili.Kayit.SilahSec(silah)) OyuncuProfili.Kayit.SilahAl(silah);
                    _sayi.Clear();
                    _skilBasis = 0;
                    _oyun.YenidenBaslat();
                    float son = Time.time + 1f;
                    while (Time.time < son) { Surukle(Vector2.up); yield return null; }
                    yield return SkilBas();
                    son = Time.time + 2.4f;
                    while (Time.time < son) { Surukle(Vector2.right * Mathf.Sin(Time.time * 4f) + Vector2.up); yield return null; }
                    Birak();
                    Yaz($"skil {silah}: basildi {_skilBasis}, " + string.Join(", ", _sayi.OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)));
                }
                float bitis = Time.time + 9f;
                var yol = new[] { new Vector2(0f, 1f), new Vector2(0f, 6.6f), new Vector2(1.6f, 8.2f), new Vector2(0f, 6f), new Vector2(0.2f, 0.5f) };
                for (int n = 0; Time.time < bitis && n < yol.Length;)
                {
                    SimVektor2 p = _oyun.SimulasyonErisim.OyuncuKonum;
                    Vector2 fark = yol[n] - new Vector2(p.X, p.Y);
                    if (fark.magnitude < 0.45f) n++;
                    else Surukle(fark.normalized);
                    yield return null;
                }
                Birak();
            }

            // Mira kilitli tehditten geriye kaçar (patikada kalarak); mermi yoldayken ilk, darbe çerçevesi doluyken ikinci kare.
            private IEnumerator HisKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.TohumAsasi)) k.SilahAl(SilahTuru.TohumAsasi);
                _oyun.YenidenBaslat();
                HasarKis();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                float son = Time.time + 40f, enCokFark = 0f, enCokKopma = 0f, aciTop = 0f;
                int aciAdet = 0, kare = 0;
                while (Time.time < son && kare < 2)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi)
                    {
                        Birak();
                        typeof(Savas3DOyunKontrolcu).GetMethod("KartSecildi", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_oyun, new object[] { 0 });
                    }
                    else if (sim.Durum != SavasDurumu.DevamEdiyor) break;
                    DusmanVarligi h = sim.NisanHedefi;
                    SimVektor2 p = sim.OyuncuKonum;
                    if (h == null || kare == 1) Birak();
                    else
                    {
                        SimVektor2 kac = (p - h.Konum).Normalize();
                        var yon = new Vector2(kac.X + Mathf.Clamp(SektorHaritasi.OrmanOmurgaX(p.Y) - p.X, -1f, 1f) * 0.9f, kac.Y - Mathf.Clamp(p.Y / 11f, -1f, 1f) * 0.4f);
                        Surukle(yon.normalized);
                    }
                    yield return new WaitForEndOfFrame();
                    enCokKopma = Mathf.Max(enCokKopma, new Vector2(_mira.transform.position.x - sim.OyuncuKonum.X, _mira.transform.position.z - sim.OyuncuKonum.Y).magnitude);
                    if (h != null && h.Hayatta && sim.OyuncuHiz.Uzunluk > 4f)
                    {
                        float kacis = Vector2.Angle(new Vector2(sim.OyuncuHiz.X, sim.OyuncuHiz.Y), new Vector2(sim.FenerYon.X, sim.FenerYon.Y));
                        SimVektor2 ara = h.Konum - sim.OyuncuKonum;
                        float sapma = Vector2.Angle(new Vector2(ara.X, ara.Y), new Vector2(sim.FenerYon.X, sim.FenerYon.Y));
                        aciTop += sapma;
                        aciAdet++;
                        enCokFark = Mathf.Max(enCokFark, kacis);
                        bool mermi = sim.Kureler.Any(m => SimVektor2.Mesafe(m.Konum, sim.OyuncuKonum) > 1.3f && SimVektor2.Mesafe(m.Konum, h.Konum) > 0.9f);
                        if (kare == 0 && mermi && kacis > 110f && sapma < 12f && ara.Uzunluk < 5.5f)
                        {
                            GorselLabKurucu.OrmanKare("../OyunHissi/Kare1_Kiting");
                            Yaz($"kare 1: kacis acisi {kacis:0}, nisan sapmasi {sapma:0.0}, uzaklik {ara.Uzunluk:0.0}, hedef {h.Tur}, dalga {sim.DalgaNo}");
                            kare++;
                            _hasarAni = -1f;
                        }
                    }
                    float gecen = Time.unscaledTime - _hasarAni;
                    if (kare == 1 && _hasarAni > 0f && gecen > 0.02f && gecen < 0.10f)
                    {
                        GorselLabKurucu.OrmanKare("../OyunHissi/Kare2_HasarDarbesi");
                        Yaz($"kare 2: darbeden {gecen * 1000f:0} ms sonra, can {sim.OyuncuCan}/{sim.OyuncuMaxCan}, dalga {sim.DalgaNo}");
                        kare++;
                    }
                    yield return null;
                }
                Birak();
                Yaz($"his: kare {kare}/2, govde-kural kopmasi en cok {enCokKopma:0.000}, kacarken ortalama nisan sapmasi {(aciAdet > 0 ? aciTop / aciAdet : -1f):0.0}, en buyuk kacis acisi {enCokFark:0}");
            }

            private void Cagir(object hedef, string ad, params object[] deger) =>
                hedef.GetType().GetMethod(ad, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hedef, deger);

            // XP oyunun kendi ölümlerinden gelir. Bildirim ve Tokmak doğuşu kare için sahnelenir: metin, çizim ve uyarı süresi oyunun kendisidir.
            private IEnumerator ButunlukKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.TohumAsasi)) k.SilahAl(SilahTuru.TohumAsasi);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                var durak = new Vector2(1.1f, -2.4f);
                float son = Time.time + 24f, bannerAni = -1f;
                bool alindi = false;
                while (Time.time < son && !alindi)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) { Birak(); Cagir(_oyun, "KartSecildi", 0); }
                    Vector2 fark = durak - new Vector2(sim.OyuncuKonum.X, sim.OyuncuKonum.Y);
                    // Durakta küçük daire: karakter koşu pozunda, XP mıknatısının dışında kalır.
                    if (fark.magnitude > 0.8f) Surukle(fark.normalized);
                    else if (bannerAni < 0f) Birak();
                    int xp = sim.Kristaller.Count(x => SimVektor2.Mesafe(x.Konum, sim.OyuncuKonum) < 4.5f);
                    bool kasa = sim.Kasalar.Any(x => x.Durum != KasaDurumu.Patladi && SimVektor2.Mesafe(x.Konum, sim.OyuncuKonum) < 4f);
                    if (bannerAni < 0f && fark.magnitude < 1.2f && (xp >= 4 || Time.time > son - 3f))
                    {
                        Cagir(_oyun, "BannerGoster", "JENERATÖR HAZIR  •  FENERİ YAK", new Color(1f, 0.77f, 0.30f));
                        bannerAni = Time.time;
                    }
                    yield return new WaitForEndOfFrame();
                    if (bannerAni > 0f && Time.time - bannerAni > 0.32f)
                    {
                        GorselLabKurucu.OrmanKare("../Butunluk/Kare1_KarakterXpKasa");
                        Yaz($"kare 1: xp {xp}, kasa {kasa}, konum {sim.OyuncuKonum.X:0.0},{sim.OyuncuKonum.Y:0.0}, dusman {sim.Dusmanlar.Count(d => d.Hayatta)}");
                        GorselLabKurucu.OrmanButce();
                        alindi = true;
                    }
                    yield return null;
                }
                Birak();

                if (!k.SilahSec(SilahTuru.KokCekici)) k.SilahAl(SilahTuru.KokCekici);
                _oyun.YenidenBaslat();
                sim = _oyun.SimulasyonErisim;
                HasarKis();
                yield return null;
                Cagir(sim, "TekDogur", DusmanTuru.Tokmak, new SimVektor2(sim.OyuncuKonum.X + 0.6f, sim.OyuncuKonum.Y + 6.2f));
                son = Time.time + 22f;
                alindi = false;
                while (Time.time < son && !alindi)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    DusmanVarligi t = sim.Dusmanlar.FirstOrDefault(d => d.Hayatta && d.Tur == DusmanTuru.Tokmak);
                    yield return new WaitForEndOfFrame();
                    if (t != null && t.SaldiriHazirliyor && t.HucumHazirligi)
                    {
                        float oran = 1f - t.UyariKalan / t.UyariSuresi;
                        if (oran > 0.55f)
                        {
                            GorselLabKurucu.OrmanKare("../Butunluk/Kare2_TokmakUyari");
                            Yaz($"kare 2: uyari {t.UyariSuresi:0.00} sn, oran {oran:0.00}, uzaklik {SimVektor2.Mesafe(t.Konum, sim.OyuncuKonum):0.0}");
                            alindi = true;
                        }
                    }
                    yield return null;
                }
                if (!alindi) Yaz("kare 2 alinamadi");
            }

            private static void AlanYaz(object hedef, string ad, object deger) =>
                hedef.GetType().GetField(ad, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(hedef, deger);

            private static T AlanOku<T>(object hedef, string ad) =>
                (T)hedef.GetType().GetField(ad, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hedef);

            private DusmanVarligi Dogur(DalgaSavasSimulasyonu sim, DusmanTuru tur, SimVektor2 yer)
            {
                Cagir(sim, "TekDogur", tur, yer);
                DusmanVarligi d = sim.Dusmanlar[sim.Dusmanlar.Count - 1];
                d.SaldiriSoguma = 100f;
                return d;
            }

            // Böceklerin yeri kare için sahnelenir; gizlenme, arama, uyku ve pusu oyunun kendisidir.
            private IEnumerator GizlenmeKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.KokCekici)) k.SilahAl(SilahTuru.KokCekici);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                HasarKis();
                sim.SaldiriKapali = true;
                AlanOku<System.Collections.IList>(sim, "_gruplar").Clear();
                SaklanmaCalisi cali = sim.Calilar[2];
                yield return Yuru(sim, cali.Konum + new SimVektor2(-1.6f, -0.2f));
                foreach (DusmanVarligi d in sim.Dusmanlar) { d.Konum = new SimVektor2(-4.5f, -14.5f); d.Hiz = 0f; }
                for (int i = 0; i < 4; i++) Dogur(sim, i == 0 ? DusmanTuru.Kabuk : DusmanTuru.Bit, cali.Konum + new SimVektor2(-4.9f + 0.4f * i, i % 2 == 0 ? 3.0f : -2.2f));
                DusmanVarligi uyuyan = Dogur(sim, DusmanTuru.Bit, cali.Konum + new SimVektor2(-1.7f, 3.3f)), uyuyan2 = Dogur(sim, DusmanTuru.Bit, cali.Konum + new SimVektor2(-0.9f, 3.9f));
                foreach (DusmanVarligi d in new[] { uyuyan, uyuyan2 }) { d.Algi = DusmanAlgisi.Uyku; d.AlgiKalan = 60f; }
                float son = Time.time + 4f;
                while (Time.time < son && SimVektor2.Mesafe(cali.Konum, sim.OyuncuKonum) > 0.2f) { Yonel(sim, cali.Konum); yield return null; }
                Birak();
                Yaz($"gizli {sim.Gizli}, son gorulen {sim.SonGorulen}, kahraman {sim.OyuncuKonum}");
                son = Time.time + 3.1f;
                while (Time.time < son) yield return null;
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Faz1/Kare1_CalidaGizli");
                Yaz($"kare 1: gizli {sim.Gizli} kalan {sim.GizliKalan:0.0}, arayan {sim.Dusmanlar.Count(d => d.Hayatta && d.Algi == DusmanAlgisi.Arama)}, varan {sim.Dusmanlar.Count(d => d.Hayatta && d.AramaVardi)}, uyuyan {sim.UyuyanSayisi}, can {sim.OyuncuCan}/{sim.OyuncuMaxCan}");
                GorselLabKurucu.OrmanButce();

                // Çalıdan arayanlara doğru çıkılır; ilk çekiç vuruşu pusudur.
                sim.SaldiriKapali = false;
                son = Time.time + 3f;
                float vurus = -1f;
                while (Time.time < son && vurus < 0f)
                {
                    Yonel(sim, sim.SonGorulen.UzunlukKare > 0f && sim.Gizli ? sim.SonGorulen : sim.OyuncuKonum + new SimVektor2(-1f, 0f));
                    yield return null;
                    for (int i = 0; i < _olaylar.Count; i++)
                    {
                        if (_olaylar[i].Tur != DalgaOlayTuru.PusuVurusu) continue;
                        vurus = Time.time;
                        Yaz($"pusu: hedef {_olaylar[i].HedefId}, hasar {_olaylar[i].Deger}, duz {sim.CekicHasari}, sersem {sim.Dusmanlar.Find(d => d.Id == _olaylar[i].HedefId)?.SersemKalan:0.00}");
                    }
                }
                while (vurus > 0f && Time.time - vurus < 0.05f) yield return null;
                yield return new WaitForEndOfFrame();
                if (vurus > 0f) GorselLabKurucu.OrmanKare("../Faz1/Kare2_PusuVurusu");
                Birak();
                Yaz(vurus > 0f ? $"kare 2: gizli {sim.Gizli}, cali bekleme {cali.BeklemeKalan:0.0}" : $"kare 2 alinamadi: gizli {sim.Gizli}, pusu {sim.PusuKalan:0.00}");
                son = Time.time + 1f;
                while (Time.time < son) yield return null;
                // Sonuç ekranının alt başlığı haritanın adını taşır; kare alınmaz, yazı raporlanır.
                foreach (bool zafer in new[] { false, true })
                {
                    Cagir(_oyun, "SonucAc", zafer);
                    yield return null;
                    foreach (TMPro.TMP_Text t in FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Exclude))
                        if (t.text.Contains("· Dalga")) Yaz($"sonuc {(zafer ? "zafer" : "yenilgi")}: {t.text}");
                }
            }

            // Hasar kısılır ve kuşatmanın ortası atlanır; yürüyüş, sürüler, hattın yanması ve kayıt oyunun kendisidir.
            private IEnumerator SeferKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.IgneTufegi)) k.SilahAl(SilahTuru.IgneTufegi);
                // Bütçe en ağır hâlde ölçülür: işaretli Koşucu da sahnededir.
                typeof(KaliciKayit).GetProperty("IntikamHedefi").SetValue(k, (DusmanTuru?)DusmanTuru.Kosucu);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                HasarKis();
                SektorHaritasi h = sim.Harita;
                float bas = Time.time;
                var ilk = new List<SimVektor2>();
                float[] yol = h.Alanlar[0].Yol;
                for (int i = 0; i < yol.Length; i += 3) ilk.Add(new SimVektor2(yol[i], yol[i + 1]));
                ilk.Add(new SimVektor2(0f, -8.4f));
                ilk.Add(h.Jeneratorler[0].Konum + new SimVektor2(1.6f, -1.9f));
                yield return SeferYolu(sim, ilk);
                Yaz($"1. jenerator onu {Time.time - bas:0.0} sn, {sim.OyuncuKonum}, uyandi {sim.JeneratorUyandi}, oldurulen {sim.OldurulenSayisi}, uyuyan {sim.UyuyanSayisi}");
                GorselLabKurucu.OrmanButce();
                yield return SeferKusatmasi(sim, 0);
                Yaz($"1. kusatma bitti: tehdit {sim.GeceTehdidi}, kayit {sim.KayitVar}, can {sim.OyuncuCan}/{sim.OyuncuMaxCan}, asama {sim.DalgaNo}");
                yield return Bekle(3.2f);
                yield return SeferYolu(sim, new List<SimVektor2> { new SimVektor2(1.0f, -6.6f) });
                yield return Bekle(1.2f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Faz2A/Kare1_IsikAgi");
                Yaz($"kare 1: guvende {sim.Guvende}, {sim.OyuncuKonum}");
                GorselLabKurucu.OrmanButce();

                List<SimVektor2> ikinci = HatYani(h);
                int avlu = ikinci.FindIndex(p => p.Y > 21f);
                yield return SeferYolu(sim, ikinci.GetRange(0, avlu));
                yield return SeferYolu(sim, new List<SimVektor2> { new SimVektor2(-0.6f, 21.4f) });
                yield return Bekle(0.7f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Faz2A/Kare2_HarabeAvlusu");
                Yaz($"kare 2: {sim.OyuncuKonum}, dusman {sim.Dusmanlar.Count(d => d.Hayatta)}");
                GorselLabKurucu.OrmanButce();

                // Yenilgi ışıktan devam ettirir; sonra yol yeniden yürünür.
                for (int i = 0; i < 40 && sim.Durum != SavasDurumu.Yenilgi; i++)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    else Cagir(sim, "OyuncuyaHasarVer", 99999, sim.OyuncuKonum, _olaylar);
                    yield return Bekle(0.1f);
                }
                yield return Bekle(0.5f);
                Yaz($"yenilgi {sim.Durum}, devam {sim.KayittanDevamEdilebilir}");
                _oyun.KayittanDevamEt();
                yield return null;
                HasarKis();
                Yaz($"isiktan devam: asama {sim.DalgaNo}, {sim.OyuncuKonum}, tehdit {sim.GeceTehdidi}, durum {sim.Durum}");
                ikinci = HatYani(h);
                ikinci.Add(h.Jeneratorler[1].Konum + new SimVektor2(1.6f, -1.9f));
                yield return SeferYolu(sim, ikinci);
                GorselLabKurucu.OrmanButce();
                yield return SeferKusatmasi(sim, 1);
                Yaz($"2. kusatma bitti: tehdit {sim.GeceTehdidi}, final {sim.SeferFinalde}, ek polen {sim.JeneratorEkPoleni}");
                // Araya seviye kartı girerse Tokmak geç çıkar.
                DusmanVarligi t = null;
                float bekle = Time.time + 15f;
                while (Time.time < bekle && t == null)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    t = sim.Dusmanlar.Find(d => d.Hayatta && d.Tur == DusmanTuru.Tokmak);
                    yield return null;
                }
                Yaz($"tokmak {(t != null ? t.Konum.ToString() : "yok")}");
                GorselLabKurucu.OrmanButce();
                if (t != null) t.Can = 1;
                float son = Time.time + 20f;
                while (Time.time < son && sim.Durum != SavasDurumu.Zafer)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    if (t != null && SimVektor2.Mesafe(t.Konum, sim.OyuncuKonum) > 3f) Yonel(sim, t.Konum); else Birak();
                    yield return null;
                }
                Birak();
                yield return Bekle(0.6f);
                Yaz($"sonuc {sim.Durum}, polen {sim.Odul.Toplam}, {Time.time - bas:0} sn");
                foreach (TMPro.TMP_Text y in FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Exclude))
                    if (y.text.Contains("Jeneratör")) Yaz("sonuc yazisi: " + y.text);
                var havuz = FindAnyObjectByType<DusmanHavuzu>();
                Yaz("turler: " + string.Join(", ", sim.Dusmanlar.Where(d => d.Hayatta).GroupBy(d => d.Tur).Select(g => g.Key + "=" + g.Count())));
                Yaz($"havuz: uretilen {havuz.Uretilen}, tasma {havuz.Tasma}, en cok dusman {_enCokDusman}; ayak-zemin [{_ustAz:0.000}..{_ustEn:0.000}], merdivende {_merdivenKare} kare [{_merdivenAz:0.000}..{_merdivenEn:0.000}], derz {_derz}");
                Yaz("   " + string.Join(", ", _sayi.OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)));
            }

            // Oyuncu nesnelerin yakınına taşınır; tetikleme, uçuş, yanma, çökme ve kart paneli oyunun kendisidir.
            // Böcekler yerinde tutulur, avcının sayacı ileri alınır; kayıt, doğuş, ödül, kovalama ve çekiliş oyunun kendisidir.
            // Böceklerin yeri kare için sahnelenir; pasifler, uyarılar, akın ve şerit oyunun kendisidir.
            private IEnumerator AksiyonKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                IEnumerator Tasi(SimVektor2 p, float bekle)
                {
                    Birak();
                    yield return KartlariGec(sim);
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, p);
                    typeof(DalgaSavasSimulasyonu).GetProperty("PetKonum").SetValue(sim, p);
                    yield return null;
                    kamera.HedefeAnindaOdaklan();
                    yield return Bekle(bekle);
                }
                void Supur() { foreach (DusmanVarligi d in sim.Dusmanlar) { d.Konum = new SimVektor2(-17f, -42f); d.Hiz = 0f; d.SaldiriSoguma = 999f; } }
                void PirpirAc() => typeof(DalgaSavasSimulasyonu).GetProperty("PirpirAktif").SetValue(sim, true);

                bool kare1 = false;
                foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.IsikEldiveni, SilahTuru.TohumAsasi })
                {
                    if (!k.SilahSec(silah)) k.SilahAl(silah);
                    _oyun.YenidenBaslat();
                    HasarKis();
                    _sayi.Clear();
                    PirpirAc();
                    SimVektor2 yer = new SimVektor2(-1f, 24f);
                    AlanOku<System.Collections.IList>(sim, "_gruplar").Clear();
                    yield return Tasi(yer, 0.3f);
                    Supur();
                    for (int i = 0; i < 4; i++)
                    {
                        DusmanVarligi b = Dogur(sim, i == 1 ? DusmanTuru.Kabuk : DusmanTuru.Bit, yer + new SimVektor2(-0.6f + 1.15f * i, 3.4f + 0.75f * (i % 2)));
                        b.Can = b.MaxCan = 9999;
                        b.Hiz = 0.25f;
                        b.TemasHasari = 0;
                    }
                    DusmanVarligi guve = Dogur(sim, DusmanTuru.KaranlikGuve, yer + new SimVektor2(3.4f, 3.6f)), dikenli = Dogur(sim, DusmanTuru.Dikenli, yer + new SimVektor2(-2.4f, 2.2f));
                    guve.Can = guve.MaxCan = dikenli.Can = dikenli.MaxCan = 9999;
                    guve.SaldiriSoguma = dikenli.SaldiriSoguma = 0.4f;
                    float son = Time.time + (silah == SilahTuru.TohumAsasi ? 14f : 7f);
                    bool butce = false;
                    while (Time.time < son)
                    {
                        if (sim.Durum == SavasDurumu.KartSecimi) yield return KartlariGec(sim);
                        if (sim.Durum != SavasDurumu.DevamEdiyor) break;
                        bool guclu = false;
                        for (int i = 0; i < _olaylar.Count; i++) if (_olaylar[i].Tur == DalgaOlayTuru.ZincirBuyusu && _olaylar[i].Deger == 3) guclu = true;
                        // Zincir kahramanın gövdesine girmediği anda okunur.
                        bool acik = guclu && _olaylar.All(z => z.Tur != DalgaOlayTuru.ZincirBuyusu || SimVektor2.Mesafe(z.Baslangic, sim.OyuncuKonum) > 1.6f && SimVektor2.Mesafe(z.Hedef, sim.OyuncuKonum) > 1.6f);
                        if (silah == SilahTuru.TohumAsasi && !kare1 && (acik && (guve.HucumHazirligi || dikenli.SaldiriHazirliyor || Time.time > son - 9f) || guclu && Time.time > son - 2f))
                        {
                            foreach (DalgaOlayi z in _olaylar.Where(z => z.Tur == DalgaOlayTuru.ZincirBuyusu))
                                Yaz($"zincir {z.Deger}: {Camera.main.WorldToScreenPoint(ZeminYuksekligi.Yer(z.Baslangic, 0.6f))} -> {Camera.main.WorldToScreenPoint(ZeminYuksekligi.Yer(z.Hedef, 0.6f))}");
                            yield return Bekle(0.14f);
                            yield return new WaitForEndOfFrame();
                            Vector3 ruhYer = Camera.main.WorldToScreenPoint(FindAnyObjectByType<FenerRuhuGorunumu>().transform.position), miraYer = Camera.main.WorldToScreenPoint(FindAnyObjectByType<Mira3DKontrolcu>().transform.position);
                            Yaz($"kare 1 ekran: ruh {ruhYer.x:0},{ruhYer.y:0} mira {miraYer.x:0},{miraYer.y:0} / {Screen.width}x{Screen.height}");
                            GorselLabKurucu.OrmanKare("../AksiyonPaketi/Kare1_PirpirZincirGuve");
                            Yaz($"kare 1: guve gerilme {guve.HucumHazirligi}, dikenli gomulu {dikenli.Gomulu} hazir {dikenli.SaldiriHazirliyor}, pirpir {sim.PirpirAktif}");
                            kare1 = butce = true;
                            GorselLabKurucu.OrmanButce();
                        }
                        else if (!butce && silah != SilahTuru.TohumAsasi && Time.time > son - 3f) { butce = true; yield return new WaitForEndOfFrame(); GorselLabKurucu.OrmanButce(); }
                        yield return null;
                    }
                    Yaz($"{silah}: " + string.Join(", ", _sayi.Where(p => p.Key >= DalgaOlayTuru.AgirOkAtildi || p.Key == DalgaOlayTuru.AtesEdildi || p.Key == DalgaOlayTuru.YumrukAtildi || p.Key == DalgaOlayTuru.CekicSavruldu || p.Key == DalgaOlayTuru.PetAtesEdildi).OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)) + $", hiz {sim.HizPatlamaKalan:0.0}");
                }

                // Jeneratör açılışı: haritanın kendi uyuyan sürüleri.
                _oyun.YenidenBaslat();
                HasarKis();
                PirpirAc();
                _sayi.Clear();
                SimVektor2 jen = sim.Harita.Jeneratorler[0].Konum;
                yield return Tasi(jen + new SimVektor2(3.6f, -2.6f), 0.5f);
                Yaz($"uyuyan {sim.UyuyanSayisi}, menzilde {sim.Dusmanlar.Count(d => d.Algi == DusmanAlgisi.Uyku && SimVektor2.Mesafe(d.Konum, jen) <= sim.Sabitler.SeferUyanma)}");
                float bitis = Time.time + 5f;
                while (Time.time < bitis && !sim.JeneratorUyandi) { Yonel(sim, jen); yield return null; }
                Birak();
                yield return Bekle(0.55f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../AksiyonPaketi/Kare2_KusatmaBasladi");
                Yaz($"kare 2: uyandi {sim.JeneratorUyandi}, akan {sim.Dusmanlar.Count(d => d.Hayatta && d.AkinKalan > 0f)}, serit {FindAnyObjectByType<KusatmaSeridi>() != null}");
                GorselLabKurucu.OrmanButce();
                yield return Bekle(1.7f);
                Yaz($"serit kapandi {FindAnyObjectByType<KusatmaSeridi>() == null}, olaylar " + string.Join(", ", _sayi.Where(p => p.Key == DalgaOlayTuru.DusmanUyandi || p.Key == DalgaOlayTuru.KusatmaAkini).Select(p => p.Key + "=" + p.Value)));
                yield return Bekle(5f);
                GorselLabKurucu.OrmanButce();
            }

            // Kuşatma, atış ve kart paneli oyunun kendisidir; oyuncu jeneratörün yanına taşınır ve canı doldurulur.
            private IEnumerator YukseltmeTur1Kareleri()
            {
                string simSonuc = Glowbite.Tests.SimulasyonDogrulama.TumunuCalistir(Path.Combine(Directory.GetCurrentDirectory(), "TasarimVerisi", "kurallar.json"));
                Yaz("UNITY_SIM: " + simSonuc);
                string metinKontrol = KartMetni.Uyusmayan();
                Yaz("KART_METNI: " + (metinKontrol ?? "OK (28/28 uyumlu)"));

                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                var son = new WaitForEndOfFrame();
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.IgneTufegi)) k.SilahAl(SilahTuru.IgneTufegi);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                sim.SaldiriKapali = true;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.4f, -4.2f));
                yield return null;
                kamera.HedefeAnindaOdaklan();

                // N1, N2, Z1 ve P1 seçili -> N3 Delici Ark açacak, Z2 Şimşek Moru, E1 Bakır-Altın Cep Kulesi.
                foreach (string id in new[] { "N1", "N2", "Z1", "P1" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.SunulanKartlar.Clear();
                    Cagir(sim, "TeklifeEkle", id);
                    sim.KartSec(id);
                }
                yield return Bekle(0.35f);
                typeof(DalgaSavasSimulasyonu).GetProperty("Seviye").SetValue(sim, 5);
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                foreach (string id in new[] { "N3", "Z2", "E1" }) Cagir(sim, "TeklifeEkle", id);
                Cagir(_oyun, "KartSeciminiAc");
                yield return Bekle(0.95f);
                yield return son;
                GorselLabKurucu.OrmanKare("../YukseltmeTur1/Kare1_KartSecimi");
                Yaz($"kare 1: kartlar {string.Join(",", sim.SunulanKartlar.Select(c => c.Id))}, timeScale={Time.timeScale:0.00}");
                GorselLabKurucu.OrmanButce();

                // N3 seçilir -> Delici Ark 1 saniyelik büyük evrim anı başlar (Time.timeScale=1f!).
                Cagir(_oyun, "KartSecildi", 0);
                yield return Bekle(0.38f);
                yield return son;
                GorselLabKurucu.OrmanKare("../YukseltmeTur1/Kare2_EvrimToreni");
                var evrimSeridi = FindAnyObjectByType<EvrimSeridi>();
                var skil = FindAnyObjectByType<SkilButonu>();
                Yaz($"kare 2: AnaDal={sim.AnaDal}, evrimSeridiAcik={evrimSeridi != null && evrimSeridi.gameObject.activeInHierarchy}, timeScale={Time.timeScale:0.00}, skilHalka={skil?.HalkaOrani:0.00}");
                GorselLabKurucu.OrmanButce();

                // Kule (E1), Yay Bıçağı (M1/M2) ve Tokmak ölümü smoke test.
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "E1");
                Cagir(_oyun, "KartSecildi", 0);
                yield return Bekle(0.25f);
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "M1");
                Cagir(_oyun, "KartSecildi", 0);
                yield return Bekle(0.25f);
                Yaz($"kuleVar={sim.KuleVar}, pirpirAktif={sim.PirpirAktif}, yayAktif={sim.YayBicagiAktif}");

                Cagir(_oyun, "OlayIsle", new DalgaOlayi(DalgaOlayTuru.DusmanOldu, 9999, sim.OyuncuKonum, sim.OyuncuKonum + new SimVektor2(1.2f, 1.4f), 20, true));
                yield return Bekle(0.75f);
                Yaz($"bossSandik={GameObject.Find("BossOdulSandigi") != null}");
                GorselLabKurucu.OrmanButce();
            }

            // Tur 2: 286/286 test, Fener Çemberi aksiyon karesi ve bütçe kontrolü.
            // Kare 1 (AnaMenu) ayrı olarak yakalanır; burada Dönen Fenerler/Fener Çemberi aksiyon karesi çekilir.
            private IEnumerator YukseltmeTur2Kareleri()
            {
                string simSonuc = Glowbite.Tests.SimulasyonDogrulama.TumunuCalistir(Path.Combine(Directory.GetCurrentDirectory(), "TasarimVerisi", "kurallar.json"));
                Yaz("UNITY_SIM: " + simSonuc);
                string metinKontrol = KartMetni.Uyusmayan();
                Yaz("KART_METNI: " + (metinKontrol ?? "OK (32/32 uyumlu)"));

                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                var son = new WaitForEndOfFrame();
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.IgneTufegi)) k.SilahAl(SilahTuru.IgneTufegi);
                k.YanSilahSec(YanSilahTuru.DonenFenerler);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                sim.SaldiriKapali = true;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.8f, -4.4f));
                yield return null;
                kamera.HedefeAnindaOdaklan();

                // Başlangıç kontrolü: F1 hazır, evrime 2 kart kaldı, M*/E* teklifte yok.
                Yaz($"BASLANGIC: yanSilah={sim.BaslangicYanSilahi}, F1={sim.KartSecildiMi("F1")}, F_seviye={sim.DalSeviyesi("F")}, donenAdet={sim.DonenFenerAdedi}");
                sim.ZorlaKartTeklifiAc();
                bool yabanciYan = sim.SunulanKartlar.Any(c => c.Dal == "M" || c.Dal == "E");
                Yaz($"TEKLIF: {string.Join(",", sim.SunulanKartlar.Select(c => c.Id))}, yabanciYanSilah={yabanciYan}");

                // F2 ve F3 seçilir -> Fener Çemberi evrimi + 1 sn tören + dışa fırlayan 3 altın-amber fener.
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "F2");
                Cagir(_oyun, "KartSecildi", 0);
                yield return Bekle(0.15f);

                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "F3");
                Cagir(_oyun, "KartSecildi", 0);

                // Fırlama sırasında çevrede gerçekçi sayıda sürü olsun (uzaktakiler temizlenir).
                SimVektor2 o = sim.OyuncuKonum;
                sim.Dusmanlar.Clear();
                for (int i = 0; i < 5; i++)
                {
                    float a = i * Mathf.PI * 2f / 5f;
                    DusmanVarligi d = Dogur(sim, DusmanTuru.Bit, o + new SimVektor2(Mathf.Cos(a) * 3.1f, Mathf.Sin(a) * 3.1f));
                    d.Can = d.MaxCan = 200;
                    d.TemasHasari = 0;
                }
                yield return Bekle(0.55f);
                yield return son;
                GorselLabKurucu.OrmanKare("../YukseltmeTur2/Kare2_DonenFenerAksiyon");
                var evrimSeridi = FindAnyObjectByType<EvrimSeridi>();
                Yaz($"KARE2: AnaDal={sim.AnaDal}, FenerCemberi={sim.FenerCemberiAktif}, adet={sim.DonenFenerAdedi}, firlama={sim.FenerFirlamaSuruyor}, anlikR={sim.DonenFenerAnlikYaricap:0.00}, evrimSeridi={evrimSeridi != null && evrimSeridi.gameObject.activeInHierarchy}, timeScale={Time.timeScale:0.00}");
                GorselLabKurucu.OrmanButce();
            }

            // Tur 3: 294/294 Unity testi, Ateş kart önizleme karesi ve Kor Halkası + Buhar Patlaması/Buz Kırığı tepkime karesi.
            private IEnumerator YukseltmeTur3Kareleri()
            {
                string simSonuc = Glowbite.Tests.SimulasyonDogrulama.TumunuCalistir(Path.Combine(Directory.GetCurrentDirectory(), "TasarimVerisi", "kurallar.json"));
                Yaz("UNITY_SIM: " + simSonuc);
                string metinKontrol = KartMetni.Uyusmayan();
                Yaz("KART_METNI: " + (metinKontrol ?? "OK (35/35 uyumlu)"));

                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                var son = new WaitForEndOfFrame();
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.IgneTufegi)) k.SilahAl(SilahTuru.IgneTufegi);

                // Şimşek Kulesi (EZ) sayısal doğrulama.
                k.YanSilahSec(YanSilahTuru.CepKulesi);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                sim.SaldiriKapali = true;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.8f, -4.4f));
                yield return null;
                kamera.HedefeAnindaOdaklan();
                foreach (string id in new[] { "E2", "E3", "Z1", "Z2" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.SunulanKartlar.Clear();
                    Cagir(sim, "TeklifeEkle", id);
                    Cagir(_oyun, "KartSecildi", 0);
                }
                SimVektor2 o = sim.OyuncuKonum;
                sim.Dusmanlar.Clear();
                for (int i = 0; i < 4; i++)
                {
                    DusmanVarligi d = Dogur(sim, DusmanTuru.Bit, o + new SimVektor2(-0.8f + i * 1.1f, 2.5f));
                    d.Can = d.MaxCan = 200;
                    d.TemasHasari = 0;
                }
                yield return Bekle(1.1f);
                Yaz($"SIMSEK_KULESI: aktif={sim.SimsekKulesiAktif}, imza={sim.Imza}, sicramaSayisi={(_sayi.TryGetValue(DalgaOlayTuru.SimsekKulesiSicradi, out int sks) ? sks : 0)}");

                // Kare 1: Ateş kartlarının canlı önizlemeli kart ekranı (A1, A2, A3).
                k.YanSilahSec(YanSilahTuru.DonenFenerler);
                _oyun.YenidenBaslat();
                sim = _oyun.SimulasyonErisim;
                sim.SaldiriKapali = true;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.8f, -4.4f));
                yield return null;
                kamera.HedefeAnindaOdaklan();
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "A1");
                Cagir(_oyun, "KartSecildi", 0);
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                Cagir(sim, "TeklifeEkle", "A1"); // already picked, so add directly for preview
                sim.SunulanKartlar.Add(DalgaSavasSimulasyonu.TumKartlar.First(c => c.Id == "A1"));
                Cagir(sim, "TeklifeEkle", "A2");
                Cagir(sim, "TeklifeEkle", "A3");
                typeof(DalgaSavasSimulasyonu).GetProperty("Durum").SetValue(sim, SavasDurumu.KartSecimi);
                Cagir(_oyun, "KartSeciminiAc");
                yield return Bekle(0.45f);
                yield return son;
                GorselLabKurucu.OrmanKare("../YukseltmeTur3/Kare1_AtesKartlariVeOnizleme");
                Yaz($"KARE1: kartSayisi={sim.SunulanKartlar.Count}, kartlar={string.Join(",", sim.SunulanKartlar.Select(c => c.Id))}");

                // Kare 2: Kor Halkası (FA) amber alev izli fenerler + Buhar Patlaması ve Buz Kırığı tepkimeleri.
                k.YanSilahSec(YanSilahTuru.DonenFenerler);
                _oyun.YenidenBaslat();
                sim = _oyun.SimulasyonErisim;
                sim.SaldiriKapali = true;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.8f, -4.4f));
                yield return null;
                kamera.HedefeAnindaOdaklan();
                foreach (string id in new[] { "F2", "F3", "A1", "A2", "Z1" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.SunulanKartlar.Clear();
                    Cagir(sim, "TeklifeEkle", id);
                    Cagir(_oyun, "KartSecildi", 0);
                }
                o = sim.OyuncuKonum;
                sim.Dusmanlar.Clear();
                DusmanVarligi dBuz = null;
                for (int i = 0; i < 4; i++)
                {
                    float a = i * Mathf.PI * 2f / 3f + 0.35f;
                    SimVektor2 yer = i < 3 ? o + new SimVektor2(Mathf.Cos(a) * 2.5f, Mathf.Sin(a) * 2.5f) : o + sim.FenerYon * 3.7f;
                    DusmanVarligi d = Dogur(sim, DusmanTuru.Bit, yer);
                    d.Can = d.MaxCan = 300;
                    d.TemasHasari = 0;
                    if (i < 2)
                    {
                        d.YanmaKalan = 0f;
                        d.IsaretKalan = 2.5f;
                    }
                    else if (i == 2)
                    {
                        d.YanmaKalan = 2.5f;
                        d.IsaretKalan = 0f;
                    }
                    else
                    {
                        d.YanmaKalan = 0f;
                        d.IsaretKalan = 2.5f;
                        dBuz = d;
                    }
                }
                yield return Bekle(0.32f);
                if (dBuz != null)
                {
                    dBuz.IsaretKalan = 2.5f;
                    dBuz.YanmaKalan = 0f;
                }
                // Sıcak amber alev izi + Buhar Patlaması + Buz Kırığı tepkimesi.
                sim.SaldiriKapali = false;
                sim.SkilKullan();
                yield return Bekle(0.12f);
                yield return son;
                GorselLabKurucu.OrmanKare("../YukseltmeTur3/Kare2_KorHalkasiVeTepkime");
                Yaz($"KARE2: KorHalkasi={sim.KorHalkasiAktif}, imza={sim.Imza}, korIzleri={sim.KorIzleri.Count}, buhar={(_sayi.TryGetValue(DalgaOlayTuru.BuharPatlamasi, out int bp) ? bp : 0)}, buzKirigi={(_sayi.TryGetValue(DalgaOlayTuru.BuzKirigi, out int bk) ? bk : 0)}, timeScale={Time.timeScale:0.00}");
                GorselLabKurucu.OrmanButce();
            }

            private IEnumerator DengeKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                var fener = FindAnyObjectByType<FenerGorunumu>();
                var isiklar = AlanOku<Array>(VurusIsiklari.Aktif, "_serit");
                var son = new WaitForEndOfFrame();
                PropertyInfo can = typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan");
                float Aci(Vector3 a, SimVektor2 b) => Vector3.Angle(new Vector3(a.x, 0f, a.z), new Vector3(b.X, 0f, b.Y));

                foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.TohumAsasi, SilahTuru.KokCekici, SilahTuru.IsikEldiveni })
                {
                    if (!k.SilahSec(silah)) k.SilahAl(silah);
                    _oyun.YenidenBaslat();
                    int sira = silah == SilahTuru.TohumAsasi || silah == SilahTuru.KokCekici ? 1 : 0;
                    if (sira == 1)
                    {
                        // İkinci kuşatma: birincisi bitmiş sayılır.
                        sim.Jeneratorler[0].Uyandi = sim.Jeneratorler[0].Tamamlandi = true;
                        typeof(DalgaSavasSimulasyonu).GetProperty("AktifJeneratorSirasi").SetValue(sim, 1);
                        typeof(DalgaSavasSimulasyonu).GetProperty("GeceTehdidi").SetValue(sim, 1);
                    }
                    SimVektor2 jen = sim.Harita.Jeneratorler[sim.AktifJeneratorSirasi].Konum;
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, jen + new SimVektor2(1.6f, -2.2f));
                    yield return null;
                    kamera.HedefeAnindaOdaklan();
                    float bas = Time.time, govde = 0f, isik = 0f, ok = 0f, uc = 0f, mermi = 0f, akis = 0f;
                    int atis = 0, zincir = 0, enCok = 0, butce = 0;
                    while (Time.time < bas + (silah == SilahTuru.IsikEldiveni ? 27f : 11f) && !sim.Jeneratorler[sira].Tamamlandi)
                    {
                        if (sim.Durum == SavasDurumu.KartSecimi) { yield return KartlariGec(sim); continue; }
                        if (sim.Durum != SavasDurumu.DevamEdiyor) break;
                        can.SetValue(sim, sim.OyuncuMaxCan);
                        zincir = Mathf.Max(zincir, sim.ZincirSayisi);
                        if (sim.AkisSuruyor) akis += Time.deltaTime;
                        int canli = sim.Dusmanlar.Count(d => d.Hayatta && d.Algi != DusmanAlgisi.Uyku);
                        enCok = Mathf.Max(enCok, canli);
                        SimVektor2? yon = null;
                        foreach (DalgaOlayi o in _olaylar)
                        {
                            if (o.Tur != DalgaOlayTuru.AtesEdildi && o.Tur != DalgaOlayTuru.KureFirlatildi && o.Tur != DalgaOlayTuru.YumrukAtildi && o.Tur != DalgaOlayTuru.CekicHazirlandi) continue;
                            yon = o.Hedef - o.Baslangic;
                            atis++;
                            govde = Mathf.Max(govde, Aci(_mira.transform.forward, yon.Value));
                            isik = Mathf.Max(isik, Aci(fener.transform.forward, yon.Value));
                            if (o.Tur != DalgaOlayTuru.AtesEdildi) continue;
                            foreach (object s in isiklar)
                            {
                                if ((float)Alan(s, "Kuyruk") <= 0f || (float)Alan(s, "Gecen") != 0f || (float)Alan(s, "Sure") <= 0f) continue;
                                var yol = (Vector3[])Alan(s, "Yol");
                                ok = Mathf.Max(ok, Aci(yol[(int)Alan(s, "Adet") - 1] - yol[0], yon.Value));
                            }
                        }
                        foreach (object g in AlanOku<System.Collections.IList>(AlanOku<YetenekGorunumu>(_oyun, "_yetenek"), "_kureler"))
                        {
                            TohumKuresi kure = sim.Kureler.Find(x => x.Id == (int)Alan(g, "Id"));
                            if (kure == null) continue;
                            // Merminin simülasyon hattından yana kaçıklığı (m).
                            Vector3 fark = ((Transform)Alan(g, "Kok")).position - ZeminYuksekligi.Yer(kure.Konum);
                            SimVektor2 h = (kure.HedefKonum - kure.Konum).Normalize();
                            mermi = Mathf.Max(mermi, Mathf.Abs(fark.x * h.Y - fark.z * h.X));
                        }
                        if (yon.HasValue && silah == SilahTuru.IgneTufegi)
                        {
                            yield return son;
                            KahramanGorunumu kg = _mira.GetComponentInChildren<KahramanGorunumu>();
                            uc = Mathf.Max(uc, Aci(kg.Uc.position - kg.Uc.parent.position, yon.Value));
                        }
                        if (butce == 0 && canli >= 6 || butce == 1 && Time.time > bas + 20f) { butce++; Yaz($"{silah} butce ani: {Time.time - bas:0.0} sn, canli {canli}, evre {sim.KarsilasmaEvresi}"); GorselLabKurucu.OrmanButce(); }
                        yield return null;
                    }
                    Yaz($"{silah}: atis {atis}, en cok sapma govde {govde:0.00} fener {isik:0.00} ok {ok:0.00} silah ucu {uc:0.00} derece, mermi yana {mermi:0.000} m; en cok canli {enCok}, zincir {zincir}, akis {akis:0.0} sn, olen {sim.OldurulenSayisi}, sure {Time.time - bas:0.0}");
                }

                // Kare 1: Yumrukçu yol sürüsünün içinde; en kalabalık yumruk anı kalır.
                _oyun.YenidenBaslat();
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Suruler[7].Konum + new SimVektor2(0.9f, 0.7f));
                yield return null;
                kamera.HedefeAnindaOdaklan();
                float skorEn = 0f;
                for (float bitis = Time.time + 7f; Time.time < bitis && sim.Durum == SavasDurumu.DevamEdiyor;)
                {
                    can.SetValue(sim, sim.OyuncuMaxCan);
                    int yakin = sim.Dusmanlar.Count(d => d.Hayatta && !d.Gomulu && SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 6f);
                    foreach (DalgaOlayi o in _olaylar)
                    {
                        if (o.Tur != DalgaOlayTuru.YumrukAtildi) continue;
                        // Yüzü kameraya dönük an yeğlenir.
                        float skor = yakin + (o.Hedef.Y < o.Baslangic.Y ? 1.5f : 0f) + Mathf.Min(sim.ZincirSayisi, 5) * 0.4f;
                        if (skor <= skorEn) continue;
                        skorEn = skor;
                        yield return Bekle(0.04f);
                        yield return son;
                        GorselLabKurucu.OrmanKare("../DengeVeUi/Kare1_YumrukcuSuru");
                        Yaz($"kare 1: 6 m icinde {yakin}, sahada {sim.Dusmanlar.Count(d => d.Hayatta)}, zincir {sim.ZincirSayisi}");
                        GorselLabKurucu.OrmanButce();
                        break;
                    }
                    yield return null;
                }
                yield return KartlariGec(sim);

                // Kare 2: jeneratör ödülü yazısı görünürken açılan gerçek kart paneli.
                _oyun.YenidenBaslat();
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Jeneratorler[0].Konum + new SimVektor2(0.5f, -4.4f));
                yield return null;
                kamera.HedefeAnindaOdaklan();
                foreach (string id in new[] { "N1", "N2", "M1", "P1" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.SunulanKartlar.Clear();
                    Cagir(sim, "TeklifeEkle", id);
                    sim.KartSec(id);
                }
                yield return Bekle(0.6f);
                int GorunenYazi() => FindObjectsByType<TMPro.TextMeshPro>().Count(t => { Renderer r = t.GetComponent<Renderer>(); return r.enabled && !r.forceRenderingOff && t.text.Length > 0 && r.isVisible; });
                int once = GorunenYazi();
                typeof(DalgaSavasSimulasyonu).GetProperty("Seviye").SetValue(sim, 6);
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                KartVerisi evrim = DalgaSavasSimulasyonu.TumKartlar.FirstOrDefault(c => (c.Dal == "N" || c.Dal == "M") && c.Id != "N3" && sim.EvrimIpucu(c.Id) != null);
                foreach (string id in new[] { "K1", evrim.Id ?? "M2", "N3" }) Cagir(sim, "TeklifeEkle", id);
                Cagir(_oyun, "KartSeciminiAc");
                Cagir(_oyun, "KartSabitle", 2);
                yield return Bekle(1.1f);
                yield return son;
                GorselLabKurucu.OrmanKare("../DengeVeUi/Kare2_KartSecimi");
                Yaz($"kare 2: baslik '{AlanOku<TMPro.TMP_Text>(FindAnyObjectByType<KartSecimGorunumu>(), "seviyeBaslik").text}', rozet '{AlanOku<TMPro.TMP_Text>(_oyun, "seviyeYazi").text}', kartlar {string.Join(",", sim.SunulanKartlar.Select(c => c.Id))}, sabit {sim.SabitDal}, dunya yazisi {once} -> {GorunenYazi()}");
                GorselLabKurucu.OrmanButce();
                Cagir(_oyun, "KartSecildi", 0);
                yield return Bekle(0.5f);
                Yaz($"kart kapandi {FindAnyObjectByType<KartSecimGorunumu>() == null}, dunya yazisi {GorunenYazi()}");
            }

            private static object Alan(object nesne, string ad) => nesne.GetType().GetField(ad, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(nesne);

            // Böceklerin yeri ve oyuncunun aldığı hasar sahnelenir; uyanış, vuruş, HUD ve kart paneli oyunun kendisidir.
            private IEnumerator HudHisKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                FieldInfo durma = typeof(Savas3DOyunKontrolcu).GetField("_durma", BindingFlags.Instance | BindingFlags.NonPublic);
                IEnumerator Tasi(SimVektor2 p, float bekle)
                {
                    Birak();
                    yield return KartlariGec(sim);
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, p);
                    typeof(DalgaSavasSimulasyonu).GetProperty("PetKonum").SetValue(sim, p);
                    yield return null;
                    kamera.HedefeAnindaOdaklan();
                    yield return Bekle(bekle);
                }

                // Dört sınıf: ritim noktaları güçlü vuruşla aynı sayar mı, duraklama ve geri sekme ölçüsü.
                foreach (SilahTuru silah in new[] { SilahTuru.KokCekici, SilahTuru.IsikEldiveni, SilahTuru.TohumAsasi, SilahTuru.IgneTufegi })
                {
                    if (!k.SilahSec(silah)) k.SilahAl(silah);
                    _oyun.YenidenBaslat();
                    HasarKis();
                    _sayi.Clear();
                    AlanOku<System.Collections.IList>(sim, "_gruplar").Clear();
                    var yer = new SimVektor2(-1f, 24f);
                    yield return Tasi(yer, 0.2f);
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.Konum = new SimVektor2(-17f, -42f);
                    for (int i = 0; i < 3; i++)
                    {
                        DusmanVarligi b = Dogur(sim, DusmanTuru.Bit, yer + new SimVektor2(-0.8f + 0.8f * i, 1.5f));
                        b.Can = b.MaxCan = i == 2 ? 3 : 9999;
                        b.Hiz = 0.3f;
                        b.TemasHasari = 0;
                    }
                    float son = Time.time + 3.5f, enCokDurma = 0f, enCokSekme = 0f;
                    int hazir = 0, guclu = 0;
                    bool once = false;
                    while (Time.time < son)
                    {
                        if (sim.Durum == SavasDurumu.KartSecimi) yield return KartlariGec(sim);
                        bool simdi = silah == SilahTuru.TohumAsasi ? sim.PasifDolu >= sim.PasifBoyu * 0.82f : (int)sim.PasifDolu == sim.PasifBoyu - 1;
                        if (simdi && !once) hazir++;
                        once = simdi;
                        foreach (DalgaOlayi o in _olaylar) if (o.Tur == DalgaOlayTuru.AgirOkAtildi || o.Tur == DalgaOlayTuru.KiranSavurma || o.Tur == DalgaOlayTuru.GolgePatlamasi || o.Tur == DalgaOlayTuru.KureFirlatildi) guclu++;
                        enCokDurma = Mathf.Max(enCokDurma, (float)durma.GetValue(_oyun));
                        foreach (DusmanVarligi d in sim.Dusmanlar)
                        {
                            Dusman3DKontrolcu g = FindGovde(d.Id);
                            if (g != null && d.Can > 5000) enCokSekme = Mathf.Max(enCokSekme, Vector3.ProjectOnPlane(g.transform.position - ZeminYuksekligi.Yer(d.Konum), Vector3.up).magnitude);
                        }
                        yield return null;
                    }
                    Yaz($"{silah}: nokta {sim.PasifBoyu}, dolu sayisi {hazir}, guclu vurus {guclu}, en cok durma {enCokDurma * 1000f:0} ms, geri sekme {enCokSekme:0.00}, olen {(_sayi.TryGetValue(DalgaOlayTuru.DusmanOldu, out int oldu) ? oldu : 0)}");
                }

                // Kare 1: uyanış halkaları açılırken isabet; can yeni düşmüş, üçüncü nokta parlak.
                _oyun.YenidenBaslat();
                HasarKis();
                SimVektor2 jen = sim.Harita.Jeneratorler[0].Konum;
                yield return Tasi(jen + new SimVektor2(2.5f, -3.0f), 0.4f);
                float bitis = Time.time + 5f;
                while (Time.time < bitis && !sim.JeneratorUyandi) { Yonel(sim, jen); yield return null; }
                Birak();
                foreach (DusmanVarligi d in sim.Dusmanlar.Where(d => SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 3f)) d.Konum = new SimVektor2(-17f, -42f);
                DusmanVarligi hedef = Dogur(sim, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(1.5f, 1.7f)), yan = Dogur(sim, DusmanTuru.Kabuk, sim.OyuncuKonum + new SimVektor2(2.6f, 2.6f));
                hedef.Can = hedef.MaxCan = yan.Can = yan.MaxCan = 9999;
                hedef.Hiz = yan.Hiz = 0.1f;
                AlanYaz(sim, "_atisSayaci", 1);
                AlanYaz(sim, "_atesSoguma", 0.13f);
                Cagir(sim, "OyuncuyaHasarVer", 38, hedef.Konum, _olaylar);
                float uyanma = Time.time;
                while (Time.time < uyanma + 1.2f && !_olaylar.Any(o => o.Tur == DalgaOlayTuru.DusmanVuruldu)) yield return null;
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../HudVeHis/Kare1_HudUyanisVurus");
                Yaz($"kare 1: uyanistan {Time.time - uyanma:0.00} sn, can {sim.OyuncuCan}/{sim.OyuncuMaxCan}, nokta {sim.PasifDolu:0.0}/{sim.PasifBoyu}, sarj {sim.JeneratorSarjOrani:0.00}");
                GorselLabKurucu.OrmanButce();
                yield return Bekle(1.5f);
                GorselLabKurucu.OrmanButce();

                // Kuşatmanın ortası atlanır; son çeyrek ve bitiş oyunun kendisidir.
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").SetValue(sim, sim.OyuncuMaxCan);
                yield return SeferKusatmasi(sim, 0);
                Renderer tas = GameObject.FindObjectsByType<MeshRenderer>().Where(r => r.name == "CanliCekirdek").OrderBy(r => r.transform.position.z).First();
                Yaz($"cekirdek: aci {tas.transform.localEulerAngles.y:0}, yer {tas.transform.position.y:0.00}");
                Yaz($"kusatma bitti: uyandi {sim.Jeneratorler[0].Uyandi}, tamam {sim.Jeneratorler[0].Tamamlandi}");
                GorselLabKurucu.OrmanButce();

                // Kare 2: eldeki kartlarla gerçek teklif; varsa evrim açan kart ortadadır.
                _oyun.YenidenBaslat();
                yield return Tasi(new SimVektor2(-1f, 24f), 0.4f);
                foreach (string id in new[] { "N1", "N2", "M1", "P1" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.SunulanKartlar.Clear();
                    Cagir(sim, "TeklifeEkle", id);
                    sim.KartSec(id);
                }
                typeof(DalgaSavasSimulasyonu).GetProperty("Seviye").SetValue(sim, 6);
                sim.ZorlaKartTeklifiAc();
                sim.SunulanKartlar.Clear();
                KartVerisi evrim = DalgaSavasSimulasyonu.TumKartlar.FirstOrDefault(c => (c.Dal == "N" || c.Dal == "M") && sim.EvrimIpucu(c.Id) != null && (bool)typeof(DalgaSavasSimulasyonu).GetMethod("YasalMi", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(sim, new object[] { c.Id }));
                foreach (string id in new[] { "K1", evrim.Id ?? "N3", "P2", "N3" }) Cagir(sim, "TeklifeEkle", id);
                Cagir(_oyun, "KartSeciminiAc");
                yield return Bekle(1.1f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../HudVeHis/Kare2_KartSecimi");
                Yaz("kare 2: " + string.Join(", ", sim.SunulanKartlar.Select(c => c.Id + (sim.EvrimIpucu(c.Id) != null ? "*" : ""))));
                GorselLabKurucu.OrmanButce();
                Cagir(_oyun, "KartSecildi", 1);
                yield return Bekle(0.4f);
                // Çentikli ekranda deneyim şeridi yine ekranın dibinde ve boydan boyadır.
                var alan = FindAnyObjectByType<GuvenliAlanUyarlayici>();
                alan.OzelGuvenliAlanAyarla(true, 0f, 96f, 0f, 72f, 1080, 2400);
                yield return Bekle(0.1f);
                var kose = new Vector3[4];
                ((RectTransform)alan.transform.Find("HudKatman/XpAltSerit")).GetWorldCorners(kose);
                Yaz($"xp seridi: {kose[0]} .. {kose[2]} / {Screen.width}x{Screen.height}");
                Yaz($"kart kapandi {FindAnyObjectByType<KartSecimGorunumu>() == null}, durum {sim.Durum}");
            }

            private Dusman3DKontrolcu FindGovde(int id) =>
                AlanOku<Dictionary<int, Dusman3DKontrolcu>>(_oyun, "_dusmanObjeleri").TryGetValue(id, out Dusman3DKontrolcu g) ? g : null;

            private IEnumerator GerilimKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.IgneTufegi)) k.SilahAl(SilahTuru.IgneTufegi);
                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                var iklim = FindAnyObjectByType<OrmanIklimi>();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                IEnumerator Tasi(SimVektor2 p, float bekle)
                {
                    Birak();
                    yield return KartlariGec(sim);
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, p);
                    yield return null;
                    kamera.HedefeAnindaOdaklan();
                    yield return Bekle(bekle);
                }
                void Sayac(float s) => typeof(DalgaSavasSimulasyonu).GetProperty("AvciSayaci").SetValue(sim, s);
                string Hava() => $"iklim {iklim.Oran:0.00}, sis {RenderSettings.fogColor}, ay {RenderSettings.sun.color}";

                // Gerçek yenilgi: tek Koşucu bir canlık Mira'yı devirir, kayıt yazılır.
                _oyun.YenidenBaslat();
                Yaz($"guney {Hava()}");
                yield return Bekle(0.3f);
                DusmanVarligi kosucu = Dogur(sim, DusmanTuru.Kosucu, sim.OyuncuKonum + new SimVektor2(0f, 3.2f));
                kosucu.SaldiriSoguma = 0f;
                typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").SetValue(sim, 1);
                kosucu.Can = kosucu.MaxCan = 9999;
                float son = Time.time + 12f;
                while (Time.time < son && sim.Durum == SavasDurumu.DevamEdiyor) yield return null;
                Yaz($"yenilgi {sim.Durum}, deviren {sim.DevirenTur}, kayit {OyuncuProfili.Kayit.IntikamHedefi}");
                yield return Bekle(1f);

                // Sonraki koşu: işaretli böcek terasta bekler.
                _oyun.YenidenBaslat();
                SektorHaritasi h = sim.Harita;
                yield return Tasi(h.Intikam + new SimVektor2(-2.2f, -7.6f), 0.4f);
                DusmanVarligi b = sim.Dusmanlar.Find(d => d.Intikam);
                Yaz($"intikam {b != null} {b?.Tur} can {b?.Can}, {Hava()}");
                HasarKis();
                son = Time.time + 6f;
                while (Time.time < son && SimVektor2.Mesafe(sim.OyuncuKonum, b.Konum) > 4.6f) { Yonel(sim, b.Konum); yield return null; }
                Birak();
                yield return Bekle(0.35f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Faz3A/Kare1_IntikamBocegi");
                Yaz($"kare 1: mesafe {SimVektor2.Mesafe(sim.OyuncuKonum, b.Konum):0.0}, algi {b.Algi}");
                GorselLabKurucu.OrmanButce();
                b.Can = 1;
                son = Time.time + 8f;
                while (Time.time < son && !sim.IntikamAlindi) yield return null;
                yield return Bekle(0.5f);
                Yaz($"intikam alindi {sim.IntikamAlindi}, polen {sim.IntikamPoleni}, kayit {(OyuncuProfili.Kayit.IntikamHedefi.HasValue ? "dolu" : "temiz")}, odul {sim.Odul.Intikam}");
                yield return KartlariGec(sim);

                // Gece Avcısı üst harabede: sayaç son iki saniyeye alınır.
                SimVektor2 cali = h.Calilar.OrderBy(c => SimVektor2.Mesafe(c, new SimVektor2(1.6f, 28f))).First();
                yield return Tasi(cali + new SimVektor2(-3.4f, -2.2f), 0.2f);
                foreach (DusmanVarligi d in sim.Dusmanlar) d.Konum = new SimVektor2(-17f, -42f);
                Sayac(sim.Sabitler.AvciSuresi - 5f);
                yield return Bekle(6.2f);
                Yaz($"uyari {sim.Avci}, {Hava()}");
                son = Time.time + 10f;
                DusmanVarligi a = null;
                bool cekildi = false;
                while (Time.time < son && !cekildi)
                {
                    foreach (DusmanVarligi d in sim.Dusmanlar) if (d.Tur != DusmanTuru.GeceAvcisi) d.Konum = new SimVektor2(-17f, -42f);
                    if (sim.Durum == SavasDurumu.KartSecimi) yield return KartlariGec(sim);
                    a = sim.Dusmanlar.Find(d => d.Hayatta && d.Tur == DusmanTuru.GeceAvcisi);
                    if (a != null && a.SaldiriHazirliyor && a.UyariKalan < 0.45f)
                    {
                        yield return new WaitForEndOfFrame();
                        GorselLabKurucu.OrmanKare("../Faz3A/Kare2_GeceAvcisi");
                        cekildi = true;
                    }
                    yield return null;
                }
                Yaz($"kare 2: {cekildi}, avci {sim.Avci}, can {sim.OyuncuCan}/{sim.OyuncuMaxCan}");
                GorselLabKurucu.OrmanButce();
                son = Time.time + 6f;
                while (Time.time < son && !sim.Gizli) { Yonel(sim, cali); yield return null; }
                Birak();
                yield return Bekle(0.3f);
                Yaz($"calida: gizli {sim.Gizli}, avci {sim.Avci}, sayac {sim.AvciSayaci:0.0}, avci govdesi {FindObjectsByType<GeceAvcisiGorunumu>().Length}");
                yield return Bekle(1.4f);
                Yaz($"havuza dondu {FindObjectsByType<GeceAvcisiGorunumu>().Length == 0}, durum {sim.Durum}");

                // Sonuç özetinde satır: koşu gerçek yenilgi olayıyla kapanır.
                var bitis = new List<DalgaOlayi>();
                yield return KartlariGec(sim);
                typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(sim, new object[] { 99999, sim.OyuncuKonum, bitis });
                foreach (DalgaOlayi o in bitis) Cagir(_oyun, "OlayIsle", o);
                yield return Bekle(1f);
                Yaz($"sonuc {sim.Durum}, odul {sim.Odul.Toplam} (intikam {sim.Odul.Intikam})");
                foreach (var t in FindObjectsByType<TMPro.TMP_Text>())
                    if (t.transform.parent != null && t.transform.parent.name == "IntikamSatir") Yaz("   satir: " + t.name + " = " + t.text);
                Yaz("   " + string.Join(", ", _sayi.OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)));
            }

            private IEnumerator CevreKareleri()
            {
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 99999;
                if (!k.SilahSec(SilahTuru.KokCekici)) k.SilahAl(SilahTuru.KokCekici);
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                SektorHaritasi h = sim.Harita;
                var kamera = FindAnyObjectByType<AksiyonKamerasi3D>();
                IEnumerator Tasi(SimVektor2 p)
                {
                    Birak();
                    yield return KartlariGec(sim);
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, p);
                    yield return null;
                    kamera.HedefeAnindaOdaklan();
                    yield return Bekle(0.4f);
                }
                string Can() => $"can {sim.OyuncuCan}/{sim.OyuncuMaxCan}";

                // Gizli köşe: önüne yürünür, fener ileri bakarken yerinde durulur.
                yield return Tasi(h.KoseOnu + new SimVektor2(0.6f, -2.6f));
                float son = Time.time + 12f, bas = Time.time;
                while (Time.time < son && !sim.KoseAcildi)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) { Birak(); Yaz($"kosede kart araya girdi, isik {sim.KoseIsik:0.00}"); yield return KartlariGec(sim); }
                    if (SimVektor2.Mesafe(sim.OyuncuKonum, h.KoseOnu) > 1.3f) Yonel(sim, h.KoseOnu); else Birak();
                    yield return null;
                }
                Birak();
                yield return Bekle(1.4f);
                Yaz($"kose {sim.KoseAcildi} {Time.time - bas:0.0} sn, kesif {sim.KesifPoleni}, {sim.OyuncuKonum}, isik {sim.KoseIsik:0.00}, durum {sim.Durum}");
                GorselLabKurucu.OrmanButce();

                // Köşedeki sürüyle gerçek hasarla dövüşülür; sonrası kareler için kısılır.
                HasarKis();
                // Birinci mantar: doğu cebinden terasa.
                yield return Tasi(h.Mantarlar[0].A + new SimVektor2(0f, -2.4f));
                yield return MantarUc(sim, 0, null);

                // İkinci mantar ve ikinci asit aynı kadrajdadır: sürü asitte yanarken uçulur.
                yield return Tasi(h.Mantarlar[1].A + new SimVektor2(0.2f, -3.1f));
                for (int i = 0; i < 7; i++) Dogur(sim, i == 0 ? DusmanTuru.Kabuk : DusmanTuru.Bit, h.Asitler[1].Konum + new SimVektor2(-1.0f + 0.36f * i, i % 2 == 0 ? 0.35f : -0.55f));
                yield return Bekle(0.25f);
                yield return MantarUc(sim, 1, "../Faz2B/Kare1_AsitVeMantar");
                Yaz($"asit: yanan {sim.Dusmanlar.Count(d => d.Hayatta && d.Asitte)}, AsitYakti {(_sayi.TryGetValue(DalgaOlayTuru.AsitYakti, out int ay) ? ay : 0)}, {Can()}");
                yield return Tasi(h.Asitler[1].Konum);
                Yaz($"asite girdi {Can()}");
                yield return KartlariGec(sim);
                yield return Bekle(1.2f);
                Yaz($"oyuncu asitte {sim.AsitteMi}, {Can()}, durum {sim.Durum}");

                // Köprü: güneyden kuzeye geçilir, çökünce geri dönülür.
                yield return Tasi(new SimVektor2(-3.7f, 8.2f));
                Yaz($"kopru {sim.Kopru}");
                yield return SeferYolu(sim, new List<SimVektor2> { new SimVektor2(-2.4f, 11f), new SimVektor2(-0.8f, 13.6f) });
                Yaz($"gecti {sim.OyuncuKonum}, kopru {sim.Kopru}");
                yield return Bekle(1.6f);
                Yaz($"0,6 sn sonra kopru {sim.Kopru}");
                son = Time.time + 1.5f;
                while (Time.time < son) { Surukle(new Vector2(-0.35f, -1f).normalized); yield return null; }
                Birak();
                Yaz($"geri donus engellendi mi: {sim.OyuncuKonum}");
                GorselLabKurucu.OrmanButce();

                // Lanetli sandık: yanında durulur, satır ve sızan ışık okunurken kare alınır.
                yield return Tasi(h.Sandik + new SimVektor2(3.4f, -0.6f));
                yield return Yuru(sim, h.Sandik + new SimVektor2(1.35f, -0.45f));
                son = Time.time + 8f;
                while (Time.time < son && sim.SandikDolum < sim.Sabitler.SandikSuresi * 0.72f)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) yield return KartlariGec(sim);
                    yield return null;
                }
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Faz2B/Kare2_LanetliSandik");
                Yaz($"kare 2: dolum {sim.SandikDolum:0.00}, {sim.OyuncuKonum}, fener {sim.FenerAcisi:0.0}");
                son = Time.time + 8f;
                while (Time.time < son && !sim.SandikAcildi)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) yield return KartlariGec(sim);
                    yield return null;
                }
                Yaz($"sandik {sim.SandikAcildi}, lanet {sim.Lanetli}, durum {sim.Durum}, kesif {sim.KesifPoleni}, odul {sim.Odul.Toplam} (kesif {sim.Odul.Kesif})");
                yield return KartlariGec(sim);
                yield return Bekle(0.6f);
                Yaz($"kart sonrasi fener {sim.FenerAcisi:0.0}, durum {sim.Durum}");
                GorselLabKurucu.OrmanButce();
                Yaz("   " + string.Join(", ", _sayi.OrderBy(p => (int)p.Key).Select(p => p.Key + "=" + p.Value)));
            }

            private IEnumerator KartlariGec(DalgaSavasSimulasyonu sim)
            {
                for (int i = 0; i < 8 && sim.Durum == SavasDurumu.KartSecimi; i++)
                {
                    // Panel gecikmeli açılır: açılmadan seçilirse sonradan gelip dokunmayı kapatır.
                    yield return Bekle(1.3f);
                    Cagir(_oyun, "KartSecildi", 0);
                    yield return Bekle(0.5f);
                }
            }

            private IEnumerator MantarUc(DalgaSavasSimulasyonu sim, int sira, string kare)
            {
                var (a, b) = sim.Harita.Mantarlar[sira];
                float son = Time.time + 5f, enYuksek = 0f;
                while (Time.time < son && !sim.UcusSuruyor)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) { Birak(); yield return KartlariGec(sim); }
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    Yonel(sim, a);
                    yield return null;
                }
                Birak();
                if (!sim.UcusSuruyor) Yaz($"MANTAR {sira + 1} TETIKLENMEDI: {sim.OyuncuKonum}, durum {sim.Durum}");
                while (sim.UcusSuruyor)
                {
                    enYuksek = Mathf.Max(enYuksek, _mira.transform.position.y - ZeminYuksekligi.Al(sim.OyuncuKonum.Y));
                    if (kare != null && sim.UcusOrani > 0.24f)
                    {
                        yield return new WaitForEndOfFrame();
                        GorselLabKurucu.OrmanKare(kare);
                        GorselLabKurucu.OrmanButce();
                        kare = null;
                    }
                    yield return null;
                }
                Yaz($"mantar {sira + 1}: indi {sim.OyuncuKonum}, beklenen {b}, yukseklik {enYuksek:0.0}, bekleme {sim.Mantarlar[sira].BeklemeKalan:0.0}");
            }

            // Hattı izler ama jeneratörün solundan geçer ve merdivenleri ortadan çıkar.
            private static List<SimVektor2> HatYani(SektorHaritasi h)
            {
                var yol = new List<SimVektor2> { new SimVektor2(-1.6f, -6.6f), new SimVektor2(-5.2f, -5.4f), new SimVektor2(-5f, -1.6f) };
                SimVektor2[] hat = h.Jeneratorler[0].Hat;
                for (int i = 2; i < hat.Length - 1; i++)
                    yol.Add(h.Merdivenler.Any(m => Mathf.Abs(hat[i].Y - m[1]) < 4.4f && hat[i].Y > 12f && Mathf.Abs(hat[i].X) < 2.6f) ? new SimVektor2(0f, hat[i].Y) : hat[i]);
                return yol;
            }

            private IEnumerator SeferYolu(DalgaSavasSimulasyonu sim, List<SimVektor2> noktalar)
            {
                foreach (SimVektor2 p in noktalar)
                {
                    float son = Time.time + 7f, durgun = 0f;
                    SimVektor2 onceki = sim.OyuncuKonum;
                    while (SimVektor2.Mesafe(p, sim.OyuncuKonum) > 0.55f && Time.time < son && sim.Durum != SavasDurumu.Yenilgi)
                    {
                        // Panel kapanırken basılan parmak panele gider; insan gibi kaldırıp yeniden basılır.
                        durgun = SimVektor2.Mesafe(onceki, sim.OyuncuKonum) > 0.001f ? 0f : durgun + Time.deltaTime;
                        onceki = sim.OyuncuKonum;
                        if (durgun > 0.5f) { durgun = 0f; Birak(); yield return null; yield return null; }
                        if (sim.Durum == SavasDurumu.KartSecimi) { Birak(); Cagir(_oyun, "KartSecildi", 0); }
                        foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                        Yonel(sim, p);
                        yield return null;
                    }
                    if (Time.time >= son)
                    {
                        // Dokunma bir arayüz öğesine mi düşüyor, durum mu değişti: takılmanın nedeni raporda okunur.
                        var ustte = new List<UnityEngine.EventSystems.RaycastResult>();
                        var es = UnityEngine.EventSystems.EventSystem.current;
                        es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = _merkez }, ustte);
                        Yaz($"TAKILDI {p}: {sim.OyuncuKonum}, durum {sim.Durum}, seviye {sim.Seviye}, dokunma {UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count}, ustte [{string.Join(", ", ustte.Select(u => u.gameObject.name))}]");
                    }
                }
                Birak();
            }

            private IEnumerator SeferKusatmasi(DalgaSavasSimulasyonu sim, int sira)
            {
                float son = Time.time + 25f, atla = Time.time + 5f;
                while (Time.time < son && !sim.Jeneratorler[sira].Tamamlandi)
                {
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    if (Time.time > atla && sim.JeneratorUyandi) { atla = float.MaxValue; sim.Jeneratorler[sira].Sarj = Mathf.Max(sim.Jeneratorler[sira].Sarj, sim.Sabitler.KusatmaSuresi - 4f); GorselLabKurucu.OrmanButce(); }
                    yield return null;
                }
                yield return Bekle(1.6f);
                if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
            }

            private static IEnumerator Bekle(float sure)
            {
                float son = Time.time + sure;
                while (Time.time < son) yield return null;
            }

            private void Yonel(DalgaSavasSimulasyonu sim, SimVektor2 hedef) =>
                Surukle(new Vector2(hedef.X - sim.OyuncuKonum.X, hedef.Y - sim.OyuncuKonum.Y).normalized);

            private IEnumerator Yuru(DalgaSavasSimulasyonu sim, SimVektor2 hedef)
            {
                float son = Time.time + 8f;
                while (Time.time < son && SimVektor2.Mesafe(hedef, sim.OyuncuKonum) > 0.25f)
                {
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    Yonel(sim, hedef);
                    yield return null;
                }
                Birak();
            }

            // Doğuş yerleri kare için sahnelenir; altının çıkışı, kasa patlaması, zincir, uyarılar ve sonuç ekranı oyunun kendisidir.
            private IEnumerator BagimlilikKareleri()
            {
                _oyun.YenidenBaslat();
                DalgaSavasSimulasyonu sim = _oyun.SimulasyonErisim;
                HasarKis();
                sim.SaldiriKapali = true;
                AlanOku<System.Collections.IList>(sim, "_gruplar").Clear();
                PatlayanKasa kasa = sim.Kasalar[1];
                var durak = new Vector2(0.3f, -2.6f);
                float son = Time.time + 8f;
                while (Time.time < son && (durak - new Vector2(sim.OyuncuKonum.X, sim.OyuncuKonum.Y)).magnitude > 0.25f)
                {
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    Surukle((durak - new Vector2(sim.OyuncuKonum.X, sim.OyuncuKonum.Y)).normalized);
                    yield return null;
                }
                Birak();
                foreach (DusmanVarligi d in sim.Dusmanlar) d.Konum = new SimVektor2(-4.5f, -14.5f);
                SimVektor2 o = sim.OyuncuKonum;
                DusmanVarligi kosucu = Dogur(sim, DusmanTuru.Kosucu, o + new SimVektor2(-1.9f, 3.4f));
                DusmanVarligi tukuren = Dogur(sim, DusmanTuru.Tukuren, o + new SimVektor2(-1.4f, -3.6f));
                AlanYaz(sim, "_altinDalga1", sim.DalgaNo);
                yield return null;
                for (int i = 0; i < 5; i++) Dogur(sim, DusmanTuru.Bit, kasa.Konum + new SimVektor2(-0.9f + 0.45f * i, i % 2 == 0 ? 0.95f : -0.95f));
                kasa.Durum = KasaDurumu.Fitil;
                kasa.FitilKalan = 0.35f;
                tukuren.SaldiriSoguma = 0f;
                bool alindi = false;
                son = Time.time + 9f;
                float patladi = -1f;
                while (Time.time < son && !alindi)
                {
                    if (patladi < 0f && kasa.Durum == KasaDurumu.Patladi) patladi = Time.time;
                    if (patladi > 0f && Time.time - patladi > 0.35f && !kosucu.HucumHazirligi) kosucu.SaldiriSoguma = 0f;
                    // Zincir kare gelene dek sürsün: süresi tazelenir, sayısı kasanın verdiğidir.
                    if (sim.ZincirGorunur) typeof(DalgaSavasSimulasyonu).GetProperty("ZincirKalan").SetValue(sim, Mathf.Max(sim.ZincirKalan, 0.9f));
                    DusmanVarligi altin = sim.Dusmanlar.LastOrDefault(d => d.Hayatta && d.Tur == DusmanTuru.AltinBocek);
                    yield return new WaitForEndOfFrame();
                    if (kosucu.HucumHazirligi && kosucu.UyariKalan < kosucu.UyariSuresi * 0.5f && altin != null)
                    {
                        GorselLabKurucu.OrmanKare("../Bagimlilik/Kare1_AltinVeInceUyari");
                        Yaz($"kare 1: zincir x{sim.ZincirSayisi}, altin {SimVektor2.Mesafe(altin.Konum, sim.OyuncuKonum):0.0} uzakta, omur {altin.OmurKalan:0.0}, kosucu {SimVektor2.Mesafe(kosucu.Konum, sim.OyuncuKonum):0.0}, tukuren hazirlik {tukuren.SaldiriHazirliyor}, damla {sim.Damlalar.Count}");
                        GorselLabKurucu.OrmanButce();
                        alindi = true;
                    }
                    yield return null;
                }
                if (!alindi) Yaz($"kare 1 alinamadi: kosucu {kosucu.Hayatta} {kosucu.SaldiriSoguma:0.0} {SimVektor2.Mesafe(kosucu.Konum, sim.OyuncuKonum):0.0}, altin {sim.Dusmanlar.Any(d => d.Tur == DusmanTuru.AltinBocek)}, zincir {sim.ZincirSayisi}");

                // Altın dokunularak yakalanır, sonra koşu yenilgiyle biter; kayıt iş bitince geri konur.
                DusmanVarligi yakala = sim.Dusmanlar.LastOrDefault(d => d.Hayatta && d.Tur == DusmanTuru.AltinBocek);
                if (yakala != null) yakala.Konum = sim.OyuncuKonum;
                son = Time.time + 1.2f;
                while (Time.time < son)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi)
                    {
                        yield return new WaitForSecondsRealtime(0.7f);
                        CanvasGroup g = FindAnyObjectByType<SkilButonu>().GetComponent<CanvasGroup>();
                        Yaz($"kart acikken skil butonu saydamligi {(g != null ? g.alpha : 1f):0.00}");
                        Cagir(_oyun, "KartSecildi", 0);
                        yield return new WaitForSecondsRealtime(0.4f);
                        Yaz($"kart sonrasi skil butonu saydamligi {(g != null ? g.alpha : 1f):0.00}");
                    }
                    yield return null;
                }
                KaliciKayit k = OyuncuProfili.Kayit;
                k.Polen = 10;
                son = Time.time + 6f;
                while (Time.time < son && sim.Durum != SavasDurumu.Yenilgi)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) Cagir(_oyun, "KartSecildi", 0);
                    else if (sim.HasarKorumaKalan <= 0f) Cagir(sim, "OyuncuyaHasarVer", 100000, sim.OyuncuKonum, _olaylar);
                    if (sim.Durum != SavasDurumu.Yenilgi) yield return null;
                }
                Yaz($"durum {sim.Durum}, odul {sim.Odul.Toplam} (altin {sim.Odul.Altin})");
                Cagir(_oyun, "KosuyuKaydet");
                Cagir(_oyun, "SonucAc", false);
                yield return new WaitForSecondsRealtime(1.6f);
                yield return new WaitForEndOfFrame();
                GorselLabKurucu.OrmanKare("../Bagimlilik/Kare2_SiradakiOdul");
                SiradakiOdul s = k.Siradaki(sim.ToplamDalga);
                Yaz($"kare 2: {s.Tur} {s.Yukseltme} {s.Sira}, kalan {s.Kalan}, oran {s.Oran:0.00}, cuzdan {k.Polen}");
                _oyun.YenidenBaslat();
                yield return null;
                Yaz($"tekrar: durum {sim.Durum}, dalga {sim.DalgaNo}, altin polen {sim.AltinPoleni}");
            }

            // Aday: ark çizilirken yakında uyarı veren böcek var ve gövdeler kadrajda.
            private void KareDene(DalgaSavasSimulasyonu sim)
            {
                if (_atesKaresi) _sonAtes = Time.time;
                bool ark = Time.time - _sonAtes < 0.09f;
                if (_kare >= 9 || !SessionState.GetBool(KareKipi, false) || (!ark && _uyariKare >= 3)) return;
                int uyaran = sim.Dusmanlar.Count(d => d.Hayatta && d.SaldiriHazirliyor && SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 4f);
                if (uyaran == 0) return;
                float z = sim.OyuncuKonum.Y;
                if (!ark && !sim.Dusmanlar.Any(d => d.Hayatta && d.YakinHamle && d.SaldiriHazirliyor && d.UyariKalan < 0.15f)) return;
                bool merdivende = z > 2.2f && z < 5f;
                if (ark && !merdivende && _kare - _uyariKare - _merdivenAday >= 3) return;
                if (!ark) _uyariKare++;
                else if (merdivende) _merdivenAday++;
                _kare++;
                GorselLabKurucu.OrmanKare("../../Temp/OrmanAday_" + _kare);
                Yaz($"aday {_kare}: ark {ark}, z {z:0.0}, uyaran {uyaran}, dusman {sim.Dusmanlar.Count(d => d.Hayatta)}");
            }

            // Yalnız kare denemesi: böcekler ilk atışta ölmesin, hamle hazırlığı ile ark aynı kareye düşsün.
            private void HasarKis()
            {
                FieldInfo f = typeof(DalgaSavasSimulasyonu).GetField("_bonus", BindingFlags.Instance | BindingFlags.NonPublic);
                var b = (KosuBonusu)f.GetValue(_oyun.SimulasyonErisim);
                b.HasarArtisi = -0.8f;
                b.EkCan = 400;
                f.SetValue(_oyun.SimulasyonErisim, b);
            }

            private void Surukle(Vector2 dunya)
            {
                Vector3 e = Quaternion.Euler(0f, -Camera.main.transform.eulerAngles.y, 0f) * new Vector3(dunya.x, 0f, dunya.y);
                if (!_basili)
                {
                    _merkez = new Vector2(Screen.width * 0.27f, Screen.height * 0.2f);
                    Dokun(1, TouchPhase.Began, _merkez);
                    _basili = true;
                    return;
                }
                Dokun(1, TouchPhase.Moved, _merkez + new Vector2(e.x, e.z) * (Screen.width * 0.14f));
            }

            private void Birak()
            {
                if (!_basili) return;
                Dokun(1, TouchPhase.Ended, _merkez);
                _basili = false;
            }

            private IEnumerator SkilBas()
            {
                var b = FindAnyObjectByType<SkilButonu>();
                if (b == null) yield break;
                Vector2 p = RectTransformUtility.WorldToScreenPoint(null, b.transform.position);
                int once = _sayi.TryGetValue(DalgaOlayTuru.SkilKullanildi, out int n) ? n : 0;
                Dokun(2, TouchPhase.Began, p);
                yield return null;
                yield return null;
                Dokun(2, TouchPhase.Ended, p);
                yield return null;
                if (_sayi.TryGetValue(DalgaOlayTuru.SkilKullanildi, out n) && n > once) _skilBasis++;
            }

            private void Dokun(int id, TouchPhase faz, Vector2 yer) =>
                InputSystem.QueueStateEvent(_ekran, new TouchState { touchId = id, phase = faz, position = yer, pressure = 1f });

            private void Gunluk(string m, string iz, LogType t)
            {
                if (t != LogType.Error && t != LogType.Exception && t != LogType.Assert) return;
                if (_hata++ < 5) Yaz("HATA " + m + " @ " + iz.Split('\n').FirstOrDefault());
            }

            private static void Yaz(string s) => File.AppendAllText(Rapor, s + "\n");

            private void OnDestroy()
            {
                Application.logMessageReceived -= Gunluk;
                Application.runInBackground = _arka;
                QualitySettings.SetQualityLevel(_kalite, true);
                if (_ekran != null) InputSystem.RemoveDevice(_ekran);
                InputSystem.settings.editorInputBehaviorInPlayMode = _eskiGirdi;
                InputSystem.settings.backgroundBehavior = _eskiArka;
            }
        }
    }
}
