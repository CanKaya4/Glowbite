Shader "PixeliusVita/AlienBugFreeEnvironment"
{
    Properties
    {
        [Header(Stone and Soil)]
        _ColorA("Dark Color", Color) = (0.11, 0.09, 0.10, 1)
        _ColorB("Light Color", Color) = (0.30, 0.25, 0.24, 1)
        _NoiseScale("Noise Scale", Range(0.05, 10.0)) = 1.6
        _MossColor("Moss Color", Color) = (0.10, 0.26, 0.22, 1)
        _MossAmount("Moss Amount", Range(0.0, 1.0)) = 0.35
        _CrackColor("Crack Color", Color) = (0.03, 0.02, 0.03, 1)
        _CrackScale("Crack Scale", Range(0.1, 20.0)) = 3.0
        _CrackWidth("Crack Width", Range(0.0, 0.2)) = 0.03
        _TopLight("Top Face Brightening", Range(0.0, 1.0)) = 0.25
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 0.18

        [Header(Rune Glow)]
        [HDR]_EmissionColor("Rune Emission (vertex alpha below 1)", Color) = (0.35, 2.4, 1.9, 1)
        _PulseSpeed("Pulse Speed", Range(0.0, 6.0)) = 1.4

        [Header(Distance Fade)]
        _FadeColor("Fade Color", Color) = (0.03, 0.025, 0.04, 1)
        _FadeStart("Fade Start", Float) = 9
        _FadeLength("Fade Length", Float) = 16

        [Header(Lighting)]
        _LightWrap("Soft Wrap", Range(0.0, 1.0)) = 0.35
        _AmbientIntensity("Ambient Intensity", Range(0.0, 3.0)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _ColorA, _ColorB, _MossColor, _CrackColor, _EmissionColor, _FadeColor;
            float _NoiseScale, _MossAmount, _CrackScale, _CrackWidth, _TopLight, _Smoothness;
            float _PulseSpeed, _FadeStart, _FadeLength, _LightWrap, _AmbientIntensity;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #if UNITY_VERSION >= 600010
                #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #else
                #pragma multi_compile _ _FORWARD_PLUS
            #endif
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 color : TEXCOORD2;
                float fogFactor : TEXCOORD3;
            };

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float Noise3(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = lerp(lerp(Hash31(i), Hash31(i + float3(1, 0, 0)), f.x), lerp(Hash31(i + float3(0, 1, 0)), Hash31(i + float3(1, 1, 0)), f.x), f.y);
                float b = lerp(lerp(Hash31(i + float3(0, 0, 1)), Hash31(i + float3(1, 0, 1)), f.x), lerp(Hash31(i + float3(0, 1, 1)), Hash31(i + float3(1, 1, 1)), f.x), f.y);
                return lerp(a, b, f.z);
            }

            float Fbm(float3 p)
            {
                float v = 0.0, amp = 0.55;
                for (int k = 0; k < 4; k++) { v += Noise3(p) * amp; p = p * 2.07 + 5.3; amp *= 0.5; }
                return v;
            }

            float Cells(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                float d1 = 8.0, d2 = 8.0;
                for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                {
                    float3 g = float3(x, y, z);
                    float3 o = float3(Hash31(i + g), Hash31(i + g + 17.0), Hash31(i + g + 31.0));
                    float d = length(g + o - f);
                    if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) { d2 = d; }
                }
                return d2 - d1;
            }

            Varyings vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.color = input.color;
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                float3 wp = input.positionWS;
                float noise = Fbm(wp * _NoiseScale);
                float3 albedo = lerp(_ColorA.rgb, _ColorB.rgb, saturate(noise * 1.35 - 0.15));
                float moss = smoothstep(0.55, 0.75, Fbm(wp * _NoiseScale * 0.6 + 9.0)) * saturate(n.y * 1.2) * _MossAmount;
                albedo = lerp(albedo, _MossColor.rgb, moss);
                float crackMask = smoothstep(0.38, 0.62, Fbm(wp * _NoiseScale * 0.45 + 3.7));
                float crack = (1.0 - smoothstep(0.0, _CrackWidth, Cells(wp * _CrackScale))) * crackMask;
                albedo = lerp(albedo, _CrackColor.rgb, crack * 0.6);
                albedo *= lerp(1.0, 1.0 + _TopLight, saturate(n.y));
                albedo *= input.color.rgb;

                float4 shadowCoord = TransformWorldToShadowCoord(wp);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    shadowCoord = ComputeScreenPos(TransformWorldToHClip(wp));
                #endif
                Light mainLight = GetMainLight(shadowCoord, wp, half4(1, 1, 1, 1));
                float ndl = dot(n, mainLight.direction);
                float wrap = saturate((ndl + _LightWrap) / (1.0 + _LightWrap));
                float3 viewDir = normalize(GetCameraPositionWS() - wp);

                float ao = 1.0;
                #if defined(_SCREEN_SPACE_OCCLUSION)
                    AmbientOcclusionFactor aoF = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(input.positionCS));
                    ao = aoF.indirectAmbientOcclusion;
                #endif

                float3 color = albedo * mainLight.color * wrap * mainLight.shadowAttenuation;
                float3 h = normalize(mainLight.direction + viewDir);
                color += mainLight.color * pow(saturate(dot(n, h)), lerp(8.0, 96.0, _Smoothness)) * _Smoothness * 0.5 * mainLight.shadowAttenuation;
                color += albedo * SampleSH(n) * _AmbientIntensity * ao;

                #if defined(_ADDITIONAL_LIGHTS)
                    InputData inputData = (InputData)0;
                    inputData.positionWS = wp;
                    inputData.normalWS = n;
                    inputData.viewDirectionWS = viewDir;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                    uint pixelLightCount = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light l = GetAdditionalLight(lightIndex, wp, half4(1, 1, 1, 1));
                        float w = saturate((dot(n, l.direction) + _LightWrap) / (1.0 + _LightWrap));
                        color += albedo * l.color * w * l.distanceAttenuation * l.shadowAttenuation;
                    LIGHT_LOOP_END
                #endif

                float rune = 1.0 - input.color.a;
                float pulse = 0.75 + 0.25 * sin(_Time.y * _PulseSpeed + wp.x * 0.7 + wp.z * 0.5);
                color += _EmissionColor.rgb * rune * pulse;

                float dist = length(wp.xz);
                float fade = saturate((dist - _FadeStart) / max(_FadeLength, 0.01));
                color = lerp(color, _FadeColor.rgb, fade * fade);
                color = MixFog(color, input.fogFactor);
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
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            float4 ShadowVert(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return positionCS;
            }
            half4 ShadowFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            float4 DepthVert(float4 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS.xyz); }
            half DepthFrag(float4 positionCS : SV_POSITION) : SV_Target { return positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex DNVert
            #pragma fragment DNFrag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };
            Varyings DNVert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }
            half4 DNFrag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 oct = PackNormalOctQuadEncode(n);
                    return half4(PackFloat2To888(saturate(oct * 0.5 + 0.5)), 0.0);
                #else
                    return half4(NormalizeNormalPerPixel(n), 0.0);
                #endif
            }
            ENDHLSL
        }
    }
    Fallback Off
}
