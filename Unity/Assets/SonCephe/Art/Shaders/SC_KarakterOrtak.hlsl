// SON CEPHE – karakter ve kıyafet gölgelendiricilerinin ortak bölümü. Kurallar web'den birebir çevrildi:
// kiyafet.js (bölge boyama), sivil61.js, kostum50.js (kumaş, parıltı), uniforma55.js, eldiven.js, rpmodel.js (RP malzemesi), game.js › rimify (kenar ışığı).
// Köşe kanalları (SCWebAgEk yazar): UV1 bağlama duruşundaki web konumu (ölçeksiz) ya da sivil kalıp yeri · UV2 iki bayt/sayı paketli bölge ya da malzeme + salınım ·
// UV3 eldiven kutusundaki yer + normal.y ya da kumaş ağırlığı + sekizyüzlü normal. Web ekseni: x ters.
#ifndef SC_KARAKTER_ORTAK
#define SC_KARAKTER_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half _Ruf, _Met, _Isi, _Nab, _EnvGuc, _Can, _Mavi, _Dokulu, _Cull;
    // bölge renkleri (doğrusal): üst, pantolon, bot, eldiven
    half4 _KU1, _KU2, _KP1, _KP2, _KB1, _KB2, _KE1, _KE2, _KK;
    // sivil: üst, alt, ayakkabı rengi · hangi bölge boyanır · uzun paça, uzun kol, çizgi · kumaş eldiven
    half4 _SR0, _SR1, _SR2, _SAc, _SUz, _SEl, _Ten, _SOrt;
    half4 _Kam0, _Kam1, _Kam2, _Kam3, _KamAc;   // kamuflaj: üst ve alt parçanın ikinci, üçüncü rengi · hangisi kamuflajlı
    float4 _SOl; float _KolUcu;
    // eldiven deseni: x metal y pürüz z ışıma w açık renk · avuç · açık mı
    half4 _EldM, _EldD; half _EldA;   // _EldA: 0 yok, yoksa karakterin boy ölçeği
    half _Dus;                    // düşman üniforması
    // kumaş: K uzayı = karakterin web uzayı (ölçeksiz)
    float4 _KYer, _KDon;          // xyz dünya yeri, w ölçek · dönüş
    float4 _KBac0, _KBac1, _KBac2, _KBac3, _KBac4, _KBac5, _KAsa, _KRz, _KKu;
    float4 _Kanat;                // x kanat açısı, y uç açısı
    float4 _KIs;                  // Firavun selamı: x ışık yüksekliği, y güç
CBUFFER_END
float _SCRimK, _SCRimZ, _SCTonTersi, _SCZaman;   // KarakterYonetici yazar: 0 lobi 1 maç · dürbün · ton eşleme (0 yok, 1 URP ACES, 2 web'in ACES'i: RenkYonetici) · saat
TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
TEXTURE2D(_KabMap); SAMPLER(sampler_KabMap);
TEXTURE2D(_Maske); SAMPLER(sampler_Maske);
TEXTURE2D(_EldTex); SAMPLER(sampler_EldTex);

