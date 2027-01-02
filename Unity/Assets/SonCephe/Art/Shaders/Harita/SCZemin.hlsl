#ifndef SC_ZEMIN
#define SC_ZEMIN
// SON CEPHE – Çanakkale toprağı: zemin52.js HAZIR(). Yavaş değişen bütün hesap web'de olduğu gibi üç hazır haritadadır (_B1 renk + kaya payı, _B2 lekeler + ton, _B3 üç toprağın ince ayrıntısı); piksel başına en çok 6 okuma.
// w: WEB dünyasında nokta (x ters). Aktarılan dokuların ilk satırı v=0'dır: örnekleme v'yi çevirir.
TEXTURE2D(_B1); SAMPLER(sampler_B1); TEXTURE2D(_B2); TEXTURE2D(_B3); SAMPLER(sampler_B3); TEXTURE2D(_Kir); SAMPLER(sampler_Kir); TEXTURE2D(_Mac); TEXTURE2D(_Hav); TEXTURE2D(_Cim); TEXTURE2D(_CamurD); TEXTURE2D(_CamurN);
float _HaritaHava; // 0…1: kuşbakışı görüntüsünün payı (HaritaAkisi yazar)
float _HaritaAz;   // 1: zayıf telefon (Akıcı), ek ayrıntı okuması yapılmaz (web AZ_AYRINTI; HaritaAkisi yazar)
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
// ıslak çamur (zemin52.js YES15 → gSl, gPu, gCa, gMn): HZemin yazar; kabartma HKabar15, gökyüzünün yansıması HIslak15 ile eklenir (siper kenarı da aynısını kullanır)
struct Camur { half isl, su, pay; float2 eg; }; // ıslaklık · birikinti · çamurun payı · normalin eğimi (web dünyasının xz'si)
float hk15(float2 p) { float3 q = frac(p.xyx * .1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
float gk15(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hk15(i), hk15(i + float2(1, 0)), f.x), lerp(hk15(i + float2(0, 1)), hk15(i + 1), f.x), f.y); }
// en: harita boyu (m); kz: siper kenarının kazılmış payı; dx, dy: w'nin ekran türevleri (dal içinden de çağrılır)
#ifdef HZEMIN_YAKIN
static half gDz = 1; // siper parçası: 1 gerçekten düz yüzey (siperciz52.js gDz). Birikinti ve ıslaklık yalnız orada durur, köşe normali hep yukarı bakar
#else
#define gDz 1
#endif
#ifdef _IC
#define HOT 0 // yer altında çimen olmaz
#else
#define HOT 1
#endif
half3 HZemin(float3 w, float3 vn, float en, float kz, float3 dx, float3 dy, out half zH, out Camur cm_)
{
    cm_ = (Camur)0;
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
    #ifndef HZEMIN_YAKIN // siper yalnız yakında çizilir: kuşbakışı resmi okunmaz, doku birimi 16'yı aşmaz (GLES 3)
    UNITY_BRANCH if (_HaritaHava > .004) { half3 h = ZGRAD(_Hav, sampler_B1, mu, mx, my).rgb * (.70 + n1 * .35 + n2 * .25); h = lerp(dot(h, half3(.3, .5, .2)).xxx, h, .50) * half3(1.27, 1.17, 1.02); c = lerp(c, h, _HaritaHava * (1 - kr * .7)); }
    #endif
    #ifndef _UZAK
        UNITY_BRANCH if (ds < 30 && _HaritaAz < .5) c *= 1 + clamp((ZGRAD(_B3, sampler_B3, ut * 1.45 + .37, utx * 1.45, uty * 1.45).r * 2.5 - 1) * .32, -.4, .5) * (1 - smoothstep(7, 30, ds)); // yakın toprakta ince taş ve kum ayrıntısı
    #endif
    { // Çanakkale 1915 (zemin52.js YES15): çimen, kumsal, ıslak kıyı ve çamur
        half4 Mk = ZGRAD(_Mac, sampler_B1, mu, mx, my); float od = n2 * .55 + n1 * .25, ot = (1 - smoothstep(.30, .72, Mk.g + (od - .4) * .55)) * (1 - saturate(kr * 1.3)) * (1 - smoothstep(.16, .55, Mk.r)) * smoothstep(1.9, 3.4, w.y + od) * HOT, l0 = dot(c, half3(.3, .5, .2)); float uzA = smoothstep(45, 140, ds), ayk = sqrt(length(dx) * length(dy)), kum = (gk15(HD2(g) * .37 + 17) - .5) * .55 * (1 - smoothstep(.7, 2.4, ayk)) + (gk15(HD1(g) * 1.13 + 31) - .5) * .75 * (1 - smoothstep(.25, .8, ayk)); /* öbek: lekenin kenarını bozar, uzaktaki çimen ve çamura doku verir */
        UNITY_BRANCH if (ot > .001) ot *= smoothstep(.33, .62, gk15(HD1(g) * .043 + 3) * .47 + gk15(HD2(g) * .171 + 9) * .33 + gk15(HD1(g) * .0127 + 5) * .20 + kum * .22); // gürültü yalnız sonucu değiştirdiği yerde hesaplanır; döndürülmüş ve farklı adımlı: gökten bakınca karelenmez
        c = lerp(l0.xxx, c, .86) * half3(1.06, .99, .86); UNITY_BRANCH if (kr > .004) { float yb = smoothstep(.40, .60, gk15(g * .11 + 21) * .58 + gk15(g * .57 + 4) * .42); c = lerp(c, lerp(half3(.300, .258, .200), half3(.092, .146, .052), yb * .85) * (.30 + l0 * 2.1), kr * .88); }
        float uzk = 1 + 15 * smoothstep(110, 480, ds); // uzakta tekrar eden doku ortalamasına iner
        UNITY_BRANCH if (ot > .01)
        {
            float gk = dot(ZGRAD(_Cim, sampler_B3, uo * .045, uox * (.06 * uzk), uoy * (.06 * uzk)).rgb, half3(.333, .333, .333)), gl = 0.110; // uzakta dokunun ortalaması
            #ifndef _UZAK
                gl = dot(ZGRAD(_Cim, sampler_B3, ut * .38, utx * .507, uty * .507).rgb, half3(.333, .333, .333));
            #endif
            float ku = smoothstep(.30, .75, n1 * .55 + Mk.b * .6 + n2 * .2 - .05); half3 cg = lerp(half3(.104, .142, .056), half3(.172, .194, .088), ku) * (.62 + gl * 3.4) * (.70 + gk * 1.7) * (1 + kum * .95 * uzA); c = lerp(c, cg, ot * smoothstep(-.05, .35, ot + (gl - .25) * .9));
        }
        float km = (1 - smoothstep(2, 3.7, w.y + od * 1.3)) * (1 - kr); c = lerp(c, half3(.52, .415, .27) * (.55 + l0 * 1.6), km * .85); c *= lerp(1, .52, 1 - smoothstep(.10, .75, w.y + od * .35)); float cm = smoothstep(.30, .8, Mk.r) * (1 - km); c *= lerp(1, .86, cm);
        // ıslak çamur: çimen olmayan her yer. Renk ve kabartma gerçek çamur taramasından (2,6 m ve 11 m'lik iki kat; _CamurN: eğim RG, yükseklik B); su önce alçak ayak izlerine dolar, geniş düzlüklerde birikintiye dönüşür
        float ca = saturate(max(cm, 1 - ot * 1.2)) * (1 - km) * (1 - min(1, kr * 1.05));
        UNITY_BRANCH if (ca > .01)
        {
            float yc = 1 - smoothstep(26, 70, ds), pn = gk15(HD2(g) * .17) * .62 + gk15(HD1(g) * .61 + 7) * .38, du = smoothstep(.90, .985, vn.y) * gDz;
            float s2 = .12133 * uzk; half3 N2 = ZGRAD(_CamurN, sampler_B3, uo * .091, uox * s2, uoy * s2).rgb, C2 = ZGRAD(_CamurD, sampler_B3, uo * .091, uox * s2, uoy * s2).rgb; // uox, utx: türev × .75
            #ifdef _UZAK
                half3 N1 = half3(.5, .5, .5), C1 = C2; // 100 m'den ötede ince kat seçilmez (yc = 0)
            #else
                half3 N1 = ZGRAD(_CamurN, sampler_B3, ut * .385, utx * .51333, uty * .51333).rgb, C1 = ZGRAD(_CamurD, sampler_B3, ut * .385, utx * .51333, uty * .51333).rgb;
            #endif
            float hh = lerp(.5, N1.b, yc * .9 + .1) * .62 + N2.b * .38, nem = smoothstep(.30, .62, pn); half3 cc = lerp(C2, C1, yc * .62 + .2); cc = lerp(dot(cc, half3(.3, .5, .2)).xxx, cc, .50); cc *= half3(.98, 1.04, .93); cc = cc * (.55 + dot(C2, half3(1.6, 1.6, 1.6)) * 1.15) * lerp(half3(1.12, 1.02, .92), half3(.60, .55, .53), nem) * (.62 + hh * .76); cc = lerp(cc, half3(.118, .108, .060), .42 * uzA) * (1 + kum * .85 * uzA); /* uzakta çamur çimene yaklaşır: keskin renk farkı gözü yoruyordu */ c = lerp(c, cc * .92, ca * smoothstep(.0, .30, ca + (hh - .4) * .5));
            float sv = lerp(.19, .47, smoothstep(.38, .70, pn)), gPu = smoothstep(.0, .035, sv - hh) * du * smoothstep(.35, .7, ca); cm_.su = gPu; cm_.isl = ca * (1 - .55 * uzA) * gDz * (.22 + .78 * nem) * (1 - .75 * smoothstep(.62, .80, hh));
            float2 m1 = N1.rg * 2 - 1, m2 = N2.rg * 2 - 1; cm_.eg = float2(.829 * m1.x + .559 * m1.y, -.559 * m1.x + .829 * m1.y) * (.55 * yc) + float2(.454 * m2.x - .891 * m2.y, .891 * m2.x + .454 * m2.y) * .34; cm_.eg *= ca * (1 - gPu) * (1 - .75 * smoothstep(40, 190, ds)); cm_.pay = ca; c *= lerp(1, .34, gPu); zH = lerp(zH, .5, ca);
        }
    }
    return c;
}
// zemin52.js KABAR15: çamurun kabartması dünya düzlemindeki eğimden gelir
half3 HKabar15(half3 n, Camur m) { return m.pay > .01 ? normalize(n + HWeb(float3(m.eg.x, 0, m.eg.y))) : n; }
// zemin52.js ISLAK15: gökyüzünün ıslak zemindeki yansıması. Web: out = lerp(ışıklı renk, go, x) + ek → burada renk (1 - x) ile çarpılır, kalanı ışımaya eklenir (SCGok15.hlsl değerleri)
void HIslak15(float3 ws, half3 n, Camur m, inout half3 renk, inout half3 isima)
{
    UNITY_BRANCH if (m.isl + m.su > .004)
    {
        float3 f = HWeb(_WorldSpaceCameraPos) - HWeb(ws); float uz = length(f); float3 V = f / uz, nw = normalize(lerp(HWeb(n), float3(0, 1, 0), m.su)), R = reflect(-V, nw); R.y = abs(R.y); float3 Ls = normalize(_Yon15); float fr = pow(1 - saturate(dot(nw, V)), 5), gy = pow(max(0, dot(normalize(R.xz + 1e-4), normalize(_Yon15.xz))), 6);
        float3 go = lerp(_Tepe15, lerp(_Ufuk15, _Gun15, gy), pow(1 - saturate(R.y), 3)); go *= (.62 + .76 * gk15(R.xz / (R.y + .3) * 2.1 + 4)) * (1 - .5 * smoothstep(50, 260, uz)); float x = m.su * min(.92, .14 + 1.15 * fr);
        renk *= 1 - x; isima = isima * (1 - x) + go * x + go * m.isl * (1 - m.su) * (.07 + .30 * min(fr, .6)) + _Gun15 * m.isl * (1 - m.su) * pow(max(0, dot(nw, normalize(V + Ls))), 36) * .30;
    }
}
// yükseklikten kabartma (normal haritası yerine): egim sınırı yakında kara nokta bırakmaz
half3 HKabart(float3 ws, half3 n, float h, float f, float egim)
{
    float3 sx = ddx(ws), sy = ddy(ws), r1 = cross(sy, n), r2 = cross(n, sx); float dt = dot(sx, r1); float3 gr = sign(dt) * (ddx(h) * r1 + ddy(h) * r2) * f; gr *= min(1, egim * abs(dt) / max(length(gr), 1e-9));
    float3 o = abs(dt) * n - gr; return dot(o, o) > 1e-20 ? normalize(o) : n;
}
#endif
