#ifndef GLOWBITE_MAT_ISIK_INCLUDED
#define GLOWBITE_MAT_ISIK_INCLUDED
// Minimalist low-poly sahnenin tek ışık dili: zemin, dekor, böcek, kasa ve Mira aynı mat yüzeyi kullanır.
// Çağıran geçiş, ana ışık gölgesi ve ek ışık anahtarlarını kendi pragma'larıyla açar.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// FenerGorunumu her kare yazar. Yer: xy dünya xz'si, z menzil, w güç. Yon: xy yön, z yarı açı (radyan).
float4 _GBFenerYer;
float4 _GBFenerYon;

struct GBIsik
{
    half3 ana;    // ortam + ana ışık
    half3 ek;     // nokta ve fener ışıkları
    half3 parlak; // geniş, zayıf mat parıltı
};

// Yakın ışıkta yüzey beyaza yanmaz: katkı üst sınıra yumuşakça oturur, tonu değişmez.
half3 GB_Sikistir(half3 c)
{
    return c / (1.0 + 0.55 * max(c.r, max(c.g, c.b)));
}

half GB_Parilti(half3 n, half3 v, half3 l, half puruzsuz)
{
    half3 h = normalize(l + v + half3(0.0, 0.0001, 0.0));
    return pow(max(saturate(dot(n, h)), 0.0001), exp2(1.0 + 9.0 * puruzsuz)) * puruzsuz * 0.5;
}

// ekRenkPayi: ek ışığın kendi renginden ne kadar alınır (koyu indigo gövde amber ışıkta pembeye kaymasın).
// spotAtla: zemin, fenerin lekesini değil aşağıdaki temiz koniyi çizer.
GBIsik GB_Topla(float3 positionWS, float4 positionHCS, half3 n, half puruzsuz, half losTaban, half ekRenkPayi, bool spotAtla)
{
    GBIsik o;
    half3 v = GetWorldSpaceNormalizeViewDir(positionWS);
    float2 ekran = GetNormalizedScreenSpaceUV(positionHCS);
    Light ana = GetMainLight(TransformWorldToShadowCoord(positionWS));
    // Sera çatısının çıtaları: ana ışığın çerezi yerde ve gövdelerde aynı yumuşak kafesi çizer.
    #if defined(_LIGHT_COOKIES)
    ana.color *= SampleMainLightCookie(positionWS);
    #endif
    half ndl = saturate(dot(n, ana.direction)) * ana.shadowAttenuation;
    o.ana = max(SampleSH(n), half3(0.0, 0.0, 0.0)) + losTaban + ana.color * ndl;
    o.parlak = ana.color * (GB_Parilti(n, v, ana.direction, puruzsuz) * ndl);
    o.ek = half3(0.0, 0.0, 0.0);

    #if defined(_ADDITIONAL_LIGHTS)
    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.normalizedScreenSpaceUV = ekran;
    uint pixelLightCount = GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(pixelLightCount)
        #if USE_CLUSTER_LIGHT_LOOP
        int sira = lightIndex;
        #else
        int sira = GetPerObjectLightIndex(lightIndex);
        #endif
        // Nokta ışığında açı katsayısı sıfırdır.
        half payda = (spotAtla && _AdditionalLightsAttenuation[sira].z > 0.0001) ? 0.0 : 1.0;
        Light ek = GetAdditionalLight(lightIndex, positionWS);
        half3 renk = lerp(dot(ek.color, half3(0.2126, 0.7152, 0.0722)).xxx, ek.color, ekRenkPayi);
        half3 katki = GB_Sikistir(renk * (ek.distanceAttenuation * saturate(dot(n, ek.direction)))) * payda;
        o.ek += katki;
        o.parlak += katki * GB_Parilti(n, v, ek.direction, puruzsuz);
    LIGHT_LOOP_END
    #endif

    #if defined(_SCREEN_SPACE_OCCLUSION)
    half golge = SampleAmbientOcclusion(ekran);
    o.ana *= golge;
    o.ek *= golge;
    #endif
    return o;
}

// Zemindeki fener hüzmesi: kaynağın dibinde en parlak, kenara ve uca doğru uzun ve yumuşak söner.
// Vurulabilen sınırda (yan = 1, u = 1) yaklaşık yedide biri kalır; nereye vurulduğu okunur.
half GB_FenerKonisi(float2 xz)
{
    float2 p = xz - _GBFenerYer.xy;
    float r = max(length(p), 0.001);
    float yan = acos(clamp(dot(p / r, _GBFenerYon.xy), -1.0, 1.0)) / max(_GBFenerYon.z, 0.05);
    float u = r / max(_GBFenerYer.z, 0.1);
    float kenar = 1.0 - smoothstep(0.56, 1.14, yan);
    float uc = 1.0 - smoothstep(0.55, 1.14, u);
    float gobek = 1.0 - saturate(yan);
    float yakin = 1.0 - saturate(u);
    // Işık havuzu: demetin yere oturduğu orta bölge hafifçe dolgundur, oradan her yöne pürüzsüz söner.
    float havuz = (u - 0.42) / 0.27;
    return kenar * uc * smoothstep(0.15, 0.9, r) * (0.72 + 0.28 * gobek) * (0.40 + 1.15 * yakin * yakin + 0.34 * exp(-havuz * havuz) * gobek) * _GBFenerYer.w;
}
#endif
