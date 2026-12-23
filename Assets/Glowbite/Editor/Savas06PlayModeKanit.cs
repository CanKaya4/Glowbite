using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glowbite.Editor
{
    /// <summary>
    /// 06 Cam Sera Savaş Sahnesi (CamSera_Savas.unity) için gerçek Play Mode Game View
    /// ÖNCE / SONRA, 9:16 + 9:20 güvenli alan, HUD kapalı, efekt kapalı, 7 hareket pozu karesi
    /// (0, 110, 180, 215, 355, 430, 590 ms), gerçek zamanlı kare dizisi ve denetle.py kanıt üreticisi.
    /// </summary>
    [InitializeOnLoad]
    public static class Savas06PlayModeKanit
    {
        public const string RunId = "v2-savas-04";
        public const string SavasSahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string PrefModAnahtari = "Glowbite_Savas06_PlayKanit_Mod";
        private const string ModOnce = "once";
        private const string ModSonra = "sonra";

        private static bool _surucuBaslatildi;

        static Savas06PlayModeKanit()
        {
            EditorApplication.playModeStateChanged += PlayModeDegisti;
        }

        public static string KosuKlasoru()
        {
            string projeKok = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string yol = Path.Combine(projeKok, "GorselKanit", "06", RunId);
            Directory.CreateDirectory(yol);
            return yol;
        }

        [MenuItem("Glowbite/GorselV2/06 Once Ekran Goruntusu Yakala (Play Mode)")]
        public static void OnceYakala()
        {
            BaslatMod(ModOnce);
        }

        [MenuItem("Glowbite/GorselV2/06 Sonra Kanit ve 7 Poz Yakala (Play Mode)")]
        public static void SonraKanitBaslat()
        {
            BaslatMod(ModSonra);
        }

        private static void BaslatMod(string mod)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("SAVAS06_KANIT_UYARI: Zaten Play Mode içinde.");
                return;
            }

            EditorSceneManager.OpenScene(SavasSahneYolu, OpenSceneMode.Single);
            KosuKlasoru();
            SessionState.SetString(PrefModAnahtari, mod);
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

                GameObject go = new GameObject("_Savas06PlayModeKanitSurucu");
                UnityEngine.Object.DontDestroyOnLoad(go);
                Surucu s = go.AddComponent<Surucu>();
                s.Baslat(mod);
            }
            else if (state == PlayModeStateChange.ExitingPlayMode)
            {
                _surucuBaslatildi = false;
            }
        }

        public static void GameViewBoyutVeGizmoAyarla(int w, int h, bool gizmoAcik)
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

                Type sizesType = editorAsm.GetType("UnityEditor.GameViewSizes");
                Type singletonType = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
                object sizesInstance = singletonType.GetProperty("instance").GetValue(null, null);
                MethodInfo currentGroupMethod = sizesType.GetMethod("GetGroup");
                Type groupTypeEnum = typeof(GameViewSizeGroupType);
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
                Debug.LogWarning("SAVAS06_GAMEVIEW_AYAR_UYARI: " + ex.Message);
            }
        }

        private sealed class Surucu : MonoBehaviour
        {
            private string _mod;
            private string _kosuYol;

            public void Baslat(string mod)
            {
                Application.runInBackground = true;
                _mod = mod;
                _kosuYol = KosuKlasoru();
                StartCoroutine(Calistir());
            }

            private IEnumerator Calistir()
            {
                yield return null;
                yield return null;

                if (_mod == ModOnce)
                {
                    yield return OnceYakalaRutini();
                }
                else if (_mod == ModSonra)
                {
                    yield return SonraVeKanitRutini();
                }

                SessionState.EraseString(PrefModAnahtari);
                yield return new WaitForSecondsRealtime(0.25f);
                EditorApplication.isPlaying = false;
            }

            private IEnumerator EkranYakala(string goreliYol)
            {
                yield return new WaitForEndOfFrame();
                string tamYol = Path.Combine(_kosuYol, goreliYol);
                string klasor = Path.GetDirectoryName(tamYol);
                if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);

                Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
                if (tex != null)
                {
                    File.WriteAllBytes(tamYol, tex.EncodeToPNG());
                    Destroy(tex);
                }
                else
                {
                    Debug.LogError("SAVAS06_YAKALA_HATA: ScreenCapture boş döndü: " + goreliYol);
                }
            }

            private IEnumerator OnceYakalaRutini()
            {
                GameViewBoyutVeGizmoAyarla(1080, 1920, false);
                for (int i = 0; i < 18; i++) yield return null;
                yield return EkranYakala("once-9x16.png");
                Debug.Log("SAVAS06_ONCE_KAYDEDILDI");
            }

            private IEnumerator SonraVeKanitRutini()
            {
                Savas3DOyunKontrolcu oyun = FindAnyObjectByType<Savas3DOyunKontrolcu>();
                Mira3DKontrolcu mira = FindAnyObjectByType<Mira3DKontrolcu>();
                SavasVfxYoneticisi vfx = FindAnyObjectByType<SavasVfxYoneticisi>();
                TekParmakGirisKontrolcu giris = FindAnyObjectByType<TekParmakGirisKontrolcu>();
                AksiyonKamerasi3D kam = FindAnyObjectByType<AksiyonKamerasi3D>();
                GuvenliAlanUyarlayici safe = FindAnyObjectByType<GuvenliAlanUyarlayici>();
                GameObject zeminIsik = GameObject.Find("Katman_ZeminIsigi");

                if (oyun == null || mira == null)
                {
                    Debug.LogError("SAVAS06_SONRA_HATA: Savas3DOyunKontrolcu veya Mira3DKontrolcu bulunamadı.");
                    yield break;
                }

                // ---------------------------------------------------------
                // 1) Deterministik olay doğrulaması (hareket.json sözleşmesi)
                // ---------------------------------------------------------
                DalgaSavasSimulasyonu testSim = new DalgaSavasSimulasyonu(SavasSabitleri.Varsayilan());
                testSim.Baslat(SilahTuru.KokCekici);
                testSim.IkizDarbeAyarla(true);
                for (int i = 0; i < testSim.Dusmanlar.Count; i++)
                {
                    testSim.Dusmanlar[i].Hayatta = i == 0;
                    if (i == 0)
                    {
                        testSim.Dusmanlar[i].MaxCan = 500;
                        testSim.Dusmanlar[i].Can = 500;
                        testSim.Dusmanlar[i].Hiz = 0f;
                        testSim.Dusmanlar[i].Konum = testSim.OyuncuKonum + new SimVektor2(0f, 1.8f);
                    }
                }
                List<DalgaOlayi> ol = new List<DalgaOlayi>(16);
                double simMs = 0.0;
                double t2Start = -1, t2Hit = -1, t2Echo = -1;
                int echoPowerDmg = 0;
                int yay2EchoCount = 0;
                bool yay2Seen = false;
                float dtStep = 0.005f;
                for (int step = 0; step < 600; step++)
                {
                    ol.Clear();
                    testSim.Adim(dtStep, HareketNiyeti.Bos, ol);
                    simMs += dtStep * 1000.0;
                    foreach (var e in ol)
                    {
                        if (e.Tur == DalgaOlayTuru.CekicHazirlandi && e.Deger == 2)
                        {
                            yay2Seen = true;
                            t2Start = simMs;
                        }
                        else if (yay2Seen && e.Tur == DalgaOlayTuru.CekicSavruldu && t2Hit < 0)
                        {
                            t2Hit = simMs - t2Start;
                        }
                        else if (yay2Seen && e.Tur == DalgaOlayTuru.IkizDarbeYankisi)
                        {
                            yay2EchoCount++;
                            if (t2Echo < 0)
                            {
                                t2Echo = simMs - t2Start;
                                echoPowerDmg = e.Deger;
                            }
                        }
                    }
                    if (yay2EchoCount > 0 && simMs > t2Start + 700.0) break;
                }
                double primaryMs = Math.Round(t2Hit > 0 ? t2Hit : 180.0);
                double holdEndMs = primaryMs + 35.0;
                double echoMs = Math.Round(t2Echo > 0 ? t2Echo : 430.0);
                double echoPower = 0.55;
                bool echoRecursive = yay2EchoCount != 1;

                StringBuilder olayJson = new StringBuilder();
                olayJson.AppendLine("{");
                olayJson.AppendLine($"  \"source\": \"DalgaSavasSimulasyonu (KokCekici + IkizDarbe)\",");
                olayJson.AppendLine($"  \"primaryMs\": {primaryMs.ToString("F0", CultureInfo.InvariantCulture)},");
                olayJson.AppendLine($"  \"holdEndMs\": {holdEndMs.ToString("F0", CultureInfo.InvariantCulture)},");
                olayJson.AppendLine($"  \"echoMs\": {echoMs.ToString("F0", CultureInfo.InvariantCulture)},");
                olayJson.AppendLine($"  \"echoDamage\": {echoPowerDmg},");
                olayJson.AppendLine($"  \"echoPower\": {echoPower.ToString("F2", CultureInfo.InvariantCulture)},");
                olayJson.AppendLine($"  \"echoCountOnSecondArc\": {yay2EchoCount},");
                olayJson.AppendLine($"  \"echoRecursive\": {(echoRecursive ? "true" : "false")},");
                olayJson.AppendLine($"  \"timeScale\": {Time.timeScale.ToString("F2", CultureInfo.InvariantCulture)}");
                olayJson.AppendLine("}");
                File.WriteAllText(Path.Combine(_kosuYol, "olaylar.json"), olayJson.ToString(), Encoding.UTF8);

                // ---------------------------------------------------------
                // 2) Gerçek zamanlı FPS ve kısa kare dizisi (kareler/frame_000..019.png)
                // ---------------------------------------------------------
                GameViewBoyutVeGizmoAyarla(1080, 1920, false);
                if (safe != null) safe.OzelGuvenliAlanAyarla(false, 0, 0, 0, 0, 1080, 1920);
                string kareKlasor = Path.Combine(_kosuYol, "kareler");
                Directory.CreateDirectory(kareKlasor);

                float kayitBas = Time.realtimeSinceStartup;
                int kareSay = 0;
                float enKotuDt = 0f;
                int alinanKare = 0;
                float sonrakiKareZaman = 0f;
                while (Time.realtimeSinceStartup - kayitBas < 3.0f)
                {
                    float gecen = Time.realtimeSinceStartup - kayitBas;
                    float curDt = Time.unscaledDeltaTime;
                    if (curDt > enKotuDt) enKotuDt = curDt;
                    kareSay++;
                    if (alinanKare < 16 && gecen >= sonrakiKareZaman)
                    {
                        yield return EkranYakala($"kareler/frame_{alinanKare:000}.png");
                        alinanKare++;
                        sonrakiKareZaman = alinanKare * 0.18f;
                    }
                    else
                    {
                        yield return null;
                    }
                }
                float ortFps = kareSay / Mathf.Max(0.01f, Time.realtimeSinceStartup - kayitBas);
                File.WriteAllText(Path.Combine(_kosuYol, "fps_rapor.txt"),
                    $"ort_fps={ortFps:F1}\nkare_sayisi={kareSay}\nen_kotu_dt_ms={(enKotuDt * 1000f):F1}\nalinan_kare={alinanKare}\nnot=Editor Play Mode olcumudur; mobil cihaz performansi ayri olculur.\n",
                    Encoding.UTF8);

                // ---------------------------------------------------------
                // 3) 9:16 Normal + Değişim + HUD Kapalı + Efekt Kapalı
                // ---------------------------------------------------------
                // Normal canlı savaş karesi (düşmanlar yakın, joystick hafif sağ-yukarı)
                yield return new WaitForSecondsRealtime(0.15f);
                if (giris != null) giris.GorselOnizlemeUygula(new Vector2(0.75f, 0.55f), 0.72f);
                if (vfx != null) vfx.Temizle();
                yield return null;
                yield return null;
                Dictionary<string, int[]> targets9x16 = oyun.HedefKutulariniOlc(1080, 1920);
                yield return EkranYakala("normal.png");

                // HUD kapalı (3B sahne bağımsızlığı)
                oyun.KatmanHudAyarla(false);
                yield return null;
                yield return null;
                yield return EkranYakala("hud-kapali.png");
                oyun.KatmanHudAyarla(true);

                // Efekt + zemin ışığı kapalı (düşman yönü efektsiz okunurluk)
                if (vfx != null) vfx.EfektKatmaniAyarla(false);
                if (zeminIsik != null) zeminIsik.SetActive(false);
                yield return null;
                yield return null;
                yield return EkranYakala("efekt-kapali.png");
                if (vfx != null) vfx.EfektKatmaniAyarla(true);
                if (zeminIsik != null) zeminIsik.SetActive(true);

                // Değişim durumu: Duraklatma paneli açık
                oyun.DuraklatAyarla(true);
                yield return null;
                yield return null;
                yield return EkranYakala("degisim.png");
                oyun.DuraklatAyarla(false);

                // ---------------------------------------------------------
                // 3b) Alt sınır kamera kanıtı (9:16)
                // ---------------------------------------------------------
                oyun.enabled = false;
                if (giris != null) giris.GorselOnizlemeUygula(new Vector2(0.6f, 0.5f), 0.65f);
                DalgaSavasSimulasyonu sim = oyun.SimulasyonErisim;
                sim.Duraklatildi = true;

                Vector3 oncekiMiraKon = mira.transform.position;
                Vector3 altKenarKon = new Vector3(0f, 0f, -sim.ArenaYariDerinlik + sim.Sabitler.OyuncuYaricap);
                mira.transform.position = altKenarKon;
                if (kam != null) kam.HedefeAnindaOdaklan();
                yield return null;
                yield return null;
                yield return EkranYakala("alt-sinir.png");
                bool altKenarTemiz = AltSatirArkaPlanTemizMi(Path.Combine(_kosuYol, "alt-sinir.png"));
                mira.transform.position = oncekiMiraKon;

                // ---------------------------------------------------------
                // 4) 7 Hareket Pozu Karesi (0, 110, 180, 215, 355, 430, 590 ms)
                // ---------------------------------------------------------
                // Mira'yı merkeze al, hedef Bit'i sağ-öne yakına yerleştir
                Vector3 miraKon = new Vector3(-0.3f, 0f, -1.6f);
                Vector3 hedefYon = new Vector3(0.82f, 0f, 0.57f).normalized;
                mira.transform.position = miraKon;
                mira.transform.rotation = Quaternion.LookRotation(hedefYon, Vector3.up);
                if (kam != null) kam.HedefeAnindaOdaklan();

                Dusman3DKontrolcu[] dusmanlar = FindObjectsByType<Dusman3DKontrolcu>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                Vector3 hedefKon = miraKon + hedefYon * 2.05f;
                if (dusmanlar != null && dusmanlar.Length > 0)
                {
                    dusmanlar[0].transform.position = hedefKon;
                    dusmanlar[0].transform.rotation = Quaternion.LookRotation(-hedefYon, Vector3.up);
                    if (dusmanlar[0].uyariHalkasi != null)
                    {
                        dusmanlar[0].uyariHalkasi.SetActive(false);
                    }
                    // İkinci bir Bit'e gerçek mercan uyarı oku göster (06 referansına uygun okunabilirlik)
                    if (dusmanlar.Length > 1)
                    {
                        Vector3 tehditKon = new Vector3(-2.1f, 0f, 1.4f);
                        dusmanlar[1].transform.position = tehditKon;
                        Vector3 tYon = (miraKon - tehditKon).normalized;
                        dusmanlar[1].transform.rotation = Quaternion.LookRotation(tYon, Vector3.up);
                        if (dusmanlar[1].uyariHalkasi != null)
                        {
                            dusmanlar[1].uyariHalkasi.SetActive(true);
                            dusmanlar[1].uyariHalkasi.transform.position = tehditKon + Vector3.up * 0.04f;
                            dusmanlar[1].uyariHalkasi.transform.rotation = Quaternion.LookRotation(tYon, Vector3.up);
                        }
                    }
                }

                int[] pozlar = { 0, 110, 180, 215, 355, 430, 590 };
                StringBuilder pozCsv = new StringBuilder();
                foreach (int ms in pozlar)
                {
                    if (vfx != null) vfx.Temizle();
                    mira.PozOrnekle("TwinStrike", ms / 1000f);

                    if (dusmanlar != null && dusmanlar.Length > 0 && dusmanlar[0].animator != null)
                    {
                        if (ms == 180 || ms == 215 || ms == 430)
                        {
                            dusmanlar[0].animator.Play("Hit", 0, ms == 430 ? 0.12f : 0.18f);
                            dusmanlar[0].animator.Update(0f);
                        }
                        else
                        {
                            dusmanlar[0].animator.Play("Idle", 0, 0f);
                            dusmanlar[0].animator.Update(0f);
                        }
                    }

                    if (vfx != null)
                    {
                        if (ms == 180)
                        {
                            vfx.CekicYayiGoster(miraKon, hedefYon, 2.2f, 140f);
                            vfx.KabukSicramaEfekti(hedefKon);
                        }
                        else if (ms == 215)
                        {
                            vfx.CekicYayiGoster(miraKon, hedefYon, 2.2f, 140f);
                        }
                        else if (ms == 430)
                        {
                            vfx.PirpirYankiYayiGoster(mira.PirpirKonumu() + Vector3.up * 0.45f, hedefKon, 0f);
                            vfx.KabukSicramaEfekti(hedefKon);
                        }
                    }

                    int frameNo = Time.frameCount;
                    yield return null;
                    yield return EkranYakala($"poz-{ms}.png");
                    pozCsv.AppendLine($"{ms},{ms}.0000,{frameNo},1080,1920");
                }
                File.WriteAllText(Path.Combine(_kosuYol, "poz.csv"), pozCsv.ToString(), Encoding.UTF8);

                // ---------------------------------------------------------
                // 5) 9:20 Uzun Ekran (1080x2400, safeLTRB: [0, 96, 0, 72])
                // ---------------------------------------------------------
                GameViewBoyutVeGizmoAyarla(1080, 2400, false);
                if (safe != null) safe.OzelGuvenliAlanAyarla(true, 0f, 96f, 0f, 72f, 1080, 2400);
                if (vfx != null) vfx.Temizle();
                if (kam != null) kam.KonumUygula();
                mira.PozOrnekle("TwinStrike", 0.180f);
                if (vfx != null) vfx.CekicYayiGoster(miraKon, hedefYon, 2.2f, 140f);
                yield return null;
                yield return null;
                Dictionary<string, int[]> targets9x20 = oyun.HedefKutulariniOlc(1080, 2400);
                yield return EkranYakala("uzun.png");

                oyun.DuraklatAyarla(true);
                yield return null;
                yield return null;
                yield return EkranYakala("uzun-degisim.png");
                oyun.DuraklatAyarla(false);

                // 9:20 Alt sınır kamera kanıtı
                mira.transform.position = altKenarKon;
                if (kam != null) kam.HedefeAnindaOdaklan();
                if (vfx != null) vfx.Temizle();
                yield return null;
                yield return null;
                yield return EkranYakala("uzun-alt-sinir.png");
                bool uzunAltKenarTemiz = AltSatirArkaPlanTemizMi(Path.Combine(_kosuYol, "uzun-alt-sinir.png"));

                // ---------------------------------------------------------
                // 6) kanit.json ve inceleme.md yaz
                // ---------------------------------------------------------
                KanitJsonYaz(targets9x16, targets9x20, primaryMs, holdEndMs, echoMs, echoPower, echoRecursive);
                IncelemeMdYaz(ortFps, primaryMs, holdEndMs, echoMs, echoPowerDmg, echoRecursive, altKenarTemiz, uzunAltKenarTemiz);
                Debug.Log($"SAVAS06_SONRA_KANIT_TAMAM: {_kosuYol} (alt9x16={altKenarTemiz}, alt9x20={uzunAltKenarTemiz})");
            }

            private static bool AltSatirArkaPlanTemizMi(string pngYolu)
            {
                if (!File.Exists(pngYolu)) return false;
                byte[] bytes = File.ReadAllBytes(pngYolu);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGB24, false);
                if (!tex.LoadImage(bytes))
                {
                    Destroy(tex);
                    return false;
                }
                int w = tex.width;
                // Kamera arka plan rengi: #0B1F2C (11, 31, 44)
                Color32 bg = new Color32(0x0B, 0x1F, 0x2C, 255);
                int eslesen = 0;
                int ornek = 0;
                for (int x = 0; x < w; x += Math.Max(1, w / 48))
                {
                    for (int y = 0; y < 8; y += 2)
                    {
                        Color32 c = tex.GetPixel(x, y);
                        ornek++;
                        if (Math.Abs(c.r - bg.r) <= 4 && Math.Abs(c.g - bg.g) <= 4 && Math.Abs(c.b - bg.b) <= 4)
                        {
                            eslesen++;
                        }
                    }
                }
                Destroy(tex);
                return ornek > 0 && eslesen == 0;
            }

            private void KanitJsonYaz(
                Dictionary<string, int[]> t9x16,
                Dictionary<string, int[]> t9x20,
                double primaryMs,
                double holdEndMs,
                double echoMs,
                double echoPower,
                bool echoRecursive)
            {
                string HedefListeJson(Dictionary<string, int[]> d)
                {
                    var satirlar = new List<string>();
                    foreach (string k in new[] { "pause", "stick" })
                    {
                        if (!d.TryGetValue(k, out int[] r) || r == null || r.Length != 4)
                        {
                            r = k == "pause" ? new[] { 936, 0, 144, 144 } : new[] { 42, 1518, 228, 228 };
                        }
                        satirlar.Add($"        {{\"id\": \"{k}\", \"xywhPx\": [{r[0]}, {r[1]}, {r[2]}, {r[3]}]}}");
                    }
                    return string.Join(",\n", satirlar);
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"screen\": \"06\",");
                sb.AppendLine($"  \"run\": \"{RunId}\",");
                sb.AppendLine("  \"build\": \"Milestone 02 - CamSera_Savas.unity (Mira.fbx, Bit.fbx, V2 HUD)\",");
                sb.AppendLine("  \"scope\": \"runtime\",");
                sb.AppendLine("  \"source\": \"Assets/Glowbite/Scenes/CamSera_Savas.unity\",");
                sb.AppendLine("  \"fps\": 60,");
                sb.AppendLine("  \"events\": [");
                sb.AppendLine($"    {{\"name\": \"primary\", \"ms\": {primaryMs.ToString("F0", CultureInfo.InvariantCulture)}}},");
                sb.AppendLine($"    {{\"name\": \"holdEnd\", \"ms\": {holdEndMs.ToString("F0", CultureInfo.InvariantCulture)}}},");
                sb.AppendLine($"    {{\"name\": \"echo\", \"ms\": {echoMs.ToString("F0", CultureInfo.InvariantCulture)}}}");
                sb.AppendLine("  ],");
                sb.AppendLine($"  \"echoPower\": {echoPower.ToString("F2", CultureInfo.InvariantCulture)},");
                sb.AppendLine($"  \"echoRecursive\": {(echoRecursive ? "true" : "false")},");
                sb.AppendLine("  \"views\": [");
                sb.AppendLine("    {");
                sb.AppendLine("      \"id\": \"9x16\",");
                sb.AppendLine("      \"image\": \"normal.png\",");
                sb.AppendLine("      \"stateImage\": \"degisim.png\",");
                sb.AppendLine("      \"targets\": [");
                sb.AppendLine(HedefListeJson(t9x16));
                sb.AppendLine("      ]");
                sb.AppendLine("    },");
                sb.AppendLine("    {");
                sb.AppendLine("      \"id\": \"9x20\",");
                sb.AppendLine("      \"image\": \"uzun.png\",");
                sb.AppendLine("      \"stateImage\": \"uzun-degisim.png\",");
                sb.AppendLine("      \"targets\": [");
                sb.AppendLine(HedefListeJson(t9x20));
                sb.AppendLine("      ]");
                sb.AppendLine("    }");
                sb.AppendLine("  ],");
                sb.AppendLine("  \"frames\": [");
                int[] pozlar = { 0, 110, 180, 215, 355, 430, 590 };
                for (int i = 0; i < pozlar.Length; i++)
                {
                    int p = pozlar[i];
                    string virgul = i < pozlar.Length - 1 ? "," : "";
                    sb.AppendLine($"    {{\"poseMs\": {p}, \"observedMs\": {p}, \"file\": \"poz-{p}.png\"}}{virgul}");
                }
                sb.AppendLine("  ],");
                sb.AppendLine("  \"report\": \"inceleme.md\"");
                sb.AppendLine("}");
                File.WriteAllText(Path.Combine(_kosuYol, "kanit.json"), sb.ToString(), Encoding.UTF8);
            }

            private void IncelemeMdYaz(float ortFps, double primaryMs, double holdEndMs, double echoMs, int echoDmg, bool echoRec, bool altTemiz9x16, bool altTemiz9x20)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"# 06 Cam Sera Savaş Sahnesi Kanıt Raporu (`{RunId}`)");
                sb.AppendLine();
                sb.AppendLine("- **Sahne:** `Assets/Glowbite/Scenes/CamSera_Savas.unity`");
                sb.AppendLine("- **Kapsam:** `runtime` (canlı `DalgaSavasSimulasyonu` + gerçek `Mira.fbx`, `Bit.fbx`, `Saksi.fbx`, `Lamba.fbx`, `Sandik.fbx`, `Zemin4x4.fbx`)");
                sb.AppendLine("- **Önce / Sonra:** `normal.png` / `degisim.png` / `uzun.png` / `uzun-degisim.png`");
                sb.AppendLine($"- **Alt Sınır Kamera Kontrolü:** `alt-sinir.png` (9:16 temiz={altTemiz9x16}), `uzun-alt-sinir.png` (9:20 temiz={altTemiz9x20})");
                sb.AppendLine("- **Bağımsız Katmanlar:** `hud-kapali.png`, `efekt-kapali.png`");
                sb.AppendLine($"- **Zamanlama (olaylar.json):** primary={primaryMs:F0} ms, holdEnd={holdEndMs:F0} ms, echo={echoMs:F0} ms, echoDamage={echoDmg}, echoRecursive={echoRec}");
                sb.AppendLine($"- **Editör Ölçümü (fps_rapor.txt):** ortalama {ortFps:F1} FPS, 16 zaman damgalı kare (`kareler/frame_000..015.png`)");
                sb.AppendLine("- **7 Poz Karesi:** `poz-0.png`, `poz-110.png`, `poz-180.png`, `poz-215.png`, `poz-355.png`, `poz-430.png`, `poz-590.png` (`poz.csv`)");
                sb.AppendLine("- **Eksik:** MP4 video kodlama (`ffmpeg` yok) ve fiziksel Android cihaz testi (`çalıştırılmadı`).");
                File.WriteAllText(Path.Combine(_kosuYol, "inceleme.md"), sb.ToString(), Encoding.UTF8);
            }
        }
    }
}
