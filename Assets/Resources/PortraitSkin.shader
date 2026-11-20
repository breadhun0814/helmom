Shader "Sightline/PortraitSkin"
{
    Properties
    {
        _MainTex ("Skin UV", 2D)="white"{}
        _Color ("Complexion", Color)=(1,1,1,1)
        _Flush ("Cheek warmth", Range(0,1))=.16
        _EyeShadow ("Eye socket shading", Range(0,1))=0
        _LipTone ("Lip tint", Range(0,1))=.10
    }
    SubShader
    {
        Tags{ "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf StandardSpecular fullforwardshadows vertex:vert
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color;
        half _Flush, _LipTone, _EyeShadow;
        struct Input { float2 uv_MainTex; float3 local; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            o.local=v.vertex.xyz;
        }

        half Fade(float3 p,float3 center,float3 spread)
        {
            float3 d=(p-center)/spread;
            return exp(-dot(d,d));
        }
        void surf(Input i,inout SurfaceOutputStandardSpecular o)
        {
            float3 p=i.local;
            p.x=abs(p.x);
            fixed3 skin=tex2D(_MainTex,i.uv_MainTex).rgb*_Color.rgb;
            half cheek=Fade(p,float3(.044,-.035,.066),float3(.021,.021,.026));
            half ear=Fade(p,float3(.082,-.016,.015),float3(.016,.036,.026));
            half mouth=Fade(p,float3(.009,-.067,.087),float3(.027,.0081,.013));
            half nose=Fade(p,float3(0,-.034,.106),float3(.017,.014,.015));
            half warmth=(cheek*.64+ear*.53+nose*.27)*_Flush;
            fixed3 pink=skin*fixed3(1.10,.87,.87);
            half socket=Fade(p,float3(.034,-.019,.072),float3(.021,.014,.024));
            o.Albedo=lerp(lerp(skin,pink,warmth),skin*fixed3(1.15,.80,.83),mouth*_LipTone)*(1-socket*_EyeShadow);
            o.Specular=half3(.027,.023,.021)+(mouth*.012+nose*.011);
            o.Smoothness=.33+mouth*.12+nose*.06;
            half bounce=lerp(.018,.048,smoothstep(-.105,.035,p.y));
            o.Emission=skin*(bounce+ear*.023+cheek*.016)*half3(1.045,1.01,.97);
            o.Alpha=1;
        }
        ENDCG
    }
    FallBack "Standard"
}
