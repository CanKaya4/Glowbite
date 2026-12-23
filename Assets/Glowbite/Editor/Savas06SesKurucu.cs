using System;
using System.Collections.Generic;
using System.IO;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Glowbite.Editor
{
    /// <summary>
    /// Savaş sesleri: Kenney Impact Sounds (CC0) içindeki metalik olmayan klipler, iki katmanlı isabet ve
    /// kodla üretilen savurma/patlama. Çınlayan çekiç ve balta klipleri kullanılmaz.
    /// </summary>
    public static class Savas06SesKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string Kenney = "Assets/Glowbite/Sesler/Audio/";
        private const string Uretilen = "Assets/Glowbite/Art/Audio/";
        private const string Yay = "Assets/Bow and Hammer Sound Effects/Bow/Bow";
        private const int Hz = 44100;

        [MenuItem("Glowbite/GorselV2/17 Organik Savas Sesleri")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || ses == null) { Debug.LogError("SES_HATA: CamSera_Savas açık değil"); return; }
            Bagla(new SerializedObject(ses));
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("SES_BAGLANDI");
        }

        public static void Bagla(SerializedObject so)
        {
            for (int i = 1; i <= 3; i++) WavYaz($"Savurma_Hava_{i}", Savurma(i));
            for (int i = 1; i <= 2; i++) WavYaz($"Kasa_Patlama_{i}", Patlama(i));
            AssetDatabase.Refresh();

            // Hava klibinin tepesi ~120 ms'dedir; 60 ms gecikme onu 180 ms'deki temasa oturtur.
            Grup(so, "savurma", 0.34f, 1f, 0.06f, 0.12f, 0.06f, 0f, Uretilen + "Savurma_Hava_{0}.wav", 1, 2, 3);
            // Tok gövde + üstünde kısa kabuk çıtırtısı.
            Grup(so, "cekicIsabet", 0.72f, 0.92f, 0.06f, 0.10f, 0f, 3200f, Kenney + "impactPunch_{0}.ogg", "heavy_000", "medium_002", "medium_004");
            Grup(so, "kabukCatirti", 0.26f, 1.25f, 0.08f, 0.10f, 0.012f, 5200f, Kenney + "footstep_snow_{0}.ogg", "000", "001", "003");
            Grup(so, "hafifIsabet", 0.42f, 1f, 0.08f, 0.07f, 0f, 3600f, Kenney + "impactGeneric_light_{0}.ogg", "001", "003", "004");
            Grup(so, "yayAtis", 0.36f, 1f, 0.05f, 0.08f, 0f, 5500f, Yay + "{0}.wav", 3, 4, 7);
            Grup(so, "igneAtisYeni", 0.28f, 1.12f, 0.05f, 0.08f, 0f, 4800f, Yay + "{0}.wav", 3, 7, 13);
            Grup(so, "patlama", 0.82f, 1f, 0.05f, 0.16f, 0f, 0f, Uretilen + "Kasa_Patlama_{0}.wav", 1, 2);
            Grup(so, "kasaCatirti", 0.3f, 0.9f, 0.06f, 0.16f, 0.015f, 4000f, Kenney + "impactPlank_medium_{0}.ogg", "000", "002", "004");
            Grup(so, "seviye", 0.5f, 1.12f, 0f, 0.4f, 0f, 0f, "Assets/Bow and Hammer Sound Effects/Bow/BowIce{0}.wav", 2);
            // Sınıflar: tohum yumuşak "pof", yumruk kuru tok, sarsıntı patlamanın altında kaya, kapan gerilen kök, hücum kalın hava.
            Grup(so, "tohumAtis", 0.42f, 1.30f, 0.05f, 0.10f, 0f, 4200f, Kenney + "impactSoft_medium_{0}.ogg", "000", "002", "004");
            Grup(so, "tohumIsabet", 0.34f, 1.55f, 0.08f, 0.07f, 0f, 5200f, Kenney + "impactSoft_medium_{0}.ogg", "001", "003");
            Grup(so, "yumruk", 0.46f, 1.16f, 0.07f, 0.08f, 0f, 3800f, Kenney + "impactPunch_medium_{0}.ogg", "000", "001", "003");
            Grup(so, "sarsinti", 0.55f, 0.72f, 0.05f, 0.30f, 0.03f, 2600f, Kenney + "impactMining_{0}.ogg", "001", "003");
            Grup(so, "kapan", 0.60f, 0.70f, 0.04f, 0.30f, 0f, 3600f, Kenney + "impactWood_heavy_{0}.ogg", "001", "003");
            Grup(so, "hucum", 0.62f, 0.86f, 0.04f, 0.20f, 0f, 0f, Uretilen + "Savurma_Hava_{0}.wav", 1, 3);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Grup(SerializedObject so, string ad, float ses, float perde, float oynama, float ara, float gecikme, float kesim, string kalip, params object[] no)
        {
            SerializedProperty g = so.FindProperty(ad);
            var klipler = new List<AudioClip>();
            foreach (object n in no)
            {
                string yol = string.Format(kalip, n);
                KlipAyari(yol);
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
                if (c != null) klipler.Add(c);
                else Debug.LogWarning("Ses klibi yok: " + yol);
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
        }

        // Kısa klip bellekte açık durur: ilk vuruşta gecikme olmaz. Asset Store paketinin ayarına dokunulmaz.
        private static void KlipAyari(string yol)
        {
            if (!yol.StartsWith("Assets/Glowbite/") || !(AssetImporter.GetAtPath(yol) is AudioImporter im)) return;
            AudioImporterSampleSettings s = im.defaultSampleSettings;
            if (im.forceToMono && s.loadType == AudioClipLoadType.DecompressOnLoad) return;
            im.forceToMono = true;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            im.defaultSampleSettings = s;
            im.SaveAndReimport();
        }

        // ---- Üretim (tohum sabit: her koşuda aynı dosya) ----

        // Kumaş/ağır sap havası: merkezi 320-850 Hz arasında gezen bant geçiren gürültü.
        private static float[] Savurma(int tohum)
        {
            var r = new Random(tohum * 7919);
            var d = new float[(int)(Hz * 0.28f)];
            float alcak = 0f, bant = 0f, y1 = 0f, y2 = 0f, tepeF = 760f + 60f * tohum;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Hz;
                float zarf = t < 0.1f ? Mathf.Pow(t / 0.1f, 2.2f) : Mathf.Pow(1f - (t - 0.1f) / 0.18f, 2f);
                float f = 2f * Mathf.Sin(Mathf.PI * Mathf.Lerp(320f, tepeF, zarf) / Hz);
                float yuksek = Gurultu(r) - alcak - 0.8f * bant;
                bant += f * yuksek;
                alcak += f * bant;
                // Bant geçirenin tiz eteğini keser: ıslık değil, kalın hava duyulur.
                y1 += 0.13f * (bant - y1);
                y2 += 0.13f * (y1 - y2);
                d[i] = y2 * zarf;
            }
            return Duzle(d, 0.85f, 0.02f);
        }

        // Kısa tok patlama: 170'ten 50 Hz'e düşen gövde, hızla koyulaşan gürültü ve seyrek kıymık.
        private static float[] Patlama(int tohum)
        {
            var r = new Random(tohum * 104729);
            var d = new float[(int)(Hz * 0.46f)];
            float faz = 0f, g1 = 0f, g2 = 0f, k1 = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)Hz;
                faz += 2f * Mathf.PI * (50f + (112f + 8f * tohum) * Mathf.Exp(-t * 16f)) / Hz;
                float govde = Mathf.Sin(faz) * Mathf.Exp(-t * 9f);
                float a = 1f - Mathf.Exp(-2f * Mathf.PI * (200f + 2200f * Mathf.Exp(-t * 15f)) / Hz);
                g1 += a * (Gurultu(r) - g1);
                g2 += a * (g1 - g2);
                float kiymik = r.NextDouble() < 0.004 * Math.Exp(-t * 9f) ? Gurultu(r) * 6f : 0f;
                k1 += 0.2f * (kiymik - k1);
                float vurus = Mathf.Clamp01(t / 0.002f);
                // Doyurma alt gövdenin üst seslerini açar: telefon hoparlöründe de duyulur.
                d[i] = (float)Math.Tanh(2.3f * (0.8f * govde + 2.4f * g2 * Mathf.Exp(-t * 11f) + 0.5f * k1)) * vurus;
            }
            return Duzle(d, 0.9f, 0.08f);
        }

        private static float Gurultu(Random r) => (float)(r.NextDouble() * 2.0 - 1.0);

        private static float[] Duzle(float[] d, float tepe, float sonme)
        {
            int kuyruk = (int)(Hz * sonme);
            float en = 0.0001f;
            for (int i = 0; i < d.Length; i++)
            {
                d[i] *= Mathf.Clamp01((d.Length - 1 - i) / (float)kuyruk);
                en = Mathf.Max(en, Mathf.Abs(d[i]));
            }
            for (int i = 0; i < d.Length; i++) d[i] *= tepe / en;
            return d;
        }

        private static void WavYaz(string ad, float[] d)
        {
            string yol = Uretilen + ad + ".wav";
            var bellek = new MemoryStream();
            using (var w = new BinaryWriter(bellek))
            {
                w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + d.Length * 2);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16); w.Write((short)1); w.Write((short)1);
                w.Write(Hz); w.Write(Hz * 2); w.Write((short)2); w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(d.Length * 2);
                foreach (float x in d) w.Write((short)(Mathf.Clamp(x, -1f, 1f) * 32767f));
            }
            byte[] yeni = bellek.ToArray();
            if (!File.Exists(yol) || !File.ReadAllBytes(yol).AsSpan().SequenceEqual(yeni)) File.WriteAllBytes(yol, yeni);
        }
    }
}
