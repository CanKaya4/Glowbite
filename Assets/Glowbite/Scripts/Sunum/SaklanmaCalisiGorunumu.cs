using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Saklanma çalıları: girince hışırdar, dolmaya yakın titrer, beklemede çöküp solar ve süre doldukça toparlanır.
    /// Halka, ikon veya sayaç yoktur; durum çalının kendisinden okunur. Kural simülasyondadır.
    /// </summary>
    public sealed class SaklanmaCalisiGorunumu : MonoBehaviour
    {
        [Tooltip("SektorHaritasi.Calilar ile aynı sıra")]
        [SerializeField] private Transform[] kumeler = System.Array.Empty<Transform>();

        private const float HisirtiSuresi = 0.55f, HisirtiDerece = 7f, UyariSuresi = 1.5f, SolukBoy = 0.84f, GecisHizi = 5f;
        private static readonly int UstId = Shader.PropertyToID("_BaseColor"), YanId = Shader.PropertyToID("_YanRenk"),
            KenarId = Shader.PropertyToID("_KenarGuc"), LosId = Shader.PropertyToID("_LosTaban");

        private struct Parca { public Renderer Cizici; public Color Ust, Yan; public float Kenar, Los; }

        private Parca[][] _parcalar;
        private float[] _doluluk, _yazilan, _hisirti;
        private MaterialPropertyBlock _blok;

        private void Awake()
        {
            int n = kumeler.Length;
            _parcalar = new Parca[n][];
            _doluluk = new float[n];
            _yazilan = new float[n];
            _hisirti = new float[n];
            _blok = new MaterialPropertyBlock();
            for (int i = 0; i < n; i++)
            {
                Renderer[] rs = kumeler[i].GetComponentsInChildren<Renderer>();
                _parcalar[i] = new Parca[rs.Length];
                for (int k = 0; k < rs.Length; k++)
                {
                    Material m = rs[k].sharedMaterial;
                    _parcalar[i][k] = new Parca { Cizici = rs[k], Ust = m.GetColor(UstId), Yan = m.GetColor(YanId), Kenar = m.GetFloat(KenarId), Los = m.GetFloat(LosId) };
                }
                _doluluk[i] = _yazilan[i] = 1f;
            }
        }

        /// <summary>Girişte, çıkışta ve yeniden dolunca kısa yaprak sallanması.</summary>
        public void Hisirda(int caliId)
        {
            int i = caliId - 1;
            if (i >= 0 && i < _hisirti.Length) _hisirti[i] = HisirtiSuresi;
        }

        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            bool sakin = OyuncuProfili.AzHareket;
            for (int i = 0; i < kumeler.Length && i < sim.Calilar.Count; i++)
            {
                SaklanmaCalisi c = sim.Calilar[i];
                // Beklemenin başında tam çökük, sonunda dolu: kalan süre boydan ve renkten okunur.
                float hedef = c.BeklemeKalan > 0f ? 0.55f * (1f - c.BeklemeKalan / sim.Sabitler.CaliBekleme) : 1f;
                _doluluk[i] = Mathf.MoveTowards(_doluluk[i], hedef, GecisHizi * dt);
                if (_hisirti[i] > 0f) _hisirti[i] = Mathf.Max(0f, _hisirti[i] - dt);

                float salla = _hisirti[i] / HisirtiSuresi;
                if (sim.GizliCali == c) salla = Mathf.Max(salla, 0.55f * Mathf.InverseLerp(UyariSuresi, 0f, sim.GizliKalan));
                if (sakin) salla *= 0.3f;
                float aci = salla * HisirtiDerece * Mathf.Sin(Time.time * 34f);
                kumeler[i].localRotation = Quaternion.Euler(aci, 0f, aci * 0.7f);
                float boy = Mathf.Lerp(SolukBoy, 1f, _doluluk[i]) * (1f + 0.05f * salla);
                kumeler[i].localScale = new Vector3(Mathf.Lerp(0.95f, 1f, _doluluk[i]), boy, Mathf.Lerp(0.95f, 1f, _doluluk[i]));

                if (Mathf.Abs(_yazilan[i] - _doluluk[i]) < 0.004f && (_doluluk[i] < 1f || _yazilan[i] >= 1f)) continue;
                _yazilan[i] = _doluluk[i];
                RenkYaz(_parcalar[i], _doluluk[i]);
            }
        }

        private void RenkYaz(Parca[] parcalar, float d)
        {
            for (int k = 0; k < parcalar.Length; k++)
            {
                Parca p = parcalar[k];
                if (d >= 1f) { p.Cizici.SetPropertyBlock(null); continue; }
                _blok.SetColor(UstId, Soluk(p.Ust, d));
                _blok.SetColor(YanId, Soluk(p.Yan, d));
                _blok.SetFloat(KenarId, p.Kenar * d);
                _blok.SetFloat(LosId, p.Los * Mathf.Lerp(0.45f, 1f, d));
                p.Cizici.SetPropertyBlock(_blok);
            }
        }

        private static Color Soluk(Color c, float d)
        {
            float g = c.grayscale;
            return Color.Lerp(new Color(g * 0.72f, g * 0.66f, g * 0.30f, c.a), c, 0.25f + 0.75f * d);
        }
    }
}
