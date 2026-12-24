Shader "Glowbite/FenerKonisi"
{
    // Fener ışığı: tek mesh, tek çizim. uv.x -1..1 koninin kenarları, uv.y 0..1 uzaklık, köşe y'si katman (0 zemin, 1 ve 2 hava).
    // Açı ve menzil simülasyondan gelir. Işık merkezden kenara ve uca yumuşakça söner; vurulabilen sınırda (yan = 1, u = 1)
    // altıda biri kalır, gerisi mesh'in taşan tüyünde biter: sert çizgi yok ama nereye vurulduğu okunur. Derinlik dokusu istemez.
    // Mira'nın konisinde zemin payı küçüktür: yerdeki temiz kama KaroZemin'de çizilir. Işık Kapanı bütün katmanları kullanır.
    Properties
    {
        [HDR] _BaseColor ("Isik Rengi", Color) = (1, 0.72, 0.28, 1)
        _Zemin ("Zemin Yogunlugu", Range(0, 1)) = 0.34
        _Hava ("Hava Yogunlugu", Range(0, 1)) = 0.13
        _Ortu ("Gece Mavisini Cekme", Range(0, 0.9)) = 0.5
        _YariAci ("Yari Aci (radyan)", Float) = 0.61
        _Menzil ("Menzil", Float) = 7.5
        _Guc ("Anlik Guc", Range(0, 3)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" "IgnoreProjector" = "True" }
        // Alfa zeminin ne kadar kaldığıdır: gece mavisi konide çekilir, altın ışık griye dönmez. Taş dokusu spotla görünür kalır.
        Blend One SrcAlpha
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
                half _Zemin;
                half _Hava;
                half _Ortu;
                float _YariAci;
                float _Menzil;
                half _Guc;
            CBUFFER_END

            // Mesh'in oynanış sınırından taşma payı: sönüm burada sıfıra iner.
            #define YAN_TASMA 1.22
            #define UC_TASMA 1.16

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half katman : TEXCOORD1;
            };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                float katman = i.positionOS.y;
                float hava = saturate(katman);
                float aci = i.uv.x * _YariAci * lerp(YAN_TASMA, 0.92, hava);
                float r = lerp(0.35, _Menzil * lerp(UC_TASMA, 0.86, hava), i.uv.y);
                float y = 0.035;
                if (katman > 1.5) y = lerp(1.05, 1.55, i.uv.y);
                else if (katman > 0.5) y = lerp(1.0, 0.4, i.uv.y);
                float s, c;
                sincos(aci, s, c);
                o.positionHCS = TransformObjectToHClip(float3(s * r, y, c * r));
                o.uv = i.uv;
                o.katman = hava;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half yan = abs(i.uv.x);
                half u = i.uv.y;
                // Zemin: göbek sıcak, iki eksende de uzun ve eğrisel sönüm. Hava: ortası dolgun, kenarı daha erken biter.
                half sonum = (1.0 - smoothstep(0.42, YAN_TASMA, yan * YAN_TASMA)) * (1.0 - smoothstep(0.50, UC_TASMA, u * UC_TASMA));
                sonum *= smoothstep(0.0, 0.09, u);
                half gobek = 1.0 - saturate(yan * 1.5);
                half zemin = sonum * lerp(1.0, 0.55, u) * (0.82 + 0.34 * gobek * gobek) * _Zemin;
                half demet = 0.86 + 0.14 * sin(i.uv.x * 11.0 + _Time.y * 0.7) * sin(i.uv.x * 5.0 - _Time.y * 0.43);
                half dolgun = 1.0 - yan * yan;
                half hava = dolgun * dolgun * dolgun * (1.0 - u) * (1.0 - u * 0.5) * (1.0 + 0.6 * (1.0 - u) * (1.0 - u)) * smoothstep(0.0, 0.12, u) * demet * _Hava;
                half guc = lerp(zemin, hava, i.katman) * _Guc;
                half ortu = (1.0 - i.katman) * _Ortu * sonum * lerp(1.0, 0.7, u);
                return half4(min(_BaseColor.rgb * guc, half3(0.7, 0.7, 0.7)), 1.0 - ortu);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
