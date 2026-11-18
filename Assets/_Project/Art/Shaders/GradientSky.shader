// OceanEscape/GradientSky — v1 (2026-11-16)
// Why a custom skybox instead of the panoramic texture (M_Skybox):
// the texture is an equirect gradient whose deep blue lives at the very
// top of the image. The play camera looks almost level, so it samples
// the texture's pale middle band and the sky reads white. This shader
// maps the gradient to the VIEW direction instead: deep blue #40B1F8
// overhead, pale cyan #9EF6FC at the horizon, sea haze #56B7D5 below
// it — so the sky stays blue even when the camera looks level.
// Mobile-cheap: no texture, one gradient, no fog on the sky itself.
// Fallback: M_Skybox.mat is untouched — re-assign it in Lighting if
// this ever renders wrong.
Shader "OceanEscape/GradientSky"
{
    Properties
    {
        _TopColor     ("Top Color", Color)     = (0.25, 0.69, 0.97, 1)
        _HorizonColor ("Horizon Color", Color) = (0.62, 0.96, 0.99, 1)
        _BottomColor  ("Below Horizon", Color) = (0.34, 0.72, 0.84, 1)
        _Exponent     ("Gradient Exponent", Float) = 1.5
        _HorizonOffset ("Horizon Offset", Float) = 0.08
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                float _Exponent;
                float _HorizonOffset;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirWS : TEXCOORD0;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                // The skybox mesh is centred on the camera, so the
                // object-space vertex position IS the view direction.
                OUT.dirWS = IN.positionOS.xyz;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 dir = normalize(IN.dirWS);
                float h = dir.y + _HorizonOffset;
                half3 col;
                if (h >= 0.0)
                    col = lerp(_HorizonColor.rgb, _TopColor.rgb, pow(saturate(h * 2.2), _Exponent));
                else
                    col = lerp(_HorizonColor.rgb, _BottomColor.rgb, pow(saturate(-h * 3.0), 1.0));
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}
