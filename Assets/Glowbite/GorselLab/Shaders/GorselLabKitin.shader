Shader "Glowbite/GorselLabKitin"
{
    // GorselLab böceği: opsidyen lacivert / derin mor saten kitin. Fenerin sıcak rengi gövdeye binmez (çamurlu
    // kahverengi olmasın); renk yalnız gözde ve kabuk kenarındaki ince mor yansımada. Oyun sahneleri kullanmaz.
    Properties
    {
        [MainTexture] _BaseMap ("Doku", 2D) = "gray" {}
        _KoyuRenk ("Koyu Govde", Color) = (0.06, 0.05, 0.14, 1)
        [MainColor] _BaseColor ("Acik Govde", Color) = (0.15, 0.12, 0.30, 1)
        _DokuOrta ("Dokunun Ortalama Isigi", Range(0.01, 1)) = 0.07
        _DokuPay ("Doku Payi", Range(0, 1)) = 0.35
        _Yumusat ("Doku Yumusatma (mip)", Range(0, 4)) = 2
        _Smoothness ("Puruzsuzluk", Range(0, 0.6)) = 0.3
        _LosTaban ("Karanlikta Taban", Range(0, 1)) = 0.08
        _KenarRenk ("Kabuk Kenari Yansimasi", Color) = (0.34, 0.16, 0.58, 1)
        _KenarGuc ("Kenar Gucu", Range(0, 2)) = 0.8
        _EmissionMap ("Goz Maskesi", 2D) = "black" {}
        [HDR] _EmissionColor ("Maskedeki Goz", Color) = (0, 0, 0, 1)
        [HDR] _GozRenk ("Paletteki Goz", Color) = (2, 0.08, 0.55, 1)
        // Sırttaki organik damar (OrmanGecidi). Güç 0 iken gövde vitrindekiyle aynıdır.
        [NoScaleOffset] _DamarMap ("Damar Maskesi (r: damar, g: hale)", 2D) = "black" {}
        [HDR] _DamarRenk ("Sakin Damar", Color) = (0.62, 0.20, 1.15, 1)
        [HDR] _UyariRenk ("Hamle Uyarisi", Color) = (2, 0.10, 0.62, 1)
        _DamarGuc ("Damar Gucu", Range(0, 2)) = 0
        _Uyari ("Uyari (betik)", Range(0, 1)) = 0
        _HitFlash ("Isabet Parlamasi (betik)", Range(0, 1)) = 0
        [Toggle] _PaletGozu ("Gozu Paletten Oku", Float) = 0
        // Dokusu renk paleti olan gövdede (Tokmak) damar ikinci UV'den okunur.
        [Toggle] _DamarUV2 ("Damar Ikinci UV'de", Float) = 0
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
            half4 _DamarRenk;
            half4 _UyariRenk;
            half _DamarGuc;
            half _Uyari;
            half _HitFlash;
            half _DokuOrta;
            half _DokuPay;
            half _Yumusat;
            half _Smoothness;
            half _LosTaban;
            half _KenarGuc;
            half _PaletGozu;
            half _DamarUV2;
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
            #pragma multi_compile_fog
            #include "Assets/Glowbite/Shaders/GlowbiteMatIsik.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);
            TEXTURE2D(_DamarMap); SAMPLER(sampler_DamarMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogCoord : TEXCOORD3;
                float2 uvDamar : TEXCOORD4;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.uvDamar = lerp(o.uv, i.uv2, step(0.5, _DamarUV2));
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 doku = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, _Yumusat).rgb;
                half ton = saturate(dot(doku, half3(0.2126, 0.7152, 0.0722)) / max(_DokuOrta, 0.01) * 0.5);
                half3 albedo = lerp(_KoyuRenk.rgb, _BaseColor.rgb, lerp(0.5, ton, _DokuPay));

                half3 n = normalize(i.normalWS + half3(0.0, 0.0001, 0.0));
                half3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                // Ek ışıklar gri alınır (ekRenkPayi = 0): sıcak fener gövdeyi kahverengiye çekmez.
                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, n, _Smoothness, _LosTaban, 0.0, false);
                half3 renk = albedo * (g.ana + g.ek * 0.5) + g.parlak * half3(0.42, 0.40, 0.80);

                // Saten: fenere dönük sırtta geniş, soluk mor parlama.
                half aydin = saturate(GB_FenerKonisi(i.positionWS.xz) * 1.5);
                float2 d = _GBFenerYer.xy - i.positionWS.xz;
                half3 l = normalize(half3(d.x, 2.2, d.y));
                half3 h = normalize(l + v + half3(0.0, 0.0001, 0.0));
                half saten = pow(max(saturate(dot(n, h)), 0.0001), 18.0);
                renk += half3(0.085, 0.060, 0.190) * (saten * aydin);

                // Kabuk kenarında çok ince koyu mor yansıma.
                half ters = max(1.0 - saturate(dot(n, v)), 0.0001);
                renk += _KenarRenk.rgb * (pow(ters, 4.0) * smoothstep(-0.55, 0.25, n.y) * _KenarGuc);

                // Damar: çekirdek ince ve parlak, çevresindeki kabuk içten ışık alır. Uyarıda mor, eflatun-kızıla döner.
                half2 damar = SAMPLE_TEXTURE2D(_DamarMap, sampler_DamarMap, i.uvDamar).rg * step(0.001, _DamarGuc);
                half nefes = 0.88 + 0.12 * sin(_Time.y * 2.1 + dot(UNITY_MATRIX_M._m03_m23, float2(1.7, 2.3)) + i.positionWS.y * 5.0);
                half atim = 0.86 + 0.14 * sin(_Time.y * 34.0);
                half3 damarIsik = lerp(_DamarRenk.rgb * (_DamarGuc * nefes), _UyariRenk.rgb * (1.55 * atim), _Uyari);
                renk = lerp(renk, damarIsik, damar.r * saturate(0.75 + 0.25 * _Uyari));
                renk += damarIsik * (damar.g * (0.09 + 0.50 * _Uyari));
                // Kabuk kenarı da ısınır: arkadan bakışta bile uyarı okunur.
                renk += _UyariRenk.rgb * (_Uyari * _Uyari * pow(ters, 3.0) * 0.55);
                // Darbe: temiz sıcak beyaz-amber; gövdenin ışığı altta kalır, böcek düz silüete dönmez.
                renk = lerp(renk, half3(1.80, 1.16, 0.48) * (0.66 + 0.34 * saturate(n.y)), _HitFlash * 0.86);

                half goz = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).r;
                half3 gozAna = lerp(_EmissionColor.rgb, _UyariRenk.rgb * 1.6, _Uyari), gozPalet = lerp(_GozRenk.rgb, _UyariRenk.rgb * 1.6, _Uyari);
                renk = lerp(renk, gozAna, smoothstep(0.35, 0.75, goz));
                half3 net = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                renk = lerp(renk, gozPalet, smoothstep(0.42, 0.70, net.r - net.b) * _PaletGozu);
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
