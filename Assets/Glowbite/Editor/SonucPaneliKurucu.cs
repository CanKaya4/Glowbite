using System.Collections.Generic;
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
    /// <summary>Zafer / Düştü ekranı: pirinç ayraçlı başlık, parşömen Polen dökümü, rozet şeridi, bilet butonlar.</summary>
    public static class SonucPaneliKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";

        [MenuItem("Glowbite/GorselV2/14 Sonuc Panelini Yenile")]
        public static void SahneyiYenile()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("SONUC14_HATA: Once Play modundan cikin.");
                return;
            }
            Scene sahne = SceneManager.GetActiveScene();
            if (sahne.path != SahneYolu)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                sahne = EditorSceneManager.OpenScene(SahneYolu);
            }

            var ctrl = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>();
            var safe = Object.FindAnyObjectByType<GuvenliAlanUyarlayici>();
            if (ctrl == null || safe == null)
            {
                Debug.LogError("SONUC14_HATA: Savas3DOyunKontrolcu veya guvenli alan bulunamadi.");
                return;
            }

            Transform eski = safe.transform.Find("SonucPaneli");
            int sira = eski != null ? eski.GetSiblingIndex() : safe.transform.childCount;
            if (eski != null) Object.DestroyImmediate(eski.gameObject);

            var so = new SerializedObject(ctrl);
            Kur(safe.transform, so).SetSiblingIndex(sira);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("SONUC14_PANEL_KURULDU");
        }

        public static Transform Kur(Transform guvenliAlan, SerializedObject ctrlSo)
        {
            Dictionary<string, Sprite> sp = Uret();

            RectTransform panel = Kutu("SonucPaneli", guvenliAlan);
            Doldur(panel);
            var gorunum = panel.gameObject.AddComponent<SonucGorunumu>();

            // Karartma güvenli alan boşluklarını da örter.
            Image karartma = Resim("Karartma", panel, null, new Color(Murekkep.r, Murekkep.g, Murekkep.b, 0.82f), 0f, 0f, 1f, 1f);
            karartma.raycastTarget = true;
            Doldur(karartma.rectTransform, -400f);

            Image kart = Resim("SonucKart", panel, Kart, Pirinc, 0f, 0f, 920f, 1240f);
            kart.rectTransform.anchorMin = kart.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            kart.rectTransform.anchoredPosition = Vector2.zero;
            Transform k = kart.transform;
            Image cam = Resim("Cam", k, sp["GeceCam"], Color.white, 0f, 0f, 1f, 1f);
            Doldur(cam.rectTransform, 4f);

            TMP_Text baslik = Yazi("Baslik", k, "ZAFER!", EkKalin, 100f, Safran, TextAlignmentOptions.Center, 40f, 36f, 840f, 124f);
            TMP_Text altBilgi = Yazi("AltBilgi", k, "Cam Sera · Dalga 5/5", Kalin, 30f, KremSoluk, TextAlignmentOptions.Center, 40f, 164f, 840f, 44f);
            Ayrac("Ayrac", k, 100f, 216f, 720f);

            Image dokum = Resim("Dokum", k, sp["ParsomenDokum"], Color.white, 48f, 254f, 824f, 470f);
            RectTransform satirlar = Yerles(Kutu("Satirlar", dokum.transform), 56f, 24f, 712f, 422f);
            var duzen = satirlar.gameObject.AddComponent<VerticalLayoutGroup>();
            duzen.childAlignment = TextAnchor.MiddleCenter;
            duzen.childControlWidth = duzen.childControlHeight = false;
            duzen.childForceExpandWidth = duzen.childForceExpandHeight = false;

            TMP_Text dalga = Satir(satirlar, "Dalga", "Dalga", out _);
            TMP_Text dusman = Satir(satirlar, "Dusman", "Düşman", out _);
            TMP_Text jenerator = Satir(satirlar, "Jenerator", "Jeneratör", out _);
            TMP_Text zafer = Satir(satirlar, "Zafer", "Zafer ve bölüm", out _);
            TMP_Text sera = Satir(satirlar, "Sera", "Sera bonusu", out GameObject seraSatir);

            RectTransform cizgi = Yerles(Kutu("Cizgi", satirlar), 0f, 0f, 712f, 18f);
            Resim("Hat", cizgi, null, new Color(Murekkep.r, Murekkep.g, Murekkep.b, 0.55f), 0f, 7f, 712f, 4f);

            RectTransform toplamSatir = Yerles(Kutu("Toplam", satirlar), 0f, 0f, 712f, 84f);
            Yazi("Ad", toplamSatir, "TOPLAM", EkKalin, 40f, Murekkep, TextAlignmentOptions.MidlineLeft, 0f, 0f, 300f, 84f);
            TMP_Text toplam = Yazi("Deger", toplamSatir, "+0 Polen", EkKalin, 58f, Murekkep, TextAlignmentOptions.MidlineRight, 312f, 0f, 400f, 84f);

            TMP_Text cuzdan = Yazi("Cuzdan", k, "Cüzdanda 0 Polen", Kalin, 28f, KremSoluk, TextAlignmentOptions.Center, 40f, 740f, 840f, 40f);

            Image rozet = Resim("YeniBolumRozet", k, sp["Rozet"], Nane, 80f, 800f, 760f, 88f);
            TMP_Text rozetYazi = Yazi("Metin", rozet.transform, "Yeni bölüm açıldı", EkKalin, 34f, Murekkep, TextAlignmentOptions.Center, 44f, 14f, 672f, 60f);

            // Yenilgide rozetin yerine gelir; ikisi aynı anda görünmez.
            ModernButonEfekti kayitDevam = Buton("KayitDevamButon", k, sp["BiletBuyuk"], Nane, "6. DALGADAN DEVAM", EkKalin, 42f, Murekkep, 140f, 788f, 120f);

            ModernButonEfekti tekrar = Buton("TekrarButon", k, sp["BiletBuyuk"], Safran, "TEKRAR OYNA", EkKalin, 52f, Murekkep, 140f, 920f, 136f);
            ModernButonEfekti menu = Buton("SonucMenuButon", k, sp["BiletCerceve"], Pirinc, "ANA MENÜ", Kalin, 40f, Krem, 140f, 1078f, 116f);

            var so = new SerializedObject(gorunum);
            so.FindProperty("baslik").objectReferenceValue = baslik;
            so.FindProperty("altBilgi").objectReferenceValue = altBilgi;
            so.FindProperty("dalga").objectReferenceValue = dalga;
            so.FindProperty("dusman").objectReferenceValue = dusman;
            so.FindProperty("jenerator").objectReferenceValue = jenerator;
            so.FindProperty("zafer").objectReferenceValue = zafer;
            so.FindProperty("sera").objectReferenceValue = sera;
            so.FindProperty("seraSatir").objectReferenceValue = seraSatir;
            so.FindProperty("toplam").objectReferenceValue = toplam;
            so.FindProperty("cuzdan").objectReferenceValue = cuzdan;
            so.FindProperty("yeniBolumRozet").objectReferenceValue = rozet.gameObject;
            so.FindProperty("yeniBolumYazi").objectReferenceValue = rozetYazi;
            so.FindProperty("kayitButon").objectReferenceValue = kayitDevam;
            so.FindProperty("kayitYazi").objectReferenceValue = kayitDevam.GetComponentInChildren<TMP_Text>(true);
            so.FindProperty("tekrarYazi").objectReferenceValue = tekrar.GetComponentInChildren<TMP_Text>(true);
            so.ApplyModifiedPropertiesWithoutUndo();

            ctrlSo.FindProperty("sonucPanel").objectReferenceValue = panel.gameObject;
            ctrlSo.FindProperty("sonucGorunumu").objectReferenceValue = gorunum;
            ctrlSo.FindProperty("tekrarButon").objectReferenceValue = tekrar;
            ctrlSo.FindProperty("sonucMenuButon").objectReferenceValue = menu;

            panel.gameObject.SetActive(false);
            return panel;
        }

        private static TMP_Text Satir(Transform satirlar, string ad, string etiket, out GameObject satir)
        {
            RectTransform rt = Yerles(Kutu(ad + "Satir", satirlar), 0f, 0f, 712f, 62f);
            satir = rt.gameObject;
            Yazi("Ad", rt, etiket, Kalin, 34f, Murekkep, TextAlignmentOptions.MidlineLeft, 0f, 0f, 460f, 62f);
            return Yazi("Deger", rt, "+0", EkKalin, 38f, Murekkep, TextAlignmentOptions.MidlineRight, 472f, 0f, 240f, 62f);
        }

        private static ModernButonEfekti Buton(string ad, Transform kart, Sprite sprite, Color renk, string metin, TMP_FontAsset font,
            float boyut, Color yaziRenk, float x, float y, float yukseklik)
        {
            Image img = Resim(ad, kart, sprite, renk, x, y, 640f, yukseklik);
            img.raycastTarget = true;
            var buton = img.gameObject.AddComponent<ModernButonEfekti>();
            Yazi("Etiket", img.transform, metin, font, boyut, yaziRenk, TextAlignmentOptions.Center, 40f, 8f, 560f, yukseklik - 16f);
            return buton;
        }
    }
}
