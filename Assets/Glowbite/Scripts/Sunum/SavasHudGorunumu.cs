using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İnce cam HUD'un hareketli parçaları: gecikmeli hasar izi, sınıf pasifinin ritim noktaları, jeneratör göstergesinin
    /// rengi ve ekranın dibine oturan deneyim şeridi. Can, sayaç ve dolum değerlerini yalnız okur.
    /// </summary>
    public sealed class SavasHudGorunumu : MonoBehaviour
    {
        private const float IzGecikme = 0.35f, IzEnAz = 0.45f, IzHiz = 5.5f, DusukCan = 0.30f;
        private const float DugumPatlama = 0.24f, SeritNabiz = 0.20f, SeritBoy = 10f, AsaHazirPayi = 0.82f;
        private static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color Mercan = new Color32(0xFF, 0x7A, 0x5E, 0xFF);
        private static readonly Color SicakBeyaz = new Color32(0xFF, 0xF4, 0xDC, 0xFF);
        private static readonly Color Amber = new Color32(0xFF, 0xA8, 0x3A, 0xFF);
        private static readonly Color Pirinc = new Color32(0xE3, 0xB2, 0x5C, 0xFF);
        private static readonly Color Altin = new Color32(0xFF, 0xDF, 0x8E, 0xFF);
        private static readonly Color Krem = new Color32(0xFC, 0xE7, 0xBE, 0xFF);

        [Header("Can")]
        [SerializeField] private Image canDolgu;
        [Tooltip("Can dolgusunun arkasında eriyen iz")]
        [SerializeField] private Image canIz;

        [Header("Sınıf ritmi")]
        [SerializeField] private RectTransform[] dugumler = System.Array.Empty<RectTransform>();
        [SerializeField] private Image[] dugumDolgu = System.Array.Empty<Image>();
        [SerializeField] private Image[] dugumIsik = System.Array.Empty<Image>();

        [Header("Jeneratör göstergesi")]
        [SerializeField] private Image yolDolgu;
        [SerializeField] private TMP_Text yolYazi;

        [Header("Deneyim şeridi")]
        [SerializeField] private RectTransform xpSerit;
        [SerializeField] private Image xpDolgu;
        [SerializeField] private RectTransform xpUc;
        [SerializeField] private RectTransform guvenliAlan;

        private float _can = 1f, _iz = 1f, _izBekle, _izYas;
        private int _boy = -1;
        private bool _hazir;
        private float _yolFaz, _patlama = 9f, _seritNabiz = 9f;
        private Vector2 _capaMin = new Vector2(-1f, -1f), _capaMax;
        private Vector2 _tuval;

        public void Sifirla()
        {
            _can = _iz = canDolgu.fillAmount;
            _izBekle = 0f;
            canIz.fillAmount = _iz;
            _hazir = false;
            _patlama = _seritNabiz = 9f;
        }

        /// <summary>Deneyim toplandı: şerit kısa süre kalınlaşır, taban çizgisi yerinden oynamaz.</summary>
        public void XpNabzi() => _seritNabiz = 0f;

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            RitimGuncelle(sim);
            bool kusatma = sim.KusatmaSuruyor;
            _yolFaz += Time.deltaTime * Mathf.Lerp(4f, 11f, sim.JeneratorSarjOrani);
            float nabiz = kusatma && !OyuncuProfili.AzHareket ? 0.5f + 0.5f * Mathf.Sin(_yolFaz) : 0f;
            yolDolgu.color = sim.SarjBekliyor ? Mercan : kusatma ? Color.Lerp(Amber, Altin, nabiz) : sim.SeferYolda ? Nane : Pirinc;
            yolYazi.color = sim.SarjBekliyor ? Mercan : Krem;
        }

        private void RitimGuncelle(DalgaSavasSimulasyonu sim)
        {
            int boy = Mathf.Min(sim.PasifBoyu, dugumler.Length);
            if (boy != _boy)
            {
                _boy = boy;
                for (int i = 0; i < dugumler.Length; i++) dugumler[i].gameObject.SetActive(i < boy);
            }
            if (boy == 0) return;
            float dolu = sim.PasifDolu;
            // Asada her küre zincirlenir: üç nokta kürenin dolumunu gösterir, hazırken hepsi parlar.
            bool asa = sim.Silah == SilahTuru.TohumAsasi;
            // Küre dolduğu an atılır; parıltı son anda başlar ki savaşta da görünsün.
            bool hazir = asa ? dolu >= boy * AsaHazirPayi : sim.SiradakiVurusGuclu;
            if (_hazir && !hazir) _patlama = 0f;
            _hazir = hazir;
            _patlama += Time.deltaTime;
            bool az = OyuncuProfili.AzHareket;
            float pat = az ? 0f : Mathf.Clamp01(1f - _patlama / DugumPatlama);
            float nefes = az ? 0.8f : 0.72f + 0.28f * Mathf.Sin(Time.time * 9f);
            for (int i = 0; i < boy; i++)
            {
                bool guclu = asa || i == boy - 1;
                float pay = Mathf.Clamp01(dolu - i);
                bool parla = hazir && guclu;
                Color c = Color.Lerp(Pirinc, SicakBeyaz, parla ? 0.75f : guclu ? pat : 0f);
                c.a = parla ? 1f : Mathf.Max(asa ? pay * 0.85f : pay, guclu ? pat : 0f);
                dugumDolgu[i].color = c;
                Color h = Altin;
                h.a = parla ? 0.85f * nefes : guclu ? pat : 0f;
                dugumIsik[i].color = h;
                float olcek = 1f + (guclu ? 0.55f * pat : 0f) + (parla && !az ? 0.10f * nefes : 0f);
                dugumler[i].localScale = new Vector3(olcek, olcek, 1f);
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            IzGuncelle(dt);
            SeritYerlestir();
            _seritNabiz += dt;
            float n = Mathf.Clamp01(1f - _seritNabiz / SeritNabiz);
            xpSerit.localScale = new Vector3(1f, 1f + (OyuncuProfili.AzHareket ? 0.25f : 0.9f) * n * n, 1f);
            float o = xpDolgu.fillAmount;
            bool uc = o > 0.01f;
            if (xpUc.gameObject.activeSelf != uc) xpUc.gameObject.SetActive(uc);
            xpUc.anchorMin = new Vector2(o, 0f);
            xpUc.anchorMax = new Vector2(o, 1f);
        }

        // Can düşünce kaybedilen parça 0,35 sn sıcak beyaz bekler, sonra ambere dönerek asıl çubuğa erir.
        private void IzGuncelle(float dt)
        {
            float can = canDolgu.fillAmount;
            if (can < _can - 0.0005f)
            {
                _izBekle = IzGecikme;
                _izYas = 0f;
            }
            _can = can;
            if (_iz <= can) _iz = can;
            else if (_izBekle > 0f) _izBekle -= dt;
            else
            {
                _izYas += dt;
                _iz = Mathf.Max(can, _iz - Mathf.Max(IzEnAz, (_iz - can) * IzHiz) * dt);
            }
            canIz.fillAmount = _iz;
            canIz.color = Color.Lerp(SicakBeyaz, Amber, Mathf.Clamp01(_izYas / 0.22f));
            float dusuk = Mathf.Clamp01((DusukCan - can) / 0.08f);
            canDolgu.color = Color.Lerp(Nane, Mercan, dusuk);
        }

        // Şerit güvenli alanın değil ekranın dibindedir; bilgi taşıyan rozet güvenli alanda kalır.
        private void SeritYerlestir()
        {
            var tuval = (RectTransform)guvenliAlan.parent;
            Vector2 boyut = tuval.rect.size;
            if (guvenliAlan.anchorMin == _capaMin && guvenliAlan.anchorMax == _capaMax && boyut == _tuval) return;
            _capaMin = guvenliAlan.anchorMin;
            _capaMax = guvenliAlan.anchorMax;
            _tuval = boyut;
            float alt = -_capaMin.y * boyut.y;
            xpSerit.offsetMin = new Vector2(-_capaMin.x * boyut.x, alt);
            xpSerit.offsetMax = new Vector2((1f - _capaMax.x) * boyut.x, alt + SeritBoy);
        }
    }
}
