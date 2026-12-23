using UnityEngine;

namespace Glowbite.Sunum
{
    public enum Yerel3DYuvaTuru
    {
        Mira = 0,
        Pirpir = 1,
        KokCekici = 2,
        SaksiFidan = 3
    }

    /// <summary>
    /// Assets/Glowbite/External3D/Local3D/ altından nihai .fbx/.glb modeller geldiğinde
    /// gb-3b-entegrator tarafından tek dokunuşla değiştirilecek 3B yuva işareti.
    /// </summary>
    public sealed class Yerel3DYuva : MonoBehaviour
    {
        [SerializeField] private Yerel3DYuvaTuru yuvaTuru;
        [SerializeField] private float hedefBoyH = 1.0f;
        [SerializeField] private bool provaModu = true;
        [SerializeField] private Transform gorselKok;
        [SerializeField] private string beklenenKaynakKlasoru = "Assets/Glowbite/External3D/Local3D/";

        public Yerel3DYuvaTuru YuvaTuru => yuvaTuru;
        public float HedefBoyH => hedefBoyH;
        public bool ProvaModu => provaModu;
        public Transform GorselKok => gorselKok;
        public string BeklenenKaynakKlasoru => beklenenKaynakKlasoru;

        public void YuvaKur(Yerel3DYuvaTuru tur, float boyH, Transform kok, bool prova)
        {
            yuvaTuru = tur;
            hedefBoyH = boyH;
            gorselKok = kok;
            provaModu = prova;
        }
    }
}
