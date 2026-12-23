using System.Collections.Generic;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Paket VFX'lerinin (Free Slash, Hit Impact, Free Quick Effects, Cartoon FX, Zap) sahadaki kullanımı.
    /// Prefab'ları menü 16 üretir: ışık, bozulma, uzun duman ve yer lekesi çıkarılmıştır; çizim sırası uyarı
    /// çizgilerinin altındadır. Alan boşsa önceki çizgi efektlerine dönülür.
    /// </summary>
    public sealed partial class SavasVfxYoneticisi
    {
        [Header("Paket efektleri (menü 16)")]
        [SerializeField] private GameObject savurmaFx;
        [SerializeField] private GameObject isabetFx;
        [SerializeField] private GameObject agirIsabetFx;
        [SerializeField] private GameObject olumFx;
        [SerializeField] private GameObject namluFx;
        [SerializeField] private GameObject kalkanFx;
        [SerializeField] private GameObject patlamaFx;
        [SerializeField] private GameObject sokFx;
        [SerializeField] private GameObject kivilcimBakirFx;
        [SerializeField] private GameObject kivilcimBuzFx;
        [Tooltip("Menü 20: Tohum Asası ve Işık Kapanı.")]
        [SerializeField] private GameObject kivilcimYesilFx;

        private const int KopyaSiniri = 10;
        private const float SavurmaIcOran = 0.42f;
        private static readonly Color BuzRenk = new Color32(0x8F, 0xD0, 0xFF, 0xFF);

        private readonly EfektHavuzu _havuz = new EfektHavuzu(KopyaSiniri);
        private readonly Dictionary<int, Mesh> _savurmaMesh = new Dictionary<int, Mesh>(4);

        private bool EfektKapali => efektKatmani != null && !efektKatmani.activeSelf;

        /// <summary>Kılıç izi: dış kenarı menzil, açıklığı hasar açısıdır. Uç, savurmanın bittiği soldadır.</summary>
        private bool Savurma(Vector3 merkez, Vector3 yon, float yukseklik, float yaricap, float aci, Color renk)
        {
            if (savurmaFx == null) return false;
            yon.y = 0f;
            if (yon.sqrMagnitude < 0.0001f) yon = Vector3.forward;
            return _havuz.Oynat(savurmaFx, EfektEbeveyni(), new Vector3(merkez.x, yukseklik, merkez.z),
                Quaternion.LookRotation(yon.normalized), yaricap, 0.5f, renk, SavurmaMesh(aci));
        }

        public void IsabetEfekti(Vector3 konum, bool agir)
        {
            if (EfektKapali) return;
            _havuz.Oynat(agir ? agirIsabetFx : isabetFx, EfektEbeveyni(), konum + Vector3.up * 0.6f,
                Quaternion.identity, 0.8f, 0.6f);
        }

        public void OlumEfekti(Vector3 konum, bool buyuk)
        {
            if (EfektKapali) return;
            _havuz.Oynat(olumFx, EfektEbeveyni(), konum + Vector3.up * 0.5f, Quaternion.identity, buyuk ? 1.15f : 0.55f, 0.9f);
        }

        public void NamluParlamasi(Vector3 namlu, Vector3 hedef)
        {
            if (EfektKapali) return;
            Vector3 yon = hedef - namlu;
            yon.y = 0f;
            if (yon.sqrMagnitude < 0.0001f) return;
            _havuz.Oynat(namluFx, EfektEbeveyni(), namlu, Quaternion.LookRotation(yon.normalized), 0.55f, 0.3f);
        }

        /// <summary>Kalkan yenilenince veya darbe emince kısa küre; süren kalkanı zemindeki halka gösterir.</summary>
        public void KalkanParlamasi(Vector3 mira)
        {
            if (EfektKapali) return;
            _havuz.Oynat(kalkanFx, EfektEbeveyni(), mira + Vector3.up * 0.8f, Quaternion.identity, 1f, 0.6f);
        }

        /// <summary>Patlama: prefab yarıçapı 1 birimdir, ölçek doğrudan hasar yarıçapıdır.</summary>
        public void Patlama(Vector3 konum, float yaricap)
        {
            if (EfektKapali) return;
            _havuz.Oynat(patlamaFx, EfektEbeveyni(), konum + Vector3.up * 0.35f, Quaternion.identity, yaricap, 0.8f);
        }

        public void SokDalgasi(Vector3 konum, float yaricap)
        {
            if (EfektKapali) return;
            _havuz.Oynat(sokFx, EfektEbeveyni(), konum + Vector3.up * 0.35f, Quaternion.identity, yaricap, 0.8f);
        }

        public void BakirKivilcim(Vector3 konum) => Kivilcim(kivilcimBakirFx, konum, 0.9f);

        /// <summary>Fener Tüfeği isabeti: küçük sarı ark.</summary>
        public void TufekKivilcimi(Vector3 konum) => Kivilcim(kivilcimBakirFx, konum, 0.5f);

        public void YesilKivilcim(Vector3 konum, float olcek) => Kivilcim(kivilcimYesilFx, konum, olcek);

        private void Kivilcim(GameObject fx, Vector3 konum, float olcek)
        {
            if (EfektKapali) return;
            _havuz.Oynat(fx, EfektEbeveyni(), konum, Quaternion.identity, olcek, 0.5f);
        }

        /// <summary>Kök Sarsıntısı: hasar yarıçapında tam çember savurma, merkezde yere yatık şok ve çemberde dört ark.</summary>
        public void Sarsinti(Vector3 mira, float yaricap)
        {
            if (EfektKapali) return;
            // Şokun kızıl gövdesi merkezde kalır: düşman uyarısıyla karışmaz.
            SokDalgasi(mira, yaricap * 0.45f);
            Savurma(mira, Vector3.forward, 0.4f, yaricap, 360f, BakirRenk);
            Savurma(mira, Vector3.back, 0.55f, yaricap * 0.66f, 360f, SafranRenk);
            int ark = OyuncuProfili.AzHareket ? 0 : 4;
            for (int i = 0; i < ark; i++)
                BakirKivilcim(mira + Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * (yaricap * 0.72f));
        }

        /// <summary>Yumruk izi: ilk iki vuruş dar ve ters yönlü, üçüncü itme yayının tamamıdır.</summary>
        public void YumrukYayi(Vector3 merkez, Vector3 yon, float yaricap, float aci, int adim)
        {
            if (EfektKapali) return;
            bool agir = adim >= 3;
            Savurma(merkez, yon, agir ? 0.6f : 0.8f, agir ? yaricap : yaricap * 0.85f, agir ? aci : 44f, agir ? BuzRenk : SafranRenk);
            if (agir) _havuz.Oynat(agirIsabetFx, EfektEbeveyni(), merkez + yon * (yaricap * 0.75f) + Vector3.up * 0.6f, Quaternion.identity, 1.1f, 0.6f);
        }

        public void BuzKivilcim(Vector3 konum)
        {
            if (EfektKapali) return;
            _havuz.Oynat(kivilcimBuzFx, EfektEbeveyni(), konum, Quaternion.identity, 0.6f, 0.5f);
        }

        /// <summary>Dış yarıçapı 1 olan yatay halka dilimi; UV düzeni paketteki savurma mesh'iyle aynıdır.</summary>
        private Mesh SavurmaMesh(float aci)
        {
            int anahtar = Mathf.RoundToInt(Mathf.Clamp(aci, 30f, 360f));
            if (_savurmaMesh.TryGetValue(anahtar, out Mesh m) && m != null) return m;

            const int Parca = 48;
            var kose = new Vector3[(Parca + 1) * 2];
            var uv = new Vector2[kose.Length];
            var normal = new Vector3[kose.Length];
            var ucgen = new int[Parca * 6];
            for (int i = 0; i <= Parca; i++)
            {
                float u = i / (float)Parca;
                float rad = (u - 0.5f) * anahtar * Mathf.Deg2Rad;
                var yon = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
                int v = i * 2;
                kose[v] = yon * SavurmaIcOran;
                kose[v + 1] = yon;
                uv[v] = new Vector2(u, 0f);
                uv[v + 1] = new Vector2(u, 0.8f);
                normal[v] = normal[v + 1] = Vector3.up;
                if (i == Parca) continue;
                int t = i * 6;
                ucgen[t] = v; ucgen[t + 1] = v + 1; ucgen[t + 2] = v + 2;
                ucgen[t + 3] = v + 1; ucgen[t + 4] = v + 3; ucgen[t + 5] = v + 2;
            }
            m = new Mesh { name = "Savurma_" + anahtar, vertices = kose, uv = uv, normals = normal, triangles = ucgen };
            m.RecalculateBounds();
            _savurmaMesh[anahtar] = m;
            return m;
        }

        private void OnDestroy()
        {
            foreach (Mesh m in _savurmaMesh.Values) if (m != null) Destroy(m);
            _savurmaMesh.Clear();
        }
    }
}
