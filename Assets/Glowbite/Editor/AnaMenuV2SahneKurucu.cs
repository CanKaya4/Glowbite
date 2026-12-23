using System;
using System.IO;
using System.Linq;
using Glowbite.Sunum;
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
using UnityEngine.TextCore.LowLevel;

namespace Glowbite.Editor
{
    /// <summary>
    /// Görev 01 (AnaMenu.unity) için tüm geçici prosedürel/Lego 3B modelleri silip
    /// GlowbiteSanat/Aktarim içinden alınan gerçek MiraMenu.fbx (MenuIdle, 3.60 sn),
    /// Mira_Atlas.png, GeceSerasi.png, Tramvay.png, Golge.png ve ayrık şeffaf UI
    /// parçalarını kuran editör aracı. CamSera_Savas.unity'ye dokunmaz.
    /// </summary>
    public static class AnaMenuV2SahneKurucu
    {
        public const string SahneYolu = "Assets/Glowbite/Scenes/AnaMenu.unity";
        private const string ModelKlasor = "Assets/Glowbite/External3D/Local3D/Menu01";
        private const string MiraFbxYolu = ModelKlasor + "/MiraMenu.fbx";
        private const string MiraAtlasYolu = ModelKlasor + "/Mira_Atlas.png";

        private const string UiKlasor = "Assets/Glowbite/Art/UI/Menu01";
        private const string DekorYolu = UiKlasor + "/GeceSerasi.png";
        private const string LogoYolu = UiKlasor + "/GlowbiteLogo.png";
        private const string BiletYolu = UiKlasor + "/Bilet.png";
        private const string IkonKlasor = UiKlasor + "/Ikonlar";
        private const string YaziKlasor = UiKlasor + "/Yazi";

        private const string MatKlasor = "Assets/Glowbite/Materials/V2";
        private const string VolumeYolu = MatKlasor + "/Glowbite_AnaMenuV2_Volume.asset";
        private const string AcYolu = MatKlasor + "/AC_MiraMenu01.controller";

        private const string EskiPrefabKlasor = "Assets/Glowbite/Prefabs3D/V2";

        // Sahne.py referans sabitleri (360x640, ortho_scale = 640 / 108 = 5.9259)
        private const float DesignU = 108f;
        private const float OrthoSize9x16 = 640f / DesignU * 0.5f; // 2.96296f

