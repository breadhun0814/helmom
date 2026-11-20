Shader "Sightline/PortraitFringe"
{
    Properties { _MainTex("Strand UV",2D)="white"{} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        struct Input { float2 uv_MainTex; fixed4 color:COLOR; };
        void surf(Input i,inout SurfaceOutputStandard o)
        {
            half fiber=sin(i.uv_MainTex.x*166.5+i.uv_MainTex.y*2.1)*.074+
                sin(i.uv_MainTex.x*46.8+i.uv_MainTex.y*6.7)*.044;
            o.Albedo=i.color.rgb*(.84+fiber);
            o.Smoothness=.47+fiber*.24;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
