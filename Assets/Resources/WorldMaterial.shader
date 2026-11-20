Shader "Sightline/WorldMaterial"
{
    Properties
    {
        _MainTex ("Scanned albedo",2D)="white"{}
        _Color ("Tint",Color)=(1,1,1,1)
        _Scale ("Repeats per metre",Float)=1
        _Glossiness ("Smoothness",Range(0,1))=.2
        _RotateTop ("Rotate top grain",Range(0,1))=0
    }
    SubShader
    {
        Tags {"RenderType"="Opaque"}
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color;
        half _Scale,_Glossiness,_RotateTop;
        struct Input {float3 worldPos;float3 worldNormal;};
        void surf(Input i,inout SurfaceOutputStandard o)
        {
            float3 weights=pow(abs(normalize(i.worldNormal)),6);
            weights/=max(.001,weights.x+weights.y+weights.z);
            float3 p=i.worldPos*_Scale;
            fixed3 x=tex2D(_MainTex,p.zy).rgb;
            fixed3 y=tex2D(_MainTex,lerp(p.xz,p.zx,_RotateTop)).rgb;
            fixed3 z=tex2D(_MainTex,p.xy).rgb;
            o.Albedo=(x*weights.x+y*weights.y+z*weights.z)*_Color.rgb;
            o.Metallic=0;
            o.Smoothness=_Glossiness;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