        [MenuItem("Glowbite/GorselV2/01 Ana Ekran Sahnesini Kur")]
        public static void Kur()
        {
            Klasor(MatKlasor);

            // 1. Geçici Lego/prova prefablarını temizle (yeniden geri gelmemesi için)
            EskiProvaPrefablariniSil();

            // 2. Import ayarları, materyaller, Animator ve Türkçe OpenSans SDF fontları
            VarliklariHazirla(out Material matKanvas, out Material matIsik, out AnimatorController ac, out TMP_FontAsset fontBold, out TMP_FontAsset fontExtra);

            // 3. Yeni boş AnaMenu.unity sahnesi
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Hex("#35596D");
            RenderSettings.ambientEquatorColor = Hex("#2B4957");
            RenderSettings.ambientGroundColor = Hex("#142630");
            RenderSettings.fog = false;

            // Düzeltilmiş GlobalVolume (sub-asset olarak düzgün kaydedilir, Bloom patlaması yok)
            VolumeProfile volProfile = VolumeOlustur();
            GameObject volGo = new GameObject("GlobalVolume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.sharedProfile = volProfile;

            // 4. Katmanlar
            GameObject katmanArkaPlan = new GameObject("Katman_ArkaPlan");
            GameObject katmanGolgeler = new GameObject("Katman_KontakGolge");
            GameObject katmanKarakterler = new GameObject("Katman_Karakterler");

            // 5. Ortografik MenuKamera (Sahne.py'deki ortho_scale=5.926 -> size=2.963)
            GameObject camGo = new GameObject("MenuKamera");
            camGo.tag = "MainCamera";
            Camera menuCam = camGo.AddComponent<Camera>();
            menuCam.orthographic = true;
            menuCam.orthographicSize = OrthoSize9x16;
            menuCam.clearFlags = CameraClearFlags.SolidColor;
            menuCam.backgroundColor = Hex("#062533");
            menuCam.nearClipPlane = 0.1f;
            menuCam.farClipPlane = 50f;
            menuCam.cullingMask = ~0;
            camGo.AddComponent<AudioListener>();
            UniversalAdditionalCameraData camData = menuCam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = true;
            camData.renderShadows = true;
            camData.renderType = CameraRenderType.Base;

            // Kamera açısı: Blender (Z yukarı) AZ=-0.65, EL=0.11 karşılığı Unity (Y yukarı)
            // İlk hizalamayı kamerayı doğrudan MiraMenu'nun ön-sağ tarafına döndürerek yapıyoruz
            MenuKameraUyarlayici kamUyar = camGo.AddComponent<MenuKameraUyarlayici>();
            kamUyar.Ayarla(OrthoSize9x16, 9f / 16f);

            // 6. Kontrollü Işıklandırma (5 aşırı nokta ışığı KALDIRILDI!)
            GameObject anaIsikGo = new GameObject("GeceAnaIsik");
            Light anaIsik = anaIsikGo.AddComponent<Light>();
            anaIsik.type = LightType.Directional;
            anaIsik.color = Hex("#FFE2B5");
            anaIsik.intensity = 1.05f;
            anaIsik.shadows = LightShadows.Soft;
            anaIsik.shadowStrength = 0.25f;
            anaIsikGo.transform.rotation = Quaternion.Euler(34f, -38f, 0f);

            GameObject dolguIsikGo = new GameObject("GeceDolguIsik");
            Light dolguIsik = dolguIsikGo.AddComponent<Light>();
            dolguIsik.type = LightType.Directional;
            dolguIsik.color = Hex("#7FB8CF");
            dolguIsik.intensity = 0.38f;
            dolguIsik.shadows = LightShadows.None;
            dolguIsikGo.transform.rotation = Quaternion.Euler(18f, 138f, 0f);

            // 7. Gerçek MiraMenu.fbx (24 kemik, 3 ayrı çizici: Mira, Pirpir, KokCekici)
            GameObject miraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MiraFbxYolu);
            if (miraPrefab == null)
            {
                Debug.LogError("ANAMENU_V2_HATA: MiraMenu.fbx yüklenemedi: " + MiraFbxYolu);
                return;
            }

            GameObject miraKok = new GameObject("MiraMenuKok");
            miraKok.transform.SetParent(katmanKarakterler.transform, false);
            Yerel3DYuva yuva = miraKok.AddComponent<Yerel3DYuva>();
            yuva.YuvaKur(Yerel3DYuvaTuru.Mira, 1.35f, miraKok.transform, false);

            GameObject miraInst = PrefabUtility.InstantiatePrefab(miraPrefab, miraKok.transform) as GameObject;
            if (miraInst == null) miraInst = UnityEngine.Object.Instantiate(miraPrefab, miraKok.transform);
            miraInst.name = "MiraMenu_Model";
            miraInst.transform.localPosition = Vector3.zero;
            miraInst.transform.localRotation = Quaternion.identity;
            miraInst.transform.localScale = Vector3.one;

            // 3 ayrı çiziciyi bul ve GB_Kanvas / GB_Isik materyallerini kesin eşle
            Renderer miraR = null, pirpirR = null, cekicR = null;
            foreach (Renderer r in miraInst.GetComponentsInChildren<Renderer>(true))
            {
                string ad = r.gameObject.name;
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    string mn = mats[i] != null ? mats[i].name : "";
                    if (mn.Contains("Isik") || (mats.Length == 2 && i == 1))
                        mats[i] = matIsik;
                    else
                        mats[i] = matKanvas;
                }
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = false;

                if (ad.Contains("Pirpir")) pirpirR = r;
                else if (ad.Contains("Cekic") || ad.Contains("KokCekici")) cekicR = r;
                else if (ad.Contains("Mira")) miraR = r;
            }

