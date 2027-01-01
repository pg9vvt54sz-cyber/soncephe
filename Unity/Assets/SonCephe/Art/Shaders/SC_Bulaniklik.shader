// SON CEPHE – ekran bulanıklığı (web/bulanik133.js: CSS blur ve hafif büyütme). Geçiş 0: yatay, 1: dikey Gauss (13 örnek), 2: sonucu büyüterek geri yazar, 3: yalnız dürbün camının dışına yazar.
Shader "SonCephe/Bulaniklik"
{
    Properties { _Adim("Örnek aralığı (uv)", Vector) = (0,0,0,0) _Buyutme("Büyütme", Float) = 1 _Cam("Camın merkezi, yarıçapı (ekran yüksekliği), güç", Vector) = (0,0,1,0) }
    HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        float4 _Adim; float _Buyutme; float4 _Cam;
        half3 Al(float2 uv) { return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).rgb; }
        // örnek aralığı sigmanın yarısı: ağırlık exp(-(i/2)^2/2)
        half4 Gauss(float2 uv, float2 a)
        {
            half3 c = Al(uv); half t = 1;
            [unroll] for (int i = 1; i <= 6; i++) { half w = exp(-(float)(i * i) * .125); c += (Al(uv + a * i) + Al(uv - a * i)) * w; t += 2 * w; }
            return half4(c / t, 1);
        }
    ENDHLSL
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass { Name "Yatay" HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); return Gauss(i.texcoord, float2(_Adim.x, 0)); }
            ENDHLSL }
        Pass { Name "Dikey" HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); return Gauss(i.texcoord, float2(0, _Adim.y)); }
            ENDHLSL }
        Pass { Name "Geri" HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); return half4(Al((i.texcoord - .5) / max(1, _Buyutme) + .5), 1); }
            ENDHLSL }
        Pass { Name "Durbun" Blend SrcAlpha OneMinusSrcAlpha, Zero One HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float2 p = (i.texcoord - .5) * float2(_ScreenParams.x / _ScreenParams.y, 1) - _Cam.xy;
                half a = smoothstep(_Cam.z, _Cam.z * 1.07, length(p)) * _Cam.w; clip(a - .004); return half4(Al(i.texcoord), a);
            }
            ENDHLSL }
    }
    Fallback Off
}
