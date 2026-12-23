using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Glowbite.Simulasyon;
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

namespace Glowbite.Editor
{
    /// <summary>
    /// Milestone 02 — 06 Cam Sera Savaş Sahnesi (CamSera_Savas.unity) kurucusu.
    /// AnaMenu.unity, Menu01/ ve EditorBuildSettings'e dokunmaz.
    /// Gerçek Blender FBX modellerini (Mira, Bit, Lamba, Saksi, Sandik, Zemin4x4),
    /// NaN-güvenli GouacheToon materyallerini, kontrollü Bloom Volume'ünü,
    /// ortografik 55° kamerayı ve yeni V2 Savaş HUD'ını bağlar.
    /// </summary>
    public static class Savas06SahneKurucu
    {
        public const string SavasSahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string ModelKlasor = "Assets/Glowbite/External3D/Local3D/Savas06";
        private const string MatKlasor = "Assets/Glowbite/Materials/Savas06";
        private const string AnimKlasor = "Assets/Glowbite/Animations/Savas06";
        private const string PrefabKlasor = "Assets/Glowbite/Prefabs3D/Savas06";
        private const string VolumeYolu = MatKlasor + "/Glowbite_Savas06_Volume.asset";
        private const string GolgeDokuYolu = "Assets/Glowbite/Art/UI/Menu01/TemasGolge.png";
        private const string FontBoldYolu = "Assets/Glowbite/Art/UI/Menu01/Yazi/OpenSans-Bold SDF.asset";

