Shader "Glowbite/BocekKitin"
{
    // Bütün böceklerin ortak dili: doku yalnız açık-koyu bilgisini verir, renk lacivert-mor kitin eğrisinden gelir.
    // Karanlıkta loş taban ve mor kenar ışığı silueti korur; fener altında sırt parlar.
    Properties
    {
        [MainTexture] _BaseMap ("Doku", 2D) = "gray" {}
        _KoyuRenk ("Koyu Kitin", Color) = (0.062, 0.032, 0.112, 1)
        [MainColor] _BaseColor ("Acik Kitin", Color) = (0.20, 0.075, 0.30, 1)
        _DokuOrta ("Dokunun Ortalama Isigi", Range(0.01, 1)) = 0.07
        _LosTaban ("Karanlikta Taban", Range(0, 1)) = 0.34
        [Normal] _BumpMap ("Normal", 2D) = "bump" {}
        _ParlakRenk ("Parilti", Color) = (0.78, 0.70, 1, 1)
        _Parlaklik ("Parilti Keskinligi", Range(4, 96)) = 46
        _KenarRenk ("Kenar Isigi", Color) = (0.44, 0.24, 0.78, 1)
        _KenarGuc ("Kenar Gucu", Range(0, 2)) = 0.80
        _EmissionMap ("Isima Maskesi", 2D) = "black" {}
        [HDR] _EmissionColor ("Isima", Color) = (1, 1, 1, 1)
        [HDR] _GozRenk ("Dokudaki Sicak Goz", Color) = (1.7, 0.42, 0.14, 1)
        _HitFlash ("Isabet Parlamasi", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _KoyuRenk;
            half4 _BaseColor;
            half4 _ParlakRenk;
            half4 _KenarRenk;
            half4 _EmissionColor;
            half4 _GozRenk;
            half _DokuOrta;
            half _LosTaban;
            half _Parlaklik;
            half _KenarGuc;
            half _HitFlash;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _NORMALMAP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 tangentWS : TEXCOORD2;
                float2 uv : TEXCOORD3;
                half fogCoord : TEXCOORD4;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(i.normalOS, i.tangentOS);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = n.normalWS;
                o.tangentWS = half4(n.tangentWS, i.tangentOS.w * GetOddNegativeScale());
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half Parilti(half3 n, half3 v, half3 l)
            {
                half3 h = normalize(l + v + half3(0.0, 0.0001, 0.0));
                return pow(max(saturate(dot(n, h)), 0.0001), _Parlaklik);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 doku = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half isik = dot(doku, half3(0.2126, 0.7152, 0.0722)) / max(_DokuOrta, 0.01);
                half3 albedo = lerp(_KoyuRenk.rgb, _BaseColor.rgb, saturate(isik * 0.55));
                half goz = smoothstep(0.42, 0.70, doku.r - doku.b);

                half3 n = normalize(i.normalWS + half3(0.0, 0.0001, 0.0));
                #if defined(_NORMALMAP)
                half3 nt = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv));
                half3 b = cross(n, i.tangentWS.xyz) * i.tangentWS.w;
                n = normalize(nt.x * i.tangentWS.xyz + nt.y * b + nt.z * n + half3(0.0, 0.0001, 0.0));
                #endif
                half3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);

                Light ana = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                half ndl = saturate(dot(n, ana.direction)) * ana.shadowAttenuation;
                half3 dagilan = max(SampleSH(n), half3(0.0, 0.0, 0.0)) + _LosTaban + ana.color * ndl;
                half3 parlak = ana.color * (Parilti(n, v, ana.direction) * ndl);

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionHCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light ek = GetAdditionalLight(lightIndex, i.positionWS);
                    half guc = ek.distanceAttenuation * saturate(dot(n, ek.direction));
                    // Altın ışıkta kitin pembeye kaymasın, yakın ışıkta sırt beyaza yanmasın.
                    half3 katki = lerp(dot(ek.color, half3(0.2126, 0.7152, 0.0722)).xxx, ek.color, 0.4) * guc;
                    katki /= 1.0 + 0.9 * max(katki.r, max(katki.g, katki.b));
                    dagilan += katki;
                    parlak += katki * Parilti(n, v, ek.direction);
                LIGHT_LOOP_END
                #endif

                half kenar = pow(max(1.0 - saturate(dot(n, v)), 0.0001), 2.6) * _KenarGuc;
                half3 renk = albedo * dagilan + _ParlakRenk.rgb * parlak + _KenarRenk.rgb * kenar;
                // Işıyan yerde mor kitin çekilir: turuncu kor ve göz pembeye karışmaz.
                half3 isima = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                renk = renk * (1.0 - 0.88 * saturate(isima.r * 1.6 - 0.10)) + isima;
                renk = lerp(renk, _GozRenk.rgb, goz);
                renk = lerp(renk, half3(1.25, 0.82, 0.48), _HitFlash);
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 GVert(float4 p : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float4 h = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p.xyz), TransformObjectToWorldNormal(n), _LightDirection));
                return ApplyShadowClamping(h);
            }
            half4 GFrag(float4 p : SV_POSITION) : SV_Target { return 0; }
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
            float4 DVert(float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half DFrag(float4 p : SV_POSITION) : SV_Target { return p.z; }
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
            struct NV { float4 pos : SV_POSITION; half3 n : TEXCOORD0; };
            NV NVert(float4 p : POSITION, float3 n : NORMAL)
            {
                NV o;
                o.pos = TransformObjectToHClip(p.xyz);
                o.n = TransformObjectToWorldNormal(n);
                return o;
            }
            half4 NFrag(NV i) : SV_Target { return half4(normalize(i.n), 0.0); }
            ENDHLSL
        }
    }
    FallBack Off
}
