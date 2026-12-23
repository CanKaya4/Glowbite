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

        private bool _kuruldu;

        public GameObject JeneratorPrefab => jeneratorPrefab;
        public GameObject BossPrefab => bossPrefab;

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
