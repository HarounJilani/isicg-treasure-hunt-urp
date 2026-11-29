Shader "Custom/TestShader"
{
    Properties
    {
        [Header(1. Couleurs et Profondeur Beer Lambert)]
        [MainColor] _BaseColor("Shallow Color (Bord Turquoise)", Color) = (0.08, 0.68, 0.74, 1.0)
        _CrestColor("Deep Color (Fond Bleu Nuit)", Color) = (0.01, 0.10, 0.26, 1.0)
        _DepthMaxDistance("Depth Absorption Distance (m)", Range(0.1, 25.0)) = 6.0
        _RefractionStrength("Refraction Distortion (Fond)", Range(0.0, 0.15)) = 0.05

        [Header(2. Ondes de Gerstner 3D)]
        _Amplitude("Amplitude wave (A)", Range(0.0, 1.0)) = 0.22
        _Frequency("Frequency wave (k)", Range(0.05, 2.0)) = 0.45
        _Speed("Speed wave (w)", Float) = 1.5
        _Steepness("Steepness (Pincement Q)", Range(0.0, 1.0)) = 0.45
        _WaveDir("Wave Direction (X, Y)", Vector) = (0.8, 0.6, 0.0, 0.0)

        [Header(3. Relief et Reflets Ciel Soleil)]
        _NormalStrength("Wave Normal Detail (Relief)", Range(0.1, 2.0)) = 0.85
        _Smoothness("Sun Specular Sharpness", Range(16.0, 512.0)) = 180.0
        _SpecularStrength("Sun Specular Intensity", Range(0.0, 3.0)) = 1.1
        _FresnelPower("Fresnel Power", Range(1.0, 10.0)) = 4.0

        [Header(4. Ecume des Berges)]
        _FoamColor("Foam Color (Ecume)", Color) = (0.95, 0.98, 1.0, 1.0)
        _FoamDistance("Shore Foam Width (m)", Range(0.01, 2.0)) = 0.45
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
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 posWS       : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float4 screenPos   : TEXCOORD2;
                float  fogFactor   : TEXCOORD3;
            };

            CBUFFER_START(UnityPerMaterial)
                half4  _BaseColor;
                half4  _CrestColor;
                float  _DepthMaxDistance;
                float  _RefractionStrength;
                float  _Amplitude;
                float  _Frequency;
                float  _Speed;
                float  _Steepness;
                float4 _WaveDir;
                float  _NormalStrength;
                float  _Smoothness;
                float  _SpecularStrength;
                float  _FresnelPower;
                half4  _FoamColor;
                float  _FoamDistance;
            CBUFFER_END

            void AccumulateGerstnerWave(
                float2 dir, float freqMult, float ampMult, float speedMult, float numWaves,
                float2 startXZ, float time,
                inout float3 totalDisplacement, inout float3 analyticNormal)
            {
                float2 D = normalize(dir);
                float k = _Frequency * freqMult;
                float A = _Amplitude * ampMult;
                float w = _Speed * speedMult;

                float QA = (_Steepness * ampMult) / max(0.0001, k * numWaves);
                float phi = k * dot(D, startXZ) - (w * time);

                float s, c;
                sincos(phi, s, c);

                totalDisplacement.x += QA * D.x * c;
                totalDisplacement.y += A * s;
                totalDisplacement.z += QA * D.y * c;

                float kA = k * A;
                float kQA = k * QA;

                analyticNormal.x -= D.x * kA * c;
                analyticNormal.y -= kQA * s;
                analyticNormal.z -= D.y * kA * c;
            }

            // Calcul par pixel de la normale multi-directionnelle (indépendant de la densité de sommets)
            float3 ComputePerPixelWaveNormal(float2 xz, float time, float distFade)
            {
                float2 d1 = normalize(_WaveDir.xy);
                float2 d2 = normalize(float2(-d1.y * 0.8 + d1.x * 0.2, d1.x * 0.8 + d1.y * 0.2));
                float2 d3 = normalize(float2(d1.x * 0.5 - d1.y * 0.86, d1.x * 0.86 + d1.y * 0.5));
                float2 d4 = normalize(float2(-d1.x * 0.7 - d1.y * 0.7, d1.x * 0.7 - d1.y * 0.7));

                float k = _Frequency;
                float w = _Speed;

                // 4 octaves d'ondes croisées non alignées sur X/Z (évite les bandes horizontales)
                float phi1 = (k * 0.75) * dot(d1, xz) - (w * 0.90) * time;
                float phi2 = (k * 1.15) * dot(d2, xz) - (w * 1.15) * time;
                float phi3 = (k * 1.75) * dot(d3, xz) - (w * 1.40) * time;
                float phi4 = (k * 2.60) * dot(d4, xz) - (w * 1.75) * time;

                float2 grad = float2(0.0, 0.0);
                grad += d1 * cos(phi1) * 0.45;
                grad += d2 * cos(phi2) * 0.30;
                grad += d3 * cos(phi3) * (0.18 * distFade);
                grad += d4 * cos(phi4) * (0.10 * distFade);

                grad *= _NormalStrength;

                return normalize(float3(-grad.x, 1.0, -grad.y));
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                float3 startPosWS = TransformObjectToWorld(IN.positionOS.xyz);
                float2 startXZ = startPosWS.xz;

                // Portée étendue à 1200 mètres pour conserver la houle sur toute la scène
                float camDist = length(_WorldSpaceCameraPos - startPosWS);
                float detailWaveFade = saturate(1.0 - (camDist / 400.0));
                float mainWaveFade   = saturate(1.0 - (camDist / 1200.0));

                float3 displacement = float3(0.0, 0.0, 0.0);
                float3 normalWS     = float3(0.0, 1.0, 0.0);

                float2 d1 = normalize(_WaveDir.xy);
                float2 d2 = normalize(float2(-d1.y, d1.x));
                float2 d3 = normalize(d1 + d2 * 0.5);
                float2 d4 = normalize(d1 * 0.4 - d2);

                float t = _Time.y;
                float N_waves = 4.0;

                AccumulateGerstnerWave(d1, 0.60, 1.00 * mainWaveFade,   1.00, N_waves, startXZ, t, displacement, normalWS);
                AccumulateGerstnerWave(d2, 0.95, 0.55 * mainWaveFade,   1.15, N_waves, startXZ, t, displacement, normalWS);
                AccumulateGerstnerWave(d3, 1.40, 0.30 * detailWaveFade, 1.35, N_waves, startXZ, t, displacement, normalWS);
                AccumulateGerstnerWave(d4, 2.00, 0.15 * detailWaveFade, 1.60, N_waves, startXZ, t, displacement, normalWS);

                displacement /= 1.80;

                float3 finalPosWS = startPosWS + displacement;

                OUT.posWS       = finalPosWS;
                OUT.normalWS    = normalize(normalWS);
                OUT.positionHCS = TransformWorldToHClip(finalPosWS);
                OUT.screenPos   = ComputeScreenPos(OUT.positionHCS);
                OUT.fogFactor   = ComputeFogFactor(OUT.positionHCS.z);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 screenUV = IN.screenPos.xy / IN.screenPos.w;

                // Atténuation douce sur 350m (détails fins) et 900m (houle principale)
                float distToCam = length(_WorldSpaceCameraPos - IN.posWS);
                float fineDetailFade = saturate(1.0 - (distToCam / 350.0));
                float horizonFade    = saturate(1.0 - (distToCam / 900.0));

                // Combinaison de la normale géométrique et de la normale analytique par pixel
                float3 pixelWaveNormal = ComputePerPixelWaveNormal(IN.posWS.xz, _Time.y, fineDetailFade);
                float3 combinedNormal  = normalize(float3(
                    IN.normalWS.x + pixelWaveNormal.x,
                    IN.normalWS.y,
                    IN.normalWS.z + pixelWaveNormal.z
                ));
                float3 N = normalize(lerp(float3(0.0, 1.0, 0.0), combinedNormal, horizonFade * 0.85 + 0.15));
                float3 V = normalize(GetWorldSpaceViewDir(IN.posWS));

                // Profondeur d'eau
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                float surfaceEyeDepth = IN.screenPos.w;
                float waterDepth = max(0.0, sceneEyeDepth - surfaceEyeDepth);

                // Réfraction du fond
                float2 refractedUV = screenUV + N.xz * _RefractionStrength * saturate(waterDepth * 0.5);
                float refractedRawDepth = SampleSceneDepth(refractedUV);
                float refractedEyeDepth = LinearEyeDepth(refractedRawDepth, _ZBufferParams);
                if (refractedEyeDepth < surfaceEyeDepth)
                {
                    refractedUV = screenUV;
                }
                half3 sceneBackground = SampleSceneColor(refractedUV);

                // Absorption de Beer-Lambert + variation de couleur sur les crêtes
                float absorption = 1.0 - exp(-waterDepth / max(0.01, _DepthMaxDistance));
                float waveCrestMask = saturate((IN.posWS.y + _Amplitude * 0.5) / max(0.01, _Amplitude * 1.5));
                half3 waterTint = lerp(_BaseColor.rgb, _CrestColor.rgb, saturate(absorption));
                waterTint = lerp(waterTint, _BaseColor.rgb * 1.15, waveCrestMask * 0.25 * horizonFade);

                half3 underwaterColor = lerp(sceneBackground * _BaseColor.rgb, waterTint, saturate(absorption * 0.90));

                // Réflexion de Fresnel
                float NdotV = saturate(dot(N, V));
                float fresnel = 0.02 + 0.98 * pow(1.0 - NdotV, _FresnelPower);

                float3 reflectDir = reflect(-V, N);
                reflectDir.y = abs(reflectDir.y); 
                half4 encodedSky = SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0, samplerunity_SpecCube0, reflectDir, 0);
                half3 skyColor = DecodeHDREnvironment(encodedSky, unity_SpecCube0_HDR);

                // Spéculaire solaire
                Light mainLight = GetMainLight();
                float3 L = normalize(mainLight.direction);
                float3 H = normalize(L + V);
                float specFactor = pow(saturate(dot(N, H)), _Smoothness) * _SpecularStrength * (horizonFade * 0.8 + 0.2);
                half3 sunSpecular = mainLight.color * specFactor;

                half3 surfaceColor = lerp(underwaterColor, skyColor, saturate(fresnel * 0.70)) + sunSpecular;

                // Écume des berges
                float shoreMask = saturate(1.0 - (waterDepth / max(0.001, _FoamDistance)));
                float foamBands = sin(waterDepth * 20.0 - _Time.y * 3.5) * 0.5 + 0.5;
                float foamFactor = smoothstep(0.40, 0.75, shoreMask * foamBands + pow(shoreMask, 3.0));

                half3 finalRGB = lerp(surfaceColor, _FoamColor.rgb, foamFactor);
                finalRGB = MixFog(finalRGB, IN.fogFactor);

                return half4(finalRGB, 1.0);
            }
            ENDHLSL
        }
    }
}