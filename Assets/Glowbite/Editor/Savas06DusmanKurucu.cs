using System.Collections.Generic;
using System.IO;
using System.Linq;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    /// <summary>
    /// Alien Bugs modellerini oyun düşmanına çevirir: URP kopya materyal, Animator, ölçek ve ModelYuvalari bağı.
    /// Paketlerde yalnız bekleme ve yürüme klibi vardır; uyarı, saldırı ve darbe klipleri burada üretilir.
    /// Paket dosyalarına dokunmaz.
    /// </summary>
    public static class Savas06DusmanKurucu
    {
        private const string Paket = "Assets/AlienBugProjectFree_PixeliusVita/";
        private const string Mat = "Assets/Glowbite/Materials/Dusman/";
        private const string Prefab = "Assets/Glowbite/Prefabs3D/Dusman/";
        private const string Anim = "Assets/Glowbite/Animations/Dusman/";

        private sealed class Tanim
        {
            public string Ad, Klasor, No, Yuva;
            public float Olcek, YuruyusHizi;
            /// <summary>Uyarıda geriye çekilme derecesi; eksi değer başı yere indirir (koçbaşı).</summary>
            public float Kalkma, BasEgim, KolEgim;
            /// <summary>Kitinin açık tonu; koyu ton ve parıltı bütün böceklerde ortaktır (Glowbite/BocekKitin).</summary>
            public Color Renk;
            /// <summary>Paket dokusunun yüzeye göre ortalama doğrusal parlaklığı.</summary>
            public float DokuOrta;
            public bool SicakArka;
        }

        // Yürüyüş hızı paketin README değeridir (ölçek 1, klip 1x).
        private static readonly Tanim[] Tanimlar =
        {
            new Tanim { Ad = "Kosucu", Klasor = "Bug39_SlateRamhead", No = "Bug39", Yuva = "kosucuPrefab", Olcek = 2.10f, YuruyusHizi = 0.74f, Kalkma = -7f, BasEgim = 20f, Renk = new Color(0.23f, 0.07f, 0.28f), DokuOrta = 0.046f },
            new Tanim { Ad = "Kabuk", Klasor = "Bug01_StoneplateBeetle", No = "Bug01", Yuva = "kabukPrefab", Olcek = 2.00f, YuruyusHizi = 0.81f, Kalkma = 9f, BasEgim = -10f, Renk = new Color(0.14f, 0.09f, 0.31f), DokuOrta = 0.099f, SicakArka = true },
            new Tanim { Ad = "Kazici", Klasor = "Bug17_StoneclawBurrower", No = "Bug17", Yuva = "kaziciPrefab", Olcek = 1.85f, YuruyusHizi = 0.78f, Kalkma = 12f, BasEgim = -8f, KolEgim = -34f, Renk = new Color(0.19f, 0.07f, 0.26f), DokuOrta = 0.065f },
            new Tanim { Ad = "Anac", Klasor = "Bug24_ThornplateRoller", No = "Bug24", Yuva = "anacPrefab", Olcek = 2.30f, YuruyusHizi = 0.68f, Kalkma = 8f, BasEgim = -12f, Renk = new Color(0.27f, 0.06f, 0.24f), DokuOrta = 0.048f }
        };

        [MenuItem("Glowbite/GorselV2/15 Animasyonlu Dusmanlar ve Mira Katmani")]
        public static void Uygula()
        {
            var yuvalar = Object.FindAnyObjectByType<ModelYuvalari>();
            if (yuvalar == null) { Debug.LogError("Savas06: ModelYuvalari yok, once menu 12."); return; }
            foreach (string k in new[] { Mat, Prefab, Anim }) Directory.CreateDirectory(k);
            AssetDatabase.Refresh();

            var so = new SerializedObject(yuvalar);
            foreach (Tanim t in Tanimlar)
            {
                GameObject p = Kur(t);
                if (p != null) so.FindProperty(t.Yuva).objectReferenceValue = p;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            MiraKatmaniKur(AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Glowbite/Animations/Savas06/AC_MiraSavas06.controller"));
            AssetDatabase.SaveAssets();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(yuvalar.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(yuvalar.gameObject.scene);
            Debug.Log("Savas06: animasyonlu dusmanlar baglandi.");
        }

        /// <summary>Yalnız materyal ve ışıma maskesi: prefab ve klipler yeniden üretilmez.</summary>
        public static void MateryalleriYenile()
        {
            foreach (Tanim t in Tanimlar)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab + "PF_" + t.Ad + "_Bocek.prefab");
                if (prefab == null) { Debug.LogError("Savas06: once menu 15, prefab yok " + t.Ad); continue; }
                GameObject go = Object.Instantiate(prefab);
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Materyal(t, Paket + t.Klasor + "/Models/", go.GetComponentInChildren<SkinnedMeshRenderer>(true), go.transform.Find("Model"));
                Object.DestroyImmediate(go);
            }
        }

        /// <summary>Paketsiz modeller (Bit, Boss ve yedekleri) için aynı kitin; gözler paletin sıcak renklerinden okunur.</summary>
        public static Material KitinMateryali(string yol, Texture doku, Color acik, Color koyu, float dokuOrta)
        {
            Shader s = Shader.Find("Glowbite/BocekKitin");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            m.shaderKeywords = System.Array.Empty<string>();
            m.SetTexture("_BaseMap", doku);
            m.SetColor("_BaseColor", acik);
            m.SetColor("_KoyuRenk", koyu);
            m.SetFloat("_DokuOrta", dokuOrta);
            // Koyu kitin karanlıkta silüetini mor kenar ışığından, fener altında parlaklığını ıslak ışıltıdan alır.
            m.SetColor("_ParlakRenk", new Color(0.78f, 0.70f, 1f));
            m.SetFloat("_Parlaklik", 46f);
            m.SetColor("_KenarRenk", new Color(0.44f, 0.24f, 0.78f));
            m.SetFloat("_KenarGuc", 0.80f);
            m.SetFloat("_LosTaban", 0.36f);
            m.SetTexture("_EmissionMap", null);
            m.SetColor("_EmissionColor", Color.black);
            m.renderQueue = -1;
            EditorUtility.SetDirty(m);
            return m;
        }

        public static readonly Color KoyuKitin = new Color(0.062f, 0.032f, 0.112f);

        private static GameObject Kur(Tanim t)
        {
            string modeller = Paket + t.Klasor + "/Models/";
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(modeller + t.No + ".fbx");
            if (fbx == null) { Debug.LogError("Savas06: paket eksik " + t.Klasor); return null; }

            var kok = new GameObject("PF_" + t.Ad + "_Bocek");
            kok.transform.localScale = Vector3.one * t.Olcek;
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, kok.transform);
            model.name = "Model";
            // Kural ve çarpışma simülasyondadır; paketin fizik gövdesi kullanılmaz.
            foreach (Collider c in model.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);

            Animator a = model.GetComponent<Animator>();
            if (a == null) a = model.AddComponent<Animator>();
            a.applyRootMotion = false;
            a.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            a.runtimeAnimatorController = Kontrolcu(t, model, modeller + t.No + ".fbx");

            Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
            Material m = Materyal(t, modeller, (SkinnedMeshRenderer)rs[0], model.transform);
            foreach (Renderer r in rs)
            {
                r.sharedMaterials = Enumerable.Repeat(m, r.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;
            }

            var k = kok.AddComponent<Dusman3DKontrolcu>();
            k.animator = a;
            k.rendererlar = rs;
            k.temelOlcek = Vector3.one * t.Olcek;
            k.yuruyusHizi = t.YuruyusHizi;

            GameObject p = PrefabUtility.SaveAsPrefabAsset(kok, Prefab + kok.name + ".prefab");
            Object.DestroyImmediate(kok);
            return p;
        }

        // ---------------------------------------------------------------- Materyal

        private static Material Materyal(Tanim t, string modeller, SkinnedMeshRenderer smr, Transform model)
        {
            string yol = Mat + "Mat_" + t.Ad + "_URP.mat";
            Material m = KitinMateryali(yol, AssetDatabase.LoadAssetAtPath<Texture2D>(modeller + t.No + "_BaseColor.png"), t.Renk, KoyuKitin, t.DokuOrta);
            m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(modeller + t.No + "_Normal.png"));
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_EmissionMap", IsimaMaskesi(t, smr, model));
            m.SetColor("_EmissionColor", Color.white * IsimaGucu);
            m.enableInstancing = false;
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
            // Doğrulamadan geçmiş hali denetlenir.
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (!m.IsKeywordEnabled("_NORMALMAP")) Debug.LogError("Savas06: normal anahtari kapali " + m.name);
            return m;
        }

        private const float IsimaGucu = 1.7f;
        private const float GozYaricap = 0.042f;
        private const float KorYaricap = 0.085f;

        // Paket iskeletinde göz kemiği yok: başın önünde, iki yanda en ileri ve en yüksek köşe göz yeri sayılır.
        private static Vector3 GozYeri(Vector3[] v, float yan)
        {
            Vector3 en = Vector3.zero;
            float puan = float.MinValue;
            foreach (Vector3 p in v)
            {
                float x = p.x * yan;
                if (x < 0.045f || x > 0.12f) continue;
                float q = p.z + p.y * 0.8f;
                if (q > puan) { puan = q; en = p; }
            }
            return en;
        }

        /// <summary>
        /// Gövde konumunu UV'ye çizen küçük maske: gözler ve Kabuk'un arkasında zayıf noktayı gösteren tek küçük kor.
        /// Gövdenin geri kalanı kendi kitinini korur. Paket dokusundan piksel içermez.
        /// </summary>
        private static Texture2D IsimaMaskesi(Tanim t, SkinnedMeshRenderer smr, Transform model)
        {
            const int N = 256;
            // Paket mesh'i okumaya kapalıdır; pişmiş kopya UV ve üçgenleri de taşır.
            var poz = new Mesh();
            smr.BakeMesh(poz, true);
            Vector3[] v = poz.vertices;
            Vector2[] uv = poz.uv;
            int[] ucgen = poz.triangles;
            for (int i = 0; i < v.Length; i++) v[i] = model.InverseTransformPoint(smr.transform.TransformPoint(v[i]));

            Vector3 solGoz = GozYeri(v, -1f), sagGoz = GozYeri(v, 1f), kor = KorYeri(v);
            var px = new Color[N * N];
            var dolu = new bool[N * N];
            for (int i = 0; i < ucgen.Length; i += 3)
            {
                Vector2 a = uv[ucgen[i]] * N, b = uv[ucgen[i + 1]] * N, c = uv[ucgen[i + 2]] * N;
                float alan = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
                if (Mathf.Abs(alan) < 1e-6f) continue;
                int x0 = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x)), 0, N - 1), x1 = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.x, b.x, c.x)), 0, N - 1);
                int y0 = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y)), 0, N - 1), y1 = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(a.y, b.y, c.y)), 0, N - 1);
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float px0 = x + 0.5f, py0 = y + 0.5f;
                        float w1 = ((px0 - a.x) * (c.y - a.y) - (c.x - a.x) * (py0 - a.y)) / alan;
                        float w2 = ((b.x - a.x) * (py0 - a.y) - (px0 - a.x) * (b.y - a.y)) / alan;
                        // Yarım piksel pay: ince adacıkların kenarı boş kalmasın.
                        if (w1 < -0.15f || w2 < -0.15f || w1 + w2 > 1.15f) continue;
                        Vector3 yer = v[ucgen[i]] * (1f - w1 - w2) + v[ucgen[i + 1]] * w1 + v[ucgen[i + 2]] * w2;
                        Color isima = Taban;
                        if (t.SicakArka)
                        {
                            float k = 1f - Mathf.Clamp01(Vector3.Distance(yer, kor) / KorYaricap);
                            isima = Color.Lerp(isima, new Color(1f, 0.42f, 0.12f), k * k * (3f - 2f * k));
                        }
                        float goz = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(GozYaricap * 0.55f, GozYaricap, Mathf.Min(Vector3.Distance(yer, solGoz), Vector3.Distance(yer, sagGoz))));
                        isima = Color.Lerp(isima, new Color(1f, 0.46f, 0.20f), goz);
                        Color eski = px[y * N + x];
                        px[y * N + x] = new Color(Mathf.Max(eski.r, isima.r), Mathf.Max(eski.g, isima.g), Mathf.Max(eski.b, isima.b));
                        dolu[y * N + x] = true;
                    }
            }
            // Dikiş payı: boş komşular dolu pikselle doldurulur, mip'te koyu çizgi oluşmaz.
            for (int tur = 0; tur < 4; tur++)
            {
                var yeni = (bool[])dolu.Clone();
                for (int i = 0; i < px.Length; i++)
                {
                    if (dolu[i]) continue;
                    foreach (int k in new[] { i - 1, i + 1, i - N, i + N })
                    {
                        if (k < 0 || k >= px.Length || !dolu[k]) continue;
                        px[i] = px[k];
                        yeni[i] = true;
                        break;
                    }
                }
                dolu = yeni;
            }
            Object.DestroyImmediate(poz);

            var doku = new Texture2D(N, N, TextureFormat.RGB24, false);
            doku.SetPixels(px);
            string yol = Mat + "T_" + t.Ad + "_Isima.png";
            File.WriteAllBytes(yol, doku.EncodeToPNG());
            Object.DestroyImmediate(doku);
            AssetDatabase.ImportAsset(yol);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        }

        private static readonly Color Taban = new Color(0.018f, 0.012f, 0.029f);

        // Orta çizgide en geri ve yukarı bakan köşe: kor üstten bakan kamerada görünür.
        private static Vector3 KorYeri(Vector3[] v)
        {
            Vector3 en = Vector3.zero;
            float puan = float.MinValue;
            foreach (Vector3 p in v)
            {
                if (Mathf.Abs(p.x) > 0.05f) continue;
                float q = p.y * 0.7f - p.z;
                if (q > puan) { puan = q; en = p; }
            }
            return en;
        }

        // ---------------------------------------------------------------- Animasyon

        private static AnimatorController Kontrolcu(Tanim t, GameObject model, string fbxYol)
        {
            AnimationClip[] paket = AssetDatabase.LoadAllAssetsAtPath(fbxYol).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToArray();
            AnimationClip yuru = paket.First(c => c.name == "walk_normal"), bekle = paket.First(c => c.name == "idle");
            bekle.SampleAnimation(model, 0f);
            Transform rig = model.GetComponentsInChildren<Transform>().First(x => x.name == "DEF_root");
            Transform govde = rig.GetChild(0);
            Transform bas = model.GetComponentsInChildren<Transform>().First(x => x.name == "DEF_head");
            Transform[] kollar = model.GetComponentsInChildren<Transform>().Where(x => x.name == "DEF_arm_L_01" || x.name == "DEF_arm_R_01").ToArray();

            // Poz: süre, gövde ileri, gövde yukarı, gövde kalkma (artı: baş yukarı), baş eğimi, kol eğimi.
            float k = t.Kalkma, b = t.BasEgim, c0 = t.KolEgim;
            AnimationClip uyari = Klip(t.Ad + "_Warn", model, govde, bas, kollar, new[]
            {
                new Poz(0f, 0f, 0f, 0f, 0f, 0f), new Poz(0.35f, -0.09f, 0.01f, k * 0.8f, b * 0.8f, c0 * 0.8f),
                new Poz(0.60f, -0.12f, 0.015f, k, b, c0), new Poz(0.68f, -0.11f, 0.02f, k * 0.82f, b, c0 * 1.1f),
                new Poz(0.76f, -0.13f, 0.01f, k * 1.1f, b, c0 * 0.92f), new Poz(0.84f, -0.12f, 0.02f, k * 0.86f, b * 1.1f, c0 * 1.1f),
                new Poz(1f, -0.16f, 0.005f, k * 1.25f, b * 1.15f, c0 * 1.15f)
            });
            AnimationClip saldiri = Klip(t.Ad + "_Attack", model, govde, bas, kollar, new[]
            {
                new Poz(0f, -0.14f, 0.005f, k, b, c0), new Poz(0.07f, 0.17f, 0.02f, -9f, 14f, 24f),
                new Poz(0.13f, 0.18f, 0.01f, -10f, 16f, 26f), new Poz(0.27f, 0.05f, 0f, 3f, -4f, -5f), new Poz(0.42f, 0f, 0f, 0f, 0f, 0f)
            });
            AnimationClip darbe = Klip(t.Ad + "_Hit", model, govde, bas, kollar, new[]
            {
                new Poz(0f, 0f, 0f, 0f, 0f, 0f), new Poz(0.05f, -0.07f, -0.02f, 9f, -20f, -14f),
                new Poz(0.14f, -0.03f, 0.012f, -4f, 9f, 6f), new Poz(0.26f, 0f, 0f, 0f, 0f, 0f)
            });
            // Prefab dinlenme pozunda kaydedilir.
            bekle.SampleAnimation(model, 0f);

            string yol = Anim + "AC_" + t.Ad + ".controller";
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(yol);
            if (ac == null) ac = AnimatorController.CreateAnimatorControllerAtPath(yol);
            while (ac.parameters.Length > 0) ac.RemoveParameter(0);
            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            foreach (ChildAnimatorState e in sm.states) sm.RemoveState(e.state);
            foreach (string p in new[] { "Speed", "WalkSpeed", "CycleOffset", "WarnSpeed" }) ac.AddParameter(p, AnimatorControllerParameterType.Float);

            AnimatorState sYuru = sm.AddState("Walk"), sBekle = sm.AddState("Idle");
            sYuru.motion = yuru;
            sYuru.speedParameterActive = true;
            sYuru.speedParameter = "WalkSpeed";
            sYuru.cycleOffsetParameterActive = true;
            sYuru.cycleOffsetParameter = "CycleOffset";
            sBekle.motion = bekle;
            sm.defaultState = sYuru;
            Gecis(sYuru, sBekle, 0.16f).AddCondition(AnimatorConditionMode.Less, 0.04f, "Speed");
            Gecis(sBekle, sYuru, 0.10f).AddCondition(AnimatorConditionMode.Greater, 0.07f, "Speed");

            AnimatorState sUyari = sm.AddState("Warn");
            sUyari.motion = uyari;
            sUyari.speedParameterActive = true;
            sUyari.speedParameter = "WarnSpeed";
            Bitince(sUyari, sYuru, 0.99f, 0.10f);
            AnimatorState sSaldiri = sm.AddState("Attack");
            sSaldiri.motion = saldiri;
            Bitince(sSaldiri, sYuru, 0.80f, 0.10f);
            AnimatorState sDarbe = sm.AddState("Hit");
            sDarbe.motion = darbe;
            Bitince(sDarbe, sYuru, 0.80f, 0.08f);
            EditorUtility.SetDirty(ac);
            return ac;
        }

        private static AnimatorStateTransition Gecis(AnimatorState a, AnimatorState b, float sure)
        {
            AnimatorStateTransition g = a.AddTransition(b);
            g.hasExitTime = false;
            g.hasFixedDuration = true;
            g.duration = sure;
            return g;
        }

        private static void Bitince(AnimatorState a, AnimatorState b, float cikis, float sure)
        {
            AnimatorStateTransition g = Gecis(a, b, sure);
            g.hasExitTime = true;
            g.exitTime = cikis;
        }

        private readonly struct Poz
        {
            public readonly float T, Ileri, Yukari, Kalkma, Bas, Kol;
            public Poz(float t, float ileri, float yukari, float kalkma, float bas, float kol) { T = t; Ileri = ileri; Yukari = yukari; Kalkma = kalkma; Bas = bas; Kol = kol; }
        }

        // Dinlenme pozunun üstüne gövde, baş ve kol hareketi yazar. Model uzayı: +Z ön, +Y üst.
        private static AnimationClip Klip(string ad, GameObject model, Transform govde, Transform bas, Transform[] kollar, Poz[] pozlar)
        {
            Transform[] kemikler = govde.GetComponentsInChildren<Transform>();
            Vector3[] konum0 = kemikler.Select(x => x.localPosition).ToArray();
            Quaternion[] donus0 = kemikler.Select(x => x.localRotation).ToArray();
            var egriler = new Dictionary<Transform, AnimationCurve[]>();
            foreach (Transform x in kemikler) egriler[x] = Enumerable.Range(0, 7).Select(_ => new AnimationCurve()).ToArray();
            Transform kok = model.transform;

            foreach (Poz p in pozlar)
            {
                for (int i = 0; i < kemikler.Length; i++) { kemikler[i].localPosition = konum0[i]; kemikler[i].localRotation = donus0[i]; }
                govde.position += kok.TransformVector(new Vector3(0f, p.Yukari, p.Ileri));
                govde.rotation = Quaternion.AngleAxis(-p.Kalkma, kok.right) * govde.rotation;
                bas.rotation = Quaternion.AngleAxis(p.Bas, kok.right) * bas.rotation;
                foreach (Transform kol in kollar) kol.rotation = Quaternion.AngleAxis(p.Kol, kok.right) * kol.rotation;
                foreach (Transform x in kemikler)
                {
                    Vector3 v = x.localPosition;
                    Quaternion q = x.localRotation;
                    float[] d = { v.x, v.y, v.z, q.x, q.y, q.z, q.w };
                    for (int j = 0; j < 7; j++) egriler[x][j].AddKey(new Keyframe(p.T, d[j]));
                }
            }
            for (int i = 0; i < kemikler.Length; i++) { kemikler[i].localPosition = konum0[i]; kemikler[i].localRotation = donus0[i]; }

            string yol = Anim + ad + ".anim";
            var klip = AssetDatabase.LoadAssetAtPath<AnimationClip>(yol);
            if (klip == null) { klip = new AnimationClip(); AssetDatabase.CreateAsset(klip, yol); }
            klip.ClearCurves();
            klip.frameRate = 60f;
            string[] ozellik = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z", "m_LocalRotation.x", "m_LocalRotation.y", "m_LocalRotation.z", "m_LocalRotation.w" };
            foreach (KeyValuePair<Transform, AnimationCurve[]> e in egriler)
            {
                string kemikYolu = AnimationUtility.CalculateTransformPath(e.Key, kok);
                for (int j = 0; j < 7; j++)
                {
                    for (int n = 0; n < e.Value[j].length; n++)
                    {
                        AnimationUtility.SetKeyLeftTangentMode(e.Value[j], n, AnimationUtility.TangentMode.ClampedAuto);
                        AnimationUtility.SetKeyRightTangentMode(e.Value[j], n, AnimationUtility.TangentMode.ClampedAuto);
                    }
                    klip.SetCurve(kemikYolu, typeof(Transform), ozellik[j], e.Value[j]);
                }
            }
            klip.EnsureQuaternionContinuity();
            EditorUtility.SetDirty(klip);
            return klip;
        }

        // ---------------------------------------------------------------- Mira üst gövde katmanı

        /// <summary>Saldırı klipleri omurgadan yukarısına ayrı katmanda da oynar; koşarken bacaklar durmaz.</summary>
        public static void MiraKatmaniKur(AnimatorController ac)
        {
            var fbx = GameObject.Find("MiraKok") != null ? GameObject.Find("MiraKok").GetComponentInChildren<Animator>() : null;
            if (ac == null || fbx == null) { Debug.LogError("Savas06: Mira Animator yok."); return; }

            if (!ac.parameters.Any(p => p.name == "KosuYonu"))
                ac.AddParameter(new AnimatorControllerParameter { name = "KosuYonu", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
            AnimatorState kosu = ac.layers[0].stateMachine.states.First(s => s.state.name == "Locomotion").state;
            kosu.speedParameterActive = true;
            kosu.speedParameter = "KosuYonu";

            for (int i = ac.layers.Length - 1; i > 0; i--) if (ac.layers[i].name == "UstGovde") ac.RemoveLayer(i);

            string maskeYolu = "Assets/Glowbite/Animations/Savas06/Maske_MiraUstGovde.mask";
            var maske = AssetDatabase.LoadAssetAtPath<AvatarMask>(maskeYolu);
            if (maske == null) { maske = new AvatarMask(); AssetDatabase.CreateAsset(maske, maskeYolu); }
            Transform[] hepsi = fbx.GetComponentsInChildren<Transform>(true);
            Transform omurga = hepsi.First(x => x.name == "Spine");
            maske.transformCount = hepsi.Length;
            for (int i = 0; i < hepsi.Length; i++)
            {
                maske.SetTransformPath(i, AnimationUtility.CalculateTransformPath(hepsi[i], fbx.transform));
                maske.SetTransformActive(i, hepsi[i].IsChildOf(omurga));
            }
            EditorUtility.SetDirty(maske);

            var sm = new AnimatorStateMachine { name = "UstGovde", hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sm, ac);
            AnimatorState bos = sm.AddState("Bos");
            sm.defaultState = bos;
            foreach (string ad in new[] { "Hammer", "TwinStrike", "Shoot", "Hit" })
            {
                AnimatorState kaynak = ac.layers[0].stateMachine.states.First(s => s.state.name == ad).state;
                AnimatorState st = sm.AddState(ad);
                st.motion = kaynak.motion;
                Bitince(st, bos, 0.90f, 0.12f);
            }
            ac.AddLayer(new AnimatorControllerLayer { name = "UstGovde", stateMachine = sm, avatarMask = maske, defaultWeight = 1f, blendingMode = AnimatorLayerBlendingMode.Override });
            EditorUtility.SetDirty(ac);
        }
    }
}
