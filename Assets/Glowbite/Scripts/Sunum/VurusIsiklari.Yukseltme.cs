using UnityEngine;

namespace Glowbite.Sunum
{
    // İlk Yayın Yükseltme Ağacı (Tur 1): kart seçim tepkileri, seviyeyle büyüyen silah izleri,
    // katı renk dili (amber=altın/ateş, açık mavi=buz, mor=şimşek), evrim töreni, kalıcı kahraman aurası ve boss ölümü.
    // Hepsi aynı tek dinamik mesh'te çizilir: 0 ek çizici, 0 ek ışık.
    public sealed partial class VurusIsiklari
    {
        private static readonly Color BuzRenk = new Color(0.75f, 1.55f, 2.0f);
        private static readonly Color BuzHale = new Color(0.24f, 0.85f, 1.45f);
        private static readonly Color SimsekRenk = new Color(1.45f, 0.65f, 2.0f);
        private static readonly Color SimsekHale = new Color(0.68f, 0.24f, 1.55f);
        private static readonly Color ZumrutRenk = new Color(0.55f, 1.75f, 1.15f);
        private static readonly Color ZumrutHale = new Color(0.18f, 1.05f, 0.65f);
        private static readonly Color BakirRenk = new Color(1.90f, 1.15f, 0.45f);
        private static readonly Color BakirHale = new Color(1.25f, 0.58f, 0.16f);

        // ---- Seviyeyle büyüyen silahlar ----

        /// <summary>Yay Bıçağı: seviye 1..5 ile kalınlaşan ve zenginleşen bakır-altın hilal; Hilal turunda çift tam çember.</summary>
        public void YayBicagiYayi(Vector3 merkez, Vector3 yon, float yaricap, float aci, bool tamTur, int seviye)
        {
            float sev = Mathf.Clamp(seviye, 1, 5);
            float en = Mathf.Lerp(0.068f, 0.135f, (sev - 1f) / 4f);
            float sure = tamTur ? 0.34f : 0.22f;
            if (tamTur)
            {
                Hilal(merkez, yon, yaricap * 0.98f, 360f, 0.62f, en * 1.15f, sure, false, Altin, BakirRenk, BakirHale);
                Hilal(merkez, -yon, yaricap * 0.78f, 360f, 0.54f, en * 0.65f, sure * 0.88f, true, Camgobegi, Altin, AltinHale, 0.04f);
                KivilcimSac(merkez + Vector3.up * 0.55f, Vector3.up * 0.6f, 14 + (int)sev * 2, Altin, 5.2f, 0.032f);
                return;
            }
            Hilal(merkez, yon, yaricap * 0.96f, aci, 0.58f, en, sure, false, BakirRenk, Altin, BakirHale);
            if (sev >= 2)
                Hilal(merkez, yon, yaricap * 0.78f, aci * 0.84f, 0.52f, en * 0.48f, sure * 0.85f, false, Altin, BakirRenk, AltinHale, 0.025f);
            Vector3 uc = merkez + (yon.sqrMagnitude > 1e-4f ? yon.normalized : Vector3.forward) * (yaricap * 0.9f) + Vector3.up * 0.52f;
            KivilcimSac(uc, yon, 5 + (int)sev * 2, Altin, 3.8f + sev * 0.3f, 0.026f + sev * 0.002f);
        }

        /// <summary>Cep Kulesi kurulumu: seviyeyle büyüyen sıcak bakır-altın taban halkası ve parlama.</summary>
        public void KuleKurulumParlamasi(Vector3 yer, int seviye)
        {
            float sev = Mathf.Clamp(seviye, 1, 5);
            ZeminHalkasi(yer, 0.95f + (sev - 1f) * 0.16f, 0.40f, 0.038f + sev * 0.006f, BakirRenk, BakirHale, 0f);
            Yildiz(yer + Vector3.up * 0.85f, 0.55f + sev * 0.08f, 0.20f, Altin, BakirHale);
            KivilcimSac(yer + Vector3.up * 0.5f, Vector3.up * 1.2f, 6 + (int)sev * 2, BakirRenk, 3.4f, 0.025f);
        }

        /// <summary>Cep Kulesi atışı: bakır-altın/amber ışın; seviye ve yan/delici atışta daha belirgin.</summary>
        public void KuleAtisi(Vector3 bas, Vector3 hedef, int seviye, bool yanOk, bool delici)
        {
            float sev = Mathf.Clamp(seviye, 1, 5);
            float en = (yanOk ? 0.034f : delici ? 0.068f : 0.048f) * Mathf.Lerp(1f, 1.4f, (sev - 1f) / 4f);
            Color basRenk = yanOk ? BakirRenk : Altin;
            Color sonRenk = delici ? Color.white : BakirRenk;
            Serit s = DuzIz(bas, hedef, yanOk ? 0.14f : 0.18f, en * 0.25f, en, en * 0.4f, basRenk, sonRenk, 2.6f, BakirHale);
            s.Supurme = 0.05f;
            Parla(bas, new Color(1.75f, 1.25f, 0.55f, 0.52f), 0.36f + sev * 0.05f, 0.08f);
            KivilcimSac(hedef, (bas - hedef).normalized, yanOk ? 4 : 6, Altin, 3.2f, 0.022f, 0.03f);
        }

