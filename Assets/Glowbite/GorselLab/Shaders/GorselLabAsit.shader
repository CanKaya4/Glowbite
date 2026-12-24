Shader "Glowbite/GorselLabAsit"
{
    // Asit birikintisi: koyu taş çanakta ağır ağır kabaran yarı saydam sızıntı. Işıma düşüktür; neon ve ıslak parlama yoktur.
    // Köşe rengi: a = kıyıdan içeri doluluk (kıyıda 0).
    Properties
    {
        _Koyu ("Dip", Color) = (0.030, 0.055, 0.020, 1)
        _Orta ("Zehir Yesili", Color) = (0.215, 0.345, 0.050, 1)
        _Amber ("Amber Damar", Color) = (0.560, 0.330, 0.060, 1)
        _Kabuk ("Kiyi Tortusu", Color) = (0.330, 0.270, 0.075, 1)
        _Saydam ("Saydamlik", Range(0, 1)) = 0.90
        _Hiz ("Akis Hizi", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Koyu;
                half4 _Orta;
                half4 _Amber;
                half4 _Kabuk;
                half _Saydam;
                half _Hiz;
            CBUFFER_END
            float4 _GBDerinSis;
            half4 _GBDerinRenk;

            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 positionWS : TEXCOORD0; half dolu : TEXCOORD1; };

            float Karma(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030));
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            float Gurultu(float2 p)
            {
                float2 h = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Karma(h), Karma(h + float2(1, 0)), f.x), lerp(Karma(h + float2(0, 1)), Karma(h + float2(1, 1)), f.x), f.y);
            }

            Varyings Vert(Attributes i)
            {
                Varyings o;
                float3 w = TransformObjectToWorld(i.positionOS.xyz);
                float t = _Time.y * _Hiz;
                w.y += (sin(w.x * 2.7 + t * 1.3) * cos(w.z * 3.1 - t * 0.9) * 0.5 + 0.5) * 0.035 * i.color.a;
                o.positionWS = w;
                o.positionHCS = TransformWorldToHClip(w);
                o.dolu = i.color.a;
                return o;
            }

            // Kabarcık: hücrede şişer, tepesinde ince ışık taşır, sönerken kırık halka bırakır. x: kubbe, y: çizgi, z: ışık.
            half3 Kabarcik(float2 p, float t)
            {
                float2 h = floor(p);
                float a = Karma(h + 7.1), b = Karma(h + 19.7);
                if (a < 0.42) return half3(0, 0, 0);
                float2 m = h + 0.5 + (float2(b, Karma(h + 3.3)) - 0.5) * 0.36;
                float s = frac(t * (0.16 + 0.17 * b) + a * 5.0);
                float r = 0.31 * (0.55 + 0.45 * b) * smoothstep(0.0, 0.78, s);
                float2 d = p - m;
                float u = length(d) / max(r, 0.001);
                float son = smoothstep(0.86, 0.90, s);
                float ic = 1.0 - smoothstep(0.90, 1.0, u);
                float cizgi = smoothstep(0.66, 0.94, u) * ic;
                float isik = 1.0 - smoothstep(0.10, 0.34, length(d / max(r, 0.001) - float2(-0.30, 0.38)));
                float halka = (1.0 - smoothstep(0.0, 0.05, abs(length(d) - r * (1.0 + (s - 0.88) * 3.0)))) * (1.0 - smoothstep(0.90, 1.0, s));
                return lerp(half3(ic, cizgi, isik * ic), half3(0.0, halka * 0.7, 0.0), son) * smoothstep(0.05, 0.25, s);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float t = _Time.y * _Hiz;
                float2 p = i.positionWS.xz;
                float n1 = Gurultu(p * 1.25 + float2(t * 0.06, -t * 0.045));
                float n2 = Gurultu(p * 2.9 + n1 * 1.7 + float2(-t * 0.10, t * 0.07));
                float akis = n1 * 0.62 + n2 * 0.38;
                float dolu = i.dolu + (n2 - 0.5) * 0.22;
                half ort = smoothstep(0.03, 0.13, dolu);

                half3 renk = lerp(_Koyu.rgb, _Orta.rgb, smoothstep(0.26, 0.70, akis));
                half damar = 1.0 - smoothstep(0.012, 0.055, abs(akis - 0.52));
                renk = lerp(renk, _Amber.rgb, damar * 0.62);
                // Kıyıda kuruyan tortu: sızıntı taşa oturur, kesik kenar kalmaz.
                renk = lerp(_Kabuk.rgb * (0.6 + 0.6 * n2), renk, smoothstep(0.10, 0.36, dolu));

                half3 k = Kabarcik(p * 1.75, t) * smoothstep(0.25, 0.42, i.dolu);
                half3 k2 = Kabarcik(p * 3.3 + 11.0, t * 1.35) * smoothstep(0.22, 0.34, i.dolu);
                renk = lerp(renk, _Orta.rgb * 1.35, max(k.x, k2.x * 0.7) * 0.55);
                renk += _Amber.rgb * (k.y * 0.62 + k2.y * 0.34) + half3(0.40, 0.46, 0.20) * (k.z * 0.65 + k2.z * 0.35);

                float uzak = max(i.positionWS.z - _GBDerinSis.x, 0.0) + max(abs(i.positionWS.x - _GBDerinSis.w) - _GBDerinSis.y, 0.0) * 1.2;
                renk = lerp(renk, _GBDerinRenk.rgb, (1.0 - exp(-uzak * _GBDerinSis.z)) * 0.88);
                return half4(clamp(renk, half3(0.0, 0.0, 0.0), half3(1.2, 1.2, 1.2)), ort * _Saydam);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