        [MenuItem("Glowbite/GorselV2/06 Cam Sera Savas Sahnesini Kur")]
        public static void Kur()
        {
            Klasor(MatKlasor);
            Klasor(AnimKlasor);
            Klasor(PrefabKlasor);

            // 1. Doku ve FBX import ayarları + paylaşılan GouacheToon materyalleri
            DokuImportlari(out Texture2D texMira, out Texture2D texBit, out Texture2D texTas, out Texture2D texGolge);

            Material matMiraKanvas = ToonMat("MatSavas06_MiraKanvas", texMira, Color.white,
                new Color(0.50f, 0.52f, 0.62f, 1f), 0.25f, 0.42f, Hex("#5D9FB0"), 3.2f, 0.14f, null, Color.black, 0.05f);
            Material matMiraIsik = ToonMat("MatSavas06_MiraIsik", texMira, Color.white,
                new Color(0.75f, 0.78f, 0.82f, 1f), 0.15f, 0.45f, Hex("#8CEAD4"), 3.0f, 0.10f, texMira, new Color(0.42f, 0.42f, 0.38f, 1f), 0.0f);
            Material matBitPalet = ToonMat("MatSavas06_BitPalet", texBit, Color.white,
                new Color(0.46f, 0.43f, 0.55f, 1f), 0.26f, 0.40f, Hex("#7AA8BC"), 3.2f, 0.12f, null, Color.black, 0.06f);
            Material matIslakTas = ToonMat("MatSavas06_IslakTas", texTas, Color.white,
                new Color(0.42f, 0.48f, 0.56f, 1f), 0.28f, 0.42f, Hex("#487082"), 3.6f, 0.06f, null, Color.black, 0.0f);

            Material matPirincKanal = ToonMat("MatSavas06_PirincKanal", null, Hex("#9C7B47"),
                new Color(0.45f, 0.38f, 0.28f, 1f), 0.28f, 0.38f, Hex("#FCE7BE"), 3.0f, 0.12f, null, Color.black, 0.0f);
            Material matTemasGolge = UnlitSaydamMat("MatSavas06_TemasGolge", texGolge, new Color(0.03f, 0.07f, 0.11f, 0.56f));
            Material matZeminIsikHavuzu = SoftDiscMat("MatSavas06_ZeminIsikHavuzu", new Color(0.99f, 0.74f, 0.28f, 0.26f), 0.02f, 0.50f, 2985);
            Material matZeminIsikMerkez = SoftDiscMat("MatSavas06_ZeminIsikMerkez", new Color(1.00f, 0.86f, 0.46f, 0.36f), 0.00f, 0.46f, 2988);
            Material matMercanUyari = UnlitSaydamMat("MatSavas06_TehlikeMercan", null, new Color(0.95f, 0.50f, 0.37f, 0.92f));
            Material matXpElmas = UnlitMat("MatSavas06_XpElmas", Hex("#67E5C8"));
            Material matIgneIz = UnlitMat("MatSavas06_IgneIz", Hex("#FCE7BE"));

            // 2. FBX Import + Materyal Remap + Klip ayarları
            MiraFbxAyarla(ModelKlasor + "/Mira.fbx", matMiraKanvas, matMiraIsik);
            BitFbxAyarla(ModelKlasor + "/Bit.fbx", matBitPalet);
            StatikFbxAyarla(ModelKlasor + "/Lamba.fbx", "GB_BitPalet", matBitPalet);
            StatikFbxAyarla(ModelKlasor + "/Saksi.fbx", "GB_BitPalet", matBitPalet);
            StatikFbxAyarla(ModelKlasor + "/Sandik.fbx", "GB_BitPalet", matBitPalet);
            StatikFbxAyarla(ModelKlasor + "/Zemin4x4.fbx", "IslakTas", matIslakTas);

            // 3. AnimatorController'lar (Mira 9 klip + Locomotion, Bit 4 klip)
            AnimatorController acMira = MiraAnimatorOlustur(ModelKlasor + "/Mira.fbx", AnimKlasor + "/AC_MiraSavas06.controller");
            AnimatorController acBit = BitAnimatorOlustur(ModelKlasor + "/Bit.fbx", AnimKlasor + "/AC_BitSavas06.controller");

            // 4. Prefablar (PF_Bit_V2, PF_Kosucu_V2, PF_Kabuk_V2, PF_Tokmak_V2, PF_TehlikeOku_V2)
            GameObject pBit = DusmanPrefabOlustur("PF_Bit_V2", ModelKlasor + "/Bit.fbx", acBit, matBitPalet, matTemasGolge, 0.92f);
            GameObject pKosucu = DusmanPrefabOlustur("PF_Kosucu_V2", ModelKlasor + "/Bit.fbx", acBit, matBitPalet, matTemasGolge, 1.08f);
            GameObject pKabuk = DusmanPrefabOlustur("PF_Kabuk_V2", ModelKlasor + "/Bit.fbx", acBit, matBitPalet, matTemasGolge, 1.48f);
            GameObject pTokmak = DusmanPrefabOlustur("PF_Tokmak_V2", ModelKlasor + "/Bit.fbx", acBit, matBitPalet, matTemasGolge, 2.35f);
            GameObject pUyari = TehlikeOkuPrefabOlustur("PF_TehlikeOku_V2", matMercanUyari);

            // 5. Yeni temiz CamSera_Savas.unity sahnesi
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Hex("#355B6E");
            RenderSettings.ambientEquatorColor = Hex("#284654");
            RenderSettings.ambientGroundColor = Hex("#142630");
            RenderSettings.fog = false;

            // Kontrollü Bloom GlobalVolume (sub-asset'li, beyaz leke yok!)
            VolumeProfile volProf = VolumeOlustur();
            GameObject volGo = new GameObject("GlobalVolume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.sharedProfile = volProf;

            // Işıklar: 1 sıcak ana directional + 1 serin dolgu directional (Point Light = 0!)
            GameObject anaIsikGo = new GameObject("SeraAnaIsik");
            Light anaIsik = anaIsikGo.AddComponent<Light>();
            anaIsik.type = LightType.Directional;
            anaIsik.color = Hex("#FFE4BC");
            anaIsik.intensity = 1.05f;
            anaIsik.shadows = LightShadows.Soft;
            anaIsik.shadowStrength = 0.25f;
            anaIsikGo.transform.rotation = Quaternion.Euler(46f, -32f, 0f);

            GameObject dolguIsikGo = new GameObject("SeraDolguIsik");
            Light dolguIsik = dolguIsikGo.AddComponent<Light>();
            dolguIsik.type = LightType.Directional;
            dolguIsik.color = Hex("#6FA8BF");
            dolguIsik.intensity = 0.42f;
            dolguIsik.shadows = LightShadows.None;
            dolguIsikGo.transform.rotation = Quaternion.Euler(26f, 145f, 0f);

            // 6. Modüler 3B Cam Sera Zemini (Zemin4x4.fbx, 4x4 aralık, 9x13 genişletilmiş ızgara)
            GameObject katmanZemin = new GameObject("Katman_Zemin");
            GameObject zeminPref = AssetDatabase.LoadAssetAtPath<GameObject>(ModelKlasor + "/Zemin4x4.fbx");
            bool zeminBoundsHazir = false;
            Bounds zeminBounds = new Bounds(Vector3.zero, new Vector3(36f, 0.2f, 52f));
            if (zeminPref != null)
            {
                for (int gz = -6; gz <= 6; gz++)
                {
                    for (int gx = -4; gx <= 4; gx++)
                    {
                        GameObject t = PrefabUtility.InstantiatePrefab(zeminPref, katmanZemin.transform) as GameObject;
                        t.name = $"Tas_{gx}_{gz}";
                        t.transform.position = new Vector3(gx * 4f, 0f, gz * 4f);
                        bool cevir = ((gx * 7 + gz * 13) & 1) != 0;
                        t.transform.rotation = Quaternion.Euler(0f, cevir ? 180f : 0f, 0f) * t.transform.rotation;
                        t.transform.localScale = Vector3.one;
                        foreach (Renderer r in t.GetComponentsInChildren<Renderer>(true))
                        {
                            r.sharedMaterial = matIslakTas;
                            r.shadowCastingMode = ShadowCastingMode.Off;
                            r.receiveShadows = true;
                            if (!zeminBoundsHazir)
                            {
                                zeminBounds = r.bounds;
                                zeminBoundsHazir = true;
                            }
                            else
                            {
                                zeminBounds.Encapsulate(r.bounds);
                            }
                        }
                    }
                }
            }

            // Savaş sınırı: yapay düz sarı dikdörtgen kaldırıldı; saksı/lamba/sandık dekorları doğal sınır oluşturur.

            // 7. Dekor grupları ve ışık havuzları (Savas06DekorKurucu)
            List<DekorEngelVerisi> dekorEngelleri = Savas06DekorKurucu.DekorKur();

            // 8. Gerçek 3B Mira + Pırpır + Kök Çekici (Mira.fbx, 24 kemik, 9 animasyon)
            GameObject miraKok = new GameObject("MiraKok");
            miraKok.transform.position = new Vector3(0f, 0f, -2.2f);
            Mira3DKontrolcu miraCtrl = miraKok.AddComponent<Mira3DKontrolcu>();
            Pirpir3DKontrolcu pirpirCtrl = miraKok.AddComponent<Pirpir3DKontrolcu>();

            GameObject miraGolge = YumusakGolgeQuad(miraKok.transform, "MiraTemasGolge", matTemasGolge, new Vector3(1.15f, 0.90f, 1f));

            GameObject miraPref = AssetDatabase.LoadAssetAtPath<GameObject>(ModelKlasor + "/Mira.fbx");
            GameObject miraModel = PrefabUtility.InstantiatePrefab(miraPref, miraKok.transform) as GameObject;
            miraModel.name = "Mira_Model";
            miraModel.transform.localPosition = Vector3.zero;
            miraModel.transform.localRotation = Quaternion.identity;
            miraModel.transform.localScale = Vector3.one * 1.05f;

            Animator miraAnim = miraModel.GetComponent<Animator>();
            if (miraAnim == null) miraAnim = miraModel.AddComponent<Animator>();
            miraAnim.runtimeAnimatorController = acMira;
            miraAnim.applyRootMotion = false;
            miraAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            foreach (Renderer r in miraModel.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    string mn = mats[i] != null ? mats[i].name : "";
                    if (mn.Contains("Isik") || (mats.Length == 2 && i == 1))
                        mats[i] = matMiraIsik;
                    else
                        mats[i] = matMiraKanvas;
                }
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = false;
            }

            // Blender -Y ileri → Unity +Z ileri kontrolü
            miraAnim.SetFloat("Speed", 0f);
            miraAnim.Play("Locomotion", 0, 0f);
            miraAnim.Update(0f);
            Transform hammerBone = KemikBul(miraModel.transform, "Hammer");
            Transform pirpirBone = KemikBul(miraModel.transform, "Pirpir");
            Transform spineBone = KemikBul(miraModel.transform, "Spine");
            Transform headBone = KemikBul(miraModel.transform, "Head");
            GameObject kokCekiciMesh = NesneBul(miraModel.transform, "KokCekici");

            // Mira.fbx'te Pırpır sağda, Çekiç solda duruyor (karakterin baktığı yönde sağ x yukarı = ileri!)
            if (pirpirBone != null && hammerBone != null)
            {
                Vector3 sag = pirpirBone.position - hammerBone.position;
                sag.y = 0f;
                if (sag.sqrMagnitude > 0.001f)
                {
                    Vector3 ileri = Vector3.Cross(Vector3.up, sag.normalized); // Blender sağ-sol -> Unity +Z ileri
                    float aci = Vector3.SignedAngle(ileri, Vector3.forward, Vector3.up);
                    // Kamera üstten 55° baktığında sırtının/kafasının değil yüzünün +Z'ye dönük olduğunu doğrula
                    miraModel.transform.localRotation = Quaternion.Euler(0f, aci, 0f);
                    miraAnim.Update(0f);
                    Debug.Log($"SAVAS06_MIRA_HIZA: ileri={ileri}, yRot={aci:F1}");
                }
            }

            SerializedObject mSo = new SerializedObject(miraCtrl);
            mSo.FindProperty("animator").objectReferenceValue = miraAnim;
            mSo.FindProperty("modelKoku").objectReferenceValue = miraModel.transform;
            mSo.FindProperty("hammerBone").objectReferenceValue = hammerBone;
            mSo.FindProperty("pirpirBone").objectReferenceValue = pirpirBone;
            mSo.FindProperty("kokCekiciObjesi").objectReferenceValue = kokCekiciMesh;
            mSo.FindProperty("fenerIsikNoktasi").objectReferenceValue = spineBone;
            mSo.FindProperty("temasGolgesi").objectReferenceValue = miraGolge.transform;
            mSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject pSo = new SerializedObject(pirpirCtrl);
            pSo.FindProperty("pirpirBone").objectReferenceValue = pirpirBone;
            pSo.FindProperty("takipHedefi").objectReferenceValue = miraKok.transform;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            // 9. Kamera (Ortografik 55° eğim, yatay genişlik 12.0 birim — 9:16 ve 9:20 sabit!)
            GameObject camGo = new GameObject("SavasKamera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#0B1F2C");
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 80f;
            UniversalAdditionalCameraData uac = camGo.AddComponent<UniversalAdditionalCameraData>();
            uac.renderPostProcessing = true;
            uac.renderShadows = true;
            uac.renderType = CameraRenderType.Base;
            camGo.AddComponent<AudioListener>();
            AksiyonKamerasi3D akam = camGo.AddComponent<AksiyonKamerasi3D>();
            SerializedObject kSo = new SerializedObject(akam);
            kSo.FindProperty("takipHedefi").objectReferenceValue = miraKok.transform;
            kSo.FindProperty("ortografikKullan").boolValue = true;
            kSo.FindProperty("mesafe").floatValue = 22f;
            kSo.FindProperty("sinirKisitla").boolValue = true;
            kSo.FindProperty("zeminMinXZ").vector2Value = new Vector2(zeminBounds.min.x, zeminBounds.min.z);
            kSo.FindProperty("zeminMaxXZ").vector2Value = new Vector2(zeminBounds.max.x, zeminBounds.max.z);
            kSo.FindProperty("kenarGuvenlikPayi").floatValue = 0.65f;
            kSo.ApplyModifiedPropertiesWithoutUndo();
            Savas06DekorKurucu.KameraAyarla(akam);

            // 10. VFX Yöneticisi (Katman_Efektler — düz sarı PetIz kaldırıldı)
            GameObject katmanEfekt = new GameObject("Katman_Efektler");
            SavasVfxYoneticisi vfx = katmanEfekt.AddComponent<SavasVfxYoneticisi>();
            LineRenderer igneLr = new GameObject("IgneIz", typeof(LineRenderer)).GetComponent<LineRenderer>();
            igneLr.transform.SetParent(katmanEfekt.transform, false);
            igneLr.positionCount = 2; igneLr.sharedMaterial = matIgneIz; igneLr.enabled = false;
            TMP_FontAsset fontBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldYolu);

