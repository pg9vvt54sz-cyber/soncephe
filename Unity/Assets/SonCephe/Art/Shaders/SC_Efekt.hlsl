// SON CEPHE – savaş efektlerinin ortak girişi: dörtgen kümesi (EfektAgi.cs). k = köşe (x, y) ve parça sırası; uv köşe dokusu; a-d parçanın değerleri.
#ifndef SC_EFEKT_INCLUDED
#define SC_EFEKT_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct EfGiris { float3 k : POSITION; float2 uv : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; float4 c : TEXCOORD3; float4 d : TEXCOORD4; };
#define EF_YOK float4(0, 0, -10, 1)
#define EF_SAG (UNITY_MATRIX_V[0].xyz)
#define EF_UST (UNITY_MATRIX_V[1].xyz)
float efGur(float2 p) { return frac(sin(dot(floor(p), float2(12.99, 78.23))) * 43758.5); }
float efYum(float2 p) { float2 f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(efGur(p), efGur(p + float2(1, 0)), f.x), lerp(efGur(p + float2(0, 1)), efGur(p + 1), f.x), f.y); }
float4 efBak(float3 yer, float2 q) { return TransformWorldToHClip(yer + EF_SAG * q.x + EF_UST * q.y); }   // kameraya dönük köşe
// web renkleri ekran (sRGB) uzayında yazılıdır
half3 efDog(half3 c) { return c * (c * (c * .305306011 + .682171111) + .012522878); }
#endif
