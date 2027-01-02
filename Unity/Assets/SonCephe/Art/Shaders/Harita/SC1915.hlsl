#ifndef SC_1915
#define SC_1915
// SON CEPHE – Çanakkale 1915 yapı takımı (cnk1915.js): sıkışık köşe (AgPaketi.D15: konum i16 + katman, normal i8, renk u8, uv i16), fener ışığı ve havanın ortak değerleri. SCHarita.hlsl'den sonra, geçişlerden önce eklenir.
float4 _Fener[8]; float3 _FenerRenk, _Yap15, _Gok15; // fener: Unity dünyası, w menzil · yaprağın geçirdiği ışık · yansıyan gök (Sahne1915.cs yazar)
half3 HFenerIsik(float3 ws, float3 n)
{
    float3 o = 0; for (int k = 0; k < 8; k++) { float R = _Fener[k].w; if (R > .01) { float3 d = _Fener[k].xyz - ws; float l = length(d); if (l < R) { float s = 1 - l / R; o += max(0, dot(n, d / max(l, .05)) * .75 + .25) * s * s / (.35 + l * l * .09); } } } return o * _FenerRenk;
}
#define KATMAN(i) ((i).yer.w * 32767)
#endif