            SerializedObject vSo = new SerializedObject(vfx);
            vSo.FindProperty("efektKatmani").objectReferenceValue = katmanEfekt;
            vSo.FindProperty("igneIzi").objectReferenceValue = igneLr;
            vSo.FindProperty("petIzi").objectReferenceValue = null;
            vSo.FindProperty("xpKristalMat").objectReferenceValue = matXpElmas;
            vSo.FindProperty("hasarFont").objectReferenceValue = fontBold;
            vSo.ApplyModifiedPropertiesWithoutUndo();

            // 11. Ses + EventSystem
            SeraSesKontrolcu ses = SesKur();
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            // 12. Oyun Yöneticisi + Yeni V2 Savaş HUD
            GameObject mgr = new GameObject("Savas3DYoneticisi");
            TekParmakGirisKontrolcu giris = mgr.AddComponent<TekParmakGirisKontrolcu>();
            Savas3DOyunKontrolcu ctrl = mgr.AddComponent<Savas3DOyunKontrolcu>();

            Savas06UiKurucu.Kur(cam, ctrl, giris, out Canvas canvas, out GuvenliAlanUyarlayici safeArea, out RectTransform pauseRect, out RectTransform stickRect);

            SerializedObject cSo = new SerializedObject(ctrl);
            cSo.FindProperty("girisKontrolcu").objectReferenceValue = giris;
            cSo.FindProperty("mira3D").objectReferenceValue = miraCtrl;
            cSo.FindProperty("pirpir3D").objectReferenceValue = pirpirCtrl;
            cSo.FindProperty("kamera").objectReferenceValue = akam;
            cSo.FindProperty("vfx").objectReferenceValue = vfx;
            cSo.FindProperty("ses").objectReferenceValue = ses;
            cSo.FindProperty("bitPrefab").objectReferenceValue = pBit;
            cSo.FindProperty("kosucuPrefab").objectReferenceValue = pKosucu;
            cSo.FindProperty("kabukPrefab").objectReferenceValue = pKabuk;
            cSo.FindProperty("tokmakPrefab").objectReferenceValue = pTokmak;
            cSo.FindProperty("uyariHalkaPrefab").objectReferenceValue = pUyari;
            cSo.FindProperty("safeAreaUyarlayici").objectReferenceValue = safeArea;
            cSo.FindProperty("pauseHedefRect").objectReferenceValue = pauseRect;
            cSo.FindProperty("stickHedefRect").objectReferenceValue = stickRect;
            cSo.FindProperty("sahne06KokCekiciModu").boolValue = true;
            cSo.FindProperty("ikizDarbeBaslangicAcik").boolValue = false;
            cSo.FindProperty("arenaYariGenislik").floatValue = 5.2f;
            cSo.FindProperty("arenaYariDerinlik").floatValue = 7.6f;
            SerializedProperty engProp = cSo.FindProperty("dekorEngelleri");
            if (engProp != null)
            {
                engProp.arraySize = dekorEngelleri.Count;
                for (int i = 0; i < dekorEngelleri.Count; i++)
                {
                    SerializedProperty el = engProp.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("merkez").vector2Value = dekorEngelleri[i].merkez;
                    el.FindPropertyRelative("yariBoyut").vector2Value = dekorEngelleri[i].yariBoyut;
                    el.FindPropertyRelative("kutuMu").boolValue = dekorEngelleri[i].kutuMu;
                }
            }
            cSo.ApplyModifiedPropertiesWithoutUndo();
            JeneratorBagla(ctrl);
            Savas06DekorKurucu.YuvalariBagla(ctrl);
            Debug.Log($"SAVAS06_DEKOR_ENGEL_SAYISI: {dekorEngelleri.Count}");

