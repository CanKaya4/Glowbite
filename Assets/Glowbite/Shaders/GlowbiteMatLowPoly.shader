Shader "Glowbite/MatLowPoly"
{
    // Mira, kasa, fener ve bütün dekorun ortak mat yüzeyi. Normal map ve kir dokusu yoktur; doku yalnız renk paletidir.
    Properties
    {
        [MainTexture] _BaseMap ("Renk Paleti", 2D) = "white" {}
        [MainColor] _BaseColor ("Renk", Color) = (1, 1, 1, 1)
        _Yumusat ("Doku Yumusatma (mip)", Range(0, 4)) = 0
        _Doygunluk ("Doygunluk", Range(0, 1.5)) = 1
        _TekRenk ("Tek Renge Cekme", Range(0, 1)) = 0
        _DokuOrta ("Paletin Ortalama Isigi", Range(0.01, 1)) = 0.12
        _Smoothness ("Puruzsuzluk", Range(0, 0.6)) = 0.2
        _LosTaban ("Karanlikta Taban", Range(0, 1)) = 0.06
        _Saten ("Saten Sirt Parlamasi", Range(0, 2)) = 0
        [HDR] _EmissionColor ("Isima (palet rengiyle)", Color) = (0, 0, 0, 1)
        _SicakEsik ("Yalniz Sicak Renk Isisin", Range(0, 1)) = 0
        _HitFlash ("Vurgu", Range(0, 1)) = 0
        [HDR] _HitRenk ("Vurgu Rengi", Color) = (1.4, 1.1, 0.7, 1)
        [Toggle(_ALPHATEST_ON)] _AlphaClip ("Alfa Kesimi", Float) = 0
        _Cutoff ("Kesim Esigi", Range(0, 1)) = 0.4
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Yuz Eleme", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull [_Cull]

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _EmissionColor;
            half _Yumusat;
            half _Doygunluk;
            half _TekRenk;
            half _DokuOrta;
            half _Smoothness;
            half _LosTaban;
            half _SicakEsik;
            half _Saten;
            half _Cutoff;
            half _HitFlash;
            half4 _HitRenk;
        CBUFFER_END
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        void Kes(float2 uv)
        {
            #if defined(_ALPHATEST_ON)
            clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv).a - _Cutoff);
            #endif
        }
        ENDHLSL

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "GlowbiteMatIsik.hlsl"

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogCoord : TEXCOORD3;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(i);
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i, bool onYuz : SV_IsFrontFace) : SV_Target
            {
                Kes(i.uv);
                half3 palet = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, _Yumusat).rgb;
                half isik = dot(palet, half3(0.2126, 0.7152, 0.0722));
                half3 albedo = lerp(isik.xxx, palet, _Doygunluk) * _BaseColor.rgb;
                albedo = lerp(albedo, _BaseColor.rgb * clamp(isik / _DokuOrta, 0.45, 1.6), _TekRenk);
                albedo = max(albedo, half3(0.0, 0.0, 0.0));

                half3 n = normalize(i.normalWS + half3(0.0, 0.0001, 0.0)) * (onYuz ? 1.0 : -1.0);
                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, n, _Smoothness, _LosTaban, 0.7, false);
                half sicak = _SicakEsik > 0.001 ? smoothstep(_SicakEsik, _SicakEsik + 0.15, palet.r - palet.b) : 1.0;
                half3 renk = albedo * (g.ana + g.ek) + g.parlak + palet * _EmissionColor.rgb * sicak;
                // Saten metal: göğe ve kameraya dönük sırtta kesintisiz, yumuşak bir parlama çizgisi.
                half3 sirt = normalize(GetWorldSpaceNormalizeViewDir(i.positionWS) + half3(0.0, 1.0, 0.0));
                renk += (albedo * 0.7 + 0.3 * dot(albedo, half3(0.3, 0.5, 0.2))) * (g.ana + g.ek) * (_Saten * pow(max(saturate(dot(n, sirt)), 0.0001), 20.0));
                // Vurgu gövdenin kendi ışık-gölgesini korur: düz beyaz silüet olmaz.
                renk = lerp(renk, _HitRenk.rgb * (0.35 + 0.65 * saturate(isik * 3.0)), _HitFlash);
                renk = MixFog(renk, i.fogCoord);
                return half4(clamp(renk, half3(0.0, 0.0, 0.0), half3(2.0, 2.0, 2.0)), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex GVert
            #pragma fragment GFrag
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct GV { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            GV GVert(Attributes i)
            {
                GV o;
                UNITY_SETUP_INSTANCE_ID(i);
                float4 h = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.positionOS.xyz), TransformObjectToWorldNormal(i.normalOS), _LightDirection));
                o.pos = ApplyShadowClamping(h);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                return o;
            }
            half4 GFrag(GV i) : SV_Target { Kes(i.uv); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex DVert
            #pragma fragment DFrag
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_instancing
            struct DV { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            DV DVert(Attributes i)
            {
                DV o;
                UNITY_SETUP_INSTANCE_ID(i);
                o.pos = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                return o;
            }
            half DFrag(DV i) : SV_Target { Kes(i.uv); return i.pos.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex NVert
            #pragma fragment NFrag
            #pragma shader_feature_local _ALPHATEST_ON
            #pragma multi_compile_instancing
            struct NV { float4 pos : SV_POSITION; half3 n : TEXCOORD0; float2 uv : TEXCOORD1; };
            NV NVert(Attributes i)
            {
                NV o;
                UNITY_SETUP_INSTANCE_ID(i);
                o.pos = TransformObjectToHClip(i.positionOS.xyz);
                o.n = TransformObjectToWorldNormal(i.normalOS);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                return o;
            }
            half4 NFrag(NV i) : SV_Target { Kes(i.uv); return half4(normalize(i.n), 0.0); }
            ENDHLSL
        }
    }
    FallBack Off
}
