Shader "Glowbite/KaroZemin"
{
    // Dokusuz taş karo: bir sıra kare, bir sıra yarım kaydırılmış dikdörtgen; ince derz ve çok hafif pah.
    // Desen dünya konumundan gelir, parça sınırında kesilmez. Fener konisi burada çizilir: derz ışığın içinde de okunur.
    Properties
    {
        [MainColor] _BaseColor ("Karo Rengi", Color) = (0.20, 0.31, 0.35, 1)
        _DerzRenk ("Derz Rengi", Color) = (0.09, 0.16, 0.19, 1)
        _Karo ("Karo Boyu (birim)", Range(0.5, 4)) = 1.6
        _Derz ("Derz Yari Genisligi", Range(0.005, 0.08)) = 0.022
        _TonFarki ("Karolar Arasi Ton Farki", Range(0, 0.3)) = 0.07
        _Smoothness ("Puruzsuzluk", Range(0, 0.4)) = 0.2
        [HDR] _FenerRenk ("Fener Konisi Isigi", Color) = (4, 2.6, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _DerzRenk;
            half4 _FenerRenk;
            float _Karo;
            float _Derz;
            half _TonFarki;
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
            #include "GlowbiteMatIsik.hlsl"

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
                half fogCoord : TEXCOORD2;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half3 Karo(float2 w)
            {
                float sira = floor(w.y / _Karo);
                float tek = frac(sira * 0.5) * 2.0;
                float en = _Karo * (1.0 + tek);
                float x = w.x + tek * _Karo * 0.5;
                float2 yer = float2(x - floor(x / en) * en, w.y - sira * _Karo);
                float2 uzak = min(yer, float2(en, _Karo) - yer);
                float d = min(uzak.x, uzak.y);
                float2 fw = fwidth(w);
                float aa = max(max(fw.x, fw.y), 0.0005);
                half no = frac(sin(dot(float2(floor(x / en), sira), float2(12.9898, 78.233))) * 43758.5453);
                half3 tas = _BaseColor.rgb * (1.0 + (no - 0.5) * 2.0 * _TonFarki);
                // Pah: derzin hemen içinde ince açık çizgi, karo kesilmiş taş gibi okunur.
                tas *= 1.0 + 0.10 * (1.0 - smoothstep(_Derz, _Derz + 0.05 + aa, d));
                return lerp(_DerzRenk.rgb, tas, smoothstep(_Derz - aa, _Derz + aa, d));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 albedo = Karo(i.positionWS.xz);
                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, normalize(i.normalWS), _Smoothness, 0.0, 1.0, true);
                // Petrol taş altın ışıkta zeytine döner; sıcak ışık taşın yalnız açık-koyusunu alır.
                half3 notr = lerp(albedo, dot(albedo, half3(0.2126, 0.7152, 0.0722)).xxx, 0.8);
                half3 renk = albedo * g.ana + notr * (g.ek + _FenerRenk.rgb * GB_FenerKonisi(i.positionWS.xz)) + g.parlak * 0.12;
                renk = MixFog(renk, i.fogCoord);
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