            // 13. Kaydet ve pembe/Built-in shader kontrolü
            EditorSceneManager.SaveScene(sahne, SavasSahneYolu);
            AssetDatabase.SaveAssets();
            PembeMateryalKontrol();
            Debug.Log("SAVAS06_SAHNE_KURULDU");
        }

        [MenuItem("Glowbite/GorselV2/10 Jeneratoru Sahneye Bagla")]
        public static void AcikSahneyeJeneratorBagla()
        {
            Savas3DOyunKontrolcu ctrl = UnityEngine.Object.FindFirstObjectByType<Savas3DOyunKontrolcu>();
            if (ctrl == null)
            {
                Debug.LogError("JENERATOR_BAGLA: acik sahnede Savas3DOyunKontrolcu yok.");
                return;
            }
            JeneratorBagla(ctrl);
            EditorSceneManager.MarkSceneDirty(ctrl.gameObject.scene);
            EditorSceneManager.SaveScene(ctrl.gameObject.scene);
        }

        private static void JeneratorBagla(Savas3DOyunKontrolcu ctrl)
        {
            BolgeJeneratorGorunumu g = ctrl.GetComponent<BolgeJeneratorGorunumu>();
            if (g == null) g = ctrl.gameObject.AddComponent<BolgeJeneratorGorunumu>();
            const string mat = "Assets/Glowbite/Materials/V2/";
            SerializedObject gSo = new SerializedObject(g);
            gSo.FindProperty("pirincMat").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(mat + "MatV2_Pirinc.mat");
            gSo.FindProperty("camMat").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(mat + "MatV2_YagmurluCam.mat");
            gSo.FindProperty("isikMat").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(mat + "MatV2_FenerGlow.mat");
            gSo.FindProperty("font").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldYolu);
            gSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject cSo = new SerializedObject(ctrl);
            cSo.FindProperty("jenerator").objectReferenceValue = g;
            cSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void DokuImportlari(out Texture2D texMira, out Texture2D texBit, out Texture2D texTas, out Texture2D texGolge)
        {
            DokuAyarla(ModelKlasor + "/Mira_Atlas.png", 2048, false);
            DokuAyarla(ModelKlasor + "/BitPalet.png", 512, false);
            DokuAyarla(ModelKlasor + "/IslakTas.png", 2048, false);

            texMira = AssetDatabase.LoadAssetAtPath<Texture2D>(ModelKlasor + "/Mira_Atlas.png");
            texBit = AssetDatabase.LoadAssetAtPath<Texture2D>(ModelKlasor + "/BitPalet.png");
            texTas = AssetDatabase.LoadAssetAtPath<Texture2D>(ModelKlasor + "/IslakTas.png");
            texGolge = AssetDatabase.LoadAssetAtPath<Texture2D>(GolgeDokuYolu);
        }

