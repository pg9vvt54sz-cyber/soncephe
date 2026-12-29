// SON CEPHE – RP Sezon 01 malzemesi (rpmodel.js): taç, melek kanadı, ayı çantası, Pembe Kraliçe ve Buz Perisi kıyafetleri. Saç, peluş, kumaş ve tüy deseni uv'den çizilir.
Shader "SonCephe/KarakterRP"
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
        #define SC_RP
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
            #pragma shader_feature_local_vertex _KANAT
            #pragma shader_feature_local_vertex _KUMAS
            #pragma shader_feature_local_vertex _ETEK
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog

            // Renk kilidi (rpmodel.js › TERS): görsel tasarımın rengi ekranda aynen çıksın diye ton eşlemenin tersi uygulanır. Web kendi eşlemesinin tersini alır, burada URP'nin ACES'inin tersi alınır.
            float3 AcesCarpan(float3 a)
            {
                float d = rgb_2_saturation(a), g = 1.0 + glow_fwd(rgb_2_yc(a), RRT_GLOW_GAIN * sigmoid_shaper((d - .4) / .2), RRT_GLOW_MID); a *= g;
                float h = center_hue(rgb_2_hue(a), RRT_RED_HUE), w = smoothstep(0.0, 1.0, 1.0 - abs(2.0 * h / RRT_RED_WIDTH)); w *= w; a.r += w * rgb_2_saturation(a) * (RRT_RED_PIVOT - a.r) * (1.0 - RRT_RED_SCALE); return a;
            }
            float3 TonTersi(float3 c)
            {
                float m = max(c.r, max(c.g, c.b)); if (m > .8) c *= (.8 + .18 * (1.0 - exp((.8 - m) / .18))) / m;
                if (_SCTonTersi < .5) return c;
                if (_SCTonTersi > 1.5)
                {   // RenkYonetici web'in ton eşlemesini uygular: web'deki tersi aynen (pozlama 1,24 kabul edilir)
                    c = clamp(mul(float3x3(.643038, .311187, .045775, .059269, .931436, .009295, .005962, .063929, .930118), c), 0.0, .99); float3 b = .0245786 - .4329510 * c, m1 = 1.0 - .983729 * c; c = (sqrt(b * b + 4.0 * m1 * (.000090537 + .238081 * c)) - b) / (2.0 * m1);
                    return max(mul(float3x3(1.764741, -.675778, -.088963, -.147028, 1.160252, -.013224, -.036337, -.162436, 1.198773), c), 0.0) * (.6 / 1.24);
                }
                float3 y = mul(float3x3(.6130973, .3395229, .0473793, .0701942, .9163555, .0134523, .0206156, .1095698, .8698151), c);
                float l = dot(y, AP1_RGB2Y); y = max(lerp(l.xxx, y, 1.0 / ODT_SAT_FACTOR), 0.0); l = max(dot(y, AP1_RGB2Y), 1e-5); y *= pow(l, 1.0 / DIM_SURROUND_GAMMA - 1.0);   // ışıklılığın üssü: xyY'de yalnız Y değişir
                y = clamp(y, 0.0, .99); float3 a = .0245786 - .4329510 * y, k = 1.0 - .983729 * y; y = (sqrt(a * a + 4.0 * k * (.000090537 + .238081 * y)) - a) / (2.0 * k);
                l = dot(y, AP1_RGB2Y); float3 h = max(ACEScg_to_ACES(max(lerp(l.xxx, y, 1.0 / RRT_SAT_FACTOR), 0.0)), 1e-5), x = h;
                for (int t = 0; t < 2; t++) x = max(x * h / max(AcesCarpan(x), 1e-6), 1e-6);   // parıltı ve kırmızı düzelticisi: sabit nokta
                return max(ACES_to_unity(x), 0.0);
            }
            float rH(float2 p) { return frac(sin(dot(p, float2(41.3, 289.1))) * 43758.5453); }
            float rN(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f); return lerp(lerp(rH(i), rH(i + float2(1, 0)), f.x), lerp(rH(i + float2(0, 1)), rH(i + float2(1, 1)), f.x), f.y); }
            half4 frag(Ara i, FRONT_FACE_TYPE yuzV : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float vz = Uzak(i.ws), rz = vz * _SCRimZ; float2 vRu = i.uv.zw; float3 vRp = i.a1.xyz; half vDo = i.a3.w * _Dokulu; half4 vMal = i.a2; half tur = i.renk.a;
                half3 rDo = lerp(i.renk.rgb, SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb, vDo); float rTel = 0, rYa = 1.0 - smoothstep(3.0, 14.0, rz);
                if (vDo > .5 && tur > .5 && tur < 1.5) { float ar = smoothstep(.35, .8, abs(i.a1.w)) * rYa, t = rN(float2(vRp.x * 620.0, vRp.y * 9.0)) * .6 + rN(float2(vRp.x * 1500.0, vRp.y * 14.0)) * .4; rTel = (t - .5) * ar; rDo *= 1.0 + rTel * .8; }
                if (tur > 7.5 && vMal.x < .6) { float3 q = floor(vRp * 260.0); float t = rH(q.xy + q.z * 7.3), nn = rN(vRp.xz * 90.0 + vRp.y * 70.0); rDo *= 1.0 + ((nn - .5) * .10 + step(.978, t) * .60) * rYa; }
                if (tur > .5 && rYa > .01 && vDo < .5)
                {
                    if (tur < 1.5) { float t = rN(float2(vRu.x * 90.0, vRu.y * 3.0)) * .6 + rN(float2(vRu.x * 260.0, vRu.y * 5.0)) * .4; rTel = t - .5; rDo *= 1.0 + rTel * .95 * rYa; }
                    else if (tur < 2.5) { float2 q = vRu * float2(150.0, 95.0); float t = rN(q + rN(q * .21) * 5.0) * .55 + rN(vRu * float2(340.0, 180.0)) * .45; rTel = t - .5; rDo *= 1.0 + rTel * .55 * rYa; }
                    else if (tur < 3.5) { float2 q = vRu * 420.0; float t = sin(q.x) * sin(q.y); rDo *= 1.0 + t * .07 * rYa; rTel = t * .12; }
                    else if (tur < 4.5) { float d = abs(vRu.x - .5) * 2.0, t = sin(vRu.y * 70.0 + d * 26.0) * .5 + rN(float2(vRu.y * 60.0 + d * 22.0, d * 3.0)) - .5; rDo *= 1.0 + t * .13 * rYa * smoothstep(.03, .12, d) - .18 * (1.0 - smoothstep(.03, .09, d)) * rYa; rTel = t * .3; }
                    else if (tur > 5.5 && tur < 6.5) { float3 q = floor(vRp * 1400.0); float t = rH(q.xy + q.z * 7.3), nn = rN(vRp.xy * 260.0 + vRp.z * 190.0); rDo *= 1.0 + ((t - .5) * .13 + (nn - .5) * .10) * rYa; rTel = (nn - .5) * .3; }
                    else if (tur < 7.5) { float t = rN(vRu * 210.0); rDo *= 1.0 + (t - .5) * .16 * rYa; rTel = (t - .5) * .3; }
                }
                half ruf = clamp(vMal.y + rTel * .25, .05, 1.0), met = vMal.x * lerp(.92, .30, vDo);
                // hesap kameranın eksenlerinde (three.js görüş uzayı ile aynı: x sağ, y yukarı, z izleyene)
                half3 n = normalize(TransformWorldToViewDir(i.nW.xyz)) * IS_FRONT_VFACE(yuzV, 1.0, -1.0), rv = normalize(-TransformWorldToView(i.ws));
                if (tur > .5 && tur < 1.5) n = normalize(n + half3(rTel * .55 * rYa, 0, 0));
                half nv = saturate(abs(dot(n, rv))), fr = pow(max(1 - nv, 1e-4), 3), uz = smoothstep(6.0, 55.0, rz); half3 rr = reflect(-rv, n), isima = 0, dif = rDo;
                half rMe = .40 + .50 * smoothstep(-.25, .95, rr.y) + 1.05 * smoothstep(.55, .95, rr.y) * (1 - smoothstep(.6, 1.0, abs(rr.x))) + .45 * (1 - smoothstep(0.0, .35, abs(rr.y + .12))) * step(rr.y, .23);
                if (vMal.w > .1) { half3 q = normalize(n * 1.35 + rv.zxy * .9 + rv * .25); half a = abs(dot(q, half3(.53, .62, .58))), b = abs(dot(q, half3(-.71, .35, .61))), c = pow(max(abs(sin(a * 9.0 + b * 5.0)), 1e-4), 3); isima += vMal.w * lerp(1, .42, vDo) * (rDo * (.10 + .75 * a * a + .55 * c) + lerp(rDo, half3(1, .86, .97), .55) * (pow(max(b, 1e-4), 14) * .9 + fr * .55)); dif *= 1 - .45 * vMal.w * (1 - vDo); }
                isima += rDo * vMal.z * (1 + .25 * sin(_SCZaman * 1.6 + vRp.y * 20.0));
                if (tur > 1.5 && tur < 2.5) isima += rDo * fr * .55;
                isima += .5 * _SCRimK * (rDo * (.26 + .34 * uz) + (.010 + .016 * uz)) * (1 - .55 * vMal.x) + half3(1, .89, .93) * (_SCRimK * .12 * (1 + 2.2 * uz)) * fr;
                Isik s = IsikTopla(i.cs, i.ws, TransformViewToWorldDir(n), GetWorldSpaceNormalizeViewDir(i.ws), i.sh, i.isik, dif, met, ruf);
                half E = s.enerji, g = 1.95 * E / (E + 1.25), sp = min(dot(s.dogYan + s.ortYan * _EnvGuc, half3(.2126, .7152, .0722)), 4); const half3 St = half3(-.30, .78, .55); half st = .70 + .42 * smoothstep(-.7, 1.0, dot(n, St)), sh = pow(max(saturate(dot(n, normalize(St + half3(0, 0, 1)))), 1e-4), 14) * (1 - vMal.y);
                half3 ma = rDo * g * st + lerp(rDo, 1, .40) * sh * .42 * min(g, 1) + lerp(rDo, 1, .35) * sp * .05, me = rDo * rMe * st * (.42 + .60 * g) + lerp(rDo, 1, .45) * sp * .05;
                half3 re = rDo * (.30 + .70 * smoothstep(.05, .95, E)) * (.88 + .08 * g) * lerp(1, tur > 6.5 ? .42 + .74 * rMe : .81 + .25 * rMe, vMal.x) + (tur > 6.5 ? lerp(rDo, 1, .4) * (sh * .04 + sp * .010) : 0);
                half ci = step(7.5, tur), cm = step(.6, vMal.x), ny = n.y, kl = .62 + .38 * g * st, yu = smoothstep(-.55, .95, ny), kz = 1 - abs(dot(n, rv)), b1 = smoothstep(.58, .70, rr.y) * (1 - smoothstep(.80, .92, rr.y)), b2 = smoothstep(.06, .16, rr.y) * (1 - smoothstep(.22, .36, rr.y));
                half3 bo = rDo * half3(.94, .94, .98) * kl * (.43 + .37 * yu * yu + .10 * yu) + lerp(rDo, 1, .40) * (.19 * b1 + .13 * b2 + .12 * kz * kz * yu + sh * .10 + min(sp, 2) * .04), mt = rDo * kl * (.24 + .95 * smoothstep(.42, 1.55, rMe) * smoothstep(-.9, .4, ny) + .40 * b2) + lerp(rDo, half3(1, .92, .88), .62) * (.75 * b1 + .30 * b2 + min(sp, 2) * .08); bo = lerp(bo, mt, cm);
                half3 cik = TonTersi(lerp(lerp(lerp(ma, me, vMal.x), re, vDo), bo, ci) + isima);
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
            #pragma shader_feature_local_vertex _KANAT
            #pragma shader_feature_local_vertex _KUMAS
            #pragma shader_feature_local_vertex _ETEK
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
            #pragma shader_feature_local_vertex _KANAT
            #pragma shader_feature_local_vertex _KUMAS
            #pragma shader_feature_local_vertex _ETEK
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
            #pragma shader_feature_local_vertex _KANAT
            #pragma shader_feature_local_vertex _KUMAS
            #pragma shader_feature_local_vertex _ETEK
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
