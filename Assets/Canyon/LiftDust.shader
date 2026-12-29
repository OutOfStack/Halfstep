Shader "Halfstep/Lift Dust"
{
    Properties { _Density ("Sunlight scattering", Range(0, .1)) = .025 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" "RenderType" = "Transparent" }
        Pass
        {
            Blend One One
            ZWrite Off
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Density;
            CBUFFER_END

            struct Beam
            {
                float4 position : SV_POSITION;
                float3 ray : TEXCOORD0;
            };

            Beam Vert(float3 position : POSITION)
            {
                Beam o;
                o.position = TransformObjectToHClip(position);
                o.ray = TransformObjectToWorld(position) - GetCameraPositionWS();
                return o;
            }

            half4 Frag(Beam i) : SV_Target
            {
                // Integrate only the dusty stretch between the rails, stopping at the first opaque surface.
                float2 uv = GetNormalizedScreenSpaceUV(i.position);
                float depth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float3 ray = normalize(i.ray);
                float3 camera = GetCameraPositionWS();
                float start = length(i.ray);
                float end = min((10 - camera.z) / max(ray.z, .01), depth / max(dot(ray, -UNITY_MATRIX_V[2].xyz), .01));
                float stepSize = max(end - start, 0) / 10;
                float jitter = InterleavedGradientNoise(i.position.xy, 0);
                float3 p = camera + ray * (start + jitter * stepSize);
                half light = 0;
                [unroll] for (int j = 0; j < 10; j++)
                {
                    // Keep the central sightline clear and catch light low over the steelwork.
                    half density = smoothstep(.8, 2.45, abs(p.x)) * saturate(1.25 - p.y * .28);
                    light += density * MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                    p += ray * stepSize;
                }
                Light sun = GetMainLight();
                half scatter = pow(saturate(dot(ray, sun.direction)), 4);
                return half4(sun.color * _Density * (.12 + scatter) * light * stepSize, 0);
            }
            ENDHLSL
        }
    }
}
