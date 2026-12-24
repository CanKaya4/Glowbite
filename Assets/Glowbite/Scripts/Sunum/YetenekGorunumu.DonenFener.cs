using System.Collections.Generic;
using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    // Dönen Fenerler (F1..F4) ve Fener Çemberi 3B görünümü.
    // Bütçe kilidi: 0 Point Light, fener başına 1 MeshRenderer (2 alt-meshli ortak mesh: koyu pirinç kafes + sıcak altın-amber çekirdek).
    // İzler VurusIsiklari tek dinamik mesh'ine çizilir (0 ek çizici).
    public sealed partial class YetenekGorunumu
    {
        private const int AzamiDonenFener = 3;
        private const float FenerYukseklik = 0.92f;

        private static Mesh _fenerMesh;
        private static Material _fenerKafesMat;

        private Transform[] _donenFenerler;
        private Vector3[] _donenFenerOnceki;
        private bool[] _donenFenerOncekiVar;
        private Material _fenerCekirdekMat;
        private int _oncekiFenerAdet;
        private int _oncekiFenerSeviye;

        private void DonenFenerTemizle()
        {
            _donenFenerler = null;
            _donenFenerOnceki = null;
            _donenFenerOncekiVar = null;
            _oncekiFenerAdet = 0;
            _oncekiFenerSeviye = 0;
            if (_fenerCekirdekMat != null)
            {
                Destroy(_fenerCekirdekMat);
                _fenerCekirdekMat = null;
            }
        }

        private void DonenFenerOlayi(in DalgaOlayi o, Vector3 mira)
        {
            switch (o.Tur)
            {
                case DalgaOlayTuru.DonenFenerVurdu:
                    if (VurusIsiklari.Aktif != null)
                        VurusIsiklari.Aktif.DonenFenerVurusu(Yer(o.Baslangic) + Vector3.up * FenerYukseklik, Yer(o.Hedef), o.Kritik);
                    FenerDarbeNabzi(o.Baslangic);
                    break;

                case DalgaOlayTuru.FenerCemberiFirladi:
                    if (VurusIsiklari.Aktif != null)
                        VurusIsiklari.Aktif.DonenFenerFirlamaHalkasi(mira, o.Deger / 100f);
                    else
                        Dalga(mira, o.Deger / 100f, 0.24f, Safran, 0.52f, 0.42f);
                    break;
            }
        }

        public void FenerKartTepkisi(DalgaSavasSimulasyonu sim)
        {
            if (sim == null) return;
            DonenFenerEsitle(sim);
            if (_donenFenerler != null)
            {
                float hedef = FenerOlcek(Mathf.Max(1, sim.DalSeviyesi("F")), sim.FenerFirlamaSuruyor);
                for (int i = 0; i < sim.DonenFenerAdedi && i < _donenFenerler.Length; i++)
                {
                    if (_donenFenerler[i] == null || !_donenFenerler[i].gameObject.activeSelf) continue;
                    _donenFenerler[i].DOKill();
                    _donenFenerler[i].localScale = Vector3.one * (hedef * 0.45f);
                    _donenFenerler[i].DOScale(hedef, 0.26f).SetEase(Ease.OutBack, 1.8f);
                }
            }
            if (VurusIsiklari.Aktif != null)
                VurusIsiklari.Aktif.DonenFenerYukseltme(Yer(sim.OyuncuKonum), sim.DonenFenerYaricapi, sim.DonenFenerAdedi);
        }

        private void DonenFenerEsitle(DalgaSavasSimulasyonu sim)
        {
            bool aktif = sim.DonenFenerAktif && !sim.Gizli;
            int adet = aktif ? Mathf.Clamp(sim.DonenFenerAdedi, 0, AzamiDonenFener) : 0;
            if (adet == 0)
            {
                if (_donenFenerler != null)
                {
                    for (int i = 0; i < _donenFenerler.Length; i++)
                    {
                        if (_donenFenerler[i] != null) _donenFenerler[i].gameObject.SetActive(false);
                        _donenFenerOncekiVar[i] = false;
                    }
                }
                _oncekiFenerAdet = 0;
                return;
            }

            if (_donenFenerler == null) DonenFenerleriKur();
            int seviye = Mathf.Max(1, sim.DalSeviyesi("F"));
            bool firlama = sim.FenerFirlamaSuruyor;
            bool korHalkasi = sim.KorHalkasiAktif;
            float hedefOlcek = FenerOlcek(seviye, firlama);

            if (seviye != _oncekiFenerSeviye || firlama || korHalkasi)
            {
                _oncekiFenerSeviye = seviye;
                float guc = Mathf.Lerp(1.55f, 2.25f, Mathf.Clamp01((seviye - 1f) / 2f)) * (firlama ? 1.25f : 1f) * (korHalkasi ? 1.2f : 1f);
                if (_fenerCekirdekMat != null && _fenerCekirdekMat.HasProperty("_EmissionColor"))
                {
                    _fenerCekirdekMat.SetColor("_EmissionColor", new Color(guc, guc * (korHalkasi ? 0.78f : 0.74f), guc * (korHalkasi ? 0.18f : 0.22f)));
                }
            }

            for (int i = 0; i < AzamiDonenFener; i++)
            {
                bool acik = i < adet;
                Transform t = _donenFenerler[i];
                if (!acik)
                {
                    t.gameObject.SetActive(false);
                    _donenFenerOncekiVar[i] = false;
                    continue;
                }

                bool yeniAcildi = !t.gameObject.activeSelf || i >= _oncekiFenerAdet;
                t.gameObject.SetActive(true);
                float salinim = OyuncuProfili.AzHareket ? 0f : Mathf.Sin(Time.time * 3.8f + i * 2.1f) * 0.08f;
                Vector3 pos = Yer(sim.DonenFenerKonumu(i)) + Vector3.up * (FenerYukseklik + salinim);
                t.position = pos;
                t.rotation = Quaternion.Euler(firlama ? 14f : 4f, Time.time * (firlama ? 260f : 110f) + i * 120f, 0f);

                if (yeniAcildi)
                {
                    t.DOKill();
                    t.localScale = Vector3.one * (hedefOlcek * 0.35f);
                    t.DOScale(hedefOlcek, 0.28f).SetEase(Ease.OutBack, 1.8f);
                    _donenFenerOncekiVar[i] = false;
                }
                else if (!DOTween.IsTweening(t) && Mathf.Abs(t.localScale.x - hedefOlcek) > 0.01f)
                {
                    t.localScale = Vector3.one * Mathf.Lerp(t.localScale.x, hedefOlcek, Mathf.Clamp01(Time.deltaTime * 12f));
                }

                if (VurusIsiklari.Aktif != null)
                {
                    Vector3 onceki = _donenFenerOncekiVar[i] ? _donenFenerOnceki[i] : pos;
                    VurusIsiklari.Aktif.DonenFenerIzi(pos, onceki, seviye, firlama, korHalkasi);
                }
                _donenFenerOnceki[i] = pos;
                _donenFenerOncekiVar[i] = true;
            }
            _oncekiFenerAdet = adet;
        }

        private void FenerDarbeNabzi(SimVektor2 fenerSim)
        {
            if (_donenFenerler == null) return;
            Vector3 p = Yer(fenerSim);
            int enYakin = -1;
            float enKisa = 999f;
            for (int i = 0; i < _donenFenerler.Length; i++)
            {
                if (_donenFenerler[i] == null || !_donenFenerler[i].gameObject.activeSelf) continue;
                float d = (new Vector3(_donenFenerler[i].position.x, p.y, _donenFenerler[i].position.z) - p).sqrMagnitude;
                if (d < enKisa) { enKisa = d; enYakin = i; }
            }
            if (enYakin < 0) return;
            Transform t = _donenFenerler[enYakin];
            if (DOTween.IsTweening(t)) return;
            t.DOPunchScale(Vector3.one * 0.26f, 0.16f, 4, 0.5f);
        }

        private static float FenerOlcek(int seviye, bool firlama) =>
            (1.0f + Mathf.Clamp(seviye - 1, 0, 3) * 0.12f) * (firlama ? 1.18f : 1f);

        private void DonenFenerleriKur()
        {
            if (_fenerMesh == null) _fenerMesh = FenerMeshOlustur();
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Unlit");
            if (_fenerKafesMat == null)
            {
                _fenerKafesMat = new Material(lit) { name = "M_DonenFener_PirincKafes" };
                Color pirincKoyu = new Color32(0x3B, 0x2B, 0x17, 0xFF);
                if (_fenerKafesMat.HasProperty("_BaseColor")) _fenerKafesMat.SetColor("_BaseColor", pirincKoyu);
                if (_fenerKafesMat.HasProperty("_Metallic")) _fenerKafesMat.SetFloat("_Metallic", 0.80f);
                if (_fenerKafesMat.HasProperty("_Smoothness")) _fenerKafesMat.SetFloat("_Smoothness", 0.44f);
            }
            if (_fenerCekirdekMat == null)
            {
                _fenerCekirdekMat = new Material(lit) { name = "M_DonenFener_AmberCekirdek" };
                Color altinCekirdek = new Color32(0xFF, 0xE6, 0x9C, 0xFF);
                if (_fenerCekirdekMat.HasProperty("_BaseColor")) _fenerCekirdekMat.SetColor("_BaseColor", altinCekirdek);
                if (_fenerCekirdekMat.HasProperty("_Smoothness")) _fenerCekirdekMat.SetFloat("_Smoothness", 0.25f);
                if (_fenerCekirdekMat.HasProperty("_EmissionColor"))
                {
                    _fenerCekirdekMat.EnableKeyword("_EMISSION");
                    _fenerCekirdekMat.SetColor("_EmissionColor", new Color(1.65f, 1.22f, 0.36f));
                }
            }

            _donenFenerler = new Transform[AzamiDonenFener];
            _donenFenerOnceki = new Vector3[AzamiDonenFener];
            _donenFenerOncekiVar = new bool[AzamiDonenFener];
            var matlar = new[] { _fenerKafesMat, _fenerCekirdekMat };

            for (int i = 0; i < AzamiDonenFener; i++)
            {
                var go = new GameObject("DonenFener_" + i, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(transform, false);
                go.GetComponent<MeshFilter>().sharedMesh = _fenerMesh;
                var mr = go.GetComponent<MeshRenderer>();
                mr.sharedMaterials = matlar;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                go.SetActive(false);
                _donenFenerler[i] = go.transform;
            }
        }

        // Alt-mesh 0: koyu antika pirinç kafes (çatı, taban, 4 ince çıta, asma halkası).
        // Alt-mesh 1: sıcak altın-amber çekirdek (kesimli oktahedron). Toplam ~120 üçgen / fener.
        private static Mesh FenerMeshOlustur()
        {
            var v = new List<Vector3>(256);
            var n = new List<Vector3>(256);
            var kafes = new List<int>(256);
            var cekirdek = new List<int>(64);

            void Ucgen(List<int> indis, Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 norm = Vector3.Cross(b - a, c - a).normalized;
                int s = v.Count;
                v.Add(a); v.Add(b); v.Add(c);
                n.Add(norm); n.Add(norm); n.Add(norm);
                indis.Add(s); indis.Add(s + 1); indis.Add(s + 2);
            }

            void Kutu(List<int> indis, Vector3 merkez, Vector3 yari)
            {
                Vector3 p000 = merkez + new Vector3(-yari.x, -yari.y, -yari.z);
                Vector3 p001 = merkez + new Vector3(-yari.x, -yari.y, yari.z);
                Vector3 p010 = merkez + new Vector3(-yari.x, yari.y, -yari.z);
                Vector3 p011 = merkez + new Vector3(-yari.x, yari.y, yari.z);
                Vector3 p100 = merkez + new Vector3(yari.x, -yari.y, -yari.z);
                Vector3 p101 = merkez + new Vector3(yari.x, -yari.y, yari.z);
                Vector3 p110 = merkez + new Vector3(yari.x, yari.y, -yari.z);
                Vector3 p111 = merkez + new Vector3(yari.x, yari.y, yari.z);
                Ucgen(indis, p000, p010, p110); Ucgen(indis, p000, p110, p100);
                Ucgen(indis, p101, p111, p011); Ucgen(indis, p101, p011, p001);
                Ucgen(indis, p001, p011, p010); Ucgen(indis, p001, p010, p000);
                Ucgen(indis, p100, p110, p111); Ucgen(indis, p100, p111, p101);
                Ucgen(indis, p010, p011, p111); Ucgen(indis, p010, p111, p110);
                Ucgen(indis, p001, p000, p100); Ucgen(indis, p001, p100, p101);
            }

            void Piramit(List<int> indis, int kenar, float r, float tabanY, float tepeY, bool tabanKapa)
            {
                Vector3 tepe = new Vector3(0f, tepeY, 0f);
                Vector3 merkez = new Vector3(0f, tabanY, 0f);
                for (int i = 0; i < kenar; i++)
                {
                    float a0 = i * Mathf.PI * 2f / kenar + Mathf.PI * 0.25f;
                    float a1 = (i + 1) * Mathf.PI * 2f / kenar + Mathf.PI * 0.25f;
                    Vector3 p0 = new Vector3(Mathf.Cos(a0) * r, tabanY, Mathf.Sin(a0) * r);
                    Vector3 p1 = new Vector3(Mathf.Cos(a1) * r, tabanY, Mathf.Sin(a1) * r);
                    if (tepeY >= tabanY)
                    {
                        Ucgen(indis, p1, p0, tepe);
                        if (tabanKapa) Ucgen(indis, p0, p1, merkez);
                    }
                    else
                    {
                        Ucgen(indis, p0, p1, tepe);
                        if (tabanKapa) Ucgen(indis, p1, p0, merkez);
                    }
                }
            }

            // Koyu pirinç çatı, alt taban, ince tepe ucu ve 4 kafes çıtası.
            Piramit(kafes, 6, 0.24f, 0.16f, 0.30f, true);
            Piramit(kafes, 6, 0.18f, -0.16f, -0.26f, true);
            Kutu(kafes, new Vector3(0f, 0.33f, 0f), new Vector3(0.045f, 0.04f, 0.045f));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                Vector3 direk = new Vector3(Mathf.Cos(a) * 0.165f, 0f, Mathf.Sin(a) * 0.165f);
                Kutu(kafes, direk, new Vector3(0.022f, 0.18f, 0.022f));
            }

            // Sıcak altın-amber oktahedron çekirdek.
            Piramit(cekirdek, 4, 0.135f, 0f, 0.155f, false);
            Piramit(cekirdek, 4, 0.135f, 0f, -0.145f, false);

            var mesh = new Mesh { name = "DonenFener_Prosedurel", subMeshCount = 2 };
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetTriangles(kafes, 0);
            mesh.SetTriangles(cekirdek, 1);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
