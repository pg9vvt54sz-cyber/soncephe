// SON CEPHE – deniz ve göl yüzü (deniz.js suMalzeme): şeffaf su. Dip, haritanın yüksekliğinden pişen derinlik dokusuyla bilinir (AdaAkisi kurar): sığda dip görünür, derinleştikçe turkuazdan laciverte döner; kıyıda köpük, dipte ışık oynaması, dalga ve güneş parıltısı. Ek çizim ve ikinci görüntü yoktur.
Shader "SonCephe/HaritaSu"
{
    Properties { [NoScaleOffset] _Derin("Derinlik (karekök)", 2D) = "white" {} _En("Harita boyu", Float) = 4000 _Parla("Güneş parıltısı", Vector) = (.5776,.6724,.7157,0) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SCGok15.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    #pragma shader_feature_local_fragment _GOK1915
    TEXTURE2D(_Derin); SAMPLER(sampler_Derin); float4 _HaritaIz[14]; float _HaritaIzN, _HaritaSuAlt; // iz: x, z (web), yaş sn, güç
    CBUFFER_START(UnityPerMaterial)
        float4 _Parla; float _En;
    CBUFFER_END
    #define HTEK_NORMAL true
    float suD(float2 p)
    {
        #ifdef _GOK1915
            float2 e = abs(p / _En); if (max(e.x, e.y) > .499) return 14; // harita dışı açık denizdir
        #endif
        float r = SAMPLE_TEXTURE2D_LOD(_Derin, sampler_Derin, p / _En + .5, 0).r; return r * r * 15 - 1;
    }
    float suK(float2 p, float t) { float2 q = p; float c = 0; for (int i = 0; i < 3; i++) { q += float2(sin(q.y * 1.7 + t), cos(q.x * 1.5 - t * .8)) * .55; c += abs(sin(q.x * 1.3 + q.y * .7 + t * .6)); q = q * 1.35 + 3.1; } float k = saturate(1 - c / 2.4); return k * k * k; }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 q = HWeb(i.ws).xz; float uR = _HaritaZaman, mes = distance(_WorldSpaceCameraPos, i.ws), uzk = 1 / (1 + mes * .012); half3 V = GetWorldSpaceNormalizeViewDir(i.ws);
        float2 dn = float2(cos(q.x * .9 + q.y * .35 + uR * 1.4) + .6 * cos(q.x * 2.3 - q.y * 1.7 + uR * 2.1) + .4 * cos(q.y * 5.1 + q.x * 3.3 - uR * 3) + .25 * cos(q.x * 9.1 + q.y * 6.3 + uR * 4.1), cos(q.y * 1.1 - q.x * .4 + uR * 1.2) + .6 * cos(q.y * 2.6 + q.x * 1.3 - uR * 1.8) + .4 * cos(q.x * 4.7 - q.y * 2.9 + uR * 2.6) + .25 * cos(q.y * 8.3 - q.x * 7.1 - uR * 3.7)) * .055 * uzk;
        float hal = 0; UNITY_BRANCH if (_HaritaIzN > .5 && mes < 45) { for (int k = 0; k < 14; k++) { float4 z = _HaritaIz[k]; if (z.z < 3) { float2 v = q - z.xy; float r = length(v), R = z.z * 1.75, e = (r - R) * 1.5, a = exp(-e * e) * z.w * smoothstep(3, .4, z.z) * smoothstep(0, .12, z.z); if (a > .01) { float w = (r - R) * 7.5; dn += v / max(r, .05) * sin(w) * a * .34; hal += max(0, cos(w)) * a; } } } hal *= saturate(1 - mes / 45); }
        half3 n = normalize(float3(-dn.x, 1, dn.y)); float ud = suD(q), dr = max(0, ud), bak = abs(dot(V, n)); half3 c; half a;
        if (_HaritaSuAlt > .5)
        {
            half pn = smoothstep(.35, .8, bak); y.normal = -n; y.renk = 0; y.isima = lerp(half3(.022, .21, .27), half3(.42, .80, .86), pn) + half3(.5, .8, .8) * .22 * suK(q * 1.1 + dn * 3, uR * 1.2); y.alfa = lerp(.95, .55, pn); return;
        }
        float yol = dr * (1 + .9 * (1 - bak)), sf = 1 - exp(-yol * .105); half3 s0 = lerp(half3(.10, .42, .40), half3(.022, .20, .27), smoothstep(.3, 3.5, dr)); s0 = lerp(s0, half3(.008, .070, .135), smoothstep(3, 11, dr));
        float fr = min(.03 + .97 * pow(1 - saturate(dot(V, n)), 5), .72); half3 gok = lerp(half3(.34, .49, .64), half3(.15, .31, .50), saturate(bak * 1.4));
        #ifdef _GOK1915 // dalga, güneşin battığı yandaki göğü yansıtır
            fr = min(.03 + .97 * pow(1 - saturate(dot(V, n)), 5), .9); float3 Rw = reflect(HWeb(-V), normalize(float3(dn.x * 1.6, 1, dn.y * 1.6))); float gya = pow(saturate(dot(normalize(Rw.xz + 1e-5), normalize(_Yon15.xz))), 7); gok = lerp(_Tepe15, lerp(_Ufuk15, _Gun15, gya), pow(1 - saturate(Rw.y), 2.6)); s0 *= dot(_Ufuk15 + _Tepe15, float3(.42, .42, .42)); gok += _Gun15 * pow(saturate(dot(Rw, _Yon15)), 90) * 1.6;
        #endif
        float kos = suK((q - dn * dr * 1.5) * .8, uR * 1.1) * exp(-dr * .28) * (1 - sf) * smoothstep(.05, .4, dr) * saturate(1 - mes / 70) * smoothstep(.12, .5, bak);
        float dl = sin(ud * 7 - uR * 1.5 + sin(q.x * .35) * 1.3 + sin(q.y * .41) * 1.1), gr = .5 + .5 * sin(q.x * 3.1 + sin(q.y * 2.3 + uR * .7) * 1.6) * sin(q.y * 2.7 - uR * .5), kp = (1 - smoothstep(.02, .55, dr)) * smoothstep(.05, .75, dl * .5 + .35 + gr * .45) * step(-.35, ud);
        c = lerp(s0, gok, fr); a = max(.07 * smoothstep(-.12, .05, ud), sf); a = lerp(a, 1, fr * .9);
        half3 kpR = half3(.93, .97, .97);
        #ifdef _GOK1915
            float ko2 = smoothstep(.62, .95, .5 + .5 * sin(q.x * .11 + sin(q.y * .07 + uR * .1) * 2.3 + uR * .35) * sin(q.y * .19 - uR * .28 + sin(q.x * .13) * 1.7)) * smoothstep(.10, .55, suK(q * float2(1.25, .85) + dn * 5 + sin(q.yx * .9) * .5, uR * .55)) * smoothstep(1.5, 5, dr) * saturate(1 - mes / 420); c += (_Ufuk15 + _Tepe15) * .42 * ko2; kos *= dot(_Ufuk15, float3(.5, .5, .5)); kpR = (_Ufuk15 + _Tepe15) * .55 + .12;
        #endif
        c += half3(.75, .95, .85) * kos * .7; a = min(1, a + kos * .28); c = lerp(c, kpR, kp * .85); hal = smoothstep(.35, 1.5, hal) * .34; c = lerp(c, half3(.80, .93, .95), hal); a = max(a, hal); a = max(a, kp * .8 * saturate(1 - mes / 260));
        // MeshPhong parıltısı: Blinn-Phong, parlaklık 140 (güneşin Unity'deki rengi web şiddeti ÷ π'dir)
        Light g = GetMainLight(TransformWorldToShadowCoord(i.ws)); half3 h = normalize(g.direction + V); float nl = saturate(dot(n, g.direction)), nh = saturate(dot(n, h)), vh = saturate(dot(V, h)); half3 F = _Parla.rgb + (1 - _Parla.rgb) * exp2((-5.55473 * vh - 6.98316) * vh);
        y.normal = n; y.renk = c; y.alfa = a; y.isima = g.color * g.shadowAttenuation * nl * F * (.25 * 71) * pow(nh, 140);
        #ifdef _GOK1915 // uzakta dip görünmez; renk büyük ölçüde yansımadır
            float uz = smoothstep(380, 460, mes); c = lerp(c, lerp((_Ufuk15 + _Tepe15) * float3(.30, .25, .17) * exp(-dr * float3(.55, .17, .15)), c, min(1, a + .45 * smoothstep(.25, 2, dr))), uz); // dip derinleştikçe kararır
            y.alfa = lerp(a, 1, uz);
            if (ud < -.97) { c = float3(.10, .075, .055) * dot(_Ufuk15 + _Tepe15, float3(.33, .33, .33)); y.alfa = 1; } // karanın altı: siperin ağı gelmeden açılan boşluktan deniz değil çamur görünür
             y.renk = c * .18; y.isima = y.isima * .18 + c * .82;
        #endif
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex HVert
            #pragma fragment HFrag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
    }
}
