#ifndef SC_ZEMIN
#define SC_ZEMIN
// SON CEPHE – Çanakkale toprağı: zemin52.js HAZIR(). Yavaş değişen bütün hesap web'de olduğu gibi üç hazır haritadadır (_B1 renk + kaya payı, _B2 lekeler + ton, _B3 üç toprağın ince ayrıntısı); piksel başına en çok 6 okuma.
// w: WEB dünyasında nokta (x ters). Aktarılan dokuların ilk satırı v=0'dır: örnekleme v'yi çevirir.
TEXTURE2D(_B1); SAMPLER(sampler_B1); TEXTURE2D(_B2); TEXTURE2D(_B3); SAMPLER(sampler_B3); TEXTURE2D(_Kir); SAMPLER(sampler_Kir); TEXTURE2D(_Mac); TEXTURE2D(_Hav); TEXTURE2D(_Cim);
float _HaritaHava; // 0…1: kuşbakışı görüntüsünün payı (HaritaAkisi yazar)
#define HV(u) float2((u).x, 1 - (u).y)
#define ZGRAD(t, s, u, dx, dy) SAMPLE_TEXTURE2D_GRAD(t, s, HV(u), dx, dy)
float2 HD1(float2 g) { return float2(.829 * g.x - .559 * g.y, .559 * g.x + .829 * g.y); }
float2 HD2(float2 g) { return float2(.454 * g.x + .891 * g.y, -.891 * g.x + .454 * g.y); }
half4 HKir(float3 w, float2 aw, float3 dx, float3 dy, float k)
{
    UNITY_BRANCH if (aw.x > .88) return ZGRAD(_Kir, sampler_Kir, w.zy * k, dx.zy * k, dy.zy * k);
    UNITY_BRANCH if (aw.x < .12) return ZGRAD(_Kir, sampler_Kir, w.xy * k, dx.xy * k, dy.xy * k);
    return lerp(ZGRAD(_Kir, sampler_Kir, w.xy * k, dx.xy * k, dy.xy * k), ZGRAD(_Kir, sampler_Kir, w.zy * k, dx.zy * k, dy.zy * k), smoothstep(.12, .88, aw.x));
}
// en: harita boyu (m); kz: siper kenarının kazılmış payı; dx, dy: w'nin ekran türevleri (dal içinden de çağrılır)
half3 HZemin(float3 w, float3 vn, float en, float kz, float3 dx, float3 dy, out half zH)
{
    float2 g = w.xz, mu = g / en + .5, mx = dx.xz / en, my = dy.xz / en; float eg = 1 - vn.y, ds = distance(_WorldSpaceCameraPos, HWeb(w)); float3 wx = dx * .75, wy = dy * .75;
    half4 B = ZGRAD(_B1, sampler_B1, mu, mx, my), N = ZGRAD(_B2, sampler_B1, mu, mx, my); half3 c = B.rgb * B.rgb * 1.5; half n1 = N.x, n2 = N.y; float2 ut = HD1(g), uo = HD2(g), utx = HD1(wx.xz), uty = HD1(wy.xz), uox = HD2(wx.xz), uoy = HD2(wy.xz);
    half4 e = ZGRAD(_B3, sampler_B3, uo * .11, uox * .11, uoy * .11), d; half yk, ok; half3 wT;
    #ifdef _UZAK
        yk = 0; d = half4(.4, .4, .4, .5); ok = smoothstep(.40, .66, N.a * 2); wT = half3((1 - ok) * (1 - N.z), ok * (1 - N.z), N.z);
    #else
        yk = 1 - smoothstep(22, 84, ds); d = half4(.4, .4, .4, .5); UNITY_BRANCH if (yk > .001) { d = ZGRAD(_B3, sampler_B3, ut * .36, utx * .36, uty * .36); d.a = lerp(.5, d.a, yk); }
        ok = smoothstep(.40, .66, N.a * 2 + (d.g - d.r) * .3 * yk); wT = half3((1 - ok) * (1 - N.z), ok * (1 - N.z), N.z);
        c *= max(.08, 1 + (dot(d.rgb, wT) * 2.5 - 1) * (1.3 - .35 * N.z) * yk * (1 - smoothstep(22, 78, ds) * .72));
    #endif
    c *= 1 + (dot(e.rgb, wT) * 2.5 - 1) * (.5 - .27 * yk); zH = lerp(d.a, .35 + d.g * .6, ok);
    UNITY_BRANCH if (kz > 0) c = lerp(c, half3(.285, .206, .141) * (.76 + .49 * d.a), saturate(max(0, kz - ZGRAD(_Mac, sampler_B1, mu, mx, my).r) * 1.05) * .8);
    float kr = smoothstep(.16, .34, eg + B.a * .16 + (d.a - .5) * .10 + (n2 - .5) * .06);
    UNITY_BRANCH if (kr > .004)
    {
        float2 aw = pow(abs(vn.xz) + .001, 4); aw /= aw.x + aw.y; half4 q;
        UNITY_BRANCH if (yk > .97) q = lerp(half4(.363, .311, .249, .505), HKir(w, aw, wx, wy, .14), .8); else if (yk < .03) q = HKir(w, aw, wx, wy, .031); else q = lerp(HKir(w, aw, wx, wy, .031), HKir(w, aw, wx, wy, .14), yk * .75);
        float kt = w.y * .62 + n2 * 2.6 + n1 * 2, bn = .5 + .5 * sin(kt) * sin(kt * .37 + 1.7); half3 kc = lerp(q.rgb * half3(1.42, 1.33, 1.18), half3(.451, .247, .105) * (.4 + d.g * 1.5), smoothstep(.56, .78, bn) * .72); kc *= (.80 + .34 * smoothstep(.0, .25, abs(frac(kt * .5) - .5))) * (.78 + .50 * smoothstep(.15, .85, n1 * .62 + n2 * .10 + .2));
        kc = lerp(dot(kc, half3(.3, .5, .2)).xxx, kc, .43) * half3(1.27, 1.17, 1.02); c = lerp(c, kc, kr); zH = lerp(zH, q.a * 2.4, kr);
    }
    UNITY_BRANCH if (_HaritaHava > .004) { half3 h = ZGRAD(_Hav, sampler_B1, mu, mx, my).rgb * (.70 + n1 * .35 + n2 * .25); h = lerp(dot(h, half3(.3, .5, .2)).xxx, h, .50) * half3(1.27, 1.17, 1.02); c = lerp(c, h, _HaritaHava * (1 - kr * .7)); }
    #ifndef _UZAK
        UNITY_BRANCH if (ds < 30) c *= 1 + clamp((ZGRAD(_B3, sampler_B3, ut * 1.45 + .37, utx * 1.45, uty * 1.45).r * 2.5 - 1) * .32, -.4, .5) * (1 - smoothstep(7, 30, ds)); // yakın toprakta ince taş ve kum ayrıntısı
    #endif
    { // Çanakkale 1915 (zemin52.js YES15): çimen, kumsal, ıslak kıyı ve çamur
        half4 Mk = ZGRAD(_Mac, sampler_B1, mu, mx, my); float od = n2 * .55 + n1 * .25, ot = (1 - smoothstep(.30, .72, Mk.g + (od - .4) * .55)) * (1 - saturate(kr * 1.3)) * (1 - smoothstep(.16, .55, Mk.r)) * smoothstep(1.9, 3.4, w.y + od), l0 = dot(c, half3(.3, .5, .2));
        c = lerp(l0.xxx, c, .86) * half3(1.06, .99, .86); c = lerp(c, half3(.38, .30, .205) * (.35 + l0 * 1.9), kr * .75);
        UNITY_BRANCH if (ot > .01)
        {
            float gk = dot(ZGRAD(_Cim, sampler_B3, uo * .045, uox * .06, uoy * .06).rgb, half3(.333, .333, .333)), gl = 0.110; // uzakta dokunun ortalaması
            #ifndef _UZAK
                gl = dot(ZGRAD(_Cim, sampler_B3, ut * .38, utx * .507, uty * .507).rgb, half3(.333, .333, .333));
            #endif
            float ku = smoothstep(.30, .75, n1 * .55 + Mk.b * .6 + n2 * .2 - .05); half3 cg = lerp(half3(.128, .165, .058), half3(.285, .245, .128), ku) * (.62 + gl * 3.4) * (.70 + gk * 1.7); c = lerp(c, cg, ot * smoothstep(-.05, .35, ot + (gl - .25) * .9));
        }
        float km = (1 - smoothstep(2, 3.7, w.y + od * 1.3)) * (1 - kr); c = lerp(c, half3(.52, .415, .27) * (.55 + l0 * 1.6), km * .85); c *= lerp(1, .52, 1 - smoothstep(.10, .75, w.y + od * .35)); c *= lerp(1, .72, smoothstep(.30, .8, Mk.r) * (1 - km));
    }
    return c;
}
// yükseklikten kabartma (normal haritası yerine): egim sınırı yakında kara nokta bırakmaz
half3 HKabart(float3 ws, half3 n, float h, float f, float egim)
{
    float3 sx = ddx(ws), sy = ddy(ws), r1 = cross(sy, n), r2 = cross(n, sx); float dt = dot(sx, r1); float3 gr = sign(dt) * (ddx(h) * r1 + ddy(h) * r2) * f; gr *= min(1, egim * abs(dt) / max(length(gr), 1e-9));
    float3 o = abs(dt) * n - gr; return dot(o, o) > 1e-20 ? normalize(o) : n;
}
#endif
