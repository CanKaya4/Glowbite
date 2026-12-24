Shader "Glowbite/KaroZemin"
{
    // Dokusuz maket taş: 1,2–1,5 birimlik, sırası kaydırılmış pahlı bloklar ve yumuşak arduvaz derz.
    // Pah normali eğer; ay ışığı ve fener blok kenarını gerçekten aydınlatır. Desen dünya konumundan gelir, parça sınırında
    // kesilmez. Fener konisi burada çizilir: bloklar ışığın içinde de okunur.
    Properties
    {
        [MainColor] _BaseColor ("Karo Rengi", Color) = (0.20, 0.31, 0.35, 1)
        _DerzRenk ("Derz Rengi", Color) = (0.09, 0.16, 0.19, 1)
        _Karo ("Blok Boyu (birim)", Range(0.5, 4)) = 1.35
        _Derz ("Derz Yari Genisligi", Range(0.005, 0.08)) = 0.024
        _Pah ("Pah Genisligi", Range(0.01, 0.2)) = 0.075
        _PahEgim ("Pah Egimi", Range(0, 1)) = 0.5
        _TonFarki ("Bloklar Arasi Ton Farki", Range(0, 0.3)) = 0.045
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
            float _Pah;
            half _PahEgim;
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
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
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

            float Rastgele(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

            // egim: taşın yüzey normalinin yataydaki sapması (pah + blok başına çok hafif yatıklık).
            half3 Karo(float2 w, out half2 egim)
            {
                float sira = floor(w.y / _Karo);
                float u = w.x / _Karo + frac(sira * 0.5) + 0.3 * Rastgele(float2(sira, 3.7));
                // Dikey derzler ızgaradan %12'ye kadar kayar: bloklar 1,2–1,5 birim arasında değişir.
                float k = floor(u);
                if (u < k + 0.12 * Rastgele(float2(k, sira))) k -= 1.0;
                float sol = k + 0.12 * Rastgele(float2(k, sira));
                float sag = k + 1.0 + 0.12 * Rastgele(float2(k + 1.0, sira));
                float4 uzak = float4((u - sol) * _Karo, (sag - u) * _Karo, w.y - sira * _Karo, (sira + 1.0) * _Karo - w.y);
                float d = min(min(uzak.x, uzak.y), min(uzak.z, uzak.w));
                float2 fw = fwidth(w);
                float aa = max(max(fw.x, fw.y), 0.0005);

                float4 pah = 1.0 - smoothstep(_Derz, _Derz + _Pah + aa, uzak);
                float no = Rastgele(float2(k + 17.0, sira));
                float no2 = Rastgele(float2(sira, k + 5.0));
                egim = half2(pah.y - pah.x, pah.w - pah.z) * _PahEgim + (half2(no, no2) - 0.5) * 0.05;

                half3 tas = _BaseColor.rgb * (1.0 + (no - 0.5) * 2.0 * _TonFarki);
                // Derze inen kenar hafifçe koyulaşır: blok zemine oturur, ızgara çizgisi gibi durmaz.
                tas *= lerp(0.88, 1.0, smoothstep(_Derz, _Derz + 0.16, d));
                return lerp(_DerzRenk.rgb, tas, smoothstep(_Derz * 0.35 - aa, _Derz * 1.35 + aa, d));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half2 egim;
                half3 albedo = Karo(i.positionWS.xz, egim);
                half3 n = normalize(normalize(i.normalWS) + half3(egim.x, 0.0, egim.y));
                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, n, _Smoothness, 0.0, 1.0, true);
                // Petrol taş altın ışıkta zeytine döner; sıcak ışık taşın yalnız açık-koyusunu alır.
                half3 notr = lerp(albedo, dot(albedo, half3(0.2126, 0.7152, 0.0722)).xxx, 0.8);

                half koni = GB_FenerKonisi(i.positionWS.xz);
                half3 fener = half3(0.0, 0.0, 0.0);
                if (koni > 0.001)
                {
                    // Fenere bakan pah parlar, sırtı söner; blok yüzü geniş ve mat bir yansıma verir.
                    half3 yon = normalize(half3(_GBFenerYer.x - i.positionWS.x, 1.0, _GBFenerYer.y - i.positionWS.z));
                    half pah = clamp(dot(n, yon) / max(yon.y, 0.2), 0.65, 1.45);
                    half3 ton = lerp(half3(0.86, 0.95, 1.10), half3(1.08, 1.0, 0.86), saturate(koni));
                    half3 isik = _FenerRenk.rgb * ton * koni;
                    // Taşın yalnız açık-koyusu kullanılır: petrol karışırsa altın zeytine ve beje döner.
                    half tas = dot(albedo, half3(0.2126, 0.7152, 0.0722));
                    fener = isik * (tas * pah + 0.10 * GB_Parilti(n, GetWorldSpaceNormalizeViewDir(i.positionWS), yon, 0.35));
                }
                // Hüzmenin içinde gece mavisi çekilir: altın griye ya da beje kaymaz.
                half3 renk = albedo * g.ana * (1.0 - 0.6 * saturate(koni * 1.4)) + notr * g.ek + fener + g.parlak * 0.12;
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
