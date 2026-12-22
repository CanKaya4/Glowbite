Shader "Glowbite/SoftDisc"
{
    Properties
    {
        [HDR] _BaseColor ("Color", Color) = (0.02, 0.03, 0.06, 0.58)
        _Inner ("Inner Radius", Range(0, 0.5)) = 0.08
        _Outer ("Outer Radius", Range(0.05, 0.5)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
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
                half _Inner;
                half _Outer;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                o.uv = input.uv;
                o.color = input.color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float d = length(i.uv - 0.5);
                half mask = smoothstep(_Outer, _Inner, d);
                return half4(_BaseColor.rgb * i.color.rgb, _BaseColor.a * i.color.a * mask);
            }
            ENDHLSL
        }
    }
}
