Shader "Sightline/PhotographicCutout"
{
    Properties
    {
        _MainTex ("Photograph", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Lift ("Soft brown lift", Range(0,1)) = 0
        _Cutoff ("Alpha threshold", Range(0,1)) = 0.45
    }
    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Lambert alphatest:_Cutoff addshadow noforwardadd
        #pragma target 3.0
        sampler2D _MainTex; fixed4 _Tint; half _Lift;
        struct Input { float2 uv_MainTex; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 photo = tex2D(_MainTex, IN.uv_MainTex);
            float3 color=lerp(photo.rgb*_Tint.rgb,float3(.25,.164,.124),_Lift);
            o.Albedo = color * .77;
            o.Emission = photo.rgb * _Tint.rgb * .18;
            o.Alpha = photo.a;
        }
        ENDCG
    }
    FallBack "Transparent/Cutout/VertexLit"
}