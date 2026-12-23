using System;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Glowbite.Sunum.ArayuzKurucu;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Atölye yükseltme satırları ve Sera yuva düğmeleri. Kuralları KaliciKayit verir;
    /// burada yalnız gösterilir ve dokunuş iletilir. Sahne dosyasına dokunmadan çalışma anında kurulur.
    /// </summary>
    internal sealed class KaliciPaneller
    {
        private static readonly string[] YukseltmeAdlari = { "Hasar", "Menzil ve vuruş hızı", "Can" };
        private static readonly string[] YukseltmeEtkileri = { "seviye başına +%8 hasar", "seviye başına +%4 menzil, -%4 aralık", "seviye başına +10 can" };
        private static readonly string[] YuvaAdlari = { "1. Saksı  •  Altın Filiz", "2. Saksı  •  Nane Yaprağı", "3. Saksı  •  Altın Çiçek" };
        private static readonly string[] YuvaEtkileri = { "Koşuya +10 can ile başla", "XP çekim alanı +0,6 m", "Koşu sonu Polen +%10" };
        private static readonly string[] YuvaKosullari = { "2. dalgaya ulaş", "3. dalgaya ulaş", "Bir zafer kazan" };

        private readonly Action _degisti;
        private readonly TextMeshProUGUI[] _seviyeMetni = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] _fiyatMetni = new TextMeshProUGUI[3];
        private readonly Image[] _fiyatZemini = new Image[3];
        private readonly ModernButonEfekti[] _satinAl = new ModernButonEfekti[3];
        private readonly TextMeshProUGUI[] _yuvaAlt = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] _yuvaEtiket = new TextMeshProUGUI[3];
        private readonly Image[] _yuvaZemin = new Image[3];
        private readonly ModernButonEfekti[] _yuvaButon = new ModernButonEfekti[3];

        public KaliciPaneller(Action degisti)
        {
            _degisti = degisti;
        }

        public void AtolyeKur(Transform atolyePanel, TMP_FontAsset font, Sprite kart)
        {
            for (int i = 0; i < 3; i++)
            {
                var tur = (YukseltmeTuru)i;
                Image satir = Resim("Yukseltme" + i, atolyePanel, kart, KartIc);
                Ust(satir.rectTransform, 0f, 430f + i * 98f, 876f, 92f);

                _seviyeMetni[i] = Yazi("Ad", satir.transform, font, "", 30f, Krem, TextAlignmentOptions.MidlineLeft);
                Ust(_seviyeMetni[i].rectTransform, -112f, 8f, 604f, 42f);
                Ust(Yazi("Etki", satir.transform, font, YukseltmeEtkileri[i], 23f, Nane, TextAlignmentOptions.MidlineLeft).rectTransform,
                    -112f, 50f, 604f, 34f);

                _satinAl[i] = Buton("SatinAl", satir.transform, kart, Safran, font, "", 28f, Murekkep,
                    out _fiyatZemini[i], out _fiyatMetni[i]);
                Ust(_fiyatZemini[i].rectTransform, 320f, 8f, 210f, 76f);
                _satinAl[i].Tiklandi += () => SatinAl(tur);
            }
        }

        /// <summary>Kartlar sahnede hazırdır (SaksiKart_1..3); metinleri güncellenir, sağa seçim düğmesi eklenir.</summary>
        public void SeraKur(Transform seraPanel, TMP_FontAsset font, Sprite kart)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform ic = seraPanel.Find($"SaksiKart_{i + 1}/Ic");
                if (ic == null) continue;

                Transform rozet = ic.Find("DurumRozet");
                if (rozet != null) rozet.gameObject.SetActive(false);
                TMP_Text baslik = ic.Find("Baslik")?.GetComponent<TMP_Text>();
                if (baslik != null) baslik.text = YuvaAdlari[i];
                _yuvaAlt[i] = ic.Find("Alt")?.GetComponent<TextMeshProUGUI>();

                _yuvaButon[i] = Buton("YuvaSec", ic, kart, Tas, font, "", 26f, Krem, out _yuvaZemin[i], out _yuvaEtiket[i]);
                RectTransform rt = _yuvaZemin[i].rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0.5f);
                rt.anchoredPosition = new Vector2(-22f, 0f);
                rt.sizeDelta = new Vector2(196f, 96f);
                int yuva = i + 1;
                _yuvaButon[i].Tiklandi += () => YuvaSec(yuva);
            }

            TMP_Text not = seraPanel.Find("AltNot")?.GetComponent<TMP_Text>();
            if (not != null) not.text = "Aynı anda tek saksı bonusu etkindir.";
        }

        public void Yenile()
        {
            KaliciKayit kayit = OyuncuProfili.Kayit;
            for (int i = 0; i < 3; i++)
            {
                var tur = (YukseltmeTuru)i;
                if (_seviyeMetni[i] != null)
                {
                    _seviyeMetni[i].text = $"{YukseltmeAdlari[i]}  •  Sv. {kayit.YukseltmeSeviyesi(tur)}/{KaliciKurallar.AzamiSeviye}";
                    int fiyat = kayit.Fiyat(tur);
                    bool alinir = kayit.AlinabilirMi(tur);
                    _fiyatMetni[i].text = fiyat < 0 ? "TAM" : $"{fiyat} Polen";
                    Etkinlik(_satinAl[i], _fiyatZemini[i], _fiyatMetni[i], alinir, Safran, Murekkep);
                }

                if (_yuvaButon[i] == null) continue;
                bool acik = kayit.SeraYuvasiAcikMi(i + 1);
                bool aktif = kayit.AktifSeraYuvasi == i + 1;
                if (_yuvaAlt[i] != null)
                    _yuvaAlt[i].text = acik ? YuvaEtkileri[i] : $"{YuvaEtkileri[i]}  •  {YuvaKosullari[i]}";
                _yuvaEtiket[i].text = !acik ? "KİLİTLİ" : aktif ? "ETKİN" : "SEÇ";
                Etkinlik(_yuvaButon[i], _yuvaZemin[i], _yuvaEtiket[i], acik, aktif ? Nane : Safran, Murekkep);
            }
        }

        private static void Etkinlik(ModernButonEfekti buton, Image zemin, TMP_Text etiket, bool acik, Color renk, Color yazi)
        {
            buton.enabled = acik;
            zemin.raycastTarget = acik;
            zemin.color = acik ? renk : Tas;
            etiket.color = acik ? yazi : new Color(Krem.r, Krem.g, Krem.b, 0.55f);
        }

        private void SatinAl(YukseltmeTuru tur)
        {
            if (!OyuncuProfili.Kayit.SatinAl(tur)) return;
            OyuncuProfili.Kaydet();
            _degisti?.Invoke();
        }

        private void YuvaSec(int yuva)
        {
            if (!OyuncuProfili.Kayit.SeraSec(yuva)) return;
            OyuncuProfili.Kaydet();
            _degisti?.Invoke();
        }
    }
}
