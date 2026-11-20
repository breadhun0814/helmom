Shader "Sightline/PortraitBrows"
{
    Properties { _MainTex("Brow strands",2D)="white"{} _Tint("Tint",Color)=(.13,.088,.070,1) }
    SubShader
    {
        Tags { "Queue"="Transparent+4" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Offset -1,-1
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 _Tint;
            struct Input{float4 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct Output{float4 position:SV_POSITION;float2 uv:TEXCOORD0;};
            Output vert(Input i)
            {
                Output o;
                o.position=UnityObjectToClipPos(i.vertex);
                o.uv=i.uv;
                return o;
            }
            fixed4 frag(Output i):SV_Target
            {
                fixed4 hair=tex2D(_MainTex,i.uv);
                fixed alpha=smoothstep(.13,.75,hair.a)*.73;
                return fixed4(_Tint.rgb*(.82+hair.r*.23),alpha);
            }
            ENDCG
        }
    }
}
