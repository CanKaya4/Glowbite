using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Boss Böcek: kızıl kabuk tonu, yerde aura ve saldırı uyarıları.
    /// Uyarı şekli simülasyonun vurduğu alanla birebir aynıdır; kuralı değiştirmez.
    /// </summary>
    public sealed class BossBocekGorunumu : MonoBehaviour
    {
        public const float OlcekCarpani = 1.18f;

        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);

        private GameObject _uyariKok;
        private LineRenderer _hatAlani, _hatDolgu;
        private VfxHalka _darbeAlani, _darbeDolgu, _aura;
        private Material _cizgiMat;
        private float _darbeYaricap, _hatYariGenislik;

        public void Kur(SavasSabitleri sabitler, Material kabukMat)
        {
            _darbeYaricap = sabitler.BossDarbeYaricap;
            _hatYariGenislik = sabitler.BossHucumYariGenislik;

            if (kabukMat != null)
            {
                foreach (SkinnedMeshRenderer r in GetComponentsInChildren<SkinnedMeshRenderer>()) r.sharedMaterial = kabukMat;
            }

            // Aura bosstan bağımsız ölçeklenir: yarıçap dünya birimidir.
            _uyariKok = new GameObject("BossUyari");
            _aura = VfxHalka.Olustur("Aura", _uyariKok.transform);
            _darbeAlani = VfxHalka.Olustur("DarbeAlani", _uyariKok.transform);
            _darbeDolgu = VfxHalka.Olustur("DarbeDolgu", _uyariKok.transform);
            _cizgiMat = new Material(Shader.Find("Sprites/Default"));
            _hatAlani = Hat("HucumAlani", 0);
            _hatDolgu = Hat("HucumDolgu", 1);
            UyarilariGizle();

            Vector3 hedef = transform.localScale;
            transform.localScale = hedef * 0.4f;
            transform.DOScale(hedef, 0.45f).SetEase(Ease.OutBack);
        }

        public void Guncelle(DusmanVarligi d)
        {
            if (_uyariKok == null) return;

            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * (d.SaldiriHazirliyor ? 14f : 4f));
            _aura.transform.position = new Vector3(d.Konum.X, 0.04f, d.Konum.Y);
            // Toparlanmada aura safrana döner: açık sırt, saldırma zamanı.
            Color aura = d.ToparlanmaKalan > 0f ? Safran : Mercan;
            _aura.gameObject.SetActive(true);
            _aura.Ciz(d.Yaricap * 0.95f, d.Yaricap * 1.35f, 360f, Saydam(aura, 0f), Saydam(aura, 0.55f + 0.3f * nabiz), Saydam(aura, 0f));

            float oran = d.SaldiriHazirliyor ? 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi)) : 1f;
            bool darbe = d.SaldiriHazirliyor && !d.HucumHazirligi;
            _darbeAlani.gameObject.SetActive(darbe);
            _darbeDolgu.gameObject.SetActive(darbe);
            if (darbe)
            {
                Vector3 merkez = new Vector3(d.HedefNokta.X, 0.06f, d.HedefNokta.Y);
                _darbeAlani.transform.position = merkez;
                _darbeDolgu.transform.position = merkez + Vector3.up * 0.01f;
                _darbeAlani.Ciz(_darbeYaricap * 0.82f, _darbeYaricap, 360f, Saydam(Mercan, 0.16f), Saydam(Mercan, 0.95f), Saydam(Mercan, 0.6f));
                float r = _darbeYaricap * oran;
                _darbeDolgu.Ciz(0f, r, 360f, Saydam(Mercan, 0.3f), Saydam(Mercan, 0.45f), Saydam(Safran, 0.85f));
            }

            bool hucum = (d.SaldiriHazirliyor && d.HucumHazirligi) || d.Hucumda;
            _hatAlani.enabled = hucum;
            _hatDolgu.enabled = hucum;
            if (!hucum) return;

            Vector3 bas = new Vector3(d.HucumBaslangic.X, 0.07f, d.HucumBaslangic.Y);
            Vector3 son = new Vector3(d.HedefNokta.X, 0.07f, d.HedefNokta.Y);
            HatCiz(_hatAlani, bas, son, _hatYariGenislik * 2f, Saydam(Mercan, 0.32f + 0.12f * nabiz));
            HatCiz(_hatDolgu, bas + Vector3.up * 0.01f, Vector3.Lerp(bas, son, oran) + Vector3.up * 0.01f,
                _hatYariGenislik * 2f * (0.25f + 0.55f * oran), Saydam(Color.Lerp(Safran, Mercan, oran), 0.6f));
        }

        public void Gizle()
        {
            UyarilariGizle();
            if (_aura != null) _aura.gameObject.SetActive(false);
        }

        private void UyarilariGizle()
        {
            if (_uyariKok == null) return;
            _darbeAlani.gameObject.SetActive(false);
            _darbeDolgu.gameObject.SetActive(false);
            _hatAlani.enabled = false;
            _hatDolgu.enabled = false;
        }

        private LineRenderer Hat(string ad, int sira)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(_uyariKok.transform, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.alignment = LineAlignment.TransformZ;
            lr.numCapVertices = 12;
            lr.positionCount = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = _cizgiMat;
            lr.sortingOrder = sira;
            return lr;
        }

        private static void HatCiz(LineRenderer lr, Vector3 bas, Vector3 son, float genislik, Color renk)
        {
            lr.widthMultiplier = genislik;
            lr.SetPosition(0, bas);
            lr.SetPosition(1, son);
            lr.startColor = renk;
            lr.endColor = renk;
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void OnDestroy()
        {
            transform.DOKill();
            if (_uyariKok != null) Destroy(_uyariKok);
            if (_cizgiMat != null) Destroy(_cizgiMat);
        }
    }
}
