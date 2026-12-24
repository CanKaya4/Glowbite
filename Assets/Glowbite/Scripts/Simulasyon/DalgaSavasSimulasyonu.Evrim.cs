using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Yay Bıçağı, altı ana evrim ve karma imza (İkiz Darbe): Docs/10_Kartlar_A.md, 12_Evrim.md, 14_Birlesimler.md.
    // Sayılar kurallar.json "blade" ve "evolution" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const int YayHasari = 30;
        public const float YayPeriyodu = 1.25f;
        public const float YayHizliPeriyot = 1.0f;
        public const float YayTemelMenzil = 2.4f;
        public const float YayUzunSapEki = 0.7f;
        public const float YayTemelAci = 120f;
        public const float YayUzunSapAci = 150f;
        public const float YayUcBandi = 0.8f;
        public const float YayUcCarpani = 1.35f;
        public const int HilalHerKacYay = 3;
        public const int IkizDarbeHerKacYay = 2;
        public const float IkizDarbeGecikmeSn = 0.250f;
        public const float IkizDarbeGucCarpani = 0.55f;
        public const int SuruBagiHerKacSaldiri = 4;
        public const float YavruGucCarpani = 0.60f;

        public float YayMenzili => YayTemelMenzil + (KartSecildiMi("M2") ? YayUzunSapEki : 0f);
        public float YayAcisi => KartSecildiMi("M2") ? YayUzunSapAci : YayTemelAci;
        /// <summary>Bu koşuda atılan Yay Bıçağı sayısı.</summary>
        public int YaySayaci => _yaySayaci;

        /// <summary>İlk 3 karta ulaşan dal; koşuda tek ana evrim vardır.</summary>
        public string AnaDal => AnaDalBul(_secimSirasi);
        /// <summary>İlk açılan birleşim ("MP") veya saf son biçim ("MM"); koşuda tek imza vardır.</summary>
        public string Imza => ImzaBul(_secimSirasi);
        public bool HilalAktif => AnaDal == "M";
        public bool SuruBagiAktif => AnaDal == "P";
        public bool DeliciArkAktif => AnaDal == "N";
        public bool RayUstasiAktif => AnaDal == "E";
        public bool KiragiAktif => AnaDal == "Z";
        public bool CanKabuguAktif => AnaDal == "K";
        public bool FenerCemberiAktif => AnaDal == "F";
        public bool AtesCemberiAktif => AnaDal == "A";

        /// <summary>Dalın ana evrimi (dallar.json "evo").</summary>
        public static string EvrimAdi(string dal)
        {
            switch (dal)
            {
                case "M": return "Hilal";
                case "N": return "Delici Ark";
                case "P": return "Sürü Bağı";
                case "E": return "Ray Ustası";
                case "Z": return "Kırağı";
                case "K": return "Çan Kabuğu";
                case "F": return "Fener Çemberi";
                case "A": return "Ateş Çemberi";
                default: return null;
            }
        }

        private int _yaySayaci;
        private float _yaySoguma;

        private bool _yankiBekliyor;
        private float _yankiKalan;
        private SimVektor2 _yankiMerkez;
        private SimVektor2 _yankiYon;
        private float _yankiMenzil;
        private float _yankiAci;
        private bool _yankiAgirlik;

        private void EvrimSifirla()
        {
            IkizDarbeAktif = false;
            _yaySayaci = 0;
            _yaySoguma = 0.8f;
            _yankiBekliyor = false;
            _yankiKalan = 0f;
        }

        /// <summary>Kanıt ve deneme anahtarı: İkiz Darbe için gereken Pırpır ve Yay Bıçağı da açılır.</summary>
        public void IkizDarbeAyarla(bool aktif)
        {
            IkizDarbeAktif = aktif;
            if (!aktif) return;
            PirpirAktif = true;
            YayBicagiAktif = true;
        }

        /// <summary>Bu kart seçilirse ilk kez açılacak ana evrimin adı; açmıyorsa null. Koşuda tek ana evrim vardır.</summary>
        public string AcilacakEvrim(string kartId) =>
            AnaDal == null && YasalMi(kartId) ? EvrimAdi(AnaDalBul(Deneme(kartId))) : null;

        public bool HilalAcar(string kartId) => AcilacakEvrim(kartId) == "Hilal";
        public bool SuruBagiAcar(string kartId) => AcilacakEvrim(kartId) == "Sürü Bağı";

        /// <summary>Birleşim kodunun kullanıcıya gösterilen adı.</summary>
        public static string BirlesimAdi(string imza)
        {
            switch (imza)
            {
                case "MP": return "İkiz Darbe";
                case "EZ": return "Şimşek Kulesi";
                case "FA": return "Kor Halkası";
                default: return null;
            }
        }

        /// <summary>Bu kart seçilirse ilk kez açılacak birleşimin adı; açmıyorsa null.</summary>
        public string AcilacakBirlesim(string kartId) =>
            Imza == null && YasalMi(kartId) ? BirlesimAdi(ImzaBul(Deneme(kartId))) : null;

        /// <summary>Bu kart seçilirse İkiz Darbe (MP) ilk kez açılır mı?</summary>
        public bool IkizDarbeAcar(string kartId) => !IkizDarbeAktif && AcilacakBirlesim(kartId) == "İkiz Darbe";
        /// <summary>Bu kart seçilirse Şimşek Kulesi (EZ) ilk kez açılır mı?</summary>
        public bool SimsekKulesiAcar(string kartId) => !SimsekKulesiAktif && AcilacakBirlesim(kartId) == "Şimşek Kulesi";
        /// <summary>Bu kart seçilirse Kor Halkası (FA) ilk kez açılır mı?</summary>
        public bool KorHalkasiAcar(string kartId) => !KorHalkasiAktif && AcilacakBirlesim(kartId) == "Kor Halkası";

        /// <summary>Kartın üstündeki "1 kart kaldı" ipucu; hiçbir evrim açmıyorsa null.</summary>
        public string EvrimIpucu(string kartId)
        {
            string ana = AcilacakEvrim(kartId);
            string birlesim = AcilacakBirlesim(kartId);
            if (ana != null) return birlesim != null ? ana + " + " + birlesim + " açılır" : ana + " açılır";
            return birlesim != null ? birlesim + " açılır" : null;
        }

        private List<string> Deneme(string kartId) => new List<string>(_secimSirasi) { kartId };

        public static string AnaDalBul(IReadOnlyList<string> sira)
        {
            var adet = new Dictionary<char, int>();
            for (int i = 0; i < sira.Count; i++)
            {
                char dal = sira[i][0];
                adet.TryGetValue(dal, out int n);
                adet[dal] = ++n;
                if (n == 3) return dal.ToString();
            }
            return null;
        }

        /// <summary>Ana dal 3 + başka dal 2: birleşim. Birleşim açılmadan ana dal 5 olursa saf biçim.</summary>
        public static string ImzaBul(IReadOnlyList<string> sira)
        {
            var adet = new Dictionary<char, int>();
            var ikiyeUlasan = new List<char>(4);
            char ana = '\0';

            for (int i = 0; i < sira.Count; i++)
            {
                char dal = sira[i][0];
                adet.TryGetValue(dal, out int n);
                adet[dal] = ++n;
                if (n == 2) ikiyeUlasan.Add(dal);
                if (n == 3 && ana == '\0') ana = dal;
                if (ana == '\0') continue;

                for (int j = 0; j < ikiyeUlasan.Count; j++)
                {
                    char yan = ikiyeUlasan[j];
                    if (yan == ana) continue;
                    bool mp = (ana == 'M' && yan == 'P') || (ana == 'P' && yan == 'M');
                    if (mp) return "MP";
                    bool ez = (ana == 'E' && yan == 'Z') || (ana == 'Z' && yan == 'E');
                    if (ez) return "EZ";
                    bool fa = (ana == 'F' && yan == 'A') || (ana == 'A' && yan == 'F');
                    if (fa) return "FA";
                    return ana.ToString() + yan;
                }
                if (adet[ana] >= 5) return new string(ana, 2);
            }
            return null;
        }

        private void YayBicagiIlerlet(int canliSayisi, List<DalgaOlayi> olaylar)
        {
            if (!YayBicagiAktif || canliSayisi <= 0 || _yaySoguma > 0f) return;
            float menzil = YayMenzili;
            if (!KalabalikYonu(menzil, YayAcisi, 0f, out SimVektor2 yon, out _)) return;

            _yaySoguma = KartSecildiMi("M5") ? YayHizliPeriyot : YayPeriyodu;
            _yaySayaci++;
            bool tamTur = HilalAktif && _yaySayaci % HilalHerKacYay == 0;
            float aci = tamTur ? 360f : YayAcisi;
            bool geriSavur = KartSecildiMi("M4") && _yaySayaci % 2 == 0;
            bool agirlik = KartSecildiMi("M3");
            float esik = YayEsigi(aci);
            SimVektor2 merkez = OyuncuKonum;

            // Hilal'in tam turu feneri aşar: evrimin kazancı arkayı da biçmesidir; kilitlenme yine aydınlık hedefle başlar.
            YaydakiKasalariAtesle(menzil, yon, esik, !tamTur, olaylar);
            int isabet = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !YayIcinde(d.Konum, merkez, yon, menzil, esik) || !tamTur && !Aydinlik(d)) continue;
                isabet++;

                float mesafe = SimVektor2.Mesafe(merkez, d.Konum);
                int hasar = YayDarbesi(mesafe, menzil, agirlik);
                bool kucuk = !ElitMi(d.Tur);
                if (geriSavur && !kucuk) hasar += 8;
                DusmanaHasarVer(d, hasar, merkez, true, olaylar, Sabitler.CekicItme);
                if (geriSavur && kucuk && d.Hayatta && mesafe > 1e-4f)
                {
                    SimVektor2 itme = (d.Konum - merkez) / mesafe;
                    SimVektor2 yeni = SimVektor2.Kisitla(d.Konum + itme * 0.8f,
                        -ArenaYariGenislik + d.Yaricap, ArenaYariGenislik - d.Yaricap,
                        -ArenaYariDerinlik + d.Yaricap, ArenaYariDerinlik - d.Yaricap);
                    d.Konum = YereOturt(d, yeni);
                }
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YayBicagiSavruldu, (int)aci, merkez, merkez + yon * menzil, isabet, tamTur));

            // Yankı yalnız Yay Bıçağı'ndan doğar; çekiç ve yankının kendisi yenisini kurmaz.
            if (IkizDarbeAktif && PirpirAktif && isabet > 0 && _yaySayaci % IkizDarbeHerKacYay == 0)
            {
                _yankiBekliyor = true;
                _yankiKalan = IkizDarbeGecikmeSn;
                _yankiMerkez = merkez;
                _yankiYon = yon;
                _yankiMenzil = menzil;
                _yankiAci = aci;
                _yankiAgirlik = agirlik;
            }
        }

        // Pırpır aynı yayı öte taraftan yineler: alan aynı, hasar yönü yayın ucundan (Kabuk zırhı arkada kalır).
        private void YankiIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!_yankiBekliyor) return;
            _yankiKalan -= dt;
            if (_yankiKalan > 0.0001f) return;
            _yankiBekliyor = false;

            SimVektor2 karsi = _yankiMerkez + _yankiYon * _yankiMenzil;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.IkizDarbeYankisi, (int)_yankiAci, karsi, _yankiMerkez,
                YankiHasari(YayHasari)));

            float esik = YayEsigi(_yankiAci);
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || !YayIcinde(d.Konum, _yankiMerkez, _yankiYon, _yankiMenzil, esik)) continue;
                float mesafe = SimVektor2.Mesafe(_yankiMerkez, d.Konum);
                int hasar = YankiHasari(YayDarbesi(mesafe, _yankiMenzil, _yankiAgirlik));
                DusmanaHasarVer(d, hasar, karsi, false, olaylar, 0f);
            }
        }

        // Sürü Bağı: yavru her 4. Pırpır saldırısında ikinci bir hedefe vurur; tek düşman varsa çıkmaz.
        private void YavruVur(DusmanVarligi ilk, DusmanVarligi kanatHedefi, int petHasari, List<DalgaOlayi> olaylar)
        {
            if (!SuruBagiAktif || _petSaldiriSayaci % SuruBagiHerKacSaldiri != 0) return;
            // Keskin Kanat aynı saldırıda vurduysa yavru varsa başka birini seçer.
            DusmanVarligi hedef = null;
            float enKisa = float.MaxValue;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d == ilk || d == kanatHedefi) continue;
                float mesafe = SimVektor2.Mesafe(OyuncuKonum, d.Konum);
                if (mesafe <= PetMenzil && mesafe < enKisa) { enKisa = mesafe; hedef = d; }
            }
            if (hedef == null && kanatHedefi != null && kanatHedefi.Hayatta) hedef = kanatHedefi;
            if (hedef == null) return;

            int hasar = OranliHasar(petHasari, YavruGucCarpani);
            SimVektor2 kaynak = PetVurusKaynagi(hedef);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YavruAtesEdildi, hedef.Id, PetKonum, hedef.Konum, hasar));
            DusmanaHasarVer(hedef, hasar, kaynak, false, olaylar);
        }

        // Tamsayı hesabı: 16,5 gibi sınır değerleri Mono, .NET ve cihazda aynı yuvarlanır (yukarı).
        private static int OranliHasar(int hasar, float oran) => (hasar * (int)Math.Round(oran * 100f) + 50) / 100;

        private static int YankiHasari(int hasar) => OranliHasar(hasar, IkizDarbeGucCarpani);

        private static int YayDarbesi(float mesafe, float menzil, bool agirlik) =>
            agirlik && mesafe >= menzil - YayUcBandi ? (int)Math.Round(YayHasari * YayUcCarpani) : YayHasari;

        // Tam turda eşik -1'in altında: yuvarlama hatası kimseyi dışarıda bırakmaz.
        private static float YayEsigi(float aciDerece) =>
            aciDerece >= 360f ? -2f : (float)Math.Cos(aciDerece * 0.5f * Math.PI / 180.0);

        private static bool YayIcinde(SimVektor2 p, SimVektor2 merkez, SimVektor2 yon, float menzil, float esik)
        {
            SimVektor2 ara = p - merkez;
            float uzaklik = ara.Uzunluk;
            return uzaklik <= menzil && (uzaklik <= 1e-4f || SimVektor2.Nokta(ara / uzaklik, yon) >= esik);
        }
    }
}
