Shader "Sightline/QuiltedCoat"
{
    Properties
    {
        _MainTex ("UV",2D)="white"{}
        _Color ("Nylon",Color)=(.082,.088,.105,1)
        _Bands ("Quilt count",Float)=7
        _Zipper ("Front zipper",Range(0,1))=1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        fixed4 _Color;
        float _Bands,_Zipper;
        struct Input { float2 uv_MainTex; };
        void surf(Input i,inout SurfaceOutputStandard o)
        {
            float2 uv=i.uv_MainTex;
            float weld=pow(abs(cos(uv.y*3.14159*_Bands)),21);
            float wrinkle=sin(uv.y*89+sin(uv.x*31)*2.4)*sin(uv.x*44+uv.y*26);
            float seam=(1-smoothstep(.008,.014,abs(uv.x-.25)))*_Zipper;
            float teeth=(1-smoothstep(.002,.007,abs(uv.x-.25)))*seam*step(.60,frac(uv.y*124));
            o.Albedo=_Color.rgb*(.93+wrinkle*.075-weld*.38)*(1-seam*.55)+teeth*.09;
            o.Normal=normalize(float3(.021*cos(uv.x*61+uv.y*31),.10*sin(uv.y*_Bands*6.283)+wrinkle*.052,1));
            o.Metallic=teeth*.34;
            o.Smoothness=.36-weld*.13+teeth*.22;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
