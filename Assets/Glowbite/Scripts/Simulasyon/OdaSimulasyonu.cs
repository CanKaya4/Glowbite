using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public sealed class OyuncuDurumu
    {
        public SimVektor2 Konum;
        public SimVektor2 Hiz;
        public SimVektor2 BakinisYon;
        public int Can;
        public float HasarKorumaKalan;
        public float AtesSogumaKalan;
        public float HedefSadakatKalan;
        public int? MevcutHedefId;
    }

    public sealed class BitDurumu
    {
        public int Id;
        public SimVektor2 Konum;
        public SimVektor2 Hiz;
        public SimVektor2 BakinisYon;
        public int Can;
        public bool Hayatta;
        public bool SaldiriHazirliyor;
        public float AdimFazi;
        public float AdimCarpani;
    }

    public enum SimulasyonOlayTuru
    {
        AtesEdildi = 0,
        BitVuruldu = 1,
        BitOldu = 2,
        OyuncuHasarAldi = 3
    }

    public readonly struct SimulasyonOlayi
    {
        public readonly SimulasyonOlayTuru Tur;
        public readonly SimVektor2 Baslangic;
        public readonly SimVektor2 Hedef;
        public readonly int Deger;

        public SimulasyonOlayi(SimulasyonOlayTuru tur, SimVektor2 baslangic, SimVektor2 hedef, int deger)
        {
            Tur = tur;
            Baslangic = baslangic;
            Hedef = hedef;
            Deger = deger;
        }
    }

    public sealed class OdaSimulasyonu
    {
        public SavasSabitleri Sabitler { get; }
        public OyuncuDurumu Oyuncu { get; } = new OyuncuDurumu();
        public BitDurumu Bit { get; } = new BitDurumu();

        public float GecenSure { get; private set; }
        public int AtesSayisi { get; private set; }
        public int BitOlumSayisi { get; private set; }

        public OdaSimulasyonu(SavasSabitleri sabitler = null)
        {
            Sabitler = sabitler ?? SavasSabitleri.Varsayilan();
            Sifirla();
        }

        public void Sifirla()
        {
            GecenSure = 0f;
            AtesSayisi = 0;
            BitOlumSayisi = 0;

            Oyuncu.Konum = new SimVektor2(0f, -2.5f);
            Oyuncu.Hiz = SimVektor2.Sifir;
            Oyuncu.BakinisYon = SimVektor2.Ileri;
            Oyuncu.Can = Sabitler.OyuncuCan;
            Oyuncu.HasarKorumaKalan = 0f;
            Oyuncu.AtesSogumaKalan = 0f;
            Oyuncu.HedefSadakatKalan = 0f;
            Oyuncu.MevcutHedefId = null;

            Bit.Id = 1;
            Bit.Konum = new SimVektor2(0f, 4.8f);
            Bit.Hiz = SimVektor2.Sifir;
            Bit.BakinisYon = new SimVektor2(0f, -1f);
            Bit.Can = Sabitler.BitCan;
            Bit.Hayatta = true;
            Bit.SaldiriHazirliyor = false;
            Bit.AdimFazi = 0f;
            Bit.AdimCarpani = 1f;
        }

        public void Adim(float dt, HareketNiyeti niyet, List<SimulasyonOlayi> olaylar = null)
        {
            if (dt <= 0f)
            {
                return;
            }

            if (dt > 0.05f)
            {
                dt = 0.05f;
            }

            GecenSure += dt;

            if (Oyuncu.HasarKorumaKalan > 0f)
            {
                Oyuncu.HasarKorumaKalan -= dt;
                if (Oyuncu.HasarKorumaKalan < 0f) Oyuncu.HasarKorumaKalan = 0f;
            }

            if (Oyuncu.AtesSogumaKalan > 0f)
            {
                Oyuncu.AtesSogumaKalan -= dt;
                if (Oyuncu.AtesSogumaKalan < 0f) Oyuncu.AtesSogumaKalan = 0f;
            }

            if (Oyuncu.HedefSadakatKalan > 0f)
            {
                Oyuncu.HedefSadakatKalan -= dt;
                if (Oyuncu.HedefSadakatKalan < 0f) Oyuncu.HedefSadakatKalan = 0f;
            }

            // 1. Oyuncu hareketi (parmak kalkınca anında duruş, kenarda titreşimsiz kelepçe)
            if (niyet.Buyukluk > 0f && niyet.Yon.UzunlukKare > 1e-6f)
            {
                SimVektor2 normYon = niyet.Yon.Normalize();
                Oyuncu.Hiz = normYon * (Sabitler.OyuncuHiz * niyet.Buyukluk);
                Oyuncu.BakinisYon = normYon;
            }
            else
            {
                Oyuncu.Hiz = SimVektor2.Sifir;
            }

            SimVektor2 yeniOyuncu = Oyuncu.Konum + Oyuncu.Hiz * dt;
            float sinirX = Sabitler.ArenaYariGenislik - Sabitler.OyuncuYaricap;
            float sinirY = Sabitler.ArenaYariDerinlik - Sabitler.OyuncuYaricap;
            Oyuncu.Konum = SimVektor2.Kisitla(yeniOyuncu, -sinirX, sinirX, -sinirY, sinirY);

            // 2. Bit yaklaşma ritmi: "iki küçük adım (0.24 sn), kısa yön düzeltme (0.12 sn)"
            if (Bit.Hayatta)
            {
                const float donguSuresi = 0.60f;
                Bit.AdimFazi = (Bit.AdimFazi + dt) % donguSuresi;

                float ritimCarpani;
                if (Bit.AdimFazi < 0.20f)
                {
                    ritimCarpani = 1.18f;
                }
                else if (Bit.AdimFazi < 0.24f)
                {
                    ritimCarpani = 0.35f;
                }
                else if (Bit.AdimFazi < 0.44f)
                {
                    ritimCarpani = 1.25f;
                }
                else
                {
                    ritimCarpani = 0.18f;
                }

                Bit.AdimCarpani = ritimCarpani;

                SimVektor2 fark = Oyuncu.Konum - Bit.Konum;
                float mesafe = fark.Uzunluk;
                if (mesafe > 1e-4f)
                {
                    SimVektor2 yon = fark / mesafe;
                    Bit.BakinisYon = yon;
                    Bit.Hiz = yon * (Sabitler.BitHiz * ritimCarpani);
                    SimVektor2 yeniBit = Bit.Konum + Bit.Hiz * dt;
                    float bitSinirX = Sabitler.ArenaYariGenislik - Sabitler.BitYaricap;
                    float bitSinirY = Sabitler.ArenaYariDerinlik - Sabitler.BitYaricap;
                    Bit.Konum = SimVektor2.Kisitla(yeniBit, -bitSinirX, bitSinirX, -bitSinirY, bitSinirY);
                }
                else
                {
                    Bit.Hiz = SimVektor2.Sifir;
                }

                // Temas hasarı
                float temasMesafesi = Sabitler.OyuncuYaricap + Sabitler.BitYaricap;
                if (SimVektor2.Mesafe(Oyuncu.Konum, Bit.Konum) < temasMesafesi && Oyuncu.HasarKorumaKalan <= 0f)
                {
                    Oyuncu.Can -= Sabitler.BitTemasHasar;
                    if (Oyuncu.Can < 0) Oyuncu.Can = 0;
                    Oyuncu.HasarKorumaKalan = Sabitler.HasarKorumaSuresi;
                    olaylar?.Add(new SimulasyonOlayi(
                        SimulasyonOlayTuru.OyuncuHasarAldi,
                        Bit.Konum,
                        Oyuncu.Konum,
                        Sabitler.BitTemasHasar));
                }
            }
            else
            {
                Bit.Hiz = SimVektor2.Sifir;
            }

            // 3. Otomatik İğne tüfeği (hareketle çakışmaz)
            if (Bit.Hayatta && Oyuncu.AtesSogumaKalan <= 0f)
            {
                float hedefMesafe = SimVektor2.Mesafe(Oyuncu.Konum, Bit.Konum);
                if (hedefMesafe <= Sabitler.IgneMenzil)
                {
                    Oyuncu.MevcutHedefId = Bit.Id;
                    Oyuncu.HedefSadakatKalan = Sabitler.HedefSadakatSuresi;
                    Oyuncu.AtesSogumaKalan = Sabitler.IgnePeriyot;
                    AtesSayisi++;

                    SimVektor2 atesYonu = hedefMesafe > 1e-4f
                        ? (Bit.Konum - Oyuncu.Konum) / hedefMesafe
                        : Oyuncu.BakinisYon;

                    olaylar?.Add(new SimulasyonOlayi(
                        SimulasyonOlayTuru.AtesEdildi,
                        Oyuncu.Konum + atesYonu * 0.45f,
                        Bit.Konum,
                        Sabitler.IgneHasar));

                    Bit.Can -= Sabitler.IgneHasar;
                    olaylar?.Add(new SimulasyonOlayi(
                        SimulasyonOlayTuru.BitVuruldu,
                        Oyuncu.Konum,
                        Bit.Konum,
                        Sabitler.IgneHasar));

                    if (Bit.Can <= 0)
                    {
                        Bit.Can = 0;
                        Bit.Hayatta = false;
                        Bit.Hiz = SimVektor2.Sifir;
                        Oyuncu.MevcutHedefId = null;
                        BitOlumSayisi++;
                        olaylar?.Add(new SimulasyonOlayi(
                            SimulasyonOlayTuru.BitOldu,
                            Oyuncu.Konum,
                            Bit.Konum,
                            Sabitler.IgneHasar));
                    }
                }
            }
        }
    }
}

