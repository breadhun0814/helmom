Shader "Sightline/SchoolMaterial" {
 Properties { _MainTex("Albedo",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _Scale("Metre scale",Float)=1 _Glossiness("Smoothness",Range(0,1))=.25 }
 SubShader {Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _MainTex;fixed4 _Color;half _Scale,_Glossiness;
 struct Input {float3 worldPos;float3 worldNormal;};
 void surf(Input i,inout SurfaceOutputStandard o){
 float3 w=pow(abs(normalize(i.worldNormal)),6);w/=max(.001,w.x+w.y+w.z);float3 p=i.worldPos*_Scale;
 float3 c=tex2D(_MainTex,p.zy).rgb*w.x+tex2D(_MainTex,p.xz).rgb*w.y+tex2D(_MainTex,p.xy).rgb*w.z;
 float variation=sin(i.worldPos.x*2.17+i.worldPos.z*1.83)*sin(i.worldPos.z*3.11)*.016;
 float baseGrime=(1-smoothstep(.02,.65,fmod(max(0,i.worldPos.y),3.6)))*.055;
 o.Albedo=c*_Color.rgb*(1+variation-baseGrime);o.Metallic=0;o.Smoothness=saturate(_Glossiness+(c.r-c.g)*.25);o.Occlusion=1;o.Alpha=1;
 }
 ENDCG
 }Fallback "Standard"
}
