Shader "Halfstep/Lift Dust"
{
    Properties
    {
        _Density ("Sunlight scattering", Range(0, .1)) = .025
        _Turbulence ("Wind field", 2D) = "gray" {}
        _Dust ("Canyon dust", Range(0, 1)) = .52
        _Wind ("Wind speed", Range(0, 4)) = 1.65
        [HideInInspector] _GustSpacing ("Gust spacing", Float) = 25
        [HideInInspector] _Weather ("Drift, daylight, shafts, front", Vector) = (0,1,1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" "RenderType" = "Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZTest Always
            ZWrite Off
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_Turbulence);
            SAMPLER(sampler_Turbulence);
            CBUFFER_START(UnityPerMaterial)
                float _Density, _Dust, _Wind, _GustSpacing;
                float4 _Weather;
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

            half3 Eddies(float2 uv)
            {
                return SAMPLE_TEXTURE2D_LOD(_Turbulence, sampler_Turbulence, uv, 0).rgb;
            }

            half4 Frag(Beam i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.position);
                float depth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float3 ray = normalize(i.ray);
                float3 camera = GetCameraPositionWS();
                float distanceWS = depth / max(dot(ray, -UNITY_MATRIX_V[2].xyz), .01);
                float start = max(.3, (2.1 - camera.z) / max(ray.z, .01));
                if (distanceWS <= start || ray.z <= 0) return 0;
                float drift = _Weather.x;
                half day = _Weather.y;
                Light sun = GetMainLight();
                half scatter = pow(saturate(dot(ray, sun.direction)), 4);
                half4 air = 0;

                // Cirrus above the rim. Only the distant panorama receives the cloud layer.
                if (day > 0 && distanceWS > 90)
                {
                    float2 sky = ray.xy / ray.z;
                    half3 wisps = Eddies(sky * float2(.56, 1.75) - float2(drift * .0017, 0));
                    half cloud = smoothstep(.44, .82, wisps.r * .8 + wisps.g * .2);
                    half cover = day * .34 * cloud * smoothstep(-.03, .07, sky.y);
                    air = half4(half3(1.04, .82, .67) * cover, cover);
                }

                // Advect successive banks at different depths. The densest curls pass behind the fighters.
                float surfaceZ = camera.z + distanceWS * ray.z;
                if (day > 0 && surfaceZ > 7.2)
                {
                    [unroll] for (int k = 0; k < 5; k++)
                    {
                        float z = 24 - 4.2 * k;
                        if (surfaceZ <= z) continue;
                        float3 p = camera + ray * ((z - camera.z) / ray.z);
                        float2 flow = float2(p.x - drift * (.8 + .08 * k), p.y + .08 * p.x) + z * float2(.46, .21);
                        half3 curl = Eddies(flow * float2(.041, .081));
                        float edge = p.x - _Weather.w + 3.1 * (curl.b - .5) + .25 * (z - 14);
                        edge -= _GustSpacing * floor(edge / _GustSpacing + .5);
                        half bank = exp2(-.076 * edge * edge);
                        half height = saturate((.95 + 2.4 * bank + 3 * (curl.g - .5) - p.y) * .78);
                        if (height == 0) continue;
                        half detail = Eddies(flow * float2(.088, .27) + .075 * curl.rg + float2(0, drift * .012)).b;
                        half density = smoothstep(.32, .76, .58 * curl.r + .42 * detail) * height;
                        half fade = saturate((surfaceZ - z) * .48);
                        half opacity = day * _Dust * fade * density * (.115 + .62 * bank);
                        half3 tint = lerp(half3(.46, .23, .14), half3(1.34, .82, .43),
                            saturate(.95 * curl.g + .3 * detail - .24 * height + scatter));
                        air = lerp(air, half4(tint, 1), opacity);
                    }
                }

                // Project broken sunlight along the sun direction through the near dust.
                float2 across = normalize(float2(sun.direction.y, -sun.direction.x) + .0001);
                float end = min((10 - camera.z) / ray.z, distanceWS);
                int steps = _Weather.z > 0 ? 10 : 4;
                float stepSize = max(end - start, 0) / steps;
                float3 p = camera + ray * (start + InterleavedGradientNoise(i.position.xy, 0) * stepSize);
                half light = 0;
                [loop] for (int j = 0; j < steps; j++)
                {
                    half veil = smoothstep(.8, 2.45, abs(p.x)) * saturate(1.25 - p.y * .28);
                    half density = veil;
                    if (day > 0)
                    {
                        half3 w = Eddies(float2(p.x - drift + p.z * .31, p.z + p.y * 3) * .098);
                        half pool = (1 - smoothstep(.03, .65, p.y)) * smoothstep(.4, .84, w.b);
                        float band = dot(p.xy, across) - .095 * drift;
                        half sunbreak = smoothstep(.34, .68, Eddies(float2(band * .23, .42)).r);
                        half dust = 2.2 * pool + veil * (.32 + 1.45 * w.r);
                        density = lerp(veil, dust * (.55 + sunbreak), day);
                    }
                    half lit = .42;
                    if (_Weather.z > 0) lit = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                    light += density * lit;
                    p += ray * stepSize;
                }
                air.rgb += sun.color * _Density * (.12 + scatter) * light * stepSize;
                return air;
            }
            ENDHLSL
        }
    }
}
