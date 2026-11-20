using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class EntranceDetails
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
            Frame(name,floor,1.19f,false);
            foreach(int side in new[]{-1,1})
            {
                Box("목재 문 가장자리",floor+Point(side*.452f,0,1.005f),Point(.244f,.060f,2f),wood);
                Box("상하 문짝 가로대",floor+Point(0,0,1.005f+side*.873f),Point(.71f,.060f,.262f),wood);
            }
            Box("문짝 하부 목재",floor+Point(0,0,.62f),Point(.714f,.060f,1.12f),wood);
            GlassPanel("강의실 도어 관찰창",floor+Point(0,0,1.46f),Point(.697f,.026f,.59f));
            Box("문 유리 고정 몰딩",floor+Point(0,.035f,1.16f),Point(.70f,.024f,.04f),trim);
            foreach(int face in new[]{-1,1})
            {
                DetailModels.Tube("레버 손잡이",floor+Point(.42f,face*.092f,.97f),
                    floor+Point(.25f,face*.092f,.97f),.024f,trim);
                Box("레버 장착 로제트",floor+Point(.42f,face*.041f,.97f),Point(.055f,.023f,.075f),trim);
            }
            for(int hinge=0;hinge<3;hinge++)
                DetailModels.Tube("문틀 경첩",floor+Point(-.555f,.039f,.24f+hinge*.73f),
                    floor+Point(-.555f,.039f,.33f+hinge*.73f),.032f,trim);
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
            if(automatic)
                Box("출입 감지 센서",Offset(0,-.096f,height-.046f),Size(.22f,.035f,.063f),Color.black);
        }

        internal static void Sliding(string name,Vector3 floor,float width,bool animate=false)
        {
            Frame(name,floor,width,true);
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
                    Part("양개 문 알루미늄 가로살",x,0,1.08f+edge*1.05f,width*.5f-.022f,.058f,.063f,frame);
                }
                Part("유리 시인성 띠",x,.021f,1.035f,width*.5f-.076f,.006f,.044f,trim);
                Part("미닫이 바닥 가이드",x,0,.03f,width*.5f-.052f,.083f,.045f,trim);
                if(animate) leaf.gameObject.AddComponent<SlidingLeaf>().StartAt(floor,side*(width*.5f-.11f));
            }
        }
    }

    internal sealed class SlidingLeaf : MonoBehaviour
    {
        Vector3 closed;
        float travel;
        internal void StartAt(Vector3 origin,float distance){closed=origin;travel=distance;}
        void Update()
        {
            var eye=Camera.main;
            bool close=eye!=null&&Mathf.Abs(eye.transform.position.x-closed.x)<1.45f&&
                Mathf.Abs(eye.transform.position.z-closed.z)<1.52f&&Mathf.Abs(eye.transform.position.y-closed.y)<2.5f;
            var target=closed+Vector3.right*(close?travel:0);
            transform.position=Vector3.MoveTowards(transform.position,target,Time.deltaTime*1.6f);
        }
    }
}
