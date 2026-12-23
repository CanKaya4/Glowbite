using System.Collections.Generic;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    public static class AnaMenuV2UiKurucu
    {
        private const string Menu01UiKlasor = "Assets/Glowbite/Art/UI/Menu01";
        private const string Menu01IkonKlasor = Menu01UiKlasor + "/Ikonlar";
        private const string FallbackTmpFontYolu = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        private static readonly Color Ink = new Color(0.02352941f, 0.1450980f, 0.2f, 1f);            // #062533
        private static readonly Color InkBar = new Color(0.02352941f, 0.1450980f, 0.2f, 0.98f);
        private static readonly Color InkPanel = new Color(0.02745098f, 0.1450980f, 0.2039216f, 0.98f);
        private static readonly Color InkCard = new Color(0.05490196f, 0.20f, 0.2666667f, 1f);      // #0E3344
        private static readonly Color InkCardBorder = new Color(0.22f, 0.384f, 0.439f, 0.85f);      // #386270
        private static readonly Color PerdeCol = new Color(0.012f, 0.078f, 0.118f, 0.84f);          // #03141E
        private static readonly Color Slate = new Color(0.1803922f, 0.3019608f, 0.3529412f, 1f);    // #2E4D5A
        private static readonly Color SlateDark = new Color(0.094f, 0.22f, 0.275f, 1f);             // #183846
        private static readonly Color Cream = new Color(0.9882353f, 0.9058824f, 0.7450981f, 1f);    // #FCE7BE
        private static readonly Color CreamSoft = new Color(0.9882353f, 0.9058824f, 0.7450981f, 0.78f);
        private static readonly Color Sun = new Color(0.9882353f, 0.7215686f, 0.1764706f, 1f);      // #FCB82D
        private static readonly Color Mint = new Color(0.4039216f, 0.8980392f, 0.7843137f, 1f);     // #67E5C8
        private static readonly Color AltCizgi = new Color(0.388f, 0.663f, 0.678f, 0.85f);          // #63A9AD

        public static void Kur(
            Camera uiKamera,
            SeraSesKontrolcu ses,
            TMP_FontAsset boldFont,
            TMP_FontAsset extraBoldFont,
            out Canvas canvas,
            out GuvenliAlanUyarlayici safeArea,
            out AnaMenuV2Kontrolcu uiKontrolcu)
        {
            Dictionary<string, Sprite> sp = AnaMenuV2UiVarlikUretici.TumSpriteLariUretVeYukle();
            TMP_FontAsset fontBold = boldFont != null ? boldFont : AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackTmpFontYolu);
            TMP_FontAsset fontExtra = extraBoldFont != null ? extraBoldFont : fontBold;

            Sprite spLogo = Menu01Sprite(Menu01UiKlasor + "/GlowbiteLogo.png");
            Sprite spBilet = Menu01Sprite(Menu01UiKlasor + "/Bilet.png");
            Sprite spAvatar = Menu01Sprite(Menu01IkonKlasor + "/Avatar.png");
            Sprite spSeviye = Menu01Sprite(Menu01IkonKlasor + "/Seviye.png");
            Sprite spPolen = Menu01Sprite(Menu01IkonKlasor + "/Polen.png");
            Sprite spAyar = Menu01Sprite(Menu01IkonKlasor + "/Ayar.png");
            Sprite spFiliz = Menu01Sprite(Menu01IkonKlasor + "/Filiz.png");
            Sprite spGit = Menu01Sprite(Menu01IkonKlasor + "/Git.png");
            Sprite spSera = Menu01Sprite(Menu01IkonKlasor + "/Sera.png");
            Sprite spAtolye = Menu01Sprite(Menu01IkonKlasor + "/Atolye.png");
            Sprite spOyna = Menu01Sprite(Menu01IkonKlasor + "/Oyna.png");
            Sprite spIstasyon = Menu01Sprite(Menu01IkonKlasor + "/Istasyon.png");
            Sprite spProfil = Menu01Sprite(Menu01IkonKlasor + "/Profil.png");
            Sprite kartSprite = SpriteGetir(sp, "UI_Yuvarlak_Kart");

            int uiLayer = LayerMask.NameToLayer("UI");
            if (uiLayer < 0) uiLayer = 5;

            // ---- Ana Canvas (ScreenSpaceOverlay: 3B ışık ve Bloom UI'ı asla yutmaz!) ----
            GameObject canvasGo = YeniObje("AnaMenuV2Canvas", null, uiLayer);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0f;

            canvasGo.AddComponent<GraphicRaycaster>();
            uiKontrolcu = canvasGo.AddComponent<AnaMenuV2Kontrolcu>();

            // SafeArea dışında üst yumuşak okunaklılık degradesi
            GameObject ustDegradeGo = YeniUi("UstDegrade", canvasGo.transform, uiLayer);
            var ustDegradeRt = ustDegradeGo.GetComponent<RectTransform>();
            ustDegradeRt.anchorMin = new Vector2(0f, 1f);
            ustDegradeRt.anchorMax = new Vector2(1f, 1f);
            ustDegradeRt.pivot = new Vector2(0.5f, 1f);
            ustDegradeRt.anchoredPosition = Vector2.zero;
            ustDegradeRt.sizeDelta = new Vector2(0f, 260f);
            var ustDegradeImg = ustDegradeGo.AddComponent<Image>();
            ustDegradeImg.sprite = SpriteGetir(sp, "UI_Ust_Degrade");
            ustDegradeImg.color = new Color(1f, 1f, 1f, 0.72f);
            ustDegradeImg.raycastTarget = false;

            // ---- SafeArea ----
            GameObject safeGo = YeniUi("SafeArea", canvasGo.transform, uiLayer);
            var safeRt = safeGo.GetComponent<RectTransform>();
            safeRt.anchorMin = Vector2.zero;
            safeRt.anchorMax = Vector2.one;
            safeRt.offsetMin = Vector2.zero;
            safeRt.offsetMax = Vector2.zero;
            safeArea = safeGo.AddComponent<GuvenliAlanUyarlayici>();

            // ---- 1) Hesap Şeridi [0, 0, 1080, 156] ----
            GameObject hesapGo = YeniUi("HesapSeridi", safeGo.transform, uiLayer);
            var hesapRt = hesapGo.GetComponent<RectTransform>();
            hesapRt.anchorMin = new Vector2(0f, 1f);
            hesapRt.anchorMax = new Vector2(1f, 1f);
            hesapRt.pivot = new Vector2(0.5f, 1f);
            hesapRt.anchoredPosition = Vector2.zero;
            hesapRt.sizeDelta = new Vector2(0f, 156f);

            // Sol Avatar (Aktarim/UI/Ikonlar/Avatar.png, renkli)
            GameObject avatarKok = YeniUi("AvatarCerceve", hesapGo.transform, uiLayer);
            var avatarRt = avatarKok.GetComponent<RectTransform>();
            avatarRt.anchorMin = new Vector2(0f, 0.5f);
            avatarRt.anchorMax = new Vector2(0f, 0.5f);
            avatarRt.pivot = new Vector2(0f, 0.5f);
            avatarRt.anchoredPosition = new Vector2(36f, 0f);
            avatarRt.sizeDelta = new Vector2(114f, 114f);

            var avatarImg = avatarKok.AddComponent<Image>();
            avatarImg.sprite = spAvatar;
            avatarImg.color = Color.white;
            avatarImg.preserveAspect = true;
            avatarImg.raycastTarget = false;

            // Seviye Rozeti (Seviye.png, sağ-alt)
            GameObject rozetGo = YeniUi("SeviyeRozet", avatarKok.transform, uiLayer);
            var rozetRt = rozetGo.GetComponent<RectTransform>();
            rozetRt.anchorMin = new Vector2(1f, 0f);
            rozetRt.anchorMax = new Vector2(1f, 0f);
            rozetRt.pivot = new Vector2(0.5f, 0.5f);
            rozetRt.anchoredPosition = new Vector2(-10f, 10f);
            rozetRt.sizeDelta = new Vector2(52f, 52f);
            var rozetImg = rozetGo.AddComponent<Image>();
            rozetImg.sprite = spSeviye != null ? spSeviye : SpriteGetir(sp, "UI_Daire_Maske");
            rozetImg.color = Sun;
            rozetImg.preserveAspect = true;
            rozetImg.raycastTarget = false;

            TextMeshProUGUI seviyeTmp = TmpOlustur("SeviyeMetin", rozetGo.transform, uiLayer, fontExtra, "1", 28f, Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchDoldur(seviyeTmp.rectTransform, 0f);

            // Oyuncu Adı (172 px'ten başlar, maks genişlik 380 px, Ellipsis)
            TextMeshProUGUI adTmp = TmpOlustur("OyuncuAdi", hesapGo.transform, uiLayer, fontBold, "Ali", 44f, Cream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            var adRt = adTmp.rectTransform;
            adRt.anchorMin = new Vector2(0f, 0.5f);
            adRt.anchorMax = new Vector2(0f, 0.5f);
            adRt.pivot = new Vector2(0f, 0.5f);
            adRt.anchoredPosition = new Vector2(172f, 0f);
            adRt.sizeDelta = new Vector2(380f, 64f);
            adTmp.textWrappingMode = TextWrappingModes.NoWrap;
            adTmp.overflowMode = TextOverflowModes.Ellipsis;
            GolgeEkle(adTmp.gameObject, new Vector2(0f, -2f), 0.65f);

            // Ayarlar Butonu (144x144 = 48x48 dp)
            GameObject ayarlarGo = YeniUi("AyarlarButon", hesapGo.transform, uiLayer);
            var ayarlarRt = ayarlarGo.GetComponent<RectTransform>();
            ayarlarRt.anchorMin = new Vector2(1f, 0.5f);
            ayarlarRt.anchorMax = new Vector2(1f, 0.5f);
            ayarlarRt.pivot = new Vector2(1f, 0.5f);
            ayarlarRt.anchoredPosition = new Vector2(-12f, 0f);
            ayarlarRt.sizeDelta = new Vector2(144f, 144f);
            var ayarlarHit = ayarlarGo.AddComponent<Image>();
            ayarlarHit.color = new Color(1f, 1f, 1f, 0f);
            ayarlarHit.raycastTarget = true;
            var ayarlarBtn = ayarlarGo.AddComponent<Button>();
            ayarlarBtn.transition = Selectable.Transition.None;

            GameObject ayarlarIkonGo = YeniUi("Ikon", ayarlarGo.transform, uiLayer);
            var ayarlarIkonRt = ayarlarIkonGo.GetComponent<RectTransform>();
            ayarlarIkonRt.anchorMin = new Vector2(0.5f, 0.5f);
            ayarlarIkonRt.anchorMax = new Vector2(0.5f, 0.5f);
            ayarlarIkonRt.sizeDelta = new Vector2(66f, 66f);
            var ayarlarIkonImg = ayarlarIkonGo.AddComponent<Image>();
            ayarlarIkonImg.sprite = spAyar;
            ayarlarIkonImg.color = Cream;
            ayarlarIkonImg.preserveAspect = true;
            ayarlarIkonImg.raycastTarget = false;

            // Polen Kapsülü
            GameObject polenKapsulGo = YeniUi("PolenKapsul", hesapGo.transform, uiLayer);
            var polenKapsulRt = polenKapsulGo.GetComponent<RectTransform>();
            polenKapsulRt.anchorMin = new Vector2(1f, 0.5f);
            polenKapsulRt.anchorMax = new Vector2(1f, 0.5f);
            polenKapsulRt.pivot = new Vector2(1f, 0.5f);
            polenKapsulRt.anchoredPosition = new Vector2(-168f, 0f);
            polenKapsulRt.sizeDelta = new Vector2(280f, 68f);

            var polenLayout = polenKapsulGo.AddComponent<HorizontalLayoutGroup>();
            polenLayout.childAlignment = TextAnchor.MiddleRight;
            polenLayout.spacing = 12f;
            polenLayout.childControlWidth = false;
            polenLayout.childControlHeight = false;
            polenLayout.childForceExpandWidth = false;
            polenLayout.childForceExpandHeight = false;

            GameObject polenIkonGo = YeniUi("PolenIkon", polenKapsulGo.transform, uiLayer);
            polenIkonGo.GetComponent<RectTransform>().sizeDelta = new Vector2(54f, 54f);
            var polenIkonImg = polenIkonGo.AddComponent<Image>();
            polenIkonImg.sprite = spPolen;
            polenIkonImg.color = Sun;
            polenIkonImg.preserveAspect = true;
            polenIkonImg.raycastTarget = false;

            TextMeshProUGUI polenTmp = TmpOlustur("PolenMetin", polenKapsulGo.transform, uiLayer, fontBold, "240", 44f, Cream, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            polenTmp.rectTransform.sizeDelta = new Vector2(190f, 64f);
            polenTmp.textWrappingMode = TextWrappingModes.NoWrap;
            GolgeEkle(polenTmp.gameObject, new Vector2(0f, -2f), 0.65f);

            // ---- 2) Gerçek Şeffaf Glowbite Logo (merkez 180,81 -> 540,243 @1080x1920, boyut 720x240) ----
            GameObject logoGo = YeniUi("GlowbiteLogo", safeGo.transform, uiLayer);
            var logoRt = logoGo.GetComponent<RectTransform>();
            logoRt.anchorMin = new Vector2(0.5f, 1f);
            logoRt.anchorMax = new Vector2(0.5f, 1f);
            logoRt.pivot = new Vector2(0.5f, 0.5f);
            logoRt.anchoredPosition = new Vector2(0f, -243f);
            logoRt.sizeDelta = new Vector2(720f, 240f);
            var logoImg = logoGo.AddComponent<Image>();
            logoImg.sprite = spLogo;
            logoImg.color = Color.white;
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;

            // ---- 3) Bölüm Konum (Biletin üstünde, bottom = 500) ----
            GameObject konumGo = YeniUi("BolumKonum", safeGo.transform, uiLayer);
            var konumRt = konumGo.GetComponent<RectTransform>();
            konumRt.anchorMin = new Vector2(0.5f, 0f);
            konumRt.anchorMax = new Vector2(0.5f, 0f);
            konumRt.pivot = new Vector2(0.5f, 0f);
            konumRt.anchoredPosition = new Vector2(0f, 500f);
            konumRt.sizeDelta = new Vector2(760f, 56f);

            var konumLayout = konumGo.AddComponent<HorizontalLayoutGroup>();
            konumLayout.childAlignment = TextAnchor.MiddleCenter;
            konumLayout.spacing = 12f;
            konumLayout.childControlWidth = false;
            konumLayout.childControlHeight = false;
            konumLayout.childForceExpandWidth = false;
            konumLayout.childForceExpandHeight = false;

            GameObject konumFilizGo = YeniUi("KonumFiliz", konumGo.transform, uiLayer);
            konumFilizGo.GetComponent<RectTransform>().sizeDelta = new Vector2(44f, 44f);
            var konumFilizImg = konumFilizGo.AddComponent<Image>();
            konumFilizImg.sprite = spFiliz;
            konumFilizImg.color = Sun;
            konumFilizImg.preserveAspect = true;
            konumFilizImg.raycastTarget = false;

            TextMeshProUGUI konumTmp = TmpOlustur("KonumMetin", konumGo.transform, uiLayer, fontBold, "Cam Sera  •  Dalga 1", 40f, Cream, FontStyles.Bold, TextAlignmentOptions.Center);
            konumTmp.rectTransform.sizeDelta = new Vector2(560f, 56f);
            konumTmp.textWrappingMode = TextWrappingModes.NoWrap;
            GolgeEkle(konumTmp.gameObject, new Vector2(0f, -3f), 0.85f);

            // ---- 4) Bilet Buton (hit alanı sabit: 720x180 @ bottom = 294 -> (60,482,240,60) @360x640) ----
            GameObject biletDisGo = YeniUi("BiletButon", safeGo.transform, uiLayer);
            var biletDisRt = biletDisGo.GetComponent<RectTransform>();
            biletDisRt.anchorMin = new Vector2(0.5f, 0f);
            biletDisRt.anchorMax = new Vector2(0.5f, 0f);
            biletDisRt.pivot = new Vector2(0.5f, 0f);
            biletDisRt.anchoredPosition = new Vector2(0f, 294f);
            biletDisRt.sizeDelta = new Vector2(720f, 180f);
            var biletHit = biletDisGo.AddComponent<Image>();
            biletHit.color = new Color(1f, 1f, 1f, 0f);
            biletHit.raycastTarget = true;

            GameObject biletYuzeyGo = YeniUi("BiletGorselYuzey", biletDisGo.transform, uiLayer);
            var biletYuzeyRt = biletYuzeyGo.GetComponent<RectTransform>();
            biletYuzeyRt.anchorMin = new Vector2(0.5f, 0.5f);
            biletYuzeyRt.anchorMax = new Vector2(0.5f, 0.5f);
            biletYuzeyRt.pivot = new Vector2(0.5f, 0.5f);
            biletYuzeyRt.anchoredPosition = Vector2.zero;
            biletYuzeyRt.sizeDelta = new Vector2(732f, 243f);
            var biletImg = biletYuzeyGo.AddComponent<Image>();
            biletImg.sprite = spBilet != null ? spBilet : SpriteGetir(sp, "UI_Bilet_Safran");
            biletImg.color = Color.white;
            biletImg.preserveAspect = true;
            biletImg.raycastTarget = false;

            // Sol oynat ikonu (Git.png) -> (94,512) @360x640
            GameObject oynatGo = YeniUi("OynatIkon", biletYuzeyGo.transform, uiLayer);
            var oynatRt = oynatGo.GetComponent<RectTransform>();
            oynatRt.anchorMin = new Vector2(0f, 0.5f);
            oynatRt.anchorMax = new Vector2(0f, 0.5f);
            oynatRt.pivot = new Vector2(0.5f, 0.5f);
            oynatRt.anchoredPosition = new Vector2(108f, 0f);
            oynatRt.sizeDelta = new Vector2(84f, 84f);
            var oynatImg = oynatGo.AddComponent<Image>();
            oynatImg.sprite = spGit != null ? spGit : SpriteGetir(sp, "UI_Ikon_OynatDolu");
            oynatImg.color = Ink;
            oynatImg.preserveAspect = true;
            oynatImg.raycastTarget = false;

            // Kesik dikey ayraç (bilet üstünde ayrı elemanlar)
            GameObject kesikGrup = YeniUi("KesikCizgi", biletYuzeyGo.transform, uiLayer);
            var kesikGrupRt = kesikGrup.GetComponent<RectTransform>();
            kesikGrupRt.anchorMin = new Vector2(0f, 0.5f);
            kesikGrupRt.anchorMax = new Vector2(0f, 0.5f);
            kesikGrupRt.pivot = new Vector2(0.5f, 0.5f);
            kesikGrupRt.anchoredPosition = new Vector2(195f, 0f);
            kesikGrupRt.sizeDelta = new Vector2(10f, 138f);
            for (int k = 0; k < 6; k++)
            {
                GameObject seg = YeniUi("Kesik_" + k, kesikGrup.transform, uiLayer);
                var segRt = seg.GetComponent<RectTransform>();
                segRt.anchorMin = new Vector2(0.5f, 0.5f);
                segRt.anchorMax = new Vector2(0.5f, 0.5f);
                segRt.pivot = new Vector2(0.5f, 0.5f);
                segRt.anchoredPosition = new Vector2(0f, 58f - k * 23f);
                segRt.sizeDelta = new Vector2(7f, 13f);
                var segImg = seg.AddComponent<Image>();
                segImg.color = Ink;
                segImg.raycastTarget = false;
            }

            // DEVAM ET dinamik TMP metni
            TextMeshProUGUI devamTmp = TmpOlustur("DevamEtMetin", biletYuzeyGo.transform, uiLayer, fontExtra, "DEVAM ET", 58f, Ink, FontStyles.Bold, TextAlignmentOptions.Center);
            var devamRt = devamTmp.rectTransform;
            devamRt.anchorMin = new Vector2(0f, 0f);
            devamRt.anchorMax = new Vector2(1f, 1f);
            devamRt.offsetMin = new Vector2(214f, 0f);
            devamRt.offsetMax = new Vector2(-42f, 0f);
            devamTmp.characterSpacing = 1.8f;
            devamTmp.textWrappingMode = TextWrappingModes.NoWrap;

            var biletKontrolcu = biletDisGo.AddComponent<BiletButonKontrolcu>();
            biletKontrolcu.Bagla(biletYuzeyRt, biletImg);

            // ---- 5) Koyu Perde + Giriş Engeli (panel açıkken arka bileti %100 kilitler) ----
            GameObject perdeGo = YeniUi("CekmecePerde", safeGo.transform, uiLayer);
            var perdeRt = perdeGo.GetComponent<RectTransform>();
            perdeRt.anchorMin = Vector2.zero;
            perdeRt.anchorMax = Vector2.one;
            perdeRt.offsetMin = new Vector2(-100f, -300f);
            perdeRt.offsetMax = new Vector2(100f, 300f);
            var perdeImg = perdeGo.AddComponent<Image>();
            perdeImg.color = PerdeCol;
            perdeImg.raycastTarget = true;
            var perdeBtn = perdeGo.AddComponent<Button>();
            perdeBtn.transition = Selectable.Transition.None;
            perdeGo.SetActive(false);

            // ---- 6) Çekmeceler (Koyu Perde'nin üstünde, Alt Menü'nün arkasında) ----
            GameObject cekmeceKok = YeniUi("CekmeceKok", safeGo.transform, uiLayer);
            var cekmeceRt = cekmeceKok.GetComponent<RectTransform>();
            cekmeceRt.anchorMin = new Vector2(0.5f, 0f);
            cekmeceRt.anchorMax = new Vector2(0.5f, 0f);
            cekmeceRt.pivot = new Vector2(0.5f, 0f);
            cekmeceRt.anchoredPosition = new Vector2(0f, 320f);
            cekmeceRt.sizeDelta = new Vector2(972f, 820f);

            var cekmeceGrup = cekmeceKok.AddComponent<CanvasGroup>();
            var cekmeceKenar = cekmeceKok.AddComponent<Image>();
            cekmeceKenar.sprite = kartSprite;
            cekmeceKenar.type = Image.Type.Sliced;
            cekmeceKenar.color = InkCardBorder;
            cekmeceKenar.raycastTarget = true;

            GameObject cekmeceIcGo = YeniUi("CekmeceIcZemin", cekmeceKok.transform, uiLayer);
            StretchDoldur(cekmeceIcGo.GetComponent<RectTransform>(), 4f);
            var cekmeceIcImg = cekmeceIcGo.AddComponent<Image>();
            cekmeceIcImg.sprite = kartSprite;
            cekmeceIcImg.type = Image.Type.Sliced;
            cekmeceIcImg.color = InkPanel;
            cekmeceIcImg.raycastTarget = false;

            // Üst ince safran vurgu şeridi
            GameObject vurguGo = YeniUi("UstVurguSerit", cekmeceKok.transform, uiLayer);
            var vurguRt = vurguGo.GetComponent<RectTransform>();
            vurguRt.anchorMin = new Vector2(0.5f, 1f);
            vurguRt.anchorMax = new Vector2(0.5f, 1f);
            vurguRt.pivot = new Vector2(0.5f, 1f);
            vurguRt.anchoredPosition = new Vector2(0f, -20f);
            vurguRt.sizeDelta = new Vector2(140f, 8f);
            var vurguImg = vurguGo.AddComponent<Image>();
            vurguImg.sprite = kartSprite;
            vurguImg.type = Image.Type.Sliced;
            vurguImg.color = Sun;
            vurguImg.raycastTarget = false;

            // Kapat butonu (sağ üst, 144x144 = 48x48 dp)
            GameObject kapatGo = YeniUi("KapatButon", cekmeceKok.transform, uiLayer);
            var kapatRt = kapatGo.GetComponent<RectTransform>();
            kapatRt.anchorMin = new Vector2(1f, 1f);
            kapatRt.anchorMax = new Vector2(1f, 1f);
            kapatRt.pivot = new Vector2(1f, 1f);
            kapatRt.anchoredPosition = new Vector2(-12f, -12f);
            kapatRt.sizeDelta = new Vector2(144f, 144f);
            var kapatHit = kapatGo.AddComponent<Image>();
            kapatHit.color = new Color(1f, 1f, 1f, 0f);
            kapatHit.raycastTarget = true;
            var kapatBtn = kapatGo.AddComponent<Button>();
            kapatBtn.transition = Selectable.Transition.None;
            TextMeshProUGUI kapatTmp = TmpOlustur("X", kapatGo.transform, uiLayer, fontExtra, "×", 64f, Cream, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchDoldur(kapatTmp.rectTransform, 0f);

            // ---- SERA PANELİ (Kartlı, temiz ve okunaklı!) ----
            GameObject seraPanel = SeraPaneliOlustur(cekmeceKok.transform, uiLayer, kartSprite, fontBold, fontExtra, spSera, spFiliz);

            // ---- ATÖLYE PANELİ ----
            GameObject atolyePanel = YeniUi("AtolyePanel", cekmeceKok.transform, uiLayer);
            StretchDoldur(atolyePanel.GetComponent<RectTransform>(), 48f);
            PanelBaslikSatiri(atolyePanel.transform, uiLayer, fontExtra, fontBold, spAtolye, "ATÖLYE", "Silah Seçimi", 0f);

            TextMeshProUGUI atDurum = TmpOlustur("Durum", atolyePanel.transform, uiLayer, fontBold, "Seçili: İğne Tüfeği  •  Hızlı keskin atış", 32f, Cream, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            AnchorUstSol(atDurum.rectTransform, 0f, -138f, 840f, 54f);

            Button igneBtn = KartButonOlustur("IgneTufegiBtn", atolyePanel.transform, uiLayer, kartSprite, fontExtra,
                "İĞNE TÜFEĞİ\n<size=26><color=#FCE7BE>Hızlı • Keskin</color></size>", new Vector2(0f, -220f), new Vector2(418f, 210f), out Image igneZemin);
            Button cekicBtn = KartButonOlustur("KokCekiciBtn", atolyePanel.transform, uiLayer, kartSprite, fontExtra,
                "KÖK ÇEKİCİ\n<size=26><color=#FCE7BE>Geniş Nane Yayı</color></size>", new Vector2(458f, -220f), new Vector2(418f, 210f), out Image cekicZemin);

            TextMeshProUGUI atNot = TmpOlustur("Not", atolyePanel.transform, uiLayer, fontBold, "Seçim sonraki koşuda geçerli olur.", 26f, CreamSoft, FontStyles.Normal, TextAlignmentOptions.BottomLeft);
            var atNotRt = atNot.rectTransform;
            atNotRt.anchorMin = new Vector2(0f, 0f);
            atNotRt.anchorMax = new Vector2(1f, 0f);
            atNotRt.pivot = new Vector2(0f, 0f);
            atNotRt.anchoredPosition = new Vector2(0f, 12f);
            atNotRt.sizeDelta = new Vector2(0f, 48f);

            // ---- İSTASYON PANELİ ----
            GameObject istasyonPanel = YeniUi("IstasyonPanel", cekmeceKok.transform, uiLayer);
            StretchDoldur(istasyonPanel.GetComponent<RectTransform>(), 48f);
            PanelBaslikSatiri(istasyonPanel.transform, uiLayer, fontExtra, fontBold, spIstasyon, "İSTASYON", "Tramvay Hattı · Bakım", 0f);
            TextMeshProUGUI istGovde = TmpOlustur("Govde", istasyonPanel.transform, uiLayer, fontBold,
                "Sonraki sefer: Cam Sera\nKatkı rayı: 2 / 5 tamamlandı.\n\nHat düzenli çalışıyor.", 34f, Cream, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            AnchorUstSol(istGovde.rectTransform, 0f, -148f, 840f, 360f);
            istGovde.lineSpacing = 14f;

            // ---- PROFİL PANELİ ----
            GameObject profilPanel = YeniUi("ProfilPanel", cekmeceKok.transform, uiLayer);
            StretchDoldur(profilPanel.GetComponent<RectTransform>(), 48f);
            PanelBaslikSatiri(profilPanel.transform, uiLayer, fontExtra, fontBold, spProfil, "PROFİL", "Oyuncu Kartı", 0f);
            TextMeshProUGUI profilAdTmp = TmpOlustur("ProfilAd", profilPanel.transform, uiLayer, fontExtra, "Ali", 44f, Cream, FontStyles.Bold, TextAlignmentOptions.TopLeft);
            AnchorUstSol(profilAdTmp.rectTransform, 0f, -140f, 760f, 60f);
            TextMeshProUGUI profilOzetTmp = TmpOlustur("Govde", profilPanel.transform, uiLayer, fontBold,
                "Seviye: 1\nPolen: 240", 33f, Cream, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            AnchorUstSol(profilOzetTmp.rectTransform, 0f, -214f, 840f, 380f);
            profilOzetTmp.lineSpacing = 14f;

            // ---- AYARLAR PANELİ ----
            GameObject ayarlarPanel = YeniUi("AyarlarPanel", cekmeceKok.transform, uiLayer);
            StretchDoldur(ayarlarPanel.GetComponent<RectTransform>(), 48f);
            PanelBaslikSatiri(ayarlarPanel.transform, uiLayer, fontExtra, fontBold, spAyar, "AYARLAR", "Tercihler", 0f);
            Button azBtn = AnahtarSatiriOlustur("AzHareket", ayarlarPanel.transform, uiLayer, kartSprite, fontBold, fontExtra,
                "Az Hareket", -170f, out Image azZemin, out TextMeshProUGUI azLbl);
            Button sesBtn = AnahtarSatiriOlustur("SesAcik", ayarlarPanel.transform, uiLayer, kartSprite, fontBold, fontExtra,
                "Ses Efektleri", -310f, out Image sesZemin, out TextMeshProUGUI sesLbl);

            cekmeceKok.SetActive(false);

            // ---- 7) Alt Menü Çubuğu (en üstte, her zaman erişilebilir) ----
            GameObject altBarBgGo = YeniUi("AltMenuArkaPlan", safeGo.transform, uiLayer);
            var altBarBgRt = altBarBgGo.GetComponent<RectTransform>();
            altBarBgRt.anchorMin = new Vector2(0f, 0f);
            altBarBgRt.anchorMax = new Vector2(1f, 0f);
            altBarBgRt.pivot = new Vector2(0.5f, 0f);
            altBarBgRt.offsetMin = new Vector2(-100f, -240f);
            altBarBgRt.offsetMax = new Vector2(100f, 252f);
            var altBarBgImg = altBarBgGo.AddComponent<Image>();
            altBarBgImg.color = InkBar;
            altBarBgImg.raycastTarget = false;

            GameObject altCizgiGo = YeniUi("AltMenuUstCizgi", safeGo.transform, uiLayer);
            var altCizgiRt = altCizgiGo.GetComponent<RectTransform>();
            altCizgiRt.anchorMin = new Vector2(0f, 0f);
            altCizgiRt.anchorMax = new Vector2(1f, 0f);
            altCizgiRt.pivot = new Vector2(0.5f, 0f);
            altCizgiRt.anchoredPosition = new Vector2(0f, 252f);
            altCizgiRt.sizeDelta = new Vector2(0f, 3f);
            var altCizgiImg = altCizgiGo.AddComponent<Image>();
            altCizgiImg.color = AltCizgi;
            altCizgiImg.raycastTarget = false;

            GameObject altMenuGo = YeniUi("AltMenuCubugu", safeGo.transform, uiLayer);
            var altMenuRt = altMenuGo.GetComponent<RectTransform>();
            altMenuRt.anchorMin = new Vector2(0f, 0f);
            altMenuRt.anchorMax = new Vector2(1f, 0f);
            altMenuRt.pivot = new Vector2(0.5f, 0f);
            altMenuRt.anchoredPosition = Vector2.zero;
            altMenuRt.sizeDelta = new Vector2(0f, 252f);

            string[] sekmeAdlari = { "Sera", "Atölye", "Oyna", "İstasyon", "Profil" };
            Sprite[] sekmeIkonSprites = { spSera, spAtolye, spOyna, spIstasyon, spProfil };
            var sekmeler = new SekmeButonKontrolcu[5];

            for (int i = 0; i < 5; i++)
            {
                GameObject sGo = YeniUi($"nav{i}_{sekmeAdlari[i]}", altMenuGo.transform, uiLayer);
                var sRt = sGo.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(i * 0.2f, 0f);
                sRt.anchorMax = new Vector2((i + 1) * 0.2f, 1f);
                sRt.offsetMin = Vector2.zero;
                sRt.offsetMax = Vector2.zero;

                var sHit = sGo.AddComponent<Image>();
                sHit.color = new Color(1f, 1f, 1f, 0f);
                sHit.raycastTarget = true;

                GameObject grupGo = YeniUi("GorselGrup", sGo.transform, uiLayer);
                StretchDoldur(grupGo.GetComponent<RectTransform>(), 0f);

                GameObject ikonGo = YeniUi("Ikon", grupGo.transform, uiLayer);
                var ikonRt = ikonGo.GetComponent<RectTransform>();
                ikonRt.anchorMin = new Vector2(0.5f, 1f);
                ikonRt.anchorMax = new Vector2(0.5f, 1f);
                ikonRt.pivot = new Vector2(0.5f, 1f);
                ikonRt.anchoredPosition = new Vector2(0f, i == 2 ? -34f : -40f);
                ikonRt.sizeDelta = new Vector2(i == 2 ? 92f : 82f, i == 2 ? 92f : 82f);
                var ikonImg = ikonGo.AddComponent<Image>();
                ikonImg.sprite = sekmeIkonSprites[i];
                ikonImg.color = i == 2 ? Sun : Cream;
                ikonImg.preserveAspect = true;
                ikonImg.raycastTarget = false;

                TextMeshProUGUI lbl = TmpOlustur("Etiket", grupGo.transform, uiLayer, fontBold, sekmeAdlari[i], 34f, i == 2 ? Sun : Cream, FontStyles.Bold, TextAlignmentOptions.Center);
                var lblRt = lbl.rectTransform;
                lblRt.anchorMin = new Vector2(0f, 0f);
                lblRt.anchorMax = new Vector2(1f, 0f);
                lblRt.pivot = new Vector2(0.5f, 0f);
                lblRt.anchoredPosition = new Vector2(0f, 52f);
                lblRt.sizeDelta = new Vector2(0f, 50f);
                lbl.textWrappingMode = TextWrappingModes.NoWrap;

                GameObject barGo = YeniUi("AktifBar", grupGo.transform, uiLayer);
                var barRt = barGo.GetComponent<RectTransform>();
                barRt.anchorMin = new Vector2(0.5f, 0f);
                barRt.anchorMax = new Vector2(0.5f, 0f);
                barRt.pivot = new Vector2(0.5f, 0f);
                barRt.anchoredPosition = new Vector2(0f, 26f);
                barRt.sizeDelta = new Vector2(72f, 9f);
                var barImg = barGo.AddComponent<Image>();
                barImg.sprite = kartSprite;
                barImg.type = Image.Type.Sliced;
                barImg.color = i == 2 ? Sun : new Color(Sun.r, Sun.g, Sun.b, 0f);
                barImg.raycastTarget = false;

                var sk = sGo.AddComponent<SekmeButonKontrolcu>();
                sk.Bagla(i, ikonImg, lbl, barImg, grupGo.GetComponent<RectTransform>());
                sekmeler[i] = sk;
            }

            // ---- Kontrolcü Bağlantıları ----
            uiKontrolcu.TemelBagla(canvas, null, ses, canvasGo);
            uiKontrolcu.HesapBagla(avatarImg, seviyeTmp, adTmp, adRt, polenKapsulRt, polenTmp, ayarlarBtn, ayarlarRt);
            uiKontrolcu.BiletVeSekmeBagla(konumTmp, biletKontrolcu, biletDisRt, sekmeler);
            uiKontrolcu.CekmecePerdeBagla(perdeGo, perdeBtn);
            uiKontrolcu.CekmeceBagla(cekmeceRt, cekmeceGrup, seraPanel, atolyePanel, istasyonPanel, profilPanel, ayarlarPanel, kapatBtn);
            uiKontrolcu.AtolyeBagla(igneBtn, igneZemin, cekicBtn, cekicZemin, atDurum);
            uiKontrolcu.ProfilAyarlarBagla(profilAdTmp, profilOzetTmp, azBtn, azZemin, azLbl, sesBtn, sesZemin, sesLbl);
            uiKontrolcu.ProfiliYenile();
            uiKontrolcu.SekmeSec(AnaMenuV2Kontrolcu.OynaSekmeIndeks, true);
        }

        private static GameObject SeraPaneliOlustur(
            Transform parent,
            int layer,
            Sprite kartSprite,
            TMP_FontAsset fontBold,
            TMP_FontAsset fontExtra,
            Sprite spSera,
            Sprite spFiliz)
        {
            GameObject panel = YeniUi("SeraPanel", parent, layer);
            StretchDoldur(panel.GetComponent<RectTransform>(), 48f);

            PanelBaslikSatiri(panel.transform, layer, fontExtra, fontBold, spSera, "SERA", "Cam Sera Saksıları  ·  3 Yuva", 0f);

            SaksiKartOlustur(panel.transform, layer, kartSprite, fontBold, fontExtra,
                "SaksiKart_1", -150f, spFiliz, Sun, "1. Saksı  •  Altın Filiz", "Sıcak polen ışıltısı",
                "AÇIK", Mint, Ink, null);

            SaksiKartOlustur(panel.transform, layer, kartSprite, fontBold, fontExtra,
                "SaksiKart_2", -298f, spSera, Mint, "2. Saksı  •  Nane Yaprağı", "Cam Sera Dalga 2 hedefi",
                null, Slate, Cream, null);

            SaksiKartOlustur(panel.transform, layer, kartSprite, fontBold, fontExtra,
                "SaksiKart_3", -446f, null, Sun, "3. Saksı  •  Boş Yuva", "Yeni tohum için hazır",
                null, SlateDark, Sun, "+");

            TextMeshProUGUI altNot = TmpOlustur("AltNot", panel.transform, layer, fontBold,
                "Sera çiçekleri koşu ödülleriyle burada açılır.", 26f, CreamSoft, FontStyles.Normal, TextAlignmentOptions.BottomLeft);
            var altNotRt = altNot.rectTransform;
            altNotRt.anchorMin = new Vector2(0f, 0f);
            altNotRt.anchorMax = new Vector2(1f, 0f);
            altNotRt.pivot = new Vector2(0f, 0f);
            altNotRt.anchoredPosition = new Vector2(0f, 8f);
            altNotRt.sizeDelta = new Vector2(0f, 44f);

            return panel;
        }

        private static void SaksiKartOlustur(
            Transform parent,
            int layer,
            Sprite kartSprite,
            TMP_FontAsset fontBold,
            TMP_FontAsset fontExtra,
            string ad,
            float y,
            Sprite ikon,
            Color ikonRenk,
            string baslik,
            string altMetin,
            string rozetYazi,
            Color rozetBg,
            Color rozetFg,
            string ikonYaziFallback)
        {
            GameObject kart = YeniUi(ad, parent, layer);
            AnchorUstSol(kart.GetComponent<RectTransform>(), 0f, y, 876f, 130f);
            var kImg = kart.AddComponent<Image>();
            kImg.sprite = kartSprite;
            kImg.type = Image.Type.Sliced;
            kImg.color = InkCardBorder;
            kImg.raycastTarget = false;

            GameObject ic = YeniUi("Ic", kart.transform, layer);
            StretchDoldur(ic.GetComponent<RectTransform>(), 3f);
            var icImg = ic.AddComponent<Image>();
            icImg.sprite = kartSprite;
            icImg.type = Image.Type.Sliced;
            icImg.color = InkCard;
            icImg.raycastTarget = false;

            // Sol ikon kutusu
            GameObject ikonKutu = YeniUi("IkonKutu", ic.transform, layer);
            var ikRt = ikonKutu.GetComponent<RectTransform>();
            ikRt.anchorMin = new Vector2(0f, 0.5f);
            ikRt.anchorMax = new Vector2(0f, 0.5f);
            ikRt.pivot = new Vector2(0f, 0.5f);
            ikRt.anchoredPosition = new Vector2(20f, 0f);
            ikRt.sizeDelta = new Vector2(84f, 84f);
            var ikBg = ikonKutu.AddComponent<Image>();
            ikBg.sprite = kartSprite;
            ikBg.type = Image.Type.Sliced;
            ikBg.color = SlateDark;
            ikBg.raycastTarget = false;

            if (ikon != null)
            {
                GameObject ig = YeniUi("Ikon", ikonKutu.transform, layer);
                StretchDoldur(ig.GetComponent<RectTransform>(), 16f);
                var iImg = ig.AddComponent<Image>();
                iImg.sprite = ikon;
                iImg.color = ikonRenk;
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;
            }
            else if (!string.IsNullOrEmpty(ikonYaziFallback))
            {
                TextMeshProUGUI plusTmp = TmpOlustur("IkonYazi", ikonKutu.transform, layer, fontExtra, ikonYaziFallback, 52f, ikonRenk, FontStyles.Bold, TextAlignmentOptions.Center);
                StretchDoldur(plusTmp.rectTransform, 0f);
            }

            // Başlık + Alt açıklama
            TextMeshProUGUI bTmp = TmpOlustur("Baslik", ic.transform, layer, fontExtra, baslik, 31f, Cream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            AnchorUstSol(bTmp.rectTransform, 126f, -24f, 520f, 44f);
            bTmp.textWrappingMode = TextWrappingModes.NoWrap;

            TextMeshProUGUI aTmp = TmpOlustur("Alt", ic.transform, layer, fontBold, altMetin, 25f, CreamSoft, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            AnchorUstSol(aTmp.rectTransform, 126f, -68f, 520f, 38f);
            aTmp.textWrappingMode = TextWrappingModes.NoWrap;

            // Sağ durum rozeti: yalnız kullanılabilir yuvada
            if (rozetYazi == null) return;

            GameObject rozet = YeniUi("DurumRozet", ic.transform, layer);
            var rRt = rozet.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(1f, 0.5f);
            rRt.anchorMax = new Vector2(1f, 0.5f);
            rRt.pivot = new Vector2(1f, 0.5f);
            rRt.anchoredPosition = new Vector2(-22f, 0f);
            rRt.sizeDelta = new Vector2(196f, 54f);
            var rImg = rozet.AddComponent<Image>();
            rImg.sprite = kartSprite;
            rImg.type = Image.Type.Sliced;
            rImg.color = rozetBg;
            rImg.raycastTarget = false;

            TextMeshProUGUI rLbl = TmpOlustur("Etiket", rozet.transform, layer, fontExtra, rozetYazi, 24f, rozetFg, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchDoldur(rLbl.rectTransform, 4f);
            rLbl.textWrappingMode = TextWrappingModes.NoWrap;
        }

        private static void PanelBaslikSatiri(
            Transform parent,
            int layer,
            TMP_FontAsset fontExtra,
            TMP_FontAsset fontBold,
            Sprite ikon,
            string baslik,
            string altBaslik,
            float y)
        {
            if (ikon != null)
            {
                GameObject ikGo = YeniUi("BaslikIkon", parent, layer);
                AnchorUstSol(ikGo.GetComponent<RectTransform>(), 0f, y - 6f, 54f, 54f);
                var img = ikGo.AddComponent<Image>();
                img.sprite = ikon;
                img.color = Sun;
                img.preserveAspect = true;
                img.raycastTarget = false;
            }

            float x = ikon != null ? 72f : 0f;
            TextMeshProUGUI bTmp = TmpOlustur("Baslik", parent, layer, fontExtra, baslik, 46f, Sun, FontStyles.Bold, TextAlignmentOptions.TopLeft);
            AnchorUstSol(bTmp.rectTransform, x, y, 640f, 62f);

            TextMeshProUGUI aTmp = TmpOlustur("AltBaslik", parent, layer, fontBold, altBaslik, 26f, CreamSoft, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            AnchorUstSol(aTmp.rectTransform, x, y - 62f, 640f, 38f);
        }

        private static Sprite Menu01Sprite(string yol)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        }

        private static GameObject YeniObje(string ad, Transform parent, int layer)
        {
            var go = new GameObject(ad);
            go.layer = layer;
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        private static GameObject YeniUi(string ad, Transform parent, int layer)
        {
            var go = new GameObject(ad, typeof(RectTransform));
            go.layer = layer;
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchDoldur(RectTransform rt, float pad)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        private static void AnchorUstSol(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static Sprite SpriteGetir(Dictionary<string, Sprite> sozluk, string ad)
        {
            return sozluk != null && sozluk.TryGetValue(ad, out Sprite sp) ? sp : null;
        }

        private static TextMeshProUGUI TmpOlustur(
            string ad,
            Transform parent,
            int layer,
            TMP_FontAsset font,
            string metin,
            float boyut,
            Color renk,
            FontStyles stil,
            TextAlignmentOptions hiza)
        {
            GameObject go = YeniUi(ad, parent, layer);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = metin;
            tmp.fontSize = boyut;
            tmp.color = renk;
            tmp.fontStyle = stil;
            tmp.alignment = hiza;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void GolgeEkle(GameObject go, Vector2 uzaklik, float alpha)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(Ink.r, Ink.g, Ink.b, alpha);
            sh.effectDistance = uzaklik;
        }

        private static Button KartButonOlustur(
            string ad,
            Transform parent,
            int layer,
            Sprite kartSprite,
            TMP_FontAsset font,
            string metin,
            Vector2 poz,
            Vector2 boyut,
            out Image zemin)
        {
            GameObject go = YeniUi(ad, parent, layer);
            AnchorUstSol(go.GetComponent<RectTransform>(), poz.x, poz.y, boyut.x, boyut.y);
            zemin = go.AddComponent<Image>();
            zemin.sprite = kartSprite;
            zemin.type = Image.Type.Sliced;
            zemin.color = Slate;
            zemin.raycastTarget = true;

            var btn = go.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;

            GameObject icGo = YeniUi("Ic", go.transform, layer);
            StretchDoldur(icGo.GetComponent<RectTransform>(), 6f);
            var icImg = icGo.AddComponent<Image>();
            icImg.sprite = kartSprite;
            icImg.type = Image.Type.Sliced;
            icImg.color = InkCard;
            icImg.raycastTarget = false;

            TextMeshProUGUI tmp = TmpOlustur("Etiket", icGo.transform, layer, font, metin, 34f, Sun, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchDoldur(tmp.rectTransform, 14f);

            return btn;
        }

        private static Button AnahtarSatiriOlustur(
            string ad,
            Transform parent,
            int layer,
            Sprite kartSprite,
            TMP_FontAsset fontBold,
            TMP_FontAsset fontExtra,
            string etiket,
            float y,
            out Image zemin,
            out TextMeshProUGUI durumLbl)
        {
            GameObject satir = YeniUi(ad + "Satir", parent, layer);
            AnchorUstSol(satir.GetComponent<RectTransform>(), 0f, y, 876f, 114f);
            var sBg = satir.AddComponent<Image>();
            sBg.sprite = kartSprite;
            sBg.type = Image.Type.Sliced;
            sBg.color = InkCard;
            sBg.raycastTarget = false;

            TextMeshProUGUI lbl = TmpOlustur("Etiket", satir.transform, layer, fontBold, etiket, 36f, Cream, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            AnchorUstSol(lbl.rectTransform, 28f, -16f, 540f, 82f);

            GameObject btnGo = YeniUi(ad + "Buton", satir.transform, layer);
            var bRt = btnGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 0.5f);
            bRt.anchorMax = new Vector2(1f, 0.5f);
            bRt.pivot = new Vector2(1f, 0.5f);
            bRt.anchoredPosition = new Vector2(-24f, 0f);
            bRt.sizeDelta = new Vector2(216f, 82f);
            zemin = btnGo.AddComponent<Image>();
            zemin.sprite = kartSprite;
            zemin.type = Image.Type.Sliced;
            zemin.color = Slate;
            zemin.raycastTarget = true;

            var btn = btnGo.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;

            durumLbl = TmpOlustur("Durum", btnGo.transform, layer, fontExtra, "KAPALI", 30f, Cream, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchDoldur(durumLbl.rectTransform, 0f);

            return btn;
        }
    }
}
