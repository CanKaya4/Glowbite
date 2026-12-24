Shader "Glowbite/GorselLabIsik"
{
    // Vuruş yayı, kıvılcım ve altın toz: köşe rengiyle toplamalı ışık. Yalnız GorselLab kullanır.
    Properties
    {
        [HDR] _BaseColor ("Renk", Color) = (1, 0.8, 0.4, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings { float4 positionHCS : SV_POSITION; half4 color : COLOR; };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(i.positionOS.xyz);
                o.color = i.color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                return half4(min(_BaseColor.rgb * i.color.rgb, half3(2.0, 2.0, 2.0)), _BaseColor.a * i.color.a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
