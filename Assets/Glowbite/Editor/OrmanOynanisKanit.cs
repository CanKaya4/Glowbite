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
        private const string Bekliyor = "glowbite.orman.kanit", KareKipi = "glowbite.orman.kare", Yedek = "glowbite.orman.yedek", KayitAnahtari = "glowbite.kalici";
        private const string Rapor = "Temp/OrmanOynanis.txt";

        [MenuItem("Glowbite/OrmanGecidi/4 Oynanis Denemesi (Play Mode)")]
        public static void Baslat() => Calistir(false);

        /// <summary>Hasarı kısar: hamle uyarısı ile ark aynı kareye düşer. Denge ölçümü için kullanılmaz.</summary>
        [MenuItem("Glowbite/OrmanGecidi/5 Kare Denemesi (Play Mode)")]
        public static void KareBaslat() => Calistir(true);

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
                    if (f.name.Contains("Patika") || f.name.Contains("Basamak")) f.gameObject.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh;
                yield return null;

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
                foreach (DalgaOlayi o in _olaylar)
                {
                    _sayi.TryGetValue(o.Tur, out int n);
                    _sayi[o.Tur] = n + 1;
                    if (o.Tur == DalgaOlayTuru.AtesEdildi) _atesKaresi = true;
                }
                _enCokDusman = Mathf.Max(_enCokDusman, _oyun.SimulasyonErisim.Dusmanlar.Count(d => d.Hayatta));
                Vector3 p = _mira.transform.position;
                if (!Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 4f)) return;
                float fark = p.y - h.point.y;
                if (p.z > 2.1f && p.z < 5.2f) { _merdivenKare++; _merdivenEn = Mathf.Max(_merdivenEn, fark); _merdivenAz = Mathf.Min(_merdivenAz, fark); }
                else { _ustEn = Mathf.Max(_ustEn, fark); _ustAz = Mathf.Min(_ustAz, fark); }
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
