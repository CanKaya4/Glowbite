using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Mühendis yolu: E1 Cep Kulesi, E2 Mıknatıs, E3 Çapraz Ateş, E4 Uzun Namlu, E5 Bakım, Ray Ustası.
    // Sayılar kurallar.json "turret" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const float KuleYenilemeSn = 6f;
        public const float KuleAtisSn = 0.6f;
        public const int KuleHasari = 10;
        public const float KuleTemelMenzil = 5f;
        public const float KuleMenzilEki = 1.5f;
        public const float KuleKurulumMesafesi = 0.9f;
        public const int KuleYanHerKac = 4;
        public const float KuleYanAci = 60f;
        public const int KuleYanHasari = 8;
        public const float KuleCekimYaricapi = 2.5f;
        public const float KuleCekimMesafesi = 0.8f;
        public const float KulePatlamaYaricapi = 1.6f;
        public const int KulePatlamaHasari = 20;
        public const float RaySuresi = 2f;
        public const int RayHasari = 20;
        public const float RayYariGenislik = 0.6f;

        public bool KuleVar { get; private set; }
        public SimVektor2 KuleKonum { get; private set; }
        public float KuleMenzili => KuleTemelMenzil + (KartSecildiMi("E4") ? KuleMenzilEki : 0f);
        public float RayKalan { get; private set; }
        public SimVektor2 RayBaslangic { get; private set; }
        public SimVektor2 RayBitis { get; private set; }

        private float _kuleYenileme;
        private float _kuleAtis;
        private int _kuleAtisSayaci;
        private bool _kuleIlkMermi;
        private readonly HashSet<int> _rayVurulan = new HashSet<int>();
        private readonly List<DusmanVarligi> _kuleHat = new List<DusmanVarligi>(8);

        private void KuleSifirla()
        {
            KuleVar = false;
            KuleKonum = SimVektor2.Sifir;
            RayKalan = 0f;
            _kuleYenileme = 0f;
            _kuleAtis = 0f;
            _kuleAtisSayaci = 0;
            _kuleIlkMermi = false;
            _rayVurulan.Clear();
        }

        private void KuleIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!KartSecildiMi("E1")) return;
            // Oyuncu gizliyken kule susar ve taşınmaz; döşenmiş ray süresini tamamlar.
            if (Gizli) { RayIlerlet(dt, olaylar); return; }
            _kuleYenileme -= dt;
            if (!KuleVar || _kuleYenileme <= 0f) KuleKur(olaylar);

            _kuleAtis -= dt;
            if (_kuleAtis <= 0f) KuleAtesle(olaylar);
            RayIlerlet(dt, olaylar);
        }

        private void KuleKur(List<DalgaOlayi> olaylar)
        {
            // Bakım: eski kule sökülürken yerinde patlar.
            if (KuleVar && KartSecildiMi("E5"))
            {
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KulePatladi, 0, KuleKonum, KuleKonum, KulePatlamaHasari, true));
                AlanHasari(KuleKonum, KulePatlamaYaricapi, KulePatlamaHasari, null, olaylar);
            }

            var yan = new SimVektor2(-OyuncuBakis.Y, OyuncuBakis.X);
            KuleKonum = EngellerdenCikar(OyuncuKonum + yan.Normalize() * KuleKurulumMesafesi, 0.35f);
            KuleVar = true;
            _kuleYenileme = KuleYenilemeSn;
            _kuleAtis = Math.Min(_kuleAtis, 0.2f);
            _kuleIlkMermi = true;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KuleKuruldu, 0, OyuncuKonum, KuleKonum, (int)(KuleYenilemeSn * 1000f)));

            if (KartSecildiMi("E2")) KuleCek(olaylar);
            if (RayUstasiAktif) RayCiz(olaylar);
        }

        // Yalnız küçükler çekilir; boss ve Kabuk yerinden oynamaz.
        private void KuleCek(List<DalgaOlayi> olaylar)
        {
            int sayi = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || ElitMi(d.Tur) || d.Hucumda || d.SaldiriHazirliyor || d.Algi == DusmanAlgisi.Uyku) continue;
                SimVektor2 ara = KuleKonum - d.Konum;
                float mesafe = ara.Uzunluk;
                if (mesafe > KuleCekimYaricapi || mesafe <= 1e-4f) continue;
                float adim = Math.Min(KuleCekimMesafesi, Math.Max(0f, mesafe - d.Yaricap - 0.35f));
                d.ItmeKalan = 0f;
                d.Konum = YereOturt(d, d.Konum + ara * (adim / mesafe));
                sayi++;
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KuleCekti, 0, KuleKonum, KuleKonum, sayi));
        }

        private void KuleAtesle(List<DalgaOlayi> olaylar)
        {
            float menzil = KuleMenzili;
            DusmanVarligi hedef = EnYakin(KuleKonum, menzil, null);
            if (hedef == null) return;
            _kuleAtis = KuleAtisSn;
            _kuleAtisSayaci++;
            SimVektor2 yon = (hedef.Konum - KuleKonum).Normalize();

            // Uzun Namlu: kurulumdan sonraki ilk mermi arkadaki bir düşmana da geçer.
            _kuleHat.Clear();
            if (_kuleIlkMermi && KartSecildiMi("E4")) HatUzerindekiler(KuleKonum, yon, menzil, 2, _kuleHat);
            _kuleIlkMermi = false;
            if (!_kuleHat.Contains(hedef)) _kuleHat.Insert(0, hedef);
            SimVektor2 uc = _kuleHat[_kuleHat.Count - 1].Konum;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KuleAtesEtti, hedef.Id, KuleKonum, uc, KuleHasari));
            for (int i = 0; i < _kuleHat.Count; i++) DusmanaHasarVer(_kuleHat[i], KuleHasari, KuleKonum, false, olaylar);
            if (SimsekKulesiAktif) SimsekKulesiSicrat(hedef, olaylar);

            if (!KartSecildiMi("E3") || _kuleAtisSayaci % KuleYanHerKac != 0) return;
            for (int taraf = -1; taraf <= 1; taraf += 2)
            {
                SimVektor2 yanYon = Dondur(yon, taraf * KuleYanAci * Math.PI / 180.0);
                HatUzerindekiler(KuleKonum, yanYon, menzil, 1, _kuleHat);
                SimVektor2 son = _kuleHat.Count > 0 ? _kuleHat[0].Konum : KuleKonum + yanYon * menzil;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KuleAtesEtti, _kuleHat.Count > 0 ? _kuleHat[0].Id : 0, KuleKonum, son, KuleYanHasari, true));
                if (_kuleHat.Count > 0) DusmanaHasarVer(_kuleHat[0], KuleYanHasari, KuleKonum, false, olaylar);
            }
        }

        // Ray kulenin baktığı en kalabalık doğrultuya döşenir.
        private void RayCiz(List<DalgaOlayi> olaylar)
        {
            float menzil = KuleMenzili;
            if (!HatHedefi(KuleKonum, menzil, int.MaxValue, out SimVektor2 yon, _kuleHat)) yon = OyuncuBakis;
            RayBaslangic = KuleKonum;
            RayBitis = KuleKonum + yon.Normalize() * menzil;
            RayKalan = RaySuresi;
            _rayVurulan.Clear();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.RayCizildi, 0, RayBaslangic, RayBitis, (int)(RaySuresi * 1000f)));
        }

        // Ray süresi boyunca üstüne basan her düşman bir kez hasar alır.
        private void RayIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (RayKalan <= 0f) return;
            RayKalan -= dt;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || _rayVurulan.Contains(d.Id)) continue;
                if (ParcayaMesafe(d.Konum, RayBaslangic, RayBitis) > d.Yaricap + RayYariGenislik) continue;
                _rayVurulan.Add(d.Id);
                DusmanaHasarVer(d, RayHasari, d.Konum, true, olaylar, 0f);
            }
        }
    }
}
