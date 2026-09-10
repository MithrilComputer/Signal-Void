Shader "Custom/ProceduralSky"
{
    Properties
    {
        _HorizonColor("Horizon Color", Color) = (0.6, 0.8, 1, 1)
        _SkyColor("Sky Color", Color) = (0.1, 0.3, 0.8, 1)

        _SunColor("Sun Color", Color) = (1, 0.9, 0.7, 1)
        _SunDirection("Sun Direction", Vector) = (0, 1, 0, 0)
        _SunSize("Sun Size", Range(0.001, 0.1)) = 0.02
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)

                float4 _HorizonColor;
                float4 _SkyColor;

                float4 _SunColor;
                float4 _SunDirection;

                float _SunSize;

            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionHCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.direction =
                    normalize(input.positionOS.xyz);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);

                // -1 = straight down
                //  0 = horizon
                //  1 = straight up
                float height = direction.y;

                // Sky gradient
                float skyBlend = saturate(height);

                float3 color = lerp(
                    _HorizonColor.rgb,
                    _SkyColor.rgb,
                    skyBlend
                );

                // Sun
                float sunDot = dot(
                    direction,
                    normalize(_SunDirection.xyz)
                );

                float sun = smoothstep(
                    1.0 - _SunSize,
                    1.0,
                    sunDot
                );

                color += _SunColor.rgb * sun;

                return half4(color, 1);
            }

            ENDHLSL
        }
    }
}