using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Bir jeneratörün süren durumu. Tek jeneratörlü haritalarda listede tek kayıt vardır.</summary>
    public sealed class JeneratorDurumu
    {
        public int Id;
        public SimVektor2 Konum;
        public float Sarj;
        public bool Uyandi;
        /// <summary>Kuşatma bitti; seferde ışığı ve hattı koşu boyunca yanar.</summary>
        public bool Tamamlandi;
        public JeneratorOdulu Odul;
        public SimVektor2[] Hat = Array.Empty<SimVektor2>();
    }

    // Jeneratör listesi ve yürünen sefer: uyuyan sürüler, gezgin gruplar, ışık ağı, güvenli bölge ve kayıt.
    // Sefer yalnız SektorHaritasi.Jeneratorler dolu haritada vardır; ötekilerde listedeki tek jeneratör eski
    // alanların yerini tutar ve hiçbir sayı değişmez. Veri: kurallar.json "expedition" (test kilitler).
    //
    // Aşamalar DalgaNo'dadır: tek sayılar yol, çift sayılar kuşatma, son sayı Tokmak.
    public sealed partial class DalgaSavasSimulasyonu
    {
        public List<JeneratorDurumu> Jeneratorler { get; } = new List<JeneratorDurumu>(2);
        /// <summary>Sıradaki jeneratör; hepsi yandıysa sonuncusu.</summary>
        public int AktifJeneratorSirasi { get; private set; }
        public JeneratorDurumu AktifJenerator => Jeneratorler[AktifJeneratorSirasi];

        public SimVektor2 JeneratorKonum => AktifJenerator.Konum;
        public float JeneratorSarj { get => AktifJenerator.Sarj; private set => AktifJenerator.Sarj = value; }
        public bool JeneratorUyandi { get => AktifJenerator.Uyandi; private set => AktifJenerator.Uyandi = value; }
        public bool JeneratorTamamlandi { get => AktifJenerator.Tamamlandi; private set => AktifJenerator.Tamamlandi = value; }

        public bool SeferVar => Harita != null && Harita.SeferVar;
        /// <summary>Oyuncu yürüyor: jeneratör henüz uyanmadı ve son karşılaşma başlamadı.</summary>
        public bool SeferYolda => SeferVar && DalgaNo % 2 == 1 && DalgaNo < ToplamDalga;
        /// <summary>Kalıcı ilerlemede sayılan dalga: seferin beş aşaması on dalgalık koşuya denktir, saksı eşikleri aynı kalır.</summary>
        public int IlerlemeDalgasi => SeferVar ? DalgaNo * 2 : DalgaNo;
        public int IlerlemeToplami => SeferVar ? ToplamDalga * 2 : ToplamDalga;
        public bool SeferFinalde => SeferVar && DalgaNo >= ToplamDalga;

        /// <summary>Yanan jeneratör sayısı kadar yükselir; doğan böceğin canını ve gezginlerin sıklığını artırır.</summary>
        public int GeceTehdidi { get; private set; }
        /// <summary>Jeneratörlerin koşu sonunda ödenen ek Poleni.</summary>
        public int JeneratorEkPoleni { get; private set; }
        /// <summary>Oyuncu yanan jeneratörün veya hattın ışığında: gezgin gelmez, can yavaşça dolar.</summary>
        public bool Guvende { get; private set; }
        /// <summary>Oyuncu yanan jeneratörün halkasında: böcekler halkanın dışında bekler, hamle başlatmaz.</summary>
        private bool _halkada;

        private readonly List<bool> _suruCikti = new List<bool>(16);
        private float _gezginKalan, _temizlikKalan, _hasarsiz, _iyilesme, _hedefeEnYakin;
        private int _gezginSirasi, _gezginSayisi, _gezginEvre;
        private float _altinEsik1, _altinEsik2;

        private void JeneratorleriKur()
        {
            Jeneratorler.Clear();
            AktifJeneratorSirasi = 0;
            GeceTehdidi = 0;
            JeneratorEkPoleni = 0;
            Guvende = _halkada = false;
            _suruCikti.Clear();
            _gezginSirasi = _gezginSayisi = 0;
            _temizlikKalan = _hasarsiz = _iyilesme = 0f;
            if (SeferVar)
            {
                for (int i = 0; i < Harita.Jeneratorler.Length; i++)
                {
                    JeneratorTanimi t = Harita.Jeneratorler[i];
                    Jeneratorler.Add(new JeneratorDurumu { Id = i + 1, Konum = t.Konum, Odul = t.Odul, Hat = t.Hat });
                }
                for (int i = 0; i < Harita.Suruler.Length; i++) _suruCikti.Add(false);
                YolaCik();
                return;
            }
            Jeneratorler.Add(new JeneratorDurumu
            {
                Id = 1,
                Konum = Harita != null && Harita.JeneratorGovdesiEngel ? Harita.Jenerator
                    : EngellerdenCikar(Harita != null ? Harita.Jenerator : new SimVektor2(Sabitler.JeneratorX, Sabitler.JeneratorY), 0.5f)
            });
        }

        private void YolaCik()
        {
            _gezginKalan = Sabitler.GezginIlk;
            _gezginSirasi = _gezginSayisi = 0;
            _kusatmaBekleme = 0f;
            _hedefeEnYakin = float.MaxValue;
            AvciSayaci = 0f;
        }

        // ---- Yol ----

        private void SeferIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!SeferVar) return;
            GuvenliBolgeIlerlet(dt, olaylar);
            SurulerIlerlet();
            IntikamIlerlet(olaylar);
            GeceAvcisiIlerlet(dt, olaylar);
            GezginIlerlet(dt);
            IziKaybedenler(dt);
            _temizlikKalan -= dt;
            if (_temizlikKalan > 0f) return;
            // Sefer uzundur: ölüler ve toplanan küreler dalga sonunu beklemeden listeden düşer.
            _temizlikKalan = Sabitler.SeferTemizlik;
            for (int i = Dusmanlar.Count - 1; i >= 0; i--) if (!Dusmanlar[i].Hayatta) Dusmanlar.RemoveAt(i);
            for (int i = Kristaller.Count - 1; i >= 0; i--) if (Kristaller[i].Toplandi) Kristaller.RemoveAt(i);
            if (KirilganSuru) UzakSuruleriKaldir(olaylar);
        }

        // Sürü, kadrajın dışındayken yerinde uyur bulunur; bir kez çıkar.
        private void SurulerIlerlet()
        {
            for (int i = 0; i < _suruCikti.Count; i++)
            {
                if (_suruCikti[i]) continue;
                SuruTanimi s = Harita.Suruler[i];
                if (SimVektor2.Mesafe(s.Konum, OyuncuKonum) > Sabitler.SuruCikisMenzili) continue;
                _suruCikti[i] = true;
                int sira = 0;
                for (int k = 0; k + 1 < s.Uyeler.Length; k += 2)
                {
                    var tur = (DusmanTuru)(int)s.Uyeler[k];
                    for (int n = 0; n < (int)s.Uyeler[k + 1]; n++, sira++)
                    {
                        // Ortadan dışa açılan sarmal: gövdeler iç içe doğmaz, tek ışıkta hepsi görünür.
                        double a = sira * 2.4;
                        float r = sira == 0 ? 0f : 0.55f + 0.42f * (float)Math.Sqrt(sira);
                        TekDogur(tur, EngellerdenCikar(s.Konum + new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * r, TurYaricapi(tur) + 0.15f));
                        Uyut(Dusmanlar[Dusmanlar.Count - 1]);
                        Dusmanlar[Dusmanlar.Count - 1].SuruNo = i + 1;
                    }
                }
            }
        }

        // Dokunulmadan geride bırakılan sürü sahadan kalkar ve oyuncu dönerse aynı yerde bulunur: kalabalık haritada
        // saha sayısı sınırlı kalır. Uyanmış, eksilmiş veya yaralanmış sürü kalkmaz.
        private void UzakSuruleriKaldir(List<DalgaOlayi> olaylar)
        {
            for (int s = 0; s < _suruCikti.Count; s++)
            {
                SuruTanimi t = Harita.Suruler[s];
                if (!_suruCikti[s] || SimVektor2.Mesafe(t.Konum, OyuncuKonum) <= Sabitler.SuruCikisMenzili + SuruKalkmaPayi) continue;
                int tam = 0, uyuyan = 0;
                for (int k = 1; k < t.Uyeler.Length; k += 2) tam += (int)t.Uyeler[k];
                for (int i = 0; i < Dusmanlar.Count; i++)
                    if (Dusmanlar[i].SuruNo == s + 1 && Dusmanlar[i].Hayatta && Dusmanlar[i].Algi == DusmanAlgisi.Uyku && Dusmanlar[i].Can == Dusmanlar[i].MaxCan) uyuyan++;
                if (uyuyan < tam) continue;
                _suruCikti[s] = false;
                for (int i = Dusmanlar.Count - 1; i >= 0; i--)
                {
                    if (Dusmanlar[i].SuruNo != s + 1) continue;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanCekildi, Dusmanlar[i].Id, OyuncuKonum, Dusmanlar[i].Konum, 0));
                    Dusmanlar.RemoveAt(i);
                }
            }
        }

        private const float SuruKalkmaPayi = 2f;

        // Yol boş kalmaz ama bitmez de değildir: her yolun gezgin sayısı sınırlıdır.
        private void GezginIlerlet(float dt)
        {
            if (!SeferYolda || Guvende || Harita.Gezginler.Length == 0) return;
            _gezginKalan -= dt;
            if (_gezginKalan > 0f || BekleyenDusmanSayisi > 0) return;
            if (_gezginSayisi >= Sabitler.GezginEnCok || CanliDusmanSayisi() - UyuyanSayisi >= SuruEsigi) return;
            int evre = Math.Min(Harita.EvreSinirlari.Length > 0 ? (int)KarsilasmaEvresi : GeceTehdidi, Harita.Gezginler.Length - 1);
            if (evre != _gezginEvre) { _gezginEvre = evre; _gezginSirasi = 0; }
            float[] plan = Harita.Gezginler[evre];
            int k = _gezginSirasi++ % (plan.Length / 2) * 2;
            _gezginSayisi++;
            GrupEkle((DusmanTuru)(int)plan[k], (int)plan[k + 1], _dogusSaat);
            _gezginKalan = Math.Max(Sabitler.GezginEnAz, Sabitler.GezginAraligi - Sabitler.GezginTehditAzalisi * GeceTehdidi);
        }

        // Çok geride kalan böcek oyuncunun izini kaybeder ve olduğu yerde uyur. Tokmak bırakmaz.
        private void IziKaybedenler(float dt)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!DalgayaSayilir(d) || d.Algi == DusmanAlgisi.Uyku || d.Tur == DusmanTuru.Tokmak) continue;
                if (SimVektor2.Mesafe(d.Konum, OyuncuKonum) < Sabitler.IzKaybiMesafe) { d.IzKaybi = 0f; continue; }
                d.IzKaybi += dt;
                if (d.IzKaybi < Sabitler.IzKaybiSuresi || d.SaldiriHazirliyor || d.Hucumda || d.Gomulu && d.Tur != DusmanTuru.Dikenli) continue;
                d.IzKaybi = 0f;
                if (d.Intikam) IntikamBeklet(d, d.Konum);
                else
                {
                    d.Konum = YereOturt(d, d.Konum);
                    Uyut(d);
                }
            }
        }

        // ---- Işık ağı ve güvenli bölge ----

        /// <summary>Yanan jeneratörün halkası veya yanan bakır hattın kıyısı. Kuşatmada ve son karşılaşmada ışık koruma vermez.</summary>
        public bool GuvenliBolgede(SimVektor2 p)
        {
            if (!SeferYolda) return false;
            for (int i = 0; i < Jeneratorler.Count; i++)
            {
                JeneratorDurumu j = Jeneratorler[i];
                if (!j.Tamamlandi) continue;
                if (SimVektor2.Mesafe(p, j.Konum) <= Sabitler.GuvenliYaricap || SektorHaritasi.HatUzakligi(j.Hat, p, out _) <= Sabitler.GuvenliHatYari) return true;
            }
            return false;
        }

        private void GuvenliBolgeIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            bool once = Guvende;
            Guvende = GuvenliBolgede(OyuncuKonum);
            _halkada = false;
            for (int i = 0; i < Jeneratorler.Count && Guvende; i++)
                _halkada |= Jeneratorler[i].Tamamlandi && SimVektor2.Mesafe(OyuncuKonum, Jeneratorler[i].Konum) <= Sabitler.GuvenliYaricap;
            if (Guvende && !once) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.GuvenliBolgeyeGirildi, 0, OyuncuKonum, OyuncuKonum, 0));
            _hasarsiz += dt;
            if (!Guvende || _hasarsiz < Sabitler.GuvenliBekleme || OyuncuCan >= OyuncuMaxCan) { _iyilesme = 0f; return; }
            _iyilesme += Sabitler.GuvenliIyilesme * dt;
            if (_iyilesme < 1f) return;
            _iyilesme -= 1f;
            OyuncuCan++;
        }

        // Yanan jeneratörün halkası böceği içeri almaz: giren dışa itilir. Başlamış hamle bölünmez.
        // true: oyuncu halkadadır, böcek kıyıda bekler ve bu adımda saldırı denemez.
        private bool IsiktanItil(DusmanVarligi d, float dt)
        {
            if (GeceTehdidi == 0 || !SeferYolda || d.Hucumda || d.SaldiriHazirliyor) return false;
            for (int i = 0; i < Jeneratorler.Count; i++)
            {
                if (!Jeneratorler[i].Tamamlandi) continue;
                SimVektor2 ara = d.Konum - Jeneratorler[i].Konum;
                float m = ara.Uzunluk, sinir = Sabitler.GuvenliYaricap + d.Yaricap;
                if (m >= sinir || m < 1e-3f) continue;
                d.Konum = YereOturt(d, d.Konum + ara * (Math.Min(sinir - m, Sabitler.GuvenliItmeHizi * dt) / m));
            }
            if (!_halkada) return false;
            SimVektor2 bak = OyuncuKonum - d.Konum;
            if (bak.UzunlukKare > 0.01f) d.BakinisYon = bak.Normalize();
            return true;
        }

        /// <summary>Yanan hattın üstündeki böcek kamaşır ve yavaşlar; Tokmak etkilenmez.</summary>
        private bool HatKamastirir(DusmanVarligi d)
        {
            if (GeceTehdidi == 0 || !SeferYolda) return false;
            for (int i = 0; i < Jeneratorler.Count; i++)
                if (Jeneratorler[i].Tamamlandi && SektorHaritasi.HatUzakligi(Jeneratorler[i].Hat, d.Konum, out _) <= Sabitler.GuvenliHatYari) return true;
            return false;
        }

        /// <summary>Kuşatması biten jeneratörün hattı kalıcı yanar, ödülü verilir ve gece bir kademe ağırlaşır.</summary>
        private void AgiYak(List<DalgaOlayi> olaylar)
        {
            JeneratorDurumu j = AktifJenerator;
            if (j.Odul == JeneratorOdulu.CanYenileme) OyuncuCan = OyuncuMaxCan;
            else
            {
                OyuncuCan = Math.Min(OyuncuMaxCan, OyuncuCan + Sabitler.JeneratorCanOdulu);
                JeneratorEkPoleni += Sabitler.JeneratorEkPolen;
            }
            GeceTehdidi++;
            SimVektor2 uc = j.Hat.Length > 0 ? j.Hat[j.Hat.Length - 1] : j.Konum;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.JeneratorOduluVerildi, j.Id, j.Konum, OyuncuKonum, j.Odul == JeneratorOdulu.EkPolen ? Sabitler.JeneratorEkPolen : OyuncuMaxCan));
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.IsikAgiYandi, j.Id, j.Konum, uc, GeceTehdidi));
        }

        // Kart seçildi: sonraki yol veya Tokmak başlar. Sağ kalanlar ve uyuyanlar yerinde kalır.
        private void SeferGecisi(List<DalgaOlayi> olaylar)
        {
            DalgaNo++;
            if (AktifJeneratorSirasi < Jeneratorler.Count - 1)
            {
                AktifJeneratorSirasi++;
                YolaCik();
            }
            DalgaDogur(DalgaNo, olaylar, true);
            // Yenilgide kaybedilen yol yalnız son yanan jeneratörden sonrasıdır; Tokmak'a da oradan dönülür.
            if (!DereceliMod) KayitAl(olaylar);
        }

        /// <summary>Hedefe yaklaşmayan oyuncuya yön gösterilir; her yeni yakınlık sayacı geri alır.</summary>
        private void YonIpucuIlerlet(float mesafe)
        {
            if (mesafe > _hedefeEnYakin - 0.5f) return;
            _hedefeEnYakin = mesafe;
            _kusatmaBekleme = 0f;
        }

        // ---- Kayıt ----

        private void SeferKaydiniYukle(KayitNoktasi k)
        {
            int yanan = k.DalgaNo / 2;
            for (int i = 0; i < yanan; i++)
            {
                Jeneratorler[i].Uyandi = Jeneratorler[i].Tamamlandi = true;
                Jeneratorler[i].Sarj = Sabitler.KusatmaSuresi;
            }
            AktifJeneratorSirasi = Math.Min(yanan, Jeneratorler.Count - 1);
            GeceTehdidi = yanan;
            JeneratorEkPoleni = k.EkPolen;
            for (int i = 0; i < _suruCikti.Count; i++) _suruCikti[i] = k.Suruler[i];
            // Yanan son jeneratörün önünden kalkılır.
            JeneratorDurumu j = Jeneratorler[yanan - 1];
            OyuncuKonum = EngellerdenCikar(j.Konum + new SimVektor2(1.4f, -2f), Sabitler.OyuncuYaricap);
            PetKonum = SonGorulen = OyuncuKonum;
            _hasarsiz = Sabitler.GuvenliBekleme;
            YolaCik();
        }

        // ---- Altın ----

        private void SeferAltinSec()
        {
            float[] a = Harita.AltinAraligi;
            _altinDalga1 = _altinDalga2 = 0;
            if (a.Length < 4) return;
            _altinDalga1 = 1;
            _altinEsik1 = a[0] + (a[1] - a[0]) * AltinRnd();
            if (AltinRnd() < Sabitler.AltinIkinciSans) _altinDalga2 = 3;
            _altinEsik2 = a[2] + (a[3] - a[2]) * AltinRnd();
        }

        /// <summary>Seferde altın, yolun önceden seçilmiş yerine varınca çıkar; yürümeyene çıkmaz.</summary>
        private bool AltinZamani =>
            !SeferVar || SeferYolda && OyuncuKonum.Y >= (DalgaNo == _altinDalga1 ? _altinEsik1 : _altinEsik2);
    }
}
