using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    // Aksiyon paketi: sınıf pasifleri, kuşatma şeridi, Dikenli ve Karanlık Güve olayları. Kural içermez.
    public sealed partial class Savas3DOyunKontrolcu
    {
        private const float AgirOkDurmasi = 0.030f, HizIziAraligi = 0.045f;
        // Mikro hitstop: Time.timeScale değişmez, yalnız simülasyon adımı bekler. Sürü biçilirken peş peşe ölümler
        // oyunu ağırlaştırmasın diye ölüm duraklamaları arasında en az bu kadar geçer.
        private const float KiranDurmasi = 0.035f, GolgeDurmasi = 0.032f, OlumDurmasi = 0.028f, OlumDurmaAraligi = 0.14f;
        private float _sonOlumDurmasi = -9f;
        private KusatmaSeridi _kusatmaSeridi;
        private float _hizIzi;

        private void PasifDarbesi(Vector3 yon, float durma, float durtme)
        {
            _durma = Mathf.Max(_durma, durma);
            // Yalnız kahraman ve silah yerel olarak duraklar; dünya ve Time.timeScale akar.
            mira3D?.Tut(durma);
            kamera?.Durt(yon, durtme);
        }

        private void OlumDarbesi(Vector3 yon)
        {
            kamera?.Durt(yon, 0.065f);
            if (Time.time - _sonOlumDurmasi < OlumDurmaAraligi) return;
            _sonOlumDurmasi = Time.time;
            _durma = Mathf.Max(_durma, OlumDurmasi);
            mira3D?.Tut(OlumDurmasi);
        }

        /// <summary>
        /// Atışın başlangıç noktası: silah ucunun yüksekliği ve ileri payı korunur, yana kaçıklığı atılır.
        /// Böylece çizilen uçuş çizgisi yatayda simülasyonun atış yönüyle birebir aynıdır; yalnız yükseklik uca doğru eşitlenir.
        /// </summary>
        public static Vector3 EksenNamlusu(in DalgaOlayi o, Vector3 namlu)
        {
            if (o.Tur != DalgaOlayTuru.AtesEdildi && o.Tur != DalgaOlayTuru.AgirOkAtildi && o.Tur != DalgaOlayTuru.KureFirlatildi && o.Tur != DalgaOlayTuru.EkIgneAtildi) return namlu;
            var fark = new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y);
            float uzak = fark.magnitude;
            if (uzak < 0.05f) return namlu;
            Vector3 yon = fark / uzak, bas = new Vector3(o.Baslangic.X, 0f, o.Baslangic.Y);
            float ileri = Mathf.Clamp(Vector3.Dot(namlu - bas, yon), 0.15f, Mathf.Max(0.15f, uzak * 0.6f));
            Vector3 p = bas + yon * ileri;
            p.y = namlu.y;
            return p;
        }

        private void AksiyonOlayi(in DalgaOlayi o, Vector3 namlu)
        {
            Vector3 bas = ZeminYuksekligi.Yer(o.Baslangic), hedef = ZeminYuksekligi.Yer(o.Hedef), yon = hedef - bas;
            yon.y = 0f;
            yon = yon.sqrMagnitude > 1e-4f ? yon.normalized : mira3D != null ? mira3D.transform.forward : Vector3.forward;
            switch (o.Tur)
            {
                case DalgaOlayTuru.AgirOkAtildi:
                    isiklar?.AgirOk(namlu, hedef);
                    PasifDarbesi(yon, AgirOkDurmasi, 0.13f);
                    ses?.AgirOkCal();
                    Ayarlar.Titret(18);
                    break;

                case DalgaOlayTuru.ZincirBuyusu:
                    isiklar?.ZincirArki(bas, hedef, o.Deger);
                    if (o.Deger == 1) ses?.ZincirBuyusuCal();
                    break;

                case DalgaOlayTuru.KiranSavurma:
                    isiklar?.KiranYayi(bas, yon, _sim.KiranMenzili);
                    mira3D?.TamTurBaslat();
                    PasifDarbesi(yon, KiranDurmasi, 0.15f);
                    ses?.KiranCal();
                    Ayarlar.Titret(22);
                    break;

                case DalgaOlayTuru.GolgePatlamasi:
                    isiklar?.GolgePatlamasi(hedef, yon);
                    PasifDarbesi(yon, GolgeDurmasi, 0.15f);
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
