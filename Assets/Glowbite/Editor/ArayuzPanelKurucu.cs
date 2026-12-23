using System.Collections.Generic;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Glowbite.Editor.ArayuzV3;

namespace Glowbite.Editor
{
    /// <summary>
    /// Ana menü çekmecesindeki Sera, Atölye, İstasyon ve Profil panellerini kurar.
    /// Adlar çalışma zamanı bağlayıcılarıyla (KaliciPaneller, BolumPaneli, ProfilPaneli) ortaktır.
    /// </summary>
    public static class ArayuzPanelKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/AnaMenu.unity";
        public const float CekmeceYukseklik = 1180f;

        [MenuItem("Glowbite/GorselV2/13 Menu Panellerini Yenile")]
        public static void SahneyiYenile()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("PANEL13_HATA: Once Play modundan cikin.");
                return;
            }
            Scene sahne = SceneManager.GetActiveScene();
            if (sahne.path != SahneYolu)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                sahne = EditorSceneManager.OpenScene(SahneYolu);
            }

            var ctrl = Object.FindAnyObjectByType<AnaMenuV2Kontrolcu>();
            if (ctrl == null)
            {
                Debug.LogError("PANEL13_HATA: AnaMenuV2Kontrolcu yok.");
                return;
            }

            PanelleriKur(ctrl);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("PANEL13_KURULDU");
        }

        public static void PanelleriKur(AnaMenuV2Kontrolcu ctrl)
        {
            Dictionary<string, Sprite> sp = Uret();
            var so = new SerializedObject(ctrl);
            var cekmece = (RectTransform)so.FindProperty("cekmeceKok").objectReferenceValue;
            var sera = (GameObject)so.FindProperty("seraPanel").objectReferenceValue;
            var atolye = (GameObject)so.FindProperty("atolyePanel").objectReferenceValue;
            var istasyon = (GameObject)so.FindProperty("istasyonPanel").objectReferenceValue;
            var profil = (GameObject)so.FindProperty("profilPanel").objectReferenceValue;

            CekmeceyiBoya(cekmece, sp);
            SeraKur(Temizle(sera), sp);
            AtolyeKur(Temizle(atolye), sp, so);
            IstasyonKur(Temizle(istasyon), sp);
            ProfilKur(Temizle(profil), sp, so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Ortak çerçeve: pirinç kenar + gece camı.
        private static void CekmeceyiBoya(RectTransform cekmece, Dictionary<string, Sprite> sp)
        {
            cekmece.sizeDelta = new Vector2(972f, CekmeceYukseklik);
            var kenar = cekmece.GetComponent<Image>();
            kenar.color = Pirinc;
            var ic = cekmece.Find("CekmeceIcZemin").GetComponent<Image>();
            ic.sprite = sp["GeceCam"];
            ic.type = Image.Type.Sliced;
            ic.color = Color.white;
            Transform vurgu = cekmece.Find("UstVurguSerit");
            if (vurgu != null) vurgu.gameObject.SetActive(false);
        }

        private static Transform Temizle(GameObject panel)
        {
            for (int i = panel.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(panel.transform.GetChild(i).gameObject);
            var rt = (RectTransform)panel.transform;
            Doldur(rt, 48f);
            return panel.transform;
        }

        private static void Baslik(Transform panel, string ikon, string baslik, string altBaslik)
        {
            Image img = Resim("BaslikIkon", panel, Ikon(ikon), Safran, 4f, 14f, 76f, 76f);
            img.preserveAspect = true;
            Yazi("Baslik", panel, baslik, EkKalin, 56f, Safran, TextAlignmentOptions.MidlineLeft, 104f, 0f, 640f, 68f);
            Yazi("AltBaslik", panel, altBaslik, Kalin, 28f, KremSoluk, TextAlignmentOptions.MidlineLeft, 104f, 66f, 640f, 40f);
            Ayrac("Ayrac", panel, 0f, 112f, 876f);
        }

        private static void BolumBasligi(string ad, Transform panel, string metin, float y)
        {
            Resim(ad + "Sol", panel, null, Pirinc, 0f, y + 19f, 280f, 2f);
            Yazi(ad, panel, metin, EkKalin, 28f, Pirinc, TextAlignmentOptions.Center, 288f, y, 300f, 40f);
            Resim(ad + "Sag", panel, null, Pirinc, 596f, y + 19f, 280f, 2f);
        }

        // ---- ATÖLYE ----

        private static void AtolyeKur(Transform panel, Dictionary<string, Sprite> sp, SerializedObject so)
        {
            Baslik(panel, "Atolye", "ATÖLYE", "Silahını seç, parçalarını güçlendir");

            Button igne = SilahKarti("IgneTufegiBtn", panel, sp, SecimSprite("IkonIgne"), "İğne Tüfeği", "Hızlı ve keskin", 0f, out Image igneZemin);
            Button cekic = SilahKarti("KokCekiciBtn", panel, sp, SecimSprite("IkonCekic"), "Kök Çekici", "Geniş nane yayı", 300f, out Image cekicZemin);
            Button yay = SilahKarti("TohumYayiBtn", panel, sp, SecimSprite("IkonYay"), "Tohum Yayı", "300 Polen", 600f, out Image yayZemin);
            Resim("KilitIsareti", yayZemin.transform, sp["Kilit"], Color.white, 10f, 8f, 50f, 50f).preserveAspect = true;
            so.FindProperty("tohumYayiButon").objectReferenceValue = yay;
            so.FindProperty("tohumYayiZemin").objectReferenceValue = yayZemin;
            so.FindProperty("tohumYayiAlt").objectReferenceValue = yayZemin.transform.Find("Alt").GetComponent<TMP_Text>();
            so.FindProperty("igneTufegiButon").objectReferenceValue = igne;
            so.FindProperty("igneTufegiZemin").objectReferenceValue = igneZemin;
            so.FindProperty("kokCekiciButon").objectReferenceValue = cekic;
            so.FindProperty("kokCekiciZemin").objectReferenceValue = cekicZemin;
            so.FindProperty("atolyeDurumMetin").objectReferenceValue = null;

            string[] olculer = { "Hasar", "Menzil", "Vuruş aralığı" };
            for (int i = 0; i < 3; i++)
            {
                Image kutu = Cerceveli("Olcu" + i, panel, Tas, KartIc, i * 300f, 368f, 276f, 124f);
                Yazi("Ad", kutu.transform, olculer[i], Kalin, 26f, KremSoluk, TextAlignmentOptions.Center, 12f, 14f, 252f, 36f);
                Yazi("Deger", kutu.transform, "0", EkKalin, 48f, Safran, TextAlignmentOptions.Center, 12f, 52f, 252f, 60f);
            }

            BolumBasligi("YukseltmeBaslik", panel, "YÜKSELTMELER", 520f);

            string[] adlar = { "Hasar", "Menzil ve hız", "Can" };
            string[] etkiler = { "Seviye başına +%8 hasar", "Seviye başına +%4 menzil, %4 hız", "Seviye başına +10 can" };
            Sprite[] ikonlar = { sp["Hasar"], sp["Menzil"], SecimSprite("IkonKalp") };
            for (int i = 0; i < 3; i++)
            {
                Image satir = Cerceveli("Yukseltme" + i, panel, Tas, KartIc, 0f, 576f + i * 170f, 876f, 154f);
                Transform s = satir.transform;
                Resim("Ikon", s, ikonlar[i], Color.white, 26f, 31f, 92f, 92f).preserveAspect = true;
                Yazi("Ad", s, adlar[i], EkKalin, 36f, Krem, TextAlignmentOptions.MidlineLeft, 142f, 14f, 460f, 48f);
                Yazi("Etki", s, etkiler[i], Kalin, 24f, Nane, TextAlignmentOptions.MidlineLeft, 142f, 62f, 460f, 34f);
                for (int p = 0; p < KaliciKurallar.AzamiSeviye; p++)
                    Resim("Pip" + p, s, sp["Pip"], Tas, 142f + p * 80f, 112f, 68f, 20f);
                Yazi("Seviye", s, "0/5", Kalin, 26f, KremSoluk, TextAlignmentOptions.MidlineLeft, 548f, 104f, 80f, 36f);

                Image bilet = Resim("SatinAl", s, sp["BiletKucuk"], Safran, 634f, 25f, 220f, 104f);
                bilet.raycastTarget = true;
                bilet.gameObject.AddComponent<ModernButonEfekti>();
                Yazi("Etiket", bilet.transform, "60 Polen", EkKalin, 30f, Murekkep, TextAlignmentOptions.Center, 28f, 14f, 164f, 76f);
            }
        }

        private static Button SilahKarti(string ad, Transform panel, Dictionary<string, Sprite> sp, Sprite ikon, string isim, string aciklama,
            float x, out Image zemin)
        {
            zemin = Cerceveli(ad, panel, Tas, KartIc, x, 148f, 276f, 196f, 6f);
            zemin.raycastTarget = true;
            var buton = zemin.gameObject.AddComponent<Button>();
            buton.transition = Selectable.Transition.None;

            // Üç silah yan yana: simge üstte, ad ve kısa not altında.
            Resim("Ikon", zemin.transform, ikon, Color.white, 94f, 16f, 88f, 88f).preserveAspect = true;
            Yazi("Ad", zemin.transform, isim, EkKalin, 32f, Krem, TextAlignmentOptions.Center, 8f, 108f, 260f, 42f);
            Yazi("Alt", zemin.transform, aciklama, Kalin, 23f, KremSoluk, TextAlignmentOptions.Center, 8f, 150f, 260f, 32f);
            Resim("SecimIsareti", zemin.transform, sp["Onay"], Color.white, 216f, 8f, 50f, 50f).gameObject.SetActive(false);
            return buton;
        }

        // ---- SERA ve İSTASYON: aynı aktif/kilitli kart dili ----

        private static void SeraKur(Transform panel, Dictionary<string, Sprite> sp)
        {
            Baslik(panel, "Sera", "SERA", "Cam Sera saksıları");
            Sprite[] ikonlar = { Ikon("Filiz"), Ikon("Sera"), Ikon("Polen") };
            Color[] renkler = { Safran, Nane, Safran };
            for (int i = 0; i < 3; i++)
            {
                Transform ikonKutu = DurumKartiKur("SaksiKart_" + (i + 1), panel, sp, i);
                Resim("Ikon", ikonKutu, ikonlar[i], renkler[i], 24f, 24f, 88f, 88f).preserveAspect = true;
            }
            Yazi("AltNot", panel, "Aynı anda tek saksı bonusu etkindir.", Kalin, 26f, KremSoluk,
                TextAlignmentOptions.Center, 0f, 1020f, 876f, 44f);
        }

        private static void IstasyonKur(Transform panel, Dictionary<string, Sprite> sp)
        {
            Baslik(panel, "Istasyon", "İSTASYON", "Tramvay hattı · Bölüm seç");
            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                Transform ikonKutu = DurumKartiKur("Bolum_" + Bolumler.Tumu[i].Id, panel, sp, i);
                Yazi("Numara", ikonKutu, (i + 1).ToString(), EkKalin, 72f, Safran, TextAlignmentOptions.Center, 0f, 0f, 136f, 136f);
            }
            Yazi("AltNot", panel, "Zafer sıradaki durağı açar.", Kalin, 26f, KremSoluk,
                TextAlignmentOptions.Center, 0f, 1020f, 876f, 44f);
        }

        private static Transform DurumKartiKur(string ad, Transform panel, Dictionary<string, Sprite> sp, int sira)
        {
            Image kart = Cerceveli(ad, panel, Pirinc, KartIc, 0f, 152f + sira * 288f, 876f, 268f, 4f);
            Transform k = kart.transform;
            Resim("Parsomen", k, sp["ParsomenKart"], Color.white, 4f, 4f, 868f, 260f).gameObject.SetActive(false);

            Image ikonKutu = Resim("IkonKutu", k, Kart, Murekkep, 30f, 66f, 136f, 136f);
            Yazi("Baslik", k, "Başlık", EkKalin, 38f, Krem, TextAlignmentOptions.MidlineLeft, 194f, 46f, 424f, 54f);
            Yazi("Aciklama", k, "Açıklama", Kalin, 28f, Krem, TextAlignmentOptions.MidlineLeft, 194f, 110f, 424f, 44f);
            Yazi("Kosul", k, "Koşul", Kalin, 24f, KremSoluk, TextAlignmentOptions.MidlineLeft, 194f, 174f, 424f, 40f);
            Resim("Kilit", k, sp["Kilit"], Color.white, 124f, 160f, 64f, 64f).gameObject.SetActive(false);

            Image bilet = Resim("Buton", k, sp["BiletKucuk"], Safran, 634f, 82f, 220f, 104f);
            bilet.raycastTarget = true;
            bilet.gameObject.AddComponent<ModernButonEfekti>();
            Yazi("Etiket", bilet.transform, "SEÇ", EkKalin, 30f, Murekkep, TextAlignmentOptions.Center, 28f, 14f, 164f, 76f);
            return ikonKutu.transform;
        }

        // ---- PROFİL ----

        private static void ProfilKur(Transform panel, Dictionary<string, Sprite> sp, SerializedObject so)
        {
            Baslik(panel, "Profil", "PROFİL", "Bahçıvanın saha defteri");

            Image kimlik = Resim("Kimlik", panel, sp["ParsomenProfil"], Color.white, 0f, 148f, 876f, 230f);
            Transform k = kimlik.transform;
            Resim("AvatarCerceve", k, Kart, Pirinc, 34f, 27f, 176f, 176f);
            Resim("AvatarZemin", k, Kart, Murekkep, 40f, 33f, 164f, 164f);
            Resim("Avatar", k, AvatarPortre, Color.white, 46f, 39f, 152f, 152f).preserveAspect = true;
            Image rozet = Resim("SeviyeRozet", k, Kart, Safran, 164f, 158f, 68f, 56f);
            Yazi("Sayi", rozet.transform, "1", EkKalin, 32f, Murekkep, TextAlignmentOptions.Center, 4f, 4f, 60f, 48f);
            TMP_Text ad = Yazi("ProfilAd", k, "Ali", EkKalin, 64f, Murekkep, TextAlignmentOptions.MidlineLeft, 262f, 52f, 570f, 80f);
            Yazi("Unvan", k, "Bahçıvan · Seviye 1", Kalin, 30f, Murekkep, TextAlignmentOptions.MidlineLeft, 262f, 136f, 570f, 42f);
            so.FindProperty("profilAdMetin").objectReferenceValue = ad;

            string[] adlar = { "Polen", "Rota", "Silah", "Cicek" };
            string[] etiketler = { "Polen", "Aktif Rota", "Silah", "Sera Çiçeği" };
            for (int i = 0; i < 4; i++)
            {
                Image kutu = Cerceveli("Kutu" + adlar[i], panel, Pirinc, KartIc, (i % 2) * 450f, 402f + (i / 2) * 174f, 426f, 156f);
                Transform t = kutu.transform;
                if (i == 2)
                {
                    Resim("IkonIgne", t, SecimSprite("IkonIgne"), Color.white, 22f, 36f, 84f, 84f);
                    Resim("IkonCekic", t, SecimSprite("IkonCekic"), Color.white, 22f, 36f, 84f, 84f);
                    Resim("IkonYay", t, SecimSprite("IkonYay"), Color.white, 22f, 36f, 84f, 84f);
                }
                else
                {
                    Sprite ikon = i == 0 ? Ikon("Polen") : i == 1 ? Ikon("Istasyon") : Ikon("Filiz");
                    Resim("Ikon", t, ikon, i == 3 ? Nane : Safran, 28f, 42f, 72f, 72f).preserveAspect = true;
                }
                Yazi("Etiket", t, etiketler[i], Kalin, 26f, KremSoluk, TextAlignmentOptions.MidlineLeft, 126f, 26f, 280f, 38f);
                Yazi("Deger", t, "—", EkKalin, 42f, Krem, TextAlignmentOptions.MidlineLeft, 126f, 70f, 284f, 58f);
            }

            BolumBasligi("IlerlemeBaslik", panel, "İLERLEME", 766f);

            Image ozet = Cerceveli("Ilerleme", panel, Tas, KartIc, 0f, 822f, 876f, 250f);
            string[] satirlar = { "Bolum", "Atolye", "Zafer" };
            string[] satirAdlari = { "Açılan durak", "Atölye", "Zafer" };
            for (int i = 0; i < 3; i++)
            {
                float y = 20f + i * 72f;
                Transform o = ozet.transform;
                Yazi(satirlar[i] + "Ad", o, satirAdlari[i], Kalin, 30f, Krem, TextAlignmentOptions.MidlineLeft, 30f, y, 250f, 62f);
                if (i < 2)
                {
                    Resim(satirlar[i] + "Kanal", o, sp["Pip"], Murekkep, 296f, y + 22f, 420f, 18f);
                    Image dolgu = Resim(satirlar[i] + "Dolgu", o, sp["Pip"], i == 0 ? Nane : Safran, 296f, y + 22f, 420f, 18f);
                    dolgu.type = Image.Type.Filled;
                    dolgu.fillMethod = Image.FillMethod.Horizontal;
                    dolgu.fillOrigin = (int)Image.OriginHorizontal.Left;
                    dolgu.fillAmount = 0f;
                    Yazi(satirlar[i] + "Deger", o, "0/0", EkKalin, 30f, Krem, TextAlignmentOptions.MidlineRight, 732f, y, 114f, 62f);
                }
                else
                {
                    Yazi(satirlar[i] + "Deger", o, "0", EkKalin, 30f, Krem, TextAlignmentOptions.MidlineRight, 296f, y, 550f, 62f);
                }
            }
        }
    }
}
