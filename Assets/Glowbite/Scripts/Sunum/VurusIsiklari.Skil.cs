using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Mermi, skil ve böcek ışıkları. Her skil aynı üç vuruşla okunur: kısa hazırlık parlaması, keskin ince dalga
    /// veya ark, hızla sönen ince kıvılcım. Dolu daire ve küre çizilmez.
    /// </summary>
    public sealed partial class VurusIsiklari
    {
        private const float YaprakCekimi = 1.5f;
        // Hazırlık parlaması ile dalganın arası: iki vuruş ayrı okunur ama hasar anından kopmaz.
        private const float Hazirlik = 0.045f;
        private const int AnlikTavan = 96;

        private static readonly Color MermiCekirdek = new Color(1.75f, 2.0f, 1.25f);
        private static readonly Color Asit = new Color(1.05f, 1.75f, 0.22f);
        private static readonly Color AsitHale = new Color(0.38f, 0.95f, 0.08f);
        private static readonly Color Mercan = new Color(1.90f, 0.42f, 0.30f);
        private static readonly Color MercanHale = new Color(1.20f, 0.12f, 0.22f);
        private static readonly Color Metal = new Color(1.90f, 1.70f, 1.25f);

        // Yalnız bu karede çizilen ışıklar: uçan mermi ve şişen Tüküren her kare yeniden ister.
        private struct Anlik { public Vector3 Yer, Yon; public Color Renk, Hale; public float En, Boy, Cap; }
        private readonly Anlik[] _anlik = new Anlik[AnlikTavan];
        private int _anlikAdet;

        // ---- Mermiler ----

        /// <summary>Uçan enerji mermisi: beyaza yakın sivri çekirdek ve dar hale. Kuyruğu TrailRenderer çizer.</summary>
        public void TohumMermisi(Vector3 yer, Vector3 yon, float nabiz) =>
            AnlikEkle(new Anlik { Yer = yer, Yon = yon, Renk = MermiCekirdek, Hale = new Color(0.50f, 1.35f, 0.26f, 0.50f), En = 0.060f * nabiz, Boy = 0.25f, Cap = 0.62f * nabiz });

        /// <summary>Tüküren'in mermisi: koyu zeminde okunan asit yeşili; Mira'nın mermisinden daha yuvarlak ve iridir.</summary>
        public void AsitMermisi(Vector3 yer, Vector3 yon, float nabiz) =>
            AnlikEkle(new Anlik { Yer = yer, Yon = yon, Renk = Asit, Hale = new Color(0.55f, 1.25f, 0.06f, 0.55f), En = 0.115f * nabiz, Boy = 0.19f, Cap = 0.95f * nabiz });

        /// <summary>Atışa hazırlanan Tüküren'in karnında büyüyen ışık.</summary>
        public void AsitDolumu(Vector3 yer, float oran) =>
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(0.60f, 1.35f, 0.08f, 0.25f + 0.45f * oran), Cap = Mathf.Lerp(0.45f, 1.05f, oran) });

        /// <summary>Altın Ateşböceği'nin gövdesinde nabız atan sıcak hale; her kare yeniden istenir.</summary>
        public void AltinIsigi(Vector3 yer, float guc)
        {
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(1.55f, 0.95f, 0.26f, 0.42f * guc), Cap = 1.35f });
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(1.9f, 1.55f, 0.75f, 0.50f * guc), Cap = 0.55f });
        }

        /// <summary>Yaylı mantarın yayında süzülen spor: yolu gösteren soluk nokta.</summary>
        public void SporIsigi(Vector3 yer, float guc) =>
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(0.62f, 1.30f, 1.00f, 0.44f * guc), Cap = 0.24f });

        /// <summary>Mantar fırlattı: şapkadan halka hâlinde dökülen spor ve kısa hava dalgası.</summary>
        public void SporPatlamasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.55f;
            InceDalga(yer, 1.25f, 0.24f, 0.034f, new Color(0.95f, 1.35f, 1.10f), new Color(0.35f, 0.85f, 0.70f));
            YaprakSac(p, Vector3.up * 1.6f, 12, 2.7f);
            KivilcimSac(p, Vector3.up * 1.2f, 8, new Color(0.85f, 1.30f, 1.05f), 3.4f, 0.022f);
        }

        /// <summary>Asitte yanan gövdeden kalkan birkaç kabarcık; oyuncuda da ağır sarsıntı yoktur.</summary>
        public void AsitYanmasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.22f;
            KivilcimSac(p, Vector3.up * 1.4f, 5, Asit, 2.3f, 0.026f);
            Parla(p, new Color(0.60f, 1.05f, 0.10f, 0.26f), 0.62f, 0.14f);
        }

        /// <summary>Köprü tahtası çatırdıyor: aralardan dökülen toz.</summary>
        public void TahtaTozu(Vector3 yer, int adet) => KivilcimSac(yer, Vector3.down * 0.4f, adet, new Color(0.62f, 0.50f, 0.36f), 2.2f, 0.024f);

        /// <summary>Lanetli sandık: altın pırıltı ve Mira'ya kapanan eflatun çember.</summary>
        public void SandikParlamasi(Vector3 sandik, Vector3 mira)
        {
            AltinPatlama(sandik);
            Vector3 p = mira + Vector3.up * 0.7f;
            InceDalga(mira, 1.5f, 0.50f, 0.045f, Eflatun, EflatunHale, 0.12f);
            Yildiz(p, 0.85f, 0.34f, Eflatun, EflatunHale);
            KivilcimSac(p, Vector3.up * 0.8f, 12, Eflatun, 3.0f, 0.028f, 0.10f);
        }

        /// <summary>Kaçan altının ardında asılı kalan tek toz tanesi.</summary>
        public void AltinToz(Vector3 yer)
        {
            _kivilcim[_kSira] = new Kivilcim
            {
                Yer = yer + Random.insideUnitSphere * 0.16f, Hiz = Vector3.up * Random.Range(0.1f, 0.5f), Renk = AltinHale,
                Sure = Random.Range(0.45f, 0.8f), Boy = Random.Range(0.030f, 0.052f), Donus = Random.Range(0f, Mathf.PI * 2f), Yaprak = true
            };
            _kSira = (_kSira + 1) % KivilcimTavan;
        }

        /// <summary>Altın yakalandı: yıldız, iki ince altın dalga ve geniş kıvılcım yağmuru.</summary>
        public void AltinPatlama(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.6f;
            Yildiz(p, 1.25f, 0.22f, Altin, AltinHale);
            InceDalga(yer, 2.2f, 0.42f, 0.055f, Altin, AltinHale);
            Dalga(yer, Vector3.forward, 360f, 1.3f, 0.34f, 0.026f, Altin, AltinHale, 0.05f, 0.10f);
            Dikenler(p, Vector3.up * 0.5f, 8, 0.95f, Altin, AltinHale);
            KivilcimSac(p, Vector3.up * 1.1f, 26, Altin, 6.2f, 0.034f);
            Parla(p, new Color(1.9f, 1.35f, 0.50f, 0.60f), 1.7f, 0.26f);
        }

        /// <summary>Çalı pususu: önce kısa eflatun çember, içinden altın yıldız.</summary>
        public void PusuParlamasi(Vector3 yer, Vector3 yon)
        {
            Vector3 p = yer + Vector3.up * 0.65f;
            Yildiz(p, 1.05f, 0.18f, Altin, AltinHale);
            Yildiz(p, 0.62f, 0.26f, Eflatun, EflatunHale);
            InceDalga(yer, 1.15f, 0.26f, 0.045f, Eflatun, EflatunHale);
            KivilcimSac(p, yon + Vector3.up * 0.5f, 10, Altin, 5.4f, 0.028f);
            Parla(p, new Color(1.75f, 1.15f, 0.95f, 0.50f), 1.15f, 0.16f);
        }

        /// <summary>Saklanma çalısından birkaç yaprak dökülür.</summary>
        public void CaliHisirtisi(Vector3 yer, int adet) => YaprakSac(yer + Vector3.up * 0.7f, Vector3.up * 0.8f, adet, 2.1f);

        /// <summary>Zincir ödülü: son ölümün yerinde küçük altın parıltı.</summary>
        public void ZincirPariltisi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.6f;
            Yildiz(p, 0.62f, 0.18f, Altin, AltinHale);
            KivilcimSac(p, Vector3.up * 0.8f, 9, Altin, 3.8f, 0.024f);
            Parla(p, new Color(1.7f, 1.15f, 0.42f, 0.42f), 0.8f, 0.16f);
        }

        private void AnlikEkle(in Anlik a)
        {
            if (_anlikAdet < AnlikTavan) _anlik[_anlikAdet++] = a;
        }

        private void AnlikCiz(Vector3 bakis)
        {
            for (int i = 0; i < _anlikAdet; i++)
            {
                Anlik a = _anlik[i];
                IsikDairesi(a.Yer, a.Hale, a.Cap * 0.5f);
                if (a.En <= 0f) continue;
                Vector3 yon = a.Yon.sqrMagnitude > 0.0001f ? a.Yon.normalized : Vector3.up;
                Vector3 yan = Vector3.Cross(yon, bakis).normalized * a.En;
                Color c = a.Renk;
                c.a = 1f;
                int v = _kose.Count;
                // Öne dolgun, arkaya incelen damla.
                _kose.Add(a.Yer - yon * a.Boy); _kose.Add(a.Yer - yan + yon * (a.Boy * 0.15f));
                _kose.Add(a.Yer + yon * (a.Boy * 0.62f)); _kose.Add(a.Yer + yan + yon * (a.Boy * 0.15f));
                for (int k = 0; k < 4; k++) _renk.Add(c);
                _ucgen.Add(v); _ucgen.Add(v + 1); _ucgen.Add(v + 2); _ucgen.Add(v); _ucgen.Add(v + 2); _ucgen.Add(v + 3);
            }
            _anlikAdet = 0;
        }

        /// <summary>Asanın ucunda dört kollu kısa yıldız ve ileri savrulan sporlar.</summary>
        public void AsaParlamasi(Vector3 uc, Vector3 yon)
        {
            yon.y = 0f;
            yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.forward;
            Yildiz(uc, 0.34f, 0.10f, Yosun, YosunHale);
            Parla(uc, new Color(1.5f, 1.9f, 1.0f, 0.70f), 0.36f, 0.06f);
            Parla(uc, new Color(0.50f, 1.35f, 0.28f, 0.36f), 0.78f, 0.12f);
            KivilcimSac(uc, yon * 2.4f, 4, Yosun, 2.6f, 0.022f);
            YaprakSac(uc, yon, 2, 1.4f);
        }

        /// <summary>Asit yere çarptı: alanın ucuna yürüyen kırık dalga ve birkaç damla.</summary>
        public void AsitSicramasi(Vector3 yer, float yaricap)
        {
            InceDalga(yer, yaricap, 0.24f, 0.050f, Asit, AsitHale);
            Vector3 p = yer + Vector3.up * 0.2f;
            Dikenler(p, Vector3.up * 0.6f, 6, 0.6f, Asit, AsitHale);
            KivilcimSac(p, Vector3.up * 0.5f, 12, Asit, 4.2f, 0.036f);
            Parla(p, new Color(0.65f, 1.35f, 0.10f, 0.42f), 1.0f, 0.12f);
        }

        // ---- Dört sınıfın skili ----

        public void FenerParlamasi(Vector3 el, Vector3 mira, Vector3 yon, float aci, float menzil)
        {
            Yildiz(el, 0.62f, 0.13f, Altin, AltinHale);
            Parla(el, new Color(1.9f, 1.6f, 0.95f, 0.75f), 0.75f, 0.09f);
            KoniDalgasi(mira, yon, aci, menzil * 0.96f, 0.26f, 0.075f, Altin, AltinHale, Hazirlik);
            KoniDalgasi(mira, yon, aci * 0.82f, menzil * 0.72f, 0.24f, 0.032f, Camgobegi, CamgobegiHale, Hazirlik + 0.05f);
            for (int i = 0; i < 3; i++)
                KivilcimSac(mira + Quaternion.AngleAxis((i - 1) * aci * 0.3f, Vector3.up) * yon * (menzil * 0.45f) + Vector3.up * 0.5f, yon * 1.6f, 6, Altin, 5.2f, 0.028f, Hazirlik + 0.05f);
        }

        public void KokSarsintisi(Vector3 mira, float yaricap)
        {
            Vector3 p = mira + Vector3.up * 0.25f;
            Yildiz(p, 0.75f, 0.12f, Altin, AltinHale);
            Parla(p, new Color(1.6f, 1.0f, 0.42f, 0.60f), 1.0f, 0.10f);
            Catlak(mira, yaricap, true);
            InceDalga(mira, yaricap, 0.30f, 0.075f, Toprak, AltinHale, Hazirlik);
            YaprakSac(p, Vector3.up, 8, 3.4f, Hazirlik);
        }

        public void IsikKapani(Vector3 uc, Vector3 mira, Vector3 yon, float aci, float menzil)
        {
            AsaParlamasi(uc, yon);
            KoniDalgasi(mira, yon, aci, menzil * 0.96f, 0.30f, 0.060f, Yosun, YosunHale, Hazirlik);
            // Kökler merkezden koninin ucuna yürür.
            int kol = OyuncuProfili.AzHareket ? 3 : 6;
            for (int k = 0; k < kol; k++)
            {
                const int parca = 9;
                Vector3 y = Quaternion.AngleAxis(Mathf.Lerp(-0.44f, 0.44f, k / (kol - 1f)) * aci, Vector3.up) * yon, yan = new Vector3(y.z, 0f, -y.x);
                Serit s = Yeni(parca + 1, 0.42f, 0.052f, 0.036f, 0.004f, Yosun, Yosun * 0.6f, 2.2f, YosunHale);
                s.Supurme = 0.16f;
                s.Gecen = -Hazirlik;
                float boy = menzil * Random.Range(0.72f, 0.94f);
                for (int i = 0; i <= parca; i++)
                {
                    float u = i / (float)parca;
                    Vector3 q = mira + y * (boy * Mathf.Lerp(0.08f, 1f, u)) + yan * (i == 0 ? 0f : (i % 2 == 0 ? 1f : -1f) * Random.Range(0.04f, 0.15f));
                    s.Yol[i] = ZeminYuksekligi.Oturt(q, 0.08f);
                }
            }
            for (int i = 0; i < 3; i++) YaprakSac(mira + yon * (menzil * (0.25f + 0.25f * i)) + Vector3.up * 0.2f, Vector3.up * 0.5f, 3, 1.6f, 0.08f + 0.05f * i);
        }

        /// <summary>Kapanın her çarpması: alan dolmaz, ucundan ince bir ark geçer.</summary>
        public void KapanNabzi(Vector3 merkez, Vector3 yon, float aci, float menzil)
        {
            KoniDalgasi(merkez, yon, aci, menzil * 0.96f, 0.26f, 0.040f, Yosun, YosunHale);
            YaprakSac(merkez + yon * (menzil * 0.55f) + Vector3.up * 0.15f, Vector3.up * 0.4f, 3, 1.5f);
        }

        /// <summary>Parlak Hücum: çıkışta yıldız, yol boyunca üç hız çizgisi, varışta öne açılan hilal.</summary>
        public void ParlakHucum(Vector3 bas, Vector3 son, float sure)
        {
            Vector3 fark = son - bas;
            fark.y = 0f;
            Vector3 yon = fark.sqrMagnitude > 0.01f ? fark.normalized : Vector3.forward, yan = new Vector3(yon.z, 0f, -yon.x);
            Vector3 p = bas + Vector3.up * 0.7f;
            Yildiz(p, 0.60f, 0.12f, Camgobegi, CamgobegiHale);
            Parla(p, new Color(1.0f, 1.8f, 1.9f, 0.60f), 0.8f, 0.09f);
            for (int k = -1; k <= 1; k++)
            {
                const int parca = 10;
                Serit s = Yeni(parca + 1, sure + 0.20f, 0.004f, k == 0 ? 0.075f : 0.038f, 0.010f, CamgobegiHale, Camgobegi, 2.6f, CamgobegiHale);
                s.Supurme = Mathf.Max(0.05f, sure);
                float kac = k * 0.42f, yuk = k == 0 ? 0.85f : 0.45f;
                for (int i = 0; i <= parca; i++)
                {
                    float u = i / (float)parca;
                    s.Yol[i] = ZeminYuksekligi.Oturt(Vector3.Lerp(bas, son, k == 0 ? u : 0.06f + 0.86f * u) + yan * (kac * (1f - 0.6f * u)), yuk);
                }
            }
            KoniDalgasi(son - yon * 0.6f, yon, 130f, 1.9f, 0.20f, 0.060f, Camgobegi, CamgobegiHale, sure * 0.85f);
            for (int i = 1; i <= 3; i++) KivilcimSac(Vector3.Lerp(bas, son, i / 3f) + Vector3.up * 0.4f, -yon * 1.2f, 5, Camgobegi, 3.8f, 0.026f, sure * i / 3f);
        }

        // ---- Böcekler ----

        /// <summary>Koşucu gerildi: başında kısa, parlak mercan yıldız. Kısa uyarının ilk karesi kaçmaz.</summary>
        public void HamleUyarisi(Vector3 yer)
        {
            Yildiz(yer, 0.70f, 0.20f, Mercan, MercanHale);
            Parla(yer, new Color(1.9f, 0.55f, 0.35f, 0.65f), 0.85f, 0.18f);
        }

        /// <summary>Kabuk'a isabet: zırhtan seken sert, metalik kıvılcım.</summary>
        public void MetalKivilcim(Vector3 yer, Vector3 vurusYonu)
        {
            vurusYonu.y = 0f;
            Vector3 geri = vurusYonu.sqrMagnitude > 0.0001f ? -vurusYonu.normalized : Vector3.zero;
            Vector3 p = yer + Vector3.up * 0.75f + geri * 0.5f;
            Dikenler(p, geri, 3, 0.45f, Metal, AltinHale);
            KivilcimSac(p, geri * 1.4f, 12, Metal, 6.2f, 0.026f);
            Parla(p, new Color(1.9f, 1.6f, 1.0f, 0.55f), 0.5f, 0.07f);
        }

        /// <summary>Ön zırh tuttu: kabuğun önünde ince kalkan arkı.</summary>
        public void ZirhArki(Vector3 merkez, Vector3 kaynak, float yayDerece) =>
            Hilal(merkez, kaynak - merkez, 1.0f, yayDerece * 0.7f, 0.65f, 0.050f, 0.16f, false, Metal, Metal, AltinHale);

        /// <summary>Mira darbe aldı: gövdede kızıl çakma ve vuruş yönünde kıvılcım.</summary>
        public void MiraDarbesi(Vector3 mira, Vector3 yon)
        {
            Vector3 p = mira + Vector3.up * 0.8f;
            Dikenler(p, yon, 4, 0.6f, Mercan, MercanHale);
            KivilcimSac(p, yon, 10, Mercan, 4.6f, 0.030f);
            Parla(p, new Color(1.7f, 0.35f, 0.28f, 0.50f), 0.9f, 0.10f);
        }

        public void KalkanArki(Vector3 mira) => InceDalga(mira, 1.0f, 0.22f, 0.045f, Camgobegi, CamgobegiHale);

        // ---- Yapı taşları ----

        /// <summary>Üç kırık yaydan oluşan ince dalga: merkezden açılır, tam halka gibi durmaz.</summary>
        public void InceDalga(Vector3 merkez, float yaricap, float sure, float en, Color renk, Color hale, float gecikme = 0f)
        {
            float kayma = Random.Range(0f, 360f);
            for (int k = 0; k < 3; k++)
                Dalga(merkez, Quaternion.Euler(0f, kayma + k * 120f + Random.Range(-10f, 10f), 0f) * Vector3.forward, Random.Range(78f, 102f), yaricap, sure, en, renk, hale, gecikme);
        }

        private void KoniDalgasi(Vector3 merkez, Vector3 yon, float aci, float yaricap, float sure, float en, Color renk, Color hale, float gecikme = 0f)
        {
            yon.y = 0f;
            Dalga(merkez, yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.forward, aci, yaricap, sure, en, renk, hale, gecikme);
        }

        /// <summary>XP kristali Mira'ya ulaştığında çok kısa nane emilim parıltısı.</summary>
        public void XpEmilimParlamasi(Vector3 mira)
        {
            Vector3 p = mira + Vector3.up * 0.85f;
            Parla(p, new Color(1.75f, 1.05f, 0.34f, 0.30f), 0.62f, 0.15f);
            KivilcimSac(p, Vector3.up * 0.5f, 3, Altin, 1.9f, 0.014f);
        }

        /// <summary>Seviye atlama: Mira'dan dışa açılan tek ince altın halka, saç teli inceliğinde yumuşak sönen ışık ve birkaç kıvılcım.</summary>
        public void SeviyeHalkasi(Vector3 mira)
        {
            Vector3 p = mira + Vector3.up * 0.55f;
            Dalga(mira, Vector3.forward, 360f, 2.6f, 0.38f, 0.020f, Altin * 0.75f, AltinHale * 0.6f, 0f, 0.10f);
            AltinSutun(mira);
            Parla(p, new Color(1.7f, 1.25f, 0.50f, 0.34f), 1.0f, 0.26f);
            KivilcimSac(p, Vector3.up * 0.9f, 8, Altin, 3.4f, 0.018f);
        }

        private void AltinSutun(Vector3 mira)
        {
            const int n = 8;
            Color tel = Altin * 0.55f, uc = Altin * 0.12f;
            tel.a = 0.75f;
            uc.a = 0.2f;
            Serit sutun = Yeni(n, 0.55f, 0.010f, 0.034f, 0.004f, tel, uc, 3.2f, AltinHale * 0.45f);
            sutun.Supurme = 0.16f;
            for (int i = 0; i < n; i++)
            {
                sutun.Yol[i] = mira + Vector3.up * Mathf.Lerp(0.35f, 3.4f, i / (float)(n - 1));
            }
        }

        /// <summary>Kuşatma %100 tamamlanınca jeneratörden dışa yayılan temiz, geniş altın şok dalgası.</summary>
        public void KusatmaParlamasi(Vector3 merkez, float yaricap = 7.5f)
        {
            float disCap = Mathf.Max(6.5f, yaricap);
            float icCap = Mathf.Max(4.2f, yaricap * 0.68f);
            Vector3 p = merkez + Vector3.up * 0.55f;
            Dalga(merkez, Vector3.forward, 360f, disCap, 0.58f, 0.082f, Altin, AltinHale, 0f, 0.08f);
            Dalga(merkez, Vector3.forward, 360f, icCap, 0.46f, 0.044f, new Color(2.0f, 1.85f, 1.15f), AltinHale, 0.06f, 0.10f);
            Parla(p, new Color(1.9f, 1.65f, 0.85f, 0.62f), 2.8f, 0.40f);
            KivilcimSac(p, Vector3.up * 0.9f, 20, Altin, 5.4f, 0.036f);
            YaprakSac(p, Vector3.up * 0.6f, 10, 2.8f, 0.04f);
        }

        private void Dalga(Vector3 merkez, Vector3 yon, float aci, float yaricap, float sure, float en, Color renk, Color hale, float gecikme, float acilis = 0.14f)
        {
            const int n = NoktaTavan - 1;
            bool tamHalka = aci >= 359f;
            Serit s = Yeni(n + 1, sure, tamHalka ? en * 0.85f : 0.004f, en, tamHalka ? en * 0.85f : 0.004f, renk, renk, 2.6f, hale);
            s.Gecen = -gecikme;
            s.Merkez = merkez;
            s.Acilis = acilis;
            s.Yukseklik = 0.22f;
            for (int i = 0; i <= n; i++)
            {
                float u = tamHalka && i == n ? 0f : i / (float)n;
                s.Yol[i] = merkez + Quaternion.AngleAxis((u - 0.5f) * aci, Vector3.up) * yon * yaricap;
            }
        }

        // Kameraya bakan dört sivri kol: iki uzun, iki kısa.
        private void Yildiz(Vector3 p, float boy, float sure, Color renk, Color hale, float gecikme = 0f, float donus = 0f)
        {
            if (_kamera == null) return;
            float a = (donus + Random.Range(-14f, 14f)) * Mathf.Deg2Rad;
            for (int k = 0; k < 2; k++)
            {
                float aci = a + k * Mathf.PI * 0.5f, l = k == 0 ? boy : boy * 0.55f;
                Vector3 d = _kamera.right * Mathf.Cos(aci) + _kamera.up * Mathf.Sin(aci);
                Serit s = Yeni(3, sure, 0.001f, 0.050f, 0.001f, renk, renk, 2.2f, hale);
                s.Gecen = -gecikme;
                s.Yol[0] = p - d * l;
                s.Yol[1] = p;
                s.Yol[2] = p + d * l;
            }
        }

        /// <summary>Süzülen küçük yaprak ve sporlar: kıvılcımdan yavaş düşer, dönerek söner.</summary>
        public void YaprakSac(Vector3 yer, Vector3 yon, int adet, float hiz, float gecikme = 0f)
        {
            if (OyuncuProfili.AzHareket) adet = (adet + 1) / 2;
            for (int i = 0; i < adet; i++)
            {
                Vector3 d = new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 0.9f), Random.Range(-1f, 1f)).normalized;
                _kivilcim[_kSira] = new Kivilcim
                {
                    Yer = yer + d * 0.1f,
                    Hiz = (d + yon * 0.5f) * (hiz * Random.Range(0.6f, 1.1f)),
                    Renk = i % 3 == 0 ? AltinHale : YosunHale,
                    Sure = Random.Range(0.42f, 0.75f),
                    Gecen = -gecikme,
                    Boy = Random.Range(0.035f, 0.062f),
                    Donus = Random.Range(0f, Mathf.PI * 2f),
                    Yaprak = true
                };
                _kSira = (_kSira + 1) % KivilcimTavan;
            }
        }
    }
}
