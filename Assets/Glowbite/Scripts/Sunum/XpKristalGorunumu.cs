using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    /// <summary>XP kristali: böcekten fışkırıp sekerek iner, yerde süzülür, mıknatısa girince kavisli iz bırakarak Mira'ya akar.</summary>
    public sealed class XpKristalGorunumu : MonoBehaviour
    {
        private const float IzSuresi = 0.22f;
        private const float FiskirmaSuresi = 0.28f;
        private const float SekmeSuresi = 0.12f;
        private const float FiskirmaYukseklik = 0.82f;
        private const float SekmeYukseklik = 0.20f;
        private const float YaylanmaSuresi = 0.06f;
        private const float EmilimSuresi = 0.24f;
        private const float YaylanmaMesafesi = 0.34f;
        private static readonly Vector3 GovdeOlcek = new Vector3(0.18f, 0.28f, 0.18f);
        // Orman: parmak ucu kadar altın tanecik; yerde leke yok, çekirdeğin çevresinde küçük sıcak hale var.
        private static readonly Vector3 TanecikOlcek = new Vector3(0.075f, 0.135f, 0.075f);
        private const float TanecikHale = 0.34f, TanecikIz = 0.040f;
        private static readonly Color AltinBas = new Color(1f, 0.80f, 0.36f, 0.85f);
        private static readonly Color AltinSon = new Color(1f, 0.52f, 0.12f, 0f);
        private static Transform _kamera;
        private static readonly Color IzBas = new Color(0.55f, 1f, 0.88f, 0.92f);
        private static readonly Color IzSon = new Color(0.40f, 0.90f, 0.78f, 0f);
        private static Mesh _dortgen;

        private Transform _govde;
        private Transform _isilti;
        private TrailRenderer _iz;
        private float _faz;
        private float _donus;
        private float _akis;
        private bool _fiskir;
        private Vector3 _olcek;
        private float _fiskirmaGecen;
        private Vector3 _fiskirmaOfset;
        private Vector3 _sonCizimYer;
        private bool _yaylanmaBasladi;
        private float _yaylanmaGecen;
        private Vector3 _cekBas;
        private Vector3 _yayYon;
        private float _kavisTaraf = 1f;
        private float _kavisGenlik = 0.8f;

        public static XpKristalGorunumu Olustur(Vector3 yer, Mesh elmas, Material govdeMat, Material isiltiMat, Material izMat, bool fiskir = false)
        {
            var go = new GameObject("XP_Kristal");
            go.transform.position = yer;
            var k = go.AddComponent<XpKristalGorunumu>();
            k._faz = Random.Range(0f, Mathf.PI * 2f);
            k._donus = Random.Range(0f, 360f);
            k._fiskir = fiskir;
            k._fiskirmaGecen = 0f;
            float aci = Random.Range(0f, Mathf.PI * 2f);
            float mesafe = Random.Range(0.35f, 0.56f);
            k._fiskirmaOfset = new Vector3(Mathf.Cos(aci) * mesafe, 0f, Mathf.Sin(aci) * mesafe);
            k._kavisTaraf = Random.value < 0.5f ? -1f : 1f;
            k._kavisGenlik = Random.Range(0.65f, 1.05f);
            k._sonCizimYer = yer;

            k._govde = Parca("Govde", go.transform, elmas, govdeMat);
            k._olcek = fiskir ? TanecikOlcek : GovdeOlcek;
            k._govde.localScale = k._olcek;
            if (isiltiMat != null)
            {
                k._isilti = Parca("Isilti", go.transform, Dortgen(), isiltiMat);
                k._isilti.localPosition = Vector3.up * 0.03f;
            }

            var izGo = new GameObject("Iz");
            izGo.transform.SetParent(go.transform, false);
            k._iz = izGo.AddComponent<TrailRenderer>();
            k._iz.sharedMaterial = izMat;
            k._iz.time = IzSuresi;
            k._iz.startWidth = fiskir ? 1f : 0.24f;
            k._iz.endWidth = 0f;
            if (fiskir) k._iz.widthMultiplier = TanecikIz;
            k._iz.startColor = fiskir ? AltinBas : IzBas;
            k._iz.endColor = fiskir ? AltinSon : IzSon;
            k._iz.minVertexDistance = fiskir ? 0.06f : 0.12f;
            k._iz.numCapVertices = 2;
            k._iz.shadowCastingMode = ShadowCastingMode.Off;
            k._iz.receiveShadows = false;
            k._iz.emitting = false;
            k.Guncelle(yer, false, yer, fiskir, 0f);
            return k;
        }

        public void Guncelle(Vector3 yer, bool akiyor, float dt) =>
            Guncelle(yer, akiyor, yer, false, dt);

        public void Guncelle(Vector3 yer, bool akiyor, Vector3 miraYer, bool yaylan, float dt)
        {
            if (akiyor && _akis <= 0f)
            {
                _iz.widthMultiplier = _fiskir ? TanecikIz : ZeminYuksekligi.Duz ? 0.24f : 0.075f;
                if (yaylan && !_yaylanmaBasladi)
                {
                    _yaylanmaBasladi = true;
                    _yaylanmaGecen = 0f;
                    _cekBas = _sonCizimYer;
                    Vector3 fark = _cekBas - miraYer;
                    fark.y = 0f;
                    _yayYon = fark.sqrMagnitude > 0.0001f ? fark.normalized : Vector3.forward;
                }
            }

            Vector3 cizimYer = yer;
            float ziplamaY = 0f;
            Vector3 esnemeOlcek = Vector3.one;
            float hareketYay = OyuncuProfili.AzHareket ? 0.35f : 1f;

            if (akiyor && _yaylanmaBasladi)
            {
                _yaylanmaGecen += dt;
                if (_yaylanmaGecen < YaylanmaSuresi)
                {
                    float u = _yaylanmaGecen / YaylanmaSuresi;
                    float dis = Mathf.Sin(u * Mathf.PI * 0.5f) * YaylanmaMesafesi * hareketYay;
                    ziplamaY = Mathf.Sin(u * Mathf.PI) * 0.12f * hareketYay;
                    cizimYer = _cekBas + _yayYon * dis;
                    float s = 1f + 0.16f * Mathf.Sin(u * Mathf.PI);
                    esnemeOlcek = Vector3.one * s;
                }
                else
                {
                    float v = Mathf.Clamp01((_yaylanmaGecen - YaylanmaSuresi) / EmilimSuresi);
                    float easeIn = v * v;
                    Vector3 bas = _cekBas + _yayYon * (YaylanmaMesafesi * hareketYay);
                    Vector3 ileri = yer - bas;
                    ileri.y = 0f;
                    Vector3 dik = ileri.sqrMagnitude > 0.0001f
                        ? new Vector3(-ileri.normalized.z, 0f, ileri.normalized.x)
                        : Vector3.right;
                    Vector3 kontrol = Vector3.Lerp(bas, yer, 0.45f)
                        + dik * (_kavisTaraf * _kavisGenlik * hareketYay)
                        + Vector3.up * (0.35f * hareketYay);
                    float inv = 1f - easeIn;
                    cizimYer = inv * inv * bas + 2f * inv * easeIn * kontrol + easeIn * easeIn * yer;
                    float s = Mathf.Lerp(1.06f, 0.88f, easeIn);
                    esnemeOlcek = Vector3.one * s;
                }
            }
            else if (_fiskir && _fiskirmaGecen < FiskirmaSuresi + SekmeSuresi)
            {
                _fiskirmaGecen += dt;
                if (_fiskirmaGecen <= FiskirmaSuresi)
                {
                    float u = Mathf.Clamp01(_fiskirmaGecen / FiskirmaSuresi);
                    float easeOut = 1f - (1f - u) * (1f - u);
                    cizimYer = yer - _fiskirmaOfset * (1f - easeOut);
                    ziplamaY = 4f * FiskirmaYukseklik * u * (1f - u) * hareketYay;
                    float uzama = 1f + 0.14f * Mathf.Sin(u * Mathf.PI);
                    esnemeOlcek = new Vector3(1f / Mathf.Sqrt(uzama), uzama, 1f / Mathf.Sqrt(uzama));
                }
                else
                {
                    float v = Mathf.Clamp01((_fiskirmaGecen - FiskirmaSuresi) / SekmeSuresi);
                    cizimYer = yer;
                    ziplamaY = Mathf.Sin(v * Mathf.PI) * SekmeYukseklik * hareketYay;
                    float basik = Mathf.Lerp(0.84f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v * 2.2f)));
                    esnemeOlcek = new Vector3(1f / Mathf.Sqrt(basik), basik, 1f / Mathf.Sqrt(basik));
                }
            }

            _sonCizimYer = cizimYer;
            transform.position = cizimYer;
            _akis = Mathf.MoveTowards(_akis, akiyor ? 1f : 0f, dt * 8f);
            float t = Time.time + _faz;
            float hareket = OyuncuProfili.AzHareket ? 0.4f : 1f;
            _donus = Mathf.Repeat(_donus + Mathf.Lerp(75f, 440f, _akis) * dt, 360f);

            float yukseklik = Mathf.Lerp(0.40f + Mathf.Sin(t * 2.6f) * 0.08f * hareket, 0.58f, _akis) + ziplamaY;
            float salinim = 13f * hareket * (1f - _akis);
            _govde.localPosition = new Vector3(0f, yukseklik, 0f);
            _govde.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.9f) * salinim, _donus, Mathf.Cos(t * 1.5f) * salinim);
            _govde.localScale = Vector3.Scale(_olcek, esnemeOlcek);
            _iz.transform.localPosition = _govde.localPosition;
            _iz.emitting = akiyor;
            if (_isilti == null) return;
            if (_fiskir)
            {
                if (_kamera == null)
                {
                    Camera c = Camera.main;
                    if (c == null) return;
                    _kamera = c.transform;
                }
                // Dörtgen XZ düzlemindedir; yüzü kameraya çevrilir.
                _isilti.localPosition = _govde.localPosition;
                _isilti.rotation = _kamera.rotation * Quaternion.Euler(-90f, 0f, 0f);
                _isilti.localScale = Vector3.one * (TanecikHale * (1f + 0.14f * Mathf.Sin(t * 5.2f) * hareket));
                return;
            }
            _isilti.localScale = Vector3.one * (0.95f + 0.1f * Mathf.Sin(t * 2.6f) * hareket);
        }

        /// <summary>Havuzdan dönen kristali yeni doğuş için sıfırlar.</summary>
        public void Sifirla(Vector3 yer, bool fiskir)
        {
            gameObject.SetActive(true);
            transform.position = yer;
            _faz = Random.Range(0f, Mathf.PI * 2f);
            _donus = Random.Range(0f, 360f);
            _akis = 0f;
            _fiskir = fiskir;
            _fiskirmaGecen = 0f;
            _yaylanmaBasladi = false;
            _yaylanmaGecen = 0f;
            float aci = Random.Range(0f, Mathf.PI * 2f);
            float mesafe = Random.Range(0.35f, 0.56f);
            _fiskirmaOfset = new Vector3(Mathf.Cos(aci) * mesafe, 0f, Mathf.Sin(aci) * mesafe);
            _kavisTaraf = Random.value < 0.5f ? -1f : 1f;
            _kavisGenlik = Random.Range(0.65f, 1.05f);
            _sonCizimYer = yer;
            _olcek = fiskir ? TanecikOlcek : GovdeOlcek;
            _govde.localScale = _olcek;
            if (_iz != null)
            {
                _iz.Clear();
                _iz.emitting = false;
                _iz.startWidth = fiskir ? 1f : 0.24f;
                _iz.widthMultiplier = fiskir ? TanecikIz : 1f;
                _iz.startColor = fiskir ? AltinBas : IzBas;
                _iz.endColor = fiskir ? AltinSon : IzSon;
                _iz.minVertexDistance = fiskir ? 0.06f : 0.12f;
            }
            Guncelle(yer, false, yer, fiskir, 0f);
        }

        /// <summary>Kristal kaybolur; havuz callback'i varsa Destroy yerine havuza döner.</summary>
        public void Topla(System.Action<XpKristalGorunumu> iade = null)
        {
            if (iade != null)
            {
                if (_iz != null)
                {
                    _iz.emitting = false;
                    _iz.Clear();
                }
                gameObject.SetActive(false);
                iade(this);
                return;
            }
            if (_iz.positionCount > 1)
            {
                _iz.transform.SetParent(null, true);
                _iz.autodestruct = true;
                _iz.emitting = false;
                Destroy(_iz.gameObject, IzSuresi * 2f);
            }
            Destroy(gameObject);
        }

        private static Transform Parca(string ad, Transform ebeveyn, Mesh mesh, Material mat)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ebeveyn, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        // SoftDisc köşe rengini çarpar; beyaz verilmezse disk görünmez.
        private static Mesh Dortgen()
        {
            if (_dortgen != null) return _dortgen;
            _dortgen = new Mesh
            {
                name = "XP_Isilti",
                vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) },
                uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right },
                colors = new[] { Color.white, Color.white, Color.white, Color.white },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            return _dortgen;
        }
    }
}
