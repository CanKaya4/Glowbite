using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// GorselLab vitrin sahnesi: fener konisinin genel shader değerlerini yazar, altın tozu yükseltir.
    /// Oyun kuralı yoktur; yalnız görünüm.
    /// </summary>
    [ExecuteAlways]
    public sealed class GorselLabSahne : MonoBehaviour
    {
        [SerializeField] private Transform fener;
        [SerializeField] private float menzil = 7.5f;
        [SerializeField] private float yariAci = 33f;
        [SerializeField] private float guc = 1f;
        [SerializeField] private Transform[] zerreler = new Transform[0];
        [Tooltip("x: derinlik başlangıcı (z), y: yan başlangıcı (|x|), z: yoğunluk")]
        [SerializeField] private Vector3 derinSis = new Vector3(11.5f, 5.2f, 0.12f);
        [SerializeField] private Color derinRenk = new Color(0.016f, 0.034f, 0.040f);
        [Tooltip("Boş değilse sis bu nesneyle yürür: başlangıçlar ona göre ölçülür (büyük harita)")]
        [SerializeField] private Transform takip;

        private const float ZerreHizi = 0.22f, ZerreBoyu = 2.4f;
        private static readonly int FenerYerId = Shader.PropertyToID("_GBFenerYer");
        private static readonly int FenerYonId = Shader.PropertyToID("_GBFenerYon");
        private static readonly int SisId = Shader.PropertyToID("_GBDerinSis");
        private static readonly int SisRenkId = Shader.PropertyToID("_GBDerinRenk");
        private float[] _taban;

        /// <summary>İklim geçişi uzaktaki karanlığın rengini buradan değiştirir.</summary>
        public Color DerinRenk { set => derinRenk = value; }

        private void OnEnable()
        {
            if (Application.isPlaying)
            {
                Application.targetFrameRate = 60;
                _taban = new float[zerreler.Length];
                for (int i = 0; i < zerreler.Length; i++) _taban[i] = zerreler[i].position.y;
            }
            Uygula();
        }

        private void OnDisable()
        {
            Shader.SetGlobalVector(FenerYerId, Vector4.zero);
            Shader.SetGlobalVector(SisId, Vector4.zero);
        }

        private void LateUpdate()
        {
            Uygula();
            if (!Application.isPlaying || _taban == null) return;
            float alt = transform.position.y;
            for (int i = 0; i < zerreler.Length; i++)
            {
                Vector3 p = zerreler[i].position;
                p.y = alt + Mathf.Repeat(_taban[i] - alt + Time.time * ZerreHizi, ZerreBoyu);
                zerreler[i].position = p;
            }
        }

        public void Uygula()
        {
            Vector3 merkez = takip != null ? takip.position : Vector3.zero;
            Shader.SetGlobalVector(SisId, new Vector4(derinSis.x + merkez.z, derinSis.y, derinSis.z, merkez.x));
            Shader.SetGlobalColor(SisRenkId, derinRenk);
            if (fener == null) return;
            Vector3 p = fener.position, ileri = fener.forward;
            Shader.SetGlobalVector(FenerYerId, new Vector4(p.x, p.z, menzil, guc));
            Shader.SetGlobalVector(FenerYonId, new Vector4(ileri.x, ileri.z, yariAci * Mathf.Deg2Rad, 0f));
        }
    }
}
