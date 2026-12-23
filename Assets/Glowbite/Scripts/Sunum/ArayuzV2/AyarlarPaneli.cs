using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Glowbite.Sunum.ArayuzKurucu;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Ana menü ve duraklatma menüsünün ortak Ayarlar paneli. Güvenli alan kökünün altına kurulur.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AyarlarPaneli : MonoBehaviour
    {
        private Image _titresimZemin, _hareketZemin;
        private TextMeshProUGUI _titresimEtiket, _hareketEtiket, _muzikDeger, _efektDeger;
        private Slider _muzik, _efekt;
        private readonly Image[] _grafikZemin = new Image[3];
        private readonly TextMeshProUGUI[] _grafikEtiket = new TextMeshProUGUI[3];
        private Sprite _sprite;
        private TMP_FontAsset _font;
        private Action _tik;

        public event Action Kapandi;

        public bool AcikMi => gameObject.activeSelf;

        public static AyarlarPaneli Kur(Transform guvenliKok, TMP_FontAsset font, Sprite kartSprite, Action tikSesi)
        {
            Image perde = Resim("AyarlarKatmani", guvenliKok, null, new Color(Murekkep.r, Murekkep.g, Murekkep.b, 0.92f), true);
            // Perde güvenli alanın dışını da örter.
            Doldur(perde.rectTransform, 400f);
            var panel = perde.gameObject.AddComponent<AyarlarPaneli>();
            panel._font = font;
            panel._sprite = kartSprite;
            panel._tik = tikSesi;
            panel.IcerikKur();
            panel.gameObject.SetActive(false);
            return panel;
        }

        public void Ac()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Yenile();
        }

        public void Kapat()
        {
            if (!gameObject.activeSelf) return;
            Ayarlar.Kaydet();
            gameObject.SetActive(false);
            Kapandi?.Invoke();
        }

        private void IcerikKur()
        {
            Image kenar = Resim("Kart", transform, _sprite, Tas, true);
            RectTransform kart = kenar.rectTransform;
            kart.anchorMin = kart.anchorMax = new Vector2(0.5f, 0.5f);
            kart.sizeDelta = new Vector2(936f, 1368f);
            Image ic = Resim("Ic", kart, _sprite, KartIc);
            Doldur(ic.rectTransform, -4f);

            Ust(Yazi("Baslik", kart, _font, "AYARLAR", 56f, Safran).rectTransform, 0f, 48f, 840f, 80f);

            _muzik = SesSatiri(kart, "Müzik ve ortam", 164f, out _muzikDeger);
            _muzik.onValueChanged.AddListener(v => { Ayarlar.MuzikAyarla(v); Yenile(); });
            _efekt = SesSatiri(kart, "Efektler", 392f, out _efektDeger);
            _efekt.onValueChanged.AddListener(v => { Ayarlar.EfektAyarla(v); Yenile(); });

            ModernButonEfekti titresim = AnahtarSatiri(kart, "Titreşim", 620f, out _titresimZemin, out _titresimEtiket);
            titresim.Tiklandi += () =>
            {
                Ayarlar.TitresimAyarla(!Ayarlar.Titresim);
                Ayarlar.Titret();
                TikVeYenile();
            };
            ModernButonEfekti hareket = AnahtarSatiri(kart, "Az hareket", 776f, out _hareketZemin, out _hareketEtiket);
            hareket.Tiklandi += () =>
            {
                Ayarlar.AzHareketAyarla(!OyuncuProfili.AzHareket);
                TikVeYenile();
            };

            Ust(Yazi("GrafikBaslik", kart, _font, "Grafik kalitesi", 40f, Krem, TextAlignmentOptions.Left).rectTransform, 0f, 940f, 816f, 56f);
            string[] adlar = { "Düşük", "Orta", "Yüksek" };
            for (int i = 0; i < 3; i++)
            {
                int seviye = i;
                ModernButonEfekti b = Buton("Grafik" + i, kart, _sprite, Tas, _font, adlar[i], 36f, Krem, out _grafikZemin[i], out _grafikEtiket[i]);
                Ust(_grafikZemin[i].rectTransform, (i - 1) * 280f, 1008f, 256f, 144f);
                b.Tiklandi += () => { Ayarlar.GrafikAyarla(seviye); TikVeYenile(); };
            }

            ModernButonEfekti tamam = Buton("Tamam", kart, _sprite, Safran, _font, "TAMAM", 44f, Murekkep, out Image tamamZemin, out _);
            Ust(tamamZemin.rectTransform, 0f, 1136f + 40f, 816f, 144f);
            tamam.Tiklandi += () => { _tik?.Invoke(); Kapat(); };
        }

        private Slider SesSatiri(RectTransform kart, string ad, float y, out TextMeshProUGUI deger)
        {
            Ust(Yazi(ad, kart, _font, ad, 40f, Krem, TextAlignmentOptions.Left).rectTransform, 0f, y, 816f, 56f);
            deger = Yazi(ad + "Deger", kart, _font, "", 40f, Nane, TextAlignmentOptions.Right);
            Ust(deger.rectTransform, 0f, y, 816f, 56f);

            RectTransform kok = Ust(Kutu(ad + "Surgu", kart), 0f, y + 60f, 816f, 144f);
            var dokunma = kok.gameObject.AddComponent<Image>();
            dokunma.color = Color.clear;

            Image ray = Resim("Ray", kok, null, Tas);
            ray.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            ray.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            ray.rectTransform.sizeDelta = new Vector2(0f, 20f);

            RectTransform doluAlan = Kutu("DoluAlan", ray.transform);
            Doldur(doluAlan);
            Image dolu = Resim("Dolu", doluAlan, null, Nane);
            dolu.rectTransform.sizeDelta = Vector2.zero;

            RectTransform topuzAlan = Kutu("TopuzAlan", kok);
            topuzAlan.anchorMin = new Vector2(0f, 0.5f);
            topuzAlan.anchorMax = new Vector2(1f, 0.5f);
            topuzAlan.offsetMin = new Vector2(36f, -36f);
            topuzAlan.offsetMax = new Vector2(-36f, 36f);
            Image topuz = Resim("Topuz", topuzAlan, _sprite, Safran, true);
            topuz.rectTransform.sizeDelta = new Vector2(72f, 0f);

            var slider = kok.gameObject.AddComponent<Slider>();
            slider.transition = Selectable.Transition.None;
            slider.fillRect = dolu.rectTransform;
            slider.handleRect = topuz.rectTransform;
            slider.targetGraphic = topuz;
            return slider;
        }

        private ModernButonEfekti AnahtarSatiri(RectTransform kart, string ad, float y, out Image zemin, out TextMeshProUGUI etiket)
        {
            Ust(Yazi(ad, kart, _font, ad, 40f, Krem, TextAlignmentOptions.Left).rectTransform, -140f, y + 44f, 536f, 56f);
            ModernButonEfekti b = Buton(ad + "Anahtar", kart, _sprite, Tas, _font, "", 36f, Krem, out zemin, out etiket);
            Ust(zemin.rectTransform, 280f, y, 256f, 144f);
            return b;
        }

        private void TikVeYenile()
        {
            _tik?.Invoke();
            Yenile();
        }

        private void Yenile()
        {
            _muzik.SetValueWithoutNotify(Ayarlar.Muzik);
            _efekt.SetValueWithoutNotify(Ayarlar.Efekt);
            _muzikDeger.text = "%" + Mathf.RoundToInt(Ayarlar.Muzik * 100f);
            _efektDeger.text = "%" + Mathf.RoundToInt(Ayarlar.Efekt * 100f);
            Anahtar(_titresimZemin, _titresimEtiket, Ayarlar.Titresim);
            Anahtar(_hareketZemin, _hareketEtiket, OyuncuProfili.AzHareket);
            for (int i = 0; i < 3; i++)
            {
                bool secili = Ayarlar.Grafik == i;
                _grafikZemin[i].color = secili ? Safran : Tas;
                _grafikEtiket[i].color = secili ? Murekkep : Krem;
            }
        }

        private static void Anahtar(Image zemin, TextMeshProUGUI etiket, bool acik)
        {
            zemin.color = acik ? Nane : Tas;
            etiket.color = acik ? Murekkep : Krem;
            etiket.text = acik ? "AÇIK" : "KAPALI";
        }
    }
}
