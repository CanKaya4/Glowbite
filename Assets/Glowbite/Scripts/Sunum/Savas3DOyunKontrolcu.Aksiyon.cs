using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    // Aksiyon paketi: sınıf pasifleri, kuşatma şeridi, Dikenli ve Karanlık Güve olayları. Kural içermez.
    public sealed partial class Savas3DOyunKontrolcu
    {
        private const float AgirOkDurmasi = 0.030f, HizIziAraligi = 0.045f;
        private KusatmaSeridi _kusatmaSeridi;
        private float _hizIzi;

        private void AksiyonOlayi(in DalgaOlayi o, Vector3 namlu)
        {
            Vector3 bas = ZeminYuksekligi.Yer(o.Baslangic), hedef = ZeminYuksekligi.Yer(o.Hedef), yon = hedef - bas;
            yon.y = 0f;
            yon = yon.sqrMagnitude > 1e-4f ? yon.normalized : mira3D != null ? mira3D.transform.forward : Vector3.forward;
            switch (o.Tur)
            {
                case DalgaOlayTuru.AgirOkAtildi:
                    isiklar?.AgirOk(namlu, hedef);
                    kamera?.Sars(0.12f, 0.11f);
                    ses?.AgirOkCal();
                    Ayarlar.Titret(18);
                    // Kısa hitstop: Time.timeScale değişmez, yalnız simülasyon adımı bekler.
                    _durma = Mathf.Max(_durma, AgirOkDurmasi);
                    mira3D?.Tut(AgirOkDurmasi);
                    break;

                case DalgaOlayTuru.ZincirBuyusu:
                    isiklar?.ZincirArki(bas, hedef, o.Deger);
                    if (o.Deger == 1) ses?.ZincirBuyusuCal();
                    break;

                case DalgaOlayTuru.KiranSavurma:
                    isiklar?.KiranYayi(bas, yon, _sim.KiranMenzili);
                    mira3D?.TamTurBaslat();
                    kamera?.Sars(0.15f, 0.13f);
                    ses?.KiranCal();
                    Ayarlar.Titret(22);
                    break;

                case DalgaOlayTuru.GolgePatlamasi:
                    isiklar?.GolgePatlamasi(hedef, yon);
                    kamera?.Sars(0.15f, 0.12f);
                    ses?.GolgeCal();
                    Ayarlar.Titret(22);
                    break;

                case DalgaOlayTuru.DikenliKilitlendi:
                    ses?.ToprakTitremeCal();
                    break;

                case DalgaOlayTuru.DikenliFirladi:
                    isiklar?.DikenliFirlama(hedef, _sim.Sabitler.DikenliYaricap);
                    kamera?.Sars(0.11f, 0.12f);
                    ses?.DikenliFirlamaCal();
                    break;

                case DalgaOlayTuru.DikenliGomuldu:
                    isiklar?.ToprakTitremesi(bas, 0.45f, 9);
                    vfx?.AyakTozu(bas + Vector3.up * 0.06f, true);
                    break;

                case DalgaOlayTuru.GuveGerildi:
                    ses?.GuveGerilCal();
                    break;

                case DalgaOlayTuru.GuveDaldi:
                    isiklar?.GuveDalisi(bas, hedef);
                    ses?.GuveDalisCal();
                    break;
            }
        }

        private void HizIziGuncelle(float dt)
        {
            if (isiklar == null || mira3D == null || _sim.HizPatlamaKalan <= 0f || _sim.Durum != SavasDurumu.DevamEdiyor || _sim.OyuncuHiz.Uzunluk < 1f || OyuncuProfili.AzHareket) return;
            _hizIzi += dt;
            if (_hizIzi < HizIziAraligi) return;
            _hizIzi = 0f;
            isiklar.HizIzi(mira3D.transform.position, new Vector3(_sim.OyuncuHiz.X, 0f, _sim.OyuncuHiz.Y).normalized, Mathf.Clamp01(_sim.HizPatlamaKalan / 0.5f));
        }

        private void KusatmaSeridiGoster(int saniye)
        {
            if (_kusatmaSeridi == null)
            {
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform : dalgaYazi != null ? dalgaYazi.canvas.transform : null;
                if (ebeveyn == null) return;
                _kusatmaSeridi = KusatmaSeridi.Olustur(ebeveyn, dalgaYazi != null ? dalgaYazi.font : null);
            }
            if (_banner != null) _banner.Gizle();
            _kusatmaSeridi.Goster("KUŞATMA BAŞLADI • SÜRÜ UYANIYOR", saniye + " SANİYE DAYAN");
        }
    }
}
