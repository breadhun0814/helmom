Shader "Sightline/SchoolBlazer"
{
    Properties
    {
        _MainTex ("Jacket weave",2D)="white"{}
        _Color ("Jacket cloth",Color)=(.29,.33,.43,1)
    }
    SubShader
    {
        Tags{"RenderType"="Opaque"}
        CGPROGRAM
        #pragma surface surf Standard
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; };
        void surf(Input i,inout SurfaceOutputStandard o)
        {
            float2 u=i.uv_MainTex;
            half x=abs(u.x-.25);
            half neckline=lerp(.099,.006,smoothstep(.10,.33,u.y));
            half front=(1-smoothstep(neckline-.006,neckline,x))*(1-smoothstep(.33,.36,u.y));
            half lapel=(1-smoothstep(.005,.024,abs(x-neckline-.008)))*(1-smoothstep(.32,.37,u.y));
            fixed3 weave=tex2D(_MainTex,u*float2(1.6,2.15)).rgb;
            fixed3 jacket=weave*_Color.rgb*(.92+lapel*.55);
            fixed3 shirt=fixed3(.84,.85,.83)*(.88+weave.r*.14);
            o.Albedo=lerp(jacket,shirt,front);
            o.Smoothness=.16;
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Standard"
}
