Shader "PixeliusVita/AlienBugFreeGlow"
{
    Properties
    {
        _MainTex("Mask Texture", 2D) = "white" {}
        [HDR]_Color("Glow Color", Color) = (0.3, 2.2, 1.8, 1)
        [HDR]_CoreColor("Core Color", Color) = (0.05, 0.25, 0.3, 1)
        _FresnelPower("Fresnel Power", Range(0.1, 8.0)) = 2.0
        _HeightGradient("Height Gradient", Range(0.0, 2.0)) = 0.6
        _PulseSpeed("Pulse Speed", Range(0.0, 8.0)) = 1.5
        _PulseAmount("Pulse Amount", Range(0.0, 1.0)) = 0.25
        _SpinSpeed("UV Spin Speed", Range(-2.0, 2.0)) = 0.0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Dst Blend", Float) = 0
        [Enum(Off, 0, On, 1)] _ZWrite("ZWrite", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            half4 _Color, _CoreColor;
            float _FresnelPower, _HeightGradient, _PulseSpeed, _PulseAmount, _SpinSpeed;
            float _SrcBlend, _DstBlend, _ZWrite, _Cull;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Glow"
            Tags { "LightMode" = "UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float4 color : TEXCOORD3;
                float height : TEXCOORD4;
                float fogFactor : TEXCOORD5;
            };

            Varyings vert(Attributes input)
            {
                Varyings o = (Varyings)0;
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                float2 uv = TRANSFORM_TEX(input.uv, _MainTex) - 0.5;
                float a = _Time.y * _SpinSpeed;
                float s = sin(a), c = cos(a);
                o.uv = float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c) + 0.5;
                o.color = input.color;
                o.height = input.positionOS.y;
                o.fogFactor = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetCameraPositionWS() - input.positionWS);
                float fres = pow(1.0 - saturate(abs(dot(n, v))), _FresnelPower);
                float pulse = 1.0 + sin(_Time.y * _PulseSpeed + input.positionWS.x * 1.3 + input.positionWS.z) * _PulseAmount;
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float grad = saturate(input.height * _HeightGradient);
                float3 col = lerp(_CoreColor.rgb, _Color.rgb, saturate(fres + grad)) * pulse;
                col *= tex.rgb * input.color.rgb;
                float alpha = tex.a * input.color.a * _Color.a;
                if (_DstBlend > 0.5)
                {
                    col *= alpha;
                    col = MixFogColor(col, half3(0, 0, 0), input.fogFactor);
                }
                else
                {
                    col = MixFog(col, input.fogFactor);
                }
                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
