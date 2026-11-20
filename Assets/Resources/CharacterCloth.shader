Shader "Sightline/CharacterCloth"
{
    Properties
    {
        _MainTex("Weave",2D)="white"{}
        _Color("Fabric",Color)=(.42,.46,.52,1)
    }
    SubShader
    {
        Tags {"RenderType"="Opaque"}
        CGPROGRAM
        #pragma surface surf StandardSpecular fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input{float2 uv_MainTex;};
        void surf(Input i,inout SurfaceOutputStandardSpecular o)
        {
            float2 uv=i.uv_MainTex;
            half3 weave=tex2D(_MainTex,uv*float2(1.75,1.16)).rgb;
            half value=dot(weave,half3(.29,.59,.12));
            half gather=sin(uv.y*32+sin(uv.x*26)*1.37)*sin(uv.x*16+uv.y*7);
            half3 cloth=lerp(half3(.57,.58,.60),weave,.39);
            o.Albedo=cloth*_Color.rgb*(.92+gather*.083+(value-.48)*.057);
            o.Specular=.025;
            o.Smoothness=.16+gather*.021;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
