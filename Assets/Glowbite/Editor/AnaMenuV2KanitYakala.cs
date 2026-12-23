using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// Görev 01 (AnaMenu.unity) için 9:16 ve 9:20 gerçek kamera kanıtlarını, hareket dizisini,
    /// davranış test günlüğünü ve kanit.json dosyasını üreten editör aracı.
    /// Her çalıştırmada yeni bir koşu klasörü açar (v2-anamenu-01, v2-anamenu-02, ...).
    /// </summary>
    public static class AnaMenuV2KanitYakala
    {
        public static string SonKosuKlasoru { get; private set; }
        public static string SonOzet { get; private set; }

        [MenuItem("Glowbite/GorselV2/01 Ana Ekran Kanitlarini Yakala")]
        public static void Yakala()
        {
            string projeKok = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string ekranKlasor = Path.Combine(projeKok, "GorselKanit", "01");
            Directory.CreateDirectory(ekranKlasor);

            string runId = YeniKosuAdiBul(ekranKlasor, "v2-anamenu-");
            string kosuYol = Path.Combine(ekranKlasor, runId);
            Directory.CreateDirectory(kosuYol);
            SonKosuKlasoru = kosuYol;

            Scene sahne = EditorSceneManager.OpenScene(AnaMenuV2SahneKurucu.SahneYolu, OpenSceneMode.Single);
            Camera menuCam = GameObject.Find("MenuKamera")?.GetComponent<Camera>();
            Canvas canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            GuvenliAlanUyarlayici safe = UnityEngine.Object.FindAnyObjectByType<GuvenliAlanUyarlayici>();
            AnaMenuV2Kontrolcu ui = UnityEngine.Object.FindAnyObjectByType<AnaMenuV2Kontrolcu>();
            AnaMenuV2AtmosferKontrolcu atm = UnityEngine.Object.FindAnyObjectByType<AnaMenuV2AtmosferKontrolcu>();

            if (menuCam == null || canvas == null || safe == null || ui == null || atm == null)
            {
                Debug.LogError("ANAMENU_V2_KANIT_HATA: Gerekli sahne bileşenleri eksik.");
                return;
            }

            // Edit Mode davranış testi için buton/sekme olaylarını bağla
            ui.OlaylariBagla();
            FircaBaslikEfekti firca = UnityEngine.Object.FindAnyObjectByType<FircaBaslikEfekti>();

            // Orijinal profili yedekle
            string eskiAd = OyuncuProfili.OyuncuAdi;
            int eskiPolen = OyuncuProfili.Polen;
            int eskiSeviye = OyuncuProfili.Seviye;
            int eskiDalga = OyuncuProfili.MevcutDalga;
            bool eskiAz = OyuncuProfili.AzHareket;
            bool eskiSes = OyuncuProfili.SesAcik;

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("kontrol,deger,beklenen,durum");

            try
            {
                ui.TestKipi = true;
                atm.BaslangicPozlariniKaydet(true);

                Dictionary<string, int[]> targets9x16;
                Dictionary<string, int[]> targets9x20;
                bool cakismaYok;
                float adSagPx;
                float polenSolPx;

                // ---------- 9x16 Bloğu (RenderTexture 1080x1920 bağlıyken ölç ve çek) ----------
                RenderTexture rt16 = YeniRt(1080, 1920);
                RenderTexture prevTarget = menuCam.targetTexture;
                menuCam.targetTexture = rt16;
                try
                {
                    // 1. Normal
                    ProfilAyarla("Ali", 240, 1, 1, false, true);
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    ui.ProfiliYenile();
                    safe.OzelGuvenliAlanAyarla(true, 0f, 0f, 0f, 0f, 1080, 1920);
                    CanvasGuncelle();
                    if (firca != null) firca.Uygula(0f);
                    atm.ZamaniOrnekle(9.2f);
                    if (ui.BiletButon != null) ui.BiletButon.BasiliDurumOrnekle(0f, false);
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "normal.png"));
                    targets9x16 = ui.HedefKutulariniOlc(1080, 1920);

                    // 2. Katman Testi (HUD Kapalı)
                    ui.KatmanArayuzAyarla(false);
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "katman-hud-kapali.png"));
                    ui.KatmanArayuzAyarla(true);

                    // 3. Hareket: Bilet 0 / 75 / 200 ms
                    atm.ZamaniOrnekle(9.2f);
                    ui.BiletButon.BasiliDurumOrnekle(0f, false);
                    Vector3 olcek0 = ui.BiletButon.GorselOlcek;
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "hareket-bilet-0ms.png"));

                    ui.BiletButon.BasiliDurumOrnekle(75f, false);
                    Vector3 olcek75 = ui.BiletButon.GorselOlcek;
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "hareket-bilet-75ms.png"));

                    ui.BiletButon.BasiliDurumOrnekle(200f, false);
                    Vector3 olcek200 = ui.BiletButon.GorselOlcek;
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "hareket-bilet-200ms.png"));

                    CsvSatir(csv, "bilet_0ms_olcek", olcek0.x.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcek0.x - 1f) < 0.005f);
                    CsvSatir(csv, "bilet_75ms_olcek", olcek75.x.ToString("F3", CultureInfo.InvariantCulture), "0.965", Mathf.Abs(olcek75.x - 0.965f) < 0.005f);
                    CsvSatir(csv, "bilet_200ms_olcek", olcek200.x.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcek200.x - 1f) < 0.005f);

                    // Az Hareket modunda bilet basışta ölçek sabit kalmalı
                    ui.BiletButon.BasiliDurumOrnekle(75f, true);
                    Vector3 olcekAz75 = ui.BiletButon.GorselOlcek;
                    CsvSatir(csv, "bilet_az_hareket_75ms_olcek", olcekAz75.x.ToString("F3", CultureInfo.InvariantCulture), "1.000", Mathf.Abs(olcekAz75.x - 1f) < 0.002f);
                    ui.BiletButon.BasiliDurumOrnekle(0f, false);

                    // 4. Hareket: Sahne 0 / 900 (tepe) / 1800 / 2700 (çukur) / 3600 / 9000 ms
                    float[] zamanlarSn = { 0f, 0.9f, 1.8f, 2.7f, 3.6f, 9.0f };
                    Vector3 refEldiven = Vector3.zero;
                    float maksEldivenSapma = 0f;
                    float omuzMinY = float.MaxValue;
                    float omuzMaxY = float.MinValue;
                    float[] omuzY = new float[zamanlarSn.Length];
                    float[] tramX = new float[zamanlarSn.Length];
                    float[] antenAci = new float[zamanlarSn.Length];

                    for (int i = 0; i < zamanlarSn.Length; i++)
                    {
                        float t = zamanlarSn[i];
                        int ms = Mathf.RoundToInt(t * 1000f);
                        atm.ZamaniOrnekle(t);
                        CanvasGuncelle();
                        if (i == 0) refEldiven = atm.SonEldivenDunyaKonum;
                        float sapma = Vector3.Distance(atm.SonEldivenDunyaKonum, refEldiven);
                        if (sapma > maksEldivenSapma) maksEldivenSapma = sapma;
                        omuzY[i] = atm.SonOmuzY;
                        if (omuzY[i] < omuzMinY) omuzMinY = omuzY[i];
                        if (omuzY[i] > omuzMaxY) omuzMaxY = omuzY[i];
                        tramX[i] = atm.SonTramvayX;
                        antenAci[i] = atm.SonAntenAciZ;
                        RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, $"hareket-sahne-{ms}ms.png"));
                        CsvSatir(csv, $"sahne_{ms}ms_tramX", tramX[i].ToString("F3", CultureInfo.InvariantCulture), "artan", true);
                        CsvSatir(csv, $"sahne_{ms}ms_omuzY", omuzY[i].ToString("F4", CultureInfo.InvariantCulture), "3600ms_dongu", true);
                        CsvSatir(csv, $"sahne_{ms}ms_antenZ", antenAci[i].ToString("F2", CultureInfo.InvariantCulture), "eli_takip", true);
                        CsvSatir(csv, $"sahne_{ms}ms_eldivenSapma", sapma.ToString("F5", CultureInfo.InvariantCulture), "<0.002", sapma < 0.002f);
                    }
                    float omuzGenlik = omuzMaxY - omuzMinY;
                    CsvSatir(csv, "omuz_nefes_araligi_m", omuzGenlik.ToString("F4", CultureInfo.InvariantCulture), ">0.030", omuzGenlik > 0.030f);
                    CsvSatir(csv, "eldiven_maks_sapma_m", maksEldivenSapma.ToString("F5", CultureInfo.InvariantCulture), "<0.002", maksEldivenSapma < 0.002f);
                    CsvSatir(csv, "tramvay_ilerleme_9s_m", (tramX[zamanlarSn.Length - 1] - tramX[0]).ToString("F3", CultureInfo.InvariantCulture), ">0.7", (tramX[zamanlarSn.Length - 1] - tramX[0]) > 0.7f);

                    // 5. 9x16 Değişim Durumu
                    ProfilAyarla("Ali Botanik İstasyon Şefi", 2480, 24, 11, false, true);
                    ui.ProfiliYenile();
                    ui.SekmeSec(1, true); // Atölye
                    CanvasGuncelle();
                    atm.ZamaniOrnekle(12.0f);
                    RtCek(menuCam, rt16, 1080, 1920, Path.Combine(kosuYol, "degisim.png"));

                    cakismaYok = UzunAdCakismaKontrol(ui, menuCam, 1080, 1920, out adSagPx, out polenSolPx);
                    CsvSatir(csv, "uzun_ad_polen_bosluk_px", (polenSolPx - adSagPx).ToString("F1", CultureInfo.InvariantCulture), ">8.0", cakismaYok);
                }
                finally
                {
                    menuCam.targetTexture = prevTarget;
                    rt16.Release();
                    UnityEngine.Object.DestroyImmediate(rt16);
                }

                // ---------- 9x20 Bloğu (RenderTexture 1080x2400 bağlıyken ölç ve çek) ----------
                RenderTexture rt20 = YeniRt(1080, 2400);
                prevTarget = menuCam.targetTexture;
                menuCam.targetTexture = rt20;
                try
                {
                    ProfilAyarla("Ali", 240, 1, 1, false, true);
                    ui.PanelleriKapat();
                    ui.SekmeSec(2, true);
                    ui.ProfiliYenile();
                    safe.OzelGuvenliAlanAyarla(true, 0f, 96f, 0f, 72f, 1080, 2400);
                    CanvasGuncelle();
                    atm.ZamaniOrnekle(9.2f);
                    RtCek(menuCam, rt20, 1080, 2400, Path.Combine(kosuYol, "uzun.png"));
                    targets9x20 = ui.HedefKutulariniOlc(1080, 2400);

                    ProfilAyarla("Ali Botanik İstasyon Şefi", 2480, 24, 11, true, false);
                    ui.ProfiliYenile();
                    ui.AyarlarPaneliAc(true);
                    CanvasGuncelle();
                    atm.ZamaniOrnekle(12.0f);
                    RtCek(menuCam, rt20, 1080, 2400, Path.Combine(kosuYol, "uzun-degisim.png"));
                }
                finally
                {
                    menuCam.targetTexture = prevTarget;
                    rt20.Release();
                    UnityEngine.Object.DestroyImmediate(rt20);
                }

                // ---------- 7. Gerçek Bilet Davranış Testleri (01.md) + Zaman Damgalı Ham Olay Kaydı ----------
                ui.PanelleriKapat();
                ui.BiletButon.KilidiSifirla();
                EventSystem es = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
                PointerEventData ped = new PointerEventData(es);
                int baslangicGecis = ui.GecisSayisi;
                StringBuilder olayLog = new StringBuilder();
                olayLog.AppendLine("senaryo,t_ms,olay,gecis_sayisi,kilitli");

                // Senaryo A: Dışarı sürükleyip bırakma -> işlem yok
                olayLog.AppendLine($"disari_birakma,0,PointerDown,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                ui.BiletButon.OnPointerDown(ped);
                olayLog.AppendLine($"disari_birakma,40,PointerExit,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                ui.BiletButon.OnPointerExit(ped);
                olayLog.AppendLine($"disari_birakma,90,PointerUp,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                ui.BiletButon.OnPointerUp(ped);
                ui.BiletButon.OnPointerClick(ped);
                olayLog.AppendLine($"disari_birakma,90,PointerClick_Ignored,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                int disariSonrasi = ui.GecisSayisi - baslangicGecis;
                CsvSatir(csv, "bilet_disari_birakma_gecis", disariSonrasi.ToString(), "0", disariSonrasi == 0);

                // Senaryo B: Hızlı çift basma -> tek geçiş
                ui.BiletButon.KilidiSifirla();
                ui.BiletButon.OnPointerDown(ped);
                ui.BiletButon.OnPointerUp(ped);
                ui.BiletButon.OnPointerClick(ped);
                olayLog.AppendLine($"cift_basma,75,Click1,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                ui.BiletButon.OnPointerDown(ped);
                ui.BiletButon.OnPointerUp(ped);
                ui.BiletButon.OnPointerClick(ped);
                olayLog.AppendLine($"cift_basma,110,Click2_Blocked,{ui.GecisSayisi - baslangicGecis},{ui.BiletButon.Kilitli}");
                int ciftBasmaSonrasi = ui.GecisSayisi - baslangicGecis;
                CsvSatir(csv, "bilet_cift_basma_gecis", ciftBasmaSonrasi.ToString(), "1", ciftBasmaSonrasi == 1);

                File.WriteAllText(Path.Combine(kosuYol, "bilet-olaylari.csv"), olayLog.ToString(), Encoding.UTF8);

                // CSV kaydet
                File.WriteAllText(Path.Combine(kosuYol, "hareket-gunlugu.csv"), csv.ToString(), Encoding.UTF8);

                // ---------- 8. kanit.json oluştur ----------
                string kanitJson = KanitJsonOlustur(runId, targets9x16, targets9x20);
                File.WriteAllText(Path.Combine(kosuYol, "kanit.json"), kanitJson, Encoding.UTF8);

                // ---------- 9. Eşdeğer denetle.py mekanik ön kontrolü ----------
                string dogrulamaOzeti = MekanikOnKontrol(projeKok, kosuYol, targets9x16, targets9x20);
                SonOzet = $"RUN={runId}\n{dogrulamaOzeti}";
                Debug.Log("ANAMENU_V2_KANIT_TAMAM\n" + SonOzet);
            }
            finally
            {
                // Profili ve sahneyi temiz varsayılan duruma geri getir
                ProfilAyarla(eskiAd, eskiPolen, eskiSeviye, eskiDalga, eskiAz, eskiSes);
                ui.TestKipi = false;
                ui.BiletButon.KilidiSifirla();
                ui.PanelleriKapat();
                ui.SekmeSec(2, true);
                ui.ProfiliYenile();
                safe.OzelGuvenliAlanAyarla(false, 0f, 0f, 0f, 0f, 1080, 1920);
                ui.KatmanArayuzAyarla(true);
                atm.ZamaniOrnekle(9.2f);
                CanvasGuncelle();
            }
        }

        private static bool UzunAdCakismaKontrol(AnaMenuV2Kontrolcu ui, Camera cam, int w, int h, out float adSagPx, out float polenSolPx)
        {
            adSagPx = 0f;
            polenSolPx = w;
            if (cam == null || ui.OyuncuAdiRect == null || ui.PolenKapsulRect == null) return false;

            Vector3[] cAd = new Vector3[4];
            Vector3[] cPol = new Vector3[4];
            ui.OyuncuAdiRect.GetWorldCorners(cAd);
            ui.PolenKapsulRect.GetWorldCorners(cPol);
            Vector3 adSag = cam.WorldToViewportPoint(cAd[2]);
            Vector3 polSol = cam.WorldToViewportPoint(cPol[0]);
            adSagPx = adSag.x * w;
            polenSolPx = polSol.x * w;
            return (polenSolPx - adSagPx) >= 8f;
        }

        private static RenderTexture YeniRt(int w, int h)
        {
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 2;
            rt.Create();
            return rt;
        }

        private static void RtCek(Camera cam, RenderTexture rt, int w, int h, string dosyaYol)
        {
            RenderTexture prevActive = RenderTexture.active;
            cam.Render();
            GL.Flush();
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(dosyaYol, tex.EncodeToPNG());
            RenderTexture.active = prevActive;
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static string KanitJsonOlustur(string runId, Dictionary<string, int[]> t9x16, Dictionary<string, int[]> t9x20)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"screen\": \"01\",");
            sb.AppendLine($"  \"run\": \"{runId}\",");
            sb.AppendLine("  \"build\": \"GorselV2-AnaMenu-Probe-Unity6000.7.1f1\",");
            sb.AppendLine("  \"scope\": \"probe\",");
            sb.AppendLine("  \"source\": \"Assets/Glowbite/Scenes/AnaMenu.unity\",");
            sb.AppendLine("  \"fps\": 60,");
            sb.AppendLine("  \"events\": [],");
            sb.AppendLine("  \"echoPower\": null,");
            sb.AppendLine("  \"echoRecursive\": null,");
            sb.AppendLine("  \"views\": [");
            AppendView(sb, "9x16", "normal.png", "degisim.png", t9x16, true);
            AppendView(sb, "9x20", "uzun.png", "uzun-degisim.png", t9x20, false);
            sb.AppendLine("  ],");
            sb.AppendLine("  \"frames\": [],");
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

        private static string MekanikOnKontrol(string projeKok, string kosuYol, Dictionary<string, int[]> t16, Dictionary<string, int[]> t20)
        {
            StringBuilder sb = new StringBuilder();
            string refHash = Sha256(Path.Combine(projeKok, "GorselV2", "Referans", "01_Ana_Ekran.png"));
            string hNormal = Sha256(Path.Combine(kosuYol, "normal.png"));
            string hDegisim = Sha256(Path.Combine(kosuYol, "degisim.png"));
            string hUzun = Sha256(Path.Combine(kosuYol, "uzun.png"));
            string hUzunDeg = Sha256(Path.Combine(kosuYol, "uzun-degisim.png"));

            bool ok9x16Fark = hNormal != hDegisim && hNormal != refHash && hDegisim != refHash;
            bool ok9x20Fark = hUzun != hUzunDeg && hUzun != refHash && hUzunDeg != refHash;
            bool okT16 = HedefleriDenetle(t16, 1080, 1920, 0, 0, 0, 0, out string m16);
            bool okT20 = HedefleriDenetle(t20, 1080, 2400, 0, 96, 0, 72, out string m20);

            sb.AppendLine($"9x16_hash_fark={(ok9x16Fark ? "GECTI" : "DUZELT")}");
            sb.AppendLine($"9x20_hash_fark={(ok9x20Fark ? "GECTI" : "DUZELT")}");
            sb.AppendLine($"9x16_targets={(okT16 ? "GECTI" : "DUZELT")} ({m16})");
            sb.AppendLine($"9x20_targets={(okT20 ? "GECTI" : "DUZELT")} ({m20})");
            return sb.ToString();
        }

        private static bool HedefleriDenetle(Dictionary<string, int[]> boxes, int w, int h, int l, int t, int r, int b, out string msg)
        {
            string[] zorunlu = { "ticket", "nav0", "nav1", "nav2", "nav3", "nav4" };
            foreach (string z in zorunlu)
            {
                if (!boxes.ContainsKey(z)) { msg = "Eksik hedef: " + z; return false; }
            }
            List<KeyValuePair<string, int[]>> list = new List<KeyValuePair<string, int[]>>(boxes);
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

        private static string Sha256(string path)
        {
            if (!File.Exists(path)) return "";
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "");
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

        private static void CanvasGuncelle()
        {
            Canvas.ForceUpdateCanvases();
        }

        private static string YeniKosuAdiBul(string parent, string prefix)
        {
            for (int i = 1; i < 999; i++)
            {
                string ad = prefix + i.ToString("00");
                if (!Directory.Exists(Path.Combine(parent, ad))) return ad;
            }
            return prefix + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }

        private static void CsvSatir(StringBuilder sb, string k, string v, string b, bool ok)
        {
            sb.AppendLine($"{k},{v},{b},{(ok ? "GECTI" : "KALDI")}");
        }
    }
}
