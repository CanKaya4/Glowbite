using System;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Dışarıdan gelecek 3B modellerin tek bağlantı noktası. Boş yuva sahneyi bozmaz:
    /// duvar çizilmez, zemin/jeneratör/boss mevcut görünümle kalır. Kural ve çarpışma içermez.
    /// </summary>
    public sealed class ModelYuvalari : MonoBehaviour
    {
        [Header("Duvar: tek parça, pivot tabanın ortasında, uzunluk yerel X boyunca")]
        [SerializeField] private GameObject duvarPrefab;
        [SerializeField, Min(0.5f)] private float duvarParcaBoyu = 4f;
        [SerializeField] private Transform duvarYuvasi;

        [Header("Zemin: tüm arenayı kaplayan tek prefab, pivot merkezde")]
        [SerializeField] private GameObject zeminPrefab;
        [SerializeField] private Transform zeminYuvasi;
        [SerializeField] private GameObject mevcutZemin;

        [Header("Jeneratör ve Boss: pivot tabanda, ön yüz +Z")]
        [SerializeField] private GameObject jeneratorPrefab;
        [SerializeField] private GameObject bossPrefab;

        [Header("Kırmızı kasa ve böcek yuvası: pivot tabanda. Boşsa mevcut sandık/saksı yer tutucudur")]
        [SerializeField] private GameObject kasaPrefab;
        [SerializeField] private GameObject yuvaPrefab;

        [Header("Düşmanlar: pivot tabanda, ön yüz +Z. Boşsa mevcut böcek modeli yer tutucudur")]
        [SerializeField] private GameObject kosucuPrefab;
        [SerializeField] private GameObject kabukPrefab;
        [SerializeField] private GameObject tukurenPrefab;
        [SerializeField] private GameObject kaziciPrefab;
        [SerializeField] private GameObject anacPrefab;
        [SerializeField] private GameObject altinPrefab;
        [SerializeField] private GameObject avciPrefab;
        [SerializeField] private GameObject dikenliPrefab;
        [SerializeField] private GameObject guvePrefab;

        [Header("Tohum Yayı: pivot kabzada, namlu +Z. Boşsa İğne Tüfeği modeli yer tutucudur")]
        [SerializeField] private GameObject tohumYayiPrefab;
        [Header("Cep Kulesi: pivot tabanda. Boşsa mevcut fener modeli yer tutucudur")]
        [SerializeField] private GameObject cepKulesiPrefab;

        /// <summary>Bölüme özel model seti. Boş alan yukarıdaki varsayılanda kalır.</summary>
        [Serializable]
        private struct BolumTemasi
        {
            [Tooltip("bolgeler.json kimliği: R, A, I")] public string bolumId;
            public GameObject zeminPrefab;
            public GameObject duvarPrefab;
            public GameObject jeneratorPrefab;
            public GameObject bossPrefab;
        }

        [Header("Bölüm temaları")]
        [SerializeField] private BolumTemasi[] temalar = Array.Empty<BolumTemasi>();

        private bool _kuruldu;

        public GameObject JeneratorPrefab => jeneratorPrefab;
        public GameObject BossPrefab => bossPrefab;
        public GameObject KasaPrefab => kasaPrefab;
        public GameObject YuvaPrefab => yuvaPrefab;
        public GameObject KosucuPrefab => Dolu(kosucuPrefab);
        public GameObject KabukPrefab => Dolu(kabukPrefab);
        public GameObject TukurenPrefab => Dolu(tukurenPrefab);
        public GameObject KaziciPrefab => Dolu(kaziciPrefab);
        public GameObject AnacPrefab => Dolu(anacPrefab);
        public GameObject AltinPrefab => Dolu(altinPrefab);
        public GameObject AvciPrefab => Dolu(avciPrefab);
        public GameObject DikenliPrefab => Dolu(dikenliPrefab);
        public GameObject GuvePrefab => Dolu(guvePrefab);
        public GameObject TohumYayiPrefab => tohumYayiPrefab;
        public GameObject CepKulesiPrefab => cepKulesiPrefab;

        // Asset Store paketi bu PC'de yoksa prefab boş kabuk olarak yüklenir: görünmez düşman yerine yer tutucu kullanılır.
        private static GameObject Dolu(GameObject prefab)
        {
            if (prefab == null) return null;
            // Menü 23 prefab'a gölge ve kabuk çizgisi ekler; bunlar tek başına model sayılmaz.
            if (prefab.TryGetComponent(out Dusman3DKontrolcu k) && k.rendererlar != null && k.rendererlar.Length > 0)
            {
                foreach (Renderer r in k.rendererlar)
                    if (r is SkinnedMeshRenderer g ? g.sharedMesh != null : r != null) return prefab;
                return null;
            }
            foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true))
            {
                if (r is SkinnedMeshRenderer s ? s.sharedMesh != null : r is MeshRenderer) return prefab;
            }
            return null;
        }

        /// <summary>CevreKur'dan önce çağrılır. Bölüm sahne açılışında sabittir.</summary>
        public void TemaSec(string bolumId)
        {
            foreach (BolumTemasi t in temalar)
            {
                if (t.bolumId != bolumId) continue;
                if (t.zeminPrefab != null) zeminPrefab = t.zeminPrefab;
                if (t.duvarPrefab != null) duvarPrefab = t.duvarPrefab;
                if (t.jeneratorPrefab != null) jeneratorPrefab = t.jeneratorPrefab;
                if (t.bossPrefab != null) bossPrefab = t.bossPrefab;
            }
        }

        public void CevreKur(float yariGenislik, float yariDerinlik)
        {
            if (_kuruldu) return;
            _kuruldu = true;

            if (zeminPrefab != null)
            {
                Instantiate(zeminPrefab, zeminYuvasi, false);
                if (mevcutZemin != null) mevcutZemin.SetActive(false);
            }

            if (duvarPrefab == null) return;
            float x = yariGenislik + 0.45f;
            float z = yariDerinlik + 0.45f;
            Kenar(new Vector3(-x, 0f, z), new Vector3(x, 0f, z));
            Kenar(new Vector3(x, 0f, z), new Vector3(x, 0f, -z));
            Kenar(new Vector3(x, 0f, -z), new Vector3(-x, 0f, -z));
            Kenar(new Vector3(-x, 0f, -z), new Vector3(-x, 0f, z));
        }

        private void Kenar(Vector3 a, Vector3 b)
        {
            Vector3 yon = b - a;
            int adet = Mathf.Max(1, Mathf.RoundToInt(yon.magnitude / duvarParcaBoyu));
            Quaternion donus = Quaternion.FromToRotation(Vector3.right, yon.normalized);
            float olcek = yon.magnitude / (adet * duvarParcaBoyu);
            for (int i = 0; i < adet; i++)
            {
                GameObject p = Instantiate(duvarPrefab, duvarYuvasi, false);
                p.transform.SetPositionAndRotation(Vector3.Lerp(a, b, (i + 0.5f) / adet), donus * p.transform.rotation);
                Vector3 s = p.transform.localScale;
                p.transform.localScale = new Vector3(s.x * olcek, s.y, s.z);
            }
        }
    }
}
