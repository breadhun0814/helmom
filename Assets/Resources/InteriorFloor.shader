Shader "Sightline/InteriorFloor" {
 Properties {_MainTex("Albedo",2D)="white"{} _TileSize("Tile metres",Float)=.6 _Glossiness("Smoothness",Range(0,1))=.3 _Carpet("Carpet",Float)=0}
 SubShader {Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _MainTex;half _TileSize,_Glossiness,_Carpet;
 struct Input{float3 worldPos;};
 void surf(Input i,inout SurfaceOutputStandard o){float2 uv=i.worldPos.xz/_TileSize;float2 cell=floor(uv);float turn=fmod(abs(cell.x+cell.y),2);float2 local=frac(uv);float2 sampleUV=lerp(local,local.yx,turn*_Carpet);float edge=smoothstep(.496,.5,max(abs(local.x-.5),abs(local.y-.5)));float3 c=tex2D(_MainTex,sampleUV).rgb;float variation=sin(cell.x*21.7+cell.y*9.1)*.018;o.Albedo=c*(1+variation)*lerp(1,lerp(.72,.94,_Carpet),edge);o.Smoothness=_Glossiness*(1-edge*.7);o.Alpha=1;}
 ENDCG
 }Fallback "Standard"
}
