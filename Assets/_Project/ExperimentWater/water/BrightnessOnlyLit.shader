// Ocean Escape / BrightnessOnlyLit
// Per-face BRIGHTNESS from the directional light's DIRECTION only.
// The texture colour is multiplied by ONE number (same for R, G and B),
// so the hue can never change -- a face can only get brighter or darker,
// never a different colour. No tint, no light colour, no fog, no ambient,
// no specular, no environment reflection, no shadow maps.
// Facing the sun = 1.00 (exact texture colour). Facing fully away =
// _MinBrightness (default 0.70), never black. Sideways = ~0.85.
// Mobile cost: 1 texture sample + a dot product. One light, no passes.
Shader "OceanEscape/BrightnessOnlyLit"
{
    Properties
    {
        _BaseMap       ("Base Map", 2D) = "white" {}
        _BaseColor     ("Base Color", Color) = (1, 1, 1, 1)
        _MinBrightness ("Minimum Brightness (face pointing away from sun)", Range(0, 1)) = 0.70
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half   _MinBrightness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs   nor = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = pos.positionCS;
                OUT.normalWS   = nor.normalWS;
                OUT.uv         = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;

                float3 N = normalize(IN.normalWS);

                // DIRECTION only. mainLight.color is never read, so the
                // light's colour/intensity can never recolour the boat.
                Light mainLight = GetMainLight();

                // -1 = face pointing fully away from the sun
                // +1 = face pointing straight at the sun
                float facing = dot(N, mainLight.direction);

                // Remap -1..+1 into 0..1, then squeeze into
                // _MinBrightness..1 -- one single brightness number.
                float wrapped    = facing * 0.5 + 0.5;
                float brightness = lerp(_MinBrightness, 1.0, wrapped);

                // THE point of this shader: R, G and B are all multiplied
                // by the SAME number, so their ratio (the hue) is untouched.
                half3 col = albedo.rgb * brightness;
                return half4(col, albedo.a);
            }
            ENDHLSL
        }

        // Keeps the object correct in the depth texture / depth prepass.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }

            ColorMask 0
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vertDepth
            #pragma fragment fragDepth

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct AttributesD { float4 positionOS : POSITION; };
            struct VaryingsD   { float4 positionCS : SV_POSITION; };

            VaryingsD vertDepth(AttributesD IN)
            {
                VaryingsD OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                return OUT;
            }

            half4 fragDepth(VaryingsD IN) : SV_Target { return 0; }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
