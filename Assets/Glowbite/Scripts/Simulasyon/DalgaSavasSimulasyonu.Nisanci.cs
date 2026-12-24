using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Tohum Yayı (doğrultu hedefli delici ok) ve Nişancı yolu: N2 İğne, N3 Sekme, N4 Çifte Uç, N5 Nokta Atışı,
    // Delici Ark. Sayılar kurallar.json "seedBow" ve "marksman" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const int TohumHasarTaban = 20;
        public const float TohumMenzilTaban = 5f;
        public const float TohumPeriyotTaban = 0.8f;
        /// <summary>Okun ilk hedeften sonra deldiği düşman sayısı.</summary>
        public const int TohumDelme = 1;
        public const float OkYariGenislik = 0.3f;

        public const int IgneOkHasari = 10;
        public const float SekmeMenzili = 3f;
        public const float SekmeGucu = 0.65f;
        public const int CifteUcHerKac = 3;
        public const float CifteUcGucu = 0.7f;
        public const int NoktaHerKac = 3;
        public const int NoktaEkHasar = 18;
        public const int ArkHerKac = 4;
        public const int ArkEkDelme = 2;

        public int TohumHasari => (int)Math.Round(TohumHasarTaban * (1f + _bonus.HasarArtisi));
        public float TohumMenzili => TohumMenzilTaban * (1f + _bonus.MenzilArtisi);
        public float TohumPeriyodu => TohumPeriyotTaban * (1f - _bonus.PeriyotAzalisi);
        /// <summary>Anlık isabetli ok atan silahlar; Delici Ark bunların atışına biner, diğerlerinde ek oktan sayılır.</summary>
        public bool MenzilliSilah => Silah == SilahTuru.IgneTufegi || Silah == SilahTuru.TohumYayi;

        private int _atisSayaci;
        private int _igneSayaci;
        private int _noktaHedefId;
        private int _noktaSayisi;
        private readonly List<DusmanVarligi> _hattakiler = new List<DusmanVarligi>(16);
        private readonly List<DusmanVarligi> _enIyiHat = new List<DusmanVarligi>(16);
        private readonly List<float> _hatMesafeleri = new List<float>(16);

        private void NisanciSifirla()
        {
            _atisSayaci = 0;
            _igneSayaci = 0;
            _noktaHedefId = 0;
            _noktaSayisi = 0;
        }

        // ---- Hat hedefleme ----

        /// <summary>
        /// Menzildeki en çok düşmanı aynı doğrultuda yakalayan yön; vurulacaklar yakından uzağa sıralanır.
        /// Öncelik: dokunulan düşman, sonra sayı, sonra tehlike, sonra ilk hedefin yakınlığı.
        /// </summary>
        private bool HatHedefi(SimVektor2 kaynak, float menzil, int enCok, out SimVektor2 yon, List<DusmanVarligi> vurulacaklar, bool fenerli = false)
        {
            yon = SimVektor2.Ileri;
            vurulacaklar.Clear();
            DusmanVarligi oncelik = OncelikliDusman;
            if (oncelik != null && (oncelik.Gomulu || fenerli && !Aydinlik(oncelik) || SimVektor2.Mesafe(oncelik.Konum, kaynak) > menzil)) oncelik = null;

            bool enOncelikli = false;
            int enSayi = 0, enTehlike = -1;
            float enYakin = float.MaxValue, enSapma = float.MaxValue;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || fenerli && !Aydinlik(d)) continue;
                SimVektor2 ara = d.Konum - kaynak;
                float uzaklik = ara.Uzunluk;
                if (uzaklik > menzil) continue;
                SimVektor2 merkez = uzaklik > 1e-4f ? ara / uzaklik : OyuncuYon;
                double kenar = Math.Asin(Math.Min(1.0, (d.Yaricap + OkYariGenislik) * 0.95 / Math.Max(1e-3f, uzaklik)));
                // Düşmanın ortası ve iki kenarı: arkadakini de alan açı kenara dayalı olabilir.
                for (int k = -2; k <= 2; k++)
                {
                    SimVektor2 aday = k == 0 ? merkez : Dondur(merkez, kenar * k * 0.5);
                    float sapma = HatUzerindekiler(kaynak, aday, menzil, enCok, _hattakiler, fenerli);
                    int sayi = _hattakiler.Count;
                    if (sayi == 0) continue;
                    bool oncelikli = oncelik != null && _hattakiler.Contains(oncelik);
                    int tehlike = 0;
                    for (int t = 0; t < sayi; t++) tehlike = Math.Max(tehlike, TehlikeDuzeyi(_hattakiler[t]));
                    float yakin = SimVektor2.Mesafe(kaynak, _hattakiler[0].Konum);

                    int fark = oncelikli.CompareTo(enOncelikli);
                    if (fark == 0) fark = sayi.CompareTo(enSayi);
                    if (fark == 0) fark = tehlike.CompareTo(enTehlike);
                    if (fark == 0 && Math.Abs(yakin - enYakin) > 0.05f) fark = enYakin.CompareTo(yakin);
                    if (fark == 0 && sapma < enSapma - 0.01f) fark = 1;
                    if (fark <= 0) continue;

                    enOncelikli = oncelikli;
                    enSayi = sayi;
                    enTehlike = tehlike;
                    enYakin = yakin;
                    enSapma = sapma;
                    yon = aday;
                    vurulacaklar.Clear();
                    vurulacaklar.AddRange(_hattakiler);
                }
            }
            return vurulacaklar.Count > 0;
        }

        /// <summary>Doğrultudaki düşmanlar yakından uzağa, en çok enCok tane. Dönüş: toplam yanal sapma.</summary>
        private float HatUzerindekiler(SimVektor2 kaynak, SimVektor2 yon, float menzil, int enCok, List<DusmanVarligi> sonuc, bool fenerli = false)
        {
            sonuc.Clear();
            _hatMesafeleri.Clear();
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || fenerli && !Aydinlik(d)) continue;
                SimVektor2 ara = d.Konum - kaynak;
                float boyunca = SimVektor2.Nokta(ara, yon);
                if (boyunca < 0f || boyunca > menzil + d.Yaricap) continue;
                float yanal = Math.Abs(ara.X * yon.Y - ara.Y * yon.X);
                if (yanal > d.Yaricap + OkYariGenislik) continue;

                int sira = 0;
                while (sira < sonuc.Count && _hatMesafeleri[sira] <= boyunca) sira++;
                sonuc.Insert(sira, d);
                _hatMesafeleri.Insert(sira, boyunca);
            }
            if (sonuc.Count > enCok) sonuc.RemoveRange(enCok, sonuc.Count - enCok);

            float sapma = 0f;
            for (int i = 0; i < sonuc.Count; i++)
            {
                SimVektor2 ara = sonuc[i].Konum - kaynak;
                sapma += Math.Abs(ara.X * yon.Y - ara.Y * yon.X);
            }
            return sapma;
        }

        // Ok, delme sınırına ulaşırsa son hedefte durur; aksi halde menzil sonuna uçar.
        private static SimVektor2 OkUcu(SimVektor2 kaynak, SimVektor2 yon, float menzil, List<DusmanVarligi> vurulan, int enCok) =>
            kaynak + yon * (vurulan.Count >= enCok ? SimVektor2.Nokta(vurulan[vurulan.Count - 1].Konum - kaynak, yon) : menzil);

        private bool SiradakiAtisArkMi() => DeliciArkAktif && (_atisSayaci + 1) % ArkHerKac == 0;

        // ---- Menzilli ana atışlar ----

        private bool TohumAtisi(float menzil, List<DalgaOlayi> olaylar)
        {
            bool ark = SiradakiAtisArkMi();
            int enCok = 1 + TohumDelme + (ark ? ArkEkDelme : 0);
            if (!HatHedefi(OyuncuKonum, menzil, enCok, out SimVektor2 yon, _enIyiHat, true)) return false;

            _atisSayaci++;
            _atesSoguma = TohumPeriyodu / SaldiriTemposu;
            SimVektor2 uc = OkUcu(OyuncuKonum, yon, menzil, _enIyiHat, enCok);
            NisanAl(uc);
            AnaDonguBaslat();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.TohumOkuAtildi, _enIyiHat[0].Id, OyuncuKonum, uc, _enIyiHat.Count, ark));
            for (int i = 0; i < _enIyiHat.Count; i++) AnaIsabet(_enIyiHat[i], TohumHasari, OyuncuKonum, ark, olaylar);
            IgneDongusu(olaylar);
            return true;
        }

        private bool IgneTufegiAtisi(float menzil, List<DalgaOlayi> olaylar)
        {
            DusmanVarligi hedef = IgneHedefi(menzil);
            if (hedef == null)
            {
                if (!KoseHedefi(menzil)) return false;
                _atesSoguma = IgnePeriyodu / SaldiriTemposu;
                NisanAl(Harita.Kose);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AtesEdildi, 0, OyuncuKonum, Harita.Kose, IgneHasari));
                KoseyiAc(olaylar);
                return true;
            }

            // Delici Ark ve pasifin ağır oku tek hedefe değil, en kalabalık doğrultuya döner. İkisi denk gelirse delme toplanır.
            bool agir = SinifPasifi && (_atisSayaci + 1) % Sabitler.AgirOkHerKac == 0;
            bool ark = SiradakiAtisArkMi();
            int enCok = 1 + (ark ? ArkEkDelme : 0) + (agir ? Sabitler.AgirOkDelme : 0);
            SimVektor2 hatYonu = SimVektor2.Ileri;
            bool delici = (ark || agir) && HatHedefi(OyuncuKonum, menzil, enCok, out hatYonu, _enIyiHat, true);
            ark &= delici;
            agir &= delici;
            SimVektor2 uc = hedef.Konum;
            if (delici)
            {
                hedef = _enIyiHat[0];
                SimVektor2 yon = agir ? hatYonu : (_enIyiHat[_enIyiHat.Count - 1].Konum - OyuncuKonum).Normalize();
                uc = OkUcu(OyuncuKonum, yon, menzil, _enIyiHat, enCok);
            }
            int hasar = agir ? AgirOkHasari : IgneHasari;

            _atisSayaci++;
            _atesSoguma = IgnePeriyodu / SaldiriTemposu;
            // Bağımsız nişanda gövde, okun gerçekten uçtuğu hatta döner; hat ilk hedefin ortasından geçmeyebilir.
            SimVektor2 nisan = BagimsizNisan ? uc : hedef.Konum;
            NisanAl(nisan);
            AnaDonguBaslat();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AtesEdildi, hedef.Id, OyuncuKonum, nisan, hasar, agir));
            if (delici)
            {
                if (ark) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DeliciArkAtisi, hedef.Id, OyuncuKonum, uc, _enIyiHat.Count, true));
                if (agir) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AgirOkAtildi, hedef.Id, OyuncuKonum, uc, _enIyiHat.Count, true));
                for (int i = 0; i < _enIyiHat.Count; i++) AnaIsabet(_enIyiHat[i], hasar, OyuncuKonum, true, olaylar);
            }
            else
            {
                AnaIsabet(hedef, IgneHasari, OyuncuKonum, false, olaylar);
            }
            HattakiKasalariAtesle(OyuncuKonum, uc, olaylar);
            IgneDongusu(olaylar);
            return true;
        }

        // ---- N2 İğne ve üzerine binen kartlar ----

        /// <summary>Her ana vuruş döngüsünde bir kez: en yakına ek ok, sonra Çifte Uç ve Sekme.</summary>
        private void IgneDongusu(List<DalgaOlayi> olaylar)
        {
            if (!CifteIgneAktif) return;
            float menzil = SilahMenzili;
            DusmanVarligi hedef = EkOkHedefi(menzil);
            if (hedef == null) return;
            _igneSayaci++;

            int hasar = IgneOkHasari;
            bool nokta = false;
            if (KartSecildiMi("N5"))
            {
                _noktaSayisi = hedef.Id == _noktaHedefId ? _noktaSayisi + 1 : 1;
                _noktaHedefId = hedef.Id;
                if (_noktaSayisi >= NoktaHerKac)
                {
                    nokta = true;
                    hasar += NoktaEkHasar;
                    _noktaSayisi = 0;
                }
            }

            SimVektor2 hedefYeri = hedef.Konum;
            // Çekiç, asa ve eldivende Delici Ark ek oktan sayılır: hat boyunca giden atışları yoktur.
            if (!MenzilliSilah && DeliciArkAktif && _igneSayaci % ArkHerKac == 0)
            {
                SimVektor2 yon = (hedefYeri - OyuncuKonum).Normalize();
                HatUzerindekiler(OyuncuKonum, yon, menzil, int.MaxValue, _enIyiHat, true);
                _enIyiHat.Remove(hedef);
                int ek = Math.Min(ArkEkDelme, _enIyiHat.Count);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DeliciArkAtisi, hedef.Id, OyuncuKonum, OyuncuKonum + yon * menzil, 1 + ek, true));
                DusmanaHasarVer(hedef, hasar, OyuncuKonum, true, olaylar);
                for (int i = 0; i < ek; i++) DusmanaHasarVer(_enIyiHat[i], IgneOkHasari, OyuncuKonum, true, olaylar);
            }
            else
            {
                EkOk(hedef, OyuncuKonum, hasar, nokta, olaylar);
            }

            if (KartSecildiMi("N4") && _igneSayaci % CifteUcHerKac == 0)
            {
                DusmanVarligi ikinci = EnYakin(OyuncuKonum, menzil, hedef, true) ?? (hedef.Hayatta ? hedef : null);
                if (ikinci != null) EkOk(ikinci, OyuncuKonum, OranliHasar(IgneOkHasari, CifteUcGucu), false, olaylar);
            }

            if (KartSecildiMi("N3"))
            {
                DusmanVarligi sekme = EnYakin(hedefYeri, SekmeMenzili, hedef);
                if (sekme != null) EkOk(sekme, hedefYeri, OranliHasar(IgneOkHasari, SekmeGucu), false, olaylar);
            }
        }

        // Ek ok ana atışla aynı yöne çıkar: hat üstündeki ilk böceğe, yoksa atış yönüne en yakın açıdakine. Yakın dövüşte en yakına.
        private DusmanVarligi EkOkHedefi(float menzil)
        {
            if (!BagimsizNisan || Silah != SilahTuru.IgneTufegi && Silah != SilahTuru.TohumAsasi) return HedefSec(menzil);
            DusmanVarligi en = null;
            float enPuan = float.MaxValue;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !Aydinlik(d)) continue;
                SimVektor2 ara = d.Konum - OyuncuKonum;
                float uzaklik = ara.Uzunluk;
                if (uzaklik > menzil) continue;
                float boyunca = SimVektor2.Nokta(ara, FenerYon), yanal = Math.Abs(ara.X * FenerYon.Y - ara.Y * FenerYon.X);
                // Önce hattakiler (yakından uzağa), sonra açıya göre ötekiler.
                float puan = boyunca > 0f && yanal <= d.Yaricap ? boyunca : 100f - 50f * boyunca / Math.Max(1e-3f, uzaklik);
                if (puan < enPuan) { enPuan = puan; en = d; }
            }
            return en;
        }

        private void EkOk(DusmanVarligi d, SimVektor2 kaynak, int hasar, bool kritik, List<DalgaOlayi> olaylar)
        {
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.EkIgneAtildi, d.Id, kaynak, d.Konum, hasar, kritik));
            DusmanaHasarVer(d, hasar, kaynak, kritik, olaylar);
        }

        private DusmanVarligi EnYakin(SimVektor2 nokta, float menzil, DusmanVarligi haric, bool fenerli = false)
        {
            DusmanVarligi secilen = null;
            float enKisa = menzil;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d == haric || (fenerli ? !Aydinlik(d) : d.Algi == DusmanAlgisi.Uyku)) continue;
                float m = SimVektor2.Mesafe(nokta, d.Konum);
                if (m <= enKisa) { enKisa = m; secilen = d; }
            }
            return secilen;
        }
    }
}
