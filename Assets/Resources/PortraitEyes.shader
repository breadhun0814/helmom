Shader "Sightline/PortraitEyes"
{
    Properties { _MainTex ("Eye UV",2D)="white"{} _IrisShade ("Iris darkness",Range(0,1))=0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex; half _IrisShade;
        struct Input { float2 uv_MainTex; };
        void surf(Input i,inout SurfaceOutputStandard o)
        {
            float2 uv=i.uv_MainTex;
            float2 center=uv.x+uv.y>1?float2(.707,.703):float2(.291,.288);
            float2 calibrated=lerp(uv,center+(uv-center)*.705,_IrisShade);
            fixed3 original=tex2D(_MainTex,calibrated).rgb;
            half value=dot(original,half3(.26,.63,.11));
            half iris=1-smoothstep(.08,.35,value);
            half brown=smoothstep(.035,.14,value);
            fixed3 irisTone=lerp(half3(.043,.035,.030),half3(.25,.167,.111),brown);
            o.Albedo=lerp(original*fixed3(.97,1.03,.99),irisTone,iris*.67)*(1-iris*_IrisShade*.79);
            o.Smoothness=.68;
            o.Emission=o.Albedo*.071;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
