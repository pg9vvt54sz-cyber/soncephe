// Silah yuvasındaki koyu silah resmi: web filter: brightness(1.7) contrast(.9)
Shader "SonCephe/ArayuzParlak"
{
    Properties
    {
        [PerRendererData] _MainTex ("Resim", 2D) = "white" {}
        _Color ("Renk", Color) = (1,1,1,1)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); half4 _Color; float4 _ClipRect; int _UIVertexColorAlwaysGammaSpace;
            struct Giris { float4 yer : POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; };
            struct Ara { float4 ekran : SV_POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; float2 yer : TEXCOORD1; };
            Ara vert (Giris v)
            {
                Ara o; o.ekran = TransformObjectToHClip(v.yer.xyz); o.uv = v.uv; o.yer = v.yer.xy; o.renk = v.renk;
                #ifndef UNITY_COLORSPACE_GAMMA
                if (_UIVertexColorAlwaysGammaSpace) o.renk.rgb = SRGBToLinear(o.renk.rgb);
                #endif
                o.renk *= _Color; return o;
            }
            half4 frag (Ara i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.renk; 
                #ifndef UNITY_COLORSPACE_GAMMA
                c.rgb = SRGBToLinear(saturate((LinearToSRGB(c.rgb) * 1.7 - .5) * .9 + .5));
                #else
                c.rgb = saturate((c.rgb * 1.7 - .5) * .9 + .5);
                #endif
                #ifdef UNITY_UI_CLIP_RECT
                float2 ic = step(_ClipRect.xy, i.yer) * step(i.yer, _ClipRect.zw); c.a *= ic.x * ic.y;
                #endif
                return c;
            }
            ENDHLSL
        }
    }
}
