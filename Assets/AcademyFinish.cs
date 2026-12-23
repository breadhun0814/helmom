using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class AcademyFinish {
    static readonly Color ink=new Color(.116f,.192f,.199f),bronze=new Color(.63f,.478f,.26f),paper=new Color(.906f,.886f,.825f);
    static void Label(string content, Vector3 p, float h, float angle,Color col){
        var text=new GameObject(content).AddComponent<TextMesh>();
        if(BuildParent!=null)text.transform.SetParent(BuildParent,false);
        text.transform.SetPositionAndRotation(p,Quaternion.Euler(0,angle,0));
        text.font=KoreanFont;text.fontSize=64;text.anchor=TextAnchor.MiddleCenter;
        text.alignment=TextAlignment.Center;text.characterSize=h/6.4f;
        text.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
        text.text=content;text.color=col;
    }
    internal static void SideDoor(string name,int side,float z){
        float x=side<0?109.95f:116.45f;
        var p=new Vector3(x,0,z);
        var root=new GameObject(name+" 미닫이문").transform;root.position=p;
        if(BuildParent!=null)root.SetParent(BuildParent,true);
        void Slat(string label,float y,float u,float d,float h,float w,Color col,bool timber=false){
            var item=Box(label,p+new Vector3(0,y,u),new Vector3(d,h,w),col);
            if(timber)StoryMaterials.Apply(item,1);
            item.SetParent(root,true);
        }
        Slat("하부 합판",.50f,0,.044f,.98f,1.154f,paper,true);
        Slat("유리문 상인방",1.921f,0,.05f,.196f,1.154f,paper,true);
        Slat("상부 유리",1.406f,0,.018f,.846f,.886f,paper);
        root.GetChild(2).GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
        for(int s=-1;s<=1;s+=2){
            Slat("문틀",1.406f,s*.503f,.051f,.84f,.14f,paper,true);
            Slat("창 테두리",1.406f,s*.427f,.055f,.835f,.023f,ink);
            Slat("유리 안전띠",1.345f+s*.029f,0,.022f,.012f,.865f,paper);
            Slat("문 상하단 마감",1.406f+s*.41f,0,.056f,.025f,.854f,ink);
            var item=Box("매입형 손잡이",p+new Vector3(.029f*s,1.088f,-.504f),new Vector3(.011f,.214f,.064f),ink);
            item.SetParent(root,true);
        }
        root.gameObject.AddComponent<SlidingLeaf>().StartAt(p,1.18f,true);
        foreach(int s in new[]{-1,1}){
            var header=p+new Vector3(s*.095f,2.34f,0);
            Box("호실 안내",header,new Vector3(.036f,.346f,1.268f),ink);
            Label(s==side?"복 도":name,header+new Vector3(.021f*s,0,0),.147f,-90*s,paper);
        }
    }
    internal static void Lobby(){
        var c=StorySet.DeskContact+new Vector3(0,-.03f,.6f);
        void Desk(string n,float x,float y,float z,float w,float h,float d,Color color,int layer=0){
            Box(n,c+new Vector3(x,y,z),new Vector3(w,h,d),color,layer);
        }
        Desk("데스크 하부",0,.427f,-.049f,1.37f,.847f,.431f,ink,8);
        Desk("발끝막이",0,.052f,-.267f,1.372f,.088f,.024f,bronze);
        Desk("접수대 상단 띠",0,.81f,-.272f,1.375f,.011f,.014f,bronze);
        for(int j=0;j<15;j++)Desk("목제 루버",-.642f+.031f*j,.45f,-.278f,.019f,.694f,.025f,bronze);
        Label("은하  수학학원",c+new Vector3(.2f,.519f,-.285f),.094f,0,paper);
        Label("수강 상담    ·    출결",c+new Vector3(.2f,.377f,-.285f),.057f,0,paper);
        Desk("모니터 받침",-.517f,.929f,.142f,.235f,.024f,.161f,ink);
        Desk("모니터 암",-.517f,1.035f,.155f,.045f,.222f,.047f,ink);
        Desk("상담 모니터",-.517f,1.224f,.142f,.426f,.273f,.053f,ink);
        Desk("상담 프로그램",-.517f,1.224f,.17f,.404f,.249f,.006f,new Color(.574f,.68f,.732f));
        Desk("전화 수화기",.25f,1.022f,-.012f,.248f,.039f,.051f,ink);
        foreach(float s in new[]{-.103f,.103f})Desk("수화부",.25f+s,1.001f,-.012f,.055f,.058f,.066f,ink);
        for(int i=0;i<12;i++)Desk("버튼",.215f+.03f*(i%3),.984f,-.097f+.02f*(i/3),.02f,.011f,.013f,paper);
        SceneProps.Put("potted-pilea-plant",c+new Vector3(.542f,.917f,.059f),.302f,25);
        SceneProps.Put("office-water-cooler",new Vector3(110.482f,0,3.757f),1.304f,129,true);
        SceneProps.Put("fire-extinguisher",new Vector3(115.98f,0,-4.42f),.57f,170);
        SceneProps.Put("office-photocopier",new Vector3(115.817f,0,-3.212f),1.126f,-111,true);
        SceneProps.Put("modern-gray-sofa",new Vector3(110.589f,0,1.393f),.806f,90,true);
        Box("강의 시간표",new Vector3(116.336f,1.63f,-1.351f),new Vector3(.058f,1.081f,2.17f),ink);
        Label("은하 수학    /    주간 시간표",new Vector3(116.3f,2.015f,-1.351f),.116f,90,paper);
        string[] subject={"중 1   기본","중 2   심화","중 3   수학"};
        for(int i=0;i<3;i++){
            var p=new Vector3(116.298f,1.51f,-2.018f+i*.667f);
            Box("강의 안내지",p,new Vector3(.013f,.656f,.58f),paper);
            Label(subject[i]+"\n\n"+(15+i)+ "시  00분\n\n"+(1+i)+"강의실",p+Vector3.left*.009f,.079f,90,ink);
        }
    }
}
}