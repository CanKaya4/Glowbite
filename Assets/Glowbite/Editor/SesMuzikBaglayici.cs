using System.Collections.Generic;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glowbite.EditorAraclari
{
    /// <summary>
    /// Assets/Glowbite/Ses/Muzik/ (Muzik_Kesif/, Muzik_Aksiyon/) ve Assets/Glowbite/Ses/Sfx/ altındaki
    /// gerçek CC0 kliplerini OrmanGecidi_Savas sahnesindeki SeraSesKontrolcu yuvalarına bağlar.
    /// CamSera_Savas.unity sahnesine dokunmaz.
    /// </summary>
    public static class SesMuzikBaglayici
    {
        private const string MuzikKlasoru = "Assets/Glowbite/Ses/Muzik";
        private const string KesifAltKlasoru = "Assets/Glowbite/Ses/Muzik/Muzik_Kesif";
        private const string AksiyonAltKlasoru = "Assets/Glowbite/Ses/Muzik/Muzik_Aksiyon";
        private const string Impact = "Assets/Glowbite/Ses/Sfx/Impact/Audio/";
        private const string Interface = "Assets/Glowbite/Ses/Sfx/Interface/Audio/";
        private const string Rpg = "Assets/Glowbite/Ses/Sfx/Rpg/Audio/";
        private const float MinMuzikSuresi = 8f;

        [MenuItem("Glowbite/Ses/Muzik Kliplerini Bagla")]
        public static void Bagla()
        {
            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            if (ses == null)
            {
                Debug.LogWarning("MUZIK: Aktif sahnede SeraSesKontrolcu bulunamadı.");
                return;
            }

            var so = new SerializedObject(ses);
            MuzikBaglaInternal(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(ses.gameObject.scene);
        }

        [MenuItem("Glowbite/Ses/Orman Gercek SFX ve Muzik Bagla")]
        public static void OrmanSfxVeMuzikBagla()
        {
            Scene sahne = SceneManager.GetActiveScene();
            if (!sahne.path.EndsWith("OrmanGecidi_Savas.unity"))
            {
                Debug.LogError($"SFX_BAGLA_HATA: Aktif sahne OrmanGecidi_Savas.unity olmalı (şu an: {sahne.path}).");
                return;
            }

            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            if (ses == null)
            {
                Debug.LogError("SFX_BAGLA_HATA: Sahnede SeraSesKontrolcu bulunamadı.");
                return;
            }

            var so = new SerializedObject(ses);
            int eksik = 0;

            // Böcek vuruş, ölüm ve zırh
            eksik += Grup(so, "hafifIsabet", 0.52f, 1.00f, 0.08f, 0.05f, 0f, 4200f,
                Impact + "impactSoft_medium_000.ogg",
                Impact + "impactSoft_medium_001.ogg",
                Impact + "impactSoft_medium_002.ogg",
                Impact + "impactGeneric_light_001.ogg",
                Impact + "impactGeneric_light_003.ogg");

            eksik += Grup(so, "bocekOlum", 0.48f, 1.16f, 0.08f, 0.05f, 0f, 4800f,
                Impact + "footstep_snow_000.ogg",
                Impact + "footstep_snow_001.ogg",
                Impact + "footstep_snow_003.ogg",
                Impact + "impactWood_light_001.ogg",
                Impact + "impactWood_light_003.ogg");

            eksik += Grup(so, "kabukCatirti", 0.30f, 1.22f, 0.08f, 0.08f, 0.012f, 5000f,
                Impact + "footstep_snow_000.ogg",
                Impact + "footstep_snow_002.ogg",
                Impact + "footstep_snow_004.ogg");

            eksik += Grup(so, "zirhVurus", 0.68f, 0.92f, 0.08f, 0.06f, 0f, 3800f,
                Impact + "impactMetal_heavy_000.ogg",
                Impact + "impactMetal_heavy_002.ogg",
                Impact + "impactMetal_heavy_004.ogg",
                Impact + "impactMining_000.ogg",
                Impact + "impactMining_002.ogg");

            // 4 Silah imzası
            eksik += Grup(so, "igneAtisYeni", 0.46f, 1.12f, 0.06f, 0.06f, 0f, 2600f,
                Impact + "impactSoft_medium_001.ogg",
                Impact + "impactSoft_medium_003.ogg",
                Impact + "impactSoft_medium_004.ogg");

            // Tok gövdenin üstünde kısık cam tınısı: büyü hissi buradan gelir, tiz süzgeçte kalır.
            eksik += Grup(so, "kristalTini", 0.13f, 1.18f, 0.08f, 0.09f, 0.012f, 4200f,
                Impact + "impactGlass_light_000.ogg",
                Impact + "impactGlass_light_002.ogg",
                Impact + "impactGlass_light_004.ogg");

            eksik += Grup(so, "tufekIsabetGercek", 0.40f, 1.06f, 0.07f, 0.05f, 0f, 3200f,
                Impact + "impactGeneric_light_000.ogg",
                Impact + "impactGeneric_light_002.ogg",
                Impact + "impactSoft_medium_002.ogg");

            eksik += Grup(so, "tohumAtis", 0.50f, 0.90f, 0.06f, 0.06f, 0f, 2200f,
                Impact + "impactSoft_heavy_001.ogg",
                Impact + "impactSoft_heavy_003.ogg",
                Impact + "impactSoft_medium_000.ogg");

            eksik += Grup(so, "yayAtis", 0.44f, 1.00f, 0.06f, 0.06f, 0f, 2600f,
                Impact + "impactSoft_medium_001.ogg",
                Impact + "impactWood_light_002.ogg");

            eksik += Grup(so, "tohumIsabet", 0.40f, 0.96f, 0.07f, 0.06f, 0f, 3000f,
                Impact + "impactSoft_medium_003.ogg",
                Impact + "impactGeneric_light_004.ogg");

            eksik += Grup(so, "savurma", 0.58f, 0.82f, 0.06f, 0.10f, 0.03f, 2600f,
                Rpg + "cloth1.ogg",
                Rpg + "cloth2.ogg",
                Rpg + "cloth3.ogg",
                Rpg + "cloth4.ogg");

            eksik += Grup(so, "cekicIsabet", 0.72f, 0.90f, 0.06f, 0.08f, 0f, 3200f,
                Impact + "impactPunch_heavy_000.ogg",
                Impact + "impactPunch_heavy_002.ogg",
                Impact + "impactWood_heavy_001.ogg",
                Impact + "impactWood_heavy_003.ogg");

            eksik += Grup(so, "yumruk", 0.54f, 1.06f, 0.07f, 0.06f, 0f, 3200f,
                Impact + "impactPunch_medium_000.ogg",
                Impact + "impactPunch_medium_001.ogg",
                Impact + "impactPunch_medium_003.ogg");

            eksik += Grup(so, "eldivenSavurma", 0.34f, 1.18f, 0.08f, 0.09f, 0f, 2800f,
                Rpg + "cloth1.ogg",
                Rpg + "cloth4.ogg");

            eksik += Grup(so, "eldivenAgirGercek", 0.74f, 0.94f, 0.06f, 0.08f, 0f, 3000f,
                Impact + "impactPunch_heavy_001.ogg",
                Impact + "impactPunch_heavy_003.ogg",
                Impact + "impactPunch_heavy_004.ogg");

            // Skiller & patlamalar
            eksik += Grup(so, "sarsinti", 0.62f, 0.80f, 0.05f, 0.25f, 0.02f, 2800f,
                Impact + "impactMining_001.ogg",
                Impact + "impactMining_003.ogg");

            eksik += Grup(so, "kapan", 0.60f, 0.76f, 0.05f, 0.24f, 0f, 3600f,
                Impact + "impactWood_heavy_000.ogg",
                Impact + "impactWood_heavy_002.ogg");

            eksik += Grup(so, "hucum", 0.64f, 0.92f, 0.05f, 0.18f, 0f, 4200f,
                Rpg + "clothBelt.ogg",
                Rpg + "clothBelt2.ogg");

            eksik += Grup(so, "patlama", 0.80f, 0.70f, 0.05f, 0.14f, 0f, 2600f,
                Impact + "impactPunch_heavy_000.ogg",
                Impact + "impactSoft_heavy_002.ogg",
                Impact + "impactPlank_medium_004.ogg");

            eksik += Grup(so, "kasaCatirti", 0.36f, 0.94f, 0.06f, 0.14f, 0.015f, 4000f,
                Impact + "impactPlank_medium_000.ogg",
                Impact + "impactPlank_medium_002.ogg");

            // XP, Seviye Atlama & Kartlar
            eksik += Grup(so, "xpKristalGercek", 0.26f, 1.00f, 0f, 0.05f, 0f, 5200f,
                Interface + "glass_001.ogg");

            eksik += Grup(so, "kartAcilisGercek", 0.34f, 0.94f, 0f, 0.04f, 0f, 4200f,
                Interface + "drop_002.ogg",
                Interface + "drop_003.ogg");

            eksik += Grup(so, "kartSecimGercek", 0.36f, 0.94f, 0.04f, 0.04f, 0f, 4600f,
                Interface + "select_002.ogg",
                Interface + "select_006.ogg");

            eksik += Grup(so, "seviye", 0.42f, 0.90f, 0f, 0.30f, 0f, 4200f,
                Interface + "confirmation_002.ogg");

            eksik += TekKlip(so, "pirincTik", Interface + "tick_001.ogg", AudioClipLoadType.DecompressOnLoad);

            // Jeneratör, Bakır Boru & Hasar Yeme
            eksik += Grup(so, "jeneratorSarj", 0.46f, 0.82f, 0.04f, 0.20f, 0f, 2600f,
                Impact + "impactBell_heavy_001.ogg",
                Impact + "impactBell_heavy_003.ogg");

            // Motor uğultusu yok: dolum ışık ve yüzdeyle anlatılır.
            so.FindProperty("jeneratorDongu").objectReferenceValue = null;

            eksik += Grup(so, "kusatmaAkorGercek", 0.52f, 0.90f, 0f, 0.40f, 0f, 4600f,
                Interface + "confirmation_004.ogg");

            eksik += Grup(so, "darbeGercek", 0.88f, 0.82f, 0.06f, 0.12f, 0f, 2200f,
                Impact + "impactSoft_heavy_000.ogg",
                Impact + "impactSoft_heavy_002.ogg",
                Impact + "impactSoft_heavy_004.ogg");

            // Özel düşman sesleri
            eksik += Grup(so, "kosucuUyariGercek", 0.56f, 1.22f, 0.06f, 0.14f, 0f, 5800f,
                Rpg + "drawKnife1.ogg",
                Rpg + "drawKnife2.ogg",
                Rpg + "drawKnife3.ogg");

            eksik += Grup(so, "asitAtisGercek", 0.44f, 0.82f, 0.08f, 0.10f, 0f, 2400f,
                Impact + "footstep_snow_001.ogg",
                Impact + "footstep_snow_004.ogg");

            eksik += Grup(so, "asitCarpmaGercek", 0.46f, 0.74f, 0.08f, 0.08f, 0f, 2200f,
                Impact + "footstep_snow_000.ogg",
                Impact + "footstep_snow_003.ogg");

            var (kesif, aksiyon) = MuzikBaglaInternal(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);

            Debug.Log($"ORMAN_SFX_BAGLANDI: eksikKlip={eksik}, kesifMuzik={(kesif != null ? kesif.name : "YOK")}, aksiyonMuzik={(aksiyon != null ? aksiyon.name : "YOK")}");
        }

        private static (AudioClip kesif, AudioClip aksiyon) MuzikBaglaInternal(SerializedObject so)
        {
            AudioClip kesif = MuzikBul(KesifAltKlasoru, "Kesif");
            AudioClip aksiyon = MuzikBul(AksiyonAltKlasoru, "Aksiyon");
            so.FindProperty("kesifMuzik").objectReferenceValue = kesif;
            so.FindProperty("aksiyonMuzik").objectReferenceValue = aksiyon;

            if (kesif == null && aksiyon == null)
            {
                Debug.LogWarning($"MUZIK: {MuzikKlasoru} (Muzik_Kesif/ ve Muzik_Aksiyon/) içinde en az {MinMuzikSuresi:0} sn uzunluğunda gerçek müzik parçası bulunamadı; müzik yuvaları boş bırakıldı.");
            }
            else
            {
                Debug.Log($"MUZIK_BAGLANDI: kesif={(kesif != null ? kesif.name : "bos")}, aksiyon={(aksiyon != null ? aksiyon.name : "bos")}");
            }
            return (kesif, aksiyon);
        }

        private static AudioClip MuzikBul(string altKlasor, string onEk)
        {
            AudioClip enUzun = null;
            float enUzunSure = 0f;
            int toplamKlip = 0;

            if (AssetDatabase.IsValidFolder(altKlasor))
            {
                string[] guidler = AssetDatabase.FindAssets("t:AudioClip", new[] { altKlasor });
                toplamKlip = guidler.Length;
                for (int i = 0; i < guidler.Length; i++)
                {
                    string yol = AssetDatabase.GUIDToAssetPath(guidler[i]);
                    var klip = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
                    if (klip == null) continue;
                    if (klip.length > enUzunSure)
                    {
                        enUzunSure = klip.length;
                        enUzun = klip;
                    }
                }
                if (enUzun != null && enUzun.length >= MinMuzikSuresi)
                {
                    KlipAyari(AssetDatabase.GetAssetPath(enUzun), false, AudioClipLoadType.Streaming);
                    return enUzun;
                }
                if (toplamKlip > 0)
                {
                    Debug.LogWarning($"MUZIK_ATLANDI: {altKlasor} içinde {toplamKlip} ses var ancak en uzun klip yalnızca {enUzunSure:0.00} sn (< {MinMuzikSuresi:0} sn). Kısa SFX dosyası müzik olarak bağlanmadı.");
                }
            }

            string[] kokGuid = AssetDatabase.FindAssets($"{onEk} t:AudioClip", new[] { MuzikKlasoru });
            enUzun = null;
            enUzunSure = 0f;
            for (int i = 0; i < kokGuid.Length; i++)
            {
                string yol = AssetDatabase.GUIDToAssetPath(kokGuid[i]);
                if (yol.StartsWith(KesifAltKlasoru) || yol.StartsWith(AksiyonAltKlasoru)) continue;
                var klip = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
                if (klip != null && klip.length >= MinMuzikSuresi && klip.length > enUzunSure)
                {
                    enUzunSure = klip.length;
                    enUzun = klip;
                }
            }
            if (enUzun != null)
            {
                KlipAyari(AssetDatabase.GetAssetPath(enUzun), false, AudioClipLoadType.Streaming);
            }
            return enUzun;
        }

        private static int Grup(SerializedObject so, string ad, float ses, float perde, float oynama, float ara, float gecikme, float kesim, params string[] yollar)
        {
            SerializedProperty g = so.FindProperty(ad);
            if (g == null)
            {
                Debug.LogError($"SFX_BAGLA_HATA: SeraSesKontrolcu.{ad} alanı bulunamadı.");
                return 1;
            }
            var klipler = new List<AudioClip>(yollar.Length);
            int eksik = 0;
            for (int i = 0; i < yollar.Length; i++)
            {
                string yol = yollar[i];
                KlipAyari(yol, true, AudioClipLoadType.DecompressOnLoad);
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
                if (c != null) klipler.Add(c);
                else
                {
                    Debug.LogWarning("SFX klip eksik: " + yol);
                    eksik++;
                }
            }
            SerializedProperty dizi = g.FindPropertyRelative("klipler");
            dizi.arraySize = klipler.Count;
            for (int i = 0; i < klipler.Count; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = klipler[i];
            g.FindPropertyRelative("ses").floatValue = ses;
            g.FindPropertyRelative("perde").floatValue = perde;
            g.FindPropertyRelative("perdeOynama").floatValue = oynama;
            g.FindPropertyRelative("ara").floatValue = ara;
            g.FindPropertyRelative("gecikme").floatValue = gecikme;
            g.FindPropertyRelative("kesim").floatValue = kesim;
            return eksik;
        }

        private static int TekKlip(SerializedObject so, string ad, string yol, AudioClipLoadType yukleme)
        {
            SerializedProperty p = so.FindProperty(ad);
            if (p == null)
            {
                Debug.LogError($"SFX_BAGLA_HATA: SeraSesKontrolcu.{ad} alanı bulunamadı.");
                return 1;
            }
            KlipAyari(yol, true, yukleme);
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
            if (c == null)
            {
                Debug.LogWarning("SFX klip eksik: " + yol);
                return 1;
            }
            p.objectReferenceValue = c;
            return 0;
        }

        private static void KlipAyari(string yol, bool mono, AudioClipLoadType yukleme)
        {
            if (!yol.StartsWith("Assets/Glowbite/") || !(AssetImporter.GetAtPath(yol) is AudioImporter im)) return;
            AudioImporterSampleSettings s = im.defaultSampleSettings;
            if (im.forceToMono == mono && s.loadType == yukleme) return;
            im.forceToMono = mono;
            s.loadType = yukleme;
            im.defaultSampleSettings = s;
            im.SaveAndReimport();
        }
    }
}