struct Giris
{
    float4 yer : POSITION; float3 normal : NORMAL; float4 egim : TANGENT; half4 renk : COLOR;
    float2 uv : TEXCOORD0; float4 u1 : TEXCOORD1; float4 u2 : TEXCOORD2; float4 u3 : TEXCOORD3;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
struct KoseSonuc { float3 ws; float3 nW; float4 bolge; float4 mal; float4 sal; };

// ---- kamuflaj lekeleri (sivil61.js › FS_KAM ile aynı sayılar); p: dinlenme pozundaki web yeri
float SCKamH(float x, float y, float z) { return frac(x * y * z * (x + y + z)); }
float SCKamN(float3 x)
{
    float3 i = floor(x), f = frac(x); f = f * f * (3.0 - 2.0 * f);
    float4 a = frac(float4(i.x, i.x + 1.0, i.y, i.y + 1.0) * 0.3183099 + 0.1) * 17.0; float2 z = frac(float2(i.z, i.z + 1.0) * 0.3183099 + 0.1) * 17.0;
    return lerp(lerp(lerp(SCKamH(a.x, a.z, z.x), SCKamH(a.y, a.z, z.x), f.x), lerp(SCKamH(a.x, a.w, z.x), SCKamH(a.y, a.w, z.x), f.x), f.y),
                lerp(lerp(SCKamH(a.x, a.z, z.y), SCKamH(a.y, a.z, z.y), f.x), lerp(SCKamH(a.x, a.w, z.y), SCKamH(a.y, a.w, z.y), f.x), f.y), f.z);
}
half3 SCKamuflaj(half3 t, half3 b, half3 c, float3 p)
{
    float n = SCKamN(p * float3(30, 40, 30) + 11.0) * .68 + SCKamN(p * float3(75, 95, 75) + 5.0) * .32, m = SCKamN(p * float3(36, 50, 36) + 37.0) * .66 + SCKamN(p * float3(90, 110, 90) + 19.0) * .34;
    t = lerp(t, b, smoothstep(.50, .53, n)); return lerp(t, c, smoothstep(.585, .61, m));
}

float2 Ac2(float v) { v = floor(v + .5); float y = floor(v / 256.0); return float2(v - y * 256.0, y) / 255.0; }
float4 Ac4(float2 v) { return float4(Ac2(v.x), Ac2(v.y)); }
float3 AyYuz(float2 e) { float3 n = float3(e, 1.0 - abs(e.x) - abs(e.y)); float t = saturate(-n.z); n.x += n.x >= 0 ? -t : t; n.y += n.y >= 0 ? -t : t; return normalize(n); }
float3 Dondur(float4 q, float3 v) { return v + 2.0 * cross(q.xyz, cross(q.xyz, v) + q.w * v); }
float3 Ters(float3 v) { return float3(-v.x, v.y, v.z); }

#ifdef _KUMAS
// ---- kumaş (kostum50.js › KVS, VS). Web'de deri matrisi köşede bilinir; Unity deriyi önceden işler. Kumaş ağında TANGENT = (0,-1,0): deri matrisinden
// geçmiş hâli web'deki a0'ın kendisidir (astar ve dış yüz aynı sonucu alır). Yatay yön, işlenmiş normalden bulunur; normal dikse en kısa dönüş kullanılır
struct Deri { float3 a, e, g, e0, g0; };
Deri DeriKur(float3 n0, float3 n, float3 a)
{
    Deri d; d.a = a; float3 A = float3(0, -1, 0), k = cross(A, a);
    float3 h0 = float3(n0.x, 0, n0.z), h = n - a * dot(n, a); float b0 = length(h0), b = length(h);
    d.e0 = b0 > .01 ? h0 / b0 : float3(1, 0, 0);
    float3 y = d.e0 + cross(k, d.e0) + cross(k, cross(k, d.e0)) / max(1.0 + dot(A, a), .05);
    d.e = lerp(y, b > .01 ? h / b : y, smoothstep(.15, .4, b0)); d.e = normalize(d.e - a * dot(d.e, a) + 1e-6);
    d.g0 = cross(A, d.e0); d.g = cross(a, d.e); return d;
}
float3 DeriDon(Deri d, float3 v) { return d.a * -v.y + d.e * dot(d.e0, v) + d.g * dot(d.g0, v); }
float3 BacakUstu(float3 p, float3 o, float4 A, float4 B)
{
    float3 ab = B.xyz - A.xyz; float L = max(dot(ab, ab), 1e-6), t = saturate(dot(p - A.xyz, ab) / L), r = lerp(A.w, B.w, t);
    float3 a = ab / sqrt(L), q = p - A.xyz - ab * t, ob = o - a * dot(o, a); float n = length(ob);
    if (n < .2) return p;
    ob /= n;
    float h = dot(q, ob), lat = sqrt(max(dot(q, q) - h * h, 0.0)), nd = sqrt(max(r * r - lat * lat, 0.0));
    if (h >= nd) return p;
    return p + ob * (nd - h) * (1.0 - smoothstep(r * .85, r * 1.9, lat)) * smoothstep(.2, .45, n);
}
float3 Ortu(float3 p, float4 A, float4 B)
{
    float3 ab = B.xyz - A.xyz, asa = _KAsa.xyz; float L = max(dot(ab, ab), 1e-6), k = smoothstep(.08, .6, 1.0 - dot(ab, asa) / sqrt(L)), t = saturate(dot(p - A.xyz, ab) / L), r = lerp(A.w, B.w, t);
    float3 q = p - A.xyz - ab * t; float y = -dot(q, asa), d = length(q + asa * y);
    return asa * max(0.0, y - (d < r ? sqrt(max(0.0, r * r - d * d)) : (r - d) * 2.6)) * k;
}
float DerinK(float4 A, float4 B) { return smoothstep(.72, 1.0, 1.0 - dot(normalize(B.xyz - A.xyz), _KAsa.xyz)); }
float OrtuK(float4 A, float4 B) { return smoothstep(.08, .6, 1.0 - dot(normalize(B.xyz - A.xyz), _KAsa.xyz)); }
float3 Bacaklar(float3 q, float3 o)
{
    q = BacakUstu(q, o, _KBac0, _KBac1); q = BacakUstu(q, o, _KBac1, _KBac2);
    q = BacakUstu(q, o, _KBac3, _KBac4); return BacakUstu(q, o, _KBac4, _KBac5);
}
float3 Kumas(float3 p, float3 yer, float4 sal, Deri d)
{
    if (sal.x <= .004 || _KKu.w <= .5) return p;
    float3 asa = _KAsa.xyz; float kl = sal.y * .8, es = sal.x;
    float3 a0 = d.a, o = normalize(DeriDon(d, float3(yer.x, 0, yer.z - .012)) + 1e-6);
    float3 yn = normalize(a0 * (1.0 - es * .8) + (asa + _KRz.xyz) * es * .8 + a0 * .02);
    p += (yn - a0) * kl;
    #ifdef _ETEK
    p -= yn * kl * .45 * _KKu.x;
    #else
    p -= yn * kl * sal.w * _KKu.x;
    #endif
    float f = _SCZaman * 2.1 + yer.y * 11.0 + sign(yer.x) * .7;
    p += (o * sin(f) + normalize(DeriDon(d, float3(1, 0, 0))) * sin(f * .77 + 1.3) * .7) * es * kl * _KKu.z;
    #ifndef _ETEK
    if (sal.z > .02 && yer.z > .03)
    {
        float3 X = normalize(DeriDon(d, float3(1, 0, 0))), F = normalize(DeriDon(d, float3(0, 0, 1))), pc = p - X * yer.x; float it = 0.0;
        for (int k = 0; k < 3; k++) { float3 q0 = pc + X * (float(k) - 1.0) * .040; it = max(it, dot(Bacaklar(q0, F) - q0, F)); }
        p += F * it * sal.z;
    }
    else
    #endif
    if (sal.z > .02)
    {
        float3 p0 = p;
        #ifdef _ETEK
        float sg = smoothstep(-.075, .075, yer.x), on = smoothstep(-.05, .08, yer.z), kat = sal.w * .12;
        p -= o * kat; kat *= 1.0 - .8 * on * lerp(OrtuK(_KBac3, _KBac4), OrtuK(_KBac0, _KBac1), sg);
        p += lerp(Ortu(p, _KBac3, _KBac4), Ortu(p, _KBac0, _KBac1), sg) * on * smoothstep(.05, .25, sal.y * .8);
        p = Bacaklar(p, o);
        p = lerp(p0, p + o * kat, sal.z * max(DerinK(_KBac0, _KBac1), DerinK(_KBac3, _KBac4)));
        #else
        p = lerp(p0, Bacaklar(p, o), sal.z);
        #endif
    }
    float yk = -dot(p, asa) - _KKu.y; if (yk < 0.0) p += asa * yk;
    return p;
}
#endif

KoseSonuc Kose(Giris i)
{
    KoseSonuc s = (KoseSonuc)0;
    #ifdef _KANAT
    {   // rpmodel.js › RP_KANAT: açılıp kapanan kanat (nesne uzayı, web ekseni)
        float4 sal = Ac4(i.u2.zw); float3 w = Ters(i.yer.xyz), n = Ters(i.normal);
        float yn = w.x < 0 ? -1.0 : 1.0, a = _Kanat.x * sal.x * 1.5708, c = cos(a), sn = sin(a) * yn;
        n = float3(n.x * c + n.z * sn, n.y, -n.x * sn + n.z * c);
        float3 m = float3(yn * _Kanat.z, 0, _Kanat.w), q = w - m; q = float3(q.x * c + q.z * sn, q.y, -q.x * sn + q.z * c);
        float ku = _Kanat.y * sal.y; q.y -= ku * abs(q.x) * .55; q.x *= 1.0 - ku * .42; q += m; q.z += sin(_SCZaman * 1.3 + w.y * 3.0) * .006 * sal.y;
        i.yer.xyz = Ters(q); i.normal = Ters(n);
    }
    #endif
    s.ws = TransformObjectToWorld(i.yer.xyz); s.nW = TransformObjectToWorldNormal(i.normal);
    #ifdef SC_RP
        s.mal = Ac4(i.u2.xy); s.sal = Ac4(i.u2.zw);
        #ifndef _KANAT
        if (s.sal.x > .002) s.ws += TransformObjectToWorldDir(float3(-sin(_SCZaman * 1.7 + s.sal.y * 6.2832), 0, cos(_SCZaman * 1.31 + s.sal.y * 9.0)), false) * .004 * s.sal.x;
        #endif
    #else
        s.bolge = Ac4(i.u2.xy);
        s.ws += normalize(s.nW) * i.u2.z * _EldA * smoothstep(.45, .75, s.bolge.w);   // eldiven eli hafifçe kalınlaştırır
    #endif
    #ifdef _KUMAS
    {
        float4 ks = Ac4(i.u3.xy);
        float4 tersDon = float4(-_KDon.xyz, _KDon.w);
        Deri d = DeriKur(AyYuz(i.u3.zw), normalize(Ters(Dondur(tersDon, s.nW))), normalize(Ters(Dondur(tersDon, TransformObjectToWorldDir(i.egim.xyz, false)))));
        float3 k = Ters(Dondur(tersDon, s.ws - _KYer.xyz)) / max(_KYer.w, 1e-5);
        s.ws = _KYer.xyz + Dondur(_KDon, Ters(Kumas(k, i.u1.xyz, ks, d)) * _KYer.w);
    }
    #endif
    return s;
}

// ---- ışık: yayılan ve yansıyan ayrı ayrı (URP'nin ışıkları, gölgesi ve ortam yansıması)
struct Isik { half3 yay, dogYan, ortYan; half enerji; };
Isik IsikTopla(float4 cs, float3 ws, half3 n, half3 v, half3 sh, half3 kose, half3 renk, half metal, half ruf)
{
    Isik o; half alfa = 1; BRDFData b; InitializeBRDFData(renk, metal, half3(0, 0, 0), 1 - ruf, alfa, b);
    InputData g = (InputData)0; g.positionWS = ws; g.positionCS = cs; g.normalWS = n; g.viewDirectionWS = v; g.shadowCoord = TransformWorldToShadowCoord(ws); g.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(cs); g.shadowMask = half4(1, 1, 1, 1);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(g.normalizedScreenSpaceUV, 1);
    half3 e = SampleSHPixel(sh, n) * ao.indirectAmbientOcclusion, y = 0;
    #define SC_ISIK(l) { half3 r = l.color * (l.distanceAttenuation * l.shadowAttenuation * saturate(dot(n, l.direction))); e += r; y += r * DirectBRDFSpecular(b, n, l.direction, v); }
    Light ana = GetMainLight(g, g.shadowMask, ao); SC_ISIK(ana)
    #if defined(_ADDITIONAL_LIGHTS)
    uint pixelLightCount = GetAdditionalLightsCount(); InputData inputData = g;
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++) { CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK Light ek = GetAdditionalLight(lightIndex, g, g.shadowMask, ao); SC_ISIK(ek) }
    #endif
    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light ek = GetAdditionalLight(lightIndex, g, g.shadowMask, ao); SC_ISIK(ek)
    LIGHT_LOOP_END
    #endif
    #if defined(_ADDITIONAL_LIGHTS_VERTEX)
    e += kose;
    #endif
    half nv = saturate(dot(n, v)); half4 kare = Pow4(1 - nv);
    o.yay = e * b.diffuse; o.dogYan = y * b.specular; o.enerji = Luminance(e);
    o.ortYan = GlossyEnvironmentReflection(reflect(-v, n), ws, b.perceptualRoughness, ao.indirectAmbientOcclusion, g.normalizedScreenSpaceUV) * EnvironmentBRDFSpecular(b, kare.x);
    return o;
}

