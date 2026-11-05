// OceanJumper/WakeTrail — v2
// Textured boat wake. v2 adds a BREAKUP layer: a second foam texture
// (WaterFoam.png) scrolling at its own rate, multiplied over the wake,
// so the foam churns and dissolves instead of sliding as one printed
// image. WakeTrail.cs drives _Opacity (speed) and _FoamScroll.
Shader "OceanJumper/WakeTrail"
{
    Properties
    {
        _MainTex ("Trail Texture", 2D) = "black" {}
        _FoamTex ("Foam Breakup Texture", 2D) = "black" {}
        _Color   ("Foam Color", Color) = (0.96, 0.99, 1.0, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.9
        _BreakupAmount ("Breakup Amount", Range(0, 1)) = 0.6
        [HideInInspector] _FoamScroll ("Foam Scroll", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "WakeTrail"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_FoamTex); SAMPLER(sampler_FoamTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4  _Color;
                half   _Opacity;
                half   _BreakupAmount;
                float  _FoamScroll;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float2 uv2        : TEXCOORD1;   // unrotated uv (for fades/breakup)
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;   // scrolled (for sampling)
                float2 rawUv      : TEXCOORD1;   // unrotated (for fades/breakup)
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.rawUv = IN.uv2;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float foam = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).r;

                // Breakup: churning foam noise over the wake shape.
                // The floor is HIGH (0.82) on purpose: the breakup may
                // only modulate the foam, never gate it — a low floor
                // made whole stretches of the trail fade out in turns,
                // which read as breaks in the trail.
                float2 buv = float2(IN.rawUv.x * 2.0, IN.rawUv.y * 5.0)
                           + float2(0.0, _FoamScroll);
                float brk = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, buv).r;
                float breakup = lerp(1.0, 0.82 + 0.33 * brk, _BreakupAmount);

                half a = foam * _Opacity * breakup;
                // Soften the far end (rawUv.y = 0 at the far edge, 1 at
                // the stern) so the trail melts into the water.
                a *= smoothstep(0.0, 0.3, IN.rawUv.y);
                return half4(_Color.rgb, a * _Color.a);
            }
            ENDHLSL
        }
    }
}
