Shader "Glowbite/SakinZemin"
{
    // Zemin dokusunu kendi ortalama rengine yaklaştırır: desen kalır, koyu leke ve kontrast azalır.
    // Ana ışığın gölgesini tam alır; karakterler zeminde bu gölgeyle oturur.
    Properties
    {
        [MainTexture] _BaseMap ("Zemin Dokusu", 2D) = "white" {}
        [MainColor] _BaseColor ("Ana Renk", Color) = (0.30, 0.46, 0.52, 1)
        _Kontrast ("Desen Kontrasti", Range(0, 1)) = 0.35
        _Doygunluk ("Doku Rengi Payi", Range(0, 1)) = 0.25
        _GolgeRengi ("Golge Tonu", Color) = (0.42, 0.62, 0.74, 1)
        _Islaklik ("Islaklik", Range(0, 1)) = 0
        _Smoothness ("Puruzsuzluk", Range(0, 1)) = 0.6
        _GokYansima ("Gece Gogu Yansimasi", Color) = (0.07, 0.16, 0.21, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _GolgeRengi;
            half _Kontrast;
            half _Doygunluk;
            half4 _GokYansima;
            half _Islaklik;
            half _Smoothness;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogCoord : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            // Uzak ışığın su filmindeki parıltısı; gölge ve mesafe zayıflaması çağıranda uygulanır.
            half Yansima(half3 n, half3 v, half3 l, half us)
            {
                half3 h = normalize(l + v + half3(0.0, 0.0001, 0.0));
                return pow(max(saturate(dot(n, h)), 0.0001), us);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 doku = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb;
                // En küçük mip dokunun ortalama rengidir.
                half3 orta = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, input.uv, 12).rgb;
                half3 lum = half3(0.2126, 0.7152, 0.0722);
                half ortaLum = max(dot(orta, lum), 0.02);
                half3 oran = doku / ortaLum;
                oran = lerp(dot(oran, lum).xxx, oran, _Doygunluk);
                half3 albedo = _BaseColor.rgb * lerp(half3(1.0, 1.0, 1.0), oran, _Kontrast);

                half3 n = normalize(input.normalWS);
                // Su birikintisi: dünya konumundan geniş lekeler, derzlerde daha derin. Dokunun açığı kuru kalır.
                float2 w = input.positionWS.xz;
                half leke = sin(w.x * 0.83 + sin(w.y * 0.61) * 1.7) * sin(w.y * 0.97 + sin(w.x * 0.47) * 1.3);
                half su = _Islaklik * saturate(0.55 + 0.45 * leke + (1.0 - dot(doku, lum) / ortaLum) * 0.6);
                albedo *= 1.0 - 0.28 * su;
                // Taş pürüzü yansımayı kırar: parıltı tek nokta değil, uzayan ıslak iz olur.
                half puruz = (dot(doku, lum) / ortaLum - 1.0) * 0.10;
                half3 ny = normalize(n + half3(puruz + 0.030 * sin(w.x * 7.1 + w.y * 3.3), 0.0, puruz + 0.030 * sin(w.y * 6.3 - w.x * 2.9)));
                half3 v = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half us = exp2(3.0 + 6.0 * _Smoothness);
                half3 parilti = _GokYansima.rgb * su;
                Light ana = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half3 ortam = max(SampleSH(n), half3(0.0, 0.0, 0.0));
                half3 gun = ana.color * saturate(dot(n, ana.direction));
                parilti += ana.color * (Yansima(ny, v, ana.direction, us) * ana.shadowAttenuation * su * 0.5);
                half3 isik = ortam + gun * lerp(_GolgeRengi.rgb * 0.12, half3(1.0, 1.0, 1.0), ana.shadowAttenuation);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionHCS);

                #if defined(_SCREEN_SPACE_OCCLUSION)
                isik *= SampleAmbientOcclusion(inputData.normalizedScreenSpaceUV);
                #endif

                #if defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light ek = GetAdditionalLight(lightIndex, input.positionWS);
                    half3 gelen = ek.color * ek.distanceAttenuation;
                    isik += gelen * saturate(dot(n, ek.direction));
                    parilti += min(gelen, half3(1.6, 1.6, 1.6)) * (Yansima(ny, v, ek.direction, us) * su);
                LIGHT_LOOP_END
                #endif

                half3 renk = MixFog(albedo * isik + parilti, input.fogCoord);
                return half4(clamp(renk, half3(0.0, 0.0, 0.0), half3(2.0, 2.0, 2.0)), 1.0);
            }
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
