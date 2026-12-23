using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static partial class EntranceDetails
    {
        static readonly Color frame=new Color(.23f,.25f,.26f),trim=new Color(.50f,.52f,.52f);
        static readonly Color wood=new Color(.55f,.41f,.29f);
        static Material glass;

        internal static Material Glass
        {
            get
            {
                if(glass!=null) return glass;
                glass=new Material(Resources.Load<Shader>("SchoolGlass")){color=new Color(.61f,.75f,.78f,.10f)};
                glass.renderQueue=3000;
                return glass;
            }
        }

        internal static void GlassPanel(string name,Vector3 position,Vector3 size)
        {
            Box(name,position,size,Color.white).GetComponent<MeshRenderer>().sharedMaterial=Glass;
        }

        internal static void Wooden(string name,Vector3 floor)
        {
            if(name=="엘리베이터"){Lift(floor);return;}
            ClassroomDoor(name,floor);
        }

        internal static void Frame(string name,Vector3 floor,float width,bool automatic,bool sideWall=false)
        {
            Vector3 Offset(float x,float z,float y)=>floor+(sideWall?Point(z,x,y):Point(x,z,y));
            Vector3 Size(float x,float z,float y)=>sideWall?Point(z,x,y):Point(x,z,y);
            float height=automatic?2.22f:2.06f;
            foreach(int side in new[]{-1,1})
                Box(name+" 고정 문틀",Offset(side*(width*.5f+.032f),0,height*.5f),Size(.064f,.15f,height),frame);
            Box(name+" 상부 프레임",Offset(0,0,height),Size(width+.13f,.17f,automatic?.16f:.092f),frame);
            Box(name+" 스테인리스 문턱",Offset(0,0,.012f),Size(width+.095f,.19f,.025f),trim);
            if(automatic&&sideWall)
                Box("출입 감지 센서",Offset(0,-.096f,height-.046f),Size(.22f,.035f,.063f),Color.black);
        }

        internal static void ApartmentDoor(string label,Vector3 at,int side){
            Frame(label,at,1.77f,true,true);
            Passage(label,at,side,label.EndsWith("동"),label.Contains("상가"));
            foreach(int half in new[]{-1,1}){
                var leaf=new GameObject(label+" 공동현관 자동문").transform;
                leaf.SetParent(BuildParent,true);
                leaf.position=at;
                void Part(string name,float x,float y,float z,float w,float h,float d,Color c){
                    var item=Box(name,at+new Vector3(x,y,z+half*.444f),new Vector3(w,h,d),c);
                    item.SetParent(leaf,true);
                    if(name=="공동현관 복층 유리")item.GetComponent<Renderer>().sharedMaterial=Glass;
                }
                Part("공동현관 복층 유리",0,1.094f,0,.041f,2.154f,.846f,new Color(.157f,.249f,.272f));
                Part("유리 띠",0,1,0,.056f,.062f,.856f,trim);
                foreach(int dir in new[]{-1,1}){
                    Part("세로 프레임",0,1.09f,.425f*dir,.072f,2.147f,.04f,frame);
                    Part("상하 프레임",0,1.09f+dir*1.042f,0,.076f,.075f,.874f,frame);
                }
                leaf.gameObject.AddComponent<SlidingLeaf>().StartAt(at,half*.81f,true);
            }
            Box("공동현관 호출기",at+new Vector3(side*.113f,1.276f,1.053f),new Vector3(.091f,.378f,.18f),frame);
            Box("호출기 표시창",at+new Vector3(side*.161f,1.356f,1.053f),new Vector3(.018f,.126f,.153f),new Color(.22f,.68f,.55f));
            for(int n=0;n<4;n++)Box("호출 키패드",at+new Vector3(side*.163f,1.14f+n*.038f,1.053f),new Vector3(.012f,.023f,.134f),trim);
        }
        internal static void Sliding(string name,Vector3 floor,float width,bool animate=true)
        {
            Frame(name,floor,width,true);
            Track(floor,width);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*width*.25f;
                var leaf=new GameObject(name+" 미닫이 문짝").transform;
                leaf.SetParent(BuildParent,false);
                leaf.position=floor;
                Transform Part(string label,float px,float z,float y,float w,float d,float h,Color c)
                {
                    var part=Box(label,floor+Point(px,z,y),Point(w,d,h),c);
                    part.SetParent(leaf,true);
                    return part;
                }
                Part("강화 유리",x,0,1.08f,width*.5f-.061f,.026f,2.04f,Color.white)
                    .GetComponent<MeshRenderer>().sharedMaterial=Glass;
                foreach(int edge in new[]{-1,1})
                {
                    Part("양개 문 알루미늄 세로살",x+edge*(width*.25f-.028f),0,1.08f,.051f,.059f,2.15f,frame);
                    Part("양개 문 알루미늄 가로살",x,0,1.08f+edge*1.05f,width*.5f-.022f,.05f,.063f,frame);
                }
                foreach(float face in new[]{-1f,1f}){
                    Part("안전 띠",x,.015f*face,1.044f,width*.5f-.066f,.003f,.071f,opal);
                    Part("로고 띠",x,.016f*face,1.104f,width*.5f-.066f,.003f,.009f,Accent(name));
                    Part("강화유리 하부 보호판",x,.023f*face,.119f,width*.5f-.061f,.014f,.126f,trim);
                    Part("하부 마감 띠",x,.032f*face,.166f,width*.5f-.067f,.004f,.011f,frame);
                    var badge=Part("방향 표식",side*.137f,.019f*face,1.044f,.113f,.004f,.059f,Accent(name));
                    foreach(int dir in new[]{-1,1})
                        Part("자동문 화살표",side*.14f,.023f*face,1.044f+dir*.009f,.031f,.003f,.008f,opal).rotation=Quaternion.Euler(0,0,-dir*side*37);
                }
                Part("방풍 고무",side*.005f,0,1.092f,.009f,.063f,2.091f,seal);
                Part("미닫이 바닥 가이드",x,0,.03f,width*.5f-.052f,.083f,.045f,trim);
                if(animate) leaf.gameObject.AddComponent<SlidingLeaf>().StartAt(floor,side*(width*.5f-.11f));
            }
        }
    }

    internal sealed class SlidingLeaf : MonoBehaviour
    {
        Vector3 closed;
        float travel;bool lateral;float hold,progress;
#if HELMOM_QA
        internal Vector3 ClosedPoint=>closed;
        internal float Fraction=>Mathf.SmoothStep(0,1,progress);
#endif
        Vector3 previousEye;
        float lastSpeed;
        internal void StartAt(Vector3 origin,float distance,bool alongZ=false){closed=origin;travel=distance;lateral=alongZ;}
        void Update()
        {
            var eye=Camera.main;
            Vector3 distance=eye!=null?eye.transform.position-closed:Vector3.up*10;
            var now=eye!=null?eye.transform.position:previousEye;
            var stride=now-previousEye;
            previousEye=now;
            float longitudinal=lateral?distance.x:distance.z;
            float speed=stride.sqrMagnitude<.64f?Mathf.Clamp(-Mathf.Sign(longitudinal)*(lateral?stride.x:stride.z)/Mathf.Max(.001f,Time.deltaTime),0,7):0;
            lastSpeed=Mathf.Max(speed,lastSpeed-Time.deltaTime*17);
            float trigger=Mathf.Max(1.838f,.46f+lastSpeed*.409f);
            bool close=Mathf.Abs(lateral?distance.z:distance.x)<1.28f&&
                Mathf.Abs(lateral?distance.x:distance.z)<trigger&&Mathf.Abs(distance.y)<2.5f;
            if(close)hold=.605f;else hold=Mathf.Max(0,hold-Time.deltaTime);
            progress=Mathf.MoveTowards(progress,hold>0?1:0,Time.deltaTime*(hold>0?2.345f:1.45f));
            transform.position=closed+(lateral?Vector3.forward:Vector3.right)*(travel*Mathf.SmoothStep(0,1,progress));
        }
    }
}
