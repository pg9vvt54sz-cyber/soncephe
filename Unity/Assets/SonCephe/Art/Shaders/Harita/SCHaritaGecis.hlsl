#ifndef SC_HARITA_GECIS
#define SC_HARITA_GECIS
#ifndef HORNEK // köşe rengi ile kopya renginin birleşimi
#define HORNEK(c, o) ((c) * half4((o).rgb, 1))
#endif
#ifndef HUV // köşenin uv'si: sıkışık köşe düzeninde çarpan kopya rengindedir (SC1915.hlsl)
#define HUV(i) float4((i).uv, (i).uv1)
#endif
Ara HVert(Giris i)
{
    Ara o = (Ara)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    float3 ws = TransformObjectToWorld(i.yer.xyz), n = TransformObjectToWorldNormal(i.normal); float4 ek = 0;
    HKose(i, ws, n, ek);
    o.ws = ws; o.cs = TransformWorldToHClip(ws); o.nW = half4(n, ComputeFogFactor(o.cs.z)); o.uv = HUV(i); o.ek = ek; o.isik = VertexLighting(ws, n); o.renk = HORNEK(i.renk, ORNEK_RENK);
    #ifdef HFENER
        o.fener = HFenerIsik(ws, n);
    #endif
    return o;
}
half4 HFrag(Ara i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    Yuzey y; y.renk = 1; y.alfa = 1; y.isima = 0; y.ham = 0; y.yesil = 0; y.normal = normalize(i.nW.xyz) * (HTEK_NORMAL ? 1.0 : IS_FRONT_VFACE(yuz, 1.0, -1.0));
    HYuzey(i, y);
    #ifdef HHAM
        half3 d = y.renk;
    #else
        InputData g = (InputData)0; g.positionWS = i.ws; g.positionCS = i.cs; g.normalWS = y.normal; g.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws); g.shadowCoord = TransformWorldToShadowCoord(i.ws); g.fogCoord = i.nW.w;
        g.vertexLighting = i.isik; g.bakedGI = SampleSH(y.normal); g.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs); g.shadowMask = half4(1, 1, 1, 1);
        half3 d = UniversalFragmentBlinnPhong(g, y.renk, half4(0, 0, 0, 1), 0, y.isima, y.alfa, half3(0, 0, 1)).rgb; d = lerp(d, y.renk, y.ham);
        #ifdef HYESIL // gün batımının kızıl ışığında da yeşil kalır
            if (y.yesil > 0) d.rb = min(d.rb, d.gg * half2(.68, .60));
        #endif
    #endif
    #ifdef HONCARP // önceden çarpılmış saydamlık
        return half4(MixFog(d, i.nW.w) * y.alfa, y.alfa);
    #else
        return half4(MixFog(d, i.nW.w), y.alfa);
    #endif
}
// gölge ve derinlik
float3 _LightDirection, _LightPosition;
struct AraD { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float4 uv : TEXCOORD1; half3 n : TEXCOORD2; half4 renk : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
AraD HDerinVert(Giris i)
{
    AraD o; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); float3 ws = TransformObjectToWorld(i.yer.xyz), n = TransformObjectToWorldNormal(i.normal); float4 ek = 0; HKose(i, ws, n, ek);
    o.ws = ws; o.n = n; o.uv = HUV(i); o.renk = i.renk;
    #ifdef HGOLGE
        #if _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 l = normalize(_LightPosition - ws);
        #else
            float3 l = _LightDirection;
        #endif
        o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(ws, n, l)));
    #else
        o.cs = TransformWorldToHClip(ws);
    #endif
    return o;
}
half4 HGolgeFrag(AraD i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); HKes(i.uv, i.renk, i.ws); return 0; }
half HDerinFrag(AraD i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); HKes(i.uv, i.renk, i.ws); return i.cs.z; }
half4 HDerinNormalFrag(AraD i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); HKes(i.uv, i.renk, i.ws); return half4(NormalizeNormalPerPixel(i.n), 0); }
#endif
