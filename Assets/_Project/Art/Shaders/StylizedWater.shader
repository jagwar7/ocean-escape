// OceanJumper/StylizedWater — v8
// v7 (2026-11-16, target = COMBAT / RELOADING reference snapshots):
// structural rebuild of the COLOUR chain, not a value tweak of v6.
// What was wrong in the scene (verified from the project files):
//   - Fog was OFF, skybox was the Unity default, ambient was dark grey,
//     and the post profile (ACES / Bloom / Saturation 28) existed on disk
//     but was in NO scene Volume, so nothing lifted the picture.
//   - Water colours were close in hue but the distance gradient was only
//     2 stops (Deep -> Far) with no sky reflection, so the far field
//     never went pale cyan the way the reference does.
// What v7 changes (same property names as v6, so Water_Mat keeps its values):
//   - 3-stop distance gradient, sampled from the reference by code:
//     Deep #1784A5 (near, 0-8 m) -> Mid #2A94BC (8-30 m) -> Far #56B7D5 (30-90 m).
//   - Fresnel sky tint: at grazing angles (low camera looking forward,
//     the real play camera) water lerps toward pale sky #9EF6FC.
//   - Blotch drift kept, gentler (0.4). Crest strokes kept on jagwar's OWN
//     WaterWave_Texture 2.png (NOT FoamCrests.png — retired, never used).
//   - Swell stays 0 (static surface, v6 decision). Shore foam via scene
//     depth (needs Depth Texture ON — it is ON in all three RP assets).
//   - Mobile-cheap: 4 texture samples, no refraction, no real reflections.
//   - Fog: MixFog kept — it only works once Fog is ON in Lighting (done
//     separately in the scene: Linear fog, colour #9EF6FC, 45-110).
// v8 (2026-11-16, jagwar: water gets lighter as the boat sails, centre
// dark / edges pale — must not happen): the far field was washed out by
// THREE pale pushes at once — Far colour #56B7D5 (light blue), Fresnel
// 0.25 toward near-white sky #9EF6FC, and FULL scene fog to #9EF6FC.
// Fix: Far colour is a saturated cyan now (#1F9CBF, near Mid), Fresnel
// cut to 0.12 with a saturated blue tint, and the water takes only 30%
// of the scene fog. The water keeps one saturated cyan family from the
// boat to the horizon; the scene fog itself is untouched.
Shader "OceanJumper/StylizedWater"
{
    Properties
    {
        _DeepColor    ("Deep Color (near)", Color)    = (0.09, 0.52, 0.65, 1)
        _MidColor     ("Mid Color", Color)            = (0.16, 0.58, 0.74, 1)
        _FarColor     ("Far Color", Color)            = (0.34, 0.72, 0.84, 1)
        _SkyColor     ("Sky Reflection Color", Color) = (0.62, 0.96, 0.99, 1)
        _FoamColor    ("Foam Color", Color)           = (0.96, 0.99, 1.0, 1)

        _BlotchTex    ("Blotch Texture", 2D)          = "gray" {}
        _BlotchScale  ("Blotch Tile Size (m)", Float) = 46
        _BlotchAmount ("Blotch Amount", Range(0, 1))  = 0.4

        _FoamTex      ("Wave Crest Texture", 2D)      = "black" {}
        _FoamTileSize ("Foam Tile Size (m)", Float)   = 26
        _FoamAmount   ("Foam Amount", Range(0, 1))    = 0.65
        _ScrollSpeed  ("Scroll Speed", Range(0, 1))   = 0.6

        _WaveHeight   ("Swell Height", Range(0, 1))   = 0
        _WaveLength   ("Swell Length", Range(6, 30))  = 18
        _WaveSpeed    ("Swell Speed", Range(0, 4))    = 1.1

        _ShoreFoamWidth    ("Shore Foam Width", Range(0.05, 3)) = 1.6
        _ShoreFoamStrength ("Shore Foam Strength", Range(0, 1)) = 1.0

        _SpecularStrength ("Specular Strength", Range(0, 1)) = 0.3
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
                half4 _MidColor;
                half4 _FarColor;
                half4 _SkyColor;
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
                // _WaveHeight is 0 in the material, so the surface stays flat.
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

                // --- Base colour: 3-stop distance gradient ---
                // Near (under the boat) deep teal, mid bright cyan,
                // far a saturated cyan near Mid — the whole field stays
                // one cyan family instead of fading pale with distance.
                half3 col = lerp(_DeepColor.rgb, _MidColor.rgb, smoothstep(6.0, 22.0, IN.viewDepth));
                col = lerp(col, _FarColor.rgb, smoothstep(28.0, 85.0, IN.viewDepth));

                // --- Fresnel sky reflection ---
                // At grazing angles the water picks up a little sky tint.
                // v8: strength cut 0.25 -> 0.12 and the tint is a saturated
                // blue now (was near-white #9EF6FC), so grazing water stays
                // a rich cyan instead of washing out to pale.
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - IN.positionWS);
                half fres = pow(1.0 - saturate(dot(N, V)), 3.0);
                col = lerp(col, _SkyColor.rgb, fres * 0.12);

                // --- Blotch layer: slow large-scale colour drift ---
                float2 buv1 = IN.positionWS.xz / _BlotchScale + float2(t * 0.006, t * 0.004) * _ScrollSpeed;
                float2 buv2 = IN.positionWS.xz / (_BlotchScale * 0.37) + float2(-t * 0.009, t * 0.005) * _ScrollSpeed;
                float blotch = SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv1).r
                             * SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv2).r;
                float shade = lerp(1.0, 0.76 + blotch * 1.15, _BlotchAmount);
                col *= shade;

                // --- Wave crest lines: painted strokes on a flat surface ---
                float2 cuv = IN.positionWS.xz / _FoamTileSize
                           + float2(t * 0.004, t * 0.014) * _ScrollSpeed;
                float crest = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, cuv).r;
                float2 cuv2 = IN.positionWS.xz / (_FoamTileSize * 2.7)
                            + float2(-t * 0.002, t * 0.006) * _ScrollSpeed;
                float vary = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, cuv2).r;
                crest *= 0.7 + 0.6 * vary;
                half lineCut = lerp(0.9, 0.25, _FoamAmount);
                half lines = smoothstep(lineCut, lineCut + 0.25, crest);
                // Band: crests live in the MID field — none under the
                // camera, none at the horizon (matches the references).
                lines *= smoothstep(6.0, 18.0, IN.viewDepth);
                lines *= 1.0 - smoothstep(45.0, 85.0, IN.viewDepth);
                half foam = lines;

                // --- Shore foam (scene depth) ---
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
                Light mainLight = GetMainLight();
                float3 H = normalize(mainLight.direction + V);
                half spec = pow(saturate(dot(N, H)), 60.0);
                col += mainLight.color * spec * _SpecularStrength * (1.0 - foam * 0.7);

                // --- Real scene fog: a light atmospheric touch only ---
                // v8: the water used to take the FULL scene fog (pale
                // #9EF6FC, 60-140 m), which washed all far water to
                // near-white and made the whole frame lighter as the boat
                // sailed. The water now takes only 30% of the fog, so the
                // far field keeps its saturated cyan and only breathes a
                // little paler toward the horizon. The scene fog itself is
                // untouched, so islands and boats still fade into the sky.
                col = MixFog(col, IN.fogFactor * 0.3);

                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
