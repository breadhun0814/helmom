using UnityEngine;
using System.Collections.Generic;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    // Local coordinates. One opaque mesh per paint colour and room.
    sealed class TrimSet {
        readonly Dictionary<Color,List<CombineInstance>> parts=new Dictionary<Color,List<CombineInstance>>();
        readonly Vector3 origin;
        static Mesh cube;
        internal TrimSet(Vector3 center){
            origin=center;
            if(cube==null){
                var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.SetActive(false);
                cube=go.GetComponent<MeshFilter>().sharedMesh;Object.Destroy(go);
            }
        }
        internal void Bar(Vector3 pos,Vector3 size,Color c,float angle=0){
            if(!parts.TryGetValue(c,out var list))parts[c]=list=new List<CombineInstance>();
            list.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(pos,Quaternion.Euler(0,0,angle),size)});
        }
        internal void Build(){
            foreach(var p in parts){
                var mesh=new Mesh{name="교실 벽 부속"};mesh.CombineMeshes(p.Value.ToArray());mesh.UploadMeshData(true);
                var obj=FamilySedan.Skin(BuildParent,mesh,TexturedMaterial(null,p.Key));obj.position=origin;
            }
        }
    }
    void Wayfinding(int floor){
        void Panel(Vector3 p,float heading,string forward,string reverse){
            var q=Quaternion.Euler(0,heading,0);
            var c=ColorPart("복도 양면 길안내",p,new Vector3(2.52f,.37f,.093f),navy);
            c.rotation=q;
            foreach(int sign in new[]{-1,1}){
                var bar=ColorPart("안내판 매달림봉",p+q*new Vector3(sign*.863f,.297f,0),new Vector3(.028f,.27f,.028f),navy);
                bar.rotation=q;
                var strip=ColorPart("안내판 층색",p+q*new Vector3(0,-.159f,sign*.053f),new Vector3(2.48f,.033f,.012f),floor%2==0?honey:sea);
                strip.rotation=q;
                Words((floor+1)+"F     "+(sign<0?forward:reverse),p+q*new Vector3(0,.025f,sign*.055f),.031f,true);
                School.transform.GetChild(School.transform.childCount-1).rotation=q*Quaternion.Euler(0,sign<0?0:180,0);
            }
        }
        Panel(P(-37.6f,floor,0)+Vector3.up*2.72f,90,"중앙 계단  ·  동관","서쪽 계단  ↑");
        Panel(P(37.6f,floor,0)+Vector3.up*2.72f,90,"동쪽 계단  ↑","중앙 계단  ·  서관");
        Panel(P(0,floor,-2.82f)+Vector3.up*2.72f,0,"서관     |     동관","중앙 계단  ↑");
    }
    void TeachingWall(Vector3 board,int variant){
        var g=new TrimSet(board);
        void Bar(float x,float y,float z,float w,float h,float d,Color c,float rot=0)=>g.Bar(new Vector3(x,y,z),new Vector3(w,h,d),c,rot);
        var tan=new Color(.68f,.62f,.51f);
        // Timetable board and lined paper next to the blackboard.
        Bar(-3.76f,1.67f,-.035f,1.42f,1.14f,.055f,tan);
        Bar(-3.76f,1.67f,-.071f,1.35f,1.07f,.025f,sea);
        for(int col=0;col<2;col++){
            float x=-4.066f+.615f*col;
            Bar(x,1.636f,-.088f,.508f,.728f,.012f,chalkWhite);
            Bar(x,1.976f,-.101f,.044f,.023f,.014f,berry);
            Words(col==0?"시간표":"청소 당번",board+new Vector3(x,1.889f,-.102f),.014f);
            for(int j=0;j<8;j++)Bar(x,1.809f-j*.064f,-.097f,.428f,.005f,.004f,navy);
            for(int j=0;j<5;j++)Bar(x-.214f+j*.107f,1.585f,-.097f,.004f,.451f,.004f,navy);
        }
        // Analogue wall clock, hands, minute marks.
        var clock=board+new Vector3(0,2.692f,-.068f);
        for(int j=0;j<2;j++){
            float r=j==0?.467f:.424f;
            var disk=Shape("교실 벽시계",PrimitiveType.Cylinder,clock+Vector3.back*(j*.042f),new Vector3(r,.024f,r),j==0?navy:chalkWhite);
            disk.rotation=Quaternion.Euler(90,0,0);
        }
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            Bar(Mathf.Sin(a)*.175f,2.692f+Mathf.Cos(a)*.175f,-.14f,.01f,.037f,.005f,navy,-30*i);
        }
        Bar(-.048f,2.72f,-.145f,.115f,.014f,.005f,navy,-30);
        Bar(.054f,2.749f,-.151f,.155f,.009f,.005f,navy,46);
        Bar(.035f,2.637f,-.155f,.15f,.005f,.005f,berry,-59);
        Bar(3.83f,2.56f,-.075f,.414f,.538f,.11f,chalkWhite);
        for(int j=0;j<14;j++)Bar(3.83f,2.713f-j*.025f,-.134f,.329f,.011f,.008f,navy);
        // Chalk axes and y=(x-2)^2+1 in graph coordinates.
        Bar(1.772f,1.24f,-.079f,1.44f,.009f,.006f,chalkWhite);
        Bar(1.345f,1.66f,-.079f,.009f,1,.006f,chalkWhite);
        for(int j=0;j<6;j++)Bar(1.345f+.187f*j,1.24f,-.08f,.01f,.04f,.006f,chalkWhite);
        Vector2 Plot(float t)=>new Vector2(1.345f+.187f*t,1.24f+.104f*((t-2)*(t-2)+1));
        for(int j=0;j<28;j++){
            var a=Plot(j*.2f-.8f);var b=Plot((j+1)*.2f-.8f);
            var v=b-a;var mid=(b+a)*.5f;
            Bar(mid.x,mid.y,-.082f,v.magnitude+.002f,.014f,.004f,new Color(.95f,.86f,.50f),Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg);
        }
        Bar(1.719f,1.344f,-.087f,.044f,.044f,.005f,chalkWhite);
        for(int j=0;j<4;j++)Bar(-.34f+j*.18f,1.008f,-.126f,.111f,.018f,.024f,j==1?berry:chalkWhite);
        Bar(-1.95f,2.664f,-.12f,1.91f,.109f,.227f,tan);
        Bar(1.95f,2.664f,-.12f,1.91f,.109f,.227f,tan);
        for(int side=-1;side<=1;side+=2)Bar(side*1.95f,2.601f,-.145f,1.82f,.026f,.175f,chalkWhite);
        g.Build();
    }
    void Blinds(Vector3 center,float span,int index){
        var trim=new TrimSet(center);
        var tone=new Color(.721f,.738f,.689f);
        trim.Bar(new Vector3(0,2.66f,-.31f),new Vector3(span+.09f,.071f,.084f),navy);
        int count=3+(index%4);
        for(int j=0;j<count;j++)trim.Bar(new Vector3(0,2.602f-j*.062f,-.31f),new Vector3(span,.053f,.055f),tone);
        for(int i=-1;i<=1;i+=2)trim.Bar(new Vector3(i*span*.376f,2.636f-count*.031f,-.339f),new Vector3(.011f,count*.062f,.009f),navy);
        trim.Build();
    }
}
}