using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Havadaki asit damlaları. Atan düşman ölse de kilitli nokta ve damla düşene kadar görünür.</summary>
    public sealed class AsitDamlaGorunumu : MonoBehaviour
    {
        private static readonly Color Asit = ((Color)new Color32(0x9B, 0xE0, 0x3A, 0xFF)).linear;
        private const float YayYuksekligi = 2.6f;

        private sealed class Damla
        {
            public NoktaUyarisi Nokta;
            public VfxHalka Govde;
            public bool Goruldu;
        }

        private readonly Dictionary<int, Damla> _damlalar = new Dictionary<int, Damla>(8);
        private readonly List<int> _biten = new List<int>(8);

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            foreach (Damla g in _damlalar.Values) g.Goruldu = false;
            for (int i = 0; i < sim.Damlalar.Count; i++)
            {
                AsitDamlasi a = sim.Damlalar[i];
                if (!_damlalar.TryGetValue(a.Id, out Damla g))
                {
                    g = new Damla { Nokta = new NoktaUyarisi("AsitNoktasi"), Govde = VfxHalka.Olustur("AsitDamlasi", transform) };
                    g.Govde.Ciz(0f, 0.34f, 360f, Color.white, Saydam(Asit, 1f), Saydam(Asit, 0.4f));
                    _damlalar[a.Id] = g;
                }
                g.Goruldu = true;
                float oran = 1f - Mathf.Clamp01(a.Kalan / a.Sure);
                Vector3 bas = new Vector3(a.Baslangic.X, 0f, a.Baslangic.Y);
                Vector3 son = new Vector3(a.Hedef.X, 0f, a.Hedef.Y);
                g.Nokta.Goster(son, sim.Sabitler.TukurenDamlaYaricap, oran, bas);
                g.Govde.transform.position = Vector3.Lerp(bas, son, oran) + Vector3.up * (0.4f + YayYuksekligi * 4f * oran * (1f - oran));
            }

            _biten.Clear();
            foreach (KeyValuePair<int, Damla> kv in _damlalar) if (!kv.Value.Goruldu) _biten.Add(kv.Key);
            foreach (int id in _biten)
            {
                Sil(_damlalar[id]);
                _damlalar.Remove(id);
            }
        }

        public void Sicrama(Vector3 yer, float yaricap)
        {
            VfxHalka h = VfxHalka.Olustur("AsitSicrama", transform);
            h.transform.position = new Vector3(yer.x, 0.14f, yer.z);
            h.Ciz(yaricap * 0.3f, yaricap * 1.15f, 360f, Saydam(Asit, 0.3f), Saydam(Asit, 0.95f), Saydam(Asit, 0.2f));
            h.Oynat(0.35f, 0.25f);
        }

        public void Temizle()
        {
            foreach (Damla g in _damlalar.Values) Sil(g);
            _damlalar.Clear();
        }

        private static void Sil(Damla g)
        {
            g.Nokta.Yok();
            if (g.Govde != null) Destroy(g.Govde.gameObject);
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void OnDestroy() => Temizle();
    }
}