struct Ara
{
    float4 cs : SV_POSITION; float4 uv : TEXCOORD0; float3 ws : TEXCOORD1; half4 nW : TEXCOORD2; half4 tW : TEXCOORD3; half3 sh : TEXCOORD4; half3 isik : TEXCOORD5;
    float4 a1 : TEXCOORD6; half4 a2 : TEXCOORD7; float4 a3 : TEXCOORD8; half4 renk : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO
};
Ara IsikKose(Giris i)
{
    Ara o = (Ara)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    KoseSonuc s = Kose(i); o.ws = s.ws; o.cs = TransformWorldToHClip(s.ws);
    o.nW = half4(s.nW, ComputeFogFactor(o.cs.z)); o.tW = half4(TransformObjectToWorldDir(i.egim.xyz), i.egim.w * GetOddNegativeScale());
    o.uv = float4(TRANSFORM_TEX(i.uv, _BaseMap), i.uv.x, 1.0 - i.uv.y);   // zw: web uv'si
    o.sh = SampleSHVertex(s.nW); o.isik = VertexLighting(s.ws, s.nW); o.renk = i.renk; o.a1 = i.u1;
    #ifdef SC_RP
        // rk.rgb sRGB köşe rengi, rk.a desen türü
        o.renk = half4(i.renk.rgb * i.renk.rgb * (i.renk.rgb * .305306 + .682171) + i.renk.rgb * .012523, floor(i.renk.a * 255.0 + .5)); o.a2 = s.mal; o.a3 = float4(0, 0, 0, s.sal.w);
        o.a1.w = -i.normal.z; 
    #else
        o.a2 = s.bolge; o.a3 = i.u3;
    #endif
    return o;
}
float Uzak(float3 ws) { return -TransformWorldToView(ws).z; }

// ---- gölge, derinlik
float3 _LightDirection, _LightPosition;
struct AraD { float4 cs : SV_POSITION; half3 n : TEXCOORD0; };
AraD GolgeKose(Giris i)
{
    AraD o; UNITY_SETUP_INSTANCE_ID(i); KoseSonuc s = Kose(i);
    #if _CASTING_PUNCTUAL_LIGHT_SHADOW
        float3 l = normalize(_LightPosition - s.ws);
    #else
        float3 l = _LightDirection;
    #endif
    o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(s.ws, normalize(s.nW), l))); o.n = s.nW; return o;
}
AraD DerinKose(Giris i) { AraD o; UNITY_SETUP_INSTANCE_ID(i); KoseSonuc s = Kose(i); o.cs = TransformWorldToHClip(s.ws); o.n = s.nW; return o; }
half4 BosParca(AraD i) : SV_Target { return 0; }
half DerinParca(AraD i) : SV_Target { return i.cs.z; }
half4 DerinNormalParca(AraD i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
#endif
