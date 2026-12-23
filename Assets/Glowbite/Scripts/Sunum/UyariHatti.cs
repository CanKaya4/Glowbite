using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Yerde mercan hücum hattı (Boss Böcek ve Koşucu). Başlangıç, bitiş ve genişlik simülasyondan gelir:
    /// çizilen alan vurulan alandır.
    /// </summary>
    public sealed class UyariHatti : MonoBehaviour
    {
        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static Material _mat;

        private LineRenderer _alan, _dolgu;
        private float _yariGenislik;

        public static UyariHatti Olustur(string ad, Transform ebeveyn, float yariGenislik)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            var h = go.AddComponent<UyariHatti>();
            h._yariGenislik = yariGenislik;
            h._alan = h.Hat("HucumAlani", 0);
            h._dolgu = h.Hat("HucumDolgu", 1);
            h.Gizle();
            return h;
        }

        public void Guncelle(DusmanVarligi d)
        {
            bool acik = (d.SaldiriHazirliyor && d.HucumHazirligi) || d.Hucumda;
            _alan.enabled = acik;
            _dolgu.enabled = acik;
            if (!acik) return;

            float oran = d.SaldiriHazirliyor ? 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi)) : 1f;
            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * (d.SaldiriHazirliyor ? 14f : 4f));
            Vector3 bas = new Vector3(d.HucumBaslangic.X, 0.07f, d.HucumBaslangic.Y);
            Vector3 son = new Vector3(d.HedefNokta.X, 0.07f, d.HedefNokta.Y);
            Ciz(_alan, bas, son, _yariGenislik * 2f, Mercan, 0.32f + 0.12f * nabiz);
            Vector3 kalk = Vector3.up * 0.01f;
            Ciz(_dolgu, bas + kalk, Vector3.Lerp(bas, son, oran) + kalk, _yariGenislik * 2f * (0.25f + 0.55f * oran), Color.Lerp(Safran, Mercan, oran), 0.6f);
        }

        public void Gizle()
        {
            _alan.enabled = false;
            _dolgu.enabled = false;
        }

        private LineRenderer Hat(string ad, int sira)
        {
            if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default"));
            var go = new GameObject(ad);
            go.transform.SetParent(transform, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.alignment = LineAlignment.TransformZ;
            lr.numCapVertices = 12;
            lr.positionCount = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = _mat;
            lr.sortingOrder = sira;
            return lr;
        }

        private static void Ciz(LineRenderer lr, Vector3 bas, Vector3 son, float genislik, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.widthMultiplier = genislik;
            lr.SetPosition(0, bas);
            lr.SetPosition(1, son);
            lr.startColor = renk;
            lr.endColor = renk;
        }
    }
}