            Animator anim = miraInst.GetComponent<Animator>();
            if (anim == null) anim = miraInst.AddComponent<Animator>();
            anim.runtimeAnimatorController = ac;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // MenuIdle klibini örnekle (t=0) ve kemik yönelimine göre kamerayı tam Sahne.py gibi oturt
            anim.Play("MenuIdle", 0, 0f);
            anim.Update(0f);

            Transform headBone = KemikBul(miraInst.transform, "Head");
            Transform handLBone = KemikBul(miraInst.transform, "Hand.L");
            Transform pirpirBone = KemikBul(miraInst.transform, "Pirpir");
            Transform hammerBone = KemikBul(miraInst.transform, "Hammer");

            // MiraMenu.fbx'in Blender'da baktığı eksen (+X/-Z) farkını otomatik dengelemek için:
            // Pırpır sağda, Çekiç solda olacak şekilde kamerayı Mira'nın ön yüzüne çevir
            Vector3 miraMerkez = miraR != null ? miraR.bounds.center : new Vector3(0f, 0.7f, 0f);
            Vector3 pirpirMerkez = pirpirR != null ? pirpirR.bounds.center : (miraMerkez + Vector3.right * 0.5f);
            Vector3 cekicMerkez = cekicR != null ? cekicR.bounds.center : (miraMerkez + Vector3.left * 0.5f);

            // Modelde yatay düzlemde sağ yön: çekicten -> Pırpır'a
            Vector3 sagYonu = pirpirMerkez - cekicMerkez;
            sagYonu.y = 0f;
            if (sagYonu.sqrMagnitude < 0.001f) sagYonu = Vector3.right;
            sagYonu.Normalize();

            // Yukarı vektör Y, ileri (kameranın baktığı yön): sag x yukari -> Mira'nın ön yüzüne bakar!
            Vector3 bakisYonu = Vector3.Cross(sagYonu, Vector3.up).normalized;
            // Hafif yukarıdan aşağı bakış (Sahne.py EL = 0.11 rad ≈ 6.3°)
            float elRad = 0.11f;
            Vector3 camForward = (bakisYonu * Mathf.Cos(elRad) - Vector3.up * Mathf.Sin(elRad)).normalized;
            Quaternion camRot = Quaternion.LookRotation(camForward, Vector3.up);
            Vector3 camRight = camRot * Vector3.right;
            Vector3 camUp = camRot * Vector3.up;

            // Sahne.py'de center noktası ekranın (180, 320) merkezidir.
            // Baş (Head) yaklaşık (185, 252) -> merkezden +68/108 yukarı, -5/108 sola
            Vector3 refPivot = miraMerkez;
            if (headBone != null)
            {
                refPivot = headBone.position - camRight * ((185f - 180f) / DesignU) - camUp * ((320f - 252f) / DesignU);
            }
            menuCam.transform.rotation = camRot;
            menuCam.transform.position = refPivot - camForward * 10f;

            // 8. Katman_ArkaPlan: GeceSerasi.png (sabit arka dekor) + 9:20 uzantıları + Tramvay.png
            Vector3 TasarimNokta(float x, float y, float derinlik)
            {
                return refPivot + camRight * ((x - 180f) / DesignU) + camUp * ((320f - y) / DesignU) + camForward * derinlik;
            }

            float dekorW = 360.2f / DesignU;
            float dekorH = 640.2f / DesignU;

            Texture2D texDekor = AssetDatabase.LoadAssetAtPath<Texture2D>(DekorYolu);
            Material matDekor = UnlitTexMat("MatMenu01_GeceSerasi", texDekor, false);
            GameObject dekorQuad = QuadOlustur(katmanArkaPlan.transform, "GeceSerasiDekor", matDekor,
                TasarimNokta(180f, 320f, 6.0f), camRot, new Vector3(dekorW, dekorH, 1f), false);

