using System;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Glowbite.Sunum.ArayuzKurucu;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Atölye yükseltme satırları ve Sera saksı kartları. Kuralları KaliciKayit verir;
    /// burada yalnız gösterilir ve dokunuş iletilir. Hiyerarşi sahnededir (ArayuzPanelKurucu).
    /// </summary>
    internal sealed class KaliciPaneller
    {
        private static readonly string[] YuvaAdlari = { "1. Saksı · Altın Filiz", "2. Saksı · Nane Yaprağı", "3. Saksı · Altın Çiçek" };
        private static readonly string[] YuvaEtkileri = { "Koşuya +10 can ile başla", "XP çekim alanı +0,6 m", "Koşu sonu Polen +%10" };
        private static readonly string[] YuvaKosullari = { "2. dalgaya ulaş", "3. dalgaya ulaş", "Bir zafer kazan" };

        private readonly Action _degisti;
        private readonly Image[][] _pipler = new Image[3][];
        private readonly TMP_Text[] _seviyeMetni = new TMP_Text[3];
        private readonly TMP_Text[] _fiyatMetni = new TMP_Text[3];
        private readonly Image[] _fiyatZemini = new Image[3];
        private readonly ModernButonEfekti[] _satinAl = new ModernButonEfekti[3];
        private readonly DurumKarti[] _yuvalar = new DurumKarti[3];

        public KaliciPaneller(Action degisti)
        {
            _degisti = degisti;
        }

        public void AtolyeBagla(Transform atolyePanel)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform satir = atolyePanel.Find("Yukseltme" + i);
                if (satir == null) continue;

                _pipler[i] = new Image[KaliciKurallar.AzamiSeviye];
                for (int p = 0; p < _pipler[i].Length; p++) _pipler[i][p] = satir.Find("Pip" + p).GetComponent<Image>();
                _seviyeMetni[i] = satir.Find("Seviye").GetComponent<TMP_Text>();

                Transform satinAl = satir.Find("SatinAl");
                _fiyatZemini[i] = satinAl.GetComponent<Image>();
                _satinAl[i] = satinAl.GetComponent<ModernButonEfekti>();
                _fiyatMetni[i] = satinAl.Find("Etiket").GetComponent<TMP_Text>();
                var tur = (YukseltmeTuru)i;
                _satinAl[i].Tiklandi += () => SatinAl(tur);
            }
        }

        public void SeraBagla(Transform seraPanel)
        {
            for (int i = 0; i < 3; i++)
            {
                Transform kart = seraPanel.Find($"SaksiKart_{i + 1}");
                if (kart == null) continue;
                _yuvalar[i] = new DurumKarti(kart);
                int yuva = i + 1;
                _yuvalar[i].Tiklandi += () => YuvaSec(yuva);
            }
        }

        public void Yenile()
        {
            KaliciKayit kayit = OyuncuProfili.Kayit;
            for (int i = 0; i < 3; i++)
            {
                var tur = (YukseltmeTuru)i;
                if (_satinAl[i] != null)
                {
                    int seviye = kayit.YukseltmeSeviyesi(tur);
                    for (int p = 0; p < _pipler[i].Length; p++) _pipler[i][p].color = p < seviye ? Safran : Tas;
                    _seviyeMetni[i].text = $"{seviye}/{KaliciKurallar.AzamiSeviye}";

                    int fiyat = kayit.Fiyat(tur);
                    bool alinir = kayit.AlinabilirMi(tur);
                    _fiyatMetni[i].text = fiyat < 0 ? "TAM" : $"{fiyat} Polen";
                    _satinAl[i].enabled = alinir;
                    _fiyatZemini[i].raycastTarget = alinir;
                    _fiyatZemini[i].color = alinir ? Safran : Tas;
                    _fiyatMetni[i].color = alinir ? Murekkep : new Color(Krem.r, Krem.g, Krem.b, 0.6f);
                }

                if (_yuvalar[i] == null) continue;
                bool acik = kayit.SeraYuvasiAcikMi(i + 1);
                bool aktif = kayit.AktifSeraYuvasi == i + 1;
                _yuvalar[i].Uygula(
                    !acik ? KartDurumu.Kilitli : aktif ? KartDurumu.Etkin : KartDurumu.Acik,
                    YuvaAdlari[i], YuvaEtkileri[i],
                    !acik ? YuvaKosullari[i] : aktif ? "Bu saksı koşuya eşlik ediyor" : "Açık",
                    !acik ? "KİLİTLİ" : aktif ? "ETKİN" : "SEÇ");
            }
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
