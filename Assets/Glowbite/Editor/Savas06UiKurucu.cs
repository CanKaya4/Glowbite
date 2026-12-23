using System.Collections.Generic;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// 06 Cam Sera Savaş Sahnesi (CamSera_Savas.unity) için V2 Savaş HUD kurucusu.
    /// 06_Cam_Sera.png referansına ve GorselV2/Veri/arayuz.json + hareket.json sözleşmelerine uyar.
    /// </summary>
    public static class Savas06UiKurucu
    {
        private const string FontBoldYolu = "Assets/Glowbite/Art/UI/Menu01/Yazi/OpenSans-Bold SDF.asset";
        private const string FontExtraBoldYolu = "Assets/Glowbite/Art/UI/Menu01/Yazi/OpenSans-ExtraBold SDF.asset";

        private static readonly Color GeceMurekkebi = Hex("#062533");
        private static readonly Color IslakTas = Hex("#2E4D5A");
        private static readonly Color KirikKrem = Hex("#FCE7BE");
        private static readonly Color Safran = Hex("#FCB82D");
        private static readonly Color Nane = Hex("#67E5C8");
        private static readonly Color Mercan = Hex("#F3805E");
        private static readonly Color Cizgi = Hex("#386270");

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        public static void Kur(
            Camera uiKamera,
            Savas3DOyunKontrolcu ctrl,
            TekParmakGirisKontrolcu giris,
            out Canvas canvas,
            out GuvenliAlanUyarlayici safeArea,
            out RectTransform pauseRect,
            out RectTransform stickRect)
        {
            Dictionary<string, Sprite> sp = Savas06UiVarlikUretici.TumSpriteLariUretVeYukle();
            TMP_FontAsset fontBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldYolu);
            TMP_FontAsset fontExtra = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontExtraBoldYolu) ?? fontBold;

            Sprite spBarKanal = Al(sp, "UI_Savas_BarKanal");
            Sprite spBarDolgu = Al(sp, "UI_Savas_BarDolgu");
            Sprite spAvatarHalka = Al(sp, "UI_Savas_AvatarHalka");
            Sprite spJoyHalka = Al(sp, "UI_Savas_JoystickHalka");
            Sprite spJoyTopuz = Al(sp, "UI_Savas_JoystickTopuz");
            Sprite spKartPanel = Al(sp, "UI_Savas_KartPanel");

            Sprite spAvatar = Al(sp, "Avatar");
            Sprite spCan = Al(sp, "Can");
            Sprite spDeneyim = Al(sp, "Deneyim");
            Sprite spDuraklat = Al(sp, "Duraklat");

            // Canvas (ScreenSpaceOverlay, 1080x1920, matchWidthOrHeight = 0)
            GameObject canvasGo = new GameObject("SavasCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            if (uiKamera != null) canvas.worldCamera = uiKamera;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            // SafeArea
            GameObject safeGo = new GameObject("SafeArea", typeof(RectTransform), typeof(GuvenliAlanUyarlayici));
            safeGo.transform.SetParent(canvasGo.transform, false);
            RectTransform safeRt = safeGo.GetComponent<RectTransform>();
            TamEkran(safeRt);
            safeArea = safeGo.GetComponent<GuvenliAlanUyarlayici>();

            // HudKatman (üst şerit, boss barı, joystick, alt xp şeridi)
            GameObject hudKatman = new GameObject("HudKatman", typeof(RectTransform));
            hudKatman.transform.SetParent(safeGo.transform, false);
            TamEkran(hudKatman.GetComponent<RectTransform>());

            // ---- 1. ÜST SAVAŞ ŞERİDİ (144 px yükseklik, #062533 %95 + alt 2px #386270) ----
            RectTransform ustSerit = YeniPanel("UstSavasSeridi", hudKatman.transform, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.95f));
            ustSerit.anchorMin = new Vector2(0f, 1f);
            ustSerit.anchorMax = new Vector2(1f, 1f);
            ustSerit.pivot = new Vector2(0.5f, 1f);
            ustSerit.anchoredPosition = Vector2.zero;
            ustSerit.sizeDelta = new Vector2(0f, 144f);

            // Üst şeridin alt çizgisi (#386270, 2 px)
            RectTransform ustAltCizgi = YeniPanel("AltCizgi", ustSerit, Cizgi);
            ustAltCizgi.anchorMin = new Vector2(0f, 0f);
            ustAltCizgi.anchorMax = new Vector2(1f, 0f);
            ustAltCizgi.pivot = new Vector2(0.5f, 0f);
            ustAltCizgi.anchoredPosition = Vector2.zero;
            ustAltCizgi.sizeDelta = new Vector2(0f, 2f);

            // Sol: Mira Profil Avatarı (104x104 px)
            RectTransform avatarKok = YeniKutu("AvatarKok", ustSerit);
            avatarKok.anchorMin = new Vector2(0f, 0.5f);
            avatarKok.anchorMax = new Vector2(0f, 0.5f);
            avatarKok.pivot = new Vector2(0.5f, 0.5f);
            avatarKok.anchoredPosition = new Vector2(72f, 0f);
            avatarKok.sizeDelta = new Vector2(104f, 104f);

            Image avatarImg = YeniResim("Avatar", avatarKok, spAvatar, Color.white, false);
            avatarImg.preserveAspect = true;
            TamEkran(avatarImg.rectTransform, 6f);

            Image avatarCerceve = YeniResim("AvatarHalka", avatarKok, spAvatarHalka, Color.white, false);
            TamEkran(avatarCerceve.rectTransform);
            // Halkanın altındaki koyu daire avatarı örtmesin; sadece çerçeve üstte görünsün
            avatarCerceve.transform.SetAsFirstSibling();

            // Kalp ikonu (Can.png, 48x48 px, #FCE7BE)
            Image canIkon = YeniResim("CanIkon", ustSerit, spCan, KirikKrem, false);
            canIkon.preserveAspect = true;
            canIkon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            canIkon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            canIkon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            canIkon.rectTransform.anchoredPosition = new Vector2(158f, 0f);
            canIkon.rectTransform.sizeDelta = new Vector2(48f, 48f);

            // Yuvarlatılmış nane can barı (292x42 px, içinde yüksek kontrastlı 100/100)
            RectTransform canBarKok = YeniKutu("CanBarKok", ustSerit);
            canBarKok.anchorMin = new Vector2(0f, 0.5f);
            canBarKok.anchorMax = new Vector2(0f, 0.5f);
            canBarKok.pivot = new Vector2(0f, 0.5f);
            canBarKok.anchoredPosition = new Vector2(192f, 0f);
            canBarKok.sizeDelta = new Vector2(292f, 42f);

            Image canKanal = YeniResim("CanKanal", canBarKok, spBarKanal, Color.white, true);
            TamEkran(canKanal.rectTransform);

            Image canDolgu = YeniResim("CanDolgu", canBarKok, spBarDolgu, Nane, false);
            canDolgu.type = Image.Type.Filled;
            canDolgu.fillMethod = Image.FillMethod.Horizontal;
            canDolgu.fillOrigin = (int)Image.OriginHorizontal.Left;
            canDolgu.fillAmount = 1f;
            TamEkran(canDolgu.rectTransform, 3f);

            // Tek net can yazısı (100/100) — barın tam içinde, koyu konturlu paylaşılan materyal
            TMP_Text canYazi = YeniYazi("CanYazi", canBarKok, "100/100", fontExtra, 28f, Hex("#FFFDF6"), TextAlignmentOptions.Center);
            TamEkran(canYazi.rectTransform);
            Material matCanYazi = CanYaziMateryaliHazirla(fontExtra);
            if (matCanYazi != null)
            {
                canYazi.fontSharedMaterial = matCanYazi;
            }

            // İnce dikey ayraç 1 (#386270, 2 px)
            DikeyAyrac("AyracSol", ustSerit, 502f, 76f);

            // Orta: DALGA 1/5 (OpenSans-ExtraBold SDF, 38 pt, #FCE7BE) + ince dalga ilerleme barı (#FCB82D, 260x10 px)
            RectTransform dalgaKok = YeniKutu("DalgaKok", ustSerit);
            dalgaKok.anchorMin = new Vector2(0f, 0.5f);
            dalgaKok.anchorMax = new Vector2(1f, 0.5f);
            dalgaKok.pivot = new Vector2(0.5f, 0.5f);
            dalgaKok.offsetMin = new Vector2(514f, -54f);
            dalgaKok.offsetMax = new Vector2(-156f, 54f);

            TMP_Text dalgaYazi = YeniYazi("DalgaYazi", dalgaKok, "DALGA 1/5", fontExtra, 38f, KirikKrem, TextAlignmentOptions.Center);
            dalgaYazi.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            dalgaYazi.rectTransform.anchorMax = new Vector2(1f, 1f);
            dalgaYazi.rectTransform.offsetMin = new Vector2(0f, -6f);
            dalgaYazi.rectTransform.offsetMax = new Vector2(0f, 2f);

            RectTransform dalgaBarKok = YeniKutu("DalgaBarKok", dalgaKok);
            dalgaBarKok.anchorMin = new Vector2(0.5f, 0f);
            dalgaBarKok.anchorMax = new Vector2(0.5f, 0f);
            dalgaBarKok.pivot = new Vector2(0.5f, 0.5f);
            dalgaBarKok.anchoredPosition = new Vector2(0f, 16f);
            dalgaBarKok.sizeDelta = new Vector2(260f, 10f);

            Image dalgaKanal = YeniResim("DalgaKanal", dalgaBarKok, spBarKanal, new Color(1f, 1f, 1f, 0.72f), true);
            TamEkran(dalgaKanal.rectTransform);

            Image dalgaDolgu = YeniResim("DalgaIlerlemeDolgu", dalgaBarKok, spBarDolgu, Safran, false);
            dalgaDolgu.type = Image.Type.Filled;
            dalgaDolgu.fillMethod = Image.FillMethod.Horizontal;
            dalgaDolgu.fillOrigin = (int)Image.OriginHorizontal.Left;
            dalgaDolgu.fillAmount = 1f;
            TamEkran(dalgaDolgu.rectTransform, 1.5f);

            // İnce dikey ayraç 2 (#386270, 2 px)
            RectTransform ayracSag = YeniPanel("AyracSag", ustSerit, Cizgi);
            ayracSag.anchorMin = new Vector2(1f, 0.5f);
            ayracSag.anchorMax = new Vector2(1f, 0.5f);
            ayracSag.pivot = new Vector2(0.5f, 0.5f);
            ayracSag.anchoredPosition = new Vector2(-144f, 0f);
            ayracSag.sizeDelta = new Vector2(2f, 76f);

            // Sağ: Duraklatma butonu (tam 144x144 px = 48x48 dp dokunma hedefi)
            GameObject pauseGo = new GameObject("DuraklatButon", typeof(RectTransform), typeof(Image), typeof(ModernButonEfekti));
            pauseGo.transform.SetParent(ustSerit, false);
            pauseRect = pauseGo.GetComponent<RectTransform>();
            pauseRect.anchorMin = new Vector2(1f, 0.5f);
            pauseRect.anchorMax = new Vector2(1f, 0.5f);
            pauseRect.pivot = new Vector2(1f, 0.5f);
            pauseRect.anchoredPosition = Vector2.zero;
            pauseRect.sizeDelta = new Vector2(144f, 144f);
            Image pauseHit = pauseGo.GetComponent<Image>();
            pauseHit.color = new Color(1f, 1f, 1f, 0f); // şeffaf tam hedef
            pauseHit.raycastTarget = true;
            ModernButonEfekti duraklatButon = pauseGo.GetComponent<ModernButonEfekti>();

            Image pauseIkon = YeniResim("Ikon", pauseRect, spDuraklat, KirikKrem, false);
            pauseIkon.preserveAspect = true;
            pauseIkon.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            pauseIkon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            pauseIkon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            pauseIkon.rectTransform.anchoredPosition = Vector2.zero;
            pauseIkon.rectTransform.sizeDelta = new Vector2(54f, 54f);

            // ---- 2. BOSS BARI (5. dalgada Tokmak için, y = -156, #F3805E) ----
            RectTransform bossPanel = YeniKutu("BossPanel", hudKatman.transform);
            bossPanel.anchorMin = new Vector2(0.5f, 1f);
            bossPanel.anchorMax = new Vector2(0.5f, 1f);
            bossPanel.pivot = new Vector2(0.5f, 1f);
            bossPanel.anchoredPosition = new Vector2(0f, -156f);
            bossPanel.sizeDelta = new Vector2(672f, 68f);

            Image bossZemin = YeniResim("BossZemin", bossPanel, spKartPanel, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.90f), true);
            TamEkran(bossZemin.rectTransform);

            TMP_Text bossEtiket = YeniYazi("BossAd", bossPanel, "TOKMAK", fontExtra, 22f, KirikKrem, TextAlignmentOptions.Center);
            bossEtiket.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            bossEtiket.rectTransform.anchorMax = new Vector2(1f, 1f);
            bossEtiket.rectTransform.offsetMin = new Vector2(20f, 0f);
            bossEtiket.rectTransform.offsetMax = new Vector2(-20f, -4f);

            RectTransform bossBarKutusu = YeniKutu("BossBarKutusu", bossPanel);
            bossBarKutusu.anchorMin = new Vector2(0f, 0f);
            bossBarKutusu.anchorMax = new Vector2(1f, 0f);
            bossBarKutusu.pivot = new Vector2(0.5f, 0f);
            bossBarKutusu.offsetMin = new Vector2(24f, 10f);
            bossBarKutusu.offsetMax = new Vector2(-24f, 30f);

            Image bossKanal = YeniResim("BossKanal", bossBarKutusu, spBarKanal, Color.white, true);
            TamEkran(bossKanal.rectTransform);

            Image bossDolgu = YeniResim("BossDolgu", bossBarKutusu, spBarDolgu, Mercan, false);
            bossDolgu.type = Image.Type.Filled;
            bossDolgu.fillMethod = Image.FillMethod.Horizontal;
            bossDolgu.fillOrigin = (int)Image.OriginHorizontal.Left;
            bossDolgu.fillAmount = 1f;
            TamEkran(bossDolgu.rectTransform, 3f);

            bossPanel.gameObject.SetActive(false);

            // ---- 3. SOL ALT TEMİZ DOKUNSAL SANAL JOYSTICK (x=156, bottom=288, 228x228, topuz 88x88) ----
            Image joyHalka = YeniResim("JoystickHalka", hudKatman.transform, spJoyHalka, Color.white, false);
            stickRect = joyHalka.rectTransform;
            stickRect.anchorMin = Vector2.zero;
            stickRect.anchorMax = Vector2.zero;
            stickRect.pivot = new Vector2(0.5f, 0.5f);
            stickRect.anchoredPosition = new Vector2(156f, 288f);
            stickRect.sizeDelta = new Vector2(228f, 228f);

            Image joyTopuz = YeniResim("JoystickNokta", stickRect, spJoyTopuz, Color.white, false);
            RectTransform topuzRect = joyTopuz.rectTransform;
            topuzRect.anchorMin = new Vector2(0.5f, 0.5f);
            topuzRect.anchorMax = new Vector2(0.5f, 0.5f);
            topuzRect.pivot = new Vector2(0.5f, 0.5f);
            topuzRect.anchoredPosition = Vector2.zero;
            topuzRect.sizeDelta = new Vector2(88f, 88f);

            // ---- 4. EN ALT TAM GENİŞLİKTE NANE XP BARI (left=36, right=36, bottom=28, height=56) ----
            RectTransform xpSerit = YeniKutu("XpAltSerit", hudKatman.transform);
            xpSerit.anchorMin = new Vector2(0f, 0f);
            xpSerit.anchorMax = new Vector2(1f, 0f);
            xpSerit.pivot = new Vector2(0.5f, 0f);
            xpSerit.offsetMin = new Vector2(36f, 28f);
            xpSerit.offsetMax = new Vector2(-36f, 84f);

            Image xpIkon = YeniResim("DeneyimIkon", xpSerit, spDeneyim, Nane, false);
            xpIkon.preserveAspect = true;
            xpIkon.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            xpIkon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            xpIkon.rectTransform.pivot = new Vector2(0f, 0.5f);
            xpIkon.rectTransform.anchoredPosition = Vector2.zero;
            xpIkon.rectTransform.sizeDelta = new Vector2(48f, 48f);

            TMP_Text seviyeYazi = YeniYazi("SeviyeYazi", xpSerit, "Sv. 1", fontExtra, 26f, KirikKrem, TextAlignmentOptions.Left);
            seviyeYazi.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            seviyeYazi.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            seviyeYazi.rectTransform.pivot = new Vector2(0f, 0.5f);
            seviyeYazi.rectTransform.anchoredPosition = new Vector2(58f, 0f);
            seviyeYazi.rectTransform.sizeDelta = new Vector2(84f, 44f);

            RectTransform xpBarKok = YeniKutu("XpBarKok", xpSerit);
            xpBarKok.anchorMin = new Vector2(0f, 0.5f);
            xpBarKok.anchorMax = new Vector2(1f, 0.5f);
            xpBarKok.pivot = new Vector2(0.5f, 0.5f);
            xpBarKok.offsetMin = new Vector2(148f, -13f);
            xpBarKok.offsetMax = new Vector2(0f, 13f);

            Image xpKanal = YeniResim("XpKanal", xpBarKok, spBarKanal, Color.white, true);
            TamEkran(xpKanal.rectTransform);

            Image xpDolgu = YeniResim("XpDolgu", xpBarKok, spBarDolgu, Nane, false);
            xpDolgu.type = Image.Type.Filled;
            xpDolgu.fillMethod = Image.FillMethod.Horizontal;
            xpDolgu.fillOrigin = (int)Image.OriginHorizontal.Left;
            xpDolgu.fillAmount = 0f;
            TamEkran(xpDolgu.rectTransform, 3f);

            // ---- 5. DURAKLATMA PANELİ ----
            GameObject duraklatPanel = YeniOverlayPanel("DuraklatPanel", safeGo.transform, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.68f));
            RectTransform dKart = YeniKart("DuraklatKart", duraklatPanel.transform, spKartPanel, GeceMurekkebi, new Vector2(760f, 640f));
            TMP_Text dBaslik = YeniYazi("DuraklatBaslik", dKart, "DURAKLATILDI", fontExtra, 48f, KirikKrem, TextAlignmentOptions.Center);
            dBaslik.rectTransform.anchorMin = new Vector2(0f, 1f);
            dBaslik.rectTransform.anchorMax = new Vector2(1f, 1f);
            dBaslik.rectTransform.pivot = new Vector2(0.5f, 1f);
            dBaslik.rectTransform.anchoredPosition = new Vector2(0f, -52f);
            dBaslik.rectTransform.sizeDelta = new Vector2(-64f, 70f);

            ModernButonEfekti devamBtn = YeniButon("DevamButon", dKart, spKartPanel, Safran, "DEVAM ET", fontExtra, GeceMurekkebi, new Vector2(0f, 40f), new Vector2(540f, 144f), 0f);
            ModernButonEfekti dTekrarBtn = YeniButon("DuraklatTekrarButon", dKart, spKartPanel, IslakTas, "YENİDEN BAŞLA", fontBold, KirikKrem, new Vector2(0f, -124f), new Vector2(540f, 144f), 0f);
            ModernButonEfekti dMenuBtn = YeniButon("DuraklatMenuButon", dKart, spKartPanel, IslakTas, "ANA MENÜ", fontBold, KirikKrem, new Vector2(0f, -288f), new Vector2(540f, 144f), 0f);
            // Kart yüksekliği 3 butona rahat sığsın
            dKart.sizeDelta = new Vector2(760f, 780f);
            devamBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 120f);
            dTekrarBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -44f);
            dMenuBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -208f);
            duraklatPanel.SetActive(false);

            // ---- 6. 3'LÜ KART SEÇİM PANELİ (180 ms yanlış dokunma korumalı) ----
            GameObject kartSecimPanel = YeniOverlayPanel("KartSecimPaneli", safeGo.transform, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.72f));
            TMP_Text kBaslik = YeniYazi("KartSecimBaslik", kartSecimPanel.transform, "SEVİYE ATLADIN!", fontExtra, 50f, Safran, TextAlignmentOptions.Center);
            kBaslik.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            kBaslik.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            kBaslik.rectTransform.anchoredPosition = new Vector2(0f, 540f);
            kBaslik.rectTransform.sizeDelta = new Vector2(880f, 80f);

            ModernButonEfekti[] kartButonlar = new ModernButonEfekti[3];
            TMP_Text[] kartBasliklar = new TMP_Text[3];
            TMP_Text[] kartEtkiler = new TMP_Text[3];

            for (int i = 0; i < 3; i++)
            {
                float y = 260f - i * 280f;
                GameObject kGo = new GameObject($"Kart_{i}", typeof(RectTransform), typeof(Image), typeof(ModernButonEfekti));
                kGo.transform.SetParent(kartSecimPanel.transform, false);
                RectTransform kRt = kGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.pivot = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = new Vector2(0f, y);
                kRt.sizeDelta = new Vector2(880f, 240f);

                Image kImg = kGo.GetComponent<Image>();
                kImg.sprite = spKartPanel;
                kImg.type = Image.Type.Sliced;
                kImg.color = KirikKrem;
                kImg.raycastTarget = true;

                ModernButonEfekti mbe = kGo.GetComponent<ModernButonEfekti>();
                SerializedObject mbeSo = new SerializedObject(mbe);
                mbeSo.FindProperty("yanlisDokunmaKorumaSuresi").floatValue = 0.18f;
                mbeSo.ApplyModifiedPropertiesWithoutUndo();
                kartButonlar[i] = mbe;

                // Sol accent şeridi (#FCB82D veya #67E5C8)
                RectTransform accent = YeniPanel("Accent", kRt, i == 0 ? Safran : (i == 1 ? Nane : Mercan));
                accent.anchorMin = new Vector2(0f, 0f);
                accent.anchorMax = new Vector2(0f, 1f);
                accent.pivot = new Vector2(0f, 0.5f);
                accent.offsetMin = new Vector2(18f, 24f);
                accent.offsetMax = new Vector2(30f, -24f);

                TMP_Text adY = YeniYazi("Baslik", kRt, "Güç Kartı", fontExtra, 38f, GeceMurekkebi, TextAlignmentOptions.Left);
                adY.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                adY.rectTransform.anchorMax = new Vector2(1f, 1f);
                adY.rectTransform.offsetMin = new Vector2(56f, 0f);
                adY.rectTransform.offsetMax = new Vector2(-36f, -22f);
                kartBasliklar[i] = adY;

                TMP_Text etkiY = YeniYazi("Etki", kRt, "Açıklama", fontBold, 28f, IslakTas, TextAlignmentOptions.Left);
                etkiY.rectTransform.anchorMin = new Vector2(0f, 0f);
                etkiY.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                etkiY.rectTransform.offsetMin = new Vector2(56f, 20f);
                etkiY.rectTransform.offsetMax = new Vector2(-36f, 8f);
                kartEtkiler[i] = etkiY;
            }
            kartSecimPanel.SetActive(false);

            // ---- 7. SONUÇ PANELİ (ZAFER / YENİLGİ) ----
            GameObject sonucPanel = YeniOverlayPanel("SonucPaneli", safeGo.transform, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.72f));
            RectTransform sKart = YeniKart("SonucKart", sonucPanel.transform, spKartPanel, GeceMurekkebi, new Vector2(800f, 700f));

            TMP_Text sonucBaslik = YeniYazi("SonucBaslik", sKart, "ZAFER!", fontExtra, 62f, Safran, TextAlignmentOptions.Center);
            sonucBaslik.rectTransform.anchorMin = new Vector2(0f, 1f);
            sonucBaslik.rectTransform.anchorMax = new Vector2(1f, 1f);
            sonucBaslik.rectTransform.pivot = new Vector2(0.5f, 1f);
            sonucBaslik.rectTransform.anchoredPosition = new Vector2(0f, -64f);
            sonucBaslik.rectTransform.sizeDelta = new Vector2(-64f, 84f);

            TMP_Text sonucDetay = YeniYazi("SonucDetay", sKart, "", fontBold, 32f, KirikKrem, TextAlignmentOptions.Center);
            sonucDetay.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            sonucDetay.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            sonucDetay.rectTransform.anchoredPosition = new Vector2(0f, 64f);
            sonucDetay.rectTransform.sizeDelta = new Vector2(-96f, 140f);

            ModernButonEfekti tekrarBtn = YeniButon("TekrarButon", sKart, spKartPanel, Safran, "TEKRAR OYNA", fontExtra, GeceMurekkebi, new Vector2(0f, -92f), new Vector2(540f, 144f), 0f);
            ModernButonEfekti sonucMenuBtn = YeniButon("SonucMenuButon", sKart, spKartPanel, IslakTas, "ANA MENÜ", fontBold, KirikKrem, new Vector2(0f, -256f), new Vector2(540f, 144f), 0f);
            sonucPanel.SetActive(false);

            // ---- 8. REFERANSLARI BAĞLA (SerializedObject) ----
            if (giris != null)
            {
                SerializedObject girisSo = new SerializedObject(giris);
                girisSo.FindProperty("parentCanvas").objectReferenceValue = canvas;
                girisSo.FindProperty("analogHalka").objectReferenceValue = stickRect;
                girisSo.FindProperty("analogNokta").objectReferenceValue = topuzRect;
                SerializedProperty dinlProp = girisSo.FindProperty("dinlenmedeGorunur");
                if (dinlProp != null) dinlProp.boolValue = true;
                SerializedProperty konumProp = girisSo.FindProperty("dinlenmeKonumu");
                if (konumProp != null) konumProp.vector2Value = new Vector2(156f, 288f);
                girisSo.ApplyModifiedPropertiesWithoutUndo();
            }

            if (ctrl != null)
            {
                SerializedObject ctrlSo = new SerializedObject(ctrl);
                AtamaYap(ctrlSo, "girisKontrolcu", giris);
                AtamaYap(ctrlSo, "hudKatmanKok", hudKatman);
                AtamaYap(ctrlSo, "avatarGorsel", avatarImg);
                AtamaYap(ctrlSo, "canBarDolgu", canDolgu);
                AtamaYap(ctrlSo, "canYazi", canYazi);
                AtamaYap(ctrlSo, "dalgaYazi", dalgaYazi);
                AtamaYap(ctrlSo, "dalgaIlerlemeDolgu", dalgaDolgu);
                AtamaYap(ctrlSo, "xpBarDolgu", xpDolgu);
                AtamaYap(ctrlSo, "seviyeYazi", seviyeYazi);
                AtamaYap(ctrlSo, "bossBarKok", bossPanel.gameObject);
                AtamaYap(ctrlSo, "bossBarDolgu", bossDolgu);
                AtamaYap(ctrlSo, "duraklatButon", duraklatButon);
                AtamaYap(ctrlSo, "safeAreaUyarlayici", safeArea);
                AtamaYap(ctrlSo, "pauseHedefRect", pauseRect);
                AtamaYap(ctrlSo, "stickHedefRect", stickRect);

                AtamaYap(ctrlSo, "duraklatPanel", duraklatPanel);
                AtamaYap(ctrlSo, "devamButon", devamBtn);
                AtamaYap(ctrlSo, "duraklatTekrarButon", dTekrarBtn);
                AtamaYap(ctrlSo, "duraklatMenuButon", dMenuBtn);

                AtamaYap(ctrlSo, "kartPanel", kartSecimPanel);
                DiziAtama(ctrlSo, "kartButonlar", kartButonlar);
                DiziAtama(ctrlSo, "kartBasliklar", kartBasliklar);
                DiziAtama(ctrlSo, "kartEtkiler", kartEtkiler);

                AtamaYap(ctrlSo, "sonucPanel", sonucPanel);
                AtamaYap(ctrlSo, "sonucBaslik", sonucBaslik);
                AtamaYap(ctrlSo, "sonucDetay", sonucDetay);
                AtamaYap(ctrlSo, "tekrarButon", tekrarBtn);
                AtamaYap(ctrlSo, "sonucMenuButon", sonucMenuBtn);

                SerializedProperty modProp = ctrlSo.FindProperty("sahne06KokCekiciModu");
                if (modProp != null) modProp.boolValue = true;
                SerializedProperty ikizProp = ctrlSo.FindProperty("ikizDarbeBaslangicAcik");
                if (ikizProp != null) ikizProp.boolValue = true;

                ctrlSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static Sprite Al(Dictionary<string, Sprite> sp, string ad)
        {
            return sp != null && sp.TryGetValue(ad, out Sprite s) ? s : null;
        }

        private static void AtamaYap(SerializedObject so, string alan, Object deger)
        {
            SerializedProperty p = so.FindProperty(alan);
            if (p != null) p.objectReferenceValue = deger;
        }

        private static void DiziAtama(SerializedObject so, string alan, Object[] degerler)
        {
            SerializedProperty p = so.FindProperty(alan);
            if (p == null) return;
            p.arraySize = degerler.Length;
            for (int i = 0; i < degerler.Length; i++)
            {
                p.GetArrayElementAtIndex(i).objectReferenceValue = degerler[i];
            }
        }

        private static void TamEkran(RectTransform rt, float icBosluk = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(icBosluk, icBosluk);
            rt.offsetMax = new Vector2(-icBosluk, -icBosluk);
        }

        private static RectTransform YeniKutu(string ad, Transform ebeveyn)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform));
            go.transform.SetParent(ebeveyn, false);
            return go.GetComponent<RectTransform>();
        }

        private static RectTransform YeniPanel(string ad, Transform ebeveyn, Color renk)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            Image img = go.GetComponent<Image>();
            img.color = renk;
            img.raycastTarget = false;
            return go.GetComponent<RectTransform>();
        }

        private static void DikeyAyrac(string ad, Transform ebeveyn, float solX, float yukseklik)
        {
            RectTransform rt = YeniPanel(ad, ebeveyn, Cizgi);
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(solX, 0f);
            rt.sizeDelta = new Vector2(2f, yukseklik);
        }

        private static Image YeniResim(string ad, Transform ebeveyn, Sprite sprite, Color renk, bool sliced)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = renk;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        private static TMP_Text YeniYazi(string ad, Transform ebeveyn, string metin, TMP_FontAsset font, float boyut, Color renk, TextAlignmentOptions hiza)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(ebeveyn, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = metin;
            tmp.fontSize = boyut;
            tmp.color = renk;
            tmp.alignment = hiza;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Overflow;
            return tmp;
        }

        private static GameObject YeniOverlayPanel(string ad, Transform ebeveyn, Color zeminRenk)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            TamEkran(go.GetComponent<RectTransform>());
            Image img = go.GetComponent<Image>();
            img.color = zeminRenk;
            img.raycastTarget = true;
            return go;
        }

        private static RectTransform YeniKart(string ad, Transform ebeveyn, Sprite sp, Color renk, Vector2 boyut)
        {
            Image img = YeniResim(ad, ebeveyn, sp, renk, true);
            img.raycastTarget = true;
            RectTransform rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = boyut;
            return rt;
        }

        private static ModernButonEfekti YeniButon(
            string ad,
            Transform ebeveyn,
            Sprite sp,
            Color zeminRenk,
            string metin,
            TMP_FontAsset font,
            Color yaziRenk,
            Vector2 pos,
            Vector2 boyut,
            float korumaSn)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(Image), typeof(ModernButonEfekti));
            go.transform.SetParent(ebeveyn, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = boyut;

            Image img = go.GetComponent<Image>();
            img.sprite = sp;
            img.type = Image.Type.Sliced;
            img.color = zeminRenk;
            img.raycastTarget = true;

            ModernButonEfekti mbe = go.GetComponent<ModernButonEfekti>();
            if (korumaSn > 0f)
            {
                SerializedObject so = new SerializedObject(mbe);
                so.FindProperty("yanlisDokunmaKorumaSuresi").floatValue = korumaSn;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            TMP_Text t = YeniYazi("Metin", rt, metin, font, 34f, yaziRenk, TextAlignmentOptions.Center);
            TamEkran(t.rectTransform, 12f);

            return mbe;
        }

        private static Material CanYaziMateryaliHazirla(TMP_FontAsset font)
        {
            if (font == null || font.material == null) return null;
            const string yol = "Assets/Glowbite/Materials/Savas06/MatSavas06_CanYaziTMP.mat";
            string klasor = System.IO.Path.GetDirectoryName(yol);
            if (!string.IsNullOrEmpty(klasor) && !System.IO.Directory.Exists(klasor))
            {
                System.IO.Directory.CreateDirectory(klasor);
            }

            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null)
            {
                m = new Material(font.material);
                m.name = "MatSavas06_CanYaziTMP";
                AssetDatabase.CreateAsset(m, yol);
            }
            else
            {
                m.CopyPropertiesFromMaterial(font.material);
            }

            m.EnableKeyword("OUTLINE_ON");
            m.EnableKeyword("UNDERLAY_ON");
            if (m.HasProperty("_OutlineColor")) m.SetColor("_OutlineColor", new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 1f));
            if (m.HasProperty("_OutlineWidth")) m.SetFloat("_OutlineWidth", 0.28f);
            if (m.HasProperty("_FaceDilate")) m.SetFloat("_FaceDilate", 0.08f);
            if (m.HasProperty("_UnderlayColor")) m.SetColor("_UnderlayColor", new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, 0.85f));
            if (m.HasProperty("_UnderlayOffsetX")) m.SetFloat("_UnderlayOffsetX", 0f);
            if (m.HasProperty("_UnderlayOffsetY")) m.SetFloat("_UnderlayOffsetY", -0.45f);
            if (m.HasProperty("_UnderlaySoftness")) m.SetFloat("_UnderlaySoftness", 0.2f);
            if (m.HasProperty("_UnderlayDilate")) m.SetFloat("_UnderlayDilate", 0.15f);

            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
