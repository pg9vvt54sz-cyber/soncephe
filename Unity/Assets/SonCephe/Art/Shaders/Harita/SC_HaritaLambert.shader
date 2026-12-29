// SON CEPHE – haritaların kodla çizilen duran parçaları: web'in MeshLambertMaterial'ı (doku × köşe rengi × kopya rengi), isteğe bağlı normal haritası, alfa kesme, seken ışık.
// _BOYA: köşe alfası 1 olan yer kopyanın rengini alır, 0 olan (kapı kolu, menteşe) kendi renginde kalır (kapi50.js). _SUTUN: doku üç sütundur, sütunu kopya renginin alfası seçer (uzak kapı).
Shader "SonCephe/HaritaLambert"
{
    Properties
    {
        [MainTexture] _BaseMap("Doku", 2D) = "white" {} [Normal] _BumpMap("Normal", 2D) = "bump" {} [MainColor] _BaseColor("Renk", Color) = (1,1,1,1) _OrnekRenk("Kopya rengi", Vector) = (1,1,1,1)
        _BumpScale("Normal gücü", Float) = 1 _BumpY("Normal yeşilinin yönü (web v'si Unity'de ters: -1)", Float) = -1 _Cutoff("Kesme", Range(0,1)) = .5 _Isima("Kendi ışıması (doku ile çarpılır)", Vector) = (0,0,0,0) _Sek("Seken ışık payı", Float) = 0 _Ortam("Oda ortamının gücü (sahne yansıması = 1)", Float) = 1 _OrtamDag("Oda ortamının dağınık payı", Float) = 1 _Puruz("Pürüz", Range(0,1)) = .93 _Metal("Metal", Range(0,1)) = 0 _Kose("Köşe rengi tabanı, çarpanı", Vector) = (0,1,0,0) _Ton("Ton (rgb), doygunluk", Vector) = (1,1,1,1) _KutuBoy("Dünya kutusu kaplaması (1/m)", Float) = 1 _IcK("İç mekân ışığı: taban, y, x, z", Vector) = (1,0,0,0)
        [Toggle(_ALPHATEST_ON)] _AlphaClip("Alfa kesme", Float) = 0 [Toggle(_NORMALMAP)] _NormalVar("Normal haritası", Float) = 0 [Toggle(_BOYA)] _Boya("Boya maskesi", Float) = 0 [Toggle(_SUTUN)] _Sutun("Üç sütun", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Yüz", Float) = 2 _SrcBlend("", Float) = 1 _DstBlend("", Float) = 0 _ZWrite("", Float) = 1 _Kay("Derinlik kayması", Float) = 0
    }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
    CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor; half4 _Isima; float4 _Kose; half4 _Ton; half4 _IcK; float _KutuBoy; half _BumpScale; half _BumpY; half _Cutoff; half _Sek; half _Ortam; half _OrtamDag; half _Puruz; half _Metal;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #ifdef _BOYA
        #define HORNEK(c, o) half4((c).rgb * lerp(half3(1, 1, 1), (o).rgb, (c).a), 1)
    #endif
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        ek.xy = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
        #ifdef _SUTUN
            ek.x = (ek.x + ORNEK_RENK.w) / 3.0;
        #endif
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        #ifdef _KUTU // buyuk.js kutuKat: üçgenin baktığı yön hangi eksene yakınsa o düzlemden kaplanır; kayanın merkezi sıfırdır
            float3 dx = ddx(i.ws), dy = ddy(i.ws), a = abs(cross(dx, dy)), w = HWeb(i.ws) - float3(-HYER.x, 0, HYER.z); dx = HWeb(dx); dy = HWeb(dy); float2 u, ux, uy;
            if (a.y > a.x && a.y > a.z) { u = w.xz; ux = dx.xz; uy = dy.xz; } else if (a.x > a.z) { u = w.zy; ux = dx.zy; uy = dy.zy; } else { u = w.xy; ux = dx.xy; uy = dy.xy; }
            float2 kb = float2(_KutuBoy, -_KutuBoy); half4 c = SAMPLE_TEXTURE2D_GRAD(_BaseMap, sampler_BaseMap, u * kb, ux * kb, uy * kb) * _BaseColor;
        #else
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.ek.xy) * _BaseColor;
        #endif
        #ifdef _TONLA
            c.rgb = lerp(dot(c.rgb, half3(.3, .5, .2)).xxx, c.rgb, _Ton.w) * _Ton.rgb;
        #endif
        #ifdef _ALPHATEST_ON
            clip(c.a - _Cutoff);
        #endif
        c.rgb *= _Kose.x + _Kose.y * i.renk.rgb; y.renk = c.rgb; y.alfa = c.a; y.isima = c.rgb * _Isima.rgb + c.rgb * _HaritaSek * _Sek;
        #if defined(_CEPHE) || defined(_CATI) // ada evleri (buyuk.js adaEv yas): geniş ölçekte ton farkı; cephede duvar dibi çamuru ve saçak altı akıntısı, aynı dokudan
            float2 hm = float2(i.ek.x, 1 - i.ek.y); half o = dot(SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2(.5, .5), 12).rgb, half3(.333, .333, .333)), t1 = dot(SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, float2(hm.x * .31 + .17, .83 - hm.y * .31), 2).rgb, half3(.333, .333, .333)), t2 = dot(SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, float2(hm.y * .83 + .4, .6 - hm.x * .83), 3).rgb, half3(.333, .333, .333)), gz = clamp(1 + (t1 / o - 1) * .55 + (t2 / o - 1) * .35, .68, 1.25); y.renk *= gz;
            #ifdef _CEPHE
                float hh = hm.y * 5.2, kr = frac((hh - .12) / 3.4) * 3.4 - .4; half dip = 1 - smoothstep(.05, 1.05, hh + (gz - 1) * 2.4), ak = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, float2(hm.x * 2.3, 1 - hm.y * .09), 1.5).g / o; y.renk = lerp(y.renk, y.renk * half3(.62, .54, .43), dip * .8); y.renk *= 1 - smoothstep(1.7, 2.95, kr) * clamp((1.06 - ak) * 1.5, 0, .42);
            #else
                if (dot(y.normal, i.nW.xyz) < 0) y.isima += y.renk * .16; // çatının altı
            #endif
        #endif
        #ifdef _ICISIK // bina içi: güneş ve gök girmez, yöne bağlı sabit ışık (kaleciz56.js mTi)
            half3 wn = HWeb(y.normal); y.ham = 1; y.renk *= _IcK.x + _IcK.y * wn.y + _IcK.z * wn.x + _IcK.w * wn.z;
        #endif
        #ifdef _NORMALMAP
            y.normal = HNormal(i.ws, y.normal, i.ek.xy, UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.ek.xy), _BumpScale) * half3(1, _BumpY, 1));
        #endif
        #ifdef _STANDART // web'in MeshStandardMaterial'ı: oda ortamının dağınık ışığı (en bulanık kademe) ve pürüze göre yansıması (three.js DFGApprox)
            half3 bak = GetWorldSpaceNormalizeViewDir(i.ws), f0 = lerp(half3(.04, .04, .04), y.renk, _Metal); half4 dr = _Puruz * half4(-1, -.0275, -.572, .022) + half4(1, .0425, 1.04, -.04);
            half da = min(dr.x * dr.x, exp2(-9.28 * saturate(dot(y.normal, bak)))) * dr.x + dr.y; half3 tek = f0 * (-1.04 * da + dr.z) + (1.04 * da + dr.w); y.renk *= 1 - _Metal;
            y.isima += GlossyEnvironmentReflection(reflect(-bak, y.normal), _Puruz, 1) * tek * _Ortam + GlossyEnvironmentReflection(y.normal, 1, 1) * y.renk * (1 - tek) * _OrtamDag;
        #endif
    }
    void HKes(float4 uv, half4 renk, float3 ws)
    {
        #ifdef _ALPHATEST_ON
            clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv.xy * _BaseMap_ST.xy + _BaseMap_ST.zw).a * _BaseColor.a - _Cutoff);
        #endif
    }
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local _ALPHATEST_ON
    #pragma shader_feature_local _BOYA
    #pragma shader_feature_local _SUTUN
    #pragma shader_feature_local_fragment _STANDART
    #pragma shader_feature_local_fragment _ _KUTU _TONLA _ICISIK _CEPHE _CATI
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull [_Cull] Blend [_SrcBlend] [_DstBlend] ZWrite [_ZWrite] Offset [_Kay], [_Kay]
            HLSLPROGRAM
            #pragma vertex HVert
            #pragma fragment HFrag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma shader_feature_local_fragment _NORMALMAP
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode" = "ShadowCaster" } Cull [_Cull] ColorMask 0
            HLSLPROGRAM
            #define HGOLGE
            #pragma vertex HDerinVert
            #pragma fragment HGolgeFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } Cull [_Cull] ColorMask R
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinNormalFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
    }
    FallBack Off
}
