Shader "Sightline/SchoolTerrazzo" {
Properties{_Color("Tint",Color)=(.62,.63,.58,1)}
SubShader{Tags{"RenderType"="Opaque"} CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
fixed4 _Color;struct Input{float3 worldPos;};float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
void surf(Input i,inout SurfaceOutputStandard o){float2 p=i.worldPos.xz;float2 cell=floor(p*94);float stone=hash(cell);float chips=step(.79,stone)*smoothstep(.12,.31,length(frac(p*94)-.5));float tone=lerp(.80,1.17,hash(floor(p*9)));float edge=min(min(frac(p.x),1-frac(p.x)),min(frac(p.y),1-frac(p.y)));float seam=1-smoothstep(.001,.003,edge);o.Albedo=_Color.rgb*(.94+hash(cell)*.10)*(1-chips*.25)*(1-seam*.11);o.Metallic=0;o.Smoothness=.29+stone*.08;o.Occlusion=1;o.Alpha=1;}
ENDCG}Fallback "Standard"}
