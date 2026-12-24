using DG.Tweening;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class Pirpir3DKontrolcu : MonoBehaviour
    {
        [SerializeField] private Transform pirpirBone;
        [SerializeField] private Transform takipHedefi;
        [SerializeField] private float yorungeYaricap = 1.65f;
        [SerializeField] private float yukseklik = 1.85f;
        [SerializeField] private float donusHiz = 1.65f;
        [Tooltip("Orman: Pirinç Fener Ruhu. Atanmışsa eski gövdenin yerine o süzülür")]
        [SerializeField] private FenerRuhuGorunumu ruh;

        private float _aci;
        private Vector3 _dolanmaKonum;
        private bool _dolaniyor;
        private float _dolanmaAgirlik;
        private Vector3 _olcek;
        private bool _sahada = true;
        private bool _sahaBilindi;
        private float _belirme = 1f;

        private Transform Govde => pirpirBone != null ? pirpirBone : transform;

        private void Awake() => _olcek = Govde.localScale;

        /// <summary>P1 alınana kadar Pırpır sahada görünmez; ilk bildirim animasyonsuz uygulanır.</summary>
        public void SahadaAyarla(bool sahada)
        {
            _sahada = sahada;
            if (ruh != null) ruh.SahadaAyarla(sahada, !_sahaBilindi);
            if (_sahaBilindi) return;
            _sahaBilindi = true;
            _belirme = sahada ? 1f : 0f;
            Govde.localScale = _olcek * _belirme;
        }

        public void SeviyeAyarla(int seviye, bool suruBagi)
        {
            if (ruh != null) ruh.SeviyeAyarla(seviye, suruBagi);
        }

        public void ParlaTepkisi()
        {
            if (ruh != null) { ruh.ParlaTepkisi(); return; }
            transform.DOKill(true);
            transform.DOPunchScale(Vector3.one * 0.28f, 0.22f, 6, 0.5f);
        }

        /// <summary>Simülasyondaki yer: Kabuk'un arkasına geçerken kemik yörüngesinden buraya uçar.</summary>
        public void DolanmaAyarla(bool dolaniyor, Vector3 konum)
        {
            _dolaniyor = dolaniyor;
            if (dolaniyor) _dolanmaKonum = konum;
        }

        // Animator kemiği her kare yazar; dolanma onun üstüne LateUpdate'te karıştırılır.
        private void LateUpdate()
        {
            float hedef = _sahada ? 1f : 0f;
            // Animator ölçeği de yazabilir: gizliyken her kare, belirirken değiştikçe uygulanır.
            if (_belirme != hedef || !_sahada)
            {
                _belirme = Mathf.MoveTowards(_belirme, hedef, Time.unscaledDeltaTime * 4f);
                Govde.localScale = _olcek * _belirme;
            }
            _dolanmaAgirlik = Mathf.MoveTowards(_dolanmaAgirlik, _dolaniyor ? 1f : 0f, Time.deltaTime * 5f);
            if (ruh != null)
            {
                ruh.Ilerlet(_dolanmaKonum, Mathf.SmoothStep(0f, 1f, _dolanmaAgirlik));
                return;
            }
            if (_dolanmaAgirlik <= 0f) return;
            Transform t = pirpirBone != null ? pirpirBone : transform;
            t.position = Vector3.Lerp(t.position, _dolanmaKonum, Mathf.SmoothStep(0f, 1f, _dolanmaAgirlik));
        }

        public Transform PirpirBone
        {
            get => pirpirBone;
            set => pirpirBone = value;
        }

        public Vector3 Konum()
        {
            if (ruh != null) return ruh.Konum;
            return pirpirBone != null ? pirpirBone.position : transform.position;
        }

        private void Update()
        {
            // Mira.fbx içindeki Pirpir kemiği atanmışsa animasyonun kendi yörüngesi korunur.
            if (pirpirBone != null) return;

            _aci += donusHiz * Time.deltaTime;
            Vector3 merkez = takipHedefi != null ? takipHedefi.position : Vector3.zero;
            float salinim = Mathf.Sin(Time.time * 3.4f) * 0.22f;
            Vector3 hedef = merkez + new Vector3(Mathf.Cos(_aci) * yorungeYaricap, yukseklik + salinim, Mathf.Sin(_aci) * yorungeYaricap);
            transform.position = Vector3.Lerp(transform.position, hedef, 1f - Mathf.Exp(-7f * Time.deltaTime));

            Vector3 yon = hedef - transform.position;
            yon.y = 0f;
            if (yon.sqrMagnitude > 0.0004f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(yon.normalized, Vector3.up), Time.deltaTime * 8f);
            }
        }

        public void AtesTepkisi(Vector3 hedefDunya)
        {
            if (ruh != null) { ruh.Ates(hedefDunya); return; }
            if (pirpirBone != null) return;

            Vector3 yon = hedefDunya - transform.position;
            yon.y = 0f;
            if (yon.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(yon.normalized, Vector3.up);
            }
            transform.DOKill(true);
            transform.DOPunchScale(Vector3.one * 0.22f, 0.14f, 6, 0.5f);
        }
    }
}
