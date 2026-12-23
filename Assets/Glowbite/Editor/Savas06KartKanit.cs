using System.Collections;
using System.IO;
using System.Text;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// Görev 09 kanıtı: Play modunda gerçek UI olaylarıyla koruma süresi, Yenile ve seçim denenir;
    /// 9:16 ve 9:20 kareleri GorselKanit/Secim09 altına yazılır (Git dışı).
    /// </summary>
    [InitializeOnLoad]
    public static class Savas06KartKanit
    {
        private const string Anahtar = "Glowbite.Secim09Kanit";
        private const string Klasor = "GorselKanit/Secim09";

        static Savas06KartKanit()
        {
            EditorApplication.playModeStateChanged += durum =>
            {
                if (durum != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Anahtar, false)) return;
                SessionState.EraseBool(Anahtar);
                new GameObject("_Secim09Kanit").AddComponent<Surucu>();
            };
        }

        [MenuItem("Glowbite/GorselV2/09 Kart Secimi Kaniti (Play Mode)")]
        public static void Baslat()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (Object.FindAnyObjectByType<Savas3DOyunKontrolcu>() == null)
            {
                Debug.LogError("SECIM09_KANIT_HATA: CamSera_Savas sahnesi acik olmali.");
                return;
            }
            SessionState.SetBool(Anahtar, true);
            EditorApplication.isPlaying = true;
        }

        private sealed class Surucu : MonoBehaviour
        {
            private readonly StringBuilder _rapor = new StringBuilder();
            private int _hata;

            private IEnumerator Start()
            {
                Application.runInBackground = true;
                Directory.CreateDirectory(Klasor);
                yield return new WaitForSecondsRealtime(0.4f);

                var oyun = FindAnyObjectByType<Savas3DOyunKontrolcu>();
                DalgaSavasSimulasyonu sim = oyun.SimulasyonErisim;
                var gorunum = FindAnyObjectByType<KartSecimGorunumu>(FindObjectsInactive.Include);

                // Ilk teklif: koruma suresi, Yenile, secim.
                Ac(sim, gorunum);
                Tikla(gorunum, "Kart_0");
                Denetle(sim.Durum == SavasDurumu.KartSecimi, "180 ms icinde dokunma secmedi");
                yield return new WaitForSecondsRealtime(0.4f);
                string once = Teklif(sim);
                Kare("ilk_9x16.png", 1080, 1920, 0, 0);

                Tikla(gorunum, "YenileButon");
                Denetle(sim.KalanYenileme == 0 && Teklif(sim) != once, $"Yenile: {once} -> {Teklif(sim)}");
                Tikla(gorunum, "Kart_0");
                Denetle(sim.Durum == SavasDurumu.KartSecimi, "Yenileme sonrasi 180 ms korumasi");
                yield return new WaitForSecondsRealtime(0.4f);
                Kare("yenilendi_9x16.png", 1080, 1920, 0, 0);

                string secilen = sim.SunulanKartlar[0].Id;
                Tikla(gorunum, "Kart_0");
                Denetle(sim.Durum == SavasDurumu.DevamEdiyor && sim.KartSecildiMi(secilen) && !gorunum.gameObject.activeSelf,
                    $"Kart secimi: {secilen}");

                // Birlesim teklifi: P1 M1 M2 M3 sonrasi altin kart.
                sim.Baslat(SilahTuru.KokCekici);
                foreach (string id in new[] { "P1", "M1", "M2", "M3" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.KartSec(id);
                }
                Ac(sim, gorunum);
                yield return new WaitForSecondsRealtime(0.4f);
                Denetle(Teklif(sim).Contains("P2"), "Birlesim teklifi P2 iceriyor: " + Teklif(sim));
                Kare("birlesim_9x16.png", 1080, 1920, 0, 0);
                Kare("birlesim_9x20.png", 1080, 2400, 96, 72);

                _rapor.AppendLine(_hata == 0 ? "SONUC: GECTI" : $"SONUC: {_hata} HATA");
                File.WriteAllText(Klasor + "/davranis.txt", _rapor.ToString());
                Debug.Log("SECIM09_KANIT_BITTI\n" + _rapor);
                EditorApplication.isPlaying = false;
            }

            private static void Ac(DalgaSavasSimulasyonu sim, KartSecimGorunumu gorunum)
            {
                sim.ZorlaKartTeklifiAc();
                gorunum.Goster(sim);
            }

            private static string Teklif(DalgaSavasSimulasyonu sim)
            {
                return string.Join(",", sim.SunulanKartlar.ConvertAll(k => k.Id));
            }

            private static void Tikla(KartSecimGorunumu gorunum, string ad)
            {
                Transform t = gorunum.transform.Find("Icerik/" + ad);
                var veri = new PointerEventData(EventSystem.current);
                ExecuteEvents.Execute(t.gameObject, veri, ExecuteEvents.pointerDownHandler);
                ExecuteEvents.Execute(t.gameObject, veri, ExecuteEvents.pointerUpHandler);
                ExecuteEvents.Execute(t.gameObject, veri, ExecuteEvents.pointerClickHandler);
            }

            private void Denetle(bool kosul, string mesaj)
            {
                if (!kosul) _hata++;
                _rapor.AppendLine((kosul ? "OK   " : "HATA ") + mesaj);
            }

            // Overlay tuvali gecici olarak kameraya baglanir; pencere boyutundan bagimsiz kare verir.
            private static void Kare(string ad, int w, int h, int ustBosluk, int altBosluk)
            {
                Camera kamera = Camera.main;
                var safe = FindAnyObjectByType<GuvenliAlanUyarlayici>();
                Canvas tuval = safe.GetComponentInParent<Canvas>().rootCanvas;
                RectTransform alan = (RectTransform)safe.transform;

                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                RenderTexture eskiHedef = kamera.targetTexture;
                safe.enabled = false;
                kamera.targetTexture = rt;
                tuval.renderMode = RenderMode.ScreenSpaceCamera;
                tuval.worldCamera = kamera;
                tuval.planeDistance = kamera.nearClipPlane + 0.5f;
                alan.anchorMin = new Vector2(0f, altBosluk / (float)h);
                alan.anchorMax = new Vector2(1f, 1f - ustBosluk / (float)h);
                alan.offsetMin = alan.offsetMax = Vector2.zero;
                Canvas.ForceUpdateCanvases();
                kamera.Render();

                RenderTexture.active = rt;
                var doku = new Texture2D(w, h, TextureFormat.RGB24, false);
                doku.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                doku.Apply();
                File.WriteAllBytes(Path.Combine(Klasor, ad), doku.EncodeToPNG());

                RenderTexture.active = null;
                kamera.targetTexture = eskiHedef;
                tuval.renderMode = RenderMode.ScreenSpaceOverlay;
                safe.enabled = true;
                Destroy(doku);
                rt.Release();
                Destroy(rt);
            }
        }
    }
}
