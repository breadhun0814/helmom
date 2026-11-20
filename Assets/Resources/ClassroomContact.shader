Shader "Sightline/ClassroomContact" {
 Properties { _MainTex("Floor",2D)="white"{} _Color("Tint",Color)=(.63,.65,.63,1) _Scale("Scale",Float)=1 _Glossiness("Smoothness",Range(0,1))=.33 }
 SubShader {Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _MainTex;fixed4 _Color;half _Scale,_Glossiness;
 struct Input {float3 worldPos;};
 void surf(Input i,inout SurfaceOutputStandard o){
 float2 p=i.worldPos.xz;float ao=1;
 for(int r=0;r<3;r++)for(int c=0;c<4;c++){
  float2 center=float2(1196.8+c*1.65,-1+r*1.8);float2 delta=(p-center)/float2(.52,.51);ao*=1-.22*exp(-dot(delta,delta)*1.7);
  for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2){float2 d=(p-center-float2(a*.31,b*.215))/.075;ao*=1-.42*exp(-dot(d,d)*1.5);}
  float2 seat=(p-center+float2(0,.52))/float2(.38,.4);ao*=1-.19*exp(-dot(seat,seat)*2);
 }
 float2 seam=abs(frac(p/.6)-.5);float edge=smoothstep(.496,.5,max(seam.x,seam.y));
 float3 color=tex2D(_MainTex,p*_Scale).rgb*_Color.rgb;
 o.Albedo=color*lerp(1,.75,edge);o.Occlusion=ao;o.Smoothness=_Glossiness*(1-edge*.6);o.Alpha=1;
 }
 ENDCG
 }Fallback "Standard"
}
