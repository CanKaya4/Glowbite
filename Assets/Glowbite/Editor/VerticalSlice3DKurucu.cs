using System;
using System.IO;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using Glowbite.Tests;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    public static class VerticalSlice3DKurucu
    {
        private const string Kok = "Assets/Glowbite";
        private const string MatKlasor = Kok + "/Materials";
        private const string AnimKlasor = Kok + "/Animations";
        private const string PrefabKlasor = Kok + "/Prefabs3D";
        private const string AnaMenuYolu = Kok + "/Scenes/AnaMenu.unity";
        private const string SavasYolu = Kok + "/Scenes/CamSera_Savas.unity";
        private const string VolumeYolu = MatKlasor + "/Glowbite_3D_VolumeProfile.asset";

        [MenuItem("Glowbite/3B Vertical Slice Sahnelerini Kur")]
        public static void KurTumu()
        {
            Klasor(Kok + "/Scenes");
            Klasor(MatKlasor);
            Klasor(AnimKlasor);
            Klasor(PrefabKlasor);

            // 1. Kullanılan tüm Built-in materyalleri URP'ye çevir
            UrpMateryalOnarici.TumunuOnar();

            // 2. Canlı Glowbite renk/ışık materyalleri (Sanat/Bolgeler.png canlılığı)
            Material matZemin = ZeminMatOlustur();
            Material matSinir = UrpMateryalOnarici.UrpLitOlustur("Mat3D_SinirAltin", Hex("#FFB838"), 0.72f, 0.45f, Hex("#FF9E1B") * 0.65f);
            Material matFenerIsik = UrpMateryalOnarici.UrpLitOlustur("Mat3D_FenerGlow", Hex("#FFD970"), 0.4f, 0.1f, Hex("#FFB838") * 2.2f);
            Material matMermiIz = ParcaMat("Mat3D_IgneEnerji", new Color(2.2f, 1.85f, 0.55f, 1f), false);
            Material matPetIz = ParcaMat("Mat3D_PetEnerji", new Color(0.35f, 1.95f, 2.2f, 1f), false);
            Material matXp = UrpMateryalOnarici.UrpLitOlustur("Mat3D_XpKristal", Hex("#4CF0FF"), 0.85f, 0.15f, Hex("#30D8FF") * 1.9f);
            Material matUyari = ParcaMat("Mat3D_TehlikeMercan", new Color(1.0f, 0.25f, 0.30f, 0.72f), true);

            // 3. Düşman / Boss / Mira / Pet için canlı URP Lit dokunuşlu materyaller
            Material matMiraSari = UrpMateryalOnarici.UrpLitOlustur("Mat3D_MiraSari", Hex("#F8C62F"), 0.52f, 0.10f, Hex("#F2A900") * 0.12f);
            Material matMiraMavi = UrpMateryalOnarici.UrpLitOlustur("Mat3D_MiraMavi", Hex("#2C72FF"), 0.50f, 0.10f, Hex("#1A56E8") * 0.15f);
            Material matDusmanErik = UrpMateryalOnarici.UrpLitOlustur("Mat3D_DusmanErik", Hex("#6A2C91"), 0.68f, 0.18f, Hex("#4C1A6E") * 0.18f);
            Material matDusmanKoyu = UrpMateryalOnarici.UrpLitOlustur("Mat3D_DusmanKabuk", Hex("#43205C"), 0.72f, 0.28f, Hex("#FF7A1A") * 0.20f);
            Material matBossZirh = UrpMateryalOnarici.UrpLitOlustur("Mat3D_TokmakBoss", Hex("#3D1A4F"), 0.74f, 0.32f, Hex("#FF6814") * 0.28f);
            Material matPirpir = UrpMateryalOnarici.UrpLitOlustur("Mat3D_Pirpir", Hex("#FFD23A"), 0.62f, 0.15f, Hex("#42EEFF") * 0.48f);

            // 4. Gerçek AnimatorController'lar
            RuntimeAnimatorController miraAnim = MiraAnimatorOlustur();
            RuntimeAnimatorController slimeAnim = DusmanAnimatorOlustur("Slime",
                "Assets/RPG Monster DUO PBR Polyart/Animations/Slime/IdleBattle_Slime_Anim.fbx",
                "Assets/RPG Monster DUO PBR Polyart/Animations/Slime/Run_Slime_Anim.fbx");
            RuntimeAnimatorController turtleAnim = DusmanAnimatorOlustur("Turtle",
                "Assets/RPG Monster DUO PBR Polyart/Animations/TurtleShell/IdleBattle_TurtleShell_Anim.fbx",
                "Assets/RPG Monster DUO PBR Polyart/Animations/TurtleShell/RunFWD_TurtleShell_Anim.fbx");

            // 5. Prefab referansları (gerçek 3B paketler)
            GameObject miraSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RPG Tiny Hero Duo/Prefab/FemaleCharacterPolyart.prefab");
            GameObject tufekSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Weapons_FREE/Prefabs/rifle_001.prefab");
            GameObject cekicSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AgeSoft/Stylized Mechanized Hammer/Prefab/Stylized Hammer.prefab");
            GameObject petSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Glowbite/External3D/UltimateMonsters/Flying/FBX/Armabee.fbx");
            GameObject slimeSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RPG Monster DUO PBR Polyart/Prefabs/PolyartDefault/SlimePolyart.prefab");
            GameObject turtleSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RPG Monster DUO PBR Polyart/Prefabs/PolyartDefault/TurtleShellPolyart.prefab");
            GameObject bossSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AlienBugProjectFree_PixeliusVita/Bug17_StoneclawBurrower/Prefabs/Bug17_StoneclawBurrower.prefab");
            GameObject hitFxSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Travis Game Assets/Hit Impact Effects/Prefabs/Hits/Hit_01.prefab");
            GameObject deathFxSrc = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Travis Game Assets/Hit Impact Effects/Prefabs/Hits/Hit_03.prefab");

            // 6. Düşman 3B prefab kopyalarını Glowbite renkleriyle oluştur
            GameObject pBit = DusmanPrefabOlustur("PF_Bit", slimeSrc, slimeAnim, matDusmanErik, Vector3.one * 0.85f);
            GameObject pKosucu = DusmanPrefabOlustur("PF_Kosucu", slimeSrc, slimeAnim, UrpMateryalOnarici.UrpLitOlustur("Mat3D_Kosucu", Hex("#B82C6A"), 0.68f, 0.2f, Hex("#FF3E6C") * 0.25f), Vector3.one * 1.05f);
            GameObject pKabuk = DusmanPrefabOlustur("PF_Kabuk", turtleSrc, turtleAnim, matDusmanKoyu, Vector3.one * 1.15f);
            GameObject pTokmak = DusmanPrefabOlustur("PF_TokmakBoss", bossSrc, null, matBossZirh, Vector3.one * 1.55f);
            GameObject pUyari = UyariHalkasiPrefabOlustur(matUyari);

            // 7. Modern UI varlıkları (Free Casual GUI + UX Flat Icons)
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            Sprite spStartBtn = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Others/Other_btn_01.png");
            Sprite spBarBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Others/Shapes/Shape_02.png");
            Sprite spBarFill = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Bars/Bar_Fill_01.png");
            Sprite spBackBtn = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Others/icon_Heart.png");
            Sprite spStar = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Others/icon_Star.png");

            AudioClip clipYagmur = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Sera_Yagmur_Ortam.wav");
            AudioClip clipAtes = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Igne_Tufek_Atis.wav");
            AudioClip clipIsabet = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Bit_Isabet_Kirilma.wav");
            AudioClip clipTik = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/UI_Pirinc_Tik.wav");

            VolumeProfile profile = VolumeProfiliOlustur();

            // 8. Canlı 3B Ana Menü sahnesi
            KurAnaMenu(profile, matZemin, matSinir, matFenerIsik, matMiraSari, matMiraMavi, matPirpir,
                miraSrc, miraAnim, tufekSrc, cekicSrc, petSrc, font, spStartBtn, spBarBg, spStar,
                clipYagmur, clipAtes, clipIsabet, clipTik);

            // 9. 5 Dalgalı Gerçek 3B Savaş sahnesi
            KurSavasSahnesi(profile, matZemin, matSinir, matFenerIsik, matMiraSari, matMiraMavi, matPirpir, matMermiIz, matPetIz, matXp,
                miraSrc, miraAnim, tufekSrc, cekicSrc, petSrc, pBit, pKosucu, pKabuk, pTokmak, pUyari, hitFxSrc, deathFxSrc,
                font, spStartBtn, spBarBg, spBarFill, spBackBtn, spStar,
                clipYagmur, clipAtes, clipIsabet, clipTik);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(AnaMenuYolu, true),
                new EditorBuildSettingsScene(SavasYolu, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(SimulasyonDogrulama.TumunuCalistir(Path.Combine(Directory.GetCurrentDirectory(), "TasarimVerisi", "kurallar.json")));
            PembeMateryalKontrol();
            Debug.Log("VERTICAL_SLICE_3D_HAZIR");
        }

        private static void PembeMateryalKontrol()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            int duzeltilen = 0;
            foreach (string sahneYol in new[] { AnaMenuYolu, SavasYolu })
            {
                Scene s = EditorSceneManager.OpenScene(sahneYol, OpenSceneMode.Single);
                Renderer[] rs = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (Renderer r in rs)
                {
                    Material[] mats = r.sharedMaterials;
                    bool degisti = false;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        Material m = mats[i];
                        if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader" || m.shader.name == "Standard")
                        {
                            if (m != null && urpLit != null) { m.shader = urpLit; EditorUtility.SetDirty(m); }
                            degisti = true; duzeltilen++;
                        }
                    }
                    if (degisti) EditorUtility.SetDirty(r);
                }
                if (duzeltilen > 0) EditorSceneManager.SaveScene(s);
            }
            Debug.Log(duzeltilen == 0 ? "PEMBE_MATERYAL_SIFIR" : $"PEMBE_MATERYAL_ONARILDI: {duzeltilen}");
        }

        private static void KurAnaMenu(
            VolumeProfile profile, Material matZemin, Material matSinir, Material matFenerIsik, Material matMiraSari, Material matMiraMavi, Material matPirpir,
            GameObject miraSrc, RuntimeAnimatorController miraAnim, GameObject tufekSrc, GameObject cekicSrc, GameObject petSrc,
            TMP_FontAsset font, Sprite spStartBtn, Sprite spBarBg, Sprite spStar,
            AudioClip clipYagmur, AudioClip clipAtes, AudioClip clipIsabet, AudioClip clipTik)
        {
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            OrtamAyarla(profile, new Color(0.28f, 0.36f, 0.52f), new Color(0.11f, 0.16f, 0.27f));

            GameObject kamGo = new GameObject("MenuKamera");
            kamGo.tag = "MainCamera";
            Camera cam = kamGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#142238");
            cam.fieldOfView = 42f;
            cam.transform.position = new Vector3(0f, 4.4f, -8.8f);
            cam.transform.rotation = Quaternion.Euler(20f, 0f, 0f);
            UniversalAdditionalCameraData uac = kamGo.AddComponent<UniversalAdditionalCameraData>();
            uac.renderPostProcessing = true;
            uac.renderShadows = true;
            kamGo.AddComponent<AudioListener>();

            OlusturIsiklar();
            Olustur3DArena(matZemin, matSinir, matFenerIsik, true);

            // Canlı 3B Mira + Pırpır
            Mira3DKontrolcu mira = OlusturMira3D(miraSrc, miraAnim, tufekSrc, cekicSrc, matMiraSari, matMiraMavi, new Vector3(0f, 0f, 0f), 1.45f);
            mira.transform.rotation = Quaternion.Euler(0f, 162f, 0f);
            mira.SilahDegistir(SilahTuru.IgneTufegi, false);

            Pirpir3DKontrolcu pet = OlusturPirpir3D(petSrc, matPirpir, mira.transform);
            pet.transform.position = new Vector3(1.5f, 1.9f, 0.5f);

            // Sera kazanılan çiçek (Altın parlayan 3B çiçek kümesi)
            GameObject cicek = NatureEkle("Assets/Glowbite/External3D/NatureMegaKit/FBX/Flower_4_Group.fbx", "SeraCicek", new Vector3(-2.1f, 0f, 0.8f), 1.9f);
            if (cicek == null) cicek = NatureEkle("Assets/SimpleNaturePack/Prefabs/Flowers_01.prefab", "SeraCicek", new Vector3(-2.1f, 0f, 0.8f), 2.1f);

            SeraSesKontrolcu ses = OlusturSes(clipYagmur, clipAtes, clipIsabet, clipTik);
            OlusturEventSystem();

            // Modern Casual Mobil UI Canvas
            Canvas canvas = OlusturCanvas(cam, "AnaMenuCanvas");
            RectTransform safe = OlusturSafeArea(canvas.transform);

            // Üst Polen ve Seviye kapsülleri (canlı renkler, sıfır eskitilmiş antika görünüm)
            GameObject polenKap = ModernPanel(safe, "PolenKapsul", new Color(0.08f, 0.14f, 0.25f, 0.86f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -44f), new Vector2(310f, 96f));
            if (spStar != null) UiIcon(polenKap.transform, spStar, new Vector2(46f, 0f), 56f, new Color(1f, 0.84f, 0.25f));
            TMP_Text polenTxt = UiTmp(polenKap.transform, "PolenYazi", "240", font, 38f, Color.white, TextAlignmentOptions.MidlineLeft, new Vector2(96f, 0f), new Vector2(-18f, 0f));

            GameObject sevKap = ModernPanel(safe, "SeviyeKapsul", new Color(0.08f, 0.14f, 0.25f, 0.86f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -44f), new Vector2(260f, 96f));
            TMP_Text sevTxt = UiTmp(sevKap.transform, "SeviyeYazi", "Sv. 1", font, 38f, Hex("#5EE8FF"), TextAlignmentOptions.Center, Vector2.zero, Vector2.zero);

            // Canlı GLOWBITE başlık (üst barın altında net boşluklu)
            GameObject baslikGo = new GameObject("GlowbiteBaslik", typeof(RectTransform));
            baslikGo.transform.SetParent(safe, false);
            RectTransform bRect = baslikGo.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.5f, 1f);
            bRect.anchorMax = new Vector2(0.5f, 1f);
            bRect.pivot = new Vector2(0.5f, 1f);
            bRect.anchoredPosition = new Vector2(0f, -195f);
            bRect.sizeDelta = new Vector2(920f, 150f);
            TextMeshProUGUI baslik = baslikGo.AddComponent<TextMeshProUGUI>();
            if (font != null) baslik.font = font;
            baslik.text = "<color=#FFD34E>GLOW</color><color=#FFFFFF>BITE</color>";
            baslik.fontSize = 112f;
            baslik.fontStyle = FontStyles.Bold;
            baslik.alignment = TextAlignmentOptions.Center;
            baslik.raycastTarget = false;
            baslik.outlineWidth = 0.22f;
            baslik.outlineColor = new Color(0.06f, 0.10f, 0.20f, 0.95f);

            // Modern yüksek enerjili OYNA butonu (DOTween nefes alan)
            ModernButonEfekti btnOyna = ModernButon(safe, "OynaButon", "OYNA", Hex("#22C55E"), font, 56f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 275f), new Vector2(640f, 148f), true);

            // Alt 4 modern sekme
            GameObject dock = ModernPanel(safe, "AltSekmeDock", new Color(0.07f, 0.12f, 0.22f, 0.92f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(1010f, 158f));
            ModernButonEfekti sSera = ModernButon(dock.transform, "SeraSekme", "Sera", Hex("#0EA5E9"), font, 30f, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-366f, 0f), new Vector2(226f, 114f));
            ModernButonEfekti sYol = ModernButon(dock.transform, "YolculukSekme", "Yolculuk", Hex("#F59E0B"), font, 30f, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-122f, 0f), new Vector2(226f, 114f));
            ModernButonEfekti sAto = ModernButon(dock.transform, "AtolyeSekme", "Atölye", Hex("#8B5CF6"), font, 30f, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(122f, 0f), new Vector2(226f, 114f));
            ModernButonEfekti sKlan = ModernButon(dock.transform, "KlanSekme", "Klan", Hex("#EC4899"), font, 30f, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(366f, 0f), new Vector2(226f, 114f));

            // Atölye silah değişim paneli
            GameObject atolye = ModernPanel(safe, "AtolyePanel", new Color(0.08f, 0.13f, 0.24f, 0.94f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 455f), new Vector2(820f, 220f));
            TMP_Text seciliTxt = UiTmp(atolye.transform, "SeciliSilah", "Seçili: İğne Tüfeği", font, 34f, Hex("#FFE17D"), TextAlignmentOptions.Top, new Vector2(20f, -20f), new Vector2(-20f, 0f));
            ModernButonEfekti btnTufek = ModernButon(atolye.transform, "IgneTufegiSec", "İğne Tüfeği", Hex("#0284C7"), font, 32f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-190f, 28f), new Vector2(340f, 108f));
            ModernButonEfekti btnCekic = ModernButon(atolye.transform, "KokCekiciSec", "Kök Çekici", Hex("#D97706"), font, 32f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(190f, 28f), new Vector2(340f, 108f));
            atolye.SetActive(false);

            // Bilgi / Sera / Klan önizleme paneli
            GameObject bilgi = ModernPanel(safe, "BilgiPanel", new Color(0.08f, 0.13f, 0.24f, 0.94f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(820f, 340f));
            TMP_Text bBaslik = UiTmp(bilgi.transform, "Baslik", "Bilgi", font, 42f, Hex("#FFD863"), TextAlignmentOptions.Top, new Vector2(30f, -28f), new Vector2(-30f, 0f));
            TMP_Text bIcerik = UiTmp(bilgi.transform, "Icerik", "", font, 30f, Color.white, TextAlignmentOptions.Center, new Vector2(36f, -80f), new Vector2(-36f, -96f));
            ModernButonEfekti bKapat = ModernButon(bilgi.transform, "Kapat", "Tamam", Hex("#22C55E"), font, 32f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(280f, 84f));
            bilgi.SetActive(false);

            GameObject mgr = new GameObject("AnaMenu3DYoneticisi");
            AnaMenu3DKontrolcu ctrl = mgr.AddComponent<AnaMenu3DKontrolcu>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("miraVitrin").objectReferenceValue = mira;
            so.FindProperty("kazanilanCicekObjesi").objectReferenceValue = cicek;
            so.FindProperty("polenYazi").objectReferenceValue = polenTxt;
            so.FindProperty("seviyeYazi").objectReferenceValue = sevTxt;
            so.FindProperty("oynaButon").objectReferenceValue = btnOyna;
            so.FindProperty("sekmeSera").objectReferenceValue = sSera;
            so.FindProperty("sekmeYolculuk").objectReferenceValue = sYol;
            so.FindProperty("sekmeAtolye").objectReferenceValue = sAto;
            so.FindProperty("sekmeKlan").objectReferenceValue = sKlan;
            so.FindProperty("atolyePanel").objectReferenceValue = atolye;
            so.FindProperty("silahTufekButon").objectReferenceValue = btnTufek;
            so.FindProperty("silahCekicButon").objectReferenceValue = btnCekic;
            so.FindProperty("seciliSilahYazi").objectReferenceValue = seciliTxt;
            so.FindProperty("bilgiPanel").objectReferenceValue = bilgi;
            so.FindProperty("bilgiBaslik").objectReferenceValue = bBaslik;
            so.FindProperty("bilgiIcerik").objectReferenceValue = bIcerik;
            so.FindProperty("bilgiKapat").objectReferenceValue = bKapat;
            so.FindProperty("sesKontrolcu").objectReferenceValue = ses;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(sahne, AnaMenuYolu);
        }

        private static void KurSavasSahnesi(
            VolumeProfile profile, Material matZemin, Material matSinir, Material matFenerIsik, Material matMiraSari, Material matMiraMavi, Material matPirpir,
            Material matMermiIz, Material matPetIz, Material matXp,
            GameObject miraSrc, RuntimeAnimatorController miraAnim, GameObject tufekSrc, GameObject cekicSrc, GameObject petSrc,
            GameObject pBit, GameObject pKosucu, GameObject pKabuk, GameObject pTokmak, GameObject pUyari, GameObject hitFxSrc, GameObject deathFxSrc,
            TMP_FontAsset font, Sprite spStartBtn, Sprite spBarBg, Sprite spBarFill, Sprite spBackBtn, Sprite spStar,
            AudioClip clipYagmur, AudioClip clipAtes, AudioClip clipIsabet, AudioClip clipTik)
        {
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            OrtamAyarla(profile, new Color(0.28f, 0.36f, 0.50f), new Color(0.11f, 0.16f, 0.25f));

            GameObject kamGo = new GameObject("SavasKamera");
            kamGo.tag = "MainCamera";
            Camera cam = kamGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#121F33");
            UniversalAdditionalCameraData uac = kamGo.AddComponent<UniversalAdditionalCameraData>();
            uac.renderPostProcessing = true;
            uac.renderShadows = true;
            AksiyonKamerasi3D akam = kamGo.AddComponent<AksiyonKamerasi3D>();
            kamGo.AddComponent<AudioListener>();

            OlusturIsiklar();
            Olustur3DArena(matZemin, matSinir, matFenerIsik, false);

            // Gerçek 3B Mira + Pırpır
            Mira3DKontrolcu mira = OlusturMira3D(miraSrc, miraAnim, tufekSrc, cekicSrc, matMiraSari, matMiraMavi, new Vector3(0f, 0f, -2.2f), 1.15f);
            Pirpir3DKontrolcu pet = OlusturPirpir3D(petSrc, matPirpir, mira.transform);
            pet.transform.position = new Vector3(-1.6f, 1.85f, -1.6f);

            SerializedObject kSo = new SerializedObject(akam);
            kSo.FindProperty("takipHedefi").objectReferenceValue = mira.transform;
            kSo.ApplyModifiedPropertiesWithoutUndo();
            akam.KonumUygula();

            // Edit modunda bile canlı savaş karesi görünsün diye önizleme sürüsü (Start() temizler)
            GameObject onizleme = new GameObject("OnizlemeSavasGrubu");
            Vector3[] bitPos =
            {
                new Vector3(-2.6f, 0f, 2.2f), new Vector3(-0.8f, 0f, 2.8f), new Vector3(1.1f, 0f, 2.4f),
                new Vector3(2.8f, 0f, 1.7f), new Vector3(-1.7f, 0f, 4.1f), new Vector3(1.8f, 0f, 4.2f)
            };
            foreach (Vector3 bp in bitPos)
            {
                GameObject e = (GameObject)PrefabUtility.InstantiatePrefab(pBit, onizleme.transform);
                e.transform.position = bp;
                e.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }
            GameObject ksb = (GameObject)PrefabUtility.InstantiatePrefab(pKabuk, onizleme.transform);
            ksb.transform.position = new Vector3(0f, 0f, 5.2f);
            ksb.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            // Önizleme mermi izi ve parlayan XP kristalleri (savaş karesi canlı aksiyon)
            LineRenderer onizIz = new GameObject("OnizlemeMermi", typeof(LineRenderer)).GetComponent<LineRenderer>();
            onizIz.transform.SetParent(onizleme.transform, false);
            onizIz.positionCount = 2;
            onizIz.SetPosition(0, new Vector3(0.45f, 0.95f, -1.7f));
            onizIz.SetPosition(1, new Vector3(1.1f, 0.55f, 2.4f));
            onizIz.widthMultiplier = 0.09f;
            onizIz.sharedMaterial = matMermiIz;

            if (hitFxSrc != null)
            {
                GameObject fxPreview = (GameObject)PrefabUtility.InstantiatePrefab(hitFxSrc, onizleme.transform);
                fxPreview.transform.position = new Vector3(1.1f, 0.65f, 2.4f);
                fxPreview.transform.localScale = Vector3.one * 1.4f;
            }
            Vector3[] xpPos = { new Vector3(-1.4f, 0.45f, 0.8f), new Vector3(0.6f, 0.45f, 1.2f), new Vector3(1.9f, 0.45f, 0.1f) };
            foreach (Vector3 xp in xpPos)
            {
                GameObject k = GameObject.CreatePrimitive(PrimitiveType.Cube);
                k.name = "OnizlemeXP";
                k.transform.SetParent(onizleme.transform, false);
                k.transform.position = xp;
                k.transform.rotation = Quaternion.Euler(35f, 45f, 35f);
                k.transform.localScale = Vector3.one * 0.32f;
                k.GetComponent<Renderer>().sharedMaterial = matXp;
                UnityEngine.Object.DestroyImmediate(k.GetComponent<Collider>());
            }

            // VFX yöneticisi
            GameObject vfxGo = new GameObject("SavasVfxYoneticisi");
            SavasVfxYoneticisi vfx = vfxGo.AddComponent<SavasVfxYoneticisi>();
            LineRenderer igneLr = new GameObject("IgneIz", typeof(LineRenderer)).GetComponent<LineRenderer>();
            igneLr.transform.SetParent(vfxGo.transform, false); igneLr.positionCount = 2; igneLr.sharedMaterial = matMermiIz; igneLr.enabled = false;
            LineRenderer petLr = new GameObject("PetIz", typeof(LineRenderer)).GetComponent<LineRenderer>();
            petLr.transform.SetParent(vfxGo.transform, false); petLr.positionCount = 2; petLr.sharedMaterial = matPetIz; petLr.enabled = false;
            SerializedObject vSo = new SerializedObject(vfx);
            vSo.FindProperty("igneIzi").objectReferenceValue = igneLr;
            vSo.FindProperty("petIzi").objectReferenceValue = petLr;
            vSo.FindProperty("hitEfektPrefab").objectReferenceValue = hitFxSrc;
            vSo.FindProperty("olumEfektPrefab").objectReferenceValue = deathFxSrc;
            vSo.FindProperty("xpKristalMat").objectReferenceValue = matXp;
            vSo.FindProperty("hasarFont").objectReferenceValue = font;
            vSo.ApplyModifiedPropertiesWithoutUndo();

            SeraSesKontrolcu ses = OlusturSes(clipYagmur, clipAtes, clipIsabet, clipTik);
            OlusturEventSystem();

            // Modern Savaş HUD Canvas
            Canvas canvas = OlusturCanvas(cam, "SavasCanvas");
            RectTransform safe = OlusturSafeArea(canvas.transform);

            // Üst HUD: Can barı, DALGA 1/5, XP barı, Menü butonu
            GameObject hudUst = ModernPanel(safe, "CanPanel", new Color(0.07f, 0.12f, 0.22f, 0.86f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -32f), new Vector2(400f, 84f));
            Image canDolgu = DolguBar(hudUst.transform, Hex("#22C55E"), new Vector2(72f, 16f), new Vector2(-18f, -16f));
            if (spBackBtn != null) UiIcon(hudUst.transform, spBackBtn, new Vector2(40f, 0f), 46f, Hex("#FF5E7E"));
            TMP_Text canTxt = UiTmp(hudUst.transform, "CanYazi", "100/100", font, 30f, Color.white, TextAlignmentOptions.Center, new Vector2(54f, 0f), Vector2.zero);

            GameObject dalgaPanel = ModernPanel(safe, "DalgaPanel", new Color(0.07f, 0.12f, 0.22f, 0.88f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(40f, -32f), new Vector2(290f, 84f));
            TMP_Text dalgaTxt = UiTmp(dalgaPanel.transform, "DalgaYazi", "DALGA 1/5", font, 32f, Hex("#FFD863"), TextAlignmentOptions.Center, Vector2.zero, Vector2.zero);

            ModernButonEfekti btnMenu = ModernButon(safe, "MenuButon", "MENÜ", Hex("#475569"), font, 28f, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-28f, -32f), new Vector2(180f, 84f));

            // XP çubuğu
            GameObject xpKok = ModernPanel(safe, "XpPanel", new Color(0.06f, 0.10f, 0.20f, 0.82f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(1024f, 28f));
            Image xpDolgu = DolguBar(xpKok.transform, Hex("#38BDF8"), new Vector2(4f, 4f), new Vector2(-4f, -4f));
            xpDolgu.fillAmount = 0.25f;

            // Boss can barı (5. dalgada açılır)
            GameObject bossKok = ModernPanel(safe, "BossPanel", new Color(0.18f, 0.05f, 0.12f, 0.90f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -178f), new Vector2(780f, 54f));
            Image bossDolgu = DolguBar(bossKok.transform, Hex("#FF4F5A"), new Vector2(8f, 8f), new Vector2(-8f, -8f));
            UiTmp(bossKok.transform, "BossAdi", "TOKMAK • BOSS", font, 26f, Color.white, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero);
            bossKok.SetActive(false);

            // Sürükleme joystick halkası
            GameObject joyHalka = new GameObject("JoystickHalka", typeof(RectTransform), typeof(Image));
            joyHalka.transform.SetParent(canvas.transform, false);
            RectTransform jhRect = joyHalka.GetComponent<RectTransform>();
            jhRect.sizeDelta = new Vector2(190f, 190f);
            joyHalka.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.22f);
            joyHalka.GetComponent<Image>().raycastTarget = false;
            GameObject joyNokta = new GameObject("JoystickNokta", typeof(RectTransform), typeof(Image));
            joyNokta.transform.SetParent(joyHalka.transform, false);
            RectTransform jnRect = joyNokta.GetComponent<RectTransform>();
            jnRect.sizeDelta = new Vector2(76f, 76f);
            joyNokta.GetComponent<Image>().color = new Color(0.98f, 0.80f, 0.24f, 0.85f);
            joyNokta.GetComponent<Image>().raycastTarget = false;
            joyHalka.SetActive(false);

            // 3'lü Kart Seçim Ekranı (180 ms yanlış dokunma korumalı)
            GameObject kartPanel = new GameObject("KartSecimPaneli", typeof(RectTransform), typeof(Image));
            kartPanel.transform.SetParent(safe, false);
            RectTransform kpRect = kartPanel.GetComponent<RectTransform>();
            kpRect.anchorMin = Vector2.zero; kpRect.anchorMax = Vector2.one; kpRect.offsetMin = Vector2.zero; kpRect.offsetMax = Vector2.zero;
            kartPanel.GetComponent<Image>().color = new Color(0.04f, 0.08f, 0.16f, 0.84f);
            GameObject kBasGo = new GameObject("KartBaslik", typeof(RectTransform));
            kBasGo.transform.SetParent(kartPanel.transform, false);
            RectTransform kbr = kBasGo.GetComponent<RectTransform>();
            kbr.anchorMin = new Vector2(0.5f, 1f);
            kbr.anchorMax = new Vector2(0.5f, 1f);
            kbr.pivot = new Vector2(0.5f, 1f);
            kbr.anchoredPosition = new Vector2(0f, -240f);
            kbr.sizeDelta = new Vector2(920f, 180f);
            TextMeshProUGUI kBasTmp = kBasGo.AddComponent<TextMeshProUGUI>();
            if (font != null) kBasTmp.font = font;
            kBasTmp.text = "SEVİYE ATLADIN!\n<size=58%><color=#A5D8FF>Bir güçlendirme seç</color></size>";
            kBasTmp.fontSize = 58f;
            kBasTmp.fontStyle = FontStyles.Bold;
            kBasTmp.color = Hex("#FFD863");
            kBasTmp.alignment = TextAlignmentOptions.Center;
            kBasTmp.raycastTarget = false;

            ModernButonEfekti[] kBtn = new ModernButonEfekti[3];
            TMP_Text[] kBas = new TMP_Text[3];
            TMP_Text[] kEtk = new TMP_Text[3];
            Color[] kRenk = { Hex("#0EA5E9"), Hex("#F59E0B"), Hex("#22C55E") };
            string[] kOrnekAd = { "Zırhlı Kalp", "Seri Atış", "Pırpır" };
            string[] kOrnekEtki = { "+25 maks ve mevcut can.", "Saldırı hızı +%20 artar.", "Pırpır her 1 sn'de 14 hasar." };
            for (int i = 0; i < 3; i++)
            {
                GameObject kart = ModernPanel(kartPanel.transform, "Kart_" + i, new Color(0.09f, 0.15f, 0.28f, 0.98f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 180f - i * 245f), new Vector2(860f, 205f));
                kart.GetComponent<Image>().raycastTarget = true;
                GameObject şerit = new GameObject("RenkSerit", typeof(RectTransform), typeof(Image));
                şerit.transform.SetParent(kart.transform, false);
                RectTransform sr = şerit.GetComponent<RectTransform>();
                sr.anchorMin = new Vector2(0f, 0f); sr.anchorMax = new Vector2(0f, 1f); sr.pivot = new Vector2(0f, 0.5f);
                sr.anchoredPosition = Vector2.zero; sr.sizeDelta = new Vector2(22f, 0f);
                şerit.GetComponent<Image>().color = kRenk[i];
                kBas[i] = UiTmp(kart.transform, "Ad", kOrnekAd[i], font, 44f, kRenk[i], TextAlignmentOptions.TopLeft, new Vector2(52f, -34f), new Vector2(-40f, 0f));
                kEtk[i] = UiTmp(kart.transform, "Etki", kOrnekEtki[i], font, 32f, Color.white, TextAlignmentOptions.BottomLeft, new Vector2(52f, 34f), new Vector2(-40f, -92f));
                kBtn[i] = kart.AddComponent<ModernButonEfekti>();
                SerializedObject kbSo = new SerializedObject(kBtn[i]);
                kbSo.FindProperty("yanlisDokunmaKorumaSuresi").floatValue = 0.18f;
                kbSo.ApplyModifiedPropertiesWithoutUndo();
            }
            kartPanel.SetActive(false);

            // Zafer / Yenilgi paneli
            GameObject sonucPanel = ModernPanel(safe, "SonucPaneli", new Color(0.07f, 0.12f, 0.24f, 0.96f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840f, 520f));
            TMP_Text sBas = UiTmp(sonucPanel.transform, "SonucBaslik", "ZAFER!", font, 72f, Hex("#FFD863"), TextAlignmentOptions.Top, new Vector2(30f, -52f), new Vector2(-30f, 0f));
            TMP_Text sDet = UiTmp(sonucPanel.transform, "SonucDetay", "", font, 36f, Color.white, TextAlignmentOptions.Center, new Vector2(40f, -150f), new Vector2(-40f, -180f));
            ModernButonEfekti sTekrar = ModernButon(sonucPanel.transform, "TekrarOyna", "Tekrar Oyna", Hex("#22C55E"), font, 36f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-190f, 44f), new Vector2(340f, 114f));
            ModernButonEfekti sMenu = ModernButon(sonucPanel.transform, "SonucAnaMenu", "Ana Menü", Hex("#0EA5E9"), font, 36f, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(190f, 44f), new Vector2(340f, 114f));
            sonucPanel.SetActive(false);

            // Oyun yöneticisi bağlama
            GameObject mgr = new GameObject("Savas3DYoneticisi");
            TekParmakGirisKontrolcu giris = mgr.AddComponent<TekParmakGirisKontrolcu>();
            SerializedObject gSo = new SerializedObject(giris);
            gSo.FindProperty("parentCanvas").objectReferenceValue = canvas;
            gSo.FindProperty("analogHalka").objectReferenceValue = jhRect;
            gSo.FindProperty("analogNokta").objectReferenceValue = jnRect;
            gSo.ApplyModifiedPropertiesWithoutUndo();

            Savas3DOyunKontrolcu ctrl = mgr.AddComponent<Savas3DOyunKontrolcu>();
            SerializedObject cSo = new SerializedObject(ctrl);
            cSo.FindProperty("girisKontrolcu").objectReferenceValue = giris;
            cSo.FindProperty("mira3D").objectReferenceValue = mira;
            cSo.FindProperty("pirpir3D").objectReferenceValue = pet;
            cSo.FindProperty("kamera").objectReferenceValue = akam;
            cSo.FindProperty("vfx").objectReferenceValue = vfx;
            cSo.FindProperty("ses").objectReferenceValue = ses;
            cSo.FindProperty("bitPrefab").objectReferenceValue = pBit;
            cSo.FindProperty("kosucuPrefab").objectReferenceValue = pKosucu;
            cSo.FindProperty("kabukPrefab").objectReferenceValue = pKabuk;
            cSo.FindProperty("tokmakPrefab").objectReferenceValue = pTokmak;
            cSo.FindProperty("uyariHalkaPrefab").objectReferenceValue = pUyari;
            cSo.FindProperty("canBarDolgu").objectReferenceValue = canDolgu;
            cSo.FindProperty("canYazi").objectReferenceValue = canTxt;
            cSo.FindProperty("dalgaYazi").objectReferenceValue = dalgaTxt;
            cSo.FindProperty("xpBarDolgu").objectReferenceValue = xpDolgu;
            cSo.FindProperty("bossBarKok").objectReferenceValue = bossKok;
            cSo.FindProperty("bossBarDolgu").objectReferenceValue = bossDolgu;
            cSo.FindProperty("menuButon").objectReferenceValue = btnMenu;
            cSo.FindProperty("kartPanel").objectReferenceValue = kartPanel;
            cSo.FindProperty("sonucPanel").objectReferenceValue = sonucPanel;
            cSo.FindProperty("sonucBaslik").objectReferenceValue = sBas;
            cSo.FindProperty("sonucDetay").objectReferenceValue = sDet;
            cSo.FindProperty("tekrarButon").objectReferenceValue = sTekrar;
            cSo.FindProperty("sonucMenuButon").objectReferenceValue = sMenu;

            SerializedProperty kbProp = cSo.FindProperty("kartButonlar");
            SerializedProperty kaProp = cSo.FindProperty("kartBasliklar");
            SerializedProperty keProp = cSo.FindProperty("kartEtkiler");
            kbProp.arraySize = 3; kaProp.arraySize = 3; keProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                kbProp.GetArrayElementAtIndex(i).objectReferenceValue = kBtn[i];
                kaProp.GetArrayElementAtIndex(i).objectReferenceValue = kBas[i];
                keProp.GetArrayElementAtIndex(i).objectReferenceValue = kEtk[i];
            }
            cSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(sahne, SavasYolu);
        }

        private static void Olustur3DArena(Material matZemin, Material matSinir, Material matFenerIsik, bool menuModu)
        {
            GameObject arena = new GameObject("Arena3D");

            // Geniş ıslak taş yürüyüş zemini
            GameObject zemin = GameObject.CreatePrimitive(PrimitiveType.Plane);
            zemin.name = "TasZemin3D";
            zemin.transform.SetParent(arena.transform, false);
            zemin.transform.localScale = new Vector3(4.5f, 1f, 5.5f);
            zemin.GetComponent<Renderer>().sharedMaterial = matZemin;
            UnityEngine.Object.DestroyImmediate(zemin.GetComponent<Collider>());

            // Savaş sınırı (4 zarif parlayan kenar şeridi)
            if (!menuModu)
            {
                EkleKutu(arena.transform, "Sinir_K", new Vector3(0f, 0.06f, 9.6f), new Vector3(15.2f, 0.10f, 0.18f), matSinir);
                EkleKutu(arena.transform, "Sinir_G", new Vector3(0f, 0.06f, -9.6f), new Vector3(15.2f, 0.10f, 0.18f), matSinir);
                EkleKutu(arena.transform, "Sinir_B", new Vector3(-7.6f, 0.06f, 0f), new Vector3(0.18f, 0.10f, 19.2f), matSinir);
                EkleKutu(arena.transform, "Sinir_D", new Vector3(7.6f, 0.06f, 0f), new Vector3(0.18f, 0.10f, 19.2f), matSinir);
            }

            // Düz beyaz Synty duvar yerine doğal 3B kaya/çalı siperleri
            if (!menuModu)
            {
                Vector3[] sutunPos = { new Vector3(-7.6f, 0f, 9.6f), new Vector3(7.6f, 0f, 9.6f), new Vector3(-7.6f, 0f, -9.6f), new Vector3(7.6f, 0f, -9.6f) };
                foreach (Vector3 sp in sutunPos)
                {
                    GameObject pil = NatureEkle("Assets/SimpleNaturePack/Prefabs/Rock_02.prefab", "KoseKaya", sp, 1.55f);
                    if (pil != null) pil.transform.SetParent(arena.transform, true);
                }
                GameObject w1 = NatureEkle("Assets/SimpleNaturePack/Prefabs/Rock_03.prefab", "SiperKaya_L", new Vector3(-4.6f, 0f, 4.8f), 1.35f);
                GameObject w2 = NatureEkle("Assets/SimpleNaturePack/Prefabs/Rock_04.prefab", "SiperKaya_R", new Vector3(4.6f, 0f, 4.8f), 1.35f);
                if (w1 != null) w1.transform.SetParent(arena.transform, true);
                if (w2 != null) w2.transform.SetParent(arena.transform, true);
            }

            // AERO hacimli sis parçacık ışıkları (varsa)
            GameObject aeroPref = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Mirza/AERO - Volumetric Fog and Mist/Prefabs/Particle Lights.prefab");
            if (aeroPref != null)
            {
                GameObject aero = (GameObject)PrefabUtility.InstantiatePrefab(aeroPref, arena.transform);
                aero.transform.position = new Vector3(0f, 1.8f, 2f);
            }

            // Kenarlarda gerçek 3B ağaç, çalı, kaya, çiçek (Low-Poly Simple Nature Pack + NatureMegaKit)
            string[] agaclar =
            {
                "Assets/SimpleNaturePack/Prefabs/Tree_01.prefab",
                "Assets/SimpleNaturePack/Prefabs/Tree_02.prefab",
                "Assets/SimpleNaturePack/Prefabs/Tree_03.prefab"
            };
            Vector3[] agacPos = menuModu
                ? new[] { new Vector3(-4.2f, 0f, 3.6f), new Vector3(4.2f, 0f, 3.8f), new Vector3(-5.8f, 0f, 1.4f), new Vector3(5.8f, 0f, 1.2f) }
                : new[] { new Vector3(-9.2f, 0f, 7.6f), new Vector3(9.2f, 0f, 7.8f), new Vector3(-9.4f, 0f, -1.5f), new Vector3(9.4f, 0f, -1.2f), new Vector3(-8.8f, 0f, -8.5f), new Vector3(8.8f, 0f, -8.5f) };

            for (int i = 0; i < agacPos.Length; i++)
            {
                GameObject t = NatureEkle(agaclar[i % agaclar.Length], "Agac3D_" + i, agacPos[i], menuModu ? 1.15f : 1.3f);
                if (t != null) t.transform.SetParent(arena.transform, true);
            }

            Vector3[] kayaPos = menuModu
                ? new[] { new Vector3(-2.8f, 0f, 2.4f), new Vector3(2.9f, 0f, 2.5f) }
                : new[] { new Vector3(-8.2f, 0f, 5.2f), new Vector3(8.2f, 0f, 5.5f), new Vector3(-8.4f, 0f, 1.8f), new Vector3(8.4f, 0f, 1.6f), new Vector3(-8.0f, 0f, -5.2f), new Vector3(8.0f, 0f, -5.0f) };
            for (int i = 0; i < kayaPos.Length; i++)
            {
                GameObject r = NatureEkle("Assets/SimpleNaturePack/Prefabs/Rock_01.prefab", "Kaya3D_" + i, kayaPos[i], 1.4f);
                if (r != null) r.transform.SetParent(arena.transform, true);
            }

            Vector3[] caliPos = menuModu
                ? new[] { new Vector3(-3.0f, 0f, 1.2f), new Vector3(3.0f, 0f, 1.1f), new Vector3(-1.4f, 0f, 2.8f), new Vector3(1.6f, 0f, 2.8f) }
                : new[] { new Vector3(-7.9f, 0f, 8.8f), new Vector3(-4.0f, 0f, 10.2f), new Vector3(4.0f, 0f, 10.2f), new Vector3(7.9f, 0f, 8.8f), new Vector3(-8.0f, 0f, -7.8f), new Vector3(8.0f, 0f, -7.8f) };
            for (int i = 0; i < caliPos.Length; i++)
            {
                GameObject b = NatureEkle("Assets/SimpleNaturePack/Prefabs/Bush_01.prefab", "Cali3D_" + i, caliPos[i], 1.5f);
                if (b != null) b.transform.SetParent(arena.transform, true);
            }

            // 4 Köşe 3B sıcak fener direği (Point Light)
            Vector3[] fenerler = menuModu
                ? new[] { new Vector3(-2.6f, 0f, 2.2f), new Vector3(2.6f, 0f, 2.2f) }
                : new[] { new Vector3(-7.2f, 0f, 9.2f), new Vector3(7.2f, 0f, 9.2f), new Vector3(-7.2f, 0f, -9.2f), new Vector3(7.2f, 0f, -9.2f) };
            for (int i = 0; i < fenerler.Length; i++)
            {
                GameObject d = new GameObject("FenerDirek_" + i);
                d.transform.SetParent(arena.transform, false);
                d.transform.position = fenerler[i];
                EkleKutu(d.transform, "Direk", new Vector3(0f, 1.5f, 0f), new Vector3(0.24f, 3.0f, 0.24f), matSinir);
                GameObject kure = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                kure.name = "FenerKure";
                kure.transform.SetParent(d.transform, false);
                kure.transform.localPosition = new Vector3(0f, 3.1f, 0f);
                kure.transform.localScale = Vector3.one * 0.65f;
                kure.GetComponent<Renderer>().sharedMaterial = matFenerIsik;
                UnityEngine.Object.DestroyImmediate(kure.GetComponent<Collider>());
                Light l = kure.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = Hex("#FFC04D");
                l.intensity = 7.5f;
                l.range = 12f;
                l.shadows = LightShadows.None;
            }
        }

        private static Mira3DKontrolcu OlusturMira3D(GameObject miraSrc, RuntimeAnimatorController miraAnim, GameObject tufekSrc, GameObject cekicSrc, Material matSari, Material matMavi, Vector3 pos, float olcek)
        {
            GameObject kok = new GameObject("Mira3D");
            kok.transform.position = pos;

            GameObject model = miraSrc != null ? (GameObject)PrefabUtility.InstantiatePrefab(miraSrc, kok.transform) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
            model.name = "MiraModel";
            model.transform.localPosition = Vector3.zero;
            model.transform.localScale = Vector3.one * olcek;

            Animator anim = model.GetComponentInChildren<Animator>();
            if (anim != null && miraAnim != null)
            {
                anim.runtimeAnimatorController = miraAnim;
                anim.applyRootMotion = false;
            }

            // Canlı sarı yağmurluk / mavi atkı dokunuşu (orijinal kılıç/kalkanı gizle!)
            foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
            {
                string tn = t.name.ToLowerInvariant();
                if (tn.Contains("sword") || tn.Contains("shield") || tn.Contains("ohs"))
                {
                    t.gameObject.SetActive(false);
                }
            }
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
            {
                string rn = r.name.ToLowerInvariant();
                if (rn.Contains("body") || rn.Contains("cloth") || rn.Contains("armor"))
                {
                    r.sharedMaterial = matSari;
                }
                else if (rn.Contains("hair") || rn.Contains("cape") || rn.Contains("cloak") || rn.Contains("belt"))
                {
                    r.sharedMaterial = matMavi;
                }
            }

            // Sağ el soketini bul
            Transform el = ElBul(model.transform);
            GameObject tufek = null;
            GameObject cekic = null;
            Transform namlu = null;
            if (tufekSrc != null)
            {
                tufek = (GameObject)PrefabUtility.InstantiatePrefab(tufekSrc, el);
                tufek.name = "IgneTufegi3D";
                tufek.transform.localPosition = new Vector3(0.05f, 0.04f, 0.16f);
                tufek.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                tufek.transform.localScale = Vector3.one * 0.72f;
                GameObject nm = new GameObject("NamluUcu");
                nm.transform.SetParent(tufek.transform, false);
                nm.transform.localPosition = new Vector3(0f, 0.05f, 0.9f);
                namlu = nm.transform;
            }
            if (cekicSrc != null)
            {
                cekic = (GameObject)PrefabUtility.InstantiatePrefab(cekicSrc, el);
                cekic.name = "KokCekici3D";
                cekic.transform.localPosition = new Vector3(0.04f, 0.06f, 0.06f);
                cekic.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                cekic.transform.localScale = Vector3.one * 0.55f;
                cekic.SetActive(false);
            }

            // Sırt feneri dinamik ışığı
            GameObject fener = new GameObject("SirtFeneriIsik");
            fener.transform.SetParent(kok.transform, false);
            fener.transform.localPosition = new Vector3(0f, 1.35f * olcek, -0.45f * olcek);
            Light fl = fener.AddComponent<Light>();
            fl.type = LightType.Point;
            fl.color = Hex("#FFC44D");
            fl.intensity = 6.0f;
            fl.range = 9.0f;
            fl.shadows = LightShadows.None;

            // Canlı pozda görünsün diye Edit modunda Idle 0.1s örnekle
            if (anim != null && miraAnim != null)
            {
                anim.Update(0.15f);
            }
            Mira3DKontrolcu ctrl = kok.AddComponent<Mira3DKontrolcu>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("animator").objectReferenceValue = anim;
            so.FindProperty("igneTufegiObjesi").objectReferenceValue = tufek;
            so.FindProperty("kokCekiciObjesi").objectReferenceValue = cekic;
            so.FindProperty("namluNoktasi").objectReferenceValue = namlu;
            so.FindProperty("fenerIsikNoktasi").objectReferenceValue = fener.transform;
            so.ApplyModifiedPropertiesWithoutUndo();
            return ctrl;
        }

        private static Pirpir3DKontrolcu OlusturPirpir3D(GameObject petSrc, Material matPirpir, Transform takip)
        {
            GameObject kok = new GameObject("Pirpir3D");
            if (petSrc != null)
            {
                GameObject m = (GameObject)PrefabUtility.InstantiatePrefab(petSrc, kok.transform);
                m.transform.localScale = Vector3.one * 0.36f;
                foreach (Renderer r in m.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = matPirpir;
            }
            Light pl = kok.AddComponent<Light>();
            pl.type = LightType.Point;
            pl.color = Hex("#4EF2FF");
            pl.intensity = 3.2f;
            pl.range = 5.0f;
            pl.shadows = LightShadows.None;

            Pirpir3DKontrolcu p = kok.AddComponent<Pirpir3DKontrolcu>();
            SerializedObject so = new SerializedObject(p);
            so.FindProperty("takipHedefi").objectReferenceValue = takip;
            so.ApplyModifiedPropertiesWithoutUndo();
            return p;
        }

        private static GameObject DusmanPrefabOlustur(string ad, GameObject src, RuntimeAnimatorController animCtrl, Material mat, Vector3 scale)
        {
            string yol = PrefabKlasor + "/" + ad + ".prefab";
            GameObject kok = new GameObject(ad);
            if (src != null)
            {
                GameObject m = (GameObject)PrefabUtility.InstantiatePrefab(src, kok.transform);
                m.transform.localScale = scale;
                Animator a = m.GetComponentInChildren<Animator>();
                if (a != null && animCtrl != null) a.runtimeAnimatorController = animCtrl;
                foreach (Renderer r in m.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = mat;
            }

            Dusman3DKontrolcu dk = kok.AddComponent<Dusman3DKontrolcu>();
            dk.animator = kok.GetComponentInChildren<Animator>();
            dk.rendererlar = kok.GetComponentsInChildren<Renderer>(true);
            dk.temelOlcek = Vector3.one;

            GameObject pref = PrefabUtility.SaveAsPrefabAsset(kok, yol);
            UnityEngine.Object.DestroyImmediate(kok);
            return pref;
        }

        private static GameObject UyariHalkasiPrefabOlustur(Material mat)
        {
            string yol = PrefabKlasor + "/PF_UyariHalkasi.prefab";
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "PF_UyariHalkasi";
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.localScale = new Vector3(1f, 0.02f, 1f);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            GameObject pref = PrefabUtility.SaveAsPrefabAsset(go, yol);
            UnityEngine.Object.DestroyImmediate(go);
            return pref;
        }

        private static RuntimeAnimatorController MiraAnimatorOlustur()
        {
            string path = AnimKlasor + "/MiraController.controller";
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimationClip idle = KlipYukle("Assets/RPG Tiny Hero Duo/Animation/SwordAndShield/Idle_Normal_SwordAndShield.fbx");
            AnimationClip run = KlipYukle("Assets/RPG Tiny Hero Duo/Animation/SwordAndShield/InPlace/MoveFWD_Battle_InPlace_SwordAndShield.fbx");
            AnimationClip atk = KlipYukle("Assets/RPG Tiny Hero Duo/Animation/SwordAndShield/Attack01_SwordAndShiled.fbx");

            AnimatorState stIdle = sm.AddState("Idle"); stIdle.motion = idle;
            sm.defaultState = stIdle;
            AnimatorState stRun = sm.AddState("Run"); stRun.motion = run;
            AnimatorState stAtk = sm.AddState("Attack"); stAtk.motion = atk;

            var t1 = stIdle.AddTransition(stRun); t1.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed"); t1.hasExitTime = false; t1.duration = 0.08f;
            var t2 = stRun.AddTransition(stIdle); t2.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed"); t2.hasExitTime = false; t2.duration = 0.08f;
            var t3 = sm.AddAnyStateTransition(stAtk); t3.AddCondition(AnimatorConditionMode.If, 0, "Attack"); t3.duration = 0.05f;
            var t4 = stAtk.AddTransition(stIdle); t4.hasExitTime = true; t4.exitTime = 0.72f; t4.duration = 0.08f;
            return ctrl;
        }

        private static RuntimeAnimatorController DusmanAnimatorOlustur(string ad, string idleFbx, string runFbx)
        {
            string path = AnimKlasor + "/" + ad + "Controller.controller";
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
            AnimatorState stIdle = sm.AddState("Idle"); stIdle.motion = KlipYukle(idleFbx);
            AnimatorState stRun = sm.AddState("Run"); stRun.motion = KlipYukle(runFbx);
            var t1 = stIdle.AddTransition(stRun); t1.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed"); t1.hasExitTime = false;
            var t2 = stRun.AddTransition(stIdle); t2.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed"); t2.hasExitTime = false;
            return ctrl;
        }

        private static AnimationClip KlipYukle(string fbxPath)
        {
            foreach (UnityEngine.Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (obj is AnimationClip c && !c.name.StartsWith("__preview__")) return c;
            }
            return null;
        }

        private static Transform ElBul(Transform kok)
        {
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.IndexOf("Hand_R", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    t.name.IndexOf("RightHand", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    t.name.IndexOf("weapon", StringComparison.OrdinalIgnoreCase) >= 0)
                    return t;
            }
            return kok;
        }

        private static GameObject NatureEkle(string path, string ad, Vector3 pos, float scale)
        {
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (src == null) return null;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(src);
            go.name = ad;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        private static VolumeProfile VolumeProfiliOlustur()
        {
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeYolu);
            if (profile == null) { profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, VolumeYolu); }
            profile.components.Clear();

            Tonemapping tm = profile.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.ACES);
            Bloom b = profile.Add<Bloom>(true); b.threshold.Override(1.0f); b.intensity.Override(0.45f); b.scatter.Override(0.62f);
            Vignette v = profile.Add<Vignette>(true); v.intensity.Override(0.18f); v.smoothness.Override(0.45f);
            ColorAdjustments ca = profile.Add<ColorAdjustments>(true); ca.postExposure.Override(0.28f); ca.contrast.Override(12f); ca.saturation.Override(14f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static void OrtamAyarla(VolumeProfile profile, Color ambient, Color fogCol)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogCol;
            RenderSettings.fogDensity = 0.024f;
            GameObject vGo = new GameObject("GlobalVolume");
            Volume v = vGo.AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = profile;
        }

        private static void OlusturIsiklar()
        {
            GameObject ay = new GameObject("AyIsigi_Directional");
            Light l = ay.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = Hex("#D6E8FF");
            l.intensity = 1.45f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.55f;
            ay.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private static Material ZeminMatOlustur()
        {
            string yol = MatKlasor + "/Mat3D_ArenaZemin.mat";
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Glowbite/External3D/NatureMegaKit/Textures/PathRocks_Diffuse.png");
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", new Vector2(10f, 12f));
            }
            m.SetColor("_BaseColor", Hex("#40566E"));
            m.SetFloat("_Smoothness", 0.35f);
            m.SetFloat("_Metallic", 0.05f);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material ParcaMat(string ad, Color col, bool transparent)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            m.SetColor("_BaseColor", col);
            if (transparent)
            {
                m.SetFloat("_Surface", 1f);
                m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.renderQueue = (int)RenderQueue.Transparent;
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static SeraSesKontrolcu OlusturSes(AudioClip y, AudioClip a, AudioClip i, AudioClip t)
        {
            GameObject go = new GameObject("SesYoneticisi");
            AudioSource s1 = go.AddComponent<AudioSource>(); s1.loop = true; s1.volume = 0.24f;
            AudioSource s2 = go.AddComponent<AudioSource>();
            SeraSesKontrolcu c = go.AddComponent<SeraSesKontrolcu>();
            SerializedObject so = new SerializedObject(c);
            so.FindProperty("ortamKaynak").objectReferenceValue = s1;
            so.FindProperty("efektKaynak").objectReferenceValue = s2;
            so.FindProperty("yagmurOrtam").objectReferenceValue = y;
            so.FindProperty("igneAtis").objectReferenceValue = a;
            so.FindProperty("isabetKirilma").objectReferenceValue = i;
            so.FindProperty("pirincTik").objectReferenceValue = t;
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
        }

        private static void OlusturEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas OlusturCanvas(Camera cam, string ad)
        {
            GameObject go = new GameObject(ad);
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 1.8f;
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1080f, 1920f);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        private static RectTransform OlusturSafeArea(Transform parent)
        {
            GameObject go = new GameObject("SafeArea", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            go.AddComponent<GuvenliAlanUyarlayici>();
            return r;
        }

        private static GameObject ModernPanel(Transform parent, string ad, Color renk, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = aMin; r.anchorMax = aMax; r.pivot = new Vector2(aMin.x == aMax.x ? aMin.x : 0.5f, aMin.y == aMax.y ? aMin.y : 0.5f);
            r.anchoredPosition = pos; r.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.color = renk;
            img.raycastTarget = false;
            return go;
        }

        private static Image DolguBar(Transform parent, Color renk, Vector2 offMin, Vector2 offMax)
        {
            GameObject go = new GameObject("Dolgu", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = offMin; r.offsetMax = offMax;
            Image img = go.GetComponent<Image>();
            img.color = renk;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            img.raycastTarget = false;
            return img;
        }

        private static void UiIcon(Transform parent, Sprite sp, Vector2 pos, float boyut, Color tint)
        {
            GameObject go = new GameObject("Ikon", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0f, 0.5f); r.anchorMax = new Vector2(0f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(boyut, boyut);
            Image img = go.GetComponent<Image>(); img.sprite = sp; img.preserveAspect = true; img.color = tint; img.raycastTarget = false;
        }

        private static TMP_Text UiTmp(Transform parent, string ad, string text, TMP_FontAsset font, float size, Color col, TextAlignmentOptions align, Vector2 offMin, Vector2 offMax)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = offMin; r.offsetMax = offMax;
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = text; t.fontSize = size; t.fontStyle = FontStyles.Bold; t.color = col; t.alignment = align; t.raycastTarget = false;
            return t;
        }

        private static ModernButonEfekti ModernButon(Transform parent, string ad, string text, Color bg, TMP_FontAsset font, float size, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 boyut, bool nefes = false)
        {
            GameObject go = ModernPanel(parent, ad, bg, aMin, aMax, pos, boyut);
            Image img = go.GetComponent<Image>();
            Sprite btnSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Others/Other_btn_01.png");
            if (btnSp != null) { img.sprite = btnSp; img.type = btnSp.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple; }
            img.raycastTarget = true;
            UiTmp(go.transform, "Yazi", text, font, size, Color.white, TextAlignmentOptions.Center, new Vector2(10f, 4f), new Vector2(-10f, -4f));
            ModernButonEfekti btn = go.AddComponent<ModernButonEfekti>();
            if (nefes)
            {
                SerializedObject so = new SerializedObject(btn);
                so.FindProperty("nefesAlsın").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            return btn;
        }

        private static void EkleKutu(Transform p, string ad, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = ad; g.transform.SetParent(p, false); g.transform.localPosition = pos; g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = mat;
            UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
        }

        private static void Klasor(string yol) { if (!Directory.Exists(yol)) Directory.CreateDirectory(yol); }
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }
    }
}

