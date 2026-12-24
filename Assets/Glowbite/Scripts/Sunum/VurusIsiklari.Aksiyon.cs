using UnityEngine;

namespace Glowbite.Sunum
{
    // Aksiyon paketi: dört sınıfın ritmik güçlü vuruşu, Pirinç Fener Ruhu, kuşatma açılışı, Dikenli ve Karanlık Güve.
    // Hepsi aynı tek mesh'te çizilir; ışık, nesne ve materyal eklenmez.
    public sealed partial class VurusIsiklari
    {
        private static readonly Color RuhAltin = new Color(2.0f, 1.62f, 0.70f);
        private static readonly Color RuhHale = new Color(1.45f, 0.74f, 0.16f);

        // ---- Okçu ----

        private const float OkHizi = 95f;

        /// <summary>
        /// Normal ok: atış ekseninde düz uçan ok başı ve arkasında kısa altın-camgöbeği kuyruk; saplandığı anda keskin darbe.
        /// Yatay yön simülasyonun atış yönüdür. Hedefin yalnız boyu okunur, çizimdeki yeri yönü bozmaz.
        /// </summary>
        public void Ok(Vector3 namlu, Dusman3DKontrolcu hedef, Vector3 hedefYer)
        {
            float tepe = 0.7f;
            if (hedef != null) hedef.KabukOlcusu(out tepe, out _);
            Vector3 uc = hedefYer + Vector3.up * (tepe * 0.65f), yon = (uc - namlu).normalized;
            uc -= yon * 0.12f;
            float boy = Vector3.Distance(namlu, uc), varis = Mathf.Clamp(boy / OkHizi, 0.022f, 0.06f);
            const float kuyruk = 0.55f;
            // Baş uca varınca kuyruk da arkasından içeri çekilir: havada ışın kalmaz.
            Serit iz = DuzIz(namlu, uc, varis * (1f + kuyruk) + 0.035f, 0.010f, 0.050f, 0.062f, Altin, Camgobegi, 3.2f, CamgobegiHale);
            iz.Supurme = varis;
            iz.Kuyruk = kuyruk;
            OkBasi(uc, yon, 0.30f, 0.055f, 0.13f, varis);
            Yildiz(uc, 0.46f, 0.12f, Altin, CamgobegiHale, varis);
            KivilcimSac(uc, -yon * 1.6f, 6, Altin, 4.6f, 0.024f, varis);
            Parla(uc, new Color(0.75f, 1.30f, 1.40f, 0.48f), 0.62f, 0.10f, varis);
        }

