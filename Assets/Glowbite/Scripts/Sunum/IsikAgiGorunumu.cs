using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Seferin ışık ağı: uyanan jeneratörün bakır hattı boydan boya altın yanar ve öyle kalır, hattın üstünde oyuncunun
    /// önünden sonraki jeneratöre koşan bir ışık yol gösterir. Kural (güvenli bölge, yavaşlatma) simülasyondadır.
    /// </summary>
    public sealed class IsikAgiGorunumu : MonoBehaviour
    {
        private const float Aralik = 0.45f, YanmaHizi = 21f, TelEn = 0.17f, HaleEn = 1.15f;
        private const int UcNokta = 10, OkSayisi = 3;
        private const float UcBoy = 2.6f, UcMenzil = 13f, UcHizi = 9f, UcAra = 1.1f;
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Amber = new Color32(0xF2, 0x8A, 0x2E, 0xFF);
        private static readonly Color Kor = new Color32(0xFF, 0xD9, 0x9A, 0xFF);
        private static readonly Color YanikBoru = new Color(1.30f, 0.74f, 0.20f);
        private static readonly int IsimaId = Shader.PropertyToID("_EmissionColor"), RenkId = Shader.PropertyToID("_BaseColor");

        private sealed class Hat
        {
            public JeneratorDurumu Jenerator;
            public Vector3[] Yol;
            public float[] Yer; // noktanın hattın başından uzaklığı
            public LineRenderer Tel, Hale;
            public Renderer Boru, Zemin;
            public float Yanan; // yanmış uzunluk
            public float Boy => Yer[Yer.Length - 1];
        }

        private readonly List<Hat> _hatlar = new List<Hat>(2);
        // Köprü çökünce ok ve yol ışığı doğu patikasından dolanır.
        private const float YanYolBatiX = 5f, YanYolSonY = 20f;
        private static readonly SimVektor2[] YanYol =
        {
            new SimVektor2(-3.6f, 9f), new SimVektor2(-4.4f, 5f), new SimVektor2(-2.4f, 1.2f), new SimVektor2(1.6f, -2.6f), new SimVektor2(6f, -4.5f), new SimVektor2(10.4f, -4.6f),
            new SimVektor2(12f, -1f), new SimVektor2(12.4f, 5.5f), new SimVektor2(11.2f, 11f), new SimVektor2(10f, 15.3f), new SimVektor2(10f, 20.2f), new SimVektor2(4f, 22.6f), new SimVektor2(-2.9f, 24f)
        };
        private Vector3[] _yanYol, _ilkYol;
        private float[] _yanYer;
        private float[] _ilkYer;
        private LineRenderer _uc;
        private LineRenderer[] _ok;
        private MaterialPropertyBlock _blok;
        private System.Action<Vector3> _kivilcim;
        private float _ucYer, _ucBas, _ucBekle;
        // Uyanış dalgası: jeneratörden dışa borunun üstünde koşan kısa parlak ışık.
        private const float DalgaHizi = 38f, DalgaBoy = 4.2f, DalgaMenzil = 21f;
        private LineRenderer _dalga, _dalgaHale;
        private Hat _dalgaHat;
        private float _dalgaYer;
        private bool _yanAcik;

        /// <summary>Hattın dünyadaki yolu: zemini izler, merdivende basamaklara gömülmeden düz iner. Boruyu döşeyen kurucu da bunu kullanır.</summary>
        public static Vector3[] HatYolu(SimVektor2[] hat, float ust)
        {
            var l = new List<Vector3>(96);
            for (int i = 1; i < hat.Length; i++)
            {
                float boy = SimVektor2.Mesafe(hat[i - 1], hat[i]);
                int n = Mathf.Max(1, Mathf.CeilToInt(boy / Aralik));
                for (int k = i == 1 ? 0 : 1; k <= n; k++)
                {
                    SimVektor2 p = hat[i - 1] + (hat[i] - hat[i - 1]) * (k / (float)n);
                    l.Add(new Vector3(p.X, ZeminYuksekligi.RampaAl(p.Y) + ust, p.Y));
                }
            }
            return l.ToArray();
        }

        public static IsikAgiGorunumu Olustur(DalgaSavasSimulasyonu sim, Transform ebeveyn, Renderer[] borular, Renderer[] zeminIsiklari)
        {
            var go = new GameObject("IsikAgi");
            go.transform.SetParent(ebeveyn, false);
            var g = go.AddComponent<IsikAgiGorunumu>();
            g.Kur(sim, borular, zeminIsiklari);
            return g;
        }

        private void Kur(DalgaSavasSimulasyonu sim, Renderer[] borular, Renderer[] zeminIsiklari)
        {
            _blok = new MaterialPropertyBlock();
            for (int i = 0; i < sim.Jeneratorler.Count; i++)
            {
                JeneratorDurumu j = sim.Jeneratorler[i];
                var h = new Hat { Jenerator = j, Yol = HatYolu(j.Hat, 0.17f) };
                h.Yer = Uzunluklar(h.Yol);
                h.Hale = Cizgi("Hale" + i, 0, HaleEn);
                h.Tel = Cizgi("Tel" + i, 1, TelEn);
                h.Boru = i < borular.Length ? borular[i] : null;
                h.Zemin = i < zeminIsiklari.Length ? zeminIsiklari[i] : null;
                h.Tel.enabled = h.Hale.enabled = false;
                // Kayıttan devamda yanmış hat yanık açılır.
                h.Yanan = j.Tamamlandi ? h.Boy : 0f;
                if (h.Yanan > 0f) Uzat(h);
                Isit(h);
                _hatlar.Add(h);
            }

            // İlk yolda hat yoktur: oklar patikanın ortasını izler.
            var ilk = new List<Vector3>();
            if (sim.Harita.Alanlar.Length > 0 && sim.Harita.Alanlar[0].Yol != null)
            {
                float[] y = sim.Harita.Alanlar[0].Yol;
                for (int i = 0; i < y.Length; i += 3) ilk.Add(new Vector3(y[i], 0f, y[i + 1]));
            }
            SimVektor2 g = sim.Jeneratorler[0].Konum;
            ilk.Add(new Vector3(0f, 0f, g.Y - 4f));
            ilk.Add(new Vector3(g.X, 0f, g.Y));
            _ilkYol = ilk.ToArray();
            _ilkYer = Uzunluklar(_ilkYol);
            if (sim.Harita.KopruVar)
            {
                _yanYol = HatYolu(YanYol, 0.17f);
                _yanYer = Uzunluklar(_yanYol);
            }

            _uc = Cizgi("YolIsigi", 2, TelEn * 1.9f);
            _uc.positionCount = UcNokta;
            _uc.enabled = false;
            _dalgaHale = Cizgi("UyanisHalesi", 2, HaleEn * 1.15f);
            _dalga = Cizgi("UyanisDalgasi", 3, TelEn * 1.7f);
            _dalga.positionCount = _dalgaHale.positionCount = UcNokta;
            _dalga.enabled = _dalgaHale.enabled = false;
            _ok = new LineRenderer[OkSayisi];
            for (int i = 0; i < OkSayisi; i++)
            {
                _ok[i] = UyariHatti.CizgiKur("YonOku" + i, transform, 3);
                _ok[i].positionCount = 3;
                _ok[i].numCornerVertices = 4;
                _ok[i].widthMultiplier = 0.13f;
                _ok[i].enabled = false;
            }
        }

        private LineRenderer Cizgi(string ad, int sira, float en)
        {
            LineRenderer lr = UyariHatti.CizgiKur(ad, transform, sira);
            lr.numCornerVertices = 3;
            lr.sharedMaterial = BakirHatGorunumu.YumusakMat();
            lr.widthMultiplier = en;
            lr.alignment = LineAlignment.View;
            return lr;
        }

        /// <summary>Kuşatma bitti: hat jeneratörden başlayarak yanar, ucu ilerledikçe kıvılcım saçar.</summary>
        public void Yak(System.Action<Vector3> kivilcim) => _kivilcim = kivilcim;

        /// <summary>Jeneratör uyandı: enerji boru boyunca dışa akar, geçtiği boru kısa süre ısınır.</summary>
        public void UyanisDalgasi(int sira)
        {
            if (sira < 0 || sira >= _hatlar.Count) return;
            _dalgaHat = _hatlar[sira];
            _dalgaYer = 0f;
        }

        private void DalgaIlerlet(float dt)
        {
            if (_dalgaHat == null) return;
            _dalgaYer += DalgaHizi * dt;
            float son = Mathf.Min(DalgaMenzil, _dalgaHat.Boy), u = _dalgaYer / (son + DalgaBoy);
            bool acik = u < 1f && !_dalgaHat.Jenerator.Tamamlandi;
            _dalga.enabled = _dalgaHale.enabled = acik;
            if (_dalgaHat.Boru != null)
            {
                _blok.Clear();
                _blok.SetColor(IsimaId, YanikBoru * (0.85f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u))));
                if (!_dalgaHat.Jenerator.Tamamlandi) _dalgaHat.Boru.SetPropertyBlock(acik ? _blok : null);
            }
            if (!acik) { _dalgaHat = null; return; }
            for (int k = 0; k < UcNokta; k++)
            {
                Vector3 p = Nokta(_dalgaHat.Yol, _dalgaHat.Yer, Mathf.Clamp(_dalgaYer - DalgaBoy + DalgaBoy * k / (UcNokta - 1), 0f, son)) + Vector3.up * 0.03f;
                _dalga.SetPosition(k, p);
                _dalgaHale.SetPosition(k, p);
            }
            float guc = Mathf.Clamp01((1f - u) * 2.2f);
            Color kuyruk = Safran, bas = Color.Lerp(Kor, Color.white, 0.6f), hale = Amber;
            kuyruk.a = 0f;
            bas.a = guc;
            _dalga.startColor = kuyruk;
            _dalga.endColor = bas;
            kuyruk = hale;
            kuyruk.a = 0f;
            hale.a = 0.42f * guc;
            _dalgaHale.startColor = kuyruk;
            _dalgaHale.endColor = hale;
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            Hat yanik = null;
            foreach (Hat h in _hatlar)
            {
                if (h.Yanan >= h.Boy) yanik = h;
                if (h.Jenerator.Tamamlandi) continue;
                // Kuşatma sürerken hat dolumla birlikte ısınır; önce ve sonra kendi hâlindedir.
                bool suruyor = h.Jenerator.Uyandi;
                h.Tel.enabled = suruyor;
                if (!suruyor) continue;
                if (h.Tel.positionCount != h.Yol.Length) { h.Tel.positionCount = h.Yol.Length; h.Tel.SetPositions(h.Yol); }
                float oran = sim.JeneratorSarjOrani, nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.Lerp(3f, 9f, oran));
                Boya(h.Tel, Color.Lerp(Amber, Safran, oran), Mathf.Lerp(0.10f, 0.55f, oran) + 0.12f * nabiz * oran);
            }
            YolIsigi(sim, sim.SeferYolda ? yanik : null);
            OkCiz(sim);
        }

        // Köprünün kuzeyindeki boğaza geçmiş oyuncu hattı izlemeyi sürdürür.
        private bool Dolanmali(DalgaSavasSimulasyonu sim)
        {
            SimVektor2 p = sim.OyuncuKonum;
            return _yanYol != null && sim.Kopru == KopruDurumu.Coktu && sim.AktifJeneratorSirasi == 1 && p.Y < YanYolSonY && !(p.X < YanYolBatiX && p.Y > sim.Harita.Kopru.Merkez.Y);
        }

        // Yanma kart paneli açıkken de sürer; bu yüzden kendi zamanıyla ilerler.
        private void Update()
        {
            DalgaIlerlet(Time.deltaTime);
            foreach (Hat h in _hatlar)
            {
                if (!h.Jenerator.Tamamlandi) continue;
                if (h.Yanan < h.Boy)
                {
                    float once = h.Yanan;
                    h.Yanan = Mathf.Min(h.Boy, h.Yanan + YanmaHizi * Time.deltaTime);
                    Uzat(h);
                    Isit(h);
                    if (_kivilcim != null && Mathf.Floor(once / 3.5f) != Mathf.Floor(h.Yanan / 3.5f)) _kivilcim(Nokta(h.Yol, h.Yer, h.Yanan));
                }
                float nefes = OyuncuProfili.AzHareket ? 0.5f : 0.5f + 0.5f * Mathf.Sin(Time.time * 1.7f);
                Boya(h.Tel, Color.Lerp(Safran, Kor, 0.35f + 0.2f * nefes), 0.88f);
                Boya(h.Hale, Amber, 0.20f + 0.05f * nefes);
            }
        }

        private void Uzat(Hat h)
        {
            int n = 1;
            while (n < h.Yol.Length && h.Yer[n] <= h.Yanan) n++;
            bool uc = n < h.Yol.Length;
            int adet = n + (uc ? 1 : 0);
            for (int k = 0; k < 2; k++)
            {
                LineRenderer lr = k == 0 ? h.Tel : h.Hale;
                lr.enabled = true;
                lr.positionCount = adet;
                for (int i = 0; i < n; i++) lr.SetPosition(i, h.Yol[i]);
                if (uc) lr.SetPosition(n, Nokta(h.Yol, h.Yer, h.Yanan));
            }
        }

        private void Isit(Hat h)
        {
            float u = h.Yanan / h.Boy;
            if (h.Boru != null)
            {
                _blok.Clear();
                if (u > 0f) _blok.SetColor(IsimaId, YanikBoru * u);
                h.Boru.SetPropertyBlock(u > 0f ? _blok : null);
            }
            if (h.Zemin == null) return;
            h.Zemin.enabled = u > 0f;
            _blok.Clear();
            _blok.SetColor(RenkId, new Color(1f, 1f, 1f, u));
            h.Zemin.SetPropertyBlock(_blok);
        }

        // Oyuncunun önünden hedefe doğru koşan ışık: nereye gidileceğini metin olmadan söyler.
        private void YolIsigi(DalgaSavasSimulasyonu sim, Hat h)
        {
            if (h == null || OyuncuProfili.AzHareket) { _uc.enabled = false; return; }
            bool yan = Dolanmali(sim);
            if (yan != _yanAcik) { _yanAcik = yan; _ucBekle = 0.01f; }
            Vector3[] yol = yan ? _yanYol : h.Yol;
            float[] yer = yan ? _yanYer : h.Yer;
            float dt = Time.deltaTime;
            if (_ucBekle > 0f)
            {
                _uc.enabled = false;
                _ucBekle -= dt;
                if (_ucBekle > 0f) return;
                _ucBas = _ucYer = Mathf.Max(0f, EnYakin(yol, yer, ZeminYuksekligi.Yer(sim.OyuncuKonum)) - 1.5f);
            }
            _ucYer += UcHizi * dt;
            float git = _ucYer - _ucBas;
            if (git >= UcMenzil || _ucYer >= yer[yer.Length - 1] + UcBoy) { _ucBekle = UcAra; return; }
            _uc.enabled = true;
            for (int k = 0; k < UcNokta; k++) _uc.SetPosition(k, Nokta(yol, yer, _ucYer - UcBoy + UcBoy * k / (UcNokta - 1)) + Vector3.up * 0.02f);
            float guc = Mathf.Clamp01(git / 1.5f) * Mathf.Clamp01((UcMenzil - git) / 4f);
            Color kuyruk = Safran, bas = Color.Lerp(Kor, Color.white, 0.5f);
            kuyruk.a = 0f;
            bas.a = guc;
            _uc.startColor = kuyruk;
            _uc.endColor = bas;
        }

        // Duraksayan oyuncunun ayak ucunda üç kısa ok: kuş uçuşu değil, yürünen yolu gösterir.
        private void OkCiz(DalgaSavasSimulasyonu sim)
        {
            Vector3 bas = ZeminYuksekligi.Yer(sim.OyuncuKonum, 0.09f);
            bool acik = sim.YonOkuGerekli;
            Vector3 yon = Vector3.forward;
            if (acik)
            {
                Vector3 hedef = ZeminYuksekligi.Yer(sim.JeneratorKonum);
                int once = sim.AktifJeneratorSirasi - 1;
                Vector3[] yol = once >= 0 ? _hatlar[once].Yol : _ilkYol;
                float[] yer = once >= 0 ? _hatlar[once].Yer : _ilkYer;
                if (Dolanmali(sim)) { yol = _yanYol; yer = _yanYer; }
                float kalan = Duz(hedef - bas).magnitude;
                if (kalan > 7f) hedef = Nokta(yol, yer, EnYakin(yol, yer, bas) + 4.5f);
                Vector3 fark = Duz(hedef - bas);
                acik = kalan > 3.4f && fark.sqrMagnitude > 0.25f;
                if (acik) yon = fark.normalized;
            }
            var yan = new Vector3(yon.z, 0f, -yon.x);
            for (int i = 0; i < _ok.Length; i++)
            {
                _ok[i].enabled = acik;
                if (!acik) continue;
                Vector3 tepe = bas + yon * (1.5f + i * 0.42f);
                _ok[i].SetPosition(0, ZeminYuksekligi.Oturt(tepe - yon * 0.28f - yan * 0.30f, 0.09f));
                _ok[i].SetPosition(1, ZeminYuksekligi.Oturt(tepe, 0.09f));
                _ok[i].SetPosition(2, ZeminYuksekligi.Oturt(tepe - yon * 0.28f + yan * 0.30f, 0.09f));
                Boya(_ok[i], Safran, 0.30f + 0.55f * Mathf.Clamp01(Mathf.Sin(Time.time * 6f - i * 0.9f)));
            }
        }

        private static Vector3 Duz(Vector3 v) { v.y = 0f; return v; }

        private static float[] Uzunluklar(Vector3[] yol)
        {
            var y = new float[yol.Length];
            for (int i = 1; i < y.Length; i++) y[i] = y[i - 1] + Vector3.Distance(yol[i - 1], yol[i]);
            return y;
        }

        private static Vector3 Nokta(Vector3[] yol, float[] yer, float s)
        {
            if (s <= 0f) return yol[0];
            for (int i = 1; i < yol.Length; i++)
                if (s <= yer[i]) return Vector3.Lerp(yol[i - 1], yol[i], (s - yer[i - 1]) / Mathf.Max(1e-4f, yer[i] - yer[i - 1]));
            return yol[yol.Length - 1];
        }

        /// <summary>Yolun p'ye en yakın noktasının başlangıçtan uzaklığı.</summary>
        private static float EnYakin(Vector3[] yol, float[] yer, Vector3 p)
        {
            float en = float.MaxValue, s = 0f;
            for (int i = 1; i < yol.Length; i++)
            {
                Vector3 ab = Duz(yol[i] - yol[i - 1]);
                float t = Mathf.Clamp01(Vector3.Dot(Duz(p - yol[i - 1]), ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
                float m = Duz(p - yol[i - 1] - ab * t).sqrMagnitude;
                if (m >= en) continue;
                en = m;
                s = Mathf.Lerp(yer[i - 1], yer[i], t);
            }
            return s;
        }

        private static void Boya(LineRenderer lr, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.startColor = renk;
            lr.endColor = renk;
        }
    }
}
