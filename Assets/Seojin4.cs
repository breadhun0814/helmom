using UnityEngine;
using System.IO;
namespace Sightline {
internal sealed partial class Seojin4 {
    static Mesh mesh;
    static Material skin;
    static int[] parents;
    static Vector3[] rest;
    static Quaternion[,] rotations;
    static float[] times, heights;
    readonly Transform root;
    readonly Transform[] bones;
    float gait,carryBlend;
    Transform notice;
    internal void Consultation(bool value){
        if(value&&notice==null){
            notice=new GameObject("진학 상담 안내문").transform;
            notice.SetParent(bones[7],false);
            notice.localPosition=new Vector3(-.013f,-.073f,.012f);
            void Paper(string id,float w,float h,Vector3 pos,Color col){
                var strip=District.Shape(id,PrimitiveType.Cube,pos,new Vector3(w,h,.002f),col);strip.SetParent(notice,false);
            }
            var green=new Color(.097f,.22f,.213f);
            Paper("서류 봉투",.222f,.301f,new Vector3(-.047f,-.104f,0),new Color(.73f,.527f,.289f));
            Paper("진학 상담표",.205f,.284f,new Vector3(-.047f,-.086f,.003f),new Color(.938f,.922f,.825f));
            Paper("제목 띠",.18f,.029f,new Vector3(-.047f,.024f,.006f),green);
            for(int n=0;n<8;n++)Paper("인쇄선",.166f-n%3*.019f,.0017f,new Vector3(-.047f,-.028f-.014f*n,.006f),green);
            var title=new GameObject("문서 제목").AddComponent<TextMesh>();
            title.transform.SetParent(notice,false);title.transform.localPosition=new Vector3(-.047f,.024f,.009f);
            title.transform.localRotation=Quaternion.Euler(0,180,0);title.font=District.KoreanFont;title.fontSize=64;
            title.characterSize=.0023f;title.anchor=TextAnchor.MiddleCenter;title.text="진학 상담 안내";
            title.GetComponent<MeshRenderer>().sharedMaterial=District.WorldText;
        }
        if(notice!=null)notice.gameObject.SetActive(value);
    }
    internal Vector3 Focus=>bones[4].TransformPoint(0,.12f,.04f);
    internal static Seojin4 Create(Transform owner){
        if(mesh==null){
            string path=Path.Combine(Application.streamingAssetsPath,"Seojin4.bytes");
            if(!File.Exists(path)) return null;
            using var reader=new BinaryReader(File.OpenRead(path));
            int n=reader.ReadInt32(),count=reader.ReadInt32(),b=reader.ReadInt32(),frames=reader.ReadInt32();
            float F()=>reader.ReadSingle();
            Vector3 V()=>new Vector3(F(),F(),F());
            var v=new Vector3[n];var normals=new Vector3[n];var uv=new Vector2[n];var weights=new BoneWeight[n];
            for(int i=0;i<n;i++){
                v[i]=V(); normals[i]=V(); uv[i]=new Vector2(F(),F());
                weights[i]=new BoneWeight{weight0=F(),weight1=F(),weight2=F(),weight3=F()};
            }
            for(int i=0;i<n;i++){
                weights[i].boneIndex0=reader.ReadByte();weights[i].boneIndex1=reader.ReadByte();
                weights[i].boneIndex2=reader.ReadByte();weights[i].boneIndex3=reader.ReadByte();
            }
            int[] indices=new int[count];
            for(int i=0;i<count;i++)indices[i]=reader.ReadUInt16();
            parents=new int[b];rest=new Vector3[b];rotations=new Quaternion[b,frames];
            var bind=new Matrix4x4[b];
            for(int i=0;i<b;i++){
                parents[i]=reader.ReadInt32();rest[i]=V();
                bind[i]=Matrix4x4.Translate(-rest[i])*(parents[i]<0?Matrix4x4.identity:bind[parents[i]]);
                for(int k=0;k<frames;k++)rotations[i,k]=new Quaternion(F(),F(),F(),F());
            }
            times=new float[frames];heights=new float[frames];
            for(int i=0;i<frames;i++)times[i]=F();
            for(int i=0;i<frames;i++)heights[i]=F();
            var tex=new Texture2D(2,2);
            if(!ImageConversion.LoadImage(tex,reader.ReadBytes((int)(reader.BaseStream.Length-reader.BaseStream.Position)),false))return null;
            skin=new Material(Shader.Find("Standard")){mainTexture=tex};
            skin.SetFloat("_Glossiness",.12f);
            mesh=new Mesh{name="Han Seojin v4",vertices=v,normals=normals,uv=uv,triangles=indices,bindposes=bind,boneWeights=weights};
            FitJaw(v);
            BuildIndoorFace(tex,v,uv,indices);tex.Apply(false,true);
            Debug.Log("Seojin v4 loaded "+n+" vertices "+b+" bones");
        }
        return new Seojin4(owner);
    }
    Seojin4(Transform owner){
        root=new GameObject("한서진 4").transform;root.SetParent(owner,false);
        bones=new Transform[parents.Length];
        for(int i=0;i<bones.Length;i++){
            bones[i]=new GameObject("joint"+i).transform;
            bones[i].SetParent(parents[i]<0?root:bones[parents[i]],false);
            bones[i].localPosition=rest[i];
        }
        body=root.gameObject.AddComponent<SkinnedMeshRenderer>();
        body.bones=bones;body.sharedMesh=mesh;body.sharedMaterial=skin;
        body.localBounds=new Bounds(Vector3.up*.88f,new Vector3(2f,2.3f,2.4f));
        Animate(0,0,default,false);
    }
    internal void Scale(int stage){
        float d=Mathf.Clamp01(stage/5f);
        root.localScale=stage>=4?Vector3.one*3:new Vector3(1+d*.3f,1+d*.2f,1+d*.3f);
    }
    bool seated;
    internal bool Dining;
    float look;
    internal void SetSeated(bool value){
        if(value==seated)return;
        seated=value;gait=0;carryBlend=0;look=0;
        Animate(0,0,default,false);
        if(value){WheelPose();body.SetBlendShapeWeight(2,100);}
        else {body.SetBlendShapeWeight(2,0);body.sharedMesh=mesh;}
    }
    void AtWheel(DialogueVoice.Face speech){
        look=Mathf.Lerp(look,speech.Speaking?1:0,1-Mathf.Exp(-4*Time.deltaTime));
        var gesture=speech.Gesture;
        float breath=Mathf.Sin(Time.time*1.61f);
        bones[0].localPosition=new Vector3(0,.552f,0);
        bones[0].localRotation=Quaternion.identity;
        bones[1].localRotation=Quaternion.Euler(-5,0,0);
        bones[2].localRotation=Quaternion.Euler(2+.6f*breath,0,0);
        bones[3].localRotation=Quaternion.Euler(3,Dining?-9:11+5*look,0);
        bones[4].localRotation=Quaternion.Euler(3+gesture.Nod,(Dining?-14:15+19*look)+2*breath,gesture.Tilt);
        for(int side=0;side<2;side++){
            int arm=5+6*side,leg=arm+3;
            float sign=side*2-1;
            bones[leg].localRotation=Quaternion.Euler(-86,sign*3,0);
            bones[leg+1].localRotation=Quaternion.Euler(60,0,0);
            bones[leg+2].localRotation=Quaternion.Euler(19,0,0);
            bones[arm].localRotation=Quaternion.Euler(-44,0,-sign*15);
            bones[arm+1].localRotation=Quaternion.Euler(-66,0,-sign*8);
            bones[arm+2].localRotation=Quaternion.Euler(16,0,sign*5);
            // Keep wrists locked to the same two points while the spine breathes.
            Vector3 grip=root.TransformPoint(Dining?new Vector3(.116f*sign,.713f,.319f):new Vector3(.177f*sign,.963f,.465f));
            Vector3 wrist=grip-root.TransformVector(new Vector3(sign*.018f,.017f,.084f));
            var a=bones[arm];var b=bones[arm+1];var c=bones[arm+2];
            Vector3 ray=wrist-a.position;
            float len=ray.magnitude;
            float upper=(b.position-a.position).magnitude,lower=(c.position-b.position).magnitude;
            float d=Mathf.Min(len,upper+lower-.0005f);
            float along=(upper*upper-lower*lower+d*d)/(2*d);
            var normal=Vector3.ProjectOnPlane(root.TransformDirection(new Vector3(sign*.58f,-1,0)),ray).normalized;
            var pivot=a.position+ray.normalized*along+normal*Mathf.Sqrt(Mathf.Max(0,upper*upper-along*along));
            a.rotation=Quaternion.FromToRotation(b.position-a.position,pivot-a.position)*a.rotation;
            b.rotation=Quaternion.FromToRotation(c.position-b.position,wrist-b.position)*b.rotation;
            c.rotation=root.rotation*Quaternion.Euler(-101,0,-sign*12);
        }
    }

