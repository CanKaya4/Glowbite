using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    /// <summary>
    /// Orman Geçidi bütünlüğü: dört sınıfın KayKit karakteri (tek mesh, sabit vuruş zamanına oturtulmuş klipler),
    /// damarlı Tokmak, KayKit fıçısı, altın XP ve sınıf amblemleri. Yalnız OrmanGecidi_Savas sahnesine bağlar.
    /// KayKit klasörüne yazmaz; dokular oradan okunur.
    /// </summary>
    public static partial class GorselLabKurucu
    {
        private const string KayKitKarakter = "Assets/KayKit/Adventurers/Characters/fbx/";
        private const string KayKitSilah = "Assets/KayKit/Adventurers/Assets/fbx(unity)/";
        private const string KayKitKlip = "Assets/KayKit/Animations/Animations/fbx/Rig_Medium/Rig_Medium_";
        // KayKit gövdesi haritadaki KayKit merdiven ve kapılarla aynı ölçektedir; oyun yarıçapına (0,45) göre hafif küçülür.
        private const float KahramanOlcek = 0.92f;

        private static readonly string[] UstKemik = { "head", "upperarm.l", "lowerarm.l", "wrist.l", "hand.l", "handslot.l", "upperarm.r", "lowerarm.r", "wrist.r", "hand.r", "handslot.r" };

        [MenuItem("Glowbite/OrmanGecidi/8 Butunluk - karakter, boss, kasa ve XP kur")]
        public static void ButunlukKur()
        {
            Scene sahne = SceneManager.GetActiveScene();
            if (!sahne.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");

            GameObject[] kahraman = KahramanlariUret();
            GameObject tokmak = TokmakUret();
            GameObject kasa = KasaUret();

            // Karakterler Mira'nın kökünde durur; eski gövde çizilmez, iskeleti Pırpır'ı taşımaya devam eder.
            var mira = Tek<Mira3DKontrolcu>();
            foreach (KahramanGorunumu eski in mira.GetComponentsInChildren<KahramanGorunumu>(true)) Object.DestroyImmediate(eski.gameObject);
            var so = new SerializedObject(mira);
            SerializedProperty dizi = so.FindProperty("kahramanlar");
            dizi.arraySize = kahraman.Length;
            for (int i = 0; i < kahraman.Length; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(kahraman[i], sahne);
                go.transform.SetParent(mira.transform, false);
                go.SetActive(i == 0);
                dizi.GetArrayElementAtIndex(i).objectReferenceValue = go.GetComponent<KahramanGorunumu>();
            }
            Renderer[] eskiler = mira.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => r.name == "Mira" || r.name == "KokCekici").ToArray();
            SerializedProperty e = so.FindProperty("eskiGovde");
            e.arraySize = eskiler.Length;
            for (int i = 0; i < eskiler.Length; i++)
            {
                e.GetArrayElementAtIndex(i).objectReferenceValue = eskiler[i];
                eskiler[i].enabled = false;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            Transform golge = mira.transform.Find("MiraTemasGolge");
            golge.localScale = new Vector3(0.98f, 0.80f, golge.localScale.z);

            Yaz(Tek<ModelYuvalari>(), ("bossPrefab", tokmak), ("kasaPrefab", kasa));
            Material xp = OrmanMat("XpAltin", "Glowbite/GorselLabMat", m =>
            {
                m.CopyPropertiesFromMaterial(LabMat("XpKristal"));
                m.SetColor("_BaseColor", Renk(0.80f, 0.42f, 0.08f));
                m.SetColor("_YanRenk", Renk(0.55f, 0.24f, 0.04f));
                m.SetColor("_EmissionColor", Renk(1.35f, 0.72f, 0.16f));
                m.SetColor("_KenarRenk", Renk(1.5f, 1.15f, 0.55f));
            });
            Material xpHale = OrmanMat("XpHale", "Glowbite/SoftDisc", m =>
            {
                m.CopyPropertiesFromMaterial(LabMat("FenerHale"));
                m.SetColor("_BaseColor", Renk(1.45f, 0.78f, 0.20f, 0.34f));
            });
            Material xpIz = OrmanMat("XpIz", "Universal Render Pipeline/Particles/Unlit", m =>
            {
                m.CopyPropertiesFromMaterial(AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Savas06/MatSavas06_XpIz.mat"));
                m.SetColor("_BaseColor", Renk(1.6f, 1.0f, 0.38f));
            });
            Yaz(Tek<SavasVfxYoneticisi>(), ("xpKristalMat", xp), ("xpIsiltiMat", xpHale), ("xpIzMat", xpIz));

            var oyun = Tek<Savas3DOyunKontrolcu>();
            Yaz(oyun, ("bossKabukMat", null));
            Sprite[] amblem = AmblemleriCiz();
            var os = new SerializedObject(oyun);
            SerializedProperty ap = os.FindProperty("sinifAmblemleri");
            ap.arraySize = amblem.Length;
            for (int i = 0; i < amblem.Length; i++) ap.GetArrayElementAtIndex(i).objectReferenceValue = amblem[i];
            ((Image)os.FindProperty("avatarGorsel").objectReferenceValue).sprite = amblem[0];
            os.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor("ORMAN butunluk: " + kahraman.Length + " karakter, Tokmak, kasa, XP ve amblem baglandi");
        }

        private static Material LabMat(string ad)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(Kok + "Materials/Lab_" + ad + ".mat");
            if (m == null) throw new InvalidOperationException("Lab_" + ad + " yok");
            return m;
        }

        // ---------------------------------------------------------------- Poz: KayKit kliplerini okuma ve birleştirme

        private sealed class Poz
        {
            public Quaternion[] Don;
            public Vector3 Kalca;
            public Poz Kopya() => new Poz { Don = (Quaternion[])Don.Clone(), Kalca = Kalca };
        }

        /// <summary>Klip okuyucu iskelet. Kemik sırası ebeveynden çocuğadır.</summary>
        private sealed class Iskelet : IDisposable
        {
            public readonly GameObject Go;
            public readonly Transform[] Kemik;
            public readonly string[] Yol;
            private readonly int[] _ata;
            private readonly Quaternion[] _bag;
            private readonly Dictionary<string, int> _no = new Dictionary<string, int>();
            private readonly Dictionary<string, AnimationClip> _klip = new Dictionary<string, AnimationClip>();

            public Iskelet()
            {
                Go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(KayKitKarakter + "Ranger.fbx"));
                Go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Kemik = Go.transform.Find("Rig_Medium").GetComponentsInChildren<Transform>(true);
                Yol = Kemik.Select(k => AnimationUtility.CalculateTransformPath(k, Go.transform)).ToArray();
                for (int i = 0; i < Kemik.Length; i++) _no[Kemik[i].name] = i;
                _ata = Kemik.Select(k => Array.IndexOf(Kemik, k.parent)).ToArray();
                _bag = Kemik.Select(k => k.rotation).ToArray();
            }

            public int No(string ad) => _no[ad];

            public AnimationClip Klip(string dosyaVeAd)
            {
                if (_klip.TryGetValue(dosyaVeAd, out AnimationClip c)) return c;
                string[] p = dosyaVeAd.Split('/');
                c = AssetDatabase.LoadAllAssetsAtPath(KayKitKlip + p[0] + ".fbx").OfType<AnimationClip>().First(x => x.name == p[1]);
                return _klip[dosyaVeAd] = c;
            }

            public Poz Oku(string klip, float t)
            {
                AnimationClip c = Klip(klip);
                c.SampleAnimation(Go, Mathf.Clamp(t, 0f, c.length));
                return new Poz { Don = Kemik.Select(k => k.localRotation).ToArray(), Kalca = Kemik[No("hips")].localPosition };
            }

            public Quaternion[] Model(Poz p)
            {
                var m = new Quaternion[p.Don.Length];
                for (int i = 0; i < m.Length; i++) m[i] = _ata[i] < 0 ? p.Don[i] : m[_ata[i]] * p.Don[i];
                return m;
            }

            /// <summary>Alt gövde <paramref name="alt"/>'tan, göğüs yönü ve kollar <paramref name="ust"/>'ten.</summary>
            public Poz UstGiydir(Poz alt, Poz ust, float gogusPay, float basPay)
            {
                Poz s = alt.Kopya();
                Quaternion[] a = Model(alt), u = Model(ust);
                int omurga = No("spine"), gogus = No("chest"), bas = No("head");
                Quaternion g = Quaternion.Slerp(a[gogus], u[gogus], gogusPay);
                s.Don[gogus] = Quaternion.Inverse(a[omurga]) * g;
                foreach (string k in UstKemik) if (k != "head") s.Don[No(k)] = ust.Don[No(k)];
                s.Don[bas] = Quaternion.Inverse(g) * Quaternion.Slerp(a[bas], u[bas], basPay);
                return s;
            }

            /// <summary>Sol-sağ ayna: her kemiğin bağ pozundan sapması X düzleminde yansıtılıp eşine verilir.</summary>
            public Poz Ayna(Poz p)
            {
                Quaternion[] m = Model(p), y = new Quaternion[m.Length];
                for (int i = 0; i < m.Length; i++)
                {
                    string ad = Kemik[i].name;
                    string es = ad.EndsWith(".l") ? ad.Substring(0, ad.Length - 2) + ".r" : ad.EndsWith(".r") ? ad.Substring(0, ad.Length - 2) + ".l" : ad;
                    int j = No(es);
                    Quaternion d = m[j] * Quaternion.Inverse(_bag[j]);
                    y[i] = new Quaternion(d.x, -d.y, -d.z, d.w) * _bag[i];
                }
                var s = new Poz { Don = new Quaternion[m.Length], Kalca = new Vector3(-p.Kalca.x, p.Kalca.y, p.Kalca.z) };
                for (int i = 0; i < m.Length; i++) s.Don[i] = _ata[i] < 0 ? y[i] : Quaternion.Inverse(y[_ata[i]]) * y[i];
                return s;
            }

            public static Poz Karistir(Poz a, Poz b, float u)
            {
                Poz s = a.Kopya();
                for (int i = 0; i < s.Don.Length; i++) s.Don[i] = Quaternion.Slerp(a.Don[i], b.Don[i], u);
                s.Kalca = Vector3.Lerp(a.Kalca, b.Kalca, u);
                return s;
            }

            /// <summary>
            /// Zaman haritası: her durak (oyun saniyesi, klip, klip saniyesi). Aynı klipte iki durak arası o klip akar;
            /// klip değişirse iki poz yumuşakça karışır. Temas ve tutma anları böylece oyunun sabit zamanına oturur.
            /// </summary>
            public Poz Harita((float t, string klip, float k)[] d, float t)
            {
                for (int i = 1; i < d.Length; i++)
                {
                    if (t > d[i].t && i < d.Length - 1) continue;
                    float u = Mathf.InverseLerp(d[i - 1].t, d[i].t, t);
                    if (d[i].klip == d[i - 1].klip) return Oku(d[i].klip, Mathf.Lerp(d[i - 1].k, d[i].k, u));
                    return Karistir(Oku(d[i - 1].klip, d[i - 1].k), Oku(d[i].klip, d[i].k), Mathf.SmoothStep(0f, 1f, u));
                }
                return Oku(d[0].klip, d[0].k);
            }

            public AnimationClip Yaz(string ad, float sure, bool dongu, float fps, Func<float, Poz> al)
            {
                int n = Mathf.Max(2, Mathf.RoundToInt(sure * fps));
                var poz = new Poz[n + 1];
                for (int i = 0; i <= n; i++) poz[i] = al(sure * i / n);
                if (dongu) poz[n] = poz[0];
                var klip = new AnimationClip { name = ad, frameRate = 30f };
                var bag = new List<EditorCurveBinding>();
                var egri = new List<AnimationCurve>();
                string[] eksen = { "x", "y", "z", "w" };
                for (int k = 1; k < Kemik.Length; k++)
                {
                    var q = new Quaternion[n + 1];
                    for (int i = 0; i <= n; i++)
                    {
                        q[i] = poz[i].Don[k].normalized;
                        if (i > 0 && Quaternion.Dot(q[i], q[i - 1]) < 0f) q[i] = new Quaternion(-q[i].x, -q[i].y, -q[i].z, -q[i].w);
                    }
                    bool sabit = q.All(x => Quaternion.Angle(x, q[0]) < 0.05f);
                    for (int e = 0; e < 4; e++)
                    {
                        bag.Add(EditorCurveBinding.FloatCurve(Yol[k], typeof(Transform), "m_LocalRotation." + eksen[e]));
                        egri.Add(Egri(sabit ? new[] { q[0][e], q[0][e] } : q.Select(x => x[e]).ToArray(), sure, dongu));
                    }
                }
                int kalca = No("hips");
                for (int e = 0; e < 3; e++)
                {
                    bag.Add(EditorCurveBinding.FloatCurve(Yol[kalca], typeof(Transform), "m_LocalPosition." + eksen[e]));
                    egri.Add(Egri(poz.Select(p => p.Kalca[e]).ToArray(), sure, dongu));
                }
                AnimationUtility.SetEditorCurves(klip, bag.ToArray(), egri.ToArray());
                AnimationClipSettings a = AnimationUtility.GetAnimationClipSettings(klip);
                a.loopTime = dongu;
                AnimationUtility.SetAnimationClipSettings(klip, a);
                return klip;
            }

            // Eğim komşu iki anahtardan; döngüde uçlar birbirine bağlanır, dikiş yeri tekleme yapmaz.
            private static AnimationCurve Egri(float[] v, float sure, bool dongu)
            {
                int n = v.Length - 1;
                float dt = sure / n;
                var k = new Keyframe[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    float once = i > 0 ? v[i - 1] : dongu ? v[n - 1] : v[i], sonra = i < n ? v[i + 1] : dongu ? v[1] : v[i];
                    float egim = i > 0 && i < n || dongu ? (sonra - once) / (2f * dt) : (sonra - once) / dt;
                    // Tepe noktasında eğim sıfırlanır: tutma anında poz taşmaz.
                    if ((v[i] - once) * (sonra - v[i]) <= 0f) egim = 0f;
                    k[i] = new Keyframe(dt * i, v[i], egim, egim);
                }
                return new AnimationCurve(k);
            }

            public void Dispose() => Object.DestroyImmediate(Go);
        }

        // ---------------------------------------------------------------- Karakterler

        private sealed class KahramanTarifi
        {
            public SilahTuru Silah;
            public string Ad, Model, SilahModel, SilahDoku, Durus, KosuKlip;
            public float DurusBas, DurusSon, DurusSure, GogusPay, BasPay;
            public Vector3 SilahDonus, Uc;
            /// <summary>Gövdeye katılmayan KayKit parçaları (adın sonu).</summary>
            public string[] Gizle = Array.Empty<string>();
            public Dictionary<string, (float t, string klip, float k)[]> Vurus = new Dictionary<string, (float, string, float)[]>();
        }

        private static KahramanTarifi[] Tarifler()
        {
            const string M = "CombatMelee/", R = "CombatRanged/";
            return new[]
            {
                new KahramanTarifi
                {
                    Silah = SilahTuru.IgneTufegi, Ad = "Korucu", Model = "Ranger", SilahModel = "crossbow_2handed", SilahDoku = "Rogue",
                    Durus = R + "Ranged_2H_Aiming", DurusBas = 0.27f, DurusSon = 1.60f, DurusSure = 1.8f, KosuKlip = "MovementBasic/Running_A", GogusPay = 0.85f, BasPay = 0.7f,
                    SilahDonus = new Vector3(0f, -90f, 0f), Uc = new Vector3(0f, 0.09f, 1.24f),
                    Vurus =
                    {
                        // Olay anında geri tepme başlar.
                        ["Shoot"] = new[] { (0f, R + "Ranged_2H_Shoot", 0.27f), (0.035f, R + "Ranged_2H_Shoot", 0.34f), (0.09f, R + "Ranged_2H_Shoot", 0.40f), (0.40f, R + "Ranged_2H_Shoot", 0.62f) }
                    }
                },
                new KahramanTarifi
                {
                    Silah = SilahTuru.TohumAsasi, Ad = "Buyucu", Model = "Mage", SilahModel = "staff", SilahDoku = "Mage",
                    Durus = R + "Ranged_Magic_Spellcasting", DurusBas = 0f, DurusSon = 0.6667f, DurusSure = 2.0f, KosuKlip = "MovementBasic/Running_A", GogusPay = 0.5f, BasPay = 0.5f,
                    Uc = new Vector3(-0.04f, 1.12f, 0f),
                    Vurus =
                    {
                        ["Shoot"] = new[] { (0f, R + "Ranged_Magic_Shoot", 0.17f), (0.05f, R + "Ranged_Magic_Shoot", 0.28f), (0.13f, R + "Ranged_Magic_Shoot", 0.34f), (0.22f, R + "Ranged_Magic_Shoot", 0.42f), (0.40f, R + "Ranged_Magic_Spellcasting", 0f) }
                    }
                },
                new KahramanTarifi
                {
                    Silah = SilahTuru.KokCekici, Ad = "Barbar", Model = "Knight", SilahModel = "axe_2handed", SilahDoku = "Barbarian",
                    Durus = M + "Melee_2H_Idle", DurusBas = 0f, DurusSon = 1.0667f, DurusSure = 1.7f, KosuKlip = "MovementBasic/Running_A", GogusPay = 0.6f, BasPay = 0.5f,
                    Uc = new Vector3(0f, 0.95f, 0f),
                    Vurus =
                    {
                        // 110 ms hazırlık, 180 ms temas, 215 ms'ye kadar tutma (simülasyonun sabit zamanı).
                        ["Hammer"] = new[] { (0f, M + "Melee_2H_Attack_Chop", 0.10f), (0.11f, M + "Melee_2H_Attack_Chop", 0.62f), (0.18f, M + "Melee_2H_Attack_Chop", 0.87f), (0.215f, M + "Melee_2H_Attack_Chop", 0.88f), (0.355f, M + "Melee_2H_Attack_Chop", 1.13f), (0.59f, M + "Melee_2H_Attack_Chop", 1.60f) },
                        ["TwinStrike"] = new[] { (0f, M + "Melee_2H_Attack_Slice", 0.07f), (0.11f, M + "Melee_2H_Attack_Slice", 0.33f), (0.18f, M + "Melee_2H_Attack_Slice", 0.45f), (0.215f, M + "Melee_2H_Attack_Slice", 0.48f), (0.35f, M + "Melee_2H_Attack_Chop", 0.62f), (0.43f, M + "Melee_2H_Attack_Chop", 0.87f), (0.465f, M + "Melee_2H_Attack_Chop", 0.88f), (0.62f, M + "Melee_2H_Attack_Chop", 1.18f), (0.80f, M + "Melee_2H_Attack_Chop", 1.60f) }
                    }
                },
                new KahramanTarifi
                {
                    Silah = SilahTuru.IsikEldiveni, Ad = "Cevik", Model = "Barbarian", Gizle = new[] { "BearHat" },
                    Durus = M + "Melee_Unarmed_Idle", DurusBas = 0f, DurusSon = 1.0667f, DurusSure = 1.3f, KosuKlip = "MovementBasic/Running_A", GogusPay = 0.35f, BasPay = 0.6f,
                    Vurus =
                    {
                        // Yumruk olay anında başlar, ilk 50 ms'de temasa varır.
                        ["Shoot"] = new[] { (0f, M + "Melee_Unarmed_Attack_Punch_A", 0.37f), (0.05f, M + "Melee_Unarmed_Attack_Punch_A", 0.50f), (0.12f, M + "Melee_Unarmed_Attack_Punch_A", 0.55f), (0.40f, M + "Melee_Unarmed_Attack_Punch_A", 1.10f) },
                        ["Hammer"] = new[] { (0f, M + "Melee_1H_Attack_Chop", 0.33f), (0.12f, M + "Melee_1H_Attack_Chop", 0.52f), (0.17f, M + "Melee_1H_Attack_Chop", 0.62f), (0.25f, M + "Melee_1H_Attack_Chop", 0.68f), (0.40f, M + "Melee_1H_Attack_Chop", 0.80f), (0.59f, M + "Melee_Unarmed_Idle", 0f) }
                    }
                }
            };
        }

        private static GameObject[] KahramanlariUret()
        {
            string kapYolu = OrmanKok + "Meshes/OrmanKahramanlar.asset";
            GorselLabMeshler kap = MeshKabiAc(kapYolu);
            foreach (Object eski in AssetDatabase.LoadAllAssetsAtPath(kapYolu)) if (eski is AnimationClip) Object.DestroyImmediate(eski, true);
            if (!AssetDatabase.IsValidFolder(OrmanKok + "Animations")) AssetDatabase.CreateFolder(OrmanKok.TrimEnd('/'), "Animations");

            using var isk = new Iskelet();
            AnimationClip Ekle(AnimationClip c) { AssetDatabase.AddObjectToAsset(c, kap); return c; }

            string maskeYolu = OrmanKok + "Animations/Maske_KahramanUst.mask";
            var maske = AssetDatabase.LoadAssetAtPath<AvatarMask>(maskeYolu);
            if (maske == null) { maske = new AvatarMask(); AssetDatabase.CreateAsset(maske, maskeYolu); }
            maske.transformCount = isk.Kemik.Length + 1;
            maske.SetTransformPath(0, "");
            maske.SetTransformActive(0, false);
            for (int i = 0; i < isk.Kemik.Length; i++)
            {
                maske.SetTransformPath(i + 1, isk.Yol[i]);
                maske.SetTransformActive(i + 1, isk.Yol[i].Contains("/spine"));
            }
            EditorUtility.SetDirty(maske);

            AnimationClip zafer = Ekle(isk.Yaz("Victory", Mira3DKontrolcu.VictorySuresi, false, 20f, t => isk.Oku("Simulation/Cheering", t * 1.667f / Mira3DKontrolcu.VictorySuresi)));
            AnimationClip dusme = Ekle(isk.Yaz("Down", Mira3DKontrolcu.DownSuresi, false, 24f, t => isk.Oku("General/Death_A", t * 0.8f / Mira3DKontrolcu.DownSuresi)));

            var sonuc = new List<GameObject>();
            foreach (KahramanTarifi k in Tarifler())
            {
                Poz durus = isk.Oku(k.Durus, k.DurusBas);
                var klip = new Dictionary<string, AnimationClip>
                {
                    ["Victory"] = zafer,
                    ["Down"] = dusme,
                    ["Idle"] = Ekle(isk.Yaz(k.Ad + "_Idle", k.DurusSure, true, 10f, t => isk.Oku(k.Durus, Mathf.Lerp(k.DurusBas, k.DurusSon, t / k.DurusSure)))),
                    ["Walk"] = Ekle(isk.Yaz(k.Ad + "_Walk", 1.0667f, true, 20f, t => isk.UstGiydir(isk.Oku("MovementBasic/Walking_B", t), durus, k.GogusPay, k.BasPay))),
                    ["Run"] = Ekle(isk.Yaz(k.Ad + "_Run", 0.80f, true, 30f, t => isk.UstGiydir(isk.Oku(k.KosuKlip, t), durus, k.GogusPay, k.BasPay)))
                };
                // Darbe: gövde KayKit'ten savrulur, silah elde kalır.
                (float, string, float)[] darbe = { (0f, "General/Hit_A", 0.02f), (0.05f, "General/Hit_A", 0.12f), (0.16f, "General/Hit_A", 0.27f), (0.35f, "General/Hit_A", 0.64f) };
                klip["Hit"] = Ekle(isk.Yaz(k.Ad + "_Hit", Mira3DKontrolcu.HitSuresi, false, 30f, t => isk.UstGiydir(isk.Harita(darbe, t), durus, 0.25f, 0.2f)));
                foreach (var v in k.Vurus)
                {
                    float sure = v.Key == "Hammer" ? Mira3DKontrolcu.HammerSuresi : v.Key == "TwinStrike" ? Mira3DKontrolcu.TwinStrikeSuresi : Mira3DKontrolcu.ShootSuresi;
                    // 60 fps: 35 ms'lik tutma penceresi anahtarlar arasında erimez.
                    klip[v.Key] = Ekle(isk.Yaz(k.Ad + "_" + v.Key, sure, false, 60f, t => isk.Harita(v.Value, t)));
                }
                if (k.Silah == SilahTuru.IsikEldiveni)
                {
                    klip["ShootSol"] = Ekle(isk.Yaz(k.Ad + "_ShootSol", Mira3DKontrolcu.ShootSuresi, false, 60f, t =>
                    {
                        // Ayaklar duruşta kalır; yalnız göğüs ve kollar aynalanır. Sonda duruşa döner.
                        Poz sol = isk.UstGiydir(durus, isk.Ayna(isk.Harita(k.Vurus["Shoot"], t)), 1f, 0.6f);
                        return Iskelet.Karistir(sol, durus, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.14f, 0.40f, t)));
                    }));
                }
                sonuc.Add(KahramanPrefab(k, kap, DenetleyiciKur(k.Ad, klip, maske)));
            }
            EditorUtility.SetDirty(kap);
            AssetDatabase.SaveAssets();
            return sonuc.ToArray();
        }

        private static AnimatorController DenetleyiciKur(string ad, Dictionary<string, AnimationClip> klip, AvatarMask maske)
        {
            string yol = OrmanKok + "Animations/AC_" + ad + ".controller";
            AssetDatabase.DeleteAsset(yol);
            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(yol);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter(new AnimatorControllerParameter { name = "KosuYonu", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });

            AnimatorStateMachine taban = ac.layers[0].stateMachine;
            AnimatorState yuru = ac.CreateBlendTreeInController("Locomotion", out BlendTree agac, 0);
            agac.blendParameter = "Speed";
            agac.useAutomaticThresholds = false;
            agac.AddChild(klip["Idle"], 0f);
            agac.AddChild(klip["Walk"], 0.5f);
            agac.AddChild(klip["Run"], 1f);
            yuru.speedParameterActive = true;
            yuru.speedParameter = "KosuYonu";
            taban.defaultState = yuru;

            ac.AddLayer(new AnimatorControllerLayer { name = "UstGovde", defaultWeight = 1f, avatarMask = maske, blendingMode = AnimatorLayerBlendingMode.Override, stateMachine = new AnimatorStateMachine { name = "UstGovde", hideFlags = HideFlags.HideInHierarchy } });
            AnimatorStateMachine ust = ac.layers[1].stateMachine;
            AssetDatabase.AddObjectToAsset(ust, ac);
            AnimatorState bos = ust.AddState("Bos");
            ust.defaultState = bos;

            foreach (string s in new[] { "Hammer", "TwinStrike", "Shoot", "ShootSol", "Hit", "Victory", "Down" })
            {
                if (!klip.TryGetValue(s, out AnimationClip c)) continue;
                AnimatorState t = taban.AddState(s);
                t.motion = c;
                if (s != "Down") Gecis(t, yuru, 0.96f, 0.08f);
                if (s == "Victory" || s == "Down") continue;
                AnimatorState u = ust.AddState(s);
                u.motion = c;
                Gecis(u, bos, 0.9f, 0.12f);
            }
            EditorUtility.SetDirty(ac);
            return ac;
        }

        private static void Gecis(AnimatorState bas, AnimatorState son, float cikis, float sure)
        {
            AnimatorStateTransition g = bas.AddTransition(son);
            g.hasExitTime = true;
            g.exitTime = cikis;
            g.hasFixedDuration = true;
            g.duration = sure;
        }

        /// <summary>KayKit paletini Glowbite'ın mat ışığında gösterir; isabet ve dokunulmazlık parlamasını taşır.</summary>
        private static Material KahramanMat(string model, Texture doku = null)
        {
            if (doku == null) doku = AssetDatabase.LoadAssetAtPath<GameObject>(KayKitKarakter + model + ".fbx").GetComponentInChildren<Renderer>().sharedMaterial.mainTexture;
            if (doku == null) throw new InvalidOperationException("KayKit dokusu yok: " + model);
            return OrmanMat("Kahraman_" + model, "Glowbite/MatLowPoly", m =>
            {
                m.SetTexture("_BaseMap", doku);
                m.SetColor("_BaseColor", Renk(0.92f, 0.88f, 0.84f));
                m.SetFloat("_Doygunluk", 0.92f);
                m.SetFloat("_TekRenk", 0f);
                m.SetFloat("_Smoothness", 0.16f);
                m.SetFloat("_LosTaban", 0.10f);
                m.SetColor("_EmissionColor", Color.black);
            });
        }

        private static GameObject KahramanPrefab(KahramanTarifi k, GorselLabMeshler kap, AnimatorController ac)
        {
            GameObject go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(KayKitKarakter + k.Model + ".fbx"));
            try
            {
                go.name = "PF_Kahraman_" + k.Ad;
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                foreach (SkinnedMeshRenderer s in go.GetComponentsInChildren<SkinnedMeshRenderer>())
                    if (k.Gizle.Any(x => s.name.EndsWith(x))) Object.DestroyImmediate(s.gameObject);
                Mesh govde = GovdeBirlestir(go, "Kahraman_" + k.Ad, out Transform[] kemik);
                foreach (SkinnedMeshRenderer s in go.GetComponentsInChildren<SkinnedMeshRenderer>()) Object.DestroyImmediate(s.gameObject);
                Dictionary<string, Transform> b = go.GetComponentsInChildren<Transform>().Where(t => t != go.transform).ToDictionary(t => t.name);
                Texture2D dovme = null;
                if (k.Silah == SilahTuru.IsikEldiveni) govde = YumrukcuGovdesi(govde, kemik, b, out dovme);
                AssetDatabase.AddObjectToAsset(govde, kap);

                var r = new GameObject("Govde").AddComponent<SkinnedMeshRenderer>();
                r.transform.SetParent(go.transform, false);
                r.sharedMesh = govde;
                r.bones = kemik;
                r.rootBone = b["hips"];
                r.sharedMaterial = dovme != null ? KahramanMat(k.Model + "Dovmeli", dovme) : KahramanMat(k.Model);
                r.localBounds = new Bounds(new Vector3(0f, 0.6f, 0f), new Vector3(3f, 3.2f, 3f));
                r.quality = SkinQuality.Bone2;

                Transform uc = null, isikSag = null, isikSol = null, haleSag = null, haleSol = null;
                Material cekirdek = LabMat("JeneratorCekirdek"), pirinc = LabMat("FenerPirinc"), hale = OrmanMat("KahramanHale", "Glowbite/SoftDisc", m =>
                {
                    m.CopyPropertiesFromMaterial(LabMat("FenerHale"));
                    m.SetColor("_BaseColor", Renk(1.45f, 0.86f, 0.28f, 0.36f));
                });
                Mesh Kayit(Mesh m) { AssetDatabase.AddObjectToAsset(m, kap); return m; }
                Transform Hale_(Transform ust, Vector3 yerel, float cap)
                {
                    Parilti(ust, "Hale", hale, ust.TransformPoint(yerel), cap);
                    return ust.Find("Hale");
                }

                if (k.SilahModel != null)
                {
                    var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(KayKitSilah + k.SilahModel + ".fbx");
                    Mesh sm = Object.Instantiate(fbx.GetComponentInChildren<MeshFilter>().sharedMesh);
                    sm.name = "Silah_" + k.Ad;
                    Kayit(sm);
                    Transform s = Parca(b["handslot.r"], "Silah", sm, KahramanMat(k.SilahDoku), Vector3.zero, Quaternion.identity, Vector3.one).transform;
                    s.localPosition = Vector3.zero;
                    s.localRotation = Quaternion.Euler(k.SilahDonus);
                    uc = new GameObject("Uc").transform;
                    uc.SetParent(s, false);
                    uc.localPosition = k.Uc;
                    if (k.Silah == SilahTuru.IgneTufegi)
                    {
                        // Tatar yayının ucundaki fener: pirinç başlık, içinde sıcak mercek.
                        Quaternion ileri = Quaternion.Euler(90f, 0f, 0f);
                        void Koy_(string ad, Mesh m, Material mt, float z, bool golge)
                        {
                            Transform p = Parca(s, ad, Kayit(m), mt, Vector3.zero, Quaternion.identity, Vector3.one, golge).transform;
                            p.localPosition = new Vector3(0f, 0.09f, z);
                            p.localRotation = ileri;
                            if (ad == "Mercek") isikSag = p;
                        }
                        Koy_("FenerBaslik", MeshKaydet("FenerBaslik", Prizma(8, 0.06f, 0.125f, 0.17f)), pirinc, 1.00f, true);
                        Koy_("FenerAgiz", Halka("FenerAgiz", 0.14f, 0.10f, 0.045f), pirinc, 1.16f, false);
                        Koy_("Mercek", MeshKaydet("Mercek", Prizma(8, 0.10f, 0.075f, 0.03f)), cekirdek, 1.17f, false);
                        haleSag = Hale_(uc, Vector3.zero, 0.55f);
                    }
                    else if (k.Silah == SilahTuru.TohumAsasi) haleSag = Hale_(uc, Vector3.zero, 0.60f);
                }
                if (k.Silah == SilahTuru.IsikEldiveni)
                {
                    const float Bilek = 0.78f;
                    Mesh isikMesh = Kayit(EldivenIsigi(Bilek));
                    foreach (string y in new[] { "r", "l" })
                    {
                        (Vector3 kok, Quaternion yon) = EldivenEkseni(b, y);
                        Transform isik = Parca(b["hand." + y], "EldivenIsigi", isikMesh, cekirdek, kok + yon * Vector3.up * Bilek, yon, Vector3.one, false).transform;
                        Transform h = Hale_(b["hand." + y], b["hand." + y].InverseTransformPoint(kok + yon * Vector3.up * 0.90f), 0.66f);
                        if (y == "r") { isikSag = isik; haleSag = h; } else { isikSol = isik; haleSol = h; }
                    }
                    uc = b["handslot.r"];
                }

                var an = go.GetComponent<Animator>();
                if (an == null) an = go.AddComponent<Animator>();
                an.runtimeAnimatorController = ac;
                an.applyRootMotion = false;
                an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var g = go.AddComponent<KahramanGorunumu>();
                Yaz(g, ("silah", (int)k.Silah), ("animator", an), ("kalca", b["hips"]), ("omurga", b["spine"]), ("ayakSol", b["toes.l"]), ("ayakSag", b["toes.r"]),
                    ("uc", uc), ("isikSag", isikSag), ("isikSol", isikSol), ("haleSag", haleSag), ("haleSol", haleSol),
                    ("walkAyakHizi", 1.25f * KahramanOlcek), ("runAyakHizi", 3.4f * KahramanOlcek), ("solBasisFazi", 0.11f));
                go.transform.localScale = Vector3.one * KahramanOlcek;
                Rapor($"ORMAN kahraman {k.Ad}: {Ucgen(govde)} ucgen, {kemik.Length} kemik");
                return PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/" + go.name + ".prefab");
            }
            finally { Object.DestroyImmediate(go); }
        }

        /// <summary>Kafa, kol, pelerin gibi ayrı parçaları tek kemikli mesh yapar: karakter tek çizimdir.</summary>
        private static Mesh GovdeBirlestir(GameObject go, string ad, out Transform[] kemikler)
        {
            var kemik = new List<Transform>();
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var w = new List<BoneWeight>();
            var t = new List<int>();
            foreach (SkinnedMeshRenderer s in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                Mesh m = s.sharedMesh;
                int taban = v.Count;
                int[] no = s.bones.Select(b =>
                {
                    int i = kemik.IndexOf(b);
                    if (i < 0) { i = kemik.Count; kemik.Add(b); }
                    return i;
                }).ToArray();
                Matrix4x4 d = s.transform.localToWorldMatrix;
                v.AddRange(m.vertices.Select(p => d.MultiplyPoint3x4(p)));
                n.AddRange(m.normals.Select(p => d.MultiplyVector(p).normalized));
                uv.AddRange(m.uv);
                w.AddRange(m.boneWeights.Select(x =>
                {
                    x.boneIndex0 = no[x.boneIndex0]; x.boneIndex1 = no[x.boneIndex1]; x.boneIndex2 = no[x.boneIndex2]; x.boneIndex3 = no[x.boneIndex3];
                    return x;
                }));
                t.AddRange(m.triangles.Select(i => i + taban));
            }
            var g = new Mesh { name = ad, indexFormat = IndexFormat.UInt16 };
            g.SetVertices(v);
            g.SetNormals(n);
            g.SetUVs(0, uv);
            g.boneWeights = w.ToArray();
            g.bindposes = kemik.Select(b => b.worldToLocalMatrix).ToArray();
            g.SetTriangles(t, 0);
            g.RecalculateBounds();
            MeshUtility.Optimize(g);
            MeshUtility.SetMeshCompression(g, ModelImporterMeshCompression.Low);
            kemikler = kemik.ToArray();
            return g;
        }

        // ---------------------------------------------------------------- Tokmak

        private static GameObject TokmakUret()
        {
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanTokmak.asset");
            GameObject go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Glowbite/Prefabs3D/Savas06/PF_Tokmak_V2.prefab"));
            try
            {
                go.name = "PF_Tokmak_Orman";
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                go.transform.localScale = Vector3.one;
                var r = go.GetComponentInChildren<SkinnedMeshRenderer>();
                Mesh ham = r.sharedMesh;
                var poz = new Mesh();
                r.BakeMesh(poz, true);
                Matrix4x4 d = r.transform.localToWorldMatrix;
                Vector3[] yer = poz.vertices.Select(p => d.MultiplyPoint3x4(p)).ToArray(), nor = poz.normals.Select(p => d.MultiplyVector(p).normalized).ToArray();
                Object.DestroyImmediate(poz);

                // Doku renk paletidir: damar için sırtın üstten izdüşümü ikinci UV olur. Aşağı bakan ve alçak yüzler boş köşeye gider.
                float xz = Mathf.Max(yer.Max(p => Mathf.Abs(p.x)), yer.Max(p => Mathf.Abs(p.z))) * 2.1f, tepeY = yer.Max(p => p.y);
                int[] hamT = ham.triangles;
                var sira = new Dictionary<(int, bool), int>();
                var kaynak = new List<int>();
                var uv2 = new List<Vector2>();
                var t = new List<int>();
                for (int i = 0; i < hamT.Length; i += 3)
                {
                    bool sirt = (nor[hamT[i]] + nor[hamT[i + 1]] + nor[hamT[i + 2]]).y > 0.06f && (yer[hamT[i]].y + yer[hamT[i + 1]].y + yer[hamT[i + 2]].y) / 3f > tepeY * 0.40f;
                    for (int j = 0; j < 3; j++)
                    {
                        int k = hamT[i + j];
                        if (!sira.TryGetValue((k, sirt), out int yeni))
                        {
                            yeni = kaynak.Count;
                            sira[(k, sirt)] = yeni;
                            kaynak.Add(k);
                            uv2.Add(sirt ? new Vector2(yer[k].x / xz + 0.5f, yer[k].z / xz + 0.5f) : new Vector2(0.004f, 0.004f));
                        }
                        t.Add(yeni);
                    }
                }
                string damarYolu = OrmanKok + "Textures/T_Damar_Tokmak.png";
                float tepe = DamarCiz(damarYolu, kaynak.Select(i => yer[i]).ToArray(), kaynak.Select(i => nor[i]).ToArray(), uv2.ToArray(), t.ToArray(), 4.1f, out float yaricap);

                Vector3[] hv = ham.vertices, hn = ham.normals;
                Vector2[] hu = ham.uv;
                BoneWeight[] hw = ham.boneWeights;
                var mesh = new Mesh { name = "Tokmak_Orman" };
                mesh.SetVertices(kaynak.Select(i => hv[i]).ToList());
                mesh.SetNormals(kaynak.Select(i => hn[i]).ToList());
                mesh.SetUVs(0, kaynak.Select(i => hu[i]).ToList());
                mesh.SetUVs(1, uv2);
                mesh.boneWeights = kaynak.Select(i => hw[i]).ToArray();
                mesh.bindposes = ham.bindposes;
                mesh.SetTriangles(t, 0);
                mesh.RecalculateBounds();
                MeshUtility.Optimize(mesh);
                AssetDatabase.AddObjectToAsset(mesh, kap);

                Material eski = r.sharedMaterial;
                Material kitin = OrmanMat("Kitin_Tokmak", "Glowbite/GorselLabKitin", m =>
                {
                    KitinAyarla(m, AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_Kitin_Kabuk.mat"), false);
                    // Kopya özellik tablosunu kaynağınkiyle değiştirir; shader yeniden bağlanmazsa _DamarUV2 yazılmaz ve damar kaybolur.
                    Shader s = m.shader;
                    m.shader = Shader.Find("Universal Render Pipeline/Lit");
                    m.shader = s;
                    m.SetTexture("_BaseMap", eski.GetTexture("_BaseMap"));
                    m.SetTexture("_EmissionMap", null);
                    m.SetTexture("_DamarMap", AssetDatabase.LoadAssetAtPath<Texture2D>(damarYolu));
                    m.SetFloat("_DamarUV2", 1f);
                    m.SetFloat("_PaletGozu", 1f);
                    // Sürüden ayrılan iki ton: mor kabuk kenarı, içinde közlenen amber damar.
                    m.SetColor("_DamarRenk", Renk(1.30f, 0.50f, 0.12f));
                    m.SetColor("_UyariRenk", Renk(1.50f, 0.20f, 0.10f));
                    m.SetFloat("_DamarGuc", 0.95f);
                    m.SetColor("_KenarRenk", Renk(0.46f, 0.18f, 0.72f));
                    m.SetFloat("_KenarGuc", 1.0f);
                    m.SetFloat("_Smoothness", 0.38f);
                    m.SetColor("_GozRenk", Renk(1.35f, 0.58f, 0.13f));
                });
                if (kitin.GetFloat("_DamarUV2") < 0.5f) throw new InvalidOperationException("Damar UV2 yazilmadi: " + kitin.name);
                r.sharedMesh = mesh;
                r.sharedMaterials = Enumerable.Repeat(kitin, r.sharedMaterials.Length).ToArray();

                var k3 = go.GetComponent<Dusman3DKontrolcu>();
                k3.damarli = true;
                k3.kabukTepe = tepe;
                k3.kabukYaricap = yaricap;
                go.transform.localScale = Vector3.one * (2.35f * BossBocekGorunumu.OlcekCarpani);
                k3.temelOlcek = go.transform.localScale;
                EditorUtility.SetDirty(kap);
                Rapor($"ORMAN Tokmak: {t.Count / 3} ucgen, tepe {tepe:0.00}, yaricap {yaricap:0.00}");
                return PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/PF_Tokmak_Orman.prefab");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // ---------------------------------------------------------------- Patlayan kasa: KayKit fıçısı

        private static GameObject KasaUret()
        {
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanKasa.asset");
            var go = new GameObject("PF_Kasa_Orman");
            try
            {
                Texture doku = null;
                Mesh Al(string model)
                {
                    var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Zindan + model + ".fbx");
                    MeshFilter f = fbx.GetComponentInChildren<MeshFilter>();
                    doku = f.GetComponent<Renderer>().sharedMaterial.mainTexture;
                    Mesh m = Object.Instantiate(f.sharedMesh);
                    m.name = "Kasa_" + model;
                    AssetDatabase.AddObjectToAsset(m, kap);
                    return m;
                }
                Mesh fici = Al("barrel_small"), kutu = Al("box_small");
                Material ahsap = OrmanMat("Kasa", "Glowbite/MatLowPoly", m =>
                {
                    m.SetTexture("_BaseMap", doku);
                    m.SetColor("_BaseColor", Renk(0.80f, 0.72f, 0.64f));
                    m.SetFloat("_Doygunluk", 0.85f);
                    m.SetFloat("_Smoothness", 0.14f);
                    m.SetFloat("_LosTaban", 0.08f);
                });
                void Koy_(string ad, Mesh m, Vector3 yer, float yaw, float olcek)
                {
                    GameObject p = Parca(go.transform, ad, m, ahsap, Vector3.zero, Quaternion.Euler(0f, yaw, 0f), Vector3.one * olcek);
                    p.transform.localPosition = yer - Vector3.up * (m.bounds.min.y * olcek);
                }
                Koy_("Fici", fici, new Vector3(-0.10f, 0f, 0.04f), 0f, 0.95f);
                Koy_("Kutu", kutu, new Vector3(0.46f, 0f, -0.30f), 24f, 0.46f);
                // Patlayacağını renk değil köz anlatır: fıçının kapağında için için yanan fitil.
                float ust = (fici.bounds.max.y - fici.bounds.min.y) * 0.95f;
                Mesh kor = MeshKaydet("KasaKor", Prizma(6, 0.085f, 0.04f, 0.10f));
                AssetDatabase.AddObjectToAsset(kor, kap);
                Parca(go.transform, "Kor", kor, LabMat("JeneratorCekirdek"), new Vector3(-0.10f, ust - 0.02f, 0.04f), Quaternion.identity, Vector3.one, false);
                Material hale = OrmanMat("KasaHale", "Glowbite/SoftDisc", m =>
                {
                    m.CopyPropertiesFromMaterial(LabMat("FenerHale"));
                    m.SetColor("_BaseColor", Renk(1.5f, 0.48f, 0.12f, 0.42f));
                });
                Parilti(go.transform, "KorHale", hale, new Vector3(-0.10f, ust + 0.05f, 0.04f), 0.62f);
                EditorUtility.SetDirty(kap);
                return PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/PF_Kasa_Orman.prefab");
            }
            finally { Object.DestroyImmediate(go); }
        }

        // ---------------------------------------------------------------- Sınıf amblemi

        /// <summary>Koyu petrol zemin üstünde altın siluet: fener, balta, asa ve yumruk. SilahTuru sırasıyla döner.</summary>
        private static Sprite[] AmblemleriCiz()
        {
            float Kutu_(Vector2 p, Vector2 c, Vector2 yari, float r) { Vector2 q = new Vector2(Mathf.Abs(p.x - c.x), Mathf.Abs(p.y - c.y)) - yari + Vector2.one * r; return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r; }
            float Daire(Vector2 p, Vector2 c, float r) => (p - c).magnitude - r;
            float Cizgi_(Vector2 p, Vector2 a, Vector2 b, float r) { Vector2 ab = b - a; return (p - a - ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude)).magnitude - r; }
            Vector2 Cevir(Vector2 p, float derece) { float a = derece * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); return new Vector2(p.x * c - p.y * s, p.x * s + p.y * c); }
            Vector2 V(float x, float y) => new Vector2(x, y);

            float Fener(Vector2 p)
            {
                float govde = Kutu_(p, V(0f, -0.06f), V(0.25f, 0.27f), 0.05f), cam = Kutu_(p, V(0f, -0.06f), V(0.17f, 0.19f), 0.03f);
                float alev = Mathf.Max(Daire(p, V(0f, -0.11f), 0.10f), -9f);
                alev = Mathf.Min(alev, Cizgi_(p, V(0f, -0.08f), V(0f, 0.06f), 0.035f));
                float d = Mathf.Min(Mathf.Max(govde, -cam), alev);
                d = Mathf.Min(d, Kutu_(p, V(0f, 0.27f), V(0.17f, 0.045f), 0.03f));
                d = Mathf.Min(d, Kutu_(p, V(0f, -0.38f), V(0.29f, 0.045f), 0.03f));
                return Mathf.Min(d, Mathf.Max(Mathf.Abs(Daire(p, V(0f, 0.34f), 0.15f)) - 0.03f, 0.31f - p.y));
            }
            float Balta(Vector2 p)
            {
                p = Cevir(p, 38f);
                float sap = Cizgi_(p, V(0f, -0.52f), V(0f, 0.44f), 0.042f);
                float agiz = Mathf.Max(Daire(p, V(0f, 0.20f), 0.36f), Mathf.Max(-Daire(p, V(0f, 0.64f), 0.30f), -Daire(p, V(0f, -0.24f), 0.30f)));
                return Mathf.Min(sap, agiz);
            }
            float Asa(Vector2 p)
            {
                p = Cevir(p, 32f);
                float sap = Cizgi_(p, V(0f, -0.54f), V(0f, 0.12f), 0.042f);
                float hilal = Mathf.Max(Mathf.Abs(Daire(p, V(0f, 0.30f), 0.20f)) - 0.042f, p.y - 0.40f);
                return Mathf.Min(sap, Mathf.Min(hilal, Daire(p, V(0f, 0.32f), 0.095f)));
            }
            float Yumruk(Vector2 p)
            {
                float d = Kutu_(p, V(0f, 0.02f), V(0.27f, 0.17f), 0.09f);
                for (int i = 0; i < 4; i++) d = Mathf.Min(d, Kutu_(p, V(-0.205f + i * 0.137f, 0.20f), V(0.058f, 0.13f), 0.05f));
                d = Mathf.Max(d, -Cizgi_(p, V(-0.14f, 0.03f), V(0.20f, 0.03f), 0.018f));
                d = Mathf.Min(d, Kutu_(p, V(0f, -0.26f), V(0.20f, 0.06f), 0.03f));
                return Mathf.Min(d, Kutu_(p, V(0f, -0.41f), V(0.25f, 0.05f), 0.03f));
            }

            Sprite Ciz_(string ad, Func<Vector2, float> sekil)
            {
                const int boy = 256;
                string yol = OrmanKok + "Textures/T_Amblem_" + ad + ".png";
                var tex = new Texture2D(boy, boy, TextureFormat.RGBA32, false);
                for (int y = 0; y < boy; y++)
                    for (int x = 0; x < boy; x++)
                    {
                        Vector2 p = V((x + 0.5f) / boy * 2f - 1f, (y + 0.5f) / boy * 2f - 1f);
                        const float yum = 2.2f / boy;
                        Color zemin = Color.Lerp(Renk(0.075f, 0.165f, 0.185f), Renk(0.035f, 0.085f, 0.105f), p.magnitude);
                        Color altin = Color.Lerp(Renk(0.93f, 0.62f, 0.20f), Renk(1f, 0.86f, 0.52f), Mathf.InverseLerp(-0.5f, 0.5f, p.y));
                        float d = sekil(p / 1.12f) * 1.12f;
                        Color c = Color.Lerp(zemin, Renk(0.55f, 0.32f, 0.08f), 0.35f * Mathf.Exp(-Mathf.Max(d, 0f) * 14f));
                        c = Color.Lerp(c, altin, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-yum, yum, d)));
                        c.a = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.985f - 2f * yum, 0.985f, p.magnitude));
                        tex.SetPixel(x, y, c);
                    }
                File.WriteAllBytes(yol, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = true;
                imp.maxTextureSize = boy;
                imp.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            }
            Sprite fener = Ciz_("Fener", Fener), balta = Ciz_("Balta", Balta), asa = Ciz_("Asa", Asa), yumruk = Ciz_("Yumruk", Yumruk);
            return new[] { fener, balta, fener, asa, yumruk };
        }
    }
}