        private static void DokuAyarla(string yol, int maxBoyut, bool alfaGri)
        {
            TextureImporter ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = true;
            ti.mipmapEnabled = !alfaGri;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = maxBoyut;
            if (alfaGri)
            {
                ti.alphaSource = TextureImporterAlphaSource.FromGrayScale;
                ti.alphaIsTransparency = true;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
            }
            ti.SaveAndReimport();
        }

        private static void MiraFbxAyarla(string yol, Material matKanvas, Material matIsik)
        {
            ModelImporter mi = AssetImporter.GetAtPath(yol) as ModelImporter;
            if (mi == null) return;
            mi.animationType = ModelImporterAnimationType.Generic;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true;
            mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "GB_Kanvas"), matKanvas);
            mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "GB_Isik"), matIsik);

            ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
            if (clips != null && clips.Length > 0)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    string kisa = clips[i].name.Contains("|") ? clips[i].name.Split('|').Last() : clips[i].name;
                    clips[i].name = kisa;
                    bool loop = kisa == "Idle" || kisa == "Walk" || kisa == "Run";
                    clips[i].loopTime = loop;
                    clips[i].loopPose = loop;
                }
                mi.clipAnimations = clips;
            }
            mi.SaveAndReimport();
        }

        private static void BitFbxAyarla(string yol, Material matBit)
        {
            ModelImporter mi = AssetImporter.GetAtPath(yol) as ModelImporter;
            if (mi == null) return;
            mi.animationType = ModelImporterAnimationType.Generic;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true;
            mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "GB_BitPalet"), matBit);

            ModelImporterClipAnimation[] clips = mi.defaultClipAnimations;
            if (clips != null && clips.Length > 0)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    string kisa = clips[i].name.Contains("|") ? clips[i].name.Split('|').Last() : clips[i].name;
                    clips[i].name = kisa;
                    bool loop = kisa == "Idle" || kisa == "Walk";
                    clips[i].loopTime = loop;
                    clips[i].loopPose = loop;
                }
                mi.clipAnimations = clips;
            }
            mi.SaveAndReimport();
        }

        private static void StatikFbxAyarla(string yol, string kaynakMatAd, Material hedefMat)
        {
            ModelImporter mi = AssetImporter.GetAtPath(yol) as ModelImporter;
            if (mi == null) return;
            mi.animationType = ModelImporterAnimationType.None;
            mi.importAnimation = false;
            mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kaynakMatAd), hedefMat);
            mi.SaveAndReimport();
        }

        private static AnimatorController MiraAnimatorOlustur(string fbxYol, string acYol)
        {
            if (File.Exists(acYol)) AssetDatabase.DeleteAsset(acYol);
            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(acYol);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);

            var klipler = AssetDatabase.LoadAllAssetsAtPath(fbxYol)
                .OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__"))
                .ToDictionary(c => c.name.Contains("|") ? c.name.Split('|').Last() : c.name, c => c);

            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            AnimatorState loco = sm.AddState("Locomotion");
            BlendTree bt = new BlendTree { name = "LocomotionTree", blendParameter = "Speed", blendType = BlendTreeType.Simple1D };
            AssetDatabase.AddObjectToAsset(bt, ac);
            if (klipler.TryGetValue("Idle", out AnimationClip cIdle)) bt.AddChild(cIdle, 0f);
            if (klipler.TryGetValue("Walk", out AnimationClip cWalk)) bt.AddChild(cWalk, 0.45f);
            if (klipler.TryGetValue("Run", out AnimationClip cRun)) bt.AddChild(cRun, 1.0f);
            loco.motion = bt;
            sm.defaultState = loco;

            string[] tekli = { "Hammer", "TwinStrike", "Shoot", "Hit", "Victory", "Down" };
            foreach (string ad in tekli)
            {
                if (!klipler.TryGetValue(ad, out AnimationClip c)) continue;
                AnimatorState st = sm.AddState(ad);
                st.motion = c;
                if (ad != "Down")
                {
                    AnimatorStateTransition t = st.AddTransition(loco);
                    t.hasExitTime = true;
                    t.exitTime = 0.96f;
                    t.duration = 0.08f;
                }
            }

            Debug.Log($"SAVAS06_MIRA_KLIPLER: {string.Join(", ", klipler.Keys)}");
            EditorUtility.SetDirty(ac);
            return ac;
        }

        private static AnimatorController BitAnimatorOlustur(string fbxYol, string acYol)
        {
            if (File.Exists(acYol)) AssetDatabase.DeleteAsset(acYol);
            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(acYol);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter("WalkSpeed", AnimatorControllerParameterType.Float);
            ac.AddParameter("CycleOffset", AnimatorControllerParameterType.Float);

            var klipler = AssetDatabase.LoadAllAssetsAtPath(fbxYol)
                .OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__"))
                .ToDictionary(c => c.name.Contains("|") ? c.name.Split('|').Last() : c.name, c => c);

            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            AnimatorState sWalk = sm.AddState("Walk");
            if (klipler.TryGetValue("Walk", out AnimationClip cWalk)) sWalk.motion = cWalk;
            sWalk.speedParameterActive = true;
            sWalk.speedParameter = "WalkSpeed";
            sWalk.cycleOffsetParameterActive = true;
            sWalk.cycleOffsetParameter = "CycleOffset";
            sm.defaultState = sWalk;

            AnimatorState sIdle = sm.AddState("Idle");
            if (klipler.TryGetValue("Idle", out AnimationClip cIdle)) sIdle.motion = cIdle;

            if (klipler.TryGetValue("Warn", out AnimationClip cWarn))
            {
                AnimatorState sWarn = sm.AddState("Warn");
                sWarn.motion = cWarn;
                var tw = sWarn.AddTransition(sWalk);
                tw.hasExitTime = true;
                tw.exitTime = 0.95f;
                tw.duration = 0.08f;
            }
            if (klipler.TryGetValue("Hit", out AnimationClip cHit))
            {
                AnimatorState sHit = sm.AddState("Hit");
                sHit.motion = cHit;
                var th = sHit.AddTransition(sWalk);
                th.hasExitTime = true;
                th.exitTime = 0.92f;
                th.duration = 0.06f;
            }

            Debug.Log($"SAVAS06_BIT_KLIPLER: {string.Join(", ", klipler.Keys)}");
            EditorUtility.SetDirty(ac);
            return ac;
        }

        private static GameObject DusmanPrefabOlustur(string ad, string fbxYol, RuntimeAnimatorController ac, Material matBit, Material matGolge, float olcek)
        {
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxYol);
            GameObject kok = new GameObject(ad);
            kok.transform.localScale = Vector3.one * olcek;

            GameObject golge = YumusakGolgeQuad(kok.transform, "TemasGolge", matGolge, new Vector3(1.15f, 1.05f, 1f));

            GameObject model = UnityEngine.Object.Instantiate(fbx, kok.transform);
            model.name = "Bit_Model";
            model.transform.localPosition = Vector3.zero;
            model.transform.localScale = Vector3.one;

            Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in rs)
            {
                r.sharedMaterial = matBit;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = false;
            }

            Animator anim = model.GetComponent<Animator>();
            if (anim == null) anim = model.AddComponent<Animator>();
            anim.runtimeAnimatorController = ac;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Yüz (Face kemiği) +Z yönüne baksın
            Transform bodyBone = KemikBul(model.transform, "Body");
            Transform faceBone = KemikBul(model.transform, "Face");
            if (bodyBone != null && faceBone != null)
            {
                Vector3 fwd = faceBone.position - bodyBone.position;
                fwd.y = 0f;
                if (fwd.sqrMagnitude > 0.0001f)
                {
                    float aci = Vector3.SignedAngle(fwd.normalized, Vector3.forward, Vector3.up);
                    model.transform.localRotation = Quaternion.Euler(0f, aci, 0f);
                }
            }

            Dusman3DKontrolcu ctrl = kok.AddComponent<Dusman3DKontrolcu>();
            ctrl.animator = anim;
            ctrl.rendererlar = rs;
            ctrl.temelOlcek = Vector3.one * olcek;
            ctrl.temasGolgesi = golge.transform;

            string yol = PrefabKlasor + "/" + ad + ".prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(kok, yol);
            UnityEngine.Object.DestroyImmediate(kok);
            return prefab;
        }

        private static GameObject TehlikeOkuPrefabOlustur(string ad, Material matMercan)
        {
            GameObject kok = new GameObject(ad);
            for (int i = 0; i < 4; i++)
            {
                GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Quad);
                seg.name = $"Kesik_{i}";
                seg.transform.SetParent(kok.transform, false);
                seg.transform.localPosition = new Vector3(0f, 0.04f, 0.35f + i * 0.48f);
                seg.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                seg.transform.localScale = new Vector3(0.14f, 0.28f, 1f);
                MeshRenderer mr = seg.GetComponent<MeshRenderer>();
                mr.sharedMaterial = matMercan;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(seg.GetComponent<Collider>());
            }
            // Ok ucu (45° döndürülmüş iki kanat)
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject u = GameObject.CreatePrimitive(PrimitiveType.Quad);
                u.name = s < 0 ? "OkSol" : "OkSag";
                u.transform.SetParent(kok.transform, false);
                u.transform.localPosition = new Vector3(s * 0.14f, 0.045f, 2.08f);
                u.transform.localRotation = Quaternion.Euler(90f, s * 42f, 0f);
                u.transform.localScale = new Vector3(0.13f, 0.42f, 1f);
                MeshRenderer mr = u.GetComponent<MeshRenderer>();
                mr.sharedMaterial = matMercan;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(u.GetComponent<Collider>());
            }

            string yol = PrefabKlasor + "/" + ad + ".prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(kok, yol);
            UnityEngine.Object.DestroyImmediate(kok);
            return prefab;
        }

        private static GameObject YumusakGolgeQuad(Transform parent, string ad, Material mat, Vector3 scale)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = ad;
            q.transform.SetParent(parent, false);
            q.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            q.transform.localScale = scale;
            MeshRenderer mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            return q;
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

        private static Material ToonMat(string ad, Texture2D map, Color baseCol, Color shadowCol, float threshold, float smoothness,
            Color rimCol, float rimPow, float rimStr, Texture2D emMap, Color emCol, float groundDarken)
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

        private static Material UnlitMat(string ad, Color col)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            m.SetColor("_BaseColor", col);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material UnlitSaydamMat(string ad, Texture2D tex, Color col)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Unlit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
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
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material SoftDiscMat(string ad, Color col, float inner, float outer, int renderQueue)
        {
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Glowbite/SoftDisc");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Unlit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }
            m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Inner")) m.SetFloat("_Inner", inner);
            if (m.HasProperty("_Outer")) m.SetFloat("_Outer", outer);
            m.renderQueue = renderQueue;
            EditorUtility.SetDirty(m);
            return m;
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
            so.FindProperty("igneAtis").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Igne_Tufek_Atis.wav");
            so.FindProperty("isabetKirilma").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/Bit_Isabet_Kirilma.wav");
            so.FindProperty("pirincTik").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Glowbite/Art/Audio/UI_Pirinc_Tik.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
            return c;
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

        private static GameObject NesneBul(Transform kok, string parca)
        {
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.Contains(parca)) return t.gameObject;
            }
            return null;
        }

        private static void PembeMateryalKontrol()
        {
            int hatali = 0;
            foreach (Renderer r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader" || m.shader.name == "Standard")
                        hatali++;
                }
            }
            Debug.Log(hatali == 0 ? "SAVAS06_PEMBE_MATERYAL_SIFIR" : $"SAVAS06_PEMBE_MATERYAL_HATA: {hatali}");
        }

        private static void Klasor(string yol) { if (!Directory.Exists(yol)) Directory.CreateDirectory(yol); }
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }
    }
}
