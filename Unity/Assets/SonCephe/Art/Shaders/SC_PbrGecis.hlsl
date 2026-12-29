// SC_Pbr.hlsl ile kurulan yüzeyin geçişleri
#if defined(GECIS_ILERI)
Ara vert(Giris i)
{
    Ara o = (Ara)0;
    UNITY_SETUP_INSTANCE_ID(i);
    UNITY_TRANSFER_INSTANCE_ID(i, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.os = i.yer.xyz; o.nO = i.normal;
    SCKose(i);
    VertexPositionInputs p = GetVertexPositionInputs(i.yer.xyz);
    VertexNormalInputs n = GetVertexNormalInputs(i.normal, i.egim);
    o.cs = p.positionCS; o.ws = p.positionWS;
    o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.uv2 = i.uv2; o.uv3 = i.uv3; o.renk = i.renk;
    o.nW = half4(n.normalWS, ComputeFogFactor(p.positionCS.z));
    o.tW = half4(n.tangentWS, i.egim.w * GetOddNegativeScale());
    o.sh = SampleSHVertex(n.normalWS);
    o.isik = VertexLighting(p.positionWS, n.normalWS);
    return o;
}
half4 frag(Ara i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    SCKes(i, SCUzak(i.ws));
    half3 V = GetWorldSpaceNormalizeViewDir(i.ws);
    Yuzey y = (Yuzey)0;
    half4 c = SCTaban(i.uv);
    y.renk = c.rgb; y.alfa = c.a; y.metal = _Metallic; y.puruz = 1 - _Smoothness; y.kapanma = 1;
    y.n = normalize(i.nW.xyz) * IS_FRONT_VFACE(yuz, 1.0, -1.0);
    #ifdef _NORMALMAP
        half3 nt = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
        y.n = normalize(mul(nt, half3x3(i.tW.xyz, i.tW.w * cross(y.n, i.tW.xyz), y.n)));
    #endif
    #if defined(_METALLICSPECGLOSSMAP) || defined(_OCCLUSIONMAP)
        half4 mos = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, i.uv);
        #ifdef _METALLICSPECGLOSSMAP
            y.metal = mos.r; y.puruz = 1 - mos.a * _Smoothness;
        #endif
        #ifdef _OCCLUSIONMAP
            y.kapanma = LerpWhiteTo(mos.g, _OcclusionStrength);
        #endif
    #endif
    #ifdef _EMISSION
        y.isima = _EmissionColor.rgb;
    #endif
    SCYuzey(i, V, y);
    SurfaceData s = (SurfaceData)0;
    s.albedo = y.renk; s.alpha = y.alfa; s.metallic = saturate(y.metal); s.smoothness = 1 - clamp(y.puruz, .04, 1); s.occlusion = y.kapanma; s.emission = y.isima; s.normalTS = half3(0, 0, 1);
    InputData g = (InputData)0;
    g.positionWS = i.ws; g.positionCS = i.cs; g.normalWS = y.n; g.viewDirectionWS = V;
    g.shadowCoord = TransformWorldToShadowCoord(i.ws);
    g.fogCoord = i.nW.w; g.vertexLighting = i.isik;
    g.bakedGI = SampleSHPixel(i.sh, y.n);
    g.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
    g.shadowMask = half4(1, 1, 1, 1);
    half4 d = UniversalFragmentPBR(g, s);
    d.rgb = MixFog(lerp(d.rgb, y.duz, y.duzPay), i.nW.w);
    #ifndef _SURFACE_TYPE_TRANSPARENT
        d.a = 1;
    #endif
    return d;
}
#else
#ifdef GECIS_GOLGE
float3 _LightDirection, _LightPosition;
#endif
struct AraD { float4 cs : SV_POSITION; half3 n : TEXCOORD0; float3 ws : TEXCOORD1; };
AraD vert(Giris i)
{
    AraD o;
    UNITY_SETUP_INSTANCE_ID(i);
    SCKose(i);
    float3 w = TransformObjectToWorld(i.yer.xyz), n = TransformObjectToWorldNormal(i.normal);
    o.ws = w; o.n = n;
    #ifdef GECIS_GOLGE
        #if _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 l = normalize(_LightPosition - w);
        #else
            float3 l = _LightDirection;
        #endif
        o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, n, l)));
    #else
        o.cs = TransformWorldToHClip(w);
    #endif
    return o;
}
#if defined(GECIS_NORMAL)
half4 frag(AraD i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
#elif defined(GECIS_DERINLIK)
half frag(AraD i) : SV_Target { return i.cs.z; }
#else
half4 frag(AraD i) : SV_Target { return 0; }
#endif
#endif