            // 9:20 uzun telefon için üst/alt koyu kenar uzantıları (çift çizim yok, kesintisiz)
            Material matUstUz = UnlitColorMat("MatMenu01_UstUzanti", Hex("#071C2A"));
            Material matAltUz = UnlitColorMat("MatMenu01_AltUzanti", Hex("#062533"));
            QuadOlustur(katmanArkaPlan.transform, "UstUzanti", matUstUz,
                TasarimNokta(180f, -140f, 6.05f), camRot, new Vector3(dekorW * 2.2f, 280f / DesignU, 1f), false);
            QuadOlustur(katmanArkaPlan.transform, "AltUzanti", matAltUz,
                TasarimNokta(180f, 780f, 6.05f), camRot, new Vector3(dekorW * 2.2f, 280f / DesignU, 1f), false);

            // ArkaTramvay (viyadük rayı üstünde, 18 sn geçiş)
            Texture2D texTramvay = AssetDatabase.LoadAssetAtPath<Texture2D>(IkonKlasor + "/Tramvay.png");
            Material matTram = UnlitTexMat("MatMenu01_Tramvay", texTramvay, true);
            Quaternion tramRot = camRot * Quaternion.Euler(0f, 0f, 8.6f);
            float tramSize = 48f / DesignU;
            Vector3 tramBas = TasarimNokta(266f, 203.2f, 5.2f);
            Vector3 tramBit = TasarimNokta(378f, 186.2f, 5.2f);
            GameObject tramGo = QuadOlustur(katmanArkaPlan.transform, "ArkaTramvay", matTram,
                Vector3.Lerp(tramBas, tramBit, 0.5f), tramRot, new Vector3(tramSize, tramSize, 1f), true);

            // 9. Katman_KontakGolge: Gerçek RGBA yumuşak elips temas gölgeleri (dikdörtgen kenar sıfır!)
            Texture2D texGolge = YumusakGolgeDokusuOlustur("Assets/Glowbite/Art/UI/Menu01/TemasGolge.png");
            Material matBotGolgeSol = UnlitTexMat("MatMenu01_BotGolgeSol", texGolge, true, new Color(1f, 1f, 1f, 0.72f));
            Material matBotGolgeSag = UnlitTexMat("MatMenu01_BotGolgeSag", texGolge, true, new Color(1f, 1f, 1f, 0.72f));
            Material matOturusGolge = UnlitTexMat("MatMenu01_OturusGolge", texGolge, true, new Color(1f, 1f, 1f, 0.42f));
            Material matCekicGolge = UnlitTexMat("MatMenu01_CekicGolge", texGolge, true, new Color(1f, 1f, 1f, 0.68f));

            QuadOlustur(katmanGolgeler.transform, "BotGolgeSol", matBotGolgeSol,
                TasarimNokta(175f, 377f, 2.50f), camRot, new Vector3(72f / DesignU, 20f / DesignU, 1f), true);
            QuadOlustur(katmanGolgeler.transform, "BotGolgeSag", matBotGolgeSag,
                TasarimNokta(226f, 372f, 2.50f), camRot, new Vector3(74f / DesignU, 20f / DesignU, 1f), true);
            QuadOlustur(katmanGolgeler.transform, "OturusGolgesi", matOturusGolge,
                TasarimNokta(196f, 375f, 2.60f), camRot, new Vector3(148f / DesignU, 26f / DesignU, 1f), true);
            QuadOlustur(katmanGolgeler.transform, "CekicGolgesi", matCekicGolge,
                TasarimNokta(122f, 368f, 2.55f), camRot, new Vector3(88f / DesignU, 18f / DesignU, 1f), true);

            // 10. Ses ve EventSystem
            SeraSesKontrolcu ses = SesKur();
            EventSystemKur();

            // 11. UI Katmanı (ScreenSpaceOverlay + gerçek şeffaf Aktarim parçaları + OpenSans SDF)
            AnaMenuV2UiKurucu.Kur(menuCam, ses, fontBold, fontExtra, out Canvas canvas, out GuvenliAlanUyarlayici safeArea, out AnaMenuV2Kontrolcu uiKontrolcu);

