using UnityEngine;

namespace Glowbite.Sunum
{
    // Gerilim katmanı (Faz 3A): İntikam Böceği'nin közü ve zaferi, Gece Avcısı'nın gözleri ve izi. Aynı tek mesh'te çizilir.
    public sealed partial class VurusIsiklari
    {
        private static readonly Color Koz = new Color(1.90f, 0.62f, 0.22f);
        private static readonly Color KozHale = new Color(1.25f, 0.24f, 0.08f);
        private static readonly Color Gece = new Color(1.15f, 0.70f, 1.90f);
        private static readonly Color GeceHale = new Color(0.42f, 0.16f, 0.95f);

        /// <summary>İşaretli böceğin sırtındaki kızıl-altın hale.</summary>
        public void IntikamIsigi(Vector3 yer, float guc) =>
            AnlikEkle(new Anlik { Yer = yer, Hale = new Color(1.45f, 0.42f, 0.12f, 0.24f * guc), Cap = 1.7f });

        /// <summary>Kabuktan kalkan tek köz.</summary>
        public void IntikamKozu(Vector3 yer, float yaricap)
        {
            Vector2 d = Random.insideUnitCircle * yaricap;
            _kivilcim[_kSira] = new Kivilcim
            {
                Yer = yer + new Vector3(d.x, 0f, d.y), Hiz = Vector3.up * Random.Range(0.7f, 1.3f), Renk = Koz,
                Sure = Random.Range(0.5f, 0.85f), Boy = Random.Range(0.022f, 0.038f), Donus = Random.Range(0f, Mathf.PI * 2f), Yaprak = true
            };
            _kSira = (_kSira + 1) % KivilcimTavan;
        }

        /// <summary>İntikam alındı: kızıl yıldızdan altın dalga açılır, Mira'da ince ışık sütunu yükselir.</summary>
        public void IntikamZaferi(Vector3 yer, Vector3 mira)
        {
            Vector3 p = yer + Vector3.up * 0.65f;
            Yildiz(p, 1.55f, 0.26f, Koz, KozHale);
            InceDalga(yer, 1.5f, 0.32f, 0.050f, Koz, KozHale);
            Dalga(yer, Vector3.forward, 360f, 2.9f, 0.50f, 0.034f, Altin, AltinHale, 0.08f, 0.10f);
            Dikenler(p, Vector3.up * 0.5f, 9, 1.15f, Koz, KozHale);
            KivilcimSac(p, Vector3.up * 1.2f, 18, Koz, 6.0f, 0.034f);
            KivilcimSac(p, Vector3.up * 1.6f, 16, Altin, 4.4f, 0.030f, 0.08f);
            Parla(p, new Color(1.9f, 0.90f, 0.32f, 0.60f), 2.1f, 0.30f);
            AltinSutun(mira);
            Parla(mira + Vector3.up * 0.7f, new Color(1.7f, 1.25f, 0.50f, 0.34f), 1.1f, 0.34f, 0.10f);
            KivilcimSac(mira + Vector3.up * 0.4f, Vector3.up * 1.4f, 8, Altin, 1.8f, 0.022f, 0.12f);
        }

        /// <summary>Avcının iki gözü: uzaktan önce onlar görünür; dalışa gerilirken kızarır.</summary>
        public void AvciGozleri(Vector3 sag, Vector3 sol, float guc, bool saldiriyor)
        {
            Color dis = saldiriyor ? new Color(1.9f, 0.22f, 0.40f, 0.55f * guc) : new Color(0.95f, 0.45f, 1.9f, 0.50f * guc);
            Color ic = saldiriyor ? new Color(2f, 1.1f, 0.9f, 0.9f) : new Color(1.6f, 1.4f, 2f, 0.9f);
            AnlikEkle(new Anlik { Yer = sag, Hale = dis, Cap = 0.42f });
            AnlikEkle(new Anlik { Yer = sol, Hale = dis, Cap = 0.42f });
            AnlikEkle(new Anlik { Yer = sag, Hale = ic, Cap = 0.13f });
            AnlikEkle(new Anlik { Yer = sol, Hale = ic, Cap = 0.13f });
        }

        /// <summary>Kanat uçlarında asılı kalan soluk mor toz.</summary>
        public void AvciIzi(Vector3 sag, Vector3 sol)
        {
            for (int i = 0; i < 2; i++)
            {
                _kivilcim[_kSira] = new Kivilcim
                {
                    Yer = (i == 0 ? sag : sol) + Random.insideUnitSphere * 0.12f, Hiz = Vector3.up * Random.Range(-0.2f, 0.3f), Renk = GeceHale,
                    Sure = Random.Range(0.35f, 0.6f), Boy = Random.Range(0.026f, 0.046f), Donus = Random.Range(0f, Mathf.PI * 2f), Yaprak = true
                };
                _kSira = (_kSira + 1) % KivilcimTavan;
            }
        }

        /// <summary>Avcı dalışa geçti veya karanlığa çekildi: mor çakma ve savrulan toz.</summary>
        public void AvciSavrulmasi(Vector3 yer, Vector3 yon)
        {
            Vector3 p = yer + Vector3.up * 1.1f;
            Yildiz(p, 0.75f, 0.16f, Gece, GeceHale);
            KivilcimSac(p, yon * 1.3f, 12, Gece, 4.2f, 0.028f);
            Parla(p, new Color(0.70f, 0.30f, 1.6f, 0.50f), 1.3f, 0.20f);
        }
    }
}