        // ---- Anında kart tepkileri (ilk 3 sn) ----

        public void RuhBelirme(Vector3 yer)
        {
            Yildiz(yer, 0.92f, 0.28f, RuhAltin, RuhHale);
            InceDalga(yer - Vector3.up * 0.9f, 1.45f, 0.36f, 0.040f, RuhAltin, RuhHale);
            KivilcimSac(yer, Vector3.up * 0.9f, 12, RuhAltin, 4.0f, 0.028f);
            Parla(yer, new Color(1.9f, 1.45f, 0.55f, 0.65f), 1.35f, 0.24f);
        }

        public void KoruyucuParlamasi(Vector3 mira)
        {
            Vector3 p = mira + Vector3.up * 0.85f;
            Dalga(mira, Vector3.forward, 360f, 1.45f, 0.44f, 0.048f, ZumrutRenk, ZumrutHale, 0f, 0.16f);
            Dalga(mira + Vector3.up * 0.7f, Vector3.forward, 360f, 1.05f, 0.38f, 0.032f, Altin, ZumrutHale, 0.05f, 0.20f);
            Yildiz(p, 0.75f, 0.24f, ZumrutRenk, ZumrutHale);
            KivilcimSac(p, Vector3.up * 0.8f, 10, ZumrutRenk, 3.4f, 0.025f);
        }

        public void NisanciParlamasi(Vector3 namlu, Vector3 yon)
        {
            Yildiz(namlu, 0.68f, 0.20f, Altin, CamgobegiHale);
            Parla(namlu, new Color(0.75f, 1.55f, 1.65f, 0.60f), 0.95f, 0.18f);
            KivilcimSac(namlu, yon * 1.6f, 9, Camgobegi, 4.2f, 0.025f);
        }

        public void ElementParlamasi(Vector3 mira, bool simsek)
        {
            Vector3 p = mira + Vector3.up * 0.85f;
            Color ana = simsek ? SimsekRenk : BuzRenk;
            Color hale = simsek ? SimsekHale : BuzHale;
            InceDalga(mira, 1.55f, 0.40f, 0.042f, ana, hale);
            Yildiz(p, 0.80f, 0.24f, ana, hale);
            KivilcimSac(p, Vector3.up * 0.9f, 11, ana, 3.8f, 0.025f);
        }

        // ---- Element: Şimşek = MOR, Buz = AÇIK MAVİ ----

        public void SimsekCakmasi(Vector3 bas, Vector3 hedef)
        {
            Vector3 a = bas + Vector3.up * 0.65f, b = hedef + Vector3.up * 0.65f;
            bool tekNokta = (a - b).sqrMagnitude < 0.04f;
            if (tekNokta) a = b + Vector3.up * 2.2f + Random.insideUnitSphere * 0.25f;
            Vector3 yon = (b - a).normalized;
            Vector3 yan = Vector3.Cross(Vector3.up, yon);
            if (yan.sqrMagnitude < 0.01f) yan = Vector3.right;
            yan.Normalize();
            const int n = 10;
            Serit s = Yeni(n + 1, 0.24f, 0.016f, 0.068f, 0.016f, Color.white, SimsekRenk, 3.2f, SimsekHale);
            s.Supurme = 0.04f;
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n;
                float sapma = i == 0 || i == n ? 0f : (i % 2 == 0 ? 1f : -1f) * Random.Range(0.08f, 0.24f);
                s.Yol[i] = Vector3.Lerp(a, b, u) + yan * sapma;
            }
            Yildiz(b, 0.56f, 0.16f, SimsekRenk, SimsekHale);
            KivilcimSac(b, Vector3.up * 0.5f, 8, SimsekRenk, 4.0f, 0.026f);
            Parla(b, new Color(1.35f, 0.65f, 2.0f, 0.50f), 0.90f, 0.15f);
        }

        public void BuzCatlamasi(Vector3 yer, float yaricap)
        {
            Vector3 p = yer + Vector3.up * 0.4f;
            InceDalga(yer, yaricap, 0.36f, 0.056f, BuzRenk, BuzHale);
            Dikenler(p, Vector3.up * 0.8f, 7, 0.95f, BuzRenk, BuzHale);
            KivilcimSac(p, Vector3.up * 1.1f, 14, BuzRenk, 4.6f, 0.028f);
            Parla(p, new Color(0.65f, 1.45f, 2.0f, 0.48f), yaricap * 1.1f, 0.20f);
        }

