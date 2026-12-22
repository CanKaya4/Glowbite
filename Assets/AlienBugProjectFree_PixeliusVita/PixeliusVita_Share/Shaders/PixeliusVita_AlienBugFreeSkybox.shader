Shader "PixeliusVita/AlienBugFreeSkybox"
{
    Properties
    {
        [Header(Gradient)]
        _ZenithColor("Zenith Color", Color) = (0.025, 0.02, 0.07, 1)
        _SkyColor("Sky Color", Color) = (0.09, 0.055, 0.17, 1)
        _HorizonColor("Horizon Color", Color) = (0.36, 0.16, 0.30, 1)
        _HorizonGlowColor("Horizon Glow (Moon Side)", Color) = (0.20, 0.55, 0.50, 1)
        _GroundColor("Below Horizon Color", Color) = (0.035, 0.028, 0.045, 1)
        _HorizonHeight("Horizon Softness", Range(0.01, 1.0)) = 0.22
        _GroundSoftness("Ground Softness", Range(0.01, 1.0)) = 0.12
        _Exposure("Exposure", Range(0.0, 3.0)) = 1.0

        [Header(Nebula)]
        _NebulaColorA("Nebula Color A", Color) = (0.22, 0.75, 0.68, 1)
        _NebulaColorB("Nebula Color B", Color) = (0.55, 0.20, 0.62, 1)
        _NebulaScale("Nebula Scale", Range(0.5, 8.0)) = 2.4
        _NebulaIntensity("Nebula Intensity", Range(0.0, 2.0)) = 0.55
        _NebulaSpeed("Nebula Drift", Range(0.0, 0.1)) = 0.006

        [Header(Stars)]
        _StarDensity("Star Density", Range(50, 600)) = 260
        _StarIntensity("Star Intensity", Range(0.0, 4.0)) = 1.6
        _StarTwinkle("Star Twinkle", Range(0.0, 1.0)) = 0.6

        [Header(Moon)]
        _MoonDirection("Moon Direction", Vector) = (-0.45, 0.32, 0.83, 0)
        _MoonColor("Moon Color", Color) = (0.78, 1.0, 0.86, 1)
        _MoonSize("Moon Size", Range(0.005, 0.2)) = 0.06
        _MoonGlowColor("Moon Glow Color", Color) = (0.30, 0.75, 0.62, 1)
        _MoonGlow("Moon Glow", Range(0.0, 3.0)) = 0.9
        _MoonIntensity("Moon Intensity", Range(0.0, 6.0)) = 2.2
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dirOS : TEXCOORD0; };

            CBUFFER_START(UnityPerMaterial)
                float4 _ZenithColor, _SkyColor, _HorizonColor, _HorizonGlowColor, _GroundColor;
                float _HorizonHeight, _GroundSoftness, _Exposure;
                float4 _NebulaColorA, _NebulaColorB;
                float _NebulaScale, _NebulaIntensity, _NebulaSpeed;
                float _StarDensity, _StarIntensity, _StarTwinkle;
                float4 _MoonDirection, _MoonColor, _MoonGlowColor;
                float _MoonSize, _MoonGlow, _MoonIntensity;
            CBUFFER_END

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float Noise3(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = Hash31(i);
                float n100 = Hash31(i + float3(1, 0, 0));
                float n010 = Hash31(i + float3(0, 1, 0));
                float n110 = Hash31(i + float3(1, 1, 0));
                float n001 = Hash31(i + float3(0, 0, 1));
                float n101 = Hash31(i + float3(1, 0, 1));
                float n011 = Hash31(i + float3(0, 1, 1));
                float n111 = Hash31(i + float3(1, 1, 1));
                float a = lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y);
                float b = lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y);
                return lerp(a, b, f.z);
            }

            float Fbm(float3 p)
            {
                float v = 0.0;
                float amp = 0.55;
                for (int k = 0; k < 5; k++)
                {
                    v += Noise3(p) * amp;
                    p = p * 2.03 + 11.7;
                    amp *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.dirOS = input.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.dirOS);
                float h = dir.y;
                float3 moonDir = normalize(_MoonDirection.xyz);
                float moonSide = saturate(dot(normalize(float3(dir.x, 0.0, dir.z) + 1e-5), normalize(float3(moonDir.x, 0.0, moonDir.z) + 1e-5)) * 0.5 + 0.5);

                float up = saturate(h / _HorizonHeight);
                float3 horizon = lerp(_HorizonColor.rgb, _HorizonGlowColor.rgb, pow(moonSide, 3.0) * 0.8);
                float3 col = lerp(horizon, _SkyColor.rgb, smoothstep(0.0, 1.0, up));
                col = lerp(col, _ZenithColor.rgb, smoothstep(0.25, 1.0, h));

                float t = _Time.y * _NebulaSpeed;
                float neb = Fbm(dir * _NebulaScale + float3(t, t * 0.6, -t));
                float neb2 = Fbm(dir * _NebulaScale * 2.1 + float3(-t, 3.7, t));
                float band = saturate(1.0 - abs(dot(dir, normalize(float3(0.35, 0.55, -0.75)))) * 1.6);
                float nebMask = smoothstep(0.42, 0.85, neb) * band * saturate(h * 3.0 + 0.1);
                float3 nebCol = lerp(_NebulaColorA.rgb, _NebulaColorB.rgb, saturate(neb2 * 1.4 - 0.2));
                col += nebCol * nebMask * _NebulaIntensity;

                float3 sp = dir * _StarDensity;
                float3 cell = floor(sp);
                float3 local = frac(sp) - 0.5;
                float rnd = Hash31(cell);
                float3 offset = (float3(Hash31(cell + 7.1), Hash31(cell + 3.3), Hash31(cell + 5.9)) - 0.5) * 0.6;
                float d = length(local - offset);
                float star = smoothstep(0.08, 0.0, d) * step(0.965, rnd);
                float twinkle = lerp(1.0, 0.5 + 0.5 * sin(_Time.y * (2.0 + rnd * 6.0) + rnd * 40.0), _StarTwinkle);
                col += star * twinkle * _StarIntensity * saturate(h * 4.0) * lerp(float3(0.8, 0.9, 1.0), float3(1.0, 0.85, 0.7), Hash31(cell + 1.7));

                float md = dot(dir, moonDir);
                float moonAngle = acos(clamp(md, -1.0, 1.0));
                float disc = smoothstep(_MoonSize, _MoonSize * 0.92, moonAngle);
                float3 moonLocal = dir - moonDir * md;
                float crater = Fbm(moonLocal * 60.0 + 4.0);
                float limb = saturate(1.0 - moonAngle / _MoonSize);
                float3 moon = _MoonColor.rgb * (0.75 + 0.35 * crater) * (0.65 + 0.35 * sqrt(limb));
                col = lerp(col, moon * _MoonIntensity, disc);
                float glow = exp(-moonAngle * 9.0) * 0.6 + exp(-moonAngle * 30.0) * 0.8;
                col += _MoonGlowColor.rgb * glow * _MoonGlow * (1.0 - disc);

                float down = saturate(-h / _GroundSoftness);
                col = lerp(col, _GroundColor.rgb, smoothstep(0.0, 1.0, down));

                return half4(col * _Exposure, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
