using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// AnaMenu.unity için gerçek Play Mode Game View görüntü yakalama ve beyaz leke / Bloom
    /// tek-değişkenli teşhis aracı. Tüm kanıtları GorselKanit/01/v2-anamenu-11/ altında toplar.
    /// </summary>
    [InitializeOnLoad]
    public static class AnaMenu01PlayModeKanit
    {
        public const string RunId = "v2-anamenu-13";
        private const string PrefModAnahtari = "Glowbite_Menu01_PlayKanit_Mod";
        private const string ModOnce = "once";
        private const string ModSonra = "sonra";

        private static bool _surucuBaslatildi;

        static AnaMenu01PlayModeKanit()
        {
            EditorApplication.playModeStateChanged += PlayModeDegisti;
        }

        public static string KosuKlasoru()
        {
            string projeKok = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string yol = Path.Combine(projeKok, "GorselKanit", "01", RunId);
            Directory.CreateDirectory(yol);
            return yol;
        }

        [MenuItem("Glowbite/GorselV2/01 Once ve Beyaz Leke Teshis (Play Mode)")]
        public static void OnceVeTeshisBaslat()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("ANAMENU01_ONCE_UYARI: Zaten Play Mode içinde. Önce durduruluyor.");
                EditorApplication.isPlaying = false;
                return;
            }

            EditorSceneManager.OpenScene(AnaMenuV2SahneKurucu.SahneYolu, OpenSceneMode.Single);
            KosuKlasoru();
            SessionState.SetString(PrefModAnahtari, ModOnce);
            _surucuBaslatildi = false;
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Glowbite/GorselV2/01 Sonra Kanit ve Play Mode Kaydi")]
        public static void SonraKanitBaslat()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("ANAMENU01_SONRA_UYARI: Zaten Play Mode içinde. Önce durduruluyor.");
                EditorApplication.isPlaying = false;
                return;
            }

            EditorSceneManager.OpenScene(AnaMenuV2SahneKurucu.SahneYolu, OpenSceneMode.Single);
            KosuKlasoru();
            SessionState.SetString(PrefModAnahtari, ModSonra);
            _surucuBaslatildi = false;
            EditorApplication.isPlaying = true;
        }

        private static void PlayModeDegisti(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                string mod = SessionState.GetString(PrefModAnahtari, "");
                if (string.IsNullOrEmpty(mod) || _surucuBaslatildi) return;
                _surucuBaslatildi = true;
                GameObject go = new GameObject("_Menu01PlayModeKanitSurucu");
                UnityEngine.Object.DontDestroyOnLoad(go);
                Surucu s = go.AddComponent<Surucu>();
                s.Baslat(mod);
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                _surucuBaslatildi = false;
            }
        }

        private static void GameViewBoyutVeGizmoAyarla(int w, int h, bool gizmoAcik)
        {
            try
            {
                Assembly editorAsm = typeof(UnityEditor.Editor).Assembly;
                Type gvType = editorAsm.GetType("UnityEditor.GameView");
                if (gvType == null) return;

                EditorWindow gv = EditorWindow.GetWindow(gvType, false, "Game", false);
                if (gv == null) return;

                PropertyInfo drawGizmosProp = gvType.GetProperty("drawGizmos", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (drawGizmosProp != null && drawGizmosProp.CanWrite)
                {
                    drawGizmosProp.SetValue(gv, gizmoAcik, null);
                }

                // Sabit çözünürlük ekle / seç
                Type sizesType = editorAsm.GetType("UnityEditor.GameViewSizes");
                Type singletonType = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
                object sizesInstance = singletonType.GetProperty("instance").GetValue(null, null);
                MethodInfo currentGroupMethod = sizesType.GetMethod("GetGroup");
                Type groupTypeEnum = typeof(UnityEditor.GameViewSizeGroupType);
                object currentGroupType = Enum.ToObject(groupTypeEnum, (int)BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
                if ((int)currentGroupType == 0) currentGroupType = GameViewSizeGroupType.Standalone;
                object group = currentGroupMethod.Invoke(sizesInstance, new[] { currentGroupType });

                int foundIdx = -1;
                int totalCount = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null);
                MethodInfo getSize = group.GetType().GetMethod("GetGameViewSize");
                for (int i = 0; i < totalCount; i++)
                {
                    object sz = getSize.Invoke(group, new object[] { i });
                    int sw = (int)sz.GetType().GetProperty("width").GetValue(sz, null);
                    int sh = (int)sz.GetType().GetProperty("height").GetValue(sz, null);
                    if (sw == w && sh == h)
                    {
                        foundIdx = i;
                        break;
                    }
                }

                if (foundIdx < 0)
                {
                    Type gvSizeType = editorAsm.GetType("UnityEditor.GameViewSize");
                    Type gvSizeTypeEnum = editorAsm.GetType("UnityEditor.GameViewSizeType");
                    object fixedRes = Enum.Parse(gvSizeTypeEnum, "FixedResolution");
                    ConstructorInfo ctor = gvSizeType.GetConstructor(new[] { gvSizeTypeEnum, typeof(int), typeof(int), typeof(string) });
                    object newSize = ctor.Invoke(new object[] { fixedRes, w, h, $"GB_{w}x{h}" });
                    group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { newSize });
                    foundIdx = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null) - 1;
                }

                PropertyInfo selectedIdxProp = gvType.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (selectedIdxProp != null && selectedIdxProp.CanWrite)
                {
                    selectedIdxProp.SetValue(gv, foundIdx, null);
                }

                gv.Focus();
                gv.Repaint();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("ANAMENU01_GAMEVIEW_AYAR_UYARI: " + ex.Message);
            }
        }

        private sealed class Surucu : MonoBehaviour
        {
            private string _mod;
            private string _kosuYol;

            public void Baslat(string mod)
            {
                _mod = mod;
                _kosuYol = KosuKlasoru();
                StartCoroutine(Calistir());
            }

            private IEnumerator Calistir()
            {
                yield return null;
                yield return null;

                if (_mod == ModOnce)
                    yield return OnceVeTeshis();
                else if (_mod == ModSonra)
                    yield return SonraVePlayModeKaydi();

                SessionState.EraseString(PrefModAnahtari);
                yield return new WaitForSecondsRealtime(0.25f);
                EditorApplication.isPlaying = false;
            }

            private IEnumerator GameViewYakala(string dosyaAdi, int w, int h)
            {
                yield return new WaitForEndOfFrame();
                string tamYol = Path.Combine(_kosuYol, dosyaAdi);
                string klasor = Path.GetDirectoryName(tamYol);
                if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
                    Directory.CreateDirectory(klasor);

                Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
                if (tex != null)
                {
                    File.WriteAllBytes(tamYol, tex.EncodeToPNG());
                    Destroy(tex);
                }
                else
                {
                    ScreenCapture.CaptureScreenshot(tamYol);
                    yield return null;
                }
            }

            private IEnumerator KameraRtYakala(Camera cam, string dosyaAdi, int w, int h)
            {
                yield return new WaitForEndOfFrame();
                RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGBHalf);
                rt.antiAliasing = 1;
                rt.Create();
                RenderTexture prevTarget = cam.targetTexture;
                RenderTexture prevActive = RenderTexture.active;
                cam.targetTexture = rt;
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = rt;
                Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(_kosuYol, dosyaAdi), tex.EncodeToPNG());
                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                rt.Release();
                Destroy(rt);
                Destroy(tex);
            }

            private IEnumerator OnceVeTeshis()
            {
                GameViewBoyutVeGizmoAyarla(1080, 1920, false);
                yield return null;
                yield return null;

                Camera menuCam = GameObject.Find("MenuKamera")?.GetComponent<Camera>();
                Canvas canvas = FindAnyObjectByType<Canvas>();
                AnaMenuV2Kontrolcu ui = FindAnyObjectByType<AnaMenuV2Kontrolcu>();
                AnaMenuV2AtmosferKontrolcu atm = FindAnyObjectByType<AnaMenuV2AtmosferKontrolcu>();
                UniversalAdditionalCameraData camData = menuCam != null ? menuCam.GetUniversalAdditionalCameraData() : null;

                if (menuCam == null || ui == null)
                {
                    Debug.LogError("ANAMENU01_ONCE_HATA: MenuKamera veya AnaMenuV2Kontrolcu bulunamadı.");
                    yield break;
                }

                // Sabit poz: t=9.2s (normal kareyle aynı)
                if (atm != null)
                {
                    atm.enabled = false;
                    atm.ZamaniOrnekle(9.2f);
                }
                yield return null;
                yield return null;

                // 1) ÖNCE gerçek Game View kareleri
                yield return GameViewYakala("once-normal.png", 1080, 1920);
                ui.SekmeSec(0, true); // Sera
                yield return null;
                yield return null;
                yield return GameViewYakala("once-sera.png", 1080, 1920);
                ui.SekmeSec(1, true); // Atölye
                yield return null;
                yield return null;
                yield return GameViewYakala("once-atolye.png", 1080, 1920);
                ui.SekmeSec(2, true); // Oyna
                yield return null;
                yield return null;

                // 2) Tek-değişkenli beyaz leke / Bloom A/B teşhisi (aynı poz, gizmos kapalı)
                // 2a. Baz kare (Game View)
                yield return GameViewYakala("leke-00-baz.png", 1080, 1920);

                // Aktif Bloom bileşenini bul (Volume / URP asset volume)
                Bloom aktifBloom = null;
                bool eskiBloomActive = true;
                float eskiBloomIntensity = 0f;
                Volume[] vols = FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                StringBuilder teshisLog = new StringBuilder();
                teshisLog.AppendLine("=== BEYAZ LEKE TESHIS RAPORU ===");
                teshisLog.AppendLine($"GameView_Screen={Screen.width}x{Screen.height}");
                teshisLog.AppendLine($"Canvas_RenderMode={(canvas != null ? canvas.renderMode.ToString() : "null")}");
                teshisLog.AppendLine($"Camera_HDR={(menuCam.allowHDR)} PostProc={(camData != null && camData.renderPostProcessing)}");

                foreach (Volume v in vols)
                {
                    teshisLog.AppendLine($"Volume '{v.name}' priority={v.priority} profile={(v.sharedProfile != null ? v.sharedProfile.name : "null")} compCount={(v.sharedProfile != null ? v.sharedProfile.components.Count : 0)}");
                    if (v.sharedProfile != null)
                    {
                        int nullCount = 0;
                        foreach (var c in v.sharedProfile.components) if (c == null) nullCount++;
                        teshisLog.AppendLine($"  nullComponents={nullCount}");
                    }
                }

                // URP global default / RPAsset volume kontrolü
                if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
                {
                    teshisLog.AppendLine($"URP_Asset={urpAsset.name} supportsHDR={urpAsset.supportsHDR} volumeProfile={(urpAsset.volumeProfile != null ? urpAsset.volumeProfile.name : "null")}");
                    if (urpAsset.volumeProfile != null && urpAsset.volumeProfile.TryGet<Bloom>(out Bloom b))
                    {
                        aktifBloom = b;
                        eskiBloomActive = b.active;
                        eskiBloomIntensity = b.intensity.value;
                        teshisLog.AppendLine($"  URP_Bloom: active={b.active} threshold={b.threshold.value} intensity={b.intensity.value} scatter={b.scatter.value}");
                    }
                }

                // Işık listesi
                Light[] lights = FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                var noktaIsiklar = new List<(Light l, bool enabled)>();
                foreach (Light l in lights)
                {
                    teshisLog.AppendLine($"Light '{l.name}' type={l.type} intensity={l.intensity:F2} range={l.range:F2} pos={l.transform.position} enabled={l.enabled}");
                    if (l.type == LightType.Point)
                    {
                        noktaIsiklar.Add((l, l.enabled));
                    }
                }

                // 2b. Yalnız Bloom kapalı
                if (aktifBloom != null)
                {
                    aktifBloom.intensity.Override(0f);
                    aktifBloom.active = false;
                }
                yield return null;
                yield return null;
                yield return GameViewYakala("leke-01-bloom-kapali.png", 1080, 1920);
                // Geri al
                if (aktifBloom != null)
                {
                    aktifBloom.intensity.Override(eskiBloomIntensity);
                    aktifBloom.active = eskiBloomActive;
                }

                // 2c. Yalnız nokta ışıkları kapalı
                foreach (var pair in noktaIsiklar) pair.l.enabled = false;
                yield return null;
                yield return null;
                yield return GameViewYakala("leke-02-nokta-isik-kapali.png", 1080, 1920);
                // Geri al
                foreach (var pair in noktaIsiklar) pair.l.enabled = pair.enabled;

                // 2d. Yalnız kamera post-processing kapalı
                bool eskiPP = camData != null && camData.renderPostProcessing;
                if (camData != null) camData.renderPostProcessing = false;
                yield return null;
                yield return null;
                yield return GameViewYakala("leke-03-postproc-kapali.png", 1080, 1920);
                // Geri al
                if (camData != null) camData.renderPostProcessing = eskiPP;

                // 2e. Yalnız Canvas ScreenSpaceOverlay (Sera açık)
                if (canvas != null)
                {
                    RenderMode eskiMode = canvas.renderMode;
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    ui.SekmeSec(0, true);
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("leke-04-canvas-overlay-sera.png", 1080, 1920);
                    canvas.renderMode = eskiMode;
                    ui.SekmeSec(2, true);
                }

                // 2f. HDR RenderTexture karşılaştırması (eski ARGB32'nin gizleyip gizlemediğini görmek için)
                if (menuCam != null)
                {
                    yield return KameraRtYakala(menuCam, "leke-05-hdr-rt.png", 1080, 1920);
                }

                File.WriteAllText(Path.Combine(_kosuYol, "beyaz-leke-teshis.txt"), teshisLog.ToString(), Encoding.UTF8);
                Debug.Log("ANAMENU01_ONCE_TESHIS_TAMAM\n" + teshisLog);
            }

            private IEnumerator SonraVePlayModeKaydi()
            {
                GameViewBoyutVeGizmoAyarla(1080, 1920, false);
                yield return null;
                yield return null;

                Camera menuCam = GameObject.Find("MenuKamera")?.GetComponent<Camera>();
                Canvas canvas = FindAnyObjectByType<Canvas>();
                GuvenliAlanUyarlayici safe = FindAnyObjectByType<GuvenliAlanUyarlayici>();
                AnaMenuV2Kontrolcu ui = FindAnyObjectByType<AnaMenuV2Kontrolcu>();
                AnaMenuV2AtmosferKontrolcu atm = FindAnyObjectByType<AnaMenuV2AtmosferKontrolcu>();
                MenuKameraUyarlayici kamUyar = menuCam != null ? menuCam.GetComponent<MenuKameraUyarlayici>() : null;

                if (menuCam == null || ui == null || atm == null || safe == null)
                {
                    Debug.LogError("ANAMENU01_SONRA_HATA: Gerekli sahne bileşenleri eksik.");
                    yield break;
                }

                ui.TestKipi = true;

                // Profil yedeği
                string eskiAd = OyuncuProfili.OyuncuAdi;
                int eskiPolen = OyuncuProfili.Polen;
                int eskiSeviye = OyuncuProfili.Seviye;
                int eskiDalga = OyuncuProfili.MevcutDalga;
                bool eskiAz = OyuncuProfili.AzHareket;
                bool eskiSes = OyuncuProfili.SesAcik;

                StringBuilder csv = new StringBuilder();
                csv.AppendLine("kontrol,deger,beklenen,durum");
                Dictionary<string, int[]> targets9x16 = new Dictionary<string, int[]>();
                Dictionary<string, int[]> targets9x20 = new Dictionary<string, int[]>();

                try
                {
                    // Atmosfer canlı akış kapalı, LateUpdate (hammer ofset) her zaman aktif!
                    atm.CanliAkis = false;

                    // --- 1) 9:16 Normal ---
                    ProfilAyarla("Ali", 240, 1, 1, false, true);
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    ui.ProfiliYenile();
                    safe.OzelGuvenliAlanAyarla(true, 0f, 0f, 0f, 0f, 1080, 1920);
                    if (kamUyar != null) kamUyar.Uygula();
                    atm.ZamaniOrnekle(9.0f);
                    if (ui.BiletButon != null) ui.BiletButon.BasiliDurumOrnekle(0f, false);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("normal.png", 1080, 1920);
                    targets9x16 = ui.HedefKutulariniOlc(1080, 1920);

                    // --- 2) Sera Açık ---
                    ui.SekmeSec(0, true);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("sera-acik.png", 1080, 1920);

                    // --- 3) Değişim (Uzun ad + Atölye açık) ---
                    ProfilAyarla("Ali Botanik İstasyon Şefi", 2480, 24, 11, false, true);
                    ui.ProfiliYenile();
                    ui.SekmeSec(1, true);
                    atm.ZamaniOrnekle(12.0f);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("degisim.png", 1080, 1920);

                    bool cakismaYok = UzunAdCakismaKontrol(ui, 1080, 1920, out float adSagPx, out float polenSolPx);
                    CsvSatir(csv, "uzun_ad_polen_bosluk_px", (polenSolPx - adSagPx).ToString("F1", CultureInfo.InvariantCulture), ">8.0", cakismaYok);

                    // --- 4) Katman ve Çizici Kapatma Kanıtları ---
                    ProfilAyarla("Ali", 240, 1, 1, false, true);
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    ui.ProfiliYenile();
                    atm.ZamaniOrnekle(9.0f);
                    Canvas.ForceUpdateCanvases();

                    ui.KatmanArayuzAyarla(false);
                    yield return null;
                    yield return GameViewYakala("katman-hud-kapali.png", 1080, 1920);
                    ui.KatmanArayuzAyarla(true);

                    atm.CiziciGorunurluguAyarla(false, true, true);
                    yield return null;
                    yield return GameViewYakala("katman-mira-kapali.png", 1080, 1920);

                    atm.CiziciGorunurluguAyarla(true, false, true);
                    yield return null;
                    yield return GameViewYakala("katman-pirpir-kapali.png", 1080, 1920);

                    atm.CiziciGorunurluguAyarla(true, true, false);
                    yield return null;
                    yield return GameViewYakala("katman-cekic-kapali.png", 1080, 1920);
                    atm.CiziciGorunurluguAyarla(true, true, true);

                    // --- 5) Yüz + Göz + Pırpır Yakın Plan ---
                    Vector3 eskiKamPos = menuCam.transform.position;
                    float eskiOrtho = menuCam.orthographicSize;
                    if (kamUyar != null) kamUyar.enabled = false;
                    ui.KatmanArayuzAyarla(false);
                    Vector3 yakinHedef = atm.YuzOdakNoktasi();
                    menuCam.transform.position = yakinHedef - menuCam.transform.forward * 10f;
                    menuCam.orthographicSize = 0.72f;
                    yield return null;
                    yield return GameViewYakala("yuz-yakin.png", 1080, 1920);
                    menuCam.transform.position = eskiKamPos;
                    menuCam.orthographicSize = eskiOrtho;
                    if (kamUyar != null) kamUyar.enabled = true;
                    ui.KatmanArayuzAyarla(true);

                    // --- 6) Bilet 0 / 75 / 200 ms ---
                    atm.ZamaniOrnekle(9.0f);
                    ui.BiletButon.BasiliDurumOrnekle(0f, false);
                    float olcek0 = ui.BiletButon.GorselOlcek.x;
                    yield return null;
                    yield return GameViewYakala("hareket-bilet-0ms.png", 1080, 1920);

                    ui.BiletButon.BasiliDurumOrnekle(75f, false);
                    float olcek75 = ui.BiletButon.GorselOlcek.x;
                    yield return null;
                    yield return GameViewYakala("hareket-bilet-75ms.png", 1080, 1920);

                    ui.BiletButon.BasiliDurumOrnekle(200f, false);
                    float olcek200 = ui.BiletButon.GorselOlcek.x;
                    yield return null;
                    yield return GameViewYakala("hareket-bilet-200ms.png", 1080, 1920);

                    ui.BiletButon.BasiliDurumOrnekle(75f, true);
                    float olcekAz75 = ui.BiletButon.GorselOlcek.x;
                    ui.BiletButon.BasiliDurumOrnekle(0f, false);

                    CsvSatir(csv, "bilet_0ms_olcek", olcek0.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcek0 - 1f) < 0.005f);
                    CsvSatir(csv, "bilet_75ms_olcek", olcek75.ToString("F3", CultureInfo.InvariantCulture), "0.965", Mathf.Abs(olcek75 - 0.965f) < 0.005f);
                    CsvSatir(csv, "bilet_200ms_olcek", olcek200.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcek200 - 1f) < 0.005f);
                    CsvSatir(csv, "bilet_az_hareket_75ms_olcek", olcekAz75.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcekAz75 - 1f) < 0.002f);

                    // --- 7) Tramvay 0 / 9 / 18 sn geçiş kanıtları ---
                    atm.ZamaniOrnekle(0.0f);
                    float t0x = atm.SonTramvayX;
                    yield return null;
                    yield return GameViewYakala("tramvay-0s.png", 1080, 1920);

                    atm.ZamaniOrnekle(9.0f);
                    float t9x = atm.SonTramvayX;
                    yield return null;
                    yield return GameViewYakala("tramvay-9s.png", 1080, 1920);

                    atm.ZamaniOrnekle(17.9f);
                    float t18x = atm.SonTramvayX;
                    yield return null;
                    yield return GameViewYakala("tramvay-18s.png", 1080, 1920);

                    float delta09 = Mathf.Abs(t9x - t0x);
                    float delta918 = Mathf.Abs(t18x - t9x);
                    bool ayniYon = Mathf.Sign(t9x - t0x) == Mathf.Sign(t18x - t9x);
                    CsvSatir(csv, "tramvay_0s_x", t0x.ToString("F3", CultureInfo.InvariantCulture), "baslangic", true);
                    CsvSatir(csv, "tramvay_9s_x", t9x.ToString("F3", CultureInfo.InvariantCulture), "tutarli_ilerleme", delta09 > 0.35f);
                    CsvSatir(csv, "tramvay_18s_x", t18x.ToString("F3", CultureInfo.InvariantCulture), "tutarli_ilerleme", delta918 > 0.35f && ayniYon);
                    CsvSatir(csv, "tramvay_toplam_mesafe_m", Mathf.Abs(t18x - t0x).ToString("F3", CultureInfo.InvariantCulture), ">0.75", Mathf.Abs(t18x - t0x) > 0.75f);
                    CsvSatir(csv, "menu_idle_klip_sn", atm.MenuIdleSuresiSn.ToString("F2", CultureInfo.InvariantCulture), "3.60", Mathf.Abs(atm.MenuIdleSuresiSn - 3.60f) < 0.05f);

                    // --- 8) 9:20 (1080x2400) ---
                    GameViewBoyutVeGizmoAyarla(1080, 2400, false);
                    safe.OzelGuvenliAlanAyarla(true, 0f, 96f, 0f, 72f, 1080, 2400);
                    if (kamUyar != null) kamUyar.Uygula();
                    atm.ZamaniOrnekle(9.0f);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("uzun.png", 1080, 2400);
                    targets9x20 = ui.HedefKutulariniOlc(1080, 2400);

                    ProfilAyarla("Ali Botanik İstasyon Şefi", 2480, 24, 11, true, false);
                    ui.ProfiliYenile();
                    ui.AyarlarPaneliAc(true);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    yield return GameViewYakala("uzun-degisim.png", 1080, 2400);

                    // --- 9) Davranış Testleri (Dışarı bırakma, çift basma, perde kilidi) ---
                    GameViewBoyutVeGizmoAyarla(1080, 1920, false);
                    ProfilAyarla("Ali", 240, 1, 1, false, true);
                    safe.OzelGuvenliAlanAyarla(true, 0f, 0f, 0f, 0f, 1080, 1920);
                    if (kamUyar != null) kamUyar.Uygula();
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    ui.ProfiliYenile();
                    ui.BiletButon.KilidiSifirla();
                    EventSystem es = FindAnyObjectByType<EventSystem>();
                    PointerEventData ped = new PointerEventData(es);
                    int baslangicGecis = ui.GecisSayisi;
                    StringBuilder olayLog = new StringBuilder();
                    olayLog.AppendLine("senaryo,t_ms,olay,gecis_sayisi,kilitli");

                    // A: Dışarı sürükle bırak
                    olayLog.AppendLine($"disari_birakma,0,PointerDown,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                    ui.BiletButon.OnPointerDown(ped);
                    olayLog.AppendLine($"disari_birakma,40,PointerExit,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                    ui.BiletButon.OnPointerExit(ped);
                    ui.BiletButon.OnPointerUp(ped);
                    ui.BiletButon.OnPointerClick(ped);
                    olayLog.AppendLine($"disari_birakma,90,PointerClick_Ignored,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                    int disariSonuc = ui.GecisSayisi - baslangicGecis;
                    CsvSatir(csv, "bilet_disari_birakma_gecis", disariSonuc.ToString(), "0", disariSonuc == 0);

                    // B: Çift basma
                    ui.BiletButon.KilidiSifirla();
                    ui.BiletButon.OnPointerDown(ped);
                    ui.BiletButon.OnPointerUp(ped);
                    ui.BiletButon.OnPointerClick(ped);
                    olayLog.AppendLine($"cift_basma,75,Click1,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                    ui.BiletButon.OnPointerDown(ped);
                    ui.BiletButon.OnPointerUp(ped);
                    ui.BiletButon.OnPointerClick(ped);
                    olayLog.AppendLine($"cift_basma,110,Click2_Blocked,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                    int ciftSonuc = ui.GecisSayisi - baslangicGecis;
                    CsvSatir(csv, "bilet_cift_basma_gecis", ciftSonuc.ToString(), "1", ciftSonuc == 1);

                    // C: Panel açıkken perde raycast engeli (arka bilet etkileşimsiz)
                    ui.BiletButon.KilidiSifirla();
                    ui.SekmeSec(0, true);
                    yield return null;
                    bool perdeAktif = ui.CekmecePerdeAktifMi;
                    int perdeOnce = ui.GecisSayisi;
                    ui.PerdeTikla();
                    int perdeSonrasiGecis = ui.GecisSayisi - perdeOnce;
                    bool perdeKapatti = !ui.CekmecePerdeAktifMi && ui.AktifSekmeIndeks == 2;
                    olayLog.AppendLine($"perde_engeli,0,PanelAcik_PerdeAktif,{perdeSonrasiGecis},{perdeAktif}");
                    olayLog.AppendLine($"perde_engeli,60,PerdeTiklandi_Kapandi,{perdeSonrasiGecis},{perdeKapatti}");
                    CsvSatir(csv, "panel_perde_aktif", perdeAktif.ToString(), "True", perdeAktif);
                    CsvSatir(csv, "panel_perde_arka_bilet_gecis", perdeSonrasiGecis.ToString(), "0", perdeSonrasiGecis == 0);
                    CsvSatir(csv, "panel_perde_kapatma", perdeKapatti.ToString(), "True", perdeKapatti);

                    File.WriteAllText(Path.Combine(_kosuYol, "bilet-olaylari.csv"), olayLog.ToString(), Encoding.UTF8);

                    // --- 10) Gerçek Zamanlı 9 sn Play Mode Kare Dizisi ---
                    string pmKlasor = Path.Combine(_kosuYol, "playmode_frames");
                    Directory.CreateDirectory(pmKlasor);
                    StringBuilder pmLog = new StringBuilder();
                    pmLog.AppendLine("kare,t_sn,animator_norm,tramvay_x,fps");
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    atm.CanliAkis = true;
                    atm.ZamaniOrnekle(0f);
                    Canvas.ForceUpdateCanvases();
                    yield return null;
                    yield return null;
                    float baslangicT = Time.unscaledTime;
                    int kareNo = 0;
                    float sonrakiYakalama = 0f;
                    while (Time.unscaledTime - baslangicT < 9.0f && kareNo < 38)
                    {
                        float gecen = Time.unscaledTime - baslangicT;
                        if (gecen >= sonrakiYakalama)
                        {
                            string ad = $"playmode_frames/frame_{kareNo:000}.png";
                            yield return GameViewYakala(ad, 1080, 1920);
                            float fps = Time.unscaledDeltaTime > 0.0001f ? (1f / Time.unscaledDeltaTime) : 0f;
                            pmLog.AppendLine(string.Format(CultureInfo.InvariantCulture,
                                "{0},{1:F3},{2:F3},{3:F3},{4:F1}",
                                kareNo, gecen, atm.SonAnimatorNorm, atm.SonTramvayX, fps));
                            kareNo++;
                            sonrakiYakalama += 0.25f;
                        }
                        else
                        {
                            yield return null;
                        }
                    }
                    File.WriteAllText(Path.Combine(_kosuYol, "playmode-olcum.csv"), pmLog.ToString(), Encoding.UTF8);
                    CsvSatir(csv, "playmode_kare_sayisi", kareNo.ToString(), ">=30", kareNo >= 30);

                    // CSV ve kanit.json kaydet
                    File.WriteAllText(Path.Combine(_kosuYol, "hareket-gunlugu.csv"), csv.ToString(), Encoding.UTF8);
                    string kanitJson = KanitJsonOlustur(targets9x16, targets9x20, kareNo);
                    File.WriteAllText(Path.Combine(_kosuYol, "kanit.json"), kanitJson, Encoding.UTF8);

                    bool okT16 = HedefleriDenetle(targets9x16, 1080, 1920, 0, 0, 0, 0, out string m16);
                    bool okT20 = HedefleriDenetle(targets9x20, 1080, 2400, 0, 96, 0, 72, out string m20);
                    Debug.Log($"ANAMENU01_SONRA_KANIT_TAMAM\nRUN={RunId}\n9x16_targets={(okT16 ? "GECTI" : "DUZELT")} ({m16})\n9x20_targets={(okT20 ? "GECTI" : "DUZELT")} ({m20})\nPLAYMODE_KARELER={kareNo}");
                }
                finally
                {
                    ProfilAyarla(eskiAd, eskiPolen, eskiSeviye, eskiDalga, eskiAz, eskiSes);
                    ui.TestKipi = false;
                }
            }

            private static bool UzunAdCakismaKontrol(AnaMenuV2Kontrolcu ui, int w, int h, out float adSagPx, out float polenSolPx)
            {
                adSagPx = 0f;
                polenSolPx = w;
                if (ui.OyuncuAdiRect == null || ui.PolenKapsulRect == null) return false;

                Vector3[] cAd = new Vector3[4];
                Vector3[] cPol = new Vector3[4];
                ui.OyuncuAdiRect.GetWorldCorners(cAd);
                ui.PolenKapsulRect.GetWorldCorners(cPol);
                float sx = Screen.width > 0 ? (float)w / Screen.width : 1f;
                adSagPx = RectTransformUtility.WorldToScreenPoint(null, cAd[2]).x * sx;
                polenSolPx = RectTransformUtility.WorldToScreenPoint(null, cPol[0]).x * sx;
                return (polenSolPx - adSagPx) >= 8f;
            }

            private static string KanitJsonOlustur(Dictionary<string, int[]> t9x16, Dictionary<string, int[]> t9x20, int pmKare)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"screen\": \"01\",");
                sb.AppendLine($"  \"run\": \"{RunId}\",");
                sb.AppendLine("  \"build\": \"GorselV2-AnaMenu-Menu01-Unity6000.7.1f1\",");
                sb.AppendLine("  \"scope\": \"playmode-editor\",");
                sb.AppendLine("  \"source\": \"Assets/Glowbite/Scenes/AnaMenu.unity\",");
                sb.AppendLine($"  \"playmodeFrames\": {pmKare},");
                sb.AppendLine("  \"fps\": 60,");
                sb.AppendLine("  \"events\": [],");
                sb.AppendLine("  \"views\": [");
                AppendView(sb, "9x16", "normal.png", "degisim.png", t9x16, true);
                AppendView(sb, "9x20", "uzun.png", "uzun-degisim.png", t9x20, false);
                sb.AppendLine("  ],");
                sb.AppendLine("  \"frames\": [\"tramvay-0s.png\", \"tramvay-9s.png\", \"tramvay-18s.png\"],");
                sb.AppendLine("  \"report\": \"inceleme.md\"");
                sb.AppendLine("}");
                return sb.ToString();
            }

            private static void AppendView(StringBuilder sb, string id, string img, string stateImg, Dictionary<string, int[]> targets, bool virgul)
            {
                sb.AppendLine("    {");
                sb.AppendLine($"      \"id\": \"{id}\",");
                sb.AppendLine($"      \"image\": \"{img}\",");
                sb.AppendLine($"      \"stateImage\": \"{stateImg}\",");
                sb.AppendLine("      \"targets\": [");
                int idx = 0;
                foreach (var kv in targets)
                {
                    idx++;
                    string comma = idx < targets.Count ? "," : "";
                    int[] r = kv.Value;
                    sb.AppendLine($"        {{ \"id\": \"{kv.Key}\", \"xywhPx\": [{r[0]}, {r[1]}, {r[2]}, {r[3]}] }}{comma}");
                }
                sb.AppendLine("      ]");
                sb.AppendLine(virgul ? "    }," : "    }");
            }

            private static bool HedefleriDenetle(Dictionary<string, int[]> boxes, int w, int h, int l, int t, int r, int b, out string msg)
            {
                string[] zorunlu = { "ticket", "nav0", "nav1", "nav2", "nav3", "nav4" };
                foreach (string z in zorunlu)
                {
                    if (!boxes.ContainsKey(z)) { msg = "Eksik hedef: " + z; return false; }
                }
                var list = new List<KeyValuePair<string, int[]>>(boxes);
                for (int i = 0; i < list.Count; i++)
                {
                    int[] a = list[i].Value;
                    if (Math.Min(a[2], a[3]) < 144) { msg = $"Kucuk hedef: {list[i].Key} ({a[2]}x{a[3]})"; return false; }
                    if (a[0] < l || a[1] < t || a[0] + a[2] > w - r || a[1] + a[3] > h - b)
                    { msg = $"Guvenli alan disinda: {list[i].Key} [{a[0]},{a[1]},{a[2]},{a[3]}]"; return false; }
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        int[] o = list[j].Value;
                        bool ayrik = Math.Min(a[0] + a[2], o[0] + o[2]) <= Math.Max(a[0], o[0]) ||
                                     Math.Min(a[1] + a[3], o[1] + o[3]) <= Math.Max(a[1], o[1]);
                        if (!ayrik) { msg = $"Cakisma: {list[i].Key} / {list[j].Key}"; return false; }
                    }
                }
                msg = $"{boxes.Count} hedef uygun";
                return true;
            }

            private static void ProfilAyarla(string ad, int polen, int seviye, int dalga, bool azHareket, bool sesAcik)
            {
                OyuncuProfili.OyuncuAdi = ad;
                OyuncuProfili.Polen = polen;
                OyuncuProfili.Seviye = seviye;
                OyuncuProfili.MevcutDalga = dalga;
                OyuncuProfili.AzHareket = azHareket;
                OyuncuProfili.SesAcik = sesAcik;
            }

            private static void CsvSatir(StringBuilder sb, string k, string v, string b, bool ok)
            {
                sb.AppendLine($"{k},{v},{b},{(ok ? "GECTI" : "KALDI")}");
            }
        }
    }
}
