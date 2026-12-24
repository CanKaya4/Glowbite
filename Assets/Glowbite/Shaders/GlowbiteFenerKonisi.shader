Shader "Glowbite/FenerKonisi"
{
    // Fener ışığı: tek mesh, tek çizim. uv.y 0..1 uzaklık, köşe y'si katman: 0 yerdeki yelpaze (uv.x -1..1 kenardan kenara),
    // 1 el hizasından açılan hacim konisi (uv.x -1..1 kesitin çevresi). Koninin alt yüzü yere değmez: zeminde kesik çizgi olmaz.
    // Açı ve menzil simülasyondan gelir. Işık merkezden kenara ve uca yumuşakça söner; vurulabilen sınırda (yan = 1, u = 1)
    // altıda biri kalır, gerisi mesh'in taşan tüyünde biter: sert çizgi yok ama nereye vurulduğu okunur. Derinlik dokusu istemez.
    // Mira'nın konisinde zemin payı küçüktür: yerdeki temiz kama KaroZemin'de çizilir. Işık Kapanı bütün katmanları kullanır.
    Properties
    {
        [HDR] _BaseColor ("Isik Rengi", Color) = (1, 0.72, 0.28, 1)
        _Zemin ("Zemin Yogunlugu", Range(0, 1)) = 0.34
        _Hava ("Hava Yogunlugu", Range(0, 1)) = 0.16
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
                float3 positionWS : TEXCOORD2;
                half3 normalWS : TEXCOORD3;
            };

            // El hizasındaki kaynak ve hacmin uçtaki yarı yüksekliği.
            #define KAYNAK_Y 0.98
            #define UC_Y 0.80
            #define UC_YARI 0.62

            Varyings Vert(Attributes i)
            {
                Varyings o;
                float katman = i.positionOS.y;
                float hava = saturate(katman);
                float cs, cc;
                sincos(i.uv.x * PI, cs, cc);
                float yariAci = _YariAci * 0.94;
                float aci = hava > 0.5 ? cs * yariAci : i.uv.x * _YariAci * YAN_TASMA;
                float r = lerp(0.35, _Menzil * lerp(UC_TASMA, 0.92, hava), i.uv.y);
                float yari = lerp(0.05, UC_YARI, i.uv.y);
                float y = hava > 0.5 ? lerp(KAYNAK_Y, UC_Y, i.uv.y) + cc * yari : 0.035;
                float s, c;
                sincos(aci, s, c);
                float3 yer = float3(s * r, y, c * r);
                // Basık kesitin normali: yanlarda yatay, sırtta yukarı.
                float3 n = float3(c * cs * yari, cc * r * min(yariAci, 1.0), -s * cs * yari) + float3(0.0, 0.0001, 0.0);
                o.positionWS = TransformObjectToWorld(yer);
                o.normalWS = TransformObjectToWorldDir(n);
                o.positionHCS = TransformWorldToHClip(o.positionWS);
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
                // Hacim: gövdenin yanına doğru (cos²) ve bakışa teğet yüzde söner; üst ve alt yüz üst üste binince ortası dolgun okunur.
                half cevre = cos(i.uv.x * PI);
                half bakis = abs(dot(normalize(i.normalWS), GetWorldSpaceNormalizeViewDir(i.positionWS)));
                half demet = 0.90 + 0.10 * sin(sin(i.uv.x * PI) * 7.0 + _Time.y * 0.5) * sin(u * 5.0 - _Time.y * 0.35);
                half boyuna = (1.0 - smoothstep(0.25, 1.0, u)) * (0.45 + 0.95 * (1.0 - u) * (1.0 - u)) * smoothstep(0.0, 0.10, u);
                half hava = cevre * cevre * smoothstep(0.0, 0.65, bakis) * boyuna * demet * _Hava;
                half guc = lerp(zemin, hava, i.katman) * _Guc;
                half ortu = (1.0 - i.katman) * _Ortu * sonum * lerp(1.0, 0.7, u);
                return half4(min(_BaseColor.rgb * guc, half3(0.7, 0.7, 0.7)), 1.0 - ortu);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
