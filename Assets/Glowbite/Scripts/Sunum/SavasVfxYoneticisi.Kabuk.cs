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

        private static void Sac(ParticleSystem ps, int adet, Vector3 konum, Vector3 yon, float enKucuk, float enBuyuk)
        {
            if (ps == null) return;
            var e = new ParticleSystem.EmitParams();
            for (int i = 0; i < adet; i++)
            {
                float a = (i + Random.value) / adet * Mathf.PI * 2f;
                var dis = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                e.position = konum + dis * Random.Range(0.10f, 0.38f) + Vector3.up * Random.Range(0.35f, 0.80f);
                e.velocity = dis * Random.Range(1.0f, 2.3f) + yon * Random.Range(0.8f, 2.4f) + Vector3.up * Random.Range(1.6f, 3.6f);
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
