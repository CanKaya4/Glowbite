Shader "PixeliusVita/AlienBugFreeOmniCozyMobile"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color Tint", Color) = (1,1,1,1)
        [MainTexture] _MainTex("Base Map (Albedo)", 2D) = "white" {}

        [Space(10)]
        [Header(1. SURFACE DETAIL)]
        [Toggle(_USE_NORMALMAP)] _UseNormalMap("Enable Normal Map", Float) = 1
        [Normal][NoScaleOffset] _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Strength", Range(0.0, 2.0)) = 1.0
        [Toggle(_USE_MASKMAP)] _UseMaskMap("Enable Mask Map (R AO, G Roughness, B Metallic)", Float) = 1
        [NoScaleOffset] _MaskMap("Mask Map", 2D) = "white" {}
        _OcclusionStrength("AO Strength (Mask R)", Range(0.0, 1.0)) = 1.0
        _MetallicScale("Metallic Scale (Mask B)", Range(0.0, 2.0)) = 1.0
        _SmoothnessScale("Smoothness Scale (1 - Mask G)", Range(0.0, 2.0)) = 1.0

        [Space(10)]
        [Header(2. PBR SPECULAR AND REFLECTION)]
        [Toggle(_USE_PBR_SPECULAR)] _UsePBRSpecular("Enable PBR Specular", Float) = 1
        _Metallic("Metallic (No Mask)", Range(0.0, 1.0)) = 0.0
        _Smoothness("Smoothness (No Mask)", Range(0.0, 1.0)) = 0.4
        _SpecularIntensity("Specular Intensity", Range(0.0, 3.0)) = 1.0
        _ReflectionIntensity("Environment Reflection", Range(0.0, 2.0)) = 0.6
        _SHIntensity("Environment Ambient (Light Probes or Skybox)", Range(0.0, 2.0)) = 0.35

        [Space(10)]
        [Header(3. TONE AND GRADING)]
        [Toggle(_USE_HARMONY)] _UseHarmony("Enable Harmony & Grading", Float) = 0
        [HDR]_TonalTintColor("Scene Unify Tone Color", Color) = (0.95, 0.92, 0.88, 1)
        _HarmonyIntensity("Harmony Intensity", Range(0.0, 1.0)) = 0.7
        _DesaturationIntensity("Desaturation Intensity", Range(0.0, 1.0)) = 0.85
        _Saturation("Final Saturation", Range(0.0, 2.0)) = 1.0
        _Contrast("Final Contrast", Range(0.5, 1.5)) = 1.0

        [Space(10)]
        [Header(4. ELEMENTAL METAL LEGACY)]
        [Toggle(_USE_ELEMENTAL)] _UseElemental("Enable Stylized Metal Glint", Float) = 0
        _ElementalStrength("Glint Strength", Range(0.0, 1.0)) = 0.5
        _ElementalGloss("Glint Gloss", Range(0.0, 1.0)) = 0.5

        [Space(10)]
        [Header(5. TRANSPARENCY)]
        [Toggle(_USE_ALPHA)] _UseAlpha("Enable Glass Transparency", Float) = 0
        _Opacity("Opacity", Range(0.0, 1.0)) = 1.0

        [Space(10)]
        [Header(6. EMISSION)]
        [Toggle(_USE_EMISSION)] _UseEmission("Enable Emission (Bloom)", Float) = 0
        [NoScaleOffset] _EmissionMap("Emission Texture", 2D) = "white" {}
        [HDR]_EmissionColor("Emission Color", Color) = (0,0,0,0)
        _EmissionIntensity("Emission Intensity", Range(0.0, 10.0)) = 0.0

        [Space(10)]
        [Header(7. OUTLINE)]
        [Toggle(_USE_OUTLINE)] _UseOutline("Enable Outline", Float) = 1
        [HDR]_OutlineTint("Outline Tint", Color) = (0.7, 0.6, 0.5, 1)
        _OutlineWidth("Outline Width", Range(0.0, 0.1)) = 0.003

        [Space(10)]
        [Header(8. CORE VOLUME AND GI)]
        [Toggle(_USE_CORE_VOLUME)] _UseCoreVolume("Enable Volume & GI", Float) = 1
        _SSAOStrength("SSAO Deep Darkness", Range(0.0, 5.0)) = 1.5
        [HDR]_SSAOTint("SSAO Crevice Tint", Color) = (0.8, 0.78, 0.73, 1)
        [HDR]_SkyColor("Sky Ambient", Color) = (1.0, 0.98, 0.95, 1)
        [HDR]_GroundColor("Ground Ambient", Color) = (0.96, 0.93, 0.88, 1)
        _GIMix("GI Blend", Range(0.0, 1.0)) = 0.5
        [HDR]_BottomAOColor("Bottom AO Color", Color) = (0.8, 0.78, 0.73, 1)
        _BottomShadowOffset("Bottom AO Start (Object Y)", Range(-2, 2)) = -0.5
        _BottomShadowHeight("Bottom AO Height", Range(0.01, 2)) = 0.5
        _BottomShadowIntensity("Bottom AO Intensity", Range(0, 1)) = 0.6

        [Space(10)]
        [Header(9. CLAY LIGHTING)]
        [Toggle(_USE_CLAY_LIGHTING)] _UseClayLighting("Enable Clay Lighting", Float) = 1
        _LightWrap("Soft Wrap", Range(0.0, 1.0)) = 0.9
        [HDR]_ShadowTint("Shadow Tint", Color) = (0.8, 0.75, 0.7, 1)
        _SceneShadowLift("Shadow Lift", Range(0.0, 0.5)) = 0.15
        _HighlightRollOff("Highlight Roll-off", Range(0.0, 1.0)) = 0.6

        [Space(10)]
        [Header(10. EDGE AND RIM)]
        [Toggle(_USE_EDGE_RIM)] _UseEdgeRim("Enable Edge & Rim", Float) = 1
        [HDR]_WarmEdgeColor("Warm Edge Color", Color) = (0.8, 0.56, 0.4, 1)
        _WarmEdgeWidth("Warm Edge Width", Range(0.001, 0.5)) = 0.1
        [HDR]_RimColor("Rim Glow Color", Color) = (1.0, 0.98, 0.95, 1)
        _RimPower("Rim Spread", Range(0.1, 8.0)) = 2.5
        _RimIntensity("Rim Intensity", Range(0.0, 10.0)) = 0.3
        _RimLightAlign("Align With Light", Range(0.0, 1.0)) = 0.9
        _FuzzColor("Fuzz Color", Color) = (1.0, 0.95, 0.9, 1)
        _FuzzPower("Fuzz Spread", Range(0.1, 8.0)) = 3.0
        _FuzzIntensity("Fuzz Intensity", Range(0.0, 1.0)) = 0.15

        [Space(10)]
        [Header(11. CUSTOM TINT)]
        [Toggle] _UseCustomTint("Use Custom Tint", Float) = 0
        _CustomTintColor("Custom Tint Color", Color) = (1,1,1,1)

        [Space(10)]
        [Header(12. GAMEPLAY FX)]
        [HDR]_HitFlashColor("Hit Flash Color", Color) = (1.0, 0.35, 0.2, 1)
        _HitFlash("Hit Flash Amount", Range(0.0, 1.0)) = 0.0
        [Toggle(_USE_DISSOLVE)] _UseDissolve("Enable Dissolve", Float) = 0
        _DissolveAmount("Dissolve Amount", Range(0.0, 1.0)) = 0.0
        _DissolveScale("Dissolve Noise Scale", Range(1.0, 200.0)) = 40.0
        _DissolveEdgeWidth("Dissolve Edge Width", Range(0.0, 0.3)) = 0.06
        [HDR]_DissolveEdgeColor("Dissolve Edge Color", Color) = (3.0, 1.2, 0.3, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            half4 _BaseColor;
            half _BumpScale; half _OcclusionStrength; half _MetallicScale; half _SmoothnessScale;
            half _Metallic; half _Smoothness; half _SpecularIntensity; half _ReflectionIntensity; half _SHIntensity;
            half4 _TonalTintColor; half _HarmonyIntensity; half _DesaturationIntensity; half _Saturation; half _Contrast;
            half _ElementalStrength; half _ElementalGloss;
            half _Opacity;
            half4 _EmissionColor; half _EmissionIntensity;
            half4 _OutlineTint; float _OutlineWidth;
            half _SSAOStrength; half4 _SSAOTint; half4 _SkyColor; half4 _GroundColor; half _GIMix;
            half4 _BottomAOColor; float _BottomShadowOffset; float _BottomShadowHeight; half _BottomShadowIntensity;
            half _LightWrap; half4 _ShadowTint; half _SceneShadowLift; half _HighlightRollOff;
            half4 _WarmEdgeColor; half _WarmEdgeWidth; half4 _RimColor; half _RimPower; half _RimIntensity; half _RimLightAlign;
            half4 _FuzzColor; half _FuzzPower; half _FuzzIntensity;
            half _UseCustomTint; half4 _CustomTintColor;
            half4 _HitFlashColor; half _HitFlash;
            half _DissolveAmount; float _DissolveScale; half _DissolveEdgeWidth; half4 _DissolveEdgeColor;
        CBUFFER_END

        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

        float PVHash21(float2 p)
        {
            p = frac(p * float2(123.34, 456.21));
            p += dot(p, p + 45.32);
            return frac(p.x * p.y);
        }

        float PVValueNoise(float2 p)
        {
            float2 i = floor(p);
            float2 f = frac(p);
            float2 u = f * f * (3.0 - 2.0 * f);
            float a = PVHash21(i);
            float b = PVHash21(i + float2(1, 0));
            float c = PVHash21(i + float2(0, 1));
            float d = PVHash21(i + float2(1, 1));
            return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
        }

        float PVDissolveNoise(float2 uv)
        {
            float2 p = uv * _DissolveScale;
            return PVValueNoise(p) * 0.65 + PVValueNoise(p * 2.7 + 17.0) * 0.35;
        }

        void PVDissolveClip(float2 uv)
        {
            #if defined(_USE_DISSOLVE)
                clip(PVDissolveNoise(uv) - _DissolveAmount * 1.02);
            #endif
        }
        ENDHLSL

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma shader_feature_local _USE_OUTLINE
            #pragma shader_feature_local _USE_HARMONY
            #pragma multi_compile_local_fragment _ _USE_DISSOLVE
            #pragma multi_compile_fog

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float fogFactor : TEXCOORD1; };

            Varyings vertOutline(Attributes input)
            {
                Varyings output = (Varyings)0;
                #if defined(_USE_OUTLINE)
                    input.positionOS.xyz += input.normalOS * _OutlineWidth;
                    output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                #else
                    output.positionCS = float4(2.0, 2.0, 2.0, 1.0);
                #endif
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 fragOutline(Varyings input) : SV_Target
            {
                PVDissolveClip(input.uv);
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _BaseColor;
                #if defined(_USE_HARMONY)
                    half grayscale = dot(texColor.rgb, half3(0.2126, 0.7152, 0.0722));
                    half3 desaturatedTex = lerp(texColor.rgb, grayscale.xxx, _DesaturationIntensity);
                    texColor.rgb = lerp(desaturatedTex, grayscale * _TonalTintColor.rgb * _TonalTintColor.a, _HarmonyIntensity);
                #endif
                half3 col = texColor.rgb * _OutlineTint.rgb * _OutlineTint.a;
                col = lerp(col, _HitFlashColor.rgb, _HitFlash);
                col = MixFog(col, input.fogFactor);
                return half4(col, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _USE_NORMALMAP
            #pragma shader_feature_local_fragment _USE_MASKMAP
            #pragma shader_feature_local_fragment _USE_PBR_SPECULAR
            #pragma shader_feature_local_fragment _USE_HARMONY
            #pragma shader_feature_local_fragment _USE_ELEMENTAL
            #pragma shader_feature_local_fragment _USE_ALPHA
            #pragma shader_feature_local_fragment _USE_EMISSION
            #pragma shader_feature_local_fragment _USE_CORE_VOLUME
            #pragma shader_feature_local_fragment _USE_CLAY_LIGHTING
            #pragma shader_feature_local_fragment _USE_EDGE_RIM
            #pragma multi_compile_local_fragment _ _USE_DISSOLVE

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

            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            TEXTURE2D(_MaskMap);
            TEXTURE2D(_EmissionMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float3 localPos : TEXCOORD3;
                float4 screenPos : TEXCOORD4;
                float4 vertexColor : TEXCOORD5;
                float4 tangentWS : TEXCOORD6;
                float fogFactor : TEXCOORD7;
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs nrmInputs = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = nrmInputs.normalWS;
                real tangentSign = input.tangentOS.w * GetOddNegativeScale();
                output.tangentWS = float4(nrmInputs.tangentWS, tangentSign);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.localPos = input.positionOS.xyz;
                output.screenPos = ComputeScreenPos(posInputs.positionCS);
                output.vertexColor = input.color;
                output.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half3 PVAddLight(Light light, half3 diffuseColor, BRDFData brdf, float3 normal, float3 viewDir)
            {
                half NdotL = dot(normal, light.direction);
                half wrap = saturate((NdotL + _LightWrap * 0.5) / (1.0 + _LightWrap * 0.5));
                half atten = light.distanceAttenuation * light.shadowAttenuation;
                half3 c = diffuseColor * light.color * wrap * atten;
                #if defined(_USE_PBR_SPECULAR)
                    c += brdf.specular * DirectBRDFSpecular(brdf, normal, light.direction, viewDir) * light.color * saturate(NdotL) * atten * _SpecularIntensity;
                #endif
                return c;
            }

            half4 frag(Varyings input) : SV_Target
            {
                PVDissolveClip(input.uv);

                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half4 baseColor = texColor * _BaseColor;

                if (_UseCustomTint > 0.5)
                {
                    baseColor = _CustomTintColor;
                }
                baseColor.rgb = lerp(input.vertexColor.rgb, baseColor.rgb, input.vertexColor.a);

                #if defined(_USE_HARMONY)
                    half grayscale = dot(baseColor.rgb, half3(0.2126, 0.7152, 0.0722));
                    half3 desaturatedTex = lerp(baseColor.rgb, grayscale.xxx, _DesaturationIntensity);
                    half3 grayTintBase = grayscale * _TonalTintColor.rgb * _TonalTintColor.a;
                    baseColor.rgb = lerp(desaturatedTex, grayTintBase, _HarmonyIntensity);
                #endif

                float3 normal = SafeNormalize(input.normalWS);
                #if defined(_USE_NORMALMAP)
                    half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
                    float sgn = input.tangentWS.w;
                    float3 bitangent = sgn * cross(input.normalWS.xyz, input.tangentWS.xyz);
                    float3 mapped = TransformTangentToWorld(normalTS, half3x3(input.tangentWS.xyz, bitangent, input.normalWS.xyz));
                    normal = dot(mapped, mapped) > 1e-6 ? normalize(mapped) : normal;
                #endif
                float3 viewDir = normalize(GetCameraPositionWS() - input.positionWS);

                half metallic = _Metallic;
                half smoothness = _Smoothness;
                half occlusion = 1.0;
                #if defined(_USE_MASKMAP)
                    half4 mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MainTex, input.uv);
                    occlusion = lerp(1.0, mask.r, _OcclusionStrength);
                    metallic = saturate(mask.b * _MetallicScale);
                    smoothness = saturate((1.0 - mask.g) * _SmoothnessScale);
                #endif

                half alphaDummy = 1.0;
                BRDFData brdf;
                InitializeBRDFData(baseColor.rgb, metallic, half3(0, 0, 0), smoothness, alphaDummy, brdf);
                half3 diffuseColor = brdf.diffuse;

                float ssao = 1.0;
                #if defined(_USE_CORE_VOLUME)
                    #if defined(_SCREEN_SPACE_OCCLUSION)
                        float2 normalizedScreenSpaceUV = input.screenPos.xy / input.screenPos.w;
                        AmbientOcclusionFactor aoFactor = GetScreenSpaceAmbientOcclusion(normalizedScreenSpaceUV);
                        float rawSSAO = min(aoFactor.indirectAmbientOcclusion, aoFactor.directAmbientOcclusion);
                        ssao = saturate(lerp(1.0, rawSSAO, _SSAOStrength));
                    #endif
                    float upMask = normal.y * 0.5 + 0.5;
                    half3 giColor = lerp(_GroundColor.rgb, _SkyColor.rgb, upMask);
                    diffuseColor = lerp(diffuseColor, diffuseColor * giColor * 1.5, _GIMix) * lerp(0.5, 1.0, ssao);
                #endif
                ssao *= occlusion;

                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 shadowCoord = ComputeScreenPos(TransformWorldToHClip(input.positionWS));
                #else
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #endif
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, half4(1, 1, 1, 1));
                float3 lightDir = normalize(mainLight.direction);
                float NdotL = dot(normal, lightDir);

                float softLight = saturate(NdotL);
                half3 shadowColor = diffuseColor * 0.5;
                #if defined(_USE_CLAY_LIGHTING)
                    softLight = saturate((NdotL + _LightWrap) / (1.0 + _LightWrap));
                    shadowColor = diffuseColor * _ShadowTint.rgb;
                #endif

                float receiverFade = saturate((NdotL + 0.15) * 5.0);
                float castShadow = lerp(1.0, mainLight.shadowAttenuation, receiverFade);
                float absoluteShadowMask = castShadow * ssao;
                float finalLightIntensity = softLight * absoluteShadowMask;

                half3 litColor = diffuseColor * mainLight.color;
                half3 finalColor = lerp(shadowColor, litColor, finalLightIntensity);

                finalColor += diffuseColor * SampleSH(normal) * occlusion * _SHIntensity;

                #if defined(_USE_PBR_SPECULAR)
                    half3 spec = brdf.specular * DirectBRDFSpecular(brdf, normal, lightDir, viewDir);
                    finalColor += spec * mainLight.color * saturate(NdotL) * castShadow * _SpecularIntensity;
                    half NoV = saturate(dot(normal, viewDir));
                    half fresnelTerm = Pow4(1.0 - NoV);
                    half3 reflectVector = reflect(-viewDir, normal);
                    half3 envRefl = GlossyEnvironmentReflection(reflectVector, brdf.perceptualRoughness, occlusion);
                    finalColor += envRefl * EnvironmentBRDFSpecular(brdf, fresnelTerm) * _ReflectionIntensity;
                #endif

                #if defined(_ADDITIONAL_LIGHTS)
                    InputData inputData = (InputData)0;
                    inputData.positionWS = input.positionWS;
                    inputData.normalWS = normal;
                    inputData.viewDirectionWS = viewDir;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                    uint pixelLightCount = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light addLight = GetAdditionalLight(lightIndex, input.positionWS, half4(1, 1, 1, 1));
                        finalColor += PVAddLight(addLight, diffuseColor, brdf, normal, viewDir) * occlusion;
                    LIGHT_LOOP_END
                #endif

                #if defined(_USE_ELEMENTAL)
                    float3 halfVec = normalize(lightDir + viewDir);
                    float glint = pow(saturate(dot(normal, halfVec)), max(_ElementalGloss * 128.0, 1.0));
                    finalColor += _ElementalStrength * glint * mainLight.color * baseColor.rgb * castShadow;
                #endif

                #if defined(_USE_EMISSION)
                    half4 emissionTex = SAMPLE_TEXTURE2D(_EmissionMap, sampler_MainTex, input.uv);
                    finalColor += emissionTex.rgb * _EmissionColor.rgb * _EmissionIntensity;
                #endif

                #if defined(_USE_EDGE_RIM)
                    float edgeMask = smoothstep(0.5 - _WarmEdgeWidth, 0.5, softLight) - smoothstep(0.5, 0.5 + _WarmEdgeWidth, softLight);
                    finalColor += edgeMask * _WarmEdgeColor.rgb * baseColor.rgb;

                    float rimFactor = 1.0 - saturate(dot(viewDir, normal));
                    float fuzz = pow(rimFactor, _FuzzPower);
                    finalColor = lerp(finalColor, finalColor + _FuzzColor.rgb, fuzz * _FuzzIntensity * absoluteShadowMask);

                    float fresnel = pow(rimFactor, _RimPower);
                    float NdotL_rim = NdotL * 0.5 + 0.5;
                    float lightAlignMask = lerp(1.0, saturate(NdotL_rim + 0.3), _RimLightAlign);
                    finalColor += fresnel * lightAlignMask * _RimColor.rgb * _RimIntensity * baseColor.rgb * absoluteShadowMask;
                #endif

                #if defined(_USE_CORE_VOLUME)
                    half3 liftedCrevice = diffuseColor * _SSAOTint.rgb;
                    #if defined(_USE_CLAY_LIGHTING)
                        liftedCrevice += _SceneShadowLift * diffuseColor;
                    #endif
                    finalColor = lerp(liftedCrevice, finalColor, ssao);

                    float bottomMask = saturate((input.localPos.y - _BottomShadowOffset) / max(_BottomShadowHeight, 0.001));
                    half3 blendedAO = lerp(finalColor * _BottomAOColor.rgb, finalColor, bottomMask);
                    finalColor = lerp(finalColor, blendedAO, _BottomShadowIntensity);
                #endif

                #if defined(_USE_CLAY_LIGHTING)
                    finalColor.rgb = max(finalColor.rgb, 0.0);
                    half3 clamped = saturate(finalColor.rgb);
                    half3 rolled = 1.0 - pow(1.0 - clamped, 1.0 + _HighlightRollOff * 0.5);
                    finalColor.rgb = rolled + (finalColor.rgb - clamped);
                #endif

                #if defined(_USE_HARMONY)
                    float grayFinal = dot(finalColor, half3(0.2126, 0.7152, 0.0722));
                    finalColor = lerp(grayFinal.xxx, finalColor, _Saturation);
                    finalColor = (finalColor - 0.5) * _Contrast + 0.5;
                #endif

                #if defined(_USE_DISSOLVE)
                    float dn = PVDissolveNoise(input.uv) - _DissolveAmount * 1.02;
                    float edge = 1.0 - saturate(dn / max(_DissolveEdgeWidth, 0.0001));
                    finalColor += _DissolveEdgeColor.rgb * edge * step(0.0001, _DissolveAmount);
                #endif

                finalColor = lerp(finalColor, _HitFlashColor.rgb, _HitFlash);
                finalColor = MixFog(finalColor, input.fogFactor);

                float finalAlpha = 1.0;
                #if defined(_USE_ALPHA)
                    finalAlpha = _Opacity;
                #endif
                return half4(finalColor, finalAlpha);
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
            Cull Back

            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_local_fragment _ _USE_DISSOLVE
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings ShadowVert(Attributes input)
            {
                Varyings output = (Varyings)0;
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
                output.positionCS = positionCS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 ShadowFrag(Varyings input) : SV_Target
            {
                PVDissolveClip(input.uv);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma vertex DepthVert
            #pragma fragment DepthFrag
            #pragma multi_compile_local_fragment _ _USE_DISSOLVE

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings DepthVert(Attributes input)
            {
                Varyings output = (Varyings)0;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half DepthFrag(Varyings input) : SV_Target
            {
                PVDissolveClip(input.uv);
                return input.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex DNVert
            #pragma fragment DNFrag
            #pragma shader_feature_local _USE_NORMALMAP
            #pragma multi_compile_local_fragment _ _USE_DISSOLVE
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tangentOS : TANGENT; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; float4 tangentWS : TEXCOORD2; };

            Varyings DNVert(Attributes input)
            {
                Varyings output = (Varyings)0;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.normalWS = n.normalWS;
                output.tangentWS = float4(n.tangentWS, input.tangentOS.w * GetOddNegativeScale());
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 DNFrag(Varyings input) : SV_Target
            {
                PVDissolveClip(input.uv);
                float3 normalWS = SafeNormalize(input.normalWS);
                #if defined(_USE_NORMALMAP)
                    half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
                    float3 bitangent = input.tangentWS.w * cross(input.normalWS, input.tangentWS.xyz);
                    float3 mappedN = TransformTangentToWorld(normalTS, half3x3(input.tangentWS.xyz, bitangent, input.normalWS));
                    normalWS = dot(mappedN, mappedN) > 1e-6 ? normalize(mappedN) : normalWS;
                #endif
                #if defined(_GBUFFER_NORMALS_OCT)
                    float2 octNormalWS = PackNormalOctQuadEncode(normalWS);
                    float2 remappedOctNormalWS = saturate(octNormalWS * 0.5 + 0.5);
                    half3 packedNormalWS = PackFloat2To888(remappedOctNormalWS);
                    return half4(packedNormalWS, 0.0);
                #else
                    return half4(NormalizeNormalPerPixel(normalWS), 0.0);
                #endif
            }
            ENDHLSL
        }
    }
    Fallback Off
}
