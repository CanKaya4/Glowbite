using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Fener jeneratörü ve bölge kapısı. Kuralı değiştirmez; simülasyon durumunu gösterir.</summary>
    public sealed class BolgeJeneratorGorunumu : MonoBehaviour
    {
        [SerializeField] private Material pirincMat;
        [SerializeField] private Material camMat;
        [SerializeField] private Material isikMat;
        [SerializeField] private TMP_FontAsset font;

        private const int HalkaParca = 48;
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);

        private GameObject _kok;
        private Transform _jenerator;
        private Transform _cekirdek;
        private Transform _kapi;
        private LineRenderer _alanHalkasi;
        private LineRenderer _sarjHalkasi;
        private LineRenderer _kapiIsigi;
        private TextMeshPro _etiket;
        private Material _cizgiMat;
        private float _yaricap;
        private bool _acik;
        private int _sonYuzde = -1;

        /// <summary>Her koşu başında yeniden kurar.</summary>
        public void Kur(DalgaSavasSimulasyonu sim)
        {
            Temizle();
            _acik = false;
            _sonYuzde = -1;
            _yaricap = sim.Sabitler.JeneratorYaricap;
            if (_cizgiMat == null) _cizgiMat = new Material(Shader.Find("Sprites/Default"));

            _kok = new GameObject("BolgeJenerator");

            _jenerator = new GameObject("FenerJeneratoru").transform;
            _jenerator.SetParent(_kok.transform, false);
            _jenerator.position = new Vector3(sim.JeneratorKonum.X, 0f, sim.JeneratorKonum.Y);

            // Siluet: basamaklı pirinç taban, cam fanus, içte sıcak çekirdek, tepede pirinç kapak.
            Parca(PrimitiveType.Cylinder, _jenerator, pirincMat, new Vector3(0f, 0.07f, 0f), new Vector3(0.95f, 0.07f, 0.95f));
            Parca(PrimitiveType.Cylinder, _jenerator, pirincMat, new Vector3(0f, 0.22f, 0f), new Vector3(0.66f, 0.09f, 0.66f));
            _cekirdek = Parca(PrimitiveType.Sphere, _jenerator, isikMat, new Vector3(0f, 0.68f, 0f), Vector3.one * 0.26f);
            Parca(PrimitiveType.Sphere, _jenerator, camMat, new Vector3(0f, 0.68f, 0f), new Vector3(0.62f, 0.72f, 0.62f));
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                Parca(PrimitiveType.Cylinder, _jenerator, pirincMat,
                    new Vector3(Mathf.Cos(a) * 0.34f, 0.68f, Mathf.Sin(a) * 0.34f), new Vector3(0.06f, 0.4f, 0.06f));
            }
            Parca(PrimitiveType.Cylinder, _jenerator, pirincMat, new Vector3(0f, 1.11f, 0f), new Vector3(0.5f, 0.06f, 0.5f));
            Parca(PrimitiveType.Sphere, _jenerator, pirincMat, new Vector3(0f, 1.24f, 0f), Vector3.one * 0.18f);

            _alanHalkasi = Cizgi("AlanHalkasi", _jenerator, 0.06f);
            YayCiz(_alanHalkasi, _yaricap, 1f, 0.05f);
            Renklendir(_alanHalkasi, Safran, 0.35f);
            _sarjHalkasi = Cizgi("SarjHalkasi", _jenerator, 0.2f);
            Renklendir(_sarjHalkasi, Nane, 1f);
            _sarjHalkasi.positionCount = 0;

            var yazi = new GameObject("Etiket");
            yazi.transform.SetParent(_jenerator, false);
            yazi.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            if (Camera.main != null) yazi.transform.rotation = Camera.main.transform.rotation;
            _etiket = yazi.AddComponent<TextMeshPro>();
            if (font != null) _etiket.font = font;
            _etiket.fontSize = 3.4f;
            _etiket.fontStyle = FontStyles.Bold;
            _etiket.alignment = TextAlignmentOptions.Center;
            _etiket.color = Safran;
            _etiket.text = "FENERİ YAK";

            KapiKur(sim.Sabitler.BolgeSinirY, sim.ArenaYariGenislik);
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            if (_kok == null) return;

            float oran = sim.JeneratorSarjOrani;
            float nabiz = 1f + Mathf.Sin(Time.time * (sim.JeneratorUyandi ? 8f : 2.5f)) * 0.08f;
            _cekirdek.localScale = Vector3.one * (0.22f + 0.26f * oran) * nabiz;

            if (sim.JeneratorTamamlandi)
            {
                if (!_acik) Ac();
                return;
            }

            YayCiz(_sarjHalkasi, _yaricap * 0.82f, oran, 0.09f);
            int yuzde = Mathf.FloorToInt(oran * 100f);
            if (sim.JeneratorUyandi && yuzde != _sonYuzde)
            {
                _sonYuzde = yuzde;
                _etiket.SetText("FENER %{0}", yuzde);
            }
        }

        private void Ac()
        {
            _acik = true;
            _etiket.text = "KAPI AÇILDI";
            _etiket.color = Nane;
            _sarjHalkasi.positionCount = 0;
            Renklendir(_alanHalkasi, Nane, 0.25f);
            _jenerator.DOPunchScale(Vector3.one * 0.22f, 0.45f, 6, 0.6f);
            _kapiIsigi.enabled = false;
            _kapi.DOMoveY(-0.9f, 0.6f).SetEase(Ease.InBack);
        }

        private void KapiKur(float z, float yariGenislik)
        {
            _kapi = new GameObject("BolgeKapisi").transform;
            _kapi.SetParent(_kok.transform, false);
            _kapi.position = new Vector3(0f, 0f, z);

            const int direk = 7;
            for (int i = 0; i < direk; i++)
            {
                float x = Mathf.Lerp(-yariGenislik, yariGenislik, i / (float)(direk - 1));
                Parca(PrimitiveType.Cylinder, _kapi, pirincMat, new Vector3(x, 0.3f, 0f), new Vector3(0.16f, 0.3f, 0.16f));
                Parca(PrimitiveType.Sphere, _kapi, isikMat, new Vector3(x, 0.68f, 0f), Vector3.one * 0.16f);
            }

            _kapiIsigi = Cizgi("KapiIsigi", _kapi, 0.09f);
            _kapiIsigi.positionCount = 2;
            _kapiIsigi.SetPosition(0, new Vector3(-yariGenislik, 0.45f, 0f));
            _kapiIsigi.SetPosition(1, new Vector3(yariGenislik, 0.45f, 0f));
            Renklendir(_kapiIsigi, Mercan, 0.8f);
        }

        private static Transform Parca(PrimitiveType tip, Transform ebeveyn, Material mat, Vector3 konum, Vector3 olcek)
        {
            GameObject go = GameObject.CreatePrimitive(tip);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(ebeveyn, false);
            go.transform.localPosition = konum;
            go.transform.localScale = olcek;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go.transform;
        }

        private LineRenderer Cizgi(string ad, Transform ebeveyn, float genislik)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.widthMultiplier = genislik;
            lr.numCapVertices = 3;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = _cizgiMat;
            return lr;
        }

        private static void Renklendir(LineRenderer lr, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.startColor = renk;
            lr.endColor = renk;
        }

        private static void YayCiz(LineRenderer lr, float yaricap, float oran, float yukseklik)
        {
            int parca = oran <= 0f ? 0 : Mathf.Max(1, Mathf.CeilToInt(HalkaParca * oran));
            lr.positionCount = parca == 0 ? 0 : parca + 1;
            for (int i = 0; i <= parca && parca > 0; i++)
            {
                float a = (i / (float)parca) * oran * Mathf.PI * 2f;
                lr.SetPosition(i, new Vector3(Mathf.Sin(a) * yaricap, yukseklik, Mathf.Cos(a) * yaricap));
            }
        }

        private void Temizle()
        {
            if (_kok == null) return;
            if (_jenerator != null) _jenerator.DOKill();
            if (_kapi != null) _kapi.DOKill();
            _kok.SetActive(false);
            Destroy(_kok);
            _kok = null;
        }

        private void OnDestroy()
        {
            Temizle();
            if (_cizgiMat != null) Destroy(_cizgiMat);
        }
    }
}
