using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    internal enum KartDurumu { Kilitli, Acik, Etkin }

    /// <summary>Sera ve İstasyon'un ortak kartı. Sahnede ArayuzPanelKurucu kurar; burada yalnız durum boyanır.</summary>
    internal sealed class DurumKarti
    {
        private static readonly Color Pirinc = new Color32(0xB8, 0x92, 0x4E, 0xFF);
        private static readonly Color KilitCerceve = new Color32(0x2E, 0x4D, 0x5A, 0xFF);
        private static readonly Color KilitDolgu = new Color32(0x09, 0x23, 0x30, 0xFF);

        private readonly Image _cerceve;
        private readonly Image _dolgu;
        private readonly Image _bilet;
        private readonly GameObject _parsomen;
        private readonly GameObject _kilit;
        private readonly TMP_Text _baslik;
        private readonly TMP_Text _aciklama;
        private readonly TMP_Text _kosul;
        private readonly TMP_Text _etiket;
        private readonly ModernButonEfekti _buton;

        public event Action Tiklandi;

        public DurumKarti(Transform kok)
        {
            _cerceve = kok.GetComponent<Image>();
            _dolgu = kok.Find("Ic").GetComponent<Image>();
            _parsomen = kok.Find("Parsomen").gameObject;
            _kilit = kok.Find("Kilit").gameObject;
            _baslik = kok.Find("Baslik").GetComponent<TMP_Text>();
            _aciklama = kok.Find("Aciklama").GetComponent<TMP_Text>();
            _kosul = kok.Find("Kosul").GetComponent<TMP_Text>();
            Transform buton = kok.Find("Buton");
            _bilet = buton.GetComponent<Image>();
            _buton = buton.GetComponent<ModernButonEfekti>();
            _etiket = buton.Find("Etiket").GetComponent<TMP_Text>();
            _buton.Tiklandi += () => Tiklandi?.Invoke();
        }

        public void Uygula(KartDurumu durum, string baslik, string aciklama, string kosul, string etiket)
        {
            bool kilitli = durum == KartDurumu.Kilitli;
            bool etkin = durum == KartDurumu.Etkin;
            _cerceve.color = etkin ? ArayuzKurucu.Safran : kilitli ? KilitCerceve : Pirinc;
            _dolgu.color = kilitli ? KilitDolgu : ArayuzKurucu.KartIc;
            _parsomen.SetActive(etkin);
            _kilit.SetActive(kilitli);

            Color yazi = etkin ? ArayuzKurucu.Murekkep : ArayuzKurucu.Krem;
            float soluk = kilitli ? 0.55f : 1f;
            Yaz(_baslik, baslik, yazi, soluk);
            Yaz(_aciklama, aciklama, etkin ? ArayuzKurucu.Murekkep : ArayuzKurucu.Nane, soluk);
            Yaz(_kosul, kosul, yazi, kilitli ? 0.8f : 0.72f);

            _etiket.text = etiket;
            _etiket.color = kilitli ? new Color(ArayuzKurucu.Krem.r, ArayuzKurucu.Krem.g, ArayuzKurucu.Krem.b, 0.55f) : ArayuzKurucu.Murekkep;
            _bilet.color = etkin ? ArayuzKurucu.Nane : kilitli ? KilitCerceve : ArayuzKurucu.Safran;
            _bilet.raycastTarget = !kilitli;
            _buton.enabled = !kilitli;
        }

        private static void Yaz(TMP_Text hedef, string metin, Color renk, float alfa)
        {
            hedef.text = metin;
            renk.a = alfa;
            hedef.color = renk;
        }
    }
}