            // 12. Atmosfer & Hareket Yöneticisi
            GameObject yonetici = new GameObject("AnaMenuV2AtmosferYoneticisi");
            AnaMenuV2AtmosferKontrolcu atm = yonetici.AddComponent<AnaMenuV2AtmosferKontrolcu>();
            SerializedObject so = new SerializedObject(atm);
            so.FindProperty("katmanArkaPlan").objectReferenceValue = katmanArkaPlan;
            so.FindProperty("katmanGolgeler").objectReferenceValue = katmanGolgeler;
            so.FindProperty("katmanKarakterler").objectReferenceValue = katmanKarakterler;
            so.FindProperty("katmanArayuz").objectReferenceValue = canvas != null ? canvas.gameObject : null;
            so.FindProperty("miraAnimator").objectReferenceValue = anim;
            so.FindProperty("idleKlipAdi").stringValue = "MenuIdle";
            so.FindProperty("menuIdleSuresiSn").floatValue = 3.6f;
            so.FindProperty("miraRenderer").objectReferenceValue = miraR;
            so.FindProperty("pirpirRenderer").objectReferenceValue = pirpirR;
            so.FindProperty("cekicRenderer").objectReferenceValue = cekicR;
            so.FindProperty("yuzOdakTransform").objectReferenceValue = headBone;
            so.FindProperty("hammerBone").objectReferenceValue = hammerBone;
            so.FindProperty("hammerOfsetDunya").vector3Value = camUp * (34f / DesignU) + camRight * (12f / DesignU);
            so.FindProperty("tramvayKok").objectReferenceValue = tramGo.transform;
            so.FindProperty("tramvayRenderer").objectReferenceValue = tramGo.GetComponent<Renderer>();
            so.FindProperty("tramvayBaslangicYerel").vector3Value = tramGo.transform.parent.InverseTransformPoint(tramBas);
            so.FindProperty("tramvayBitisYerel").vector3Value = tramGo.transform.parent.InverseTransformPoint(tramBit);
            so.ApplyModifiedPropertiesWithoutUndo();

            atm.ZamaniOrnekle(9.0f);

            // Kemik ekran konumlarını teşhis için yazdır
            EkranKonumuYaz(menuCam, "Head", headBone);
            EkranKonumuYaz(menuCam, "Hand.L", handLBone);
            EkranKonumuYaz(menuCam, "Pirpir", pirpirBone);
            EkranKonumuYaz(menuCam, "Hammer", hammerBone);

            // Kaydet ve doğrula
            EditorSceneManager.SaveScene(sahne, SahneYolu);
            AssetDatabase.SaveAssets();
            PembeMateryalKontrol();
            Debug.Log("ANAMENU_V2_MENU01_KURULDU");
        }

