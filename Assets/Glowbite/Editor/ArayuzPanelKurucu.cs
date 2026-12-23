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
            Baslik(panel, "Atolye", "ATÖLYE", "Tarzını seç, parçalarını güçlendir");

            // Dört sınıf yan yana: 4 x 207 + 3 x 16 = 876.
            SerializedProperty kartlar = so.FindProperty("sinifKartlari");
            kartlar.arraySize = Siniflar.Tumu.Length;
            for (int i = 0; i < Siniflar.Tumu.Length; i++)
            {
                SinifTanimi s = Siniflar.Tumu[i];
                Button b = SilahKarti("Sinif_" + s.Id, panel, sp, SinifIkonu(sp, s.Silah), s.Ad, s.Tarz, i * 223f, out Image zemin);
                Resim("KilitIsareti", zemin.transform, sp["Kilit"], Color.white, 8f, 8f, 44f, 44f).preserveAspect = true;
                SerializedProperty k = kartlar.GetArrayElementAtIndex(i);
                k.FindPropertyRelative("buton").objectReferenceValue = b;
                k.FindPropertyRelative("zemin").objectReferenceValue = zemin;
                k.FindPropertyRelative("alt").objectReferenceValue = zemin.transform.Find("Alt").GetComponent<TMP_Text>();
            }

            // Seçili sınıfın aktif skili: ikon savaştaki butonla aynıdır.
            Image serit = Cerceveli("SkilSeridi", panel, Pirinc, KartIc, 0f, 338f, 876f, 76f);
            Image skilIkon = Resim("Ikon", serit.transform, null, Color.white, 10f, 8f, 60f, 60f);
            skilIkon.preserveAspect = true;
            so.FindProperty("skilIkon").objectReferenceValue = skilIkon;
            so.FindProperty("skilAd").objectReferenceValue = Yazi("Ad", serit.transform, "Fener Parlaması · 9 sn", EkKalin, 28f, Safran, TextAlignmentOptions.MidlineLeft, 84f, 8f, 330f, 60f);
            so.FindProperty("skilOzet").objectReferenceValue = Yazi("Ozet", serit.transform, "", Kalin, 23f, Krem, TextAlignmentOptions.MidlineLeft, 424f, 8f, 438f, 60f);
            SerializedProperty ikonlari = so.FindProperty("skilIkonlari");
            ikonlari.arraySize = Skiller.Tumu.Length;
            for (int i = 0; i < Skiller.Tumu.Length; i++)
                ikonlari.GetArrayElementAtIndex(i).objectReferenceValue = Savas06SinifKurucu.SkilIkonu(Skiller.Tumu[i].Tur);

            string[] olculer = { "Hasar", "Menzil", "Vuruş aralığı" };
            for (int i = 0; i < 3; i++)
            {
                Image kutu = Cerceveli("Olcu" + i, panel, Tas, KartIc, i * 300f, 426f, 276f, 84f);
                Yazi("Ad", kutu.transform, olculer[i], Kalin, 22f, KremSoluk, TextAlignmentOptions.Center, 12f, 6f, 252f, 30f);
                Yazi("Deger", kutu.transform, "0", EkKalin, 38f, Safran, TextAlignmentOptions.Center, 12f, 34f, 252f, 46f);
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
            zemin = Cerceveli(ad, panel, Tas, KartIc, x, 140f, 207f, 186f, 6f);
            zemin.raycastTarget = true;
            var buton = zemin.gameObject.AddComponent<Button>();
            buton.transition = Selectable.Transition.None;

            // Simge üstte, ad ve kısa not altında.
            Resim("Ikon", zemin.transform, ikon, Color.white, 58f, 12f, 91f, 91f).preserveAspect = true;
            Yazi("Ad", zemin.transform, isim, EkKalin, 27f, Krem, TextAlignmentOptions.Center, 10f, 106f, 187f, 38f);
            Yazi("Alt", zemin.transform, aciklama, Kalin, 21f, KremSoluk, TextAlignmentOptions.Center, 10f, 144f, 187f, 30f);
            Resim("SecimIsareti", zemin.transform, sp["Onay"], Color.white, 155f, 8f, 44f, 44f).gameObject.SetActive(false);
            return buton;
        }

        private static Sprite SinifIkonu(Dictionary<string, Sprite> sp, SilahTuru silah)
        {
            switch (silah)
            {
                case SilahTuru.KokCekici: return SecimSprite("IkonCekic");
                case SilahTuru.TohumAsasi: return sp["Asa"];
                case SilahTuru.IsikEldiveni: return sp["Eldiven"];
                default: return SecimSprite("IkonIgne");
            }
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
                    foreach (SinifTanimi s in Siniflar.Tumu)
                        Resim("Ikon_" + s.Id, t, SinifIkonu(sp, s.Silah), Color.white, 22f, 36f, 84f, 84f).preserveAspect = true;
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
