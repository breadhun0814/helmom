Shader "Sightline/SchoolGlass" {
 Properties { _Color("Tint",Color)=(.65,.78,.82,.16) }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 fixed4 _Color;
 struct v2f { float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float3 view:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.normal=UnityObjectToWorldNormal(v.normal);o.view=WorldSpaceViewDir(v.vertex);return o;}
 fixed4 frag(v2f i):SV_Target {float f=pow(1-abs(dot(normalize(i.normal),normalize(i.view))),4);return fixed4(lerp(_Color.rgb,float3(.8,.88,.92),f),_Color.a+f*.3);}
 ENDCG }
 }
}