        /// <summary>Delici Ağır Ok: hattın sonuna dek giden kalın altın-camgöbeği gövde ve çevresini saran iki tel.</summary>
        public void AgirOk(Vector3 namlu, Vector3 son)
        {
            Vector3 fark = son - namlu;
            fark.y = 0f;
            if (fark.sqrMagnitude < 0.04f) return;
            Vector3 yon = fark.normalized, yan = new Vector3(yon.z, 0f, -yon.x);
            Vector3 uc = son + Vector3.up * 0.55f;
            Serit govde = DuzIz(namlu, uc, 0.30f, 0.050f, 0.150f, 0.085f, Altin, Camgobegi, 2.7f, CamgobegiHale);
            govde.Supurme = 0.06f;
            const int n = 20;
            for (int k = 0; k < 2; k++)
            {
                Serit tel = Yeni(n + 1, 0.36f, 0.010f, 0.030f, 0.004f, k == 0 ? Altin : Camgobegi, k == 0 ? Altin : Camgobegi, 2.4f, k == 0 ? AltinHale : CamgobegiHale);
                tel.Supurme = 0.08f;
                for (int i = 0; i <= n; i++)
                {
                    float u = i / (float)n, a = u * Mathf.PI * 5f + k * Mathf.PI, r = 0.20f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, u * 1.15f));
                    tel.Yol[i] = Vector3.Lerp(namlu, uc, u) + yan * (Mathf.Cos(a) * r) + Vector3.up * (Mathf.Sin(a) * r);
                }
            }
            OkBasi(uc, yon, 0.62f, 0.095f, 0.26f, 0.04f);
            // Namlu: iri yıldız ve ileri açılan kısa hilal.
            Yildiz(namlu, 0.95f, 0.16f, Altin, AltinHale);
            Hilal(namlu - Vector3.up * 0.9f - yon * 0.25f, yon, 0.75f, 110f, 0.9f, 0.075f, 0.16f, false, Camgobegi, Altin, CamgobegiHale);
            Parla(namlu, new Color(1.9f, 1.45f, 0.65f, 0.75f), 1.35f, 0.12f);
            KivilcimSac(namlu, yon * 2.6f, 14, Altin, 5.6f, 0.032f);
            KivilcimSac(uc, yon, 10, Camgobegi, 4.6f, 0.030f, 0.05f);
        }

        // ---- Büyücü ----

        /// <summary>Dolgun büyü mermisi: sıcak çekirdek, eflatun kabuk ve çevresinde dönen iki kıvılcım.</summary>
        public void BuyuMermisi(Vector3 yer, Vector3 yon, float nabiz, float yas)
        {
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(1.10f, 0.28f, 1.35f, 0.50f), Cap = 1.05f * nabiz });
            AnlikEkle(new Anlik { Yer = yer, Yon = yon, Renk = new Color(2.0f, 1.80f, 1.35f), Hale = new Color(1.75f, 1.05f, 0.60f, 0.62f), En = 0.095f * nabiz, Boy = 0.32f, Cap = 0.52f * nabiz });
            Vector3 yan = Vector3.Cross(yon, Vector3.up).normalized;
            for (int i = 0; i < 2; i++)
            {
                float a = yas * 19f + i * Mathf.PI;
                AnlikEkle(new Anlik { Yer = yer + yan * (Mathf.Cos(a) * 0.24f) + Vector3.up * (Mathf.Sin(a) * 0.24f), Hale = new Color(1.9f, 1.45f, 0.75f, 0.85f), Cap = 0.15f });
            }
        }

        public void BuyuParlamasi(Vector3 uc, Vector3 yon)
        {
            yon.y = 0f;
            yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.forward;
            Yildiz(uc, 0.44f, 0.12f, Altin, EflatunHale);
            Parla(uc, new Color(1.25f, 0.40f, 1.45f, 0.42f), 0.85f, 0.13f);
            KivilcimSac(uc, yon * 2.4f, 6, Eflatun, 2.8f, 0.024f);
        }

        public void BuyuCarpmasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.55f;
            Yildiz(p, 0.60f, 0.15f, Altin, EflatunHale);
            Dikenler(p, Vector3.zero, 6, 0.70f, Eflatun, EflatunHale);
            KivilcimSac(p, Vector3.zero, 12, Altin, 5.0f, 0.026f);
            Parla(p, new Color(1.35f, 0.42f, 1.45f, 0.46f), 1.0f, 0.15f);
        }

        /// <summary>Zincirin bir halkası: altından eflatuna dönen keskin ark ve ona sarılan ince tel. Sıra büyüdükçe incelir ve gecikir.</summary>
        public void ZincirArki(Vector3 bas, Vector3 hedef, int sira)
        {
            Vector3 a = bas + Vector3.up * 0.62f, b = hedef + Vector3.up * 0.62f, yon = (b - a).normalized, yan = Vector3.Cross(Vector3.up, yon).normalized;
            float gecikme = (sira - 1) * 0.045f, en = Mathf.Lerp(1f, 0.62f, (sira - 1) / 2f);
            const int n = 14;
            for (int k = 0; k < 2; k++)
            {
                bool ana = k == 0;
                Serit s = Yeni(n + 1, ana ? 0.34f : 0.38f, 0.018f * en, (ana ? 0.084f : 0.024f) * en, 0.018f * en, ana ? Altin : Eflatun, Eflatun, ana ? 3.4f : 2.2f, EflatunHale);
                s.Gecen = -gecikme;
                s.Supurme = 0.05f;
                for (int i = 0; i <= n; i++)
                {
                    float u = i / (float)n, zarf = Mathf.Sin(Mathf.PI * u);
                    float kirik = i == 0 || i == n ? 0f : ana ? (i % 2 == 0 ? 1f : -1f) * Random.Range(0.03f, 0.11f) : 0.17f * Mathf.Sin(u * Mathf.PI * 5f);
                    s.Yol[i] = Vector3.Lerp(a, b, u) + Vector3.up * (0.34f * zarf + kirik * 0.5f) + yan * kirik;
                }
            }
            Yildiz(b, 0.46f * en, 0.16f, Altin, EflatunHale, gecikme + 0.03f);
            KivilcimSac(b, yon, 7, Eflatun, 3.8f, 0.026f, gecikme + 0.03f);
            Parla(b, new Color(1.30f, 0.45f, 1.45f, 0.44f), 0.80f * en, 0.15f, gecikme + 0.03f);
        }

        // ---- Baltacı ----

        /// <summary>Kıran Savurma: bıçağın geçtiği tam tur iki kalın yay ve yerde kısa altın-toprak dalga.</summary>
        public void KiranYayi(Vector3 merkez, Vector3 yon, float yaricap)
        {
            Vector3 arka = -yon;
            // İki yarım yay peş peşe süpürür: tek bıçağın turu gibi okunur.
            Hilal(merkez, yon, yaricap * 0.94f, 186f, 0.80f, 0.190f, 0.26f, false, Altin, Toprak, AltinHale);
            Hilal(merkez, arka, yaricap * 0.94f, 186f, 0.80f, 0.190f, 0.30f, false, Altin, Toprak, AltinHale, 0.07f);
            Hilal(merkez, yon, yaricap * 0.74f, 170f, 0.68f, 0.050f, 0.22f, false, Yosun, Altin, YosunHale, 0.02f);
            Hilal(merkez, arka, yaricap * 0.74f, 170f, 0.68f, 0.050f, 0.24f, false, Yosun, Altin, YosunHale, 0.09f);
            InceDalga(merkez, yaricap * 1.12f, 0.30f, 0.085f, Toprak, AltinHale, 0.03f);
            Dalga(merkez, yon, 360f, yaricap * 0.70f, 0.24f, 0.034f, Altin, AltinHale, 0.05f, 0.12f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 d = Quaternion.AngleAxis(i * 60f, Vector3.up) * yon;
                KivilcimSac(merkez + d * (yaricap * 0.8f) + Vector3.up * 0.2f, d * 1.5f + Vector3.up * 0.6f, 4, Toprak, 4.6f, 0.036f, 0.02f + 0.014f * i);
            }
            Parla(merkez + Vector3.up * 0.4f, new Color(1.6f, 0.95f, 0.38f, 0.34f), yaricap * 1.1f, 0.14f);
        }

        // ---- Eldiven ----

        /// <summary>Gölge Patlaması: hedefte sekiz kollu keskin yıldız, geniş kıvılcım ve kısa halka.</summary>
        public void GolgePatlamasi(Vector3 yer, Vector3 yon)
        {
            Vector3 p = yer + Vector3.up * 0.65f;
            Yildiz(p, 1.75f, 0.20f, Camgobegi, CamgobegiHale);
            Yildiz(p, 1.15f, 0.26f, Eflatun, EflatunHale, 0.02f, 45f);
            Dikenler(p, yon * 0.5f, 11, 1.25f, Camgobegi, CamgobegiHale);
            InceDalga(yer, 1.35f, 0.24f, 0.052f, Eflatun, EflatunHale, 0.03f);
            KivilcimSac(p, yon * 1.2f, 20, Camgobegi, 7.0f, 0.034f);
            KivilcimSac(p, Vector3.up * 0.6f, 12, Altin, 5.0f, 0.028f, 0.04f);
            Parla(p, new Color(0.90f, 1.6f, 1.9f, 0.66f), 1.6f, 0.15f);
        }

        /// <summary>Hız artışı sürerken bedenin ardında kalan ince çizgi.</summary>
        public void HizIzi(Vector3 mira, Vector3 yon, float guc)
        {
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x) * Random.Range(-0.34f, 0.34f), bas = mira + yan + Vector3.up * Random.Range(0.35f, 1.25f);
            DuzIz(bas - yon * 0.95f, bas - yon * 0.15f, 0.20f, 0.002f, 0.022f, 0.006f, CamgobegiHale * guc, Camgobegi * guc, 2.2f, EflatunHale * guc);
        }

        // ---- Pirinç Fener Ruhu ----

        private Vector3[] _ruhIz;
        private int _ruhBas, _ruhAdet;
        private float _ruhGuc;

        /// <summary>Ruhun çekirdeği ve kuyruğu; her kare yeniden istenir. Yol halka tampondur, <paramref name="bas"/> en yeni noktadır.</summary>
        public void FenerRuhu(Vector3 yer, Vector3[] yol, int bas, int adet, float guc, float cakma, float olcek = 1f, bool suruBagi = false)
        {
            float nabiz = (1f + 0.08f * Mathf.Sin(Time.time * 6.5f) + 0.45f * cakma) * olcek;
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(1.55f, 0.82f, 0.20f, 0.46f * guc), Cap = 1.02f * nabiz });
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(2.0f, 1.62f, 0.85f, 1.0f * guc), Cap = 0.36f * nabiz });
            if (suruBagi)
            {
                float a = Time.time * 4.2f;
                Vector3 yavru = yer + new Vector3(Mathf.Cos(a) * 0.48f, Mathf.Sin(a * 1.4f) * 0.14f, Mathf.Sin(a) * 0.48f);
                AnlikEkle(new Anlik { Yer = yavru, Hale = new Color(1.75f, 1.15f, 0.32f, 0.72f), Cap = 0.26f });
                AnlikEkle(new Anlik { Yer = yavru, Hale = new Color(2.0f, 1.85f, 1.1f, 0.95f), Cap = 0.11f });
            }
            _ruhIz = yol;
            _ruhBas = bas;
            _ruhAdet = adet;
            _ruhGuc = guc;
        }

        private void RuhKuyruguCiz(Vector3 bakis)
        {
            int n = _ruhAdet;
            _ruhAdet = 0;
            if (n < 3 || _ruhIz == null) return;
            int taban = _kose.Count, boy = _ruhIz.Length;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = _ruhIz[(_ruhBas - i + boy) % boy];
                Vector3 once = _ruhIz[(_ruhBas - Mathf.Max(i - 1, 0) + boy) % boy], sonra = _ruhIz[(_ruhBas - Mathf.Min(i + 1, n - 1) + boy) % boy];
                Vector3 yan = Vector3.Cross(once - sonra, bakis).normalized;
                float u = i / (float)(n - 1), en = 0.075f * (1f - u);
                Color c = Color.LerpUnclamped(RuhAltin, RuhHale, u);
                c.a = (1f - u) * 0.9f * _ruhGuc;
                Color kenar = c;
                kenar.a = 0f;
                _kose.Add(p - yan * en); _renk.Add(kenar);
                _kose.Add(p); _renk.Add(c);
                _kose.Add(p + yan * en); _renk.Add(kenar);
                if (i == n - 1) break;
                for (int k = 0; k < 2; k++)
                {
                    int a = taban + i * 3 + k, b = a + 3;
                    _ucgen.Add(a); _ucgen.Add(b); _ucgen.Add(a + 1);
                    _ucgen.Add(a + 1); _ucgen.Add(b); _ucgen.Add(b + 1);
                }
            }
        }

        /// <summary>Ruhun attığı ışık oku: düz, parlak altın çizgi; vuruşta küçük keskin parlama.</summary>
        public void RuhOku(Vector3 bas, Vector3 hedef)
        {
            Vector3 yon = (hedef - bas).normalized;
            Serit s = DuzIz(bas, hedef, 0.22f, 0.010f, 0.085f, 0.060f, RuhHale, RuhAltin, 3.0f, RuhHale);
            s.Supurme = 0.07f;
            Yildiz(bas, 0.36f, 0.10f, RuhAltin, RuhHale);
            Yildiz(hedef, 0.62f, 0.16f, RuhAltin, RuhHale, 0.055f);
            Parla(hedef, new Color(1.95f, 1.35f, 0.50f, 0.62f), 0.72f, 0.15f, 0.055f);
            KivilcimSac(hedef, -yon * 0.8f, 8, RuhAltin, 4.4f, 0.028f, 0.055f);
        }

        // ---- Kuşatma ----

        private const int UyanisKoru = 11;
        private static readonly Color UyanisAltini = new Color(1.55f, 0.92f, 0.30f);

        /// <summary>Mekanik uyanış: tabandan yere yatık açılan iki ince sıcak halka ve ağır ağır yükselen korlar.</summary>
        public void JeneratorUyanisi(Vector3 merkez)
        {
            ZeminHalkasi(merkez, 4.4f, 0.45f, 0.064f, UyanisAltini, AltinHale, 0f);
            ZeminHalkasi(merkez, 7.2f, 0.62f, 0.036f, UyanisAltini * 0.8f, AltinHale, 0.07f);
            for (int i = 0; i < UyanisKoru; i++)
            {
                Vector3 d = Quaternion.Euler(0f, i * 360f / UyanisKoru + Random.Range(-14f, 14f), 0f) * Vector3.forward;
                KorBirak(merkez + d * Random.Range(0.75f, 1.35f) + Vector3.up * 0.25f, d * Random.Range(0.25f, 0.7f) + Vector3.up * Random.Range(2.2f, 4.0f), 0.022f * i);
            }
        }

        private void ZeminHalkasi(Vector3 merkez, float yaricap, float sure, float en, Color renk, Color hale, float gecikme)
        {
            Dalga(merkez, Vector3.forward, 360f, yaricap, sure, en, renk, hale, gecikme, 0.20f);
            // Son şerit az önce kurulandır; halka zemine oturur.
            _serit[(_sSira + SeritTavan - 1) % SeritTavan].Yukseklik = 0.10f;
        }

        // Kor: yerçekimine düşmez, yavaşlayarak yükselir ve söner.
        private void KorBirak(Vector3 yer, Vector3 hiz, float gecikme)
        {
            _kivilcim[_kSira] = new Kivilcim
            {
                Yer = yer, Hiz = hiz, Renk = Random.value < 0.35f ? Altin : Koz, Sure = Random.Range(0.75f, 1.25f),
                Gecen = -gecikme, Boy = Random.Range(0.026f, 0.044f), Kor = true
            };
            _kSira = (_kSira + 1) % KivilcimTavan;
        }

        /// <summary>Uyuyan böceğin sırtı ve gözleri bir an yanar; bütün sürüde aynı karede.</summary>
        public void UyanisParlamasi(Vector3 yer, Vector3 yon, float tepe)
        {
            Vector3 sirt = yer + Vector3.up * tepe;
            Yildiz(sirt + yon * 0.35f, 0.62f, 0.38f, Mercan, MercanHale);
            Parla(sirt, new Color(1.75f, 0.42f, 0.24f, 0.55f), 1.35f, 0.55f);
            KivilcimSac(sirt, Vector3.up * 0.8f, 4, Koz, 2.6f, 0.026f);
        }

        /// <summary>Kuşatma sürerken çekirdekten yükselen köz ve borunun ağzındaki nabız.</summary>
        public void JeneratorNefesi(Vector3 merkez, float guc)
        {
            KivilcimSac(merkez + Vector3.up * 1.3f, Vector3.up * 1.7f, 3, Altin, 2.4f + 1.4f * guc, 0.030f);
            Parla(merkez + Vector3.up * 1.1f, new Color(1.8f, 1.05f, 0.35f, 0.26f + 0.16f * guc), 2.0f + 0.8f * guc, 0.34f);
        }

        // ---- Dikenli ----

        /// <summary>Uyarı noktasında titreyen toprak: yerden sıçrayan birkaç kuru parça.</summary>
        public void ToprakTitremesi(Vector3 yer, float yaricap, int adet)
        {
            for (int i = 0; i < adet; i++)
            {
                Vector2 d = Random.insideUnitCircle * yaricap;
                _kivilcim[_kSira] = new Kivilcim
                {
                    Yer = ZeminYuksekligi.Oturt(yer + new Vector3(d.x, 0f, d.y), 0.06f), Hiz = new Vector3(d.x * 0.5f, Random.Range(1.4f, 2.8f), d.y * 0.5f),
                    Renk = i % 3 == 0 ? Koz : new Color(0.62f, 0.36f, 0.17f), Sure = Random.Range(0.26f, 0.46f), Boy = Random.Range(0.026f, 0.050f)
                };
                _kSira = (_kSira + 1) % KivilcimTavan;
            }
        }

        public void DikenliFirlama(Vector3 yer, float yaricap)
        {
            Vector3 p = yer + Vector3.up * 0.25f;
            Dikenler(p, Vector3.up * 1.4f, 10, 1.35f, Koz, KozHale);
            InceDalga(yer, yaricap, 0.22f, 0.060f, Koz, KozHale);
            KivilcimSac(p, Vector3.up * 1.8f, 16, Toprak, 5.6f, 0.040f);
            Parla(p, new Color(1.7f, 0.62f, 0.22f, 0.44f), yaricap * 1.7f, 0.16f);
        }

        // ---- Karanlık Güve ----

        /// <summary>Kanatlardaki iki göz beneği: karanlıkta siluetin yerini söyler.</summary>
        public void GuveBenekleri(Vector3 sag, Vector3 sol, bool saldiriyor)
        {
            Color c = saldiriyor ? new Color(1.95f, 0.40f, 0.55f, 0.80f) : new Color(1.25f, 0.45f, 1.70f, 0.55f);
            AnlikEkle(new Anlik { Yer = sag, Hale = c, Cap = saldiriyor ? 0.36f : 0.27f });
            AnlikEkle(new Anlik { Yer = sol, Hale = c, Cap = saldiriyor ? 0.36f : 0.27f });
        }

        public void GuveDalisi(Vector3 bas, Vector3 son)
        {
            Vector3 fark = son - bas;
            fark.y = 0f;
            Vector3 yon = fark.sqrMagnitude > 0.01f ? fark.normalized : Vector3.forward;
            Serit s = DuzIz(bas + Vector3.up * 1.0f, bas + yon * 2.4f + Vector3.up * 0.6f, 0.26f, 0.004f, 0.050f, 0.010f, GeceHale, Eflatun, 2.6f, EflatunHale);
            s.Supurme = 0.12f;
            KivilcimSac(bas + Vector3.up, yon * 1.4f, 8, Eflatun, 4.0f, 0.026f);
        }

        // ---- Yapı taşları ----

        private Serit DuzIz(Vector3 a, Vector3 b, float sure, float en0, float enOrta, float en1, Color bas, Color son, float hale, Color haleRenk)
        {
            const int n = 6;
            Serit s = Yeni(n + 1, sure, en0, enOrta, en1, bas, son, hale, haleRenk);
            for (int i = 0; i <= n; i++) s.Yol[i] = Vector3.Lerp(a, b, i / (float)n);
            return s;
        }

        // Kameraya yatık V: iki kol uçta birleşir.
        private void OkBasi(Vector3 uc, Vector3 yon, float boy, float en, float sure, float gecikme)
        {
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x);
            Serit s = Yeni(3, sure, 0.004f, en, 0.004f, Altin, Altin, 2.6f, CamgobegiHale);
            s.Gecen = -gecikme;
            s.Yol[0] = uc - yon * boy + yan * (boy * 0.55f);
            s.Yol[1] = uc + yon * (boy * 0.25f);
            s.Yol[2] = uc - yon * boy - yan * (boy * 0.55f);
        }
    }
}