        public void DoluYagisi(Vector3 yer, float yaricap)
        {
            ZeminHalkasi(yer, yaricap, 0.38f, 0.046f, BuzRenk, BuzHale, 0f);
            int tane = OyuncuProfili.AzHareket ? 4 : 8;
            for (int i = 0; i < tane; i++)
            {
                Vector2 r = Random.insideUnitCircle * yaricap;
                Vector3 alt = yer + new Vector3(r.x, 0.15f, r.y);
                Serit s = DuzIz(alt + Vector3.up * Random.Range(2.1f, 3.0f), alt, 0.24f, 0.008f, 0.036f, 0.012f, Color.white, BuzRenk, 2.4f, BuzHale);
                s.Supurme = 0.09f;
            }
            KivilcimSac(yer + Vector3.up * 0.25f, Vector3.up * 0.9f, 10, BuzRenk, 3.8f, 0.024f, 0.06f);
        }

        // ---- Evrim "Büyük Anı" (1 sn tören) & kalıcı kahraman aurası ----

        public void EvrimToreni(Vector3 mira, Color anaRenk, Color haleRenk)
        {
            Vector3 p = mira + Vector3.up * 0.75f;
            ZeminHalkasi(mira, 3.9f, 0.88f, 0.088f, anaRenk, haleRenk, 0f);
            ZeminHalkasi(mira, 5.4f, 1.02f, 0.052f, Altin, haleRenk, 0.08f);
            // İnce yükselen yol rengi sütun.
            const int n = 10;
            Color tel = anaRenk * 0.85f; tel.a = 0.88f;
            Color uc = haleRenk * 0.18f; uc.a = 0.15f;
            Serit sutun = Yeni(n, 0.92f, 0.016f, 0.068f, 0.006f, tel, uc, 3.6f, haleRenk * 0.65f);
            sutun.Supurme = 0.22f;
            for (int i = 0; i < n; i++)
                sutun.Yol[i] = mira + Vector3.up * Mathf.Lerp(0.15f, 4.4f, i / (float)(n - 1));

            Yildiz(p, 1.55f, 0.34f, anaRenk, haleRenk);
            Yildiz(p, 1.05f, 0.42f, Altin, haleRenk, 0.06f, 45f);
            Parla(p, new Color(anaRenk.r, anaRenk.g, anaRenk.b, 0.52f), 2.4f, 0.48f);
            KivilcimSac(p, Vector3.up * 1.4f, 14, anaRenk, 5.8f, 0.034f);
            KivilcimSac(p, Vector3.up * 1.8f, 10, Altin, 4.8f, 0.028f, 0.08f);
        }

        /// <summary>Evrim sonrası kahramanda kalıcı, abartısız yükseltme vurgusu (neon küre yok).</summary>
        public void EvrimAurasi(Vector3 omuz, Vector3 silahUc, Color anaRenk, Color haleRenk, float zaman)
        {
            float nabiz = 0.85f + 0.15f * Mathf.Sin(zaman * 3.6f);
            AnlikEkle(new Anlik { Yer = silahUc, Hale = new Color(anaRenk.r, anaRenk.g, anaRenk.b, 0.34f * nabiz), Cap = 0.52f * nabiz });
            if (OyuncuProfili.AzHareket) return;
            for (int i = 0; i < 2; i++)
            {
                float a = zaman * 2.1f + i * Mathf.PI;
                Vector3 p = omuz + new Vector3(Mathf.Cos(a) * 0.58f, Mathf.Sin(zaman * 2.8f + i * 2f) * 0.12f, Mathf.Sin(a) * 0.58f);
                AnlikEkle(new Anlik { Yer = p, Hale = new Color(haleRenk.r, haleRenk.g, haleRenk.b, 0.52f), Cap = 0.22f });
                AnlikEkle(new Anlik { Yer = p, Hale = new Color(anaRenk.r, anaRenk.g, anaRenk.b, 0.85f), Cap = 0.09f });
            }
        }

        // ---- Boss (Tokmak) ölümü ve ödül sandığı ----

