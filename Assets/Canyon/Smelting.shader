Shader "Halfstep/Smelting"
{
    Properties { _Flow ("Flow time", Float) = 0 }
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
                float _Flow;
            CBUFFER_END

            struct Metal
            {
                float4 position : SV_POSITION;
                float2 surface : TEXCOORD0;
                half facing : TEXCOORD1;
            };

            Metal Vert(float3 position : POSITION, float3 normal : NORMAL, float2 uv : TEXCOORD0)
            {
                Metal o;
                o.position = TransformObjectToHClip(position);
                o.surface = uv;
                o.facing = saturate(dot(TransformObjectToWorldNormal(normal),
                    GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(position))));
                return o;
            }

            half4 Frag(Metal i) : SV_Target
            {
                // Only the stream and catch pot have UVs above the tiled furnace atlas.
                float2 p = i.surface;
                if (p.y < 10)
                    return half4(1.7, .23, .024, 1) * (1 + .07 * sin(7 * p.x + 2 * _Flow));
                float y = p.y + _Flow * 1.7;
                half streak = sin(57 * p.x + sin(9 * y)) * sin(11 * y + 32 * p.x);
                half heat = saturate(.1 + .8 * i.facing + .28 * streak);
                return half4(2 + 5 * heat, .15 + 1.7 * heat * heat, .02 + .32 * heat, 1);
            }
            ENDHLSL
        }
    }
}
