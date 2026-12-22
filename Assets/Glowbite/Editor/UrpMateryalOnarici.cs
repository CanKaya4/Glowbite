using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    public static class UrpMateryalOnarici
    {
        private const string MatKlasor = "Assets/Glowbite/Materials";

        [MenuItem("Glowbite/URP Materyalleri Onar")]
        public static void TumunuOnar()
        {
            if (!Directory.Exists(MatKlasor)) Directory.CreateDirectory(MatKlasor);

            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            Shader urpParticle = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit");

            string[] hedefler =
            {
                "Assets/RPG Tiny Hero Duo",
                "Assets/RPG Monster DUO PBR Polyart",
                "Assets/AlienBugProjectFree_PixeliusVita",
                "Assets/ithappy",
                "Assets/AgeSoft",
                "Assets/SimpleNaturePack",
                "Assets/Synty",
                "Assets/GabrielAguiarProductions",
                "Assets/Glowbite/External3D",
                "Assets/Travis Game Assets"
            };

            int duzeltilen = 0;
            foreach (string klasor in hedefler)
            {
                if (!Directory.Exists(klasor)) continue;
                string[] guids = AssetDatabase.FindAssets("t:Material", new[] { klasor });
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (m == null) continue;

                    string shName = m.shader != null ? m.shader.name : "";
                    if (shName.StartsWith("Universal Render Pipeline/") || shName.StartsWith("Glowbite/") || shName.StartsWith("Shader Graphs/"))
                        continue;

                    bool particle = shName.Contains("Particle") || path.Contains("Impact") || path.Contains("VFX") || path.Contains("Effects");
                    Texture mainTex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
                    Color baseCol = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                    Texture bump = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
                    bool alphaCutout = shName.Contains("Cutout") || (m.HasProperty("_Mode") && Mathf.Approximately(m.GetFloat("_Mode"), 1f));
                    bool transparent = shName.Contains("Transparent") || shName.Contains("Fade") || (m.HasProperty("_Mode") && m.GetFloat("_Mode") >= 2f);

                    m.shader = particle && urpParticle != null ? urpParticle : (urpLit != null ? urpLit : urpUnlit);
                    if (m.HasProperty("_BaseMap") && mainTex != null) m.SetTexture("_BaseMap", mainTex);
                    if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", baseCol);
                    if (m.HasProperty("_BumpMap") && bump != null)
                    {
                        m.SetTexture("_BumpMap", bump);
                        m.EnableKeyword("_NORMALMAP");
                    }

                    if (alphaCutout)
                    {
                        m.SetFloat("_AlphaClip", 1f);
                        m.SetFloat("_Cutoff", 0.35f);
                        m.EnableKeyword("_ALPHATEST_ON");
                    }
                    else if (transparent || particle)
                    {
                        m.SetFloat("_Surface", 1f);
                        m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                        m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                        m.SetInt("_ZWrite", 0);
                        m.renderQueue = (int)RenderQueue.Transparent;
                        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    }

                    EditorUtility.SetDirty(m);
                    duzeltilen++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"URP_MATERYAL_ONARIM_TAMAM: {duzeltilen} materyal URP'ye cevrildi.");
        }

        public static Material UrpLitOlustur(string ad, Color renk, float smoothness = 0.55f, float metallic = 0.08f, Color? emission = null, Texture mainTex = null)
        {
            if (!Directory.Exists(MatKlasor)) Directory.CreateDirectory(MatKlasor);
            string yol = MatKlasor + "/" + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); } else { m.shader = s; }

            m.SetColor("_BaseColor", renk);
            if (mainTex != null) m.SetTexture("_BaseMap", mainTex);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission.Value);
            }
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}

