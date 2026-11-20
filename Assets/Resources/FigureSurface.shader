Shader "Sightline/FigureSurface"
{
    Properties
    {
        _Front("Front photograph",2D)="white"{}
        _Right("Right photograph",2D)="white"{}
        _Back("Back photograph",2D)="white"{}
        _Left("Left photograph",2D)="white"{}
        _Span("Projection widths",Vector)=(1,1,1,1)
        _Height("Height",Float)=1.65
        _Walking("Walking",Float)=0
        _Seated("Seated pose",Float)=0
        _StepCycle("Step cycle",Float)=0
        _Mouth("Mouth motion",Vector)=(0,0,0,0)
        _Dread("Pursuit transformation",Range(0,1))=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert addshadow noforwardadd
        #pragma target 3.0
        sampler2D _Front,_Right,_Back,_Left;
        float4 _Span,_Mouth;
        float _Height,_Walking,_StepCycle,_Seated,_Dread;
        struct Input { float4 positionAndDepth; float4 normalAndCenter; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input,o);
            o.positionAndDepth=float4(v.vertex.xyz,v.texcoord.x);
            o.normalAndCenter=float4(v.normal,v.texcoord.y);

            float proportion=saturate(v.vertex.y/_Height);
            float limb=sin(_StepCycle)*sign(v.vertex.x);
            float lower=1-smoothstep(.025,.51,proportion);
            float originalY=v.vertex.y;
            float hip=_Height*.52,knee=_Height*.26;
            float seatY,seatZ=0;
            if(originalY>=hip) seatY=originalY-hip+.46;
            else if(originalY>=knee)
            {
                float thigh=(hip-originalY)/(hip-knee);
                seatY=.46-thigh*.015;
                seatZ=thigh*.39;
            }
            else {seatY=originalY/knee*.445;seatZ=.39;}
            v.vertex.y=lerp(originalY,seatY,_Seated);
            v.vertex.z+=seatZ*_Seated;
            v.vertex.z+=limb*lower*.080*_Walking*(1-_Seated);
            v.vertex.y+=saturate(limb)*lower*.038*_Walking;
            float jaw=(1-smoothstep(.027,.075,abs(v.vertex.x)))*
                smoothstep(.43,.72,v.texcoord.x)*
                smoothstep(.81,.865,proportion)*(1-smoothstep(.884,.906,proportion));
            v.vertex.y-=jaw*_Mouth.x*(1-_Mouth.z)*.018;
            v.vertex.z+=jaw*_Mouth.y*.004;
        }

        void surf(Input i,inout SurfaceOutput o)
        {
            float y=saturate(i.positionAndDepth.y/_Height);
            fixed4 f=tex2D(_Front,float2(saturate(.5-i.positionAndDepth.x/_Span.x),y));
            fixed4 r=tex2D(_Right,float2(saturate(.5+i.positionAndDepth.z/_Span.y),y));
            fixed4 b=tex2D(_Back,float2(saturate(.5+i.positionAndDepth.x/_Span.z),y));
            fixed4 l=tex2D(_Left,float2(saturate(.5-i.positionAndDepth.z/_Span.w),y));
            float3 normal=normalize(i.normalAndCenter.xyz);
            float4 axis=float4(normal.z,normal.x,-normal.z,-normal.x);
            float4 score=(saturate(axis)+.022)*smoothstep(.43,.78,float4(f.a,r.a,b.a,l.a));
            float best=max(max(score.x,score.y),max(score.z,score.w));
            fixed3 color=best==score.x?f.rgb:best==score.y?r.rgb:best==score.z?b.rgb:l.rgb;
            color=lerp(fixed3(.18,.17,.16),color,smoothstep(.0,.039,best));

            // Keep a wrist on the outer arm surface. The front coat sample omits its second projection at the edge.
            if(y>.19&&y<.47&&abs(i.positionAndDepth.x)>.105&&normal.z>-.25&&i.positionAndDepth.w<.62)
            {
                fixed4 sleeve=i.positionAndDepth.x>0?r:l;
                if(sleeve.a>.52)
                    color=sleeve.rgb;
                else
                {
                    float innerX=clamp(i.positionAndDepth.x,-.102,.102);
                    fixed4 coat=tex2D(_Front,float2(saturate(.5-innerX/_Span.x),y));
                    if(coat.a>.52) color=coat.rgb;
                }
            }

            // Keep the forehead, eyes and mouth together even when the surface normals vary.
            // The transition is to the back half of the side view, which contains no duplicate facial landmarks.
            float face=0;
            if(y>.777)
            {
                float sideZ=min(i.positionAndDepth.z,i.normalAndCenter.w);
                fixed4 leftHair=tex2D(_Left,float2(saturate(.5-sideZ/_Span.w),y));
                fixed4 rightHair=tex2D(_Right,float2(saturate(.5+sideZ/_Span.y),y));
                fixed4 sideHair=i.positionAndDepth.x>=0?rightHair:leftHair;
                float side=smoothstep(-.24,.22,i.positionAndDepth.w)*smoothstep(.38,.63,sideHair.a);
                fixed3 oneSide=lerp(color,sideHair.rgb,side);
                face=smoothstep(.30,.48,i.positionAndDepth.w)*smoothstep(.46,.67,f.a);
                color=lerp(oneSide,f.rgb,face);
            }
            color=lerp(color,color*fixed3(.78,.87,.9),_Dread*.65);
            o.Albedo=color*lerp(.83,.74,face)*(1-_Dread*.1);
            o.Emission=color*lerp(.105,.194,face);
            o.Alpha=1;
        }
        ENDCG
    }
    Fallback "Diffuse"
}
