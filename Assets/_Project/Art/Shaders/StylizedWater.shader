// OceanJumper/StylizedWater — v4 (FULL REPLACEMENT)
// Texture-driven stylised water for URP. Why this replaces the old shader:
// sine-wave math on a flat plane always tiles into visible rows and blobs.
// This version takes its surface detail from two seamless painted textures
// (soft colour blotches + foam streaks) scrolling at different scales and
// speeds, so the eye never catches a repeating maths pattern.
//   - Colour: distance gradient — deep blue near the camera, bright
//     turquoise further out, then REAL scene fog melts the horizon.
//   - Foam streaks: two scrolling foam layers multiplied together, so white
//     whitecaps appear only where both layers overlap — broken, irregular.
//   - Shore foam: scene-depth based (kept from v2) — foam hugs anything
//     crossing the surface. Needs the URP Asset "Depth Texture" ON.
//   - Vertex swell: two gentle sine waves move the surface (and stay in
//     sync with BoatBob) — the SHAPE moves, the DETAIL comes from textures.
Shader "OceanJumper/StylizedWater"
{
    Properties
    {
        _DeepColor    ("Deep Color (near)", Color)    = (0.02, 0.30, 0.60, 1)
        _FarColor     ("Far Color", Color)            = (0.08, 0.58, 0.82, 1)
        _FoamColor    ("Foam Color", Color)           = (0.96, 0.99, 1.0, 1)

        _BlotchTex    ("Blotch Texture", 2D)          = "gray" {}
        _BlotchScale  ("Blotch Tile Size (m)", Float) = 46
        _BlotchAmount ("Blotch Amount", Range(0, 1))  = 0.5

        _FoamTex      ("Foam Streak Texture", 2D)     = "black" {}
        _FoamTileSize ("Foam Tile Size (m)", Float)   = 26
        _FoamAmount   ("Foam Amount", Range(0, 1))    = 0.55
        _ScrollSpeed  ("Scroll Speed", Range(0, 1))   = 0.35

        _WaveHeight   ("Swell Height", Range(0, 1))   = 0.35
        _WaveLength   ("Swell Length", Range(6, 30))  = 18
        _WaveSpeed    ("Swell Speed", Range(0, 4))    = 1.1

        _ShoreFoamWidth    ("Shore Foam Width", Range(0.05, 3)) = 1.1
        _ShoreFoamStrength ("Shore Foam Strength", Range(0, 1)) = 0.9

        _SpecularStrength ("Specular Strength", Range(0, 1)) = 0.25
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_BlotchTex); SAMPLER(sampler_BlotchTex);
            TEXTURE2D(_FoamTex);   SAMPLER(sampler_FoamTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _FarColor;
                half4 _FoamColor;
                float _BlotchScale;
                half  _BlotchAmount;
                float _FoamTileSize;
                half  _FoamAmount;
                half  _ScrollSpeed;
                half  _WaveHeight;
                half  _WaveLength;
                half  _WaveSpeed;
                half  _ShoreFoamWidth;
                half  _ShoreFoamStrength;
                half  _SpecularStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float  viewDepth  : TEXCOORD2;
                float  fogFactor  : TEXCOORD3;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);

                // Gentle two-wave swell (shape only — no colour comes from it).
                float t = _Time.y * _WaveSpeed;
                float k1 = 6.28318 / _WaveLength;
                float k2 = 6.28318 / (_WaveLength * 0.53);
                float2 d1 = float2(0.98, 0.20);
                float2 d2 = float2(-0.37, 0.93);
                float p1 = dot(posWS.xz, d1) * k1 + t;
                float p2 = dot(posWS.xz, d2) * k2 + t * 1.35 + 1.7;
                float h = sin(p1) * 0.72 + sin(p2) * 0.28;
                posWS.y += h * _WaveHeight;
                float2 grad = (d1 * (k1 * 0.72 * cos(p1)) + d2 * (k2 * 0.28 * cos(p2))) * _WaveHeight;

                OUT.positionWS = posWS;
                OUT.normalWS = normalize(float3(-grad.x, 1.0, -grad.y));
                OUT.positionCS = TransformWorldToHClip(posWS);
                OUT.viewDepth = -TransformWorldToView(posWS).z;
                OUT.fogFactor = ComputeFogFactor(OUT.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y;

                // --- Base colour: distance gradient deep -> far ---
                half distMix = smoothstep(3.0, 45.0, IN.viewDepth);
                half3 col = lerp(_DeepColor.rgb, _FarColor.rgb, distMix);

                // --- Blotch layer: slow large-scale colour drift ---
                // One texture, sampled twice at different scales/offsets and
                // multiplied, so its own tiling never shows as a pattern.
                float2 buv1 = IN.positionWS.xz / _BlotchScale + float2(t * 0.006, t * 0.004) * _ScrollSpeed;
                float2 buv2 = IN.positionWS.xz / (_BlotchScale * 0.37) + float2(-t * 0.009, t * 0.005) * _ScrollSpeed;
                float blotch = SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv1).r
                             * SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv2).r;
                // blotch is ~0..1 centred near 0.25 (product of two fields);
                // remap to a gentle brightness swing around 1.0.
                float shade = lerp(1.0, 0.76 + blotch * 1.15, _BlotchAmount);
                col *= shade;

                // --- Foam streaks: two scrolling layers, multiplied ---
                // Whitecaps appear where both layers are bright at once —
                // that intersection is irregular and constantly changing.
                float2 fuv1 = IN.positionWS.xz / _FoamTileSize + float2(t * 0.016, t * 0.006) * _ScrollSpeed;
                float2 fuv2 = IN.positionWS.xz / (_FoamTileSize * 0.61) + float2(-t * 0.011, -t * 0.017) * _ScrollSpeed;
                float f1 = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, fuv1).r;
                float f2 = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, fuv2).r;
                float streakField = f1 * f2 * 5.0;
                half streakCut = lerp(1.15, 0.35, _FoamAmount); // lower cut = more foam
                half streaks = smoothstep(streakCut, streakCut + 0.3, streakField);
                // Streaks live in the near/mid field; far water stays clean
                // so the fog melt at the horizon is uninterrupted.
                streaks *= 1.0 - smoothstep(45.0, 85.0, IN.viewDepth);
                half foam = streaks;

                // --- Shore foam (scene depth, as v2) ---
                float2 screenUV = IN.positionCS.xy / _ScaledScreenParams.xy;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float gap = sceneDepth - IN.viewDepth;
                half shore = 1.0 - smoothstep(0.0, _ShoreFoamWidth, gap);
                float breakup = sin(IN.positionWS.x * 1.9 + t * 1.4) * sin(IN.positionWS.z * 2.3 - t * 1.1);
                breakup = breakup * 0.5 + 0.5;
                shore *= smoothstep(0.15, 0.75, breakup + shore * 0.35);
                foam = max(foam, shore * _ShoreFoamStrength);

                col = lerp(col, _FoamColor.rgb, saturate(foam));

                // --- Soft sun glint from the swell normals ---
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - IN.positionWS);
                Light mainLight = GetMainLight();
                float3 H = normalize(mainLight.direction + V);
                half spec = pow(saturate(dot(N, H)), 60.0);
                col += mainLight.color * spec * _SpecularStrength * (1.0 - foam * 0.7);

                // --- Real scene fog: the horizon melt ---
                col = MixFog(col, IN.fogFactor);

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
