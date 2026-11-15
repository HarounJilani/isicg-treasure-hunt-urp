Shader "Custom/SandBedShader"
{
    Properties
    {
        [Header(1. Couleur et Texture du Sable)]
        [MainColor] _BaseColor("Sand Color (Jaune Sable)", Color) = (0.92, 0.82, 0.60, 1.0)
        _DarkSandColor("Wet Sand Color (Ocre Ombre)", Color) = (0.70, 0.58, 0.40, 1.0)
        [MainTexture] _BaseMap("Sand Texture (Optionnel)", 2D) = "white" {}
        _WorldScale("Texture Tiling ( Taille en metres )", Range(0.05, 2.0)) = 0.25

        [Header(2. Caustiques Lumineuses Sous Marines)]
        _CausticsColor("Caustics Color", Color) = (0.65, 0.92, 1.0, 1.0)
        _CausticsIntensity("Caustics Intensity", Range(0.0, 1.0)) = 0.25
        _CausticsScale("Caustics Scale", Range(0.1, 3.0)) = 0.8
        _CausticsSpeed("Caustics Speed", Range(0.0, 3.0)) = 1.2
    }

    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "Queue" = "Geometry" 
            "RenderPipeline" = "UniversalPipeline" 
        }

        // PASSE 1 : Rendu couleur dans _CameraOpaqueTexture
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 posWS       : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4  _BaseColor;
                half4  _DarkSandColor;
                float4 _BaseMap_ST;
                float  _WorldScale;
                half4  _CausticsColor;
                float  _CausticsIntensity;
                float  _CausticsScale;
                float  _CausticsSpeed;
            CBUFFER_END

            float ComputeCaustics(float2 xz, float time)
            {
                float2 p1 = xz * _CausticsScale + float2(time * 0.4, time * 0.25);
                float2 p2 = xz * (_CausticsScale * 1.35) - float2(time * 0.3, -time * 0.45);

                float w1 = sin(p1.x * 2.5 + sin(p1.y * 2.0)) * cos(p1.y * 2.5 + cos(p1.x * 2.0));
                float w2 = sin(p2.x * 2.5 - cos(p2.y * 2.0)) * cos(p2.y * 2.5 - sin(p2.x * 2.0));

                return pow(saturate((w1 + w2) * 0.5 + 0.5), 4.0);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.posWS       = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS    = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionHCS = TransformWorldToHClip(OUT.posWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 worldUV = IN.posWS.xz * _WorldScale;
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, worldUV);

                float dunePattern = sin(IN.posWS.x * 1.2 + sin(IN.posWS.z * 0.8)) * 0.5 + 0.5;
                half3 sandAlbedo = lerp(_DarkSandColor.rgb, _BaseColor.rgb, dunePattern) * texColor.rgb;

                Light mainLight = GetMainLight();
                float3 N = normalize(IN.normalWS);
                float3 L = normalize(mainLight.direction);
                float NdotL = saturate(dot(N, L)) * 0.65 + 0.35;

                half3 litSand = sandAlbedo * mainLight.color * NdotL;
                float caustics = ComputeCaustics(IN.posWS.xz, _Time.y * _CausticsSpeed);
                half3 finalRGB = litSand + (_CausticsColor.rgb * caustics * _CausticsIntensity);

                return half4(finalRGB, 1.0);
            }
            ENDHLSL
        }

        // PASSE 2 : DepthOnly
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings   { float4 positionCS : SV_POSITION; };

            Varyings DepthOnlyVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }
            half4 DepthOnlyFragment(Varyings input) : SV_Target { return 0; }
            ENDHLSL
        }

        // PASSE 3 : DepthNormals (Indispensable dans Unity 6 URP avec Global Volume / SSAO)
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
            };

            Varyings DepthNormalsVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 DepthNormalsFragment(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}