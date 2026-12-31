// SON CEPHE – karakter gövdesi, takım renkleri, sivil giysi, destansı kıyafet, Çanakkale üniforması, eldiven. Ortak bölüm ve kaynak dosyalar: SC_KarakterOrtak.hlsl
Shader "SonCephe/Karakter"
{
    Properties
    {
        _BaseMap("Renk", 2D) = "white" {}
        _BaseColor("Renk çarpanı", Color) = (1,1,1,1)
        [NoScaleOffset] _BumpMap("Normal", 2D) = "bump" {}
        [NoScaleOffset] _KabMap("Kabartma (B metal)", 2D) = "gray" {}
        [NoScaleOffset] _Maske("Bölge maskesi", 2D) = "black" {}
        [NoScaleOffset] _EldTex("Eldiven deseni", 2D) = "black" {}
        _Ruf("Pürüz", Float) = 0.8
        _Met("Metal", Float) = 0
        _Isi("Parıltı", Float) = 0
        _Nab("Nabız", Float) = 0
        _EnvGuc("Ortam yansıması", Float) = 1
        _Can("Can", Float) = 0
        _Mavi("Kumaşsız takı", Float) = 0
        _Dokulu("Dokulu", Float) = 0
        _Cull("Yüz eleme", Float) = 0
        [HideInInspector] _KU1("", Vector) = (0,0,0,0)
        [HideInInspector] _KU2("", Vector) = (0,0,0,0)
        [HideInInspector] _KP1("", Vector) = (0,0,0,0)
        [HideInInspector] _KP2("", Vector) = (0,0,0,0)
        [HideInInspector] _KB1("", Vector) = (0,0,0,0)
        [HideInInspector] _KB2("", Vector) = (0,0,0,0)
        [HideInInspector] _KE1("", Vector) = (0,0,0,0)
        [HideInInspector] _KE2("", Vector) = (0,0,0,0)
        [HideInInspector] _KK("", Vector) = (0,0,0,0)
        [HideInInspector] _SR0("", Vector) = (0,0,0,0)
        [HideInInspector] _SR1("", Vector) = (0,0,0,0)
        [HideInInspector] _SR2("", Vector) = (0,0,0,0)
        [HideInInspector] _Kam0("", Vector) = (0,0,0,0)
        [HideInInspector] _Kam1("", Vector) = (0,0,0,0)
        [HideInInspector] _Kam2("", Vector) = (0,0,0,0)
        [HideInInspector] _Kam3("", Vector) = (0,0,0,0)
        [HideInInspector] _KamAc("", Vector) = (0,0,0,0)
        [HideInInspector] _SAc("", Vector) = (0,0,0,0)
        [HideInInspector] _SUz("", Vector) = (0,0,0,0)
        [HideInInspector] _SEl("", Vector) = (0,0,0,0)
        [HideInInspector] _Ten("", Vector) = (1,1,1,0)
        [HideInInspector] _SOrt("", Vector) = (0.4,0.02,0.5,0)
        [HideInInspector] _SOl("", Vector) = (0.4,0.06,0.13,0)
        [HideInInspector] _KolUcu("", Float) = 0.345
        [HideInInspector] _EldM("", Vector) = (0,0,0,0)
        [HideInInspector] _EldD("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac0("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac1("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac2("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac3("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac4("", Vector) = (0,0,0,0)
        [HideInInspector] _KBac5("", Vector) = (0,0,0,0)
        [HideInInspector] _KRz("", Vector) = (0,0,0,0)
        [HideInInspector] _KKu("", Vector) = (0,0,0,0)
        [HideInInspector] _KIs("", Vector) = (0,0,0,0)
        [HideInInspector] _EldA("", Float) = 0
        [HideInInspector] _Dus("", Float) = 0
        [HideInInspector] _KYer("", Vector) = (0,0,0,1)
        [HideInInspector] _KDon("", Vector) = (0,0,0,1)
        [HideInInspector] _KAsa("", Vector) = (0,-1,0,0)
        [HideInInspector] _Kanat("", Vector) = (0.35,0.25,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "UniversalMaterialType"="Lit" }
        LOD 300

        HLSLINCLUDE
        #include "Assets/SonCephe/Art/Shaders/SC_KarakterOrtak.hlsl"
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex IsikKose
            #pragma fragment frag
            #pragma shader_feature_local _KUMAS
            #pragma shader_feature_local_fragment _BOLGE
            #pragma shader_feature_local_fragment _SIVIL
            #pragma shader_feature_local_fragment _ETEKLIK
            #pragma shader_feature_local_fragment _KOSTUM
            #pragma shader_feature_local_fragment _UNIFORMA
            #pragma shader_feature_local_fragment _KOSERENK
            #pragma shader_feature_local_fragment _NORMALMAP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog

            // three.js getTangentFrame'in ekran türeviyle kurduğu çatı; işaret, türev yönünden bağımsızdır (Metal/Vulkan'da y ters olsa da aynı)
            half3 Kabart(half3 n, float3 ws, float2 uv, half3 m)
            {
                float3 q0 = ddx(ws), q1 = ddy(ws); float2 a = ddx(uv), b = ddy(uv); float3 p1 = cross(q1, n), p0 = cross(n, q0);
                float3 T = p1 * a.x + p0 * b.x, B = p1 * a.y + p0 * b.y; float d = max(dot(T, T), dot(B, B)), s = d <= 0 ? 0 : rsqrt(d); s *= dot(cross(q0, q1), n) < 0 ? -1 : 1;
                return normalize(T * s * m.x + B * s * m.y + n * m.z);
            }
            half4 frag(Ara i, FRONT_FACE_TYPE yuzV : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 wu = i.uv.zw; half4 doku = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy);
                half3 c = doku.rgb * _BaseColor.rgb, isima = 0; half ruf = _Ruf, met = 0, kPar = 0, kMet = 0, on = IS_FRONT_VFACE(yuzV, 1.0, -1.0);
                float vz = Uzak(i.ws), rz = vz * _SCRimZ; half uz = smoothstep(6.0, 55.0, rz), rimK = _SCRimK * lerp(.42, 1.0, smoothstep(12.0, 70.0, rz));   // yakında kumaşın karşıtlığı kalır (web'de dolgu ışığı yakında da tam: asker soluk görünüyordu)
                const half3 Y3 = half3(.3, .59, .11);
                #if defined(_BOLGE) || defined(_SIVIL) || defined(_UNIFORMA)
                // çıplak ten: dokudaki kırmızı/yeşil oranından (haki kumaş ~1,3 · ten ~2,4 · bayrak kırmızısı 5+)
                half tenO = c.r / max(c.g, .004), tenM = smoothstep(1.6, 2.0, tenO) * (1 - smoothstep(3.4, 4.4, tenO)) * smoothstep(.06, .14, c.r);
                #endif
                #if defined(_KOSERENK) || defined(_UNIFORMA)
                    c *= i.renk.rgb;
                #endif
                #ifdef _BOLGE
                {   // kiyafet.js › malzeme: takım rengi (bayrak, arma ve deri korunur)
                    half3 k0 = c; half lm = dot(k0, Y3); half4 bk = saturate(i.a2) * _KK;
                    half arma = max(smoothstep(1.9, 2.6, k0.r / max(k0.g, .012)) * step(.05, k0.r), smoothstep(.48, .62, lm));
                    half deri = smoothstep(2.1, 2.9, k0.r / max(k0.b, .012)) * step(.16, k0.r); bk.w *= 1 - deri; bk.x *= 1 - deri * step(.3, i.a2.w);
                    half t = _Can > .5 ? smoothstep(.10, .30, lm) : smoothstep(.02, .2, lm), g = _Can > .5 ? clamp(.30 + lm * 3.5, .35, 1.5) : clamp(.42 + lm * 3.6, .35, 1.5); bk *= 1 - arma; tenM *= 1 - max(max(bk.x, bk.y), max(bk.z, bk.w));
                    c = lerp(c, lerp(_KU1.rgb, _KU2.rgb, t) * g, bk.x); c = lerp(c, lerp(_KP1.rgb, _KP2.rgb, t) * g, bk.y); c = lerp(c, lerp(_KB1.rgb, _KB2.rgb, t) * g, bk.z); c = lerp(c, lerp(_KE1.rgb, _KE2.rgb, t) * g, bk.w);
                }
                #endif
                #ifdef _SIVIL
                {   // sivil61.js › FS_RENK: üst / alt / ayakkabı bölgesi, uzun paça ve kol
                    half3 mh = SAMPLE_TEXTURE2D(_Maske, sampler_Maske, i.uv.xy).rgb; float3 sp = i.a1.xyz; float ax = abs(sp.x), y = sp.y;
                    if (_Ten.w > .5) { half de = smoothstep(1.7, 2.5, c.r / max(c.b, .004)) * (1 - smoothstep(.25, .6, max(max(mh.r, mh.g), mh.b))); half3 t0 = c; c = lerp(t0, t0 * _Ten.rgb, de); half el = _SEl.w * smoothstep(.372, .378, ax); c = lerp(c, _SEl.rgb * (.55 + .9 * saturate(dot(t0, Y3) * 2.2)), el); }
                    half3 mk = smoothstep(.3, .7, mh); tenM *= 1 - smoothstep(.2, .5, max(max(mh.r, mh.g), mh.b)); half lm = dot(c, half3(.2126, .7152, .0722)); half3 g = clamp(pow(max(lm / _SOrt.xyz, 1e-4), .62), .42, 1.55);
                    mk.x *= step(.46, y) * step(ax, _SOl.z + .035) * step(y, .88); mk.y *= step(_SOl.x - .03, y) * step(y, .60) * step(ax, .2); if (y > _SOl.y + .012) mk.z = 0;
                    half3 ust = _SR0.rgb; if (_SUz.z > .5 && frac((ax > .098 ? ax : y) * 34.0) < .36) ust = half3(.80, .79, .76);
                    half3 alt = _SR1.rgb; if (_KamAc.x > .5) ust = SCKamuflaj(ust, _Kam0.rgb, _Kam1.rgb, sp); if (_KamAc.y > .5) alt = SCKamuflaj(alt, _Kam2.rgb, _Kam3.rgb, sp);
                    c = lerp(c, ust * g.x, mk.x * _SAc.x); c = lerp(c, alt * g.y, mk.y * _SAc.y); c = lerp(c, _SR2.rgb * g.z, mk.z * _SAc.z);
                    half kat = .93 + .07 * sin(y * 150.0 + sin(sp.x * 70.0 + y * 40.0) * 1.7) * sin(sp.z * 60.0 + y * 25.0);
                    half pa = _SUz.x * step(ax, .2) * step(_SOl.y, y) * (1 - smoothstep(_SOl.x + .02, _SOl.x + .05, y)); c = lerp(c, _SR1.rgb * kat * (y < _SOl.y + .007 ? .7 : 1.0), pa);
                    half ko = _SUz.y * step(.6, y) * smoothstep(_SOl.z - .022, _SOl.z - .008, ax) * step(ax, _KolUcu); c = lerp(c, _SR0.rgb * kat * (ax > _KolUcu - .008 ? .72 : 1.0), ko);
                    if ((y > .6 ? _SUz.y : _SUz.x) > .5) on = 1;   // uzatılan kumaşın iç yüzü de dıştan ışık alır (FS_NOR)
                }
                #endif
                #ifdef _ETEKLIK
                if (_KamAc.y > .5) c = SCKamuflaj(c, _Kam2.rgb, _Kam3.rgb, i.a1.xyz);
                #endif
                #ifdef _UNIFORMA
                if (_Dus > .5)
                {   // uniforma55.js › DUS_GLSL: düşman üniforması mavi-gri
                    if (wu.x > .975 && wu.y > .955) c = wu.y > .985 ? half3(.25, .17, .085) : half3(.62, .50, .32);
                    else
                    {
                        half dl = dot(c, Y3), kum = smoothstep(.52, .64, c.g / max(c.r, 1e-4)) * smoothstep(.006, .022, dl);
                        if (wu.y > .684 && wu.x < .632) kum = 0; if (wu.y > .336 && wu.y < .392 && ((wu.x > .090 && wu.x < .152) || (wu.x > .534 && wu.x < .596))) { kum = 1; dl = .135; } if (wu.y > .536 && wu.y < .61 && wu.x > .74) kum = 0;
                        c = lerp(c, half3(.50, .72, 1.16) * (.022 + 1.18 * dl), kum);
                    }
                }
                #endif
                #if defined(_BOLGE) || defined(_SIVIL) || defined(_UNIFORMA)
                { half tl = dot(c, Y3); c = lerp(c, max(tl + (c - tl) * .80, 0) * 1.04, tenM); }   // güçlü güneşte ten turuncuya kaymasın
                #endif
                half4 kab = 0;
                #ifdef _KOSTUM
                    kPar = saturate((1 - doku.a) / .7); kab = SAMPLE_TEXTURE2D(_KabMap, sampler_KabMap, i.uv.xy); kMet = kab.b; ruf = _Mavi > .5 ? lerp(_Ruf, .3, kMet) : lerp(_Ruf, .27, kMet); met = _Met * kMet;
                #endif
                #if defined(_BOLGE) || defined(_SIVIL)
                half eW = 0, eD = 0; half3 eI = 0;
                if (_EldA > .5)
                {   // eldiven.js: elin üstü desenli, avuç koyu deri, bilekte manşet
                    eW = smoothstep(.42, .56, i.a2.w); float3 ep = i.a3.xyz; float2 eu = float2(ep.x * .62 + .08, (ep.y + ep.z * .5) * 1.15 + .5); half4 eC = SAMPLE_TEXTURE2D(_EldTex, sampler_EldTex, float2(eu.x, 1.0 - eu.y));
                    half ust = smoothstep(-.25, .30, i.a3.w), man = 1 - smoothstep(.10, .125, ep.x), dik = (1 - smoothstep(.004, .012, abs(ep.x - .125))) * step(.35, frac(ep.y * 26.0)), par = (1 - smoothstep(.004, .016, abs(ep.x - .60))) + (1 - smoothstep(.003, .013, abs(ep.x - .80)));
                    half kt = dot(c, Y3), kr = .82 + .36 * saturate(kt * 2.2); half3 deri = half3(.030, .031, .034) * (1 + .5 * sin(ep.x * 210.0) * sin(ep.y * 210.0)); eD = ust * (1 - man) * (1 - .75 * min(1, par));
                    deri = lerp(deri, _EldD.rgb * (.88 + .24 * saturate(kt * 2.2)), _EldM.w); half3 k = lerp(deri, eC.rgb * kr, eD); k = lerp(k, eC.rgb * lerp(.55, .92, _EldM.w), man * lerp(.35, 1, _EldM.w)); k = lerp(k, half3(.72, .68, .58), dik * .8 * (1 - _EldM.w));
                    c = lerp(c, k, eW); ruf = lerp(ruf, lerp(.62, max(.26, _EldM.y), eD), eW); met = lerp(met, _EldM.x * .6 * eD, eW); eI = eC.rgb * eC.a * _EldM.z * eD * (.75 + .25 * sin(_SCZaman * 2.4 + ep.x * 9.0));
                }
                #endif
                // ---- normal
                half3 nG = normalize(i.nW.xyz) * on, n = nG;
                #ifdef _NORMALMAP
                {
                    half3 nt = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv.xy)), b = i.tW.w * cross(n, i.tW.xyz); n = normalize(mul(nt, half3x3(i.tW.xyz, b, n)));
                }
                #endif
                #ifdef _KOSTUM
                { half3 m = half3(kab.xy * 2 - 1, 0); m.z = sqrt(max(.06, 1 - dot(m.xy, m.xy))); n = Kabart(n, i.ws, wu, m); }
                #endif
                half3 v = GetWorldSpaceNormalizeViewDir(i.ws);
                // ---- uzak görünüş ve kenar ışığı (game.js › rimify ve kıyafetlerin kendi sayıları)
                #if defined(_BOLGE) || defined(_UNIFORMA)
                { half uu = .55 * smoothstep(60.0, 160.0, rz), ll = dot(c, Y3); half3 z = _Dus > .5 ? half3(.34, .50, .86) * (.050 + .80 * ll) : half3(.60, .74, .38) * (.040 + .56 * ll);
                  #ifdef _BOLGE
                  z = half3(.60, .72, .40) * (.030 + .42 * ll); uu *= _Can;
                  #endif
                  c = lerp(c, z, (_Dus > .5 ? .80 : .92) * uu); ruf = lerp(ruf, 1, uu); }
                #endif
                #if defined(_BOLGE) || defined(_SIVIL) || defined(_UNIFORMA) || (defined(_KOSTUM))
                if (_Mavi < .5)
                {
                    n = normalize(lerp(n, nG, smoothstep(28.0, 80.0, rz))); half rr = 1 - saturate(abs(dot(n, v))), kn = pow(max(rr, 1e-4), 3.0 - .9 * uz), gri = dot(c, Y3); half3 canli = max(lerp(half3(gri, gri, gri), c, 1.45), 0);
                    #if defined(_UNIFORMA)
                        isima += rimK * (c * .40 + .008) + half3(1, .92, .80) * (rimK * .13 * (1 - .7 * uz)) * kn;
                    #elif defined(_KOSTUM)
                        isima += rimK * (c * (.26 + .34 * uz) + (.010 + .016 * uz)) + half3(1, .89, .73) * (rimK * .12 * (1 + 2.2 * uz)) * kn;
                    #else
                        // 0xfff1dc doğrusal: 1, .879, .716
                        isima += _Can > .5 ? rimK * (canli * .26 + .010) + half3(1, .879, .716) * (rimK * .14 * (1 - .9 * uz)) * kn
                                           : rimK * (canli * (.30 + .38 * uz) + (.012 + .018 * uz)) + half3(1, .879, .716) * (rimK * .14 * (1 + 2.2 * uz)) * kn;
                    #endif
                }
                #endif
                #if defined(_BOLGE) || defined(_SIVIL)
                    isima = lerp(isima, eI, eW);
                #endif
                #ifdef _KOSTUM
                if (_Mavi < .5)
                {
                    isima += c * kPar * _Isi * (1 + _Nab * sin(_SCZaman * 1.9 + wu.y * 14.0));
                    if (_KIs.y > .001) { half al = kMet * smoothstep(.06, .26, c.r - c.b); float d = (i.a1.y - _KIs.x) / .075; isima += _KIs.y * (half3(1, .58, .13) * al * 1.7 * exp(-d * d) + c * half3(1, .72, .28) * al * .55 * (1 - smoothstep(-1.2, .4, d)) + half3(1, .60, .16) * .06 * exp(-d * d)); }
                }
                #endif
                Isik s = IsikTopla(i.cs, i.ws, n, v, i.sh, i.isik, c, met, ruf); half3 cik;
                #ifdef _KUMAS
                {   // güçlü ışıkta altın ve siyah beyaza yanmaz; maçta yakında karşıtlık artar
                    cik = s.yay + s.dogYan * lerp(half3(.22, .22, .22), saturate(c * 1.5), .75 * kMet + .15) + s.ortYan * _EnvGuc + isima;
                    half ep = max(cik.r, max(cik.g, cik.b)); if (ep > .42) cik *= (.42 + (ep - .42) / (1 + (ep - .42) * 1.35)) / ep;
                    half yk = _SCRimK * (1 - smoothstep(9.0, 45.0, vz)); cik = lerp(cik, pow(max(cik, 0), 1.55) * .92, yk);
                }
                #else
                    cik = s.yay + s.dogYan + s.ortYan * _EnvGuc + isima;
                #endif
                return half4(MixFog(cik, i.nW.w), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex GolgeKose
            #pragma fragment BosParca
            #pragma shader_feature_local_vertex _KUMAS
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DerinKose
            #pragma fragment DerinParca
            #pragma shader_feature_local_vertex _KUMAS
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DerinKose
            #pragma fragment DerinNormalParca
            #pragma shader_feature_local_vertex _KUMAS
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
