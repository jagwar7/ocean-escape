// Ocean Escape / HybridCasualLit
// Flat-bright lighting for hybrid-casual, URP. Guarantees NO black side:
// the directional light is remapped so a face pointing directly AWAY
// from the sun still gets _MinLight (default 0.70) of its own colour.
// This shader IGNORES scene ambient, fill lights and shadow maps on
// purpose -- the result is the same in every scene, editor and phone.
Shader "OceanEscape/HybridCasualLit"
{
    Properties
    {
        _BaseMap   ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)

        // THE guarantee: 0 = old realistic black side, 1 = totally flat.
        // 0.70 = reference game: back side at 70% brightness, still shaped.
        _MinLight  ("Minimum Brightness (back side)", Range(0, 1)) = 0.70

        // Fake sky/water bounce, built in so no scene setting can remove it.
        _SkyTint    ("Top Tint (sky)", Color)    = (1, 1, 1, 1)
        _GroundTint ("Bottom Tint (water)", Color) = (0.88, 0.95, 1, 1)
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
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half   _MinLight;
                half4  _SkyTint;
                half4  _GroundTint;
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
                float  fogFactor  : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs   nor = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = pos.positionCS;
                OUT.normalWS   = nor.normalWS;
                OUT.uv         = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.fogFactor  = ComputeFogFactor(pos.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;

                float3 N = normalize(IN.normalWS);
                Light mainLight = GetMainLight(); // direction + colour ONLY.
                                                  // shadowAttenuation is never used.

                // 1) Raw facing: -1 = facing exactly away from sun, +1 = facing sun.
                float facing = dot(N, mainLight.direction);

                // 2) Remap -1..+1 into 0..1 (this is called wrapped / half lighting).
                float wrapped = facing * 0.5 + 0.5;

                // 3) THE FLOOR: squeeze 0..1 into _MinLight..1.
                //    Away-facing pixel: lerp(0.70, 1, 0) = 0.70 -- never 0, never black.
                //    Sun-facing pixel:  lerp(0.70, 1, 1) = 1.00 -- full colour.
                float lightAmount = lerp(_MinLight, 1.0, wrapped);

                // 4) Fake hemisphere tint: top faces get sky tint,
                //    bottom faces get the slightly blue water tint.
                half3 tint = lerp(_GroundTint.rgb, _SkyTint.rgb, N.y * 0.5 + 0.5);

                half3 col = albedo.rgb * mainLight.color * lightAmount * tint;
                col = MixFog(col, IN.fogFactor);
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
