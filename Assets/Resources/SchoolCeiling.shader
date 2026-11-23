Shader "Sightline/SchoolCeiling"{Properties{_Color("Tint",Color)=(.82,.83,.78,1)}SubShader{Tags{"RenderType"="Opaque"}CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
fixed4 _Color;struct Input{float3 worldPos;};void surf(Input i,inout SurfaceOutputStandard o){float2 q=frac(i.worldPos.xz/.6);float edge=min(min(q.x,1-q.x),min(q.y,1-q.y));float aa=max(fwidth(edge)*.8,.001);float seam=1-smoothstep(.004-aa,.012+aa,edge);float grain=frac(sin(dot(floor(i.worldPos.xz*800),float2(12.9898,78.233)))*43758.5453);o.Albedo=_Color.rgb*(1-seam*.22);o.Smoothness=.08;o.Metallic=0;o.Emission=o.Albedo*.08;o.Alpha=1;}
ENDCG}Fallback "Standard"}
