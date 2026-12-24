using System.Collections.Generic;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Büyük haritada böcek gövdeleri yeniden kullanılır: doğuşta Instantiate, ölümde Destroy çalışmaz.
    /// Yalnız görünümü saklar; can, tür ve konum simülasyondan gelir.
    /// </summary>
    public sealed class DusmanHavuzu : MonoBehaviour
    {
        private readonly Dictionary<GameObject, Stack<Dusman3DKontrolcu>> _bos = new Dictionary<GameObject, Stack<Dusman3DKontrolcu>>();

        private TemasGolgeleri _golgeler;

        /// <summary>Hazırlık bittikten sonra havuzun yetmeyip yeni gövde açtığı sayı (kanıt aracı okur).</summary>
        public int Tasma { get; private set; }
        public int Uretilen { get; private set; }

        /// <summary>Koşu başlamadan gövdeleri açar; aynı prefab için tekrar çağrı yalnız eksiği tamamlar.</summary>
        public void Hazirla(GameObject prefab, int adet)
        {
            if (prefab == null) return;
            Stack<Dusman3DKontrolcu> y = Yigin(prefab);
            while (y.Count < adet) y.Push(Uret(prefab));
        }

        public Dusman3DKontrolcu Al(GameObject prefab, Vector3 yer)
        {
            Stack<Dusman3DKontrolcu> y = Yigin(prefab);
            Dusman3DKontrolcu k = null;
            while (y.Count > 0 && k == null) k = y.Pop();
            if (k == null) { k = Uret(prefab); Tasma++; }
            k.transform.SetPositionAndRotation(yer, Quaternion.identity);
            k.gameObject.SetActive(true);
            k.HavuzdanCik();
            return k;
        }

        /// <summary>Gövdeyi yerine koyar; havuzdan gelmeyen gövdede false döner.</summary>
        public bool Birak(Dusman3DKontrolcu k)
        {
            if (k == null || k.HavuzPrefab == null) return false;
            if (!k.gameObject.activeSelf) return true;
            k.gameObject.SetActive(false);
            Yigin(k.HavuzPrefab).Push(k);
            return true;
        }

        private Dusman3DKontrolcu Uret(GameObject prefab)
        {
            GameObject go = Instantiate(prefab, transform);
            if (!go.TryGetComponent(out Dusman3DKontrolcu k)) k = go.AddComponent<Dusman3DKontrolcu>();
            k.HavuzaBagla(this, prefab);
            if (_golgeler == null)
            {
                _golgeler = new GameObject("TemasGolgeleri").AddComponent<TemasGolgeleri>();
                _golgeler.transform.SetParent(transform.parent, false);
            }
            foreach (MeshRenderer r in go.GetComponentsInChildren<MeshRenderer>(true))
                if (r.name == "Sus_TemasGolge") _golgeler.Ekle(r);
            go.SetActive(false);
            Uretilen++;
            return k;
        }

        private Stack<Dusman3DKontrolcu> Yigin(GameObject prefab)
        {
            if (!_bos.TryGetValue(prefab, out Stack<Dusman3DKontrolcu> y)) _bos[prefab] = y = new Stack<Dusman3DKontrolcu>(32);
            return y;
        }
    }
}
