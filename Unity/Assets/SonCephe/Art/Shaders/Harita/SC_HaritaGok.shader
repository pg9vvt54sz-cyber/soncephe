// SON CEPHE – maçın gökyüzü. Üç kubbe: küçük haritalar (game.js skyU), Çanakkale (gok52.js KF: iki resim, dağlar, huzmeler, dumanlar), Karayel Adası (fotoğraf gökyüzü + ufuk pusu, buyuk.js).
// Skybox olarak çizilir: opak nesnelerden sonra, yalnız boş kalan pikselde.
Shader "SonCephe/HaritaGok"
{
    Properties
    {
        [KeywordEnum(Kucuk, Canakkale, Foto)] _Kubbe("Kubbe", Float) = 0
        _GokA("Gündüz / fotoğraf", 2D) = "black" {}
        _GokB("Akşam", 2D) = "black" {}
        _Ust("", Vector) = (0,0,0,0) _Orta("", Vector) = (0,0,0,0) _Alt("", Vector) = (0,0,0,0) _GunesYon("", Vector) = (0,1,0,0) _GunesRenk("", Vector) = (0,0,0,0) _Pus("", Vector) = (0,0,0,0)
        _Dag("", Vector) = (0,0,0,0) _Dag2("", Vector) = (0,0,0,0) _Huz("", Vector) = (0,0,0,0) _CK("x aksam, y gunesGor, z gunesRes, w huzme", Vector) = (0,21,11.9,.3) _Yon("Güneş yönü (derece)", Float) = 0 _Guc("Fotoğraf gücü", Float) = 1
        [NoScaleOffset] _Bulut("Bulut gürültüsü", 2D) = "gray" {} _Br("Bulutun aydınlık yanı", Vector) = (0,0,0,0) _Bk("Bulutun koyu yanı", Vector) = (0,0,0,0) _Ton("Alacakaranlık boyası, w: 1 alacakaranlık", Vector) = (1,1,1,0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            Name "Gok"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local_fragment _KUBBE_KUCUK _KUBBE_CANAKKALE _KUBBE_FOTO
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _GokA_ST, _GokB_ST, _Ust, _Orta, _Alt, _GunesYon, _GunesRenk, _Pus, _Dag, _Dag2, _Huz, _CK, _Br, _Bk, _Ton; float _Yon, _Guc, _Kubbe;
            CBUFFER_END
            TEXTURE2D(_GokA); SAMPLER(sampler_GokA); TEXTURE2D(_GokB); SAMPLER(sampler_GokB); TEXTURE2D(_Bulut); SAMPLER(sampler_Bulut);
            struct G { float4 yer : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(G i) { A o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.cs = TransformObjectToHClip(i.yer.xyz); o.d = HWeb(i.yer.xyz); return o; }
            float h1(float x) { return frac(sin(x * 127.1) * 43758.5453); }
            float g1(float x) { float i = floor(x), f = frac(x); f = f * f * (3. - 2. * f); return lerp(h1(i), h1(i + 1.), f); }
            float f1(float x) { return g1(x) * .5 + g1(x * 2.13 + 3.1) * .27 + g1(x * 4.7 + 9.4) * .15 + g1(x * 11.3 + 1.7) * .08; }
            float n2(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3. - 2. * f); float a = i.x + i.y * 57.; return lerp(lerp(h1(a), h1(a + 1.), f.x), lerp(h1(a + 57.), h1(a + 58.), f.x), f.y); }
            #define ADIM(a, b, x) smoothstep(a, b, x)
            // azalan sınırlı smoothstep (GLSL'de kullanılan biçim)
            float AZ(float a, float b, float x) { float t = saturate((x - a) / (b - a)); return t * t * (3 - 2 * t); }
            // Çanakkale 1915 (gok52.js KF): iki resim; alacakaranlıkta kurşuni fırtına göğü ve güneşin battığı yerde altın sarısı açıklık, doku bulutları, yıldız, dağlar; gündüz uzaktaki cephenin dumanları
            float BUL(float2 u) { return SAMPLE_TEXTURE2D_LOD(_Bulut, sampler_Bulut, float2(u.x, -u.y), 0).r; }
            float3 Canakkale(float3 d)
            {
                float uK = _CK.x, uSg = _CK.y, uSr = _CK.z, uHz = _CK.w, uT = _HaritaZaman, uYl = _Ton.w; float3 uPus = _Pus.rgb, uHuz = _Huz.rgb; const float3 LU = float3(.3, .55, .15);
                float el = degrees(asin(clamp(d.y, -1., 1.))), az = degrees(atan2(d.x, d.z)) - _Yon; az = az + 540. - 360. * floor((az + 540.) / 360.) - 180.;
                float3 c = uPus; if (el <= -.61) return c;
                float e = el < uSg ? el * uSr / uSg : uSr + (el - uSg) * (90. - uSr) / (90. - uSg); float2 uv = float2(az / 360. + .5, 1. - (90. - max(e, -4. + .3)) / 94.);
                c = lerp(SAMPLE_TEXTURE2D_LOD(_GokA, sampler_GokA, uv, 0).rgb, SAMPLE_TEXTURE2D_LOD(_GokB, sampler_GokB, uv, 0).rgb, uK);
                if (uYl > 0.)
                {
                    float L = dot(c, LU), g30 = az / 30., gz = exp(-g30 * g30), g17 = az / 17., g7 = (el - 5.) / 7.; float3 zk = lerp(float3(.135, .150, .185), float3(.032, .044, .072), ADIM(1., 42., el)); zk = lerp(zk, float3(.80, .42, .17), gz * exp(-max(el, 0.) / 7.) * .85); zk = lerp(zk, float3(1.15, .80, .42), exp(-g17 * g17 - g7 * g7) * .9); c = zk * (.82 + .5 * min(L, .6));
                    float sy = e > 7. ? h1(floor(az * 5.3) + floor(el * 5.3) * 719.) : 0.; if (sy > .9975) { float2 yp = frac(float2(az, el) * 5.3) - .5; c += float3(.75, .8, .95) * AZ(.20, .02, length(yp * float2(cos(radians(el)), 1.))) * (sy - .9975) * 400. * (.75 + .25 * sin(uT * 2. + sy * 9e4)) * ADIM(7., 26., el) * (1. - ADIM(.10, .30, L)) * uYl; }
                }
                float2 q = float2(az * cos(radians(el)), el - uSg); float r = length(q), th = atan2(q.x, -q.y); c += uHuz * (exp(-r * r / 3.2) * .9 + exp(-r / 7.) * .32) * ADIM(-1., 1.5, el);
                if (el > .4)
                {
                    float2 b = d.xz / (d.y + .16), ky = float2(uT * .0011, uT * .0005), gk = float2(sin(radians(_Yon)), cos(radians(_Yon))) * .22; float n = BUL(b * .115 + ky) * .68 + BUL(b * .41 - ky * 1.7 + .37) * .32, n2_ = BUL((b - gk) * .115 + ky) * .68 + .16;
                    float k = smoothstep(.50 - .24 * uYl, .66 - .13 * uYl, n) * ADIM(.4, 6., el), is = saturate((n - n2_) * 5. + .35), g48 = az / 48., y2 = exp(-g48 * g48) * exp(-el / 26.);
                    if (uYl < .5) { float ly = dot(c, LU); c = lerp(c, float3(.30, .50, .80) * (.35 + .75 * ly), ADIM(3., 42., el) * .62); c *= 1. - .22 * ADIM(.75, 1.1, ly); }
                    y2 *= exp(-el / 30.); float g15 = az / 15., g6 = (el - 6.) / 6.; float3 bc = lerp(_Bk.rgb, _Br.rgb, is * lerp(1., .012 + 1.25 * y2, uYl)) + float3(.060, .070, .092) * (uYl * n * n * (.5 + is)); c = lerp(c, bc, k * lerp(.86, .93 - .45 * exp(-g15 * g15 - g6 * g6), uYl));
                }
                if (abs(th) < 1.5 && r < 80.) { float hz = ADIM(.34, .78, g1(th * 7. + uT * .012) * .62 + g1(th * 19. - uT * .02) * .38) * AZ(1.5, .45, abs(th)) * ADIM(1.2, 5., r) * exp(-r / 17.); c += uHuz * hz * uHz; }
                if (el < 7.)
                {
                    float yak = exp(-(az / 34.) * (az / 34.)), s1 = ADIM(-178., -120., az) * (1. - ADIM(-34., 4., az)), s2 = ADIM(52., 78., az) * (1. - ADIM(118., 140., az)) * .55, w1 = max(max(s1, s2), .42);
                    float a1 = az + 360., b1 = w1 * (1.1 + 2.0 * f1(a1 * .045)), b2 = w1 * (.35 + .8 * f1(a1 * .092 + 40.)), kk = .09;
                    { float ko = ADIM(.42, .62, g1(a1 * .061 + 5.)); b2 += ko * (.55 + .55 * g1(a1 * .8) + .5 * g1(a1 * 2.3 + 7.) + .22 * g1(a1 * 7.1)); float kb = ADIM(.55, .7, g1(a1 * .047 + 21.)) * (1. - ko); b2 += kb * (.35 + .45 * step(.45, h1(floor(a1 * 1.9))) + .3 * step(.7, h1(floor(a1 * 3.1) + 9.))); }
                    { float m = abs(az - 41.) / .16, n = abs(az + 96.) / .14; b2 = max(b2, m < 1. ? 3.1 - .5 * m : m < 1.9 ? step(abs(el - 2.3), .10) * 2.4 : 0.); b2 = max(b2, n < 1. ? 2.7 - .5 * n : n < 1.9 ? step(abs(el - 2.0), .09) * 2.1 : 0.); }
                    float3 dg = lerp(_Dag.rgb, uPus, .34 + .3 * yak), dy = lerp(_Dag2.rgb, uPus, .20 + .2 * yak); dy *= .90 + .2 * (n2(float2(a1 * 1.3, el * 2.6)) * .6 + n2(float2(a1 * 3.4 + 9., el * 6.1)) * .4);
                    c = lerp(c, lerp(uPus, dg, ADIM(-.4, 1.6, el)), AZ(b1 + kk, b1 - kk, el) * step(.02, w1)); c = lerp(c, lerp(uPus, dy, ADIM(-.6, .8, el)), AZ(b2 + kk, b2 - kk, el) * step(.02, w1)); c = lerp(c, uPus, AZ(.35, -.6, el));
                }
                if (uYl < .5 && el > -.5 && el < 17.) for (int i = 0; i < 3; i++)
                {
                    float fi = float(i), a0 = -62. + fi * 71. + fi * fi * 9., x = az - a0 - el * (.55 + .12 * fi) - (g1(el * .5 + fi * 7. - uT * .05) - .5) * 1.6, w = .45 + el * .30;
                    if (abs(x) < w * 2.) { float du = n2(float2(x * 1.1 + fi * 9., el * .9 - uT * .10)) * .6 + n2(float2(x * 2.7, el * 2.1 - uT * .17 + fi * 5.)) * .4, al = AZ(1.25, .2, abs(x) / w + (du - .5) * 1.1) * AZ(17., 5., el) * ADIM(-.4, .5, el) * .55; c = lerp(c, lerp(float3(.10, .085, .07), uPus * .7, saturate(el / 13. + .15)), al); }
                }
                return lerp(c, uPus, exp(-max(el, 0.) / 3.2) * .55);
            }
            float h3(float3 p) { return frac(sin(dot(p, float3(12.9898, 78.233, 45.164))) * 43758.5453); }
            // game.js skyU: sonuç doğrudan ekran sayısıdır (sRGB), ufuk sis rengine döner
            float3 Kucuk(float3 d)
            {
                float y = d.y; float3 c = y > 0. ? lerp(_Orta.rgb, _Ust.rgb, pow(saturate(y), .6)) : lerp(_Orta.rgb, _Alt.rgb, saturate(-y * 4.)); float s = max(dot(d, _GunesYon.xyz), 0.); c += _GunesRenk.rgb * (pow(s, 600.) * 4. + pow(s, 8.) * .35);
                c += step(.9975, h3(floor(d * 260.))) * _GunesYon.w * saturate(y * 3.); c = lerp(LinearToSRGB(_Pus.rgb), c, ADIM(-.01, .13, y)); return HDogrusal(saturate(c));
            }
            // buyuk.js: fotoğraf + pus halkası (pusH; açı ve saydamlık çizelgesi)
            float3 Foto(float3 d)
            {
                float2 uv = float2(atan2(d.z, d.x) * .15915494 + .5, asin(clamp(d.y, -1., 1.)) * .31830989 + .5); float3 c = SAMPLE_TEXTURE2D_LOD(_GokA, sampler_GokA, uv, 0).rgb * _Guc;
                return c;
            }
            half4 frag(A i) : SV_Target
            {
                float3 d = normalize(i.d);
                #if defined(_KUBBE_CANAKKALE)
                    return half4(HTonTersi(Canakkale(d)), 1);
                #elif defined(_KUBBE_FOTO)
                    float el = degrees(asin(clamp(d.y, -1., 1.))), a = el < 0 ? 1 : el < 1.6 ? lerp(1, .92, el / 1.6) : el < 4 ? lerp(.92, .55, (el - 1.6) / 2.4) : el < 8 ? lerp(.55, .2, (el - 4) / 4) : el < 14 ? lerp(.2, 0, (el - 8) / 6) : 0;
                    return half4(HTonTersi(HDogrusal(lerp(LinearToSRGB(saturate(Foto(d))), LinearToSRGB(_Pus.rgb), a))), 1); // web'de pus ekran renginde karışır
                #else
                    return half4(HTonTersi(Kucuk(d)), 1);
                #endif
            }
            ENDHLSL
        }
    }
    Fallback Off
}
