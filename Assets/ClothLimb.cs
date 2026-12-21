using UnityEngine;

namespace Sightline
{
    // A continuous cloth mesh follows the hip/knee/ankle or shoulder/elbow/wrist.
    internal sealed class ClothLimb
    {
        const int Levels=17, Sides=14;
        readonly Mesh mesh;
        readonly Vector3[] verts=new Vector3[Levels*Sides+2];
        readonly Vector3[] normals=new Vector3[Levels*Sides+2];
        readonly float[] widths, depths;
        readonly float quiltBands;

        internal ClothLimb(Transform parent,string name,Material material,float[] widths,float[] depths,float quiltBands=0f)
        {
            this.widths=widths;this.depths=depths;this.quiltBands=quiltBands;
            var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetParent(parent,false);
            part.GetComponent<MeshRenderer>().sharedMaterial=material;
            mesh=new Mesh { name=name };
            mesh.MarkDynamic();
            var uv=new Vector2[verts.Length];
            var triangles=new int[(Levels-1)*Sides*6+Sides*6];
            int t=0;
            for(int i=0;i<Levels;i++)
            for(int j=0;j<Sides;j++)
            {
                int a=i*Sides+j,b=i*Sides+(j+1)%Sides;
                uv[a]=new Vector2((float)j/Sides,(float)i/(Levels-1));
                if(i<Levels-1)
                {
                    triangles[t++]=a;triangles[t++]=b;triangles[t++]=b+Sides;
                    triangles[t++]=a;triangles[t++]=b+Sides;triangles[t++]=a+Sides;
                }
                if(i==0){triangles[t++]=a;triangles[t++]=verts.Length-2;triangles[t++]=b;}
                if(i==Levels-1){triangles[t++]=a;triangles[t++]=b;triangles[t++]=verts.Length-1;}
            }
            mesh.vertices=verts; mesh.normals=normals; mesh.uv=uv;mesh.triangles=triangles;
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
        }

        internal void Pose(Vector3 first,Vector3 joint,Vector3 end)
        {
            Vector3 initial=(joint-first).normalized;
            Vector3 final=(end-joint).normalized;
            Vector3 middle=(initial+final).normalized;
            Vector3 sideA=Vector3.right;
            for(int row=0;row<Levels;row++)
            {
                float along=(float)row/(Levels-1);
                bool upper=along<=.5f;
                float phase=upper?along*2f:(along-.5f)*2f;
                Vector3 a=upper?first:joint,b=upper?joint:end;
                float step=Vector3.Distance(a,b);
                Vector3 ta=(upper?initial:middle)*step*.77f,tb=(upper?middle:final)*step*.77f;
                float s2=phase*phase,s3=s2*phase;
                Vector3 center=(2*s3-3*s2+1)*a+(s3-2*s2+phase)*ta+
                    (-2*s3+3*s2)*b+(s3-s2)*tb;
                Vector3 tangent=((6*s2-6*phase)*a+(3*s2-4*phase+1)*ta+
                    (-6*s2+6*phase)*b+(3*s2-2*phase)*tb).normalized;
                Vector3 side=(Vector3.right-tangent*tangent.x).normalized;
                if(side.sqrMagnitude<.01f) side=sideA;
                sideA=side;
                Vector3 front=Vector3.Cross(side,tangent);
                float inflate=1f-.045f*Mathf.Pow(Mathf.Abs(Mathf.Cos(along*quiltBands*Mathf.PI)),12f);
                if(quiltBands<=0f) inflate=1f;
                float w=Read(widths,along)*inflate,d=Read(depths,along)*inflate;
                for(int j=0;j<Sides;j++)
                {
                    float angle=-j*2f*Mathf.PI/Sides;
                    float x=Mathf.Cos(angle),z=Mathf.Sin(angle);
                    float ripple=1f+.027f*Mathf.Sin(angle*4+along*12)*Mathf.Sin(along*Mathf.PI);
                    int index=row*Sides+j;
                    verts[index]=center+(side*x*w+front*z*d)*ripple;
                    normals[index]=(side*(x/w)+front*(z/d)).normalized;
                }
            }
            verts[verts.Length-2]=first;verts[verts.Length-1]=end;
            normals[normals.Length-2]=-initial;normals[normals.Length-1]=final;
            mesh.vertices=verts;mesh.normals=normals;mesh.RecalculateBounds();
            if(quiltBands>0f) mesh.RecalculateTangents();
        }

        static float Read(float[] values,float t)
        {
            float f=t*(values.Length-1);
            int a=Mathf.Min(values.Length-2,(int)f);
            return Mathf.Lerp(values[a],values[a+1],f-a);
        }
    }

    internal sealed class WalkLeg
    {
        static readonly float[] Width={.088f,.081f,.064f,.060f,.055f,.043f};
        static readonly float[] Depth={.093f,.086f,.071f,.061f,.054f,.043f};
        readonly ClothLimb trouser;
        readonly Transform shoe;
        readonly int side;

        readonly bool chase;
        internal WalkLeg(Transform parent,int side,Material cloth,Material upper,Material sole,bool chase=false)
        {
            this.side=side;
            this.chase=chase;
            trouser=new ClothLimb(parent,"연속된 바지 메시",cloth,chase?new[]{.115f,.109f,.088f,.082f,.074f,.055f}:Width,chase?new[]{.121f,.114f,.093f,.085f,.073f,.059f}:Depth);
            shoe=new GameObject("입체 운동화").transform;
            shoe.SetParent(parent,false);
            // The outsole, upper, tongue, and laces all have depth.
            ShoeLayer(shoe,"고무 밑창",sole,.038f,.068f,1.03f);
            ShoeLayer(shoe,"신발 갑피",upper,.066f,.099f,.92f);
            for(int i=0;i<4;i++)
                Solid(shoe,"운동화 끈",new Vector3(0,.111f,.042f+.019f*i),
                    new Vector3(.087f,.009f,.012f),upper);
        }

