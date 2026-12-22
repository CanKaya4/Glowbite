using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class SavasVfxYoneticisi : MonoBehaviour
    {
        [SerializeField] private LineRenderer igneIzi;
        [SerializeField] private LineRenderer petIzi;
        [SerializeField] private GameObject hitEfektPrefab;
        [SerializeField] private GameObject olumEfektPrefab;
        [SerializeField] private Material xpKristalMat;
        [SerializeField] private TMP_FontAsset hasarFont;

        private float _igneKalan;
        private float _petKalan;

        public void IgneIziGoster(Vector3 baslangic, Vector3 hedef)
        {
            if (igneIzi == null) return;
            igneIzi.enabled = true;
            igneIzi.SetPosition(0, baslangic);
            igneIzi.SetPosition(1, hedef + Vector3.up * 0.55f);
            igneIzi.widthMultiplier = 0.22f;
            _igneKalan = 0.13f;
        }

        public void PetIziGoster(Vector3 baslangic, Vector3 hedef)
        {
            if (petIzi == null) return;
            petIzi.enabled = true;
            petIzi.SetPosition(0, baslangic);
            petIzi.SetPosition(1, hedef + Vector3.up * 0.55f);
            petIzi.widthMultiplier = 0.14f;
            _petKalan = 0.12f;
        }

        public void IsabetEfekti(Vector3 konum)
        {
            if (hitEfektPrefab == null) return;
            GameObject fx = Instantiate(hitEfektPrefab, konum + Vector3.up * 0.55f, Quaternion.identity);
            Destroy(fx, 1.2f);
        }

        public void OlumEfekti(Vector3 konum, bool buyuk)
        {
            GameObject pref = olumEfektPrefab != null ? olumEfektPrefab : hitEfektPrefab;
            if (pref == null) return;
            GameObject fx = Instantiate(pref, konum + Vector3.up * 0.5f, Quaternion.identity);
            fx.transform.localScale = Vector3.one * (buyuk ? 2.1f : 1.15f);
            Destroy(fx, 1.6f);
        }

        public void HasarSayisiGoster(Vector3 konum, int deger, bool kritik)
        {
            GameObject go = new GameObject("Hasar_" + deger);
            go.transform.position = konum + new Vector3(Random.Range(-0.25f, 0.25f), 1.35f, Random.Range(-0.15f, 0.15f));
            Camera cam = Camera.main;
            if (cam != null) go.transform.rotation = cam.transform.rotation;

            TextMeshPro tmp = go.AddComponent<TextMeshPro>();
            if (hasarFont != null) tmp.font = hasarFont;
            tmp.text = deger.ToString();
            tmp.fontSize = kritik ? 7.2f : 5.4f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = kritik ? new Color(1f, 0.84f, 0.24f) : Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            go.transform.DOMoveY(go.transform.position.y + 1.25f, 0.52f).SetEase(Ease.OutCubic);
            go.transform.localScale = Vector3.one * 0.5f;
            go.transform.DOScale(kritik ? 1.25f : 1.0f, 0.12f).SetEase(Ease.OutBack);
            DOTween.To(() => tmp.alpha, a => tmp.alpha = a, 0f, 0.22f).SetDelay(0.30f).OnComplete(() => Destroy(go));
        }

        public GameObject XpKristaliOlustur(Vector3 konum)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "XP_Kristal";
            Destroy(go.GetComponent<Collider>());
            go.transform.position = konum + Vector3.up * 0.45f;
            go.transform.rotation = Quaternion.Euler(35f, 45f, 35f);
            go.transform.localScale = Vector3.one * 0.28f;
            if (xpKristalMat != null) go.GetComponent<Renderer>().sharedMaterial = xpKristalMat;
            return go;
        }

        private void Update()
        {
            if (_igneKalan > 0f && igneIzi != null)
            {
                _igneKalan -= Time.deltaTime;
                igneIzi.widthMultiplier = 0.22f * Mathf.Clamp01(_igneKalan / 0.13f);
                if (_igneKalan <= 0f) igneIzi.enabled = false;
            }
            if (_petKalan > 0f && petIzi != null)
            {
                _petKalan -= Time.deltaTime;
                petIzi.widthMultiplier = 0.14f * Mathf.Clamp01(_petKalan / 0.12f);
                if (_petKalan <= 0f) petIzi.enabled = false;
            }
        }
    }
}

