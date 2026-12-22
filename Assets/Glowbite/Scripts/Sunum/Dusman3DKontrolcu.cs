using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class Dusman3DKontrolcu : MonoBehaviour
    {
        public Animator animator;
        public Renderer[] rendererlar;
        public GameObject uyariHalkasi;
        public Vector3 temelOlcek = Vector3.one;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private MaterialPropertyBlock _mpb;
        private float _hitstopKalan;
        private int _parlamaKare;
        private Vector3 _donmusKonum;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
        }

        public void DurumUygula(DusmanVarligi d, float dt)
        {
            if (_parlamaKare > 0)
            {
                _parlamaKare--;
                if (_parlamaKare <= 0) Parlama(0f);
            }

            if (_hitstopKalan > 0f)
            {
                _hitstopKalan -= dt;
                float tit = Mathf.Sin(Time.unscaledTime * 220f) * 0.06f;
                transform.position = _donmusKonum + Vector3.right * tit;
                return;
            }

            transform.position = new Vector3(d.Konum.X, 0f, d.Konum.Y);
            if (d.BakinisYon.UzunlukKare > 1e-4f)
            {
                Vector3 y = new Vector3(d.BakinisYon.X, 0f, d.BakinisYon.Y).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(y, Vector3.up), 1f - Mathf.Exp(-12f * dt));
            }

            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.SetFloat(SpeedHash, d.SaldiriHazirliyor ? 0f : 1f);
            }

            if (uyariHalkasi != null)
            {
                uyariHalkasi.SetActive(d.SaldiriHazirliyor);
                if (d.SaldiriHazirliyor)
                {
                    float cap = d.Tur == DusmanTuru.Tokmak ? 5.2f : 2.3f;
                    uyariHalkasi.transform.position = new Vector3(d.HedefNokta.X, 0.05f, d.HedefNokta.Y);
                    float oran = 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi));
                    uyariHalkasi.transform.localScale = Vector3.one * Mathf.Lerp(cap * 0.55f, cap, oran);
                }
            }
        }

        public void VurusTepkisi()
        {
            _donmusKonum = transform.position;
            _hitstopKalan = 0.035f; // 35 ms yerel hitstop
            _parlamaKare = 2; // 2 kare beyaz parlama
            Parlama(1f);

            transform.DOKill(true);
            transform.localScale = temelOlcek;
            transform.DOPunchScale(temelOlcek * 0.22f, 0.14f, 6, 0.6f);
        }

        private void Parlama(float miktar)
        {
            if (rendererlar == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            _mpb.SetColor(EmissionColorId, miktar > 0.5f ? new Color(2.2f, 2.0f, 1.8f) : Color.black);
            for (int i = 0; i < rendererlar.Length; i++)
            {
                if (rendererlar[i] != null) rendererlar[i].SetPropertyBlock(_mpb);
            }
        }
    }
}

