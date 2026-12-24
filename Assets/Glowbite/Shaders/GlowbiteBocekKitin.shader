Shader "Glowbite/BocekKitin"
{
    // Bütün böceklerin ortak dili: koyu, mat lacivert-indigo gövde; doku yalnız hafif açık-koyu verir, normal map yoktur.
    // Sıcak turuncu gözde yanar (maske veya palet). Karanlıkta loş taban ve soluk arduvaz-lavanta kenar silueti korur;
    // fenerin altında kenar geri çekilir, gövdeyi ışığın kendisi okutur. _Uyari yalnız Koşucu'nun hücum hazırlığında açılır.
    Properties
    {
        [MainTexture] _BaseMap ("Doku", 2D) = "gray" {}
        _KoyuRenk ("Koyu Govde", Color) = (0.10, 0.13, 0.25, 1)
        [MainColor] _BaseColor ("Acik Govde", Color) = (0.21, 0.25, 0.48, 1)
        _DokuOrta ("Dokunun Ortalama Isigi", Range(0.01, 1)) = 0.07
        _DokuPay ("Doku Payi", Range(0, 1)) = 0.35
        _Yumusat ("Doku Yumusatma (mip)", Range(0, 4)) = 2
        _Smoothness ("Puruzsuzluk", Range(0, 0.6)) = 0.24
        _LosTaban ("Karanlikta Taban", Range(0, 1)) = 0.30
        _KenarRenk ("Kenar Isigi", Color) = (0.40, 0.52, 0.72, 1)
        _KenarGuc ("Kenar Gucu", Range(0, 2)) = 0.62
        [HDR] _UyariRenk ("Hucum Hazirligi Sirt Kenari", Color) = (1.75, 0.62, 0.26, 1)
        _UyariBoy ("Sirt Yuksekligi (birim)", Range(0.1, 3)) = 0.75
        _Uyari ("Hucum Hazirligi", Range(0, 1)) = 0
        _EmissionMap ("Goz Maskesi", 2D) = "black" {}
        [HDR] _EmissionColor ("Maskedeki Goz", Color) = (0, 0, 0, 1)
        [HDR] _GozRenk ("Paletteki Goz", Color) = (1.9, 0.72, 0.16, 1)
        [Toggle] _PaletGozu ("Gozu Paletten Oku", Float) = 0
        _HitFlash ("Isabet Parlamasi", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _KoyuRenk;
            half4 _BaseColor;
            half4 _KenarRenk;
            half4 _EmissionColor;
            half4 _GozRenk;
            half4 _UyariRenk;
            half _UyariBoy;
            half _Uyari;
            half _DokuOrta;
            half _DokuPay;
            half _Yumusat;
            half _Smoothness;
            half _LosTaban;
            half _KenarGuc;
            half _PaletGozu;
            half _HitFlash;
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
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fog
            #include "GlowbiteMatIsik.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);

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

            Varyings Vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 doku = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, _Yumusat).rgb;
                half isik = saturate(dot(doku, half3(0.2126, 0.7152, 0.0722)) / max(_DokuOrta, 0.01) * 0.5);
                half3 albedo = lerp(_KoyuRenk.rgb, _BaseColor.rgb, lerp(0.5, isik, _DokuPay));

                half3 n = normalize(i.normalWS + half3(0.0, 0.0001, 0.0));
                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, n, _Smoothness, _LosTaban, 0.3, false);
                half ters = max(1.0 - saturate(dot(n, GetWorldSpaceNormalizeViewDir(i.positionWS))), 0.0001);
                // Yere bakan yüz kenar almaz: çizgi karnı değil sırtı ve bacakları çizer.
                half kenar = pow(ters, 3.0) * smoothstep(-0.55, 0.25, n.y) * _KenarGuc;
                // Hüzmenin dışında gövde kısılır, içinde sıcak ışığı alır: vurulabilen böcek ilk bakışta ayrılır.
                half aydin = saturate(GB_FenerKonisi(i.positionWS.xz) * 1.5);
                half3 renk = albedo * (g.ana * lerp(0.70, 1.05, aydin) + g.ek) + g.parlak * half3(0.75, 0.82, 1.0) + _KenarRenk.rgb * (kenar * (1.0 - 0.55 * aydin));
                renk += (albedo * 0.6 + 0.05) * half3(1.0, 0.68, 0.34) * (aydin * saturate(n.y * 0.5 + 0.6));

                half sirt = smoothstep(0.40, 0.95, i.positionWS.y / max(_UyariBoy, 0.1));
                renk = lerp(renk, _UyariRenk.rgb, smoothstep(0.36, 0.72, ters) * sirt * _Uyari);

                half goz = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).r;
                renk = lerp(renk, _EmissionColor.rgb, smoothstep(0.35, 0.75, goz));
                half3 net = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                renk = lerp(renk, _GozRenk.rgb, smoothstep(0.42, 0.70, net.r - net.b) * _PaletGozu);
                renk = lerp(renk, half3(1.25, 0.82, 0.48), _HitFlash);
                renk = MixFog(renk, i.fogCoord);
                return half4(clamp(renk, half3(0.0, 0.0, 0.0), half3(2.0, 2.0, 2.0)), 1.0);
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
            #pragma vertex GVert
            #pragma fragment GFrag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 GVert(float4 p : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float4 h = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p.xyz), TransformObjectToWorldNormal(n), _LightDirection));
                return ApplyShadowClamping(h);
            }
            half4 GFrag(float4 p : SV_POSITION) : SV_Target { return 0; }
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
