// OceanJumper/FoamQuad
// Procedural soft foam sprite — no texture needed. Renders a radial-gradient
// disc whose alpha is driven by instance colour (WakeFoam sets rgb = foam
// colour, a = fade). Used with WakeFoam's quad pool.
Shader "OceanJumper/FoamQuad"
{
    Properties
    {
        _Color ("Color", Color) = (0.96, 0.98, 1.0, 1)
        _Softness ("Edge Softness", Range(0.05, 0.95)) = 0.55
        _RingStrength ("Ring Strength", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Foam"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Softness;
                half _RingStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                half4  color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                half4  color      : TEXCOORD1;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float d = length(IN.uv - 0.5) * 2.0;      // 0 centre .. 1 edge
                half disc = smoothstep(1.0, 1.0 - _Softness, d);
                // Slight ring near the rim reads as foam churn rather than a blob.
                half ring = smoothstep(0.55, 0.85, d) * smoothstep(1.0, 0.85, d);
                half a = saturate(disc + ring * _RingStrength);
                half alpha = a * _Color.a * IN.color.a;
                return half4(_Color.rgb * IN.color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}
