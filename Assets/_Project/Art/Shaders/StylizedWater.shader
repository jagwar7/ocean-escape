// OceanEscape/Water - v14 (2026-11-23, jagwar's new beach reference +
// his Unity shot). A CONSOLIDATED fresh shader: everything the
// reference shows, in one file, every control in the Inspector.
// Jagwar's brief: his current water is a gradient IMAGE on a square
// plane (near = deep blue, far = light blue). He wants a SHADER with
// the same effect, PLUS foam around interacting objects, PLUS
// underwater parts visible through the shallows, PLUS full control.
// Measured from the beach reference (1420x420, sand/rock excluded):
//   * Shore ramp (median by distance to sand): waterline #A2E6FB ->
//     #96DAFB -> #8ACEFA -> #77A9F8 -> deep #6C9FF8.
//   * Foam band is SOLID white #FFFFFF, ~35 px wide at the sand,
//     65% white coverage 8-18 px off the shore (this reference is
//     denser foam than the top-down one - Strength default 1.0).
//   * Scattered white flecks in open water (the crest/web layers).
//   * Submerged boat/cube/capsule clearly visible through the pale
//     shallows - alpha follows the ramp (Shallow Alpha 0.35).
// Inspector sections (each [Header] in the Properties block):
//   1 Distance Gradient - near colour -> far colour by camera
//     distance. This replaces his gradient IMAGE.
//   2 Shore Ramp - colour by distance from shore/objects (scene
//     depth gap). Needs Depth Texture ON in the URP Asset.
//   3 Blotch + Web - large soft colour patches; the web texture is
//     his WaterWeb.png (white lines on black).
//   4 Crests - his own WaterWave_Texture_fewer.png. NEVER assign
//     FoamCrests.png (RETIRED 2026-11-11, jagwar's call).
//   5 Shore Foam - white band around anything crossing the surface
//     (islands, rocks, boats), broken up by the FoamLace texture.
//   6 Shallow Water - transparency that reveals submerged parts.
//   7 Sun Glint. Fog comes from the scene, not this shader.
// v14 keeps v13's proven core (procedural blotch safety net, lace
// foam, ramp math) and adds: the full distance gradient (v13 only
// had a weak far lightening), the Web layer, and the renamed,
// sectioned Inspector. Property names changed from v13 - use a
// FRESH material, never the old Water_Mat.
// OceanJumper/StylizedWater - v13
// v13 (2026-11-11, jagwar's open-sea screenshot verdict: "completely
// flat, no shore texture, extremely disappointed"). Frank sampled
// his screenshot: water median #4782A2 vs the reference channel's
// #218CB1 - his red channel is +37 too high: the colour is being
// WASHED toward grey, and the detail layers are not visible at all.
// Three structural fixes (not slider tweaks):
//   1. FAR WASH CUT: the far lightening was 0.55 strength over
//      60-120 m - across a big sea plane it greyed the whole mid
//      field. Now 0.32 over 85-150 m: only the true horizon melts.
//   2. BLOTCH CAN NEVER BE FLAT: a 2-octave procedural value-noise
//      (world-space, no texture needed) is blended into the blotch
//      field, so an empty Blotch slot (Unity's flat "gray" default)
//      can no longer silently flatten the sea. With the texture
//      assigned it only adds fine variation on top.
//   3. CRESTS VISIBLY STRONGER: Foam Amount default 0.22 -> 0.40
//      and the line-cut range widened, so strokes actually show.
// Diagnosis note: a smooth white blob under his boat + zero visible
// crests is the signature of the three texture slots (Blotch /
// Crest / Lace) being EMPTY on his material - every layer that
// gives the reference its texture lives in those slots. v13 makes
// blotch survive an empty slot; crests and lace still need theirs.
// OceanJumper/StylizedWater - v12
// v12 (2026-11-10, jagwar's shore-foam crop): the shore foam now
// uses a real LACE TEXTURE (FoamLace.png, seamless) instead of the
// blotch field as its breakup gate. Jagwar pointed at the foam in
// his crop: a broken white edge hugging the sand, with FINGERS
// reaching into the water and small detached specks beyond. v12:
//   lace = FoamLace sampled in world space (static - shore foam
//          does not drift), tile = _FoamLaceScale (default 5 m).
//   reach = ShoreFoamWidth * (0.70 + 0.90 * lace) - where the lace
//          is strong the band reaches up to 1.6x further out:
//          those are the fingers.
//   gate  = solid at the waterline (gap 0), opening to the lace
//          pattern as the gap grows - patches and specks.
//   Foam Edge Hardness default back UP to 0.7: in this reference
//   the foam CORES are solid white; the brokenness lives in the
//   texture's edges, not in a long soft fade.
// If FoamLace is unassigned the material falls back to a plain
// band (the default texture is white = lace 1 everywhere).
// OceanJumper/StylizedWater - v11
// v11 (2026-11-10, jagwar's new TOP-DOWN benchmark, Gemini image):
// measured pixel-by-pixel from that image (UI / sand / boat excluded,
// 2.05M water pixels). Findings that drive this version:
//   * The dominant structure is a SHORE-DISTANCE RAMP, not a camera
//     distance gradient. Median water colour by distance to sand:
//       waterline #C9EFFA -> ~30px #7ECBD8 -> ~130px #56B0C1
//       -> ~200px #3CA2B9 -> 260px+ #228BAC (deep)
//     v11 replaces v8's subtle shallow TINT with a full 4-stop ramp
//     driven by the same scene-depth gap the shore foam already
//     computes: gap 0 = waterline colour, gap = _RampDepth = deep.
//     HOW FAST the ramp runs in metres depends on how steeply YOUR
//     island sand slopes under the water - _RampDepth is the dial.
//   * Blotches are BIG and strong: deep-water pixels split darkest
//     20% #1681A1 / lightest 20% #4AABC8 around median #2892B3.
//     Blotch remap widened (single-field average, 0.60..1.34 swing).
//   * Crest strokes are SPARSE and pale: ~0.1-0.5% of open water,
//     colour #C5EFFC (now its own _CrestColor), band widened.
//   * Shore foam in this image is a BROKEN LACE, not v9's solid
//     band: white patches peak ~15% coverage 6-20px off the sand,
//     colour #E2FFFF. v11 breaks the band up with the blotch
//     texture and defaults Hardness to 0.35 (soft). The slider
//     still reaches v9's hard band at 0.9-1.0.
//   * Shallow alpha now follows the ramp (sand shows through the
//     pale shallows, solid in the deep), default _ShallowAlpha 0.35.
// Removed: _ShallowTint / _ShallowTintAmount / _ShallowDepth (the
// ramp supersedes them). All other property names unchanged.
// OceanJumper/StylizedWater - v10
// v10 (2026-11-10, jagwar): FOAM EDGE HARDNESS SLIDER. v9's hard
// edge worked, but jagwar wants to DIAL it: new property
// _FoamHardness (0..1, default 0.9). It controls what fraction of
// the shore-foam band is used as the soft edge gradient:
//   Hardness 0   -> gradient spans the WHOLE band (fully smooth,
//                   the old pre-v9 fade)
//   Hardness 0.5 -> gradient spans the outer ~half of the band
//   Hardness 0.9 -> gradient spans the outer ~12% (v9's look)
//   Hardness 1   -> gradient spans only 2% (sharpest possible;
//                   a true 0% step would alias/shimmer, so 2% is
//                   the floor - it reads as a hard cut on screen)
// It affects ONLY the shore/object foam edge. Band thickness is
// still Shore Foam Width, whiteness still Shore Foam Strength.
// v9 (2026-11-10, jagwar, cube test screenshot): SHORE FOAM IS NOW
// HARD. The old shore foam (inherited from v2) had two softeners -
// a wide smoothstep gradient across the whole band, and an animated
// sine "breakup" that textured and moved the foam. The benchmark's
// shore foam is a solid white band with a crisp edge and no texture
// or animation, so both softeners are REMOVED:
//   shore = solid 1.0 across the whole band, with only a thin
//   anti-alias sliver (outer 8% of the band) at the very edge so the
//   line does not shimmer. No time term - the foam does not move.
// Band thickness is still Shore Foam Width; whiteness is still
// Shore Foam Strength (set it to 1 for the benchmark's solid white).
// v8 (2026-11-10, jagwar's catch from the benchmark crop): SHALLOW
// VISIBILITY. At an island edge the benchmark shows the rock/sand
// continuing FAINTLY under the water - not a reflection (a reflection
// would mirror what is above the surface); it is the submerged part
// of the object seen THROUGH the water, because the water is shallow
// there. v8 adds exactly that, reusing the scene-depth gap the shore
// foam already computes:
//   gap small (something solid just under the surface)
//     -> water lightens toward Shallow Tint and turns partly
//        transparent (alpha = Shallow Alpha), so the submerged
//        object shows through, tinted blue.
//   gap large (open sea, nothing behind the surface but sky/far)
//     -> alpha stays 1.0, water fully solid. Open water NEVER
//        turns transparent; there is no seabed in this game.
// Needs the same Depth Texture ON as shore foam. New properties:
// _ShallowTint / _ShallowTintAmount / _ShallowDepth / _ShallowAlpha.
// All older property names unchanged; existing materials keep their
// saved values and the new properties arrive at their defaults.
// v7 (2026-11-09, Step A of the Water R&D plan): VALUES ONLY, plus one
// gradient-distance fix. Colours are the palette MEASURED from the
// COMBAT + RELOADING benchmark snapshots (goal files
// Water_RD_Benchmark.md):
//   Near  #1A84A9 (foreground)   Far  #5EBCD8 (horizon)
//   Foam  #F4FBFF
// Changes vs v6:
//   1. Default colours set to the measured palette (defaults below are
//      LINEAR values, converted from the sRGB hex above - the hex you
//      type in the Inspector is the authority; a material you already
//      have keeps its saved values, so TYPE the new hexes in by hand).
//   2. Distance gradient now runs 8 m -> 85 m (was 3 -> 45). Measured
//      finding: foreground-to-mid is almost flat in the benchmark; the
//      lightening happens only in the last stretch to the horizon.
//      The old 45 m end made the whole mid field wash pale.
//   3. Swell Height default is now 0 (v6's header said 0 but its
//      default was 0.35) and Specular default 0.08 (benchmark is
//      matte; 0.25 gave a glint the benchmark does not have).
//   4. Foam Amount default 0.40 (benchmark crests are sparser).
// All property NAMES are unchanged from v4-v6, so your existing
// Water_Mat keeps working; _FoamTex takes jagwar's own
// WaterWave_Texture_fewer.png (his pick, 2026-11-03). FoamCrests.png is
// RETIRED - do not assign it to any slot.
// v6 (2026-11-03, jagwar's final call on the water look): the water
// surface is STATIC - Swell Height is meant to sit at 0. What the eye
// reads as "waves" is a texture of painted white CREST STROKES
// (WaterWave_Texture_fewer.png: sparse white strokes on black, his own
// pick) that slowly DRIFTS across the flat surface - the drift
// is the transition that makes the water feel alive and moving.
//   - Colour: distance gradient - deep blue near the camera, bright
//     turquoise further out, then REAL scene fog melts the horizon.
//   - Shore foam: scene-depth based (kept from v2) - foam hugs anything
//     crossing the surface. Needs the URP Asset "Depth Texture" ON.
//   - Vertex swell: still present but intended at 0 (static surface).
//     BoatBob no longer syncs to the water; it is the boat's own
//     small idle motion now.
Shader "OceanEscape/Water"
{
    Properties
    {
        [Header("Distance Gradient")]
        _NearColor    ("Near Color (deep, by camera)", Color) = (0.027, 0.160, 0.690, 1)
        _FarColor     ("Far Color (light, by camera)", Color) = (0.274, 0.532, 0.967, 1)
        _GradientStart ("Gradient Start (m)", Range(0, 60))   = 8
        _GradientEnd   ("Gradient End (m)", Range(10, 200))   = 90
        _GradientStrength ("Gradient Strength", Range(0, 1))  = 1

        [Header("Shore Ramp")]
        _ShoreColor       ("Ramp: Waterline Color", Color)  = (0.365, 0.793, 0.967, 1)
        _ShallowColor     ("Ramp: Shallow Color", Color)    = (0.307, 0.704, 0.967, 1)
        _MidShallowColor  ("Ramp: Mid-Shallow Color", Color) = (0.254, 0.622, 0.957, 1)
        _MidColor         ("Ramp: Mid Color", Color)        = (0.185, 0.402, 0.941, 1)
        _DeepShallowColor ("Ramp: Deep-Shallow Color", Color) = (0.154, 0.350, 0.941, 1)
        _RampDeepColor    ("Ramp: Deep Color", Color)       = (0.154, 0.350, 0.941, 1)
        _RampDepth    ("Ramp Depth (m)", Range(2, 40)) = 14

        [Header("Blotch and Web")]
        _FoamColor    ("Foam Color", Color)            = (1.0, 1.0, 1.0, 1)
        _CrestColor   ("Crest Color", Color)           = (0.80, 0.93, 1.0, 1)

        _BlotchTex    ("Blotch Texture", 2D)          = "gray" {}
        _BlotchScale  ("Blotch Tile Size (m)", Float) = 60
        _BlotchAmount ("Blotch Amount", Range(0, 1))  = 0.8

        _FoamTex      ("Wave Crest Texture", 2D)      = "black" {}
        _FoamLaceTex  ("Shore Foam Lace Texture", 2D) = "white" {}
        _FoamLaceScale ("Foam Lace Tile Size (m)", Float) = 5
        _WebTex      ("Water Web Texture", 2D)          = "black" {}
        _WebScale    ("Web Tile Size (m)", Float)       = 24
        _WebAmount   ("Web Amount", Range(0, 1))        = 0.5
        _FoamTileSize ("Foam Tile Size (m)", Float)   = 30
        _FoamAmount   ("Foam Amount", Range(0, 1))    = 0.40
        _ScrollSpeed  ("Scroll Speed", Range(0, 1))   = 0.35

        _WaveHeight   ("Swell Height", Range(0, 1))   = 0
        _WaveLength   ("Swell Length", Range(6, 30))  = 18
        _WaveSpeed    ("Swell Speed", Range(0, 4))    = 1.1

        _ShoreFoamWidth    ("Shore Foam Width", Range(0.05, 3)) = 0.8
        _ShoreFoamStrength ("Shore Foam Strength", Range(0, 1)) = 1.0
        _FoamHardness      ("Foam Edge Hardness", Range(0, 1))  = 0.7

        _ShallowAlpha      ("Shallow Alpha", Range(0, 1))       = 0.35

        _SpecularStrength ("Specular Strength", Range(0, 1)) = 0.05
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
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
            TEXTURE2D(_FoamLaceTex); SAMPLER(sampler_FoamLaceTex);
            TEXTURE2D(_WebTex); SAMPLER(sampler_WebTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _NearColor;
                half4 _FarColor;
                float _GradientStart;
                float _GradientEnd;
                half  _GradientStrength;
                half4 _ShoreColor;
                half4 _ShallowColor;
                half4 _MidShallowColor;
                half4 _MidColor;
                half4 _DeepShallowColor;
                half4 _RampDeepColor;
                float _RampDepth;
                half4 _FoamColor;
                half4 _CrestColor;
                float _BlotchScale;
                half  _BlotchAmount;
                float _FoamTileSize;
                float _FoamLaceScale;
                float _WebScale;
                half  _WebAmount;
                half  _FoamAmount;
                half  _ScrollSpeed;
                half  _WaveHeight;
                half  _WaveLength;
                half  _WaveSpeed;
                half  _ShoreFoamWidth;
                half  _ShoreFoamStrength;
                half  _FoamHardness;
                half  _ShallowAlpha;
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

            // v13: tiny world-space value noise (2 octaves) - the
            // blotch safety net. Periodic-free but tile-free usage:
            // it only modulates, never draws a pattern of its own.
            float VHash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }
            float VNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(VHash(i), VHash(i + float2(1, 0)), u.x),
                            lerp(VHash(i + float2(0, 1)), VHash(i + float2(1, 1)), u.x), u.y);
            }
            float ProceduralBlotch(float2 worldXZ)
            {
                float n = VNoise(worldXZ / 55.0) * 0.65 + VNoise(worldXZ / 19.0) * 0.35;
                return n; // ~0..1, mean near 0.5
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);

                // Gentle two-wave swell (shape only - no colour comes from it).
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

                // --- Scene-depth gap (computed once, used by the ramp,
                // the shore foam and the alpha below) ---
                // gap = how much solid geometry sits BEHIND this water
                // pixel, in metres along the view ray. At a shoreline
                // the submerged sand is just under the surface (small
                // gap); the gap grows as the sand slopes away; open
                // sea gives a huge gap (sky/far plane behind it).
                float2 screenUV = IN.positionCS.xy / _ScaledScreenParams.xy;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float gap = sceneDepth - IN.viewDepth;

                // --- Base colour: SHORE RAMP (v11) ---
                // Measured from the top-down benchmark: the water's
                // colour is set by distance from the shore, running
                // pale cyan at the waterline to deep blue offshore.
                // rampT is 0 at the waterline and 1 at _RampDepth.
                // Stops fitted to the 2026-11-23 beach reference
                // (median per distance-to-shore band):
                //   t .08 #96DAFB, .25 #8ACEFA, .45 #77A9F8, .75 #6C9FF8
                half rampT = saturate(gap / _RampDepth);
                half3 col = lerp(_ShoreColor.rgb, _ShallowColor.rgb, smoothstep(0.0, 0.08, rampT));
                col = lerp(col, _MidShallowColor.rgb, smoothstep(0.08, 0.25, rampT));
                col = lerp(col, _MidColor.rgb, smoothstep(0.25, 0.45, rampT));
                col = lerp(col, _DeepShallowColor.rgb, smoothstep(0.45, 0.75, rampT));
                col = lerp(col, _RampDeepColor.rgb, smoothstep(0.75, 1.0, rampT));

                // --- Distance gradient (v14): replaces the gradient
                // IMAGE. Near the camera the deep field takes the
                // Near Color; far away it takes the Far Color.
                // Gated to the deep field (rampT near 1) so pale
                // shallows - even far ones - stay pale.
                half deepField = smoothstep(0.7, 1.0, rampT);
                col = lerp(col, _NearColor.rgb, (1.0 - smoothstep(2.0, _GradientStart, IN.viewDepth)) * deepField);
                half gradMix = smoothstep(_GradientStart, _GradientEnd, IN.viewDepth) * _GradientStrength;
                col = lerp(col, _FarColor.rgb, gradMix * deepField);

                // --- Blotch layer: slow large-scale colour drift ---
                // One texture, sampled twice at different scales/offsets and
                // multiplied, so its own tiling never shows as a pattern.
                float2 buv1 = IN.positionWS.xz / _BlotchScale + float2(t * 0.006, t * 0.004) * _ScrollSpeed;
                float2 buv2 = IN.positionWS.xz / (_BlotchScale * 0.37) + float2(-t * 0.009, t * 0.005) * _ScrollSpeed;
                float blotch = (SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv1).r
                              + SAMPLE_TEXTURE2D(_BlotchTex, sampler_BlotchTex, buv2).r) * 0.5;
                // v13 safety net: procedural variation blended in, so
                // a flat/unassigned blotch texture cannot flatten the
                // sea. +-0.17 around the texture value.
                blotch = saturate(blotch + (ProceduralBlotch(IN.positionWS.xz) - 0.5) * 0.35);
                // v11: single-field AVERAGE (mean ~0.58), remapped to a
                // wide brightness swing - the benchmark's deep field
                // splits #1681A1 (dark patches) to #4AABC8 (light).
                float shade = lerp(1.0, lerp(0.60, 1.34, blotch), _BlotchAmount);
                col *= shade;

                // --- Water web lines (v14): his WaterWeb.png -
                // white lines on black, drifting slowly like the
                // crests. Adds the webbed surface texture the
                // reference shows, strongest in the mid field.
                float2 wuv = IN.positionWS.xz / _WebScale
                           + float2(t * 0.003, t * 0.010) * _ScrollSpeed;
                half web = SAMPLE_TEXTURE2D(_WebTex, sampler_WebTex, wuv).r;
                float2 wuv2 = IN.positionWS.xz / (_WebScale * 2.3)
                            + float2(-t * 0.002, t * 0.005) * _ScrollSpeed;
                half web2 = SAMPLE_TEXTURE2D(_WebTex, sampler_WebTex, wuv2).r;
                web *= 0.6 + 0.6 * web2;
                web *= smoothstep(4.0, 10.0, IN.viewDepth);
                web *= 1.0 - smoothstep(60.0, 110.0, IN.viewDepth);
                half webWhite = saturate(web) * _WebAmount * 0.6;
                col = lerp(col, _CrestColor.rgb, webWhite);

                // --- Wave crest lines: painted strokes on a flat surface ---
                // The crest texture holds the wave strokes. One sample
                // drifts slowly AWAY from the boat, toward the horizon
                // (+Z offset over time = pattern travels to -Z): the
                // visible sea is BEHIND the boat, so water must stream
                // away from the viewer, like a wake side - drifting it
                // toward the camera reads as water flowing INTO the boat.
                // A second, larger sample of the same texture varies the
                // strength so the field never looks stamped or uniform.
                float2 cuv = IN.positionWS.xz / _FoamTileSize
                           + float2(t * 0.004, t * 0.014) * _ScrollSpeed;
                float crest = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, cuv).r;
                float2 cuv2 = IN.positionWS.xz / (_FoamTileSize * 2.7)
                            + float2(-t * 0.002, t * 0.006) * _ScrollSpeed;
                float vary = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, cuv2).r;
                crest *= 0.7 + 0.6 * vary;
                half lineCut = lerp(0.92, 0.30, _FoamAmount); // Foam Amount = how many crests show (v13: widened)
                half lines = smoothstep(lineCut, lineCut + 0.25, crest);
                // Band: crests live in the MID field - none under the
                // camera, none at the horizon (matches the references).
                lines *= smoothstep(4.0, 10.0, IN.viewDepth);
                lines *= 1.0 - smoothstep(60.0, 110.0, IN.viewDepth);
                // v11: crests have their OWN pale colour and are not
                // fully opaque - they sit ON the water, translucent.
                col = lerp(col, _CrestColor.rgb, lines * 0.85);
                half foam = 0.0;

                // --- Shore foam (v9: hard band; v10: hardness slider) ---
                // Solid white wherever the solid-behind gap is inside
                // the band. edgeFraction = how much of the band's outer
                // side is gradient instead of solid: Hardness 0 -> the
                // whole band fades (smooth), Hardness 1 -> only the
                // outer 2% fades (hard cut, anti-aliased).
                float lace = SAMPLE_TEXTURE2D(_FoamLaceTex, sampler_FoamLaceTex, IN.positionWS.xz / _FoamLaceScale).r;
                half reach = _ShoreFoamWidth * (0.70 + 0.90 * lace);
                half edgeFraction = lerp(1.0, 0.02, _FoamHardness);
                half shore = 1.0 - smoothstep(reach * (1.0 - edgeFraction), reach, gap);
                half gate = lerp(1.0, smoothstep(0.38, 0.70, lace), saturate(gap / _ShoreFoamWidth));
                shore *= gate;
                foam = max(foam, shore * _ShoreFoamStrength);

                col = lerp(col, _FoamColor.rgb, saturate(foam));

                // --- Soft sun glint from the swell normals ---
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - IN.positionWS);
                Light mainLight = GetMainLight();
                float3 H = normalize(mainLight.direction + V);
                half spec = pow(saturate(dot(N, H)), 60.0);
                col += mainLight.color * spec * _SpecularStrength * (1.0 - saturate(foam + lines + webWhite) * 0.7);

                // --- Real scene fog: the horizon melt ---
                col = MixFog(col, IN.fogFactor);

                // --- Alpha (v8): solid in open water, partly clear in
                // the shallows so the submerged rock/sand shows through.
                // Foam stays solid - a foam pixel is ON the surface,
                // not a window through it.
                half alpha = lerp(_ShallowAlpha, 1.0, rampT);
                alpha = lerp(alpha, 1.0, saturate(foam + lines + webWhite));

                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Unlit"
}