        public void BossOlumPatlamasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.85f;
            ZeminHalkasi(yer, 4.6f, 0.72f, 0.110f, Altin, AltinHale, 0f);
            ZeminHalkasi(yer, 7.2f, 0.92f, 0.064f, BakirRenk, AltinHale, 0.09f);
            AltinSutun(yer);
            Yildiz(p, 2.35f, 0.40f, Altin, AltinHale);
            Yildiz(p, 1.65f, 0.46f, Color.white, AltinHale, 0.05f, 45f);
            Parla(p, new Color(2.0f, 1.55f, 0.65f, 0.72f), 3.8f, 0.52f);
            KivilcimSac(p, Vector3.up * 1.4f, 26, Altin, 7.4f, 0.044f);
            KivilcimSac(p, Vector3.up * 1.8f, 14, BakirRenk, 5.8f, 0.036f, 0.08f);
            for (int i = 0; i < 12; i++)
            {
                Vector3 d = Quaternion.Euler(0f, i * 30f + Random.Range(-10f, 10f), 0f) * Vector3.forward;
                KorBirak(yer + d * Random.Range(0.4f, 1.3f) + Vector3.up * 0.3f, d * Random.Range(0.6f, 1.8f) + Vector3.up * Random.Range(2.4f, 4.6f), 0.02f * i);
            }
        }

        public void BossSandikParlamasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.45f;
            AltinSutun(yer);
            ZeminHalkasi(yer, 1.9f, 0.55f, 0.042f, Altin, AltinHale, 0f);
            Yildiz(p, 1.05f, 0.30f, Altin, AltinHale);
            KivilcimSac(p, Vector3.up * 1.2f, 14, Altin, 4.6f, 0.028f);
            Parla(p, new Color(1.9f, 1.45f, 0.60f, 0.58f), 1.6f, 0.30f);
        }

        // ---- Dönen Fenerler (sıfır Point Light, sıfır ek çizici; yalnız sıcak altın-amber) ----

        private static readonly Color FenerAmber = new Color(1.95f, 1.48f, 0.48f);
        private static readonly Color FenerAmberHale = new Color(1.22f, 0.84f, 0.16f);

        public void DonenFenerIzi(Vector3 simdi, Vector3 onceki, int seviye, bool firlama)
        {
            float sev = Mathf.Clamp(seviye, 1, 3);
            float haleCap = (firlama ? 0.92f : 0.62f) + (sev - 1f) * 0.09f;
            AnlikEkle(new Anlik { Yer = simdi, Hale = new Color(FenerAmber.r, FenerAmber.g, FenerAmber.b, firlama ? 0.36f : 0.24f), Cap = haleCap });
            AnlikEkle(new Anlik { Yer = simdi, Hale = new Color(1.0f, 0.92f, 0.65f, 0.62f), Cap = 0.20f + sev * 0.025f });
            if (OyuncuProfili.AzHareket) return;
            float distKare = (simdi - onceki).sqrMagnitude;
            if (distKare > 0.0004f && distKare < 6f)
            {
                float en = (firlama ? 0.068f : 0.042f) + (sev - 1f) * 0.008f;
                float sure = firlama ? 0.18f : 0.12f;
                DuzIz(onceki, simdi, sure, en * 0.2f, en, en * 0.6f, FenerAmberHale, FenerAmber, 1.9f, FenerAmberHale);
            }
        }

        public void DonenFenerVurusu(Vector3 fenerYer, Vector3 hedefYer, bool guclu)
        {
            Vector3 p = hedefYer + Vector3.up * 0.55f;
            Yildiz(p, guclu ? 0.82f : 0.54f, 0.20f, FenerAmber, FenerAmberHale);
            KivilcimSac(p, (hedefYer - fenerYer).normalized, guclu ? 10 : 6, FenerAmber, guclu ? 4.8f : 3.4f, 0.026f);
            if (guclu) InceDalga(hedefYer, 1.25f, 0.28f, 0.036f, FenerAmber, FenerAmberHale);
            Parla(fenerYer, new Color(1.9f, 1.45f, 0.52f, guclu ? 0.56f : 0.38f), guclu ? 1.1f : 0.72f, 0.12f);
        }

        public void DonenFenerFirlamaHalkasi(Vector3 mira, float hedefYaricap)
        {
            ZeminHalkasi(mira, hedefYaricap, 0.58f, 0.062f, FenerAmber, FenerAmberHale, 0f);
            ZeminHalkasi(mira, hedefYaricap * 0.62f, 0.42f, 0.036f, Altin, FenerAmberHale, 0.05f);
            KivilcimSac(mira + Vector3.up * 0.75f, Vector3.up * 0.9f, 14, FenerAmber, 4.6f, 0.028f);
        }

        public void DonenFenerYukseltme(Vector3 mira, float yaricap, int adet)
        {
            ZeminHalkasi(mira, yaricap, 0.45f, 0.044f, FenerAmber, FenerAmberHale, 0f);
            Yildiz(mira + Vector3.up * 0.9f, 0.88f, 0.24f, FenerAmber, FenerAmberHale);
            KivilcimSac(mira + Vector3.up * 0.8f, Vector3.up * 0.8f, 6 + adet * 3, FenerAmber, 3.8f, 0.026f);
        }
    }
}
