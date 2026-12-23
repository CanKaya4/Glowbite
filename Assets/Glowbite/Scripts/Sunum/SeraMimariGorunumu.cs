using Glowbite.Simulasyon;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Cam sera kabuğu (duvar çerçeveleri, bordür, yürüyüş yolu, geçiş kemeri, dış fidelik)
    /// ve kuzey bölgesinin ışık tonu. Yalnız süs: çarpışma ve kural içermez.
    /// </summary>
    public sealed class SeraMimariGorunumu : MonoBehaviour
    {
        [SerializeField] private Material demirMat;
        [SerializeField] private Material pirincMat;
        [SerializeField] private Material camMat;
        [SerializeField] private Material isikMat;
        [SerializeField] private Material bordurMat;
        [SerializeField] private Material yolMat;
        [SerializeField] private Material yaprakMat;
        [SerializeField] private Light anaIsik;

        [Header("Kuzey Atmosferi")]
        [SerializeField] private Color kuzeyIsik = new Color(0.72f, 0.93f, 0.90f);
        [SerializeField] private Color kuzeyGok = new Color(0.24f, 0.50f, 0.50f);
        [SerializeField] private Color kuzeyUfuk = new Color(0.18f, 0.39f, 0.38f);

        private GameObject _kok;
        private Color _isik, _gok, _ufuk;
        private float _kuzeylik;

        public float Kuzeylik => _kuzeylik;

        public void Kur(float yariGenislik, float yariDerinlik, float bolgeZ)
        {
            _kuzeylik = 0f;
            if (_kok != null) { Isik(); return; }

            if (anaIsik != null) _isik = anaIsik.color;
            _gok = RenderSettings.ambientSkyColor;
            _ufuk = RenderSettings.ambientEquatorColor;

            _kok = new GameObject("SeraMimarisi");
            float x = yariGenislik + 0.45f;
            float z = yariDerinlik + 0.45f;

            Zemin(yariDerinlik);

            // Bordür: oynanış alanının kenarını tek bakışta okutur.
            foreach (float yon in new[] { -1f, 1f })
            {
                Kutu(bordurMat, new Vector3(yon * x, 0.12f, 0f), new Vector3(0.42f, 0.24f, z * 2f));
                Kutu(pirincMat, new Vector3(yon * (x - 0.2f), 0.26f, 0f), new Vector3(0.07f, 0.05f, z * 2f));
                CamDuvar(new Vector3(yon * (x + 0.08f), 0f, -z), new Vector3(yon * (x + 0.08f), 0f, z), 1.35f, 8);
            }
            CamDuvar(new Vector3(-x, 0f, z), new Vector3(x, 0f, z), 1.7f, 6);
            CamDuvar(new Vector3(-x, 0f, -z), new Vector3(x, 0f, -z), 0.7f, 6);

            Kemer(bolgeZ, 1.62f, 1.7f, 1.35f, 11);
            Kemer(z, 2.6f, 1.7f, 1.7f, 15);

            DisFidelik(z, 1f, x);
            DisFidelik(z, -1f, x);

            StaticBatchingUtility.Combine(_kok);
        }

        /// <summary>Oyuncu kuzeye geçtikçe sıcak fener ışığı serin, nemli fidelik tonuna döner.</summary>
        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            float hedef = sim.BolgeAcik
                ? Mathf.InverseLerp(sim.Sabitler.BolgeSinirY - 0.6f, sim.Sabitler.BolgeSinirY + 1.2f, sim.OyuncuKonum.Y)
                : 0f;
            float yeni = Mathf.MoveTowards(_kuzeylik, hedef, dt * 1.6f);
            if (Mathf.Approximately(yeni, _kuzeylik)) return;
            _kuzeylik = yeni;
            Isik();
        }

        private void Isik()
        {
            if (anaIsik != null) anaIsik.color = Color.Lerp(_isik, kuzeyIsik, _kuzeylik);
            RenderSettings.ambientSkyColor = Color.Lerp(_gok, kuzeyGok, _kuzeylik);
            RenderSettings.ambientEquatorColor = Color.Lerp(_ufuk, kuzeyUfuk, _kuzeylik);
        }

        // Yürüyüş yolu: güneyden kuzey kemerine uzanan taş şerit, iki yanında pirinç çizgi.
        private void Zemin(float yariDerinlik)
        {
            const float yariYol = 1.35f;
            float boy = yariDerinlik * 2f;
            int tas = Mathf.RoundToInt(boy / 1.1f);
            float adim = boy / tas;
            for (int i = 0; i < tas; i++)
            {
                float merkez = -yariDerinlik + adim * (i + 0.5f);
                float kayma = i % 2 == 0 ? 0.35f : -0.35f;
                Kutu(yolMat, new Vector3((-yariYol + kayma) * 0.5f, 0.005f, merkez), new Vector3(yariYol + kayma - 0.05f, 0.03f, adim - 0.07f));
                Kutu(yolMat, new Vector3((yariYol + kayma) * 0.5f, 0.005f, merkez), new Vector3(yariYol - kayma - 0.05f, 0.03f, adim - 0.07f));
            }
            foreach (float yon in new[] { -1f, 1f })
                Kutu(pirincMat, new Vector3(yon * (yariYol + 0.08f), 0.015f, 0f), new Vector3(0.09f, 0.04f, boy));
        }

        private void CamDuvar(Vector3 a, Vector3 b, float yukseklik, int bolme)
        {
            Vector3 yon = b - a;
            float boy = yon.magnitude;
            Quaternion donus = Quaternion.LookRotation(yon.normalized, Vector3.up);
            Vector3 orta = (a + b) * 0.5f;

            Kutu(demirMat, orta + Vector3.up * 0.18f, new Vector3(0.2f, 0.36f, boy), donus);
            Kutu(camMat, orta + Vector3.up * (0.36f + yukseklik * 0.5f), new Vector3(0.04f, yukseklik, boy), donus);
            Kutu(pirincMat, orta + Vector3.up * (0.36f + yukseklik), new Vector3(0.13f, 0.1f, boy), donus);
            Kutu(demirMat, orta + Vector3.up * (0.36f + yukseklik * 0.62f), new Vector3(0.07f, 0.05f, boy), donus);
            for (int i = 0; i <= bolme; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, i / (float)bolme);
                Kutu(demirMat, p + Vector3.up * (0.36f + yukseklik * 0.5f), new Vector3(0.16f, yukseklik + 0.08f, 0.16f));
                Parca(PrimitiveType.Sphere, pirincMat, p + Vector3.up * (0.48f + yukseklik), Vector3.one * 0.2f, Quaternion.identity);
            }
        }

        private void Kemer(float z, float yariAcik, float ayak, float yay, int parca)
        {
            foreach (float yon in new[] { -1f, 1f })
                Kutu(demirMat, new Vector3(yon * yariAcik, ayak * 0.5f, z), new Vector3(0.24f, ayak, 0.24f));

            Vector3 onceki = new Vector3(-yariAcik, ayak, z);
            for (int i = 1; i <= parca; i++)
            {
                float a = Mathf.PI * (1f - i / (float)parca);
                Vector3 nokta = new Vector3(Mathf.Cos(a) * yariAcik, ayak + Mathf.Sin(a) * yay, z);
                Vector3 ara = nokta - onceki;
                Kutu(pirincMat, (nokta + onceki) * 0.5f, new Vector3(0.16f, 0.16f, ara.magnitude + 0.05f),
                    Quaternion.LookRotation(ara.normalized, Vector3.forward));
                onceki = nokta;
            }
            // Kilit taşında asılı fener.
            Kutu(demirMat, new Vector3(0f, ayak + yay - 0.22f, z), new Vector3(0.04f, 0.4f, 0.04f));
            Parca(PrimitiveType.Sphere, isikMat, new Vector3(0f, ayak + yay - 0.52f, z), new Vector3(0.3f, 0.36f, 0.3f), Quaternion.identity);
        }

        // Duvarın ötesi boş taş kalmasın: yükseltilmiş toprak yatakları ve yaprak kümeleri.
        private void DisFidelik(float z, float yon, float x)
        {
            var rastgele = new System.Random(yon > 0f ? 17 : 29);
            float R() => (float)rastgele.NextDouble();

            for (int sira = 0; sira < 3; sira++)
            {
                float merkezZ = yon * (z + 1.6f + sira * 2.9f);
                foreach (float taraf in new[] { -1f, 1f })
                {
                    Vector3 merkez = new Vector3(taraf * (x * 0.55f), 0.18f, merkezZ);
                    Kutu(bordurMat, merkez, new Vector3(x * 0.82f, 0.36f, 1.7f));
                    Kutu(pirincMat, merkez + new Vector3(0f, 0.2f, -yon * 0.85f), new Vector3(x * 0.82f, 0.06f, 0.08f));
                    for (int i = 0; i < 9; i++)
                    {
                        Vector3 p = merkez + new Vector3((R() - 0.5f) * x * 0.7f, 0.28f + R() * 0.2f, (R() - 0.5f) * 1.1f);
                        float boyut = 0.45f + R() * 0.55f;
                        Parca(PrimitiveType.Sphere, yaprakMat, p, new Vector3(boyut, boyut * 0.62f, boyut),
                            Quaternion.Euler((R() - 0.5f) * 30f, R() * 360f, (R() - 0.5f) * 30f));
                        if (i % 4 == 1) Parca(PrimitiveType.Sphere, isikMat, p + Vector3.up * boyut * 0.38f, Vector3.one * 0.1f, Quaternion.identity);
                    }
                }
            }
        }

        private void Kutu(Material mat, Vector3 konum, Vector3 olcek) => Parca(PrimitiveType.Cube, mat, konum, olcek, Quaternion.identity);

        private void Kutu(Material mat, Vector3 konum, Vector3 olcek, Quaternion donus) => Parca(PrimitiveType.Cube, mat, konum, olcek, donus);

        private void Parca(PrimitiveType tip, Material mat, Vector3 konum, Vector3 olcek, Quaternion donus)
        {
            GameObject go = GameObject.CreatePrimitive(tip);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(_kok.transform, false);
            go.transform.SetPositionAndRotation(konum, donus);
            go.transform.localScale = olcek;
            MeshRenderer r = go.GetComponent<MeshRenderer>();
            if (mat != null) r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        private void OnDestroy()
        {
            if (_kok != null) Destroy(_kok);
        }
    }
}
