using System.Collections.Generic;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    public sealed class Savas3DOyunKontrolcu : MonoBehaviour
    {
        [Header("Oynanış")]
        [SerializeField] private TekParmakGirisKontrolcu girisKontrolcu;
        [SerializeField] private Mira3DKontrolcu mira3D;
        [SerializeField] private Pirpir3DKontrolcu pirpir3D;
        [SerializeField] private AksiyonKamerasi3D kamera;
        [SerializeField] private SavasVfxYoneticisi vfx;
        [SerializeField] private SeraSesKontrolcu ses;

        [Header("3B Prefablar")]
        [SerializeField] private GameObject bitPrefab;
        [SerializeField] private GameObject kosucuPrefab;
        [SerializeField] private GameObject kabukPrefab;
        [SerializeField] private GameObject tokmakPrefab;
        [SerializeField] private GameObject uyariHalkaPrefab;

        [Header("HUD")]
        [SerializeField] private Image canBarDolgu;
        [SerializeField] private TMP_Text canYazi;
        [SerializeField] private TMP_Text dalgaYazi;
        [SerializeField] private Image xpBarDolgu;
        [SerializeField] private GameObject bossBarKok;
        [SerializeField] private Image bossBarDolgu;
        [SerializeField] private ModernButonEfekti menuButon;

        [Header("3'lü Kart Seçimi")]
        [SerializeField] private GameObject kartPanel;
        [SerializeField] private ModernButonEfekti[] kartButonlar;
        [SerializeField] private TMP_Text[] kartBasliklar;
        [SerializeField] private TMP_Text[] kartEtkiler;

        [Header("Zafer / Yenilgi")]
        [SerializeField] private GameObject sonucPanel;
        [SerializeField] private TMP_Text sonucBaslik;
        [SerializeField] private TMP_Text sonucDetay;
        [SerializeField] private ModernButonEfekti tekrarButon;
        [SerializeField] private ModernButonEfekti sonucMenuButon;

        private DalgaSavasSimulasyonu _sim;
        private readonly List<DalgaOlayi> _olaylar = new List<DalgaOlayi>(24);
        private readonly Dictionary<int, Dusman3DKontrolcu> _dusmanObjeleri = new Dictionary<int, Dusman3DKontrolcu>();
        private readonly Dictionary<int, GameObject> _xpObjeleri = new Dictionary<int, GameObject>();

        private void Awake()
        {
            _sim = new DalgaSavasSimulasyonu(SavasSabitleri.Varsayilan());
            if (menuButon != null) menuButon.Tiklandi += () => SceneManager.LoadScene("AnaMenu");
            if (sonucMenuButon != null) sonucMenuButon.Tiklandi += () => SceneManager.LoadScene("AnaMenu");
            if (tekrarButon != null) tekrarButon.Tiklandi += YenidenBaslat;

            if (kartButonlar != null)
            {
                for (int i = 0; i < kartButonlar.Length; i++)
                {
                    int idx = i;
                    if (kartButonlar[i] != null) kartButonlar[i].Tiklandi += () => KartSecildi(idx);
                }
            }
        }

        private void Start()
        {
            // Edit modundaki önizleme düşmanlarını temizle ve Dalga 1 başlat
            GameObject onizleme = GameObject.Find("OnizlemeSavasGrubu");
            if (onizleme != null) Destroy(onizleme);

            YenidenBaslat();
        }

        public void YenidenBaslat()
        {
            foreach (var kv in _dusmanObjeleri) if (kv.Value != null) Destroy(kv.Value.gameObject);
            _dusmanObjeleri.Clear();
            foreach (var kv in _xpObjeleri) if (kv.Value != null) Destroy(kv.Value);
            _xpObjeleri.Clear();

            if (kartPanel != null) kartPanel.SetActive(false);
            if (sonucPanel != null) sonucPanel.SetActive(false);
            if (girisKontrolcu != null) girisKontrolcu.Sifirla();
            if (mira3D != null) mira3D.SilahDegistir(OyuncuProfili.SeciliSilah, false);

            _olaylar.Clear();
            _sim.Baslat(OyuncuProfili.SeciliSilah, _olaylar);
            DusmanlariEsitle(0f);
            HudGuncelle();
        }

        private void Update()
        {
            if (_sim.Durum != SavasDurumu.DevamEdiyor) return;

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            HareketNiyeti niyet = girisKontrolcu != null ? girisKontrolcu.OkuVeTuket() : HareketNiyeti.Bos;

            _olaylar.Clear();
            _sim.Adim(dt, niyet, _olaylar);

            for (int i = 0; i < _olaylar.Count; i++) OlayIsle(_olaylar[i]);

            if (mira3D != null) mira3D.Guncelle(_sim.OyuncuKonum, _sim.OyuncuHiz, _sim.OyuncuYon, dt);
            DusmanlariEsitle(dt);
            XpEsitle(dt);
            HudGuncelle();
        }

        private void OlayIsle(DalgaOlayi o)
        {
            switch (o.Tur)
            {
                case DalgaOlayTuru.AtesEdildi:
                    mira3D?.SaldiriTetikle();
                    vfx?.IgneIziGoster(mira3D != null ? mira3D.NamluKonumu() : new Vector3(o.Baslangic.X, 0.9f, o.Baslangic.Y), new Vector3(o.Hedef.X, 0f, o.Hedef.Y));
                    ses?.AtesCal();
                    break;

                case DalgaOlayTuru.CekicSavruldu:
                    mira3D?.SaldiriTetikle();
                    kamera?.Sars(0.18f, 0.12f);
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.PetAtesEdildi:
                    pirpir3D?.AtesTepkisi(new Vector3(o.Hedef.X, 0.5f, o.Hedef.Y));
                    vfx?.PetIziGoster(pirpir3D != null ? pirpir3D.transform.position : Vector3.up * 1.8f, new Vector3(o.Hedef.X, 0f, o.Hedef.Y));
                    break;

                case DalgaOlayTuru.DusmanVuruldu:
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu dk) && dk != null) dk.VurusTepkisi();
                    vfx?.IsabetEfekti(new Vector3(o.Hedef.X, 0f, o.Hedef.Y));
                    vfx?.HasarSayisiGoster(new Vector3(o.Hedef.X, 0f, o.Hedef.Y), o.Deger, o.Kritik);
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.DusmanOldu:
                    vfx?.OlumEfekti(new Vector3(o.Hedef.X, 0f, o.Hedef.Y), o.Kritik);
                    kamera?.Sars(o.Kritik ? 0.35f : 0.12f, o.Kritik ? 0.25f : 0.10f);
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu olu) && olu != null)
                    {
                        Destroy(olu.gameObject);
                        _dusmanObjeleri.Remove(o.HedefId);
                    }
                    break;

                case DalgaOlayTuru.OyuncuHasarAldi:
                    mira3D?.HasarTepkisi();
                    kamera?.Sars(0.26f, 0.16f);
                    break;

                case DalgaOlayTuru.BossDarbeIndi:
                    vfx?.OlumEfekti(new Vector3(o.Hedef.X, 0f, o.Hedef.Y), true);
                    kamera?.Sars(0.32f, 0.22f);
                    break;

                case DalgaOlayTuru.SeviyeAtlandi:
                    KartSeciminiAc();
                    break;

                case DalgaOlayTuru.ZaferKazanildi:
                    OyuncuProfili.Polen += _sim.KazanilanPolen;
                    OyuncuProfili.Seviye = Mathf.Max(OyuncuProfili.Seviye, _sim.Seviye);
                    OyuncuProfili.KazanilanCicek = true;
                    SonucAc(true);
                    break;

                case DalgaOlayTuru.YenilgiOldu:
                    SonucAc(false);
                    break;
            }
        }

        private void DusmanlariEsitle(float dt)
        {
            for (int i = 0; i < _sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = _sim.Dusmanlar[i];
                if (!d.Hayatta) continue;

                if (!_dusmanObjeleri.TryGetValue(d.Id, out Dusman3DKontrolcu k) || k == null)
                {
                    GameObject pref = d.Tur == DusmanTuru.Tokmak ? tokmakPrefab :
                                      d.Tur == DusmanTuru.Kabuk ? kabukPrefab :
                                      d.Tur == DusmanTuru.Kosucu ? kosucuPrefab : bitPrefab;
                    if (pref == null) continue;
                    GameObject go = Instantiate(pref, new Vector3(d.Konum.X, 0f, d.Konum.Y), Quaternion.identity);
                    k = go.GetComponent<Dusman3DKontrolcu>() ?? go.AddComponent<Dusman3DKontrolcu>();
                    k.temelOlcek = go.transform.localScale;
                    if (uyariHalkaPrefab != null && (d.Tur == DusmanTuru.Tokmak || d.Tur == DusmanTuru.Kosucu))
                    {
                        k.uyariHalkasi = Instantiate(uyariHalkaPrefab);
                        k.uyariHalkasi.SetActive(false);
                    }
                    _dusmanObjeleri[d.Id] = k;
                }
                k.DurumUygula(d, dt);
            }
        }

        private void XpEsitle(float dt)
        {
            for (int i = 0; i < _sim.Kristaller.Count; i++)
            {
                XpKristali x = _sim.Kristaller[i];
                if (x.Toplandi)
                {
                    if (_xpObjeleri.TryGetValue(x.Id, out GameObject eski) && eski != null)
                    {
                        Destroy(eski);
                        _xpObjeleri.Remove(x.Id);
                    }
                    continue;
                }

                if (!_xpObjeleri.TryGetValue(x.Id, out GameObject go) || go == null)
                {
                    go = vfx != null ? vfx.XpKristaliOlustur(new Vector3(x.Konum.X, 0f, x.Konum.Y)) : null;
                    if (go != null) _xpObjeleri[x.Id] = go;
                }
                else
                {
                    go.transform.position = new Vector3(x.Konum.X, 0.45f + Mathf.Sin(Time.time * 4f + x.Id) * 0.1f, x.Konum.Y);
                    go.transform.Rotate(0f, 110f * dt, 0f, Space.World);
                }
            }
        }

        private void HudGuncelle()
        {
            if (canBarDolgu != null) canBarDolgu.fillAmount = _sim.OyuncuMaxCan > 0 ? _sim.OyuncuCan / (float)_sim.OyuncuMaxCan : 0f;
            if (canYazi != null) canYazi.text = $"{_sim.OyuncuCan}/{_sim.OyuncuMaxCan}";
            if (dalgaYazi != null) dalgaYazi.text = $"DALGA {_sim.DalgaNo}/{DalgaSavasSimulasyonu.ToplamDalga}";
            if (xpBarDolgu != null) xpBarDolgu.fillAmount = _sim.SonrakiSeviyeXp > 0 ? _sim.Xp / (float)_sim.SonrakiSeviyeXp : 0f;

            DusmanVarligi boss = _sim.Dusmanlar.Find(d => d.Tur == DusmanTuru.Tokmak && d.Hayatta);
            if (bossBarKok != null) bossBarKok.SetActive(boss != null);
            if (boss != null && bossBarDolgu != null) bossBarDolgu.fillAmount = boss.Can / (float)boss.MaxCan;
        }

        private void KartSeciminiAc()
        {
            if (kartPanel == null) return;
            kartPanel.SetActive(true);
            for (int i = 0; i < _sim.SunulanKartlar.Count && i < kartButonlar.Length; i++)
            {
                if (kartBasliklar != null && i < kartBasliklar.Length && kartBasliklar[i] != null)
                    kartBasliklar[i].text = _sim.SunulanKartlar[i].Ad;
                if (kartEtkiler != null && i < kartEtkiler.Length && kartEtkiler[i] != null)
                    kartEtkiler[i].text = _sim.SunulanKartlar[i].Etki;
                if (kartButonlar[i] != null)
                {
                    Transform t = kartButonlar[i].transform;
                    t.DOKill();
                    t.localScale = Vector3.one * 0.72f;
                    t.DOScale(1f, 0.24f).SetDelay(i * 0.06f).SetEase(Ease.OutBack).SetUpdate(true);
                }
            }
        }

        private void KartSecildi(int index)
        {
            if (_sim.Durum != SavasDurumu.KartSecimi || index < 0 || index >= _sim.SunulanKartlar.Count) return;
            _sim.KartSec(_sim.SunulanKartlar[index].Id);
            if (kartPanel != null) kartPanel.SetActive(false);
        }

        private void SonucAc(bool zafer)
        {
            if (sonucPanel == null) return;
            sonucPanel.SetActive(true);
            sonucPanel.transform.localScale = Vector3.one * 0.8f;
            sonucPanel.transform.DOScale(1f, 0.28f).SetEase(Ease.OutBack).SetUpdate(true);
            if (sonucBaslik != null) sonucBaslik.text = zafer ? "ZAFER!" : "DÜŞTÜ";
            if (sonucDetay != null)
            {
                sonucDetay.text = zafer
                    ? $"+{_sim.KazanilanPolen} Polen kazanıldı!\nAltın çiçek Serana eklendi."
                    : $"Dalga {_sim.DalgaNo}/5 • {_sim.OldurulenSayisi} düşman temizlendi.";
            }
            if (zafer && vfx != null) vfx.OlumEfekti(new Vector3(_sim.OyuncuKonum.X, 0.5f, _sim.OyuncuKonum.Y), true);
        }
    }
}

