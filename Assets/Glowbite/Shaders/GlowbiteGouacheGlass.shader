Shader "Glowbite/GouacheGlass"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (0.40, 0.72, 0.76, 0.45)
        [HDR] _EmissionColor ("Emission Color", Color) = (0.10, 0.28, 0.28, 1)
        _FresnelColor ("Fresnel Color", Color) = (0.72, 0.94, 0.90, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 2.4
        _CullMode ("Cull Mode", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull [_CullMode]

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _EmissionColor;
                half4 _FresnelColor;
                half _FresnelPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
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
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionHCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.fogCoord = ComputeFogFactor(posInputs.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                half3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);

                half ndv = saturate(1.0 - abs(dot(normalWS, viewDirWS)));
                half fresnel = pow(max(ndv, 0.0001), max(_FresnelPower, 0.5));

                half3 color = tex.rgb * _BaseColor.rgb + _EmissionColor.rgb + _FresnelColor.rgb * fresnel * 0.65;
                half alpha = saturate(tex.a * _BaseColor.a + fresnel * 0.25);

                color = MixFog(color, input.fogCoord);
                color = clamp(color, half3(0.0, 0.0, 0.0), half3(2.0, 2.0, 2.0));
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
