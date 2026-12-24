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

        // Halka mesh'i köşe rengini doğrusal okur; dönüştürülmezse mercan soluk pembe görünür.
        private static readonly Color Mercan = ((Color)new Color32(0xFF, 0x4F, 0x5A, 0xFF)).linear;
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);

        // Kademeli harita: uyarılar dolgusuz, ince ve yarı saydam çerçevedir.
        private static readonly Color Kizil = new Color(1f, 0.20f, 0.13f);
        private static readonly Color Amber = new Color(1f, 0.56f, 0.18f);
        private static bool Cerceve => !ZeminYuksekligi.Duz;

        private GameObject _uyariKok;
        private UyariHatti _hat;
        private VfxHalka _darbeAlani, _darbeDolgu, _aura;
        private VfxHalka _disBant, _disKenar, _cephe;
        private float _darbeYaricap, _icYaricap, _disYaricap;

        public void Kur(SavasSabitleri sabitler, Material kabukMat)
        {
            _darbeYaricap = sabitler.BossDarbeYaricap;
            _icYaricap = sabitler.HalkaIcYaricap;
            _disYaricap = sabitler.HalkaDisYaricap;

            if (kabukMat != null)
            {
                foreach (SkinnedMeshRenderer r in GetComponentsInChildren<SkinnedMeshRenderer>()) r.sharedMaterial = kabukMat;
            }

            // Aura bosstan bağımsız ölçeklenir: yarıçap dünya birimidir.
            _uyariKok = new GameObject("BossUyari");
            _aura = VfxHalka.Olustur("Aura", _uyariKok.transform);
            _darbeAlani = VfxHalka.Olustur("DarbeAlani", _uyariKok.transform);
            _darbeDolgu = VfxHalka.Olustur("DarbeDolgu", _uyariKok.transform);
            _disBant = VfxHalka.Olustur("DisBant", _uyariKok.transform);
            _disKenar = VfxHalka.Olustur("DisKenar", _uyariKok.transform);
            _cephe = VfxHalka.Olustur("DisCephe", _uyariKok.transform);
            _hat = UyariHatti.Olustur("HucumHatti", _uyariKok.transform, sabitler.BossHucumYariGenislik);
            UyarilariGizle();

            Vector3 hedef = transform.localScale;
            transform.localScale = hedef * 0.4f;
            transform.DOScale(hedef, 0.45f).SetEase(Ease.OutBack);
        }

        public void Guncelle(DusmanVarligi d)
        {
            if (_uyariKok == null) return;

            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * (d.SaldiriHazirliyor ? 14f : 4f));
            _aura.transform.position = ZeminYuksekligi.Yer(d.Konum, 0.04f);
            // Toparlanmada aura safrana döner: açık sırt, saldırma zamanı.
            Color aura = d.ToparlanmaKalan > 0f ? Safran : Mercan;
            _aura.gameObject.SetActive(true);
            if (Cerceve) IncecikHalka(_aura, d.Yaricap * 1.22f, 0.05f, d.ToparlanmaKalan > 0f ? Amber : Kizil, d.ToparlanmaKalan > 0f ? 0.55f + 0.25f * nabiz : 0.20f + 0.08f * nabiz);
            else _aura.Ciz(d.Yaricap * 0.95f, d.Yaricap * 1.35f, 360f, Saydam(aura, 0f), Saydam(aura, 0.55f + 0.3f * nabiz), Saydam(aura, 0f));

            float oran = d.SaldiriHazirliyor ? 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi)) : 1f;
            bool darbe = d.SaldiriHazirliyor && !d.HucumHazirligi && d.HalkaAsamasi <= HalkaAsamasi.Ic;
            float yaricap = d.HalkaAsamasi == HalkaAsamasi.Ic ? _icYaricap : _darbeYaricap;
            _darbeAlani.gameObject.SetActive(darbe);
            _darbeDolgu.gameObject.SetActive(darbe);
            if (darbe)
            {
                Vector3 merkez = ZeminYuksekligi.Yer(d.HedefNokta, 0.06f);
                _darbeAlani.transform.position = merkez;
                _darbeDolgu.transform.position = merkez + Vector3.up * 0.01f;
                if (Cerceve)
                {
                    IncecikHalka(_darbeAlani, yaricap, 0.10f, Color.Lerp(Amber, Kizil, 0.35f + 0.65f * oran), 0.62f + 0.24f * nabiz);
                    IncecikHalka(_darbeDolgu, Mathf.Lerp(0.3f, yaricap, oran), 0.06f, Amber, 0.50f);
                }
                else
                {
                    _darbeAlani.Ciz(yaricap * 0.86f, yaricap, 360f, Saydam(Mercan, 0.16f), Saydam(Mercan, 0.95f), Saydam(Mercan, 0.6f));
                    float r = yaricap * oran;
                    _darbeDolgu.Ciz(0f, r, 360f, Saydam(Mercan, 0.3f), Saydam(Mercan, 0.45f), Saydam(Safran, 0.85f));
                }
            }

            DisHalkaCiz(d, oran);
            _hat.Guncelle(d);
        }

        // Dış halka: iki mercan kenar arasındaki bant dolar, sonra parlak cephe içten dışa yürür. İç çember boş kalır: güvenli yer.
        private void DisHalkaCiz(DusmanVarligi d, float oran)
        {
            bool uyari = d.HalkaAsamasi == HalkaAsamasi.DisUyari;
            bool yayilma = d.HalkaAsamasi == HalkaAsamasi.DisYayilma;
            _disBant.gameObject.SetActive(uyari);
            _disKenar.gameObject.SetActive(uyari || yayilma);
            _cephe.gameObject.SetActive(uyari || yayilma);
            if (!uyari && !yayilma) return;

            Vector3 merkez = ZeminYuksekligi.Yer(d.HedefNokta, 0.06f);
            _disKenar.transform.position = merkez;
            if (Cerceve)
            {
                float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * 14f);
                IncecikHalka(_disKenar, _disYaricap, 0.12f, Kizil, 0.60f + 0.20f * nabiz);
                _cephe.transform.position = merkez + Vector3.up * 0.02f;
                if (uyari)
                {
                    IncecikHalka(_cephe, _icYaricap + 0.12f, 0.10f, Kizil, 0.60f + 0.20f * nabiz);
                    _disBant.transform.position = merkez + Vector3.up * 0.01f;
                    IncecikHalka(_disBant, Mathf.Lerp(_icYaricap + 0.3f, _disYaricap, oran), 0.07f, Amber, 0.50f);
                    return;
                }
                float on = Mathf.Max(_icYaricap + 0.1f, d.HalkaCephesi);
                _cephe.Ciz(Mathf.Max(_icYaricap, on - 0.75f), on, 360f, Saydam(Kizil, 0f), Saydam(Kizil, 0.42f), Saydam(Amber, 0.95f));
                return;
            }
            _disKenar.Ciz(_disYaricap - 0.22f, _disYaricap, 360f, Saydam(Mercan, 0.2f), Saydam(Mercan, 1f), Saydam(Mercan, 0.8f));
            _cephe.transform.position = merkez + Vector3.up * 0.02f;
            if (uyari)
            {
                _cephe.Ciz(_icYaricap, _icYaricap + 0.24f, 360f, Saydam(Mercan, 1f), Saydam(Mercan, 1f), Saydam(Mercan, 0.2f));
                _disBant.transform.position = merkez + Vector3.up * 0.01f;
                _disBant.Ciz(_icYaricap, Mathf.Lerp(_icYaricap + 0.3f, _disYaricap, oran), 360f, Saydam(Mercan, 0.16f), Saydam(Mercan, 0.26f), Saydam(Mercan, 0.4f));
                return;
            }
            float cephe = Mathf.Max(_icYaricap + 0.1f, d.HalkaCephesi);
            _cephe.Ciz(Mathf.Max(_icYaricap, cephe - 1.6f), cephe, 360f, Saydam(Mercan, 0f), Saydam(Mercan, 0.85f), new Color(1f, 0.95f, 0.85f, 1f));
        }

        // Parlak çizgi halkanın dış sınırındadır; içe doğru kısa ve sönük bir hale bırakır.
        internal static void IncecikHalka(VfxHalka h, float yaricap, float en, Color renk, float saydamlik) =>
            h.Ciz(yaricap - en * 2.6f, yaricap, 360f, Saydam(renk, 0f), Saydam(renk, saydamlik), Saydam(renk, saydamlik));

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
            _disBant.gameObject.SetActive(false);
            _disKenar.gameObject.SetActive(false);
            _cephe.gameObject.SetActive(false);
            _hat.Gizle();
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
        }
    }
}
