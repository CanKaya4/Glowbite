using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Altın Ateşböceği'nin ışığı: gövdede nabız atan küçük hale, arkasında süzülen altın toz ve kaçışta karanlığa yükseliş.
    /// Işık <see cref="VurusIsiklari"/> mesh'inde çizilir; ek ışık kaynağı ve nesne yoktur. Kural içermez.
    /// </summary>
    public sealed class AltinBocekGorunumu : MonoBehaviour
    {
        private const float KacisSuresi = 0.75f, TozAraligi = 0.07f, GovdeYuksekligi = 0.62f;

        private float _toz, _kacis = -1f, _sonNabiz = 1f;
        private Vector3 _olcek, _yon;

        /// <summary>Kalan ömrün son saniyesinde nabız hızlanır: kaçmak üzere olduğu okunur.</summary>
        public void Guncelle(float omurKalan) => _sonNabiz = Mathf.Lerp(3.2f, 1f, Mathf.Clamp01(omurKalan - 0.4f));

        /// <summary>Süre doldu: geriye bakmadan yükselir, küçülür ve söner.</summary>
        public void Kac(Vector3 yon)
        {
            _kacis = 0f;
            _olcek = transform.localScale;
            yon.y = 0f;
            _yon = yon.sqrMagnitude > 0.001f ? yon.normalized : transform.forward;
            if (TryGetComponent(out Dusman3DKontrolcu k))
            {
                k.KosuBitti();
                if (k.temasGolgesi != null) k.temasGolgesi.gameObject.SetActive(false);
                k.enabled = false;
            }
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime, guc = 1f;
            if (_kacis >= 0f)
            {
                _kacis += dt;
                float u = Mathf.Clamp01(_kacis / KacisSuresi);
                transform.position += (_yon * 3.4f + Vector3.up * (1.2f + 5.5f * u)) * dt;
                transform.localScale = _olcek * (1f - u * u);
                guc = 1f - u;
                if (u >= 1f) { Destroy(gameObject); return; }
            }
            VurusIsiklari isik = VurusIsiklari.Aktif;
            if (isik == null || dt <= 0f) return;
            Vector3 p = transform.position + Vector3.up * GovdeYuksekligi;
            float dalga = OyuncuProfili.AzHareket ? 0.5f : 0.5f + 0.5f * Mathf.Sin(Time.time * 5.5f * _sonNabiz);
            isik.AltinIsigi(p, guc * (0.75f + 0.25f * dalga));
            _toz += dt;
            if (_toz < TozAraligi) return;
            _toz = 0f;
            isik.AltinToz(p - transform.forward * 0.25f);
        }
    }
}
