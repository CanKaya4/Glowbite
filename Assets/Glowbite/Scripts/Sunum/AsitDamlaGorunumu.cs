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
            // Yalın efekt dili: dolu disk yerine parlak çekirdek (VurusIsiklari) ve incelen kuyruk.
            public TrailRenderer Kuyruk;
            public Vector3 Onceki;
            public bool Goruldu;
        }

        private Material _kuyrukMat;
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
                    g = new Damla { Nokta = new NoktaUyarisi("AsitNoktasi") };
                    if (VurusIsiklari.Aktif != null) g.Kuyruk = KuyrukKur(VurusIsiklari.Aktif, ZeminYuksekligi.Yer(a.Baslangic, 0.4f));
                    else
                    {
                        g.Govde = VfxHalka.Olustur("AsitDamlasi", transform);
                        g.Govde.Ciz(0f, 0.34f, 360f, Color.white, Saydam(Asit, 1f), Saydam(Asit, 0.4f));
                    }
                    _damlalar[a.Id] = g;
                }
                g.Goruldu = true;
                float oran = 1f - Mathf.Clamp01(a.Kalan / a.Sure);
                Vector3 bas = ZeminYuksekligi.Yer(a.Baslangic);
                Vector3 son = ZeminYuksekligi.Yer(a.Hedef);
                g.Nokta.Goster(son, sim.Sabitler.TukurenDamlaYaricap, oran, bas);
                Vector3 yer = Vector3.Lerp(bas, son, oran) + Vector3.up * (0.4f + YayYuksekligi * 4f * oran * (1f - oran));
                if (g.Govde != null) g.Govde.transform.position = yer;
                if (g.Kuyruk == null) continue;
                g.Kuyruk.transform.position = yer;
                VurusIsiklari.Aktif?.AsitMermisi(yer, yer - g.Onceki, 1f + 0.12f * Mathf.Sin(oran * 40f));
                g.Onceki = yer;
            }

            _biten.Clear();
            foreach (KeyValuePair<int, Damla> kv in _damlalar) if (!kv.Value.Goruldu) _biten.Add(kv.Key);
            foreach (int id in _biten)
            {
                Sil(_damlalar[id]);
                _damlalar.Remove(id);
            }
        }

        private TrailRenderer KuyrukKur(VurusIsiklari isiklar, Vector3 yer)
        {
            if (_kuyrukMat == null)
            {
                _kuyrukMat = new Material(isiklar.Isik);
                _kuyrukMat.SetColor("_BaseColor", new Color(0.80f, 1.60f, 0.10f, 1f));
            }
            var go = new GameObject("AsitKuyrugu");
            go.transform.SetParent(transform, false);
            go.transform.position = yer;
            return YetenekGorunumu.Kuyruk(go, _kuyrukMat, 0.30f, 0.30f, 0.8f);
        }

        public void Sicrama(Vector3 yer, float yaricap)
        {
            if (VurusIsiklari.Aktif != null)
            {
                VurusIsiklari.Aktif.AsitSicramasi(ZeminYuksekligi.Oturt(yer), yaricap);
                return;
            }
            VfxHalka h = VfxHalka.Olustur("AsitSicrama", transform);
            h.transform.position = ZeminYuksekligi.Oturt(yer, 0.14f);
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
            if (g.Kuyruk != null) Destroy(g.Kuyruk.gameObject);
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void OnDestroy()
        {
            Temizle();
            if (_kuyrukMat != null) Destroy(_kuyrukMat);
        }
    }
}