    internal void Animate(float walk,float cycle,DialogueVoice.Face speech,bool pursuit){
        if(terror>=0){walk=0;gait=0;}
        Expression(speech);
        if(seated){AtWheel(speech);return;}
        gait=Mathf.Lerp(gait,walk,1-Mathf.Exp(-16*Time.deltaTime));
        float t=Mathf.Repeat(cycle/(2*Mathf.PI),1)*times[times.Length-1];
        int k=1;while(k<times.Length-1&&times[k]<t)k++;
        float u=Mathf.InverseLerp(times[k-1],times[k],t);
        for(int i=0;i<bones.Length;i++){
            float side=i<8?-1:1;
            float shift=Mathf.Sin(Time.time*1.45f+side*.54f);
            Quaternion idle=Quaternion.identity;
            if(i==5||i==11)idle=Quaternion.Euler(2.6f+1.44f*shift,0,-side*8.2f);
            if(i==6||i==12)idle=Quaternion.Euler(-11.7f-1.71f*shift,0,-side*3.9f);
            bones[i].localRotation=Quaternion.Slerp(idle,Quaternion.Slerp(rotations[i,k-1],rotations[i,k],u),gait);
        }

        bool carry=notice!=null&&notice.gameObject.activeSelf;
        carryBlend=Mathf.MoveTowards(carryBlend,carry?1:0,Time.deltaTime*5.5f);
        if(carryBlend>0){
            float gesture=Mathf.Clamp(speech.Gesture.Nod,-4,5);
            bones[5].localRotation=Quaternion.Slerp(bones[5].localRotation,Quaternion.Euler(-13,4,10),carryBlend);
            bones[6].localRotation=Quaternion.Slerp(bones[6].localRotation,Quaternion.Euler(-66-gesture,13,6),carryBlend);
            bones[7].localRotation=Quaternion.Slerp(bones[7].localRotation,Quaternion.Euler(19,0,-7),carryBlend);
            notice.rotation=root.rotation*Quaternion.Euler(-7,18,-12);
        }
        bones[0].localPosition=rest[0]+Vector3.up*(Mathf.Lerp(heights[k-1],heights[k],u)-rest[0].y)*gait;
        bones[2].localRotation*=Quaternion.Euler(.68f*Mathf.Sin(1.85f*Time.time)*(1-gait),0,0);
        bones[4].localRotation*=Quaternion.Euler(speech.Gesture.Nod+(pursuit?4:0),0,speech.Gesture.Tilt);
        SpringPose();
        NightmarePose();
    }
}
}