        static void ShoeLayer(Transform parent,string name,Material material,float y,float h,float scale)
        {
            var mesh=new Mesh {name=name};
            const int points=24;
            var v=new Vector3[points*2+2]; var uv=new Vector2[v.Length]; var tri=new int[points*12];
            int t=0;
            for(int j=0;j<points;j++)
            {
                float angle=j*Mathf.PI*2/points;
                float z=Mathf.Sin(angle);
                float width=Mathf.Lerp(.053f,.071f,Mathf.InverseLerp(-1,1,z))*scale;
                Vector3 foot=new Vector3(Mathf.Cos(angle)*width,y-h*.47f,.052f+z*.136f*scale);
                v[j]=foot;
                v[points+j]=new Vector3(foot.x*.88f,y+h*(.34f-z*.21f),foot.z*.95f);
                uv[j]=uv[points+j]=new Vector2(v[j].x*6+.5f,v[j].z*3+.3f);
                int next=(j+1)%points;
                tri[t++]=j;tri[t++]=next;tri[t++]=points+next;
                tri[t++]=j;tri[t++]=points+next;tri[t++]=points+j;
                tri[t++]=j;tri[t++]=points*2;tri[t++]=next;
                tri[t++]=points+j;tri[t++]=points+next;tri[t++]=points*2+1;
            }
            v[points*2]=new Vector3(0,y-h*.47f,.052f);
            v[points*2+1]=new Vector3(0,y+h*.57f,.044f);
            uv[points*2]=uv[points*2+1]=new Vector2(.5f,.5f);
            for(int i=0;i<tri.Length;i+=3) (tri[i+1],tri[i+2])=(tri[i+2],tri[i+1]);
            mesh.vertices=v;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateNormals();
            var part=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetParent(parent,false);
            part.GetComponent<MeshFilter>().sharedMesh=mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial=material;
        }

        internal static Transform Solid(Transform parent,string label,Vector3 p,Vector3 s,Material material)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name=label;go.transform.SetParent(parent,false);
            go.transform.localPosition=p;go.transform.localScale=s;
            go.GetComponent<Collider>().enabled=false;
            go.GetComponent<MeshRenderer>().sharedMaterial=material;
            return go.transform;
        }

        internal static float SwingPortion(float speed) => Mathf.Lerp(.46f,.63f,Mathf.InverseLerp(Chapter2.WalkPace,Chapter2.RunPace,speed));

        internal void Pose(float phase,float speed,float hipY,Vector3 direction,bool seated,bool airborne,
            Transform root=null)
        {
            float t=Mathf.Repeat(phase+(side>0?.5f:0),1f);
            float blend=Mathf.InverseLerp(.0f,2.1f,speed);
            float run=Mathf.InverseLerp(Chapter2.WalkPace,Chapter2.RunPace,speed);
            float swing=SwingPortion(speed);
            float arc=Mathf.Min(.54f,(1.23f+speed*.275f)*(1f-swing)*.5f)*blend;

            if(chase) arc=Mathf.Min(.365f,arc);
            float progress=t<swing?t/swing:(t-swing)/(1f-swing);
            float shift=t<swing?Mathf.Lerp(-arc,arc,Mathf.SmoothStep(0,1,progress)):Mathf.Lerp(arc,-arc,progress);
            float lift=t<swing?Mathf.Sin(progress*Mathf.PI)*Mathf.Lerp(.10f,.265f,run)*blend:0;
            if(chase && t<swing)
            {
                float recovery=Mathf.Sin(progress*Mathf.PI)*blend;
                shift-=.14f*recovery;
                lift+=.106f*recovery;
            }
            if(airborne){shift=side*.095f;lift=side<0?.29f:.17f;}
            Vector3 foot=new Vector3(side*.117f, lift,.066f)+direction*shift;
            if(seated) foot=new Vector3(side*.116f,0f,.41f);
            if(root!=null&&!airborne&&!seated)
            {
                Vector3 world=root.TransformPoint(foot);
                if(Physics.Raycast(world+Vector3.up*.43f,Vector3.down,out var hit,.95f,1<<9,
                    QueryTriggerInteraction.Ignore))
                    foot.y+=Mathf.Clamp(hit.point.y-root.position.y,-.23f,.25f);
            }
            Vector3 hip=new Vector3(side*.092f,hipY-(chase?.052f*blend:0),seated?-.024f:-.032f);
            Vector3 ankle=foot+new Vector3(0,.095f,-.022f);
            Vector3 along=ankle-hip;
            float length=Mathf.Max(.03f,along.magnitude);
            Vector3 axis=along/length;
            Vector3 bend=(Vector3.forward-axis*Vector3.Dot(axis,Vector3.forward)).normalized;
            if(bend.sqrMagnitude<.01f) bend=Vector3.right*side;
            const float thigh=.425f, calf=.406f;
            float d=Mathf.Min(length,thigh+calf-.006f);
            float k=(thigh*thigh-calf*calf+d*d)/(2*d);
            var knee=hip+axis*k+bend*Mathf.Sqrt(Mathf.Max(.0009f,thigh*thigh-k*k));
            if(seated) knee=new Vector3(side*.104f,.51f,.36f);
            trouser.Pose(hip,knee,ankle);
            shoe.localPosition=foot;
            shoe.localRotation=Quaternion.Euler(t<swing&&!seated?Mathf.Sin(progress*Mathf.PI)*-19f*blend:0,
                side*6f+shift*10f,0);
        }
    }
}