        private static void VarliklariHazirla(
            out Material matKanvas,
            out Material matIsik,
            out AnimatorController ac,
            out TMP_FontAsset fontBold,
            out TMP_FontAsset fontExtra)
        {
            // Mira_Atlas.png (sRGB, 2048)
            TextureImporter atlasImp = AssetImporter.GetAtPath(MiraAtlasYolu) as TextureImporter;
            if (atlasImp != null)
            {
                atlasImp.textureType = TextureImporterType.Default;
                atlasImp.sRGBTexture = true;
                atlasImp.mipmapEnabled = true;
                atlasImp.filterMode = FilterMode.Bilinear;
                atlasImp.maxTextureSize = 2048;
                atlasImp.SaveAndReimport();
            }
            Texture2D texAtlas = AssetDatabase.LoadAssetAtPath<Texture2D>(MiraAtlasYolu);

            // Sprite importları (GeceSerasi, Logo, Bilet, tüm Ikonlar)
            SpriteImportAyarla(DekorYolu, 2048);
            SpriteImportAyarla(LogoYolu, 2048);
            SpriteImportAyarla(BiletYolu, 2048);
            if (Directory.Exists(IkonKlasor))
            {
                foreach (string f in Directory.GetFiles(IkonKlasor, "*.png"))
                {
                    string yol = f.Replace("\\", "/");
                    if (yol.EndsWith("/Golge.png", StringComparison.OrdinalIgnoreCase))
                        GolgeSpriteImportAyarla(yol, 256);
                    else
                        SpriteImportAyarla(yol, 256);
                }
            }

            // Materyaller: GB_Kanvas (mat guaj), GB_Isik (sınırlı LDR parıltı, Bloom patlaması yok!)
            matKanvas = ToonMat("MatMenu01_GB_Kanvas", texAtlas, Color.white,
                new Color(0.56f, 0.58f, 0.66f, 1f), 0.25f, 0.42f, Hex("#5D9FB0"), 3.2f, 0.10f, null, Color.black, 0.04f);

            matIsik = ToonMat("MatMenu01_GB_Isik", texAtlas, Color.white,
                new Color(0.78f, 0.80f, 0.84f, 1f), 0.15f, 0.45f, Hex("#8CEAD4"), 3.0f, 0.08f, texAtlas, new Color(0.45f, 0.45f, 0.42f, 1f), 0.0f);

            // MiraMenu.fbx (Generic, kendi iskeleti, Root Motion kapalı, MenuIdle 3.60 sn döngü)
            ModelImporter mi = AssetImporter.GetAtPath(MiraFbxYolu) as ModelImporter;
            if (mi != null)
            {
                bool degisti = false;
                if (mi.animationType != ModelImporterAnimationType.Generic) { mi.animationType = ModelImporterAnimationType.Generic; degisti = true; }
                if (mi.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel) { mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; degisti = true; }
                if (!mi.importAnimation) { mi.importAnimation = true; degisti = true; }

                mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "GB_Kanvas"), matKanvas);
                mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "GB_Isik"), matIsik);

                ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
                if (clips != null && clips.Length > 0)
                {
                    for (int i = 0; i < clips.Length; i++)
                    {
                        string sonParca = clips[i].name.Contains("|") ? clips[i].name.Split('|').Last() : clips[i].name;
                        if (sonParca.Equals("MenuIdle", StringComparison.OrdinalIgnoreCase))
                        {
                            clips[i].name = "MenuIdle";
                            clips[i].loopTime = true;
                            clips[i].loopPose = true;
                        }
                    }
                    mi.clipAnimations = clips;
                    degisti = true;
                }

                if (degisti || mi.GetExternalObjectMap().Count < 2)
                {
                    mi.SaveAndReimport();
                }
            }

            // AnimatorController (MenuIdle)
            AnimationClip idleClip = AssetDatabase.LoadAllAssetsAtPath(MiraFbxYolu)
                .OfType<AnimationClip>()
                .FirstOrDefault(c => !c.name.StartsWith("__preview__") &&
                                     (c.name.Equals("MenuIdle", StringComparison.OrdinalIgnoreCase) || c.name.EndsWith("|MenuIdle", StringComparison.OrdinalIgnoreCase)));

            if (File.Exists(AcYolu)) AssetDatabase.DeleteAsset(AcYolu);
            ac = AnimatorController.CreateAnimatorControllerAtPath(AcYolu);
            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            AnimatorState st = sm.AddState("MenuIdle");
            if (idleClip != null)
            {
                st.motion = idleClip;
                Debug.Log($"ANAMENU_V2_KLIP_BULUNDU: {idleClip.name} ({idleClip.length:F2} sn)");
            }
            else
            {
                Debug.LogWarning("ANAMENU_V2_KLIP_UYARI: MiraMenu.fbx içinde MenuIdle klibi bulunamadı!");
            }
            sm.defaultState = st;
            EditorUtility.SetDirty(ac);

            // Türkçe OpenSans SDF Font Assets
            fontBold = TmpFontOlustur(YaziKlasor + "/OpenSans-Bold.ttf", YaziKlasor + "/OpenSans-Bold SDF.asset");
            fontExtra = TmpFontOlustur(YaziKlasor + "/OpenSans-ExtraBold.ttf", YaziKlasor + "/OpenSans-ExtraBold SDF.asset");
        }

        private static TMP_FontAsset TmpFontOlustur(string ttfYol, string assetYol)
        {
            TMP_FontAsset mevcut = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetYol);
            if (mevcut != null && mevcut.atlasTexture != null && mevcut.material != null)
                return mevcut;

            if (File.Exists(assetYol)) AssetDatabase.DeleteAsset(assetYol);

            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(ttfYol);
            if (ttf == null)
            {
                Debug.LogWarning("ANAMENU_V2_FONT_EKSIK: " + ttfYol);
                return null;
            }

            TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(ttf, 64, 6, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            if (fa == null) return null;

            fa.name = Path.GetFileNameWithoutExtension(assetYol);
            AssetDatabase.CreateAsset(fa, assetYol);
            if (fa.atlasTexture != null)
            {
                fa.atlasTexture.name = fa.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
            }
            if (fa.material != null)
            {
                fa.material.name = fa.name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
            }

            const string trKarakterler = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789ÇĞİÖŞÜçğıöşü•·×+-.,:!?()/ ";
            fa.TryAddCharacters(trKarakterler);
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            return fa;
        }

        private static void SpriteImportAyarla(string yol, int maxBoyut)
        {
            TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.sRGBTexture = true;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.filterMode = FilterMode.Bilinear;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = maxBoyut;
            ti.SaveAndReimport();
        }

        private static void GolgeSpriteImportAyarla(string yol, int maxBoyut)
        {
            TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Default;
            ti.alphaSource = TextureImporterAlphaSource.FromGrayScale;
            ti.alphaIsTransparency = true;
            ti.sRGBTexture = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = maxBoyut;
            ti.SaveAndReimport();
        }

        private static void EskiProvaPrefablariniSil()
        {
            string[] eski =
            {
                EskiPrefabKlasor + "/PF_Mira_AnaEkran_Prova.prefab",
                EskiPrefabKlasor + "/PF_Pirpir_Prova.prefab",
                EskiPrefabKlasor + "/PF_KokCekici_Prova.prefab"
            };
            foreach (string yol in eski)
            {
                if (File.Exists(yol))
                {
                    AssetDatabase.DeleteAsset(yol);
                }
            }
        }

        private static VolumeProfile VolumeOlustur()
        {
            if (File.Exists(VolumeYolu)) AssetDatabase.DeleteAsset(VolumeYolu);
            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolumeYolu);

            Tonemapping tm = profile.Add<Tonemapping>(true);
            tm.mode.Override(TonemappingMode.Neutral);
            AssetDatabase.AddObjectToAsset(tm, profile);

            Bloom b = profile.Add<Bloom>(true);
            b.threshold.Override(1.45f);
            b.intensity.Override(0.14f);
            b.scatter.Override(0.45f);
            b.clamp.Override(2.0f);
            AssetDatabase.AddObjectToAsset(b, profile);

            Vignette v = profile.Add<Vignette>(true);
            v.intensity.Override(0.12f);
            v.smoothness.Override(0.50f);
            AssetDatabase.AddObjectToAsset(v, profile);

            ColorAdjustments ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.Override(0.0f);
            ca.contrast.Override(4f);
            ca.saturation.Override(4f);
            AssetDatabase.AddObjectToAsset(ca, profile);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static Material ToonMat(
            string ad,
            Texture2D map,
            Color baseCol,
            Color shadowCol,
            float threshold,
            float smoothness,
            Color rimCol,
            float rimPow,
            float rimStr,
            Texture2D emMap,
            Color emCol,
            float groundDarken)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Glowbite/GouacheToon");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Lit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }

            if (map != null && m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", map);
            m.SetColor("_BaseColor", baseCol);
            if (m.HasProperty("_ShadowColor")) m.SetColor("_ShadowColor", shadowCol);
            if (m.HasProperty("_ShadowThreshold")) m.SetFloat("_ShadowThreshold", threshold);
            if (m.HasProperty("_ShadowSmoothness")) m.SetFloat("_ShadowSmoothness", smoothness);
            if (m.HasProperty("_RimColor")) m.SetColor("_RimColor", rimCol);
            if (m.HasProperty("_RimPower")) m.SetFloat("_RimPower", rimPow);
            if (m.HasProperty("_RimStrength")) m.SetFloat("_RimStrength", rimStr);
            if (emMap != null && m.HasProperty("_EmissionMap")) m.SetTexture("_EmissionMap", emMap);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", emCol);
            if (m.HasProperty("_GroundDarken")) m.SetFloat("_GroundDarken", groundDarken);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Texture2D YumusakGolgeDokusuOlustur(string yol)
        {
            const int w = 128;
            const int h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float ny = (y + 0.5f) / h * 2f - 1f;
                for (int x = 0; x < w; x++)
                {
                    float nx = (x + 0.5f) / w * 2f - 1f;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = 1f - Mathf.SmoothStep(0.15f, 1.0f, d);
                    a = a * a;
                    tex.SetPixel(x, y, new Color(0.02f, 0.04f, 0.07f, a));
                }
            }
            tex.Apply();
            File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Default;
                ti.alphaSource = TextureImporterAlphaSource.FromInput;
                ti.alphaIsTransparency = true;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        }

        private static Material UnlitTexMat(string ad, Texture2D tex, bool transparent, Color? tint = null)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", tint ?? Color.white);
            if (transparent)
            {
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                m.SetInt("_SrcBlendAlpha", (int)BlendMode.One);
                m.SetInt("_DstBlendAlpha", (int)BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.SetFloat("_AlphaClip", 0f);
                m.renderQueue = (int)RenderQueue.Transparent;
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material UnlitColorMat(string ad, Color col)
        {
            return UnlitTexMat(ad, null, false, col);
        }

        private static GameObject QuadOlustur(Transform parent, string ad, Material mat, Vector3 pos, Quaternion rot, Vector3 scale, bool transparent)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = ad;
            q.transform.SetParent(parent, false);
            q.transform.position = pos;
            q.transform.rotation = rot;
            q.transform.localScale = scale;
            MeshRenderer mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            if (transparent) mr.sortingOrder = 0;
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            return q;
        }

        private static Transform KemikBul(Transform kok, string parca)
        {
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.Equals(parca, StringComparison.OrdinalIgnoreCase) || t.name.EndsWith("." + parca, StringComparison.OrdinalIgnoreCase))
                    return t;
            }
            return null;
        }

        private static void EkranKonumuYaz(Camera cam, string etiket, Transform t)
        {
            if (cam == null || t == null) return;
            Vector3 vp = cam.WorldToViewportPoint(t.position);
            Debug.Log($"ANAMENU_V2_KONUM {etiket}: design=({vp.x * 360f:F1}, {(1f - vp.y) * 640f:F1}) world={t.position}");
        }

        private static SeraSesKontrolcu SesKur()
        {
            GameObject go = new GameObject("SesYoneticisi");
            AudioSource s1 = go.AddComponent<AudioSource>(); s1.loop = true; s1.volume = 0.22f;
            AudioSource s2 = go.AddComponent<AudioSource>();
            SeraSesKontrolcu c = go.AddComponent<SeraSesKontrolcu>();
            SerializedObject so = new SerializedObject(c);
            so.FindProperty("ortamKaynak").objectReferenceValue = s1;
            so.FindProperty("efektKaynak").objectReferenceValue = s2;
            so.FindProperty("yagmurOrtam").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Sera_Yagmur_Ortam.wav");
            so.FindProperty("pirincTik").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/UI_Pirinc_Tik.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
        }

        private static void EventSystemKur()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static void PembeMateryalKontrol()
        {
            int hatali = 0;
            Renderer[] rs = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include);
            foreach (Renderer r in rs)
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader")
                        hatali++;
                }
            }
            Debug.Log(hatali == 0 ? "ANAMENU_V2_PEMBE_MATERYAL_SIFIR" : $"ANAMENU_V2_PEMBE_MATERYAL_HATA: {hatali}");
        }

        private static void Klasor(string yol) { if (!Directory.Exists(yol)) Directory.CreateDirectory(yol); }
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }
    }
}
