Shader "Glowbite/WetGreenhouseFloor"
{
    Properties
    {
        _MainTex ("Wet Stone Texture", 2D) = "white" {}
        _TintColor ("Color Tint", Color) = (0.86, 0.92, 1.0, 1)
        _TileScale ("Tile World Size", Float) = 6.2
        _LanternReflectColor ("Lantern Wet Reflection", Color) = (1.0, 0.70, 0.25, 1)
        _MoonSheenColor ("Moon Sheen", Color) = (0.38, 0.62, 0.92, 1)
        _BorderColor ("Brass Arena Border", Color) = (0.95, 0.74, 0.36, 1)
        _ArenaHalfSize ("Arena Half Size (XY)", Vector) = (5.4, 7.4, 0, 0)
        _RainRippleStrength ("Rain Ripple Strength", Range(0, 1)) = 0.55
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

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _TintColor;
                float _TileScale;
                half4 _LanternReflectColor;
                half4 _MoonSheenColor;
                half4 _BorderColor;
                float4 _ArenaHalfSize;
                half _RainRippleStrength;
            CBUFFER_END

            float4 _LanternWorldPos;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half fogCoord : TEXCOORD1;
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(127.1, 311.7));
                p += dot(p, p + 34.5);
                return frac(p.x * p.y);
            }

            float Noise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float RainRipple(float2 wsXZ, float time)
            {
                float2 cell = floor(wsXZ * 0.85);
                float2 f = frac(wsXZ * 0.85) - 0.5;
                float rnd = Hash21(cell);
                float phase = frac(time * 0.9 + rnd * 6.3);
                float radius = phase * 0.44;
                float d = length(f);
                float ring = 1.0 - smoothstep(0.0, 0.055, abs(d - radius));
                return ring * (1.0 - phase) * step(0.45, rnd);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionHCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.fogCoord = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.positionWS.xz / max(_TileScale, 0.5);
                half3 stone = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb * _TintColor.rgb;

                // Sakin okunurluk için tabanı dengeli tut
                half3 color = stone * 0.92;

                // Islak su birikintisi yamaları
                float puddle = Noise2D(input.positionWS.xz * 0.34 + float2(1.3, -2.7));
                float puddleMask = smoothstep(0.48, 0.78, puddle);

                // Ay ışığı cam kemer süzüntüsü
                float moonBand = Noise2D(input.positionWS.xz * 0.16 + float2(0.5, 1.2));
                color += _MoonSheenColor.rgb * (0.04 + puddleMask * 0.08) * moonBand;

                // Yağmur damlası halkaları (canlı ıslak yüzey)
                float rip = RainRipple(input.positionWS.xz, _Time.y) + RainRipple(input.positionWS.xz * 1.45 + 3.1, _Time.y + 0.37);
                color += half3(0.55, 0.78, 1.0) * rip * _RainRippleStrength * (0.08 + puddleMask * 0.16);

                // Mira'nın sırt fenerinden ıslak taşa vuran sıcak kehribar yansıma
                float2 toLantern = input.positionWS.xz - _LanternWorldPos.xz;
                float dist2 = dot(toLantern, toLantern);
                float lanternPool = exp(-dist2 * 0.085);
                color += _LanternReflectColor.rgb * lanternPool * (0.16 + puddleMask * 0.34);

                // Köşe ek ışıkları (Forward & Forward+)
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionHCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light addLight = GetAdditionalLight(lightIndex, input.positionWS);
                    color += stone * addLight.color * (addLight.distanceAttenuation * (0.35 + puddleMask * 0.45));
                LIGHT_LOOP_END
                #endif

                // Savaş alanı sınırı (ince sıcak pirinç ışık çizgisi, sıfır kaba kutu duvar)
                float2 dBox = abs(input.positionWS.xz) - _ArenaHalfSize.xy;
                float outsideDist = max(dBox.x, dBox.y);
                float borderLine = 1.0 - smoothstep(0.0, 0.11, abs(outsideDist));
                float borderGlow = exp(-abs(outsideDist) * 2.8) * 0.14;
                color += _BorderColor.rgb * (borderLine * 0.45 + borderGlow);

                // Oyun alanı dışını yumuşakça derinleştir
                float outerShade = smoothstep(0.2, 5.5, outsideDist);
                color *= lerp(1.0, 0.56, outerShade);

                // Gerçek URP ana ışık gölgesi (Mira ve Bit zemine oturur)
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                color *= lerp(0.55, 1.0, mainLight.shadowAttenuation);

                color = MixFog(color, input.fogCoord);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
