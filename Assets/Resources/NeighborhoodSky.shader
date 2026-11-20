Shader "Sightline/NeighborhoodSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct VertexData { float4 pos : POSITION; };
            struct SkyData { float4 pos : SV_POSITION; float3 direction : TEXCOORD0; };

            SkyData vert(VertexData input)
            {
                SkyData output;
                output.pos = UnityObjectToClipPos(input.pos);
                output.direction = input.pos.xyz;
                return output;
            }

            float hash2(float2 p) { return frac(sin(dot(p,float2(127.1,311.7))) * 43758.5453); }

            float noise2(float2 p)
            {
                float2 corner = floor(p);
                float2 local = frac(p);
                local = local * local * (3 - 2*local);
                return lerp(lerp(hash2(corner),hash2(corner+float2(1,0)),local.x),
                    lerp(hash2(corner+float2(0,1)),hash2(corner+1),local.x),local.y);
            }

            fixed4 frag(SkyData input) : SV_Target
            {
                float3 ray = normalize(input.direction);
                float horizon = saturate(ray.y);
                float3 sky = lerp(float3(.75,.77,.76),float3(.35,.53,.66),pow(horizon,.56));
                float2 cloudsUV = ray.xz / max(.25,ray.y+.28) * 2.8;
                float clouds = noise2(cloudsUV) * .59 + noise2(cloudsUV*2.12) * .28 +
                    noise2(cloudsUV*4.91)*.13;
                float wisps = smoothstep(.46,.77,clouds) * smoothstep(.01,.26,horizon);
                sky = lerp(sky,float3(.83,.84,.82),wisps*.56);
                float sunlight = pow(saturate(dot(ray, normalize(float3(-.55,.28,.83)))), 17);
                sky = lerp(sky,float3(.89,.80,.67),sunlight*.31);
                return fixed4(sky,1);
            }
            ENDCG
        }
    }
}
