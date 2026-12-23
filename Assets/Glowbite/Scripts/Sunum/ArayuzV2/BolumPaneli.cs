using System;
using System.Globalization;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İstasyon sekmesi: bölüm seçimi. Kilit kuralını KaliciKayit verir; burada yalnız gösterilir
    /// ve dokunuş iletilir. Hiyerarşi sahnededir (ArayuzPanelKurucu).
    /// </summary>
    internal sealed class BolumPaneli
    {
        private readonly Action _degisti;
        private readonly DurumKarti[] _kartlar = new DurumKarti[Bolumler.Tumu.Length];

        public BolumPaneli(Action degisti)
        {
            _degisti = degisti;
        }

        public void Bagla(Transform panel)
        {
            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                string id = Bolumler.Tumu[i].Id;
                Transform kart = panel.Find("Bolum_" + id);
                if (kart == null) continue;
                _kartlar[i] = new DurumKarti(kart);
                _kartlar[i].Tiklandi += () => Sec(id);
            }
        }

        public void Yenile()
        {
            KaliciKayit kayit = OyuncuProfili.Kayit;
            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                if (_kartlar[i] == null) continue;
                BolumTanimi bolum = Bolumler.Tumu[i];
                bool acik = kayit.BolumAcikMi(bolum.Id);
                bool secili = kayit.SeciliBolum == bolum;

                string carpan = bolum.OdulCarpani.ToString("0.##", CultureInfo.GetCultureInfo("tr-TR"));
                _kartlar[i].Uygula(
                    !acik ? KartDurumu.Kilitli : secili ? KartDurumu.Etkin : KartDurumu.Acik,
                    bolum.Ad,
                    $"{Bolumler.SektorDalgaSayisi(bolum)} dalga · Polen x{carpan}",
                    !acik ? $"{Bolumler.Tumu[Bolumler.Sira(bolum.Gerekli)].Ad} zaferi gerekir" : secili ? "Sıradaki sefer" : "Açık durak",
                    !acik ? "KİLİTLİ" : secili ? "SEÇİLİ" : "SEÇ");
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
