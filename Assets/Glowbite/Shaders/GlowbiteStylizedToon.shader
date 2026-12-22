Shader "Glowbite/StylizedToon"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.95, 0.72, 0.19, 1)
        _ShadowColor ("Shadow Color", Color) = (0.32, 0.24, 0.34, 1)
        _ShadowThreshold ("Shadow Threshold", Range(0, 1)) = 0.42
        _ShadowSmoothness ("Shadow Smoothness", Range(0.01, 0.5)) = 0.14
        _RimColor ("Rim Color", Color) = (0.55, 0.80, 1.0, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.8
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.48
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)
        _FlashAmount ("Hit Flash Amount", Range(0, 1)) = 0
        _GroundDarken ("Ground Gradient Darken", Range(0, 0.5)) = 0.12
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _ShadowColor;
                half _ShadowThreshold;
                half _ShadowSmoothness;
                half4 _RimColor;
                half _RimPower;
                half _RimStrength;
                half4 _EmissionColor;
                half _FlashAmount;
                half _GroundDarken;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half localY : TEXCOORD2;
                half fogCoord : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionHCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.localY = saturate(input.positionOS.y + 0.5);
                output.fogCoord = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half ndl = saturate(dot(normalWS, mainLight.direction));
                half litRaw = ndl * mainLight.shadowAttenuation;
                half toonBand = smoothstep(
                    _ShadowThreshold - _ShadowSmoothness,
                    _ShadowThreshold + _ShadowSmoothness,
                    litRaw);

                half3 ambientTint = half3(0.18, 0.24, 0.34);
                half3 shadowCol = _BaseColor.rgb * _ShadowColor.rgb + ambientTint * _BaseColor.rgb * 0.25;
                half3 litCol = _BaseColor.rgb * mainLight.color * 1.05;
                half3 color = lerp(shadowCol, litCol, toonBand);

                // Hafif taban koyulaştırması (el boyaması hissi ve zemine oturma)
                color *= lerp(1.0 - _GroundDarken, 1.0, input.localY);

                // Ek ışıklar (Mira'nın sırt feneri ve köşe fenerleri — Forward ve Forward+ uyumlu)
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionHCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light addLight = GetAdditionalLight(lightIndex, input.positionWS);
                    half addNdl = saturate(dot(normalWS, addLight.direction));
                    half addRamp = smoothstep(0.08, 0.55, addNdl);
                    color += _BaseColor.rgb * addLight.color * (addLight.distanceAttenuation * addRamp * 0.9);
                LIGHT_LOOP_END
                #endif

                // Rim ışığı (siluet ayrımı için)
                half ndv = 1.0 - saturate(dot(normalWS, viewDirWS));
                half rim = pow(ndv, _RimPower) * _RimStrength;
                color += _RimColor.rgb * rim;

                // Kendi ışığı (fener camı, göz, çekirdek)
                color += _EmissionColor.rgb;

                // 2 kare beyaz parlama (hit flash)
                color = lerp(color, half3(1.0, 0.98, 0.92), saturate(_FlashAmount));

                color = MixFog(color, input.fogCoord);
                return half4(color, 1.0);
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
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            Varyings ShadowVert(Attributes input)
            {
                Varyings output;
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionHCS = TransformWorldToHClip(ApplyShadowBias(posWS, normWS, _LightDirection));
                return output;
            }

            half4 ShadowFrag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            Varyings DepthVert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half4 DepthFrag(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
