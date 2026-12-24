using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Ölen böceğin geometrik kabuk kıymıkları ve Koşucu'nun ayak tozu. Sahnede tür başına tek parçacık sistemi vardır;
    /// Emit ile beslenir, ölüm başına nesne ayrılmaz. Sistemleri menü 23 kurar; alan boşsa efekt çizilmez.
    /// </summary>
    public sealed partial class SavasVfxYoneticisi
    {
        [Header("Kabuk kıymıkları ve ayak tozu (menü 23)")]
        [SerializeField] private ParticleSystem kiymikKoyu;
        [SerializeField] private ParticleSystem kiymikPirinc;
        [SerializeField] private ParticleSystem ayakTozu;

        private const int KoyuAdet = 9, PirincAdet = 3, BuyukCarpan = 2;

        /// <summary>Kıymıklar vuruş yönüne ağırlıklı saçılır, yere inerken küçülür.</summary>
        public void KabukDagilmasi(Vector3 konum, Vector3 itmeYonu, bool buyuk)
        {
            if (EfektKapali) return;
            itmeYonu.y = 0f;
            Vector3 yon = itmeYonu.sqrMagnitude > 0.0001f ? itmeYonu.normalized : Vector3.zero;
            int carpan = buyuk ? BuyukCarpan : 1;
            float az = OyuncuProfili.AzHareket ? 0.5f : 1f;
            float olcek = buyuk ? 1.5f : 1f;
            Sac(kiymikKoyu, Mathf.CeilToInt(KoyuAdet * carpan * az), konum, yon, 0.15f * olcek, 0.30f * olcek);
            Sac(kiymikPirinc, Mathf.CeilToInt(PirincAdet * carpan * az), konum, yon, 0.08f * olcek, 0.13f * olcek);
        }

        /// <summary>Türe göre dağılma: hafif gövde çok sayıda küçük ve hızlı, zırhlı gövde az oynak iri kıymık bırakır.</summary>
        public void KabukDagilmasi(Vector3 konum, Vector3 itmeYonu, DusmanTuru tur)
        {
            if (tur == DusmanTuru.Tokmak || tur == DusmanTuru.Anac) { KabukDagilmasi(konum, itmeYonu, true); return; }
            if (EfektKapali) return;
            itmeYonu.y = 0f;
            Vector3 yon = itmeYonu.sqrMagnitude > 0.0001f ? itmeYonu.normalized : Vector3.zero;
            bool agir = tur == DusmanTuru.Kabuk, hafif = tur == DusmanTuru.Bit || tur == DusmanTuru.Kazici || tur == DusmanTuru.KaranlikGuve;
            float az = OyuncuProfili.AzHareket ? 0.5f : 1f;
            float olcek = agir ? 1.75f : hafif ? 0.78f : 1f, hiz = agir ? 0.85f : hafif ? 1.55f : 1.2f;
            Sac(kiymikKoyu, Mathf.CeilToInt((agir ? 14 : hafif ? 15 : 11) * az), konum, yon, 0.15f * olcek, 0.30f * olcek, hiz);
            Sac(kiymikPirinc, Mathf.CeilToInt((agir ? 8 : 4) * az), konum, yon, 0.08f * olcek, 0.13f * olcek, hiz);
        }

        /// <summary>Mira'nın bastığı yerden kalkan ince arduvaz tozu.</summary>
        public void ArduvazTozu(Vector3 yer, Vector3 gidis)
        {
            if (EfektKapali || ayakTozu == null || OyuncuProfili.AzHareket) return;
            Vector3 geri = gidis.sqrMagnitude > 0.01f ? -gidis.normalized : Vector3.zero;
            var e = new ParticleSystem.EmitParams { startColor = new Color(0.56f, 0.60f, 0.68f, 0.42f) };
            for (int i = 0; i < 2; i++)
            {
                e.position = ZeminYuksekligi.Oturt(yer, 0.05f) + geri * 0.06f + new Vector3(Random.Range(-0.05f, 0.05f), 0f, Random.Range(-0.05f, 0.05f));
                e.velocity = geri * Random.Range(0.25f, 0.6f) + new Vector3(Random.Range(-0.18f, 0.18f), Random.Range(0.16f, 0.34f), Random.Range(-0.18f, 0.18f));
                e.startSize = Random.Range(0.09f, 0.17f);
                e.startLifetime = Random.Range(0.24f, 0.38f);
                ayakTozu.Emit(e, 1);
            }
        }

        private static void Sac(ParticleSystem ps, int adet, Vector3 konum, Vector3 yon, float enKucuk, float enBuyuk, float hiz = 1f)
        {
            if (ps == null) return;
            var e = new ParticleSystem.EmitParams();
            for (int i = 0; i < adet; i++)
            {
                float a = (i + Random.value) / adet * Mathf.PI * 2f;
                var dis = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                e.position = konum + dis * Random.Range(0.10f, 0.38f) + Vector3.up * Random.Range(0.35f, 0.80f);
                e.velocity = (dis * Random.Range(1.0f, 2.3f) + yon * Random.Range(0.8f, 2.4f)) * hiz + Vector3.up * Random.Range(1.6f, 3.6f);
                e.startSize = Random.Range(enKucuk, enBuyuk);
                e.startLifetime = Random.Range(0.55f, 0.85f);
                e.rotation3D = new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));
                e.angularVelocity3D = new Vector3(Random.Range(-420f, 420f), Random.Range(-420f, 420f), Random.Range(-420f, 420f));
                ps.Emit(e, 1);
            }
        }

        /// <summary>Koşucu'nun arkasında kalan küçük toz; hamlede biraz büyür.</summary>
        public void AyakTozu(Vector3 yer, bool hucum)
        {
            if (EfektKapali || ayakTozu == null || OyuncuProfili.AzHareket) return;
            var e = new ParticleSystem.EmitParams
            {
                position = yer + new Vector3(Random.Range(-0.12f, 0.12f), 0f, Random.Range(-0.12f, 0.12f)),
                velocity = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0.18f, 0.38f), Random.Range(-0.15f, 0.15f)),
                startSize = hucum ? Random.Range(0.36f, 0.52f) : Random.Range(0.22f, 0.34f),
                startLifetime = hucum ? 0.65f : 0.5f
            };
            ayakTozu.Emit(e, 1);
        }

        private void KabukTemizle()
        {
            if (kiymikKoyu != null) kiymikKoyu.Clear();
            if (kiymikPirinc != null) kiymikPirinc.Clear();
            if (ayakTozu != null) ayakTozu.Clear();
        }
    }
}
