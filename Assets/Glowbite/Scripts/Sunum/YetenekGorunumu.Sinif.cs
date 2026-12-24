using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Dört sınıfın sahadaki izleri: elektrikli tüfek atışı, seken tohum küresi, kök sarmaşığı, sarsıntı ve hücum izi.
    /// Küre ve sarmaşık simülasyon durumundan okunur, nesneleri havuzdan döner.
    /// </summary>
    public sealed partial class YetenekGorunumu
    {
        private const int SarmasikNokta = 26;
        private const float KureYukseklik = 0.75f;

        private static readonly Color SafranAcik = new Color32(0xFF, 0xD9, 0x6B, 0xFF);

        private sealed class KureGorsel
        {
            public int Id;
            public Transform Kok;
            public TrailRenderer Iz, Sarmal;
            public Transform SarmalKok;
            public Vector3 Onceki, Dalga;
            public float Yas;
            public Vector3 Sapma;
            public bool Goruldu;
        }

        private sealed class Sarmasik
        {
            public int Id;
            public LineRenderer Cizgi;
            public float Boy;
            public bool Goruldu;
        }

        private static Material _tohumMat;
        private Material _kuyrukMat, _sarmalMat;

        private readonly List<KureGorsel> _kureler = new List<KureGorsel>(8);
        private readonly Stack<KureGorsel> _bosKureler = new Stack<KureGorsel>(8);
        private readonly List<Sarmasik> _sarmasiklar = new List<Sarmasik>(24);
        private readonly Stack<Sarmasik> _bosSarmasiklar = new Stack<Sarmasik>(24);
        private Vector3 _sonNamlu;
        // Bağımsız nişan haritası: mermi ve ek ok atış ekseninden ayrılmaz.
        private bool _eksenAtis;

        /// <summary>Küre hedefe değip söndü: çarpma efekti buradan istenir.</summary>
        public event Action<Vector3> KureSondu;

        private void SinifTemizle()
        {
            _kureler.Clear();
            _bosKureler.Clear();
            _sarmasiklar.Clear();
            _bosSarmasiklar.Clear();
        }

        // ---- Olaylar ----

        private void SinifOlayi(in DalgaOlayi o, Vector3 namlu, Vector3 bas, Vector3 hedef)
        {
            switch (o.Tur)
            {
                case DalgaOlayTuru.AtesEdildi:
                    // Yalın efekt dilinde atışı VurusIsiklari.Ark çizer.
                    if (VurusIsiklari.Aktif != null) break;
                    Simsek(namlu, hedef + Vector3.up * 0.55f, SafranAcik, 0.15f);
                    break;

                case DalgaOlayTuru.KureFirlatildi:
                    _sonNamlu = namlu;
                    break;

                case DalgaOlayTuru.KureSekti:
                    if (VurusIsiklari.Aktif == null) Dalga(bas, 0.75f, 0.2f, Yaprak, 0.26f, 0.3f, 0.2f);
                    break;

                case DalgaOlayTuru.SkilKullanildi:
                    // Kök Sarsıntısı'nın yere yatık şok halkasını SavasVfxYoneticisi oynatır.
                    if ((SkilTuru)o.HedefId == SkilTuru.IsikKapani) KapanIzi(bas, hedef);
                    else if ((SkilTuru)o.HedefId == SkilTuru.ParlakHucum) HucumIzi(bas, hedef);
                    break;
            }
        }

        private void KapanIzi(Vector3 bas, Vector3 uc)
        {
            // Yalın dilde kök ve arkları VurusIsiklari çizer.
            if (VurusIsiklari.Aktif != null) return;
            Vector3 yon = uc - bas;
            int adet = OyuncuProfili.AzHareket ? 2 : 5;
            for (int i = 0; i < adet; i++)
            {
                Quaternion q = Quaternion.AngleAxis(Mathf.Lerp(-26f, 26f, i / (adet - 1f)), Vector3.up);
                Simsek(bas + Vector3.up * 0.5f, bas + q * yon * 0.86f + Vector3.up * 0.12f, Yaprak, 0.2f);
            }
        }

        private void HucumIzi(Vector3 bas, Vector3 son)
        {
            Vector3 fark = son - bas;
            if (fark.sqrMagnitude < 0.04f || VurusIsiklari.Aktif != null) return;
            Vector3 y = Vector3.up * (ZeminY + 0.01f);
            Vector3 yan = Vector3.Cross(Vector3.up, fark.normalized) * (Skiller.HucumYariGenislik * 0.7f);
            float ucus = fark.magnitude / Skiller.HucumHizi;
            IzEkle(bas + y, son + y, Saydam(Buz, 0.55f), Skiller.HucumYariGenislik * 1.6f, 0.55f, ucus, OkEgrisi, true);
            IzEkle(bas + yan + Vector3.up * 0.5f, son + yan * 0.4f + Vector3.up * 0.5f, Krem, 0.12f, 0.4f, ucus, OkEgrisi);
            IzEkle(bas - yan + Vector3.up * 0.5f, son - yan * 0.4f + Vector3.up * 0.5f, Krem, 0.12f, 0.4f, ucus, OkEgrisi);
            IzEkle(bas + Vector3.up * 0.9f, son + Vector3.up * 0.9f, Buz, 0.34f, 0.42f, ucus, OkEgrisi);
            Dalga(bas, 1.1f, 0.2f, Buz, 0.3f, 0.3f, 0.2f);
        }

        // ---- Süren durum ----

        private void SinifEsitle(DalgaSavasSimulasyonu sim)
        {
            _eksenAtis = sim.BagimsizNisan;
            KureEsitle(sim);
            SarmasikEsitle(sim);
        }

        private void KureEsitle(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < _kureler.Count; i++) _kureler[i].Goruldu = false;
            float dt = Time.deltaTime;
            for (int n = 0; n < sim.Kureler.Count; n++)
            {
                TohumKuresi k = sim.Kureler[n];
                Vector3 yer = Yer(k.Konum) + Vector3.up * KureYukseklik;
                KureGorsel g = null;
                for (int i = 0; i < _kureler.Count; i++) if (_kureler[i].Id == k.Id) { g = _kureler[i]; break; }
                if (g == null)
                {
                    g = _bosKureler.Count > 0 ? _bosKureler.Pop() : VurusIsiklari.Aktif != null ? MermiKur(VurusIsiklari.Aktif, sim.SinifPasifi) : KureKur();
                    g.Id = k.Id;
                    // Küre asanın ucundan çıkar, kısa sürede simülasyon hattına oturur.
                    g.Sapma = _sonNamlu - yer;
                    g.Kok.position = yer + g.Sapma;
                    g.Kok.gameObject.SetActive(true);
                    g.Iz.Clear();
                    g.Yas = 0f;
                    g.Dalga = Vector3.zero;
                    g.Onceki = g.Kok.position;
                    if (g.Sarmal != null)
                    {
                        g.SarmalKok.localPosition = Vector3.zero;
                        g.Sarmal.Clear();
                    }
                    _kureler.Add(g);
                }
                g.Goruldu = true;
                g.Sapma *= Mathf.Exp(-14f * dt);
                if (g.Sarmal != null) MermiUcur(g, k, yer, dt, sim.SinifPasifi);
                else g.Kok.position = yer + g.Sapma;
            }
            for (int i = _kureler.Count - 1; i >= 0; i--)
            {
                KureGorsel g = _kureler[i];
                if (g.Goruldu) continue;
                Vector3 son = g.Kok.position;
                g.Kok.gameObject.SetActive(false);
                _kureler.RemoveAt(i);
                _bosKureler.Push(g);
                KureSondu?.Invoke(ZeminYuksekligi.Oturt(son));
            }
        }

        // Simülasyon hattı düzdür; çizim onun çevresinde hafifçe dalgalanır ve hedefe varırken hatta oturur.
        private void MermiUcur(KureGorsel g, TohumKuresi k, Vector3 yer, float dt, bool buyu)
        {
            g.Yas += dt;
            Vector3 hedef = Yer(k.HedefKonum) + Vector3.up * KureYukseklik;
            Vector3 kalan = hedef - yer;
            kalan.y = 0f;
            float uzak = kalan.magnitude;
            Vector3 yon = uzak > 0.05f ? kalan / uzak : g.Kok.forward, yan = new Vector3(yon.z, 0f, -yon.x);
            float zarf = Mathf.Clamp01(g.Yas * 12f) * Mathf.Clamp01((uzak - 0.35f) / 1.2f) * (_eksenAtis ? 0f : OyuncuProfili.AzHareket ? 0.35f : 1f);
            float taraf = (k.Id & 1) == 0 ? 1f : -1f;
            Vector3 dalga = yan * (Mathf.Sin(g.Yas * 21f) * 0.15f * taraf) + Vector3.up * (Mathf.Sin(g.Yas * 15f + 1.1f) * 0.07f);
            g.Dalga = Vector3.Lerp(g.Dalga, dalga * zarf, 1f - Mathf.Exp(-40f * dt));
            Vector3 p = yer + g.Sapma + g.Dalga, hiz = p - g.Onceki;
            g.Onceki = p;
            if (hiz.sqrMagnitude > 1e-6f) g.Kok.rotation = Quaternion.LookRotation(hiz);
            g.Kok.position = p;
            // İkinci ince kuyruk birincinin çevresinde helezon çizer.
            float a = g.Yas * 34f * taraf;
            g.SarmalKok.localPosition = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.10f;
            float nabiz = 1f + 0.16f * Mathf.Sin(g.Yas * 46f);
            if (buyu) VurusIsiklari.Aktif?.BuyuMermisi(p, g.Kok.forward, nabiz, g.Yas);
            else VurusIsiklari.Aktif?.TohumMermisi(p, g.Kok.forward, nabiz);
        }

        private KureGorsel MermiKur(VurusIsiklari isiklar, bool buyu)
        {
            if (_kuyrukMat == null)
            {
                _kuyrukMat = new Material(isiklar.Isik);
                _kuyrukMat.SetColor("_BaseColor", buyu ? new Color(1.35f, 0.42f, 1.60f, 1f) : new Color(0.72f, 1.75f, 0.42f, 1f));
                _sarmalMat = new Material(isiklar.Isik);
                _sarmalMat.SetColor("_BaseColor", new Color(1.85f, 1.55f, 0.70f, 1f));
            }
            var kok = new GameObject("TohumMermisi").transform;
            kok.SetParent(transform, false);
            var sarmal = new GameObject("Sarmal").transform;
            sarmal.SetParent(kok, false);
            return new KureGorsel { Kok = kok, SarmalKok = sarmal, Iz = Kuyruk(kok.gameObject, _kuyrukMat, 0.20f, buyu ? 0.30f : 0.19f, 0.85f), Sarmal = Kuyruk(sarmal.gameObject, _sarmalMat, 0.26f, buyu ? 0.075f : 0.055f, 0.8f) };
        }

        /// <summary>Başta dolgun, sona doğru incelerek sönen toplamalı ışık kuyruğu.</summary>
        internal static TrailRenderer Kuyruk(GameObject go, Material mat, float sure, float en, float alfa)
        {
            var iz = go.AddComponent<TrailRenderer>();
            iz.sharedMaterial = mat;
            iz.time = sure;
            iz.minVertexDistance = 0.06f;
            iz.widthMultiplier = en;
            iz.widthCurve = new AnimationCurve(new Keyframe(0f, 1f, 0f, -0.6f), new Keyframe(0.45f, 0.5f), new Keyframe(1f, 0f));
            iz.startColor = new Color(1f, 1f, 1f, alfa);
            iz.endColor = new Color(1f, 1f, 1f, 0f);
            iz.numCapVertices = 2;
            iz.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            iz.receiveShadows = false;
            return iz;
        }

        private void OnDestroy()
        {
            if (_kuyrukMat != null) Destroy(_kuyrukMat);
            if (_sarmalMat != null) Destroy(_sarmalMat);
        }

        private KureGorsel KureKur()
        {
            if (_tohumMat == null)
            {
                _tohumMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                _tohumMat.SetColor("_BaseColor", new Color(0.95f, 1.75f, 0.55f));
            }
            var kok = new GameObject("TohumKuresi").transform;
            kok.SetParent(transform, false);
            var top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(top.GetComponent<Collider>());
            top.transform.SetParent(kok, false);
            top.transform.localScale = Vector3.one * 0.34f;
            var r = top.GetComponent<Renderer>();
            r.sharedMaterial = _tohumMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;

            VfxHalka isik = Halka("KureIsigi", kok, 0.95f, 0.9f, Yaprak, 0.34f);
            Color ic = Yaprak.linear;
            isik.Ciz(0f, 0.95f, 360f, Saydam(ic, 0.42f), Saydam(ic, 0.10f), Saydam(ic, 0f));
            isik.transform.localPosition = new Vector3(0f, ZeminY - KureYukseklik, 0f);

            if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default"));
            var iz = kok.gameObject.AddComponent<TrailRenderer>();
            iz.sharedMaterial = _mat;
            iz.time = 0.22f;
            iz.minVertexDistance = 0.12f;
            iz.widthMultiplier = 0.32f;
            iz.widthCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
            iz.startColor = Saydam(Yaprak, 0.9f);
            iz.endColor = Saydam(Yaprak, 0f);
            iz.numCapVertices = 3;
            iz.sortingOrder = ZeminSira;
            iz.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            iz.receiveShadows = false;
            return new KureGorsel { Kok = kok, Iz = iz };
        }

        // Tutulan düşmanın çevresini saran kök: helezon bir kez kurulur, ölçekle büyür.
        private void SarmasikEsitle(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < _sarmasiklar.Count; i++) _sarmasiklar[i].Goruldu = false;
            for (int n = 0; n < sim.Dusmanlar.Count; n++)
            {
                DusmanVarligi d = sim.Dusmanlar[n];
                if (!d.Hayatta || d.Gomulu || d.KokKalan <= 0f) continue;
                Sarmasik s = null;
                for (int i = 0; i < _sarmasiklar.Count; i++) if (_sarmasiklar[i].Id == d.Id) { s = _sarmasiklar[i]; break; }
                if (s == null)
                {
                    s = _bosSarmasiklar.Count > 0 ? _bosSarmasiklar.Pop() : SarmasikKur();
                    s.Id = d.Id;
                    s.Boy = 0f;
                    s.Cizgi.enabled = true;
                    _sarmasiklar.Add(s);
                }
                s.Goruldu = true;
                s.Boy = Mathf.MoveTowards(s.Boy, 1f, Time.deltaTime * 7f);
                float son = Mathf.Clamp01(d.KokKalan / 0.25f);
                float en = (d.Yaricap + 0.22f) * Mathf.Lerp(1.5f, 1f, s.Boy);
                s.Cizgi.transform.localScale = new Vector3(en, 0.95f * s.Boy, en);
                s.Cizgi.transform.position = Yer(d.Konum) + Vector3.up * 0.05f;
                Boya(s.Cizgi, Saydam(Yaprak, son));
            }
            for (int i = _sarmasiklar.Count - 1; i >= 0; i--)
            {
                Sarmasik s = _sarmasiklar[i];
                if (s.Goruldu) continue;
                s.Cizgi.enabled = false;
                _sarmasiklar.RemoveAt(i);
                _bosSarmasiklar.Push(s);
            }
        }

        private Sarmasik SarmasikKur()
        {
            LineRenderer lr = Cizgi("KokSarmasigi", Yaprak, 0.13f, false);
            lr.useWorldSpace = false;
            lr.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.7f, 0.7f), new Keyframe(1f, 0.1f));
            lr.widthMultiplier = 0.15f;
            lr.positionCount = SarmasikNokta;
            for (int i = 0; i < SarmasikNokta; i++)
            {
                float u = i / (SarmasikNokta - 1f);
                float a = u * Mathf.PI * 4.6f;
                float r = Mathf.Lerp(1.15f, 0.62f, u);
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, u, Mathf.Sin(a) * r));
            }
            return new Sarmasik { Cizgi = lr };
        }
    }
}
