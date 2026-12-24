Shader "Glowbite/GorselLabMat"
{
    // GorselLab vitrin sahnesinin KayKit yüzeyi: GlowbiteMatIsik ışık dili + üst/yan yüz tonu,
    // fenerin sıcak altın konisi ve uçurum dibine doğru kararma. Oyun sahneleri bu shader'ı kullanmaz.
    Properties
    {
        [MainTexture] _BaseMap ("Palet", 2D) = "white" {}
        [MainColor] _BaseColor ("Ust Yuz", Color) = (0.20, 0.25, 0.34, 1)
        _YanRenk ("Yan Yuz", Color) = (0.12, 0.15, 0.23, 1)
        _IkinciRenk ("Sicak Palet Alani (govde, ahsap)", Color) = (0.12, 0.09, 0.12, 1)
        _IkinciPay ("Sicak Alan Payi", Range(0, 1)) = 0
        _DokuOrta ("Paletin Ortalama Isigi", Range(0.01, 1)) = 0.25
        _DokuPay ("Palet Tonu Payi", Range(0, 1)) = 0.4
        _Smoothness ("Puruzsuzluk", Range(0, 0.6)) = 0.18
        _LosTaban ("Karanlikta Taban", Range(0, 1)) = 0.02
        _KenarRenk ("Ay Kenar Isigi", Color) = (0.30, 0.42, 0.66, 1)
        _KenarGuc ("Kenar Gucu", Range(0, 2)) = 0.12
        _FenerPay ("Fener Konisi Payi", Range(0, 2)) = 1
        _Yuzlu ("Yuzlu Low-Poly Golgeleme", Range(0, 1)) = 0
        _DerinUst ("Kararma Baslangic Y", Float) = -0.1
        _DerinBoy ("Kararma Boyu", Float) = 1.4
        _DerinKoyu ("Kararma Gucu", Range(0, 1)) = 0.7
        [HDR] _EmissionColor ("Isima", Color) = (0, 0, 0, 1)
        _KoseRenk ("Rengi Koseden Al (birlesik cevre)", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _YanRenk;
            half4 _IkinciRenk;
            half4 _KenarRenk;
            half4 _EmissionColor;
            half _IkinciPay;
            half _DokuOrta;
            half _DokuPay;
            half _Smoothness;
            half _LosTaban;
            half _KenarGuc;
            half _FenerPay;
            float _DerinUst;
            float _DerinBoy;
            half _DerinKoyu;
            half _Yuzlu;
            half _KoseRenk;
        CBUFFER_END
        // GorselLabSahne yazar. Sis: x derinlik başlangıcı (z), y yan başlangıcı (|x|), z yoğunluk, w yan ölçünün ortası.
        float4 _GBDerinSis;
        half4 _GBDerinRenk;
        // Kademeli haritada Mira'nın bastığı zeminin yüksekliği (FenerGorunumu yazar); vitrinde 0.
        float _GBFenerTaban;
        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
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
            #pragma multi_compile_instancing
            #include "Assets/Glowbite/Shaders/GlowbiteMatIsik.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogCoord : TEXCOORD3;
                half4 kose : TEXCOORD4;
            };

            struct RenkliGirdi
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                half4 renk : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // Zemin kaması simülasyon hüzmesinden daha keskin çizilir: kenar kısa, yumuşak bir şeritte söner.
            half Koni(float2 xz)
            {
                float2 p = xz - _GBFenerYer.xy;
                float r = max(length(p), 0.001);
                float yan = acos(clamp(dot(p / r, _GBFenerYon.xy), -1.0, 1.0)) / max(_GBFenerYon.z, 0.05);
                float u = r / max(_GBFenerYer.z, 0.1);
                float yakin = 1.0 - saturate(u);
                return (1.0 - smoothstep(0.86, 1.06, yan)) * (1.0 - smoothstep(0.66, 1.08, u)) * smoothstep(0.25, 1.1, r)
                    * (0.82 + 0.18 * (1.0 - saturate(yan))) * (0.92 + 0.45 * yakin * yakin) * _GBFenerYer.w;
            }

            Varyings Vert(RenkliGirdi i)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(i);
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionHCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.fogCoord = ComputeFogFactor(p.positionCS.z);
                // Birleşik çevre: rgb üst yüzün karekökü, a yan yüzün üst yüze oranı. Kapalıyken köşe rengi okunmaz.
                o.kose = lerp(half4(1.0, 1.0, 1.0, 1.0), half4(i.renk.rgb * i.renk.rgb, i.renk.a), _KoseRenk);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 palet = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb;
                half ton = lerp(1.0, clamp(dot(palet, half3(0.2126, 0.7152, 0.0722)) / _DokuOrta, 0.55, 1.6), _DokuPay);
                half3 n = normalize(i.normalWS + half3(0.0, 0.0001, 0.0));
                // Yumuşak normalli modeller üçgen yüzlerinden aydınlanır: mesh kopyalanmaz.
                half3 yuz = normalize(cross(ddy(i.positionWS), ddx(i.positionWS)) + float3(0.0, 0.000001, 0.0));
                yuz *= dot(yuz, n) < 0.0 ? -1.0 : 1.0;
                n = normalize(lerp(n, yuz, _Yuzlu) + half3(0.0, 0.0001, 0.0));
                half3 albedo = lerp(_YanRenk.rgb * i.kose.a, _BaseColor.rgb, smoothstep(0.35, 0.85, n.y)) * i.kose.rgb * ton;
                half sicak = smoothstep(0.05, 0.18, palet.r - palet.g) * _IkinciPay;
                albedo = lerp(albedo, _IkinciRenk.rgb * ton, sicak);

                GBIsik g = GB_Topla(i.positionWS, i.positionHCS, n, _Smoothness, _LosTaban, 0.85, false);
                half3 renk = albedo * (g.ana + g.ek) + g.parlak;

                half ters = max(1.0 - saturate(dot(n, GetWorldSpaceNormalizeViewDir(i.positionWS))), 0.0001);
                renk += _KenarRenk.rgb * (ters * ters * ters * smoothstep(-0.3, 0.3, n.y) * _KenarGuc);

                // Fener: kaynağa bakan yüzler sıcak altını alır, yükseğe doğru söner; albedo griye çekilir ki çamurlaşmasın.
                float2 d = _GBFenerYer.xy - i.positionWS.xz;
                half3 l = normalize(half3(d.x, 1.9, d.y));
                half lamb = saturate(dot(n, l)) * 0.85 + 0.15;
                half boy = 1.0 - smoothstep(1.1, 2.8, i.positionWS.y - _GBFenerTaban);
                half f = Koni(i.positionWS.xz) * boy * lamb * _FenerPay;
                half gri = dot(albedo, half3(0.2126, 0.7152, 0.0722));
                // Hüzme içinde gece mavisi geri çekilir: altın, mavinin üstüne binip çamurlaşmaz.
                renk *= lerp(half3(1.0, 1.0, 1.0), half3(1.0, 0.90, 0.62), saturate(f));
                renk += (lerp(albedo, gri.xxx, 0.7) * 2.6 + 0.038) * half3(1.0, 0.74, 0.24) * f;

                half derin = saturate((_DerinUst - i.positionWS.y) / max(_DerinBoy, 0.01));
                renk *= 1.0 - derin * _DerinKoyu;
                renk += _EmissionColor.rgb;
                renk = MixFog(renk, i.fogCoord);
                // Üst, yan ve dip derinliği: üstel olarak petrol-kömür sise karışır.
                float uzak = max(i.positionWS.z - _GBDerinSis.x, 0.0) + max(abs(i.positionWS.x - _GBDerinSis.w) - _GBDerinSis.y, 0.0) * 1.2 + max(-i.positionWS.y, 0.0) * 0.7;
                renk = lerp(renk, _GBDerinRenk.rgb, (1.0 - exp(-uzak * _GBDerinSis.z)) * 0.88);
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 GVert(Attributes i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float4 h = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.positionOS.xyz), TransformObjectToWorldNormal(i.normalOS), _LightDirection));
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
            #pragma multi_compile_instancing
            float4 DVert(Attributes i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i);
                return TransformObjectToHClip(i.positionOS.xyz);
            }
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
            #pragma multi_compile_instancing
            struct NV { float4 pos : SV_POSITION; half3 n : TEXCOORD0; };
            NV NVert(Attributes i)
            {
                NV o;
                UNITY_SETUP_INSTANCE_ID(i);
                o.pos = TransformObjectToHClip(i.positionOS.xyz);
                o.n = TransformObjectToWorldNormal(i.normalOS);
                return o;
            }
            half4 NFrag(NV i) : SV_Target { return half4(normalize(i.n), 0.0); }
            ENDHLSL
        }
    }
    FallBack Off
}
