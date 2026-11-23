Shader "Sightline/SchoolTile"{Properties{_Color("Tint",Color)=(.65,.69,.65,1)}SubShader{Tags{"RenderType"="Opaque"}CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
fixed4 _Color;struct Input{float3 worldPos;float3 worldNormal;};void surf(Input i,inout SurfaceOutputStandard o){float3 n=abs(i.worldNormal);float2 p=n.y>n.x&&n.y>n.z?i.worldPos.xz:n.x>n.z?i.worldPos.zy:i.worldPos.xy;float2 q=frac(p/.3);float edge=min(min(q.x,1-q.x),min(q.y,1-q.y));float aa=max(fwidth(edge)*.8,.001);float seam=1-smoothstep(.003-aa,.009+aa,edge);float fleck=frac(sin(dot(floor(p*300),float2(12.9898,78.233)))*43758.5453);o.Albedo=_Color.rgb*(1-seam*.33);o.Smoothness=lerp(.43,.13,seam);o.Metallic=0;o.Occlusion=1-seam*.08;o.Alpha=1;}
ENDCG}Fallback "Standard"}
