Shader "Halfstep/Deadeye"
{
    Properties { _Aperture ("Aperture", Range(0.1, 1)) = 0.46 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Aperture;
            CBUFFER_END

            struct Window
            {
                float4 position : SV_POSITION;
                float2 lens : TEXCOORD0;
                half3 reflection : TEXCOORD1;
            };

            Window Vert(float3 position : POSITION, float3 normal : NORMAL, float2 uv : TEXCOORD0)
            {
                Window o;
                float3 world = TransformObjectToWorld(position);
                o.position = TransformWorldToHClip(world);
                o.lens = 2 * uv - 1;
                o.reflection = reflect(-GetWorldSpaceNormalizeViewDir(world), TransformObjectToWorldNormal(normal));
                return o;
            }

            half4 Frag(Window i) : SV_Target
            {
                float r = length(i.lens);
                float pixel = max(fwidth(r), .005);
                // Nine overlapping leaves turn as the aperture opens.
                float angle = atan2(i.lens.y, i.lens.x + .00001);
                float leaf = frac(9 * (angle + .72 * r - _Aperture) / TWO_PI);
                float edge = r * cos((leaf - .5) * TWO_PI / 9) - _Aperture;
                float open = 1 - smoothstep(-pixel, pixel, edge);
                half3 brass = half3(.28, .105, .036) * (.1 + .6 * leaf * leaf);
                half3 light = half3(3.2, .67, .045) * (open + .33 * exp(-9 * abs(edge)));
                light += half3(2, 1.55, .8) * saturate(1 - r / max(.1, _Aperture));
                light += half3(1.7, .52, .07) * (1 - smoothstep(.025, .025 + pixel, abs(r - .84)));
                // The sky moves across the convex glass as Jack turns his head.
                half sky = smoothstep(.04, .23, i.reflection.y);
                return half4(brass + light + sky * half3(.095, .16, .24), 1);
            }
            ENDHLSL
        }
    }
}
