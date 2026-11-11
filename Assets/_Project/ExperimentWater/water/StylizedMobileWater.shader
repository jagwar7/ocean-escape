Shader "Custom/StylizedMobileWater"
{
    Properties
    {
        [Header(Water Colors)]
        _ShallowColor ("Shallow Turquoise", Color) = (0.416, 0.769, 0.859, 0.65)
        _MidColor ("Mid-Depth Blue", Color) = (0.173, 0.584, 0.788, 0.92)
        _DeepColor ("Deep Channel Blue", Color) = (0.094, 0.459, 0.714, 1.0)
        _HorizonColor ("Horizon / Fresnel Tint", Color) = (0.314, 0.706, 0.902, 1.0)

        [Header(Depth Settings)]
        _DepthMid ("Shallow to Mid Distance", Range(0.1, 10.0)) = 1.6
        _DepthDeep ("Mid to Deep Distance", Range(0.5, 25.0)) = 4.5
        _FresnelPower ("Horizon Blend Power", Range(0.5, 10.0)) = 3.0

        [Header(Shoreline Foam)]
        _FoamColor ("Foam Color", Color) = (0.95, 0.98, 1.0, 1.0)
        _FoamDistance ("Foam Shore Distance", Range(0.05, 5.0)) = 1.1
        _FoamCutoff ("Foam Noise Cutoff", Range(0.0, 1.0)) = 0.45
        _FoamSpeed ("Foam Wave Speed", Vector) = (0.4, 0.4, 0, 0)
        _FoamScale ("Foam Noise Scale", Float) = 12.0

        [Header(Surface Ripples)]
        _RippleColor ("Surface Highlight Color", Color) = (0.28, 0.68, 0.88, 0.35)
        _RippleScale ("Ripple Scale", Float) = 4.0
        _RippleSpeed ("Ripple Scroll Speed", Vector) = (0.1, -0.25, 0, 0)
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Transparent" 
            "Queue" = "Transparent" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos  : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 viewDirWS  : TEXCOORD2;
                float3 normalWS   : TEXCOORD3;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _MidColor;
                float4 _DeepColor;
                float4 _HorizonColor;
                float _DepthMid;
                float _DepthDeep;
                float _FresnelPower;
                float4 _FoamColor;
                float _FoamDistance;
                float _FoamCutoff;
                float4 _FoamSpeed;
                float _FoamScale;
                float4 _RippleColor;
                float _RippleScale;
                float4 _RippleSpeed;
            CBUFFER_END

            // Lightweight procedural gradient noise for mobile performance
            float2 hash22(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
                return -1.0 + 2.0 * frac(sin(p) * 43758.5453123);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(dot(hash22(i + float2(0.0, 0.0)), f - float2(0.0, 0.0)),
                                 dot(hash22(i + float2(1.0, 0.0)), f - float2(1.0, 0.0)), u.x),
                            lerp(dot(hash22(i + float2(0.0, 1.0)), f - float2(0.0, 1.0)),
                                 dot(hash22(i + float2(1.0, 1.0)), f - float2(1.0, 1.0)), u.x), u.y) * 0.5 + 0.5;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.screenPos  = ComputeScreenPos(OUT.positionCS);
                OUT.viewDirWS  = GetWorldSpaceViewDir(OUT.positionWS);
                OUT.normalWS   = normInputs.normalWS;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1. Calculate Scene Depth Difference
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                float surfaceEyeDepth = IN.screenPos.w;
                float depthDiff = max(0.0, sceneEyeDepth - surfaceEyeDepth);

                // 2. 3-Tier Depth Color Gradient (Shallow -> Mid -> Deep)
                float tMid = saturate(depthDiff / _DepthMid);
                float tDeep = saturate((depthDiff - _DepthMid) / max(0.01, _DepthDeep - _DepthMid));

                half4 waterColor = lerp(_ShallowColor, _MidColor, smoothstep(0.0, 1.0, tMid));
                waterColor = lerp(waterColor, _DeepColor, smoothstep(0.0, 1.0, tDeep));

                // 3. Subtle Broad Surface Ripples (Lighter Blue Swirls)
                float2 worldUV = IN.positionWS.xz;
                float2 rippleUV1 = worldUV * (_RippleScale * 0.1) + _Time.y * _RippleSpeed.xy;
                float2 rippleUV2 = worldUV * (_RippleScale * 0.14) - _Time.y * (_RippleSpeed.xy * 0.7);
                float rippleNoise = (noise(rippleUV1) + noise(rippleUV2)) * 0.5;
                float rippleMask = smoothstep(0.52, 0.65, rippleNoise) * tMid;
                waterColor.rgb = lerp(waterColor.rgb, _RippleColor.rgb, rippleMask * _RippleColor.a);

                // 4. Horizon / View-Angle Fresnel Tint
                float3 viewDir = SafeNormalize(IN.viewDirWS);
                float3 normal = SafeNormalize(IN.normalWS);
                float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), _FresnelPower);
                waterColor.rgb = lerp(waterColor.rgb, _HorizonColor.rgb, fresnel * 0.45);

                // 5. Dual-Band Animated Shoreline Foam
                float foamDepthMask = 1.0 - saturate(depthDiff / _FoamDistance);
                if (foamDepthMask > 0.0)
                {
                    float2 foamUV = worldUV * (_FoamScale * 0.1) + _Time.y * _FoamSpeed.xy;
                    float foamNoise = noise(foamUV);
                    
                    // Outer soft foam ring + Inner solid shoreline edge
                    float waveBand = sin(foamDepthMask * 12.0 - _Time.y * 3.0) * 0.5 + 0.5;
                    float combinedFoam = foamDepthMask * lerp(foamNoise, 1.0, foamDepthMask * 0.65) + (waveBand * 0.15 * foamDepthMask);
                    
                    float finalFoam = smoothstep(_FoamCutoff, _FoamCutoff + 0.08, combinedFoam);
                    waterColor.rgb = lerp(waterColor.rgb, _FoamColor.rgb, finalFoam * _FoamColor.a);
                    waterColor.a = saturate(waterColor.a + finalFoam);
                }

                // Softly fade alpha right at the 0-depth intersection line to avoid hard polygon jaggedness
                float edgeFade = saturate(depthDiff / 0.12);
                waterColor.a *= edgeFade;

                return waterColor;
            }
            ENDHLSL
        }
    }
}