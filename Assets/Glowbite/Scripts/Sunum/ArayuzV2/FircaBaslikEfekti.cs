using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class FircaBaslikEfekti : MonoBehaviour
    {
        [SerializeField] private float yayYukseklik = 14f;
        [SerializeField] private float egimAciDerece = 3.2f;
        [SerializeField] private float olcekFarki = 0.035f;
        [SerializeField] private float nefesGenlik = 1.6f;
        [SerializeField] private float nefesHizi = 1.15f;

        private TextMeshProUGUI _metin;
        private bool _sonAzHareket;
        private bool _uygulaniyor;

        private static readonly float[] HarfEgim = { -3.6f, -1.8f, 0.4f, 2.1f, -1.4f, 1.8f, -2.2f, 2.8f };
        private static readonly float[] HarfY = { -0.55f, 0.25f, 0.85f, 0.3f, 0.1f, 0.55f, -0.05f, -0.5f };
        private static readonly float[] HarfOlcek = { 1.03f, 0.99f, 1.04f, 0.98f, 1.01f, 0.97f, 1.02f, 1.03f };

        private void OnEnable()
        {
            _metin = GetComponent<TextMeshProUGUI>();
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(MetinDegisti);
            Uygula(0f);
        }

        private void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(MetinDegisti);
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (OyuncuProfili.AzHareket)
            {
                if (!_sonAzHareket)
                {
                    _sonAzHareket = true;
                    Uygula(0f);
                }
                return;
            }

            _sonAzHareket = false;
            Uygula(Time.unscaledTime);
        }

        private void MetinDegisti(Object obj)
        {
            if (_uygulaniyor || obj != _metin)
            {
                return;
            }

            Uygula(Application.isPlaying && !OyuncuProfili.AzHareket ? Time.unscaledTime : 0f);
        }

        public void Uygula(float zamanSn)
        {
            if (_uygulaniyor)
            {
                return;
            }

            if (_metin == null)
            {
                _metin = GetComponent<TextMeshProUGUI>();
            }

            if (_metin == null)
            {
                return;
            }

            _uygulaniyor = true;
            try
            {
                _metin.ForceMeshUpdate();
                TMP_TextInfo info = _metin.textInfo;
                if (info == null || info.characterCount == 0)
                {
                    return;
                }

                int toplam = info.characterCount;
                for (int i = 0; i < toplam; i++)
                {
                    TMP_CharacterInfo ch = info.characterInfo[i];
                    if (!ch.isVisible)
                    {
                        continue;
                    }

                    int matIndeks = ch.materialReferenceIndex;
                    int vIndeks = ch.vertexIndex;
                    Vector3[] vertices = info.meshInfo[matIndeks].vertices;

                    Vector3 merkez = (vertices[vIndeks] + vertices[vIndeks + 2]) * 0.5f;

                    int k = i % HarfEgim.Length;
                    float egim = HarfEgim[k] * (egimAciDerece / 3.2f);
                    float tabanY = HarfY[k] * yayYukseklik;
                    float dalgaY = OyuncuProfili.AzHareket ? 0f : Mathf.Sin(zamanSn * nefesHizi + i * 0.55f) * nefesGenlik;
                    float olcek = Mathf.Lerp(1f, HarfOlcek[k], Mathf.Clamp01(olcekFarki / 0.035f));

                    Quaternion rot = Quaternion.Euler(0f, 0f, egim);
                    Vector3 ofset = new Vector3(0f, tabanY + dalgaY, 0f);

                    for (int v = 0; v < 4; v++)
                    {
                        Vector3 nokta = vertices[vIndeks + v] - merkez;
                        nokta *= olcek;
                        nokta = rot * nokta;
                        vertices[vIndeks + v] = merkez + nokta + ofset;
                    }
                }

                for (int m = 0; m < info.meshInfo.Length; m++)
                {
                    info.meshInfo[m].mesh.vertices = info.meshInfo[m].vertices;
                    _metin.UpdateGeometry(info.meshInfo[m].mesh, m);
                }
            }
            finally
            {
                _uygulaniyor = false;
            }
        }
    }
}
