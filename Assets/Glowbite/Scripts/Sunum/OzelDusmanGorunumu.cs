using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Tüküren, Kazıcı, Dikenli ve Anaç'ın hazırlık hareketleri. Kuralı değiştirmez; simülasyonu gösterir.
    /// Model yuvası boşken mevcut böcek yer tutucudur; ayak halkasının rengi türü ayırır.
    /// </summary>
    public sealed class OzelDusmanGorunumu : MonoBehaviour
    {
        private static readonly Color Asit = ((Color)new Color32(0x9B, 0xE0, 0x3A, 0xFF)).linear;
        private static readonly Color Toprak = ((Color)new Color32(0x8A, 0x5A, 0x3B, 0xFF)).linear;
        private static readonly Color Murdum = ((Color)new Color32(0xB0, 0x5C, 0xE0, 0xFF)).linear;
        private static readonly Color Mercan = ((Color)new Color32(0xFF, 0x4F, 0x5A, 0xFF)).linear;

        private SavasSabitleri _s;
        private Dusman3DKontrolcu _k;
        private GameObject _kok;
        private VfxHalka _iz, _etki, _catlak;
        private NoktaUyarisi _nokta;
        private Renderer[] _model;
        private bool _yerTutucu, _gomulu, _sisti;

        public void Kur(Dusman3DKontrolcu kontrolcu, DusmanTuru tur, SavasSabitleri sabitler, bool yerTutucu)
        {
            _k = kontrolcu;
            _s = sabitler;
            _yerTutucu = yerTutucu;
            _model = GetComponentsInChildren<Renderer>();
            // Uyarı halkaları dünya birimindedir: düşmanın ölçeğinden bağımsız ayrı kökte durur.
            _kok = new GameObject(tur + "Uyari");
            _iz = VfxHalka.Olustur("Iz", _kok.transform);
            _etki = VfxHalka.Olustur("Etki", _kok.transform);
            _catlak = VfxHalka.Olustur("Catlak", _kok.transform);
            _etki.gameObject.SetActive(false);
            _catlak.gameObject.SetActive(false);
            if (tur != DusmanTuru.Anac) _nokta = new NoktaUyarisi(tur + "Nokta");
        }

        public void Guncelle(DusmanVarligi d)
        {
            if (_kok == null) return;
            Vector3 yer = ZeminYuksekligi.Yer(d.Konum);
            float oran = d.SaldiriHazirliyor ? 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi)) : 0f;

            Color renk = d.Tur == DusmanTuru.Tukuren ? Asit : d.Tur == DusmanTuru.Kazici ? Toprak : Murdum;
            bool iz = _yerTutucu && !d.Gomulu;
            _iz.gameObject.SetActive(iz);
            if (iz)
            {
                _iz.transform.position = yer + Vector3.up * 0.035f;
                _iz.Ciz(d.Yaricap * 0.9f, d.Yaricap * 1.3f, 360f, Saydam(renk, 0f), Saydam(renk, 0.85f), Saydam(renk, 0f));
            }

            switch (d.Tur)
            {
                case DusmanTuru.Tukuren: Tukuren(d, yer, oran); break;
                case DusmanTuru.Kazici: Kazici(d, yer, oran); break;
                case DusmanTuru.Anac: Anac(d, yer, oran); break;
                case DusmanTuru.Dikenli: Dikenli(d, yer, oran); break;
            }
        }

        // Şişen, parlayan gövde; yerde oyuncuyu izleyen hedef noktası ve geliş yönü.
        private void Tukuren(DusmanVarligi d, Vector3 yer, float oran)
        {
            bool hazir = d.SaldiriHazirliyor;
            VurusIsiklari isiklar = VurusIsiklari.Aktif;
            _etki.gameObject.SetActive(hazir && isiklar == null);
            if (hazir && isiklar != null) isiklar.AsitDolumu(yer + Vector3.up * 0.55f, oran);
            Sisir(hazir, 1f + 0.35f * oran + 0.05f * Mathf.Sin(Time.time * 30f) * oran);
            if (!hazir)
            {
                _nokta.Gizle();
                return;
            }
            if (isiklar == null)
            {
                _etki.transform.position = yer + Vector3.up * 0.5f;
                float r = Mathf.Lerp(0.5f, 1.05f, oran);
                _etki.Ciz(0f, r, 360f, Saydam(Asit, 0.55f * oran), Saydam(Asit, 0.45f + 0.5f * oran), Saydam(Asit, 0f));
            }
            _nokta.Goster(ZeminYuksekligi.Yer(d.HedefNokta), _s.TukurenDamlaYaricap, oran, yer);
        }

        // Gömülüyken model görünmez: yerde kabaran, titreyen toprak. Kilitte mercan halka.
        private void Kazici(DusmanVarligi d, Vector3 yer, float oran)
        {
            ModelGoster(!d.Gomulu);
            _etki.gameObject.SetActive(d.Gomulu);
            _catlak.gameObject.SetActive(d.Gomulu);
            if (!d.Gomulu)
            {
                _nokta.Gizle();
                return;
            }
            Vector3 tumsek = d.SaldiriHazirliyor ? ZeminYuksekligi.Yer(d.HedefNokta) : yer;
            float t = Time.time;
            Vector3 titre = new Vector3(Mathf.Sin(t * 41f), 0f, Mathf.Cos(t * 37f)) * (0.03f + 0.07f * oran);
            float r = 0.6f + 0.45f * oran;
            _etki.transform.position = tumsek + titre + Vector3.up * 0.09f;
            _etki.Ciz(0f, r, 360f, Saydam(Toprak, 1f), Saydam(Toprak, 0.95f), Saydam(Toprak, 0.1f));
            _catlak.transform.position = tumsek + Vector3.up * 0.1f;
            _catlak.transform.rotation = Quaternion.Euler(0f, t * 110f, 0f);
            _catlak.Ciz(r * 1.05f, r * 1.35f, 210f, Saydam(Toprak, 0f), Saydam(Toprak, 0.9f), Saydam(Toprak, 0f));
            if (d.SaldiriHazirliyor) _nokta.Goster(tumsek, _s.KaziciHalkaYaricap, oran);
            else _nokta.Gizle();
        }

        // Yeraltındayken yalnız yürüyen toprak; kilitte ince kızıl halka ve içinde sıçrayan parçacıklar. Dolu daire çizilmez.
        private void Dikenli(DusmanVarligi d, Vector3 yer, float oran)
        {
            ModelGoster(!d.Gomulu);
            if (!d.Gomulu || !d.SaldiriHazirliyor) _nokta.Gizle();
            if (!d.Gomulu) return;
            Vector3 nokta = d.SaldiriHazirliyor ? ZeminYuksekligi.Yer(d.HedefNokta) : yer;
            if (d.SaldiriHazirliyor) _nokta.Goster(nokta, _s.DikenliYaricap, oran, null, true);
            _toz += Time.deltaTime;
            if (_toz < (d.SaldiriHazirliyor ? Mathf.Lerp(0.075f, 0.035f, oran) : 0.10f)) return;
            _toz = 0f;
            VurusIsiklari.Aktif?.ToprakTitremesi(nokta, d.SaldiriHazirliyor ? _s.DikenliYaricap * 0.75f : 0.30f, d.SaldiriHazirliyor ? 3 : 2);
            if (_k.efekt != null && ++_tozSira % 3 == 0) _k.efekt.AyakTozu(nokta + Vector3.up * 0.06f, d.SaldiriHazirliyor);
        }

        private float _toz;
        private int _tozSira;

        // Üç ayrı titreşim: her birinde gövde atar ve bir halka dışa yürür.
        private void Anac(DusmanVarligi d, Vector3 yer, float oran)
        {
            bool hazir = d.SaldiriHazirliyor;
            _etki.gameObject.SetActive(hazir);
            if (!hazir)
            {
                Sisir(false, 1f);
                return;
            }
            float adim = Mathf.Repeat(oran * _s.AnacTitresim, 1f);
            float atim = adim < 0.4f ? Mathf.Sin(adim / 0.4f * Mathf.PI) : 0f;
            Sisir(true, 1f + 0.3f * atim + 0.1f * oran);
            _etki.transform.position = yer + Vector3.up * 0.08f;
            float r = Mathf.Lerp(d.Yaricap, d.Yaricap * 2.8f, adim);
            _etki.Ciz(r * 0.75f, r, 360f, Saydam(Mercan, 0f), Saydam(Mercan, 1f - adim), Saydam(Mercan, 0f));
        }

        private void Sisir(bool acik, float carpan)
        {
            // Ölçeği Dusman3DKontrolcu yazar: şişme ile vuruş ezilmesi çarpışmaz, birleşir.
            if (acik || _sisti) _k.SismeAyarla(acik ? carpan : 1f);
            _sisti = acik;
        }

        private void ModelGoster(bool gorunur)
        {
            if (_gomulu == !gorunur) return;
            _gomulu = !gorunur;
            foreach (Renderer r in _model) if (r != null) r.enabled = gorunur;
            if (_k.temasGolgesi != null) _k.temasGolgesi.gameObject.SetActive(gorunur);
        }

        /// <summary>Havuzdan çıkan gövde: uyarı kökü yeniden açılır, gömülü kalan model görünür olur.</summary>
        public void Ac()
        {
            _kok.SetActive(true);
            _etki.gameObject.SetActive(false);
            _catlak.gameObject.SetActive(false);
            _nokta?.Gizle();
            ModelGoster(true);
            _sisti = false;
        }

        public void Gizle()
        {
            if (_kok == null) return;
            _kok.SetActive(false);
            _nokta?.Gizle();
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void OnDestroy()
        {
            if (_kok != null) Destroy(_kok);
            _nokta?.Yok();
        }
    }
}
