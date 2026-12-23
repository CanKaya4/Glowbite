using System;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Glowbite.Sunum.ArayuzKurucu;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İstasyon sekmesi: bölüm seçimi. Kilit kuralını KaliciKayit verir; burada yalnız gösterilir
    /// ve dokunuş iletilir. Sahne dosyasına dokunmadan çalışma anında kurulur.
    /// </summary>
    internal sealed class BolumPaneli
    {
        private readonly Action _degisti;
        private readonly TextMeshProUGUI[] _alt = new TextMeshProUGUI[Bolumler.Tumu.Length];
        private readonly TextMeshProUGUI[] _etiket = new TextMeshProUGUI[Bolumler.Tumu.Length];
        private readonly Image[] _zemin = new Image[Bolumler.Tumu.Length];
        private readonly ModernButonEfekti[] _buton = new ModernButonEfekti[Bolumler.Tumu.Length];

        public BolumPaneli(Action degisti)
        {
            _degisti = degisti;
        }

        public void Kur(Transform panel, TMP_FontAsset font, Sprite kart)
        {
            // Sahnedeki yer tutucu metnin yerini bölüm kartları alır.
            Transform govde = panel.Find("Govde");
            if (govde != null) govde.gameObject.SetActive(false);
            TMP_Text altBaslik = panel.Find("AltBaslik")?.GetComponent<TMP_Text>();
            if (altBaslik != null) altBaslik.text = "Bölüm seç";

            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                BolumTanimi bolum = Bolumler.Tumu[i];
                Image satir = Resim("Bolum_" + bolum.Id, panel, kart, KartIc);
                Ust(satir.rectTransform, 0f, 148f + i * 152f, 876f, 140f);

                Ust(Yazi("Ad", satir.transform, font, $"{i + 1}. {bolum.Ad}", 36f, Krem, TextAlignmentOptions.MidlineLeft).rectTransform,
                    -112f, 18f, 604f, 52f);
                _alt[i] = Yazi("Alt", satir.transform, font, "", 24f, Nane, TextAlignmentOptions.MidlineLeft);
                Ust(_alt[i].rectTransform, -112f, 76f, 604f, 44f);

                _buton[i] = Buton("Sec", satir.transform, kart, Safran, font, "", 28f, Murekkep, out _zemin[i], out _etiket[i]);
                Ust(_zemin[i].rectTransform, 320f, 22f, 210f, 96f);
                string id = bolum.Id;
                _buton[i].Tiklandi += () => Sec(id);
            }
        }

        public void Yenile()
        {
            KaliciKayit kayit = OyuncuProfili.Kayit;
            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                if (_buton[i] == null) continue;
                BolumTanimi bolum = Bolumler.Tumu[i];
                bool acik = kayit.BolumAcikMi(bolum.Id);
                bool secili = kayit.SeciliBolum == bolum;

                _alt[i].text = acik
                    ? $"{bolum.DalgaSayisi} dalga  •  Polen x{bolum.OdulCarpani.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))}"
                    : $"Kilitli: {Bolumler.Tumu[Bolumler.Sira(bolum.Gerekli)].Ad} zaferi gerekir";
                _etiket[i].text = !acik ? "KİLİTLİ" : secili ? "SEÇİLİ" : "SEÇ";
                _buton[i].enabled = acik;
                _zemin[i].raycastTarget = acik;
                _zemin[i].color = !acik ? Tas : secili ? Nane : Safran;
                _etiket[i].color = acik ? Murekkep : new Color(Krem.r, Krem.g, Krem.b, 0.55f);
            }
        }

        private void Sec(string id)
        {
            if (!OyuncuProfili.Kayit.BolumSec(id)) return;
            OyuncuProfili.Kaydet();
            _degisti?.Invoke();
        }
    }
}
