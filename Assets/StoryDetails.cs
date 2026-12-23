using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class StorySet {
    internal static Vector3 FriendSeat=>SchoolSeat+new Vector3(1.65f,0,1.8f);
    Transform invitation,notebook,phoneGrip,carPapers;
    float beatTime;
    static readonly Color ink=new Color(.058f,.127f,.183f),cream=new Color(.96f,.941f,.876f),
        teal=new Color(.099f,.365f,.35f),brass=new Color(.757f,.567f,.266f);
    static Transform Group(string name,Vector3 pos){
        var t=new GameObject(name).transform;t.SetParent(BuildParent,false);t.position=pos;return t;
    }
    static Transform Piece(Transform root,string name,float x,float y,float z,float w,float h,float d,Color tone){
        var item=Box(name,root.position+new Vector3(x,y,z),new Vector3(w,h,d),tone);
        item.SetParent(root,true);return item;
    }
    static void Ink(Transform root,string text,float x,float y,float z,float width,float depth,Color tone){
        var t=new GameObject(text.Split('\n')[0]).AddComponent<TextMesh>();
        t.transform.SetParent(root,false);t.transform.localPosition=new Vector3(x,y,z);
        t.transform.localRotation=Quaternion.Euler(90,0,0);t.font=KoreanFont;t.fontSize=72;
        t.characterSize=.004f;t.lineSpacing=1.06f;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;
        t.color=tone;t.text=text;var r=t.GetComponent<MeshRenderer>();r.sharedMaterial=WorldText;
        t.transform.localScale*=Mathf.Min(width/Mathf.Max(.0001f,r.bounds.size.x),depth/Mathf.Max(.0001f,r.bounds.size.z));
    }
    void SchoolPieces(){
        notebook=Group("민재의 거꾸로 펼친 공책",FriendSeat+new Vector3(0,.755f,.5f));
        Piece(notebook,"남색 표지",0,0,0,.341f,.004f,.239f,ink);
        for(int side=-1;side<=1;side+=2){
            Piece(notebook,"공책 속지",side*.083f,.006f,0,.161f,.009f,.23f,cream);
            for(int n=0;n<9;n++)Piece(notebook,"줄",side*.083f,.011f,n*.02f-.075f,.139f,.0003f,.00074f,new Color(.55f,.65f,.72f));
        }
        Ink(notebook,"진로 활동   3학년 1반",-.083f,.0117f,.089f,.13f,.018f,ink);
        invitation=Group("민재의 초대장",SchoolSeat+new Vector3(.251f,.755f,.483f));
        Piece(invitation,"접은 모조지",0,0,0,.161f,.003f,.12f,new Color(.95f,.824f,.617f));
        Piece(invitation,"인쇄선",0,.0019f,.035f,.143f,.0003f,.002f,teal);
        Ink(invitation,"민재 생일에 초대합니다",0,.0022f,.047f,.136f,.014f,ink);
        Ink(invitation,"화요일  5 : 30\n은하분식",-.019f,.0023f,-.007f,.085f,.052f,ink);
        for(int i=-1;i<=1;i+=2)Piece(invitation,"삐뚤빼뚤한 의자 다리",.05f+i*.012f,.002f,-.02f,.0019f,.0006f,.028f,ink).Rotate(0,i*6,0);
        Piece(invitation,"의자 등받이",.038f,.002f,.006f,.002f,.0006f,.034f,ink).Rotate(0,4,0);
        Piece(invitation,"의자 좌판",.05f,.0021f,-.007f,.031f,.0006f,.002f,ink).Rotate(0,-4,0);
        invitation.localRotation=Quaternion.Euler(0,8,0);
        invitation.gameObject.SetActive(false);
    }
    void CarPieces(){
        carPapers=Group("월요일 조수석",CarSeat+new Vector3(-.003f,1.026f,1.282f));
        Piece(carPapers,"진학 안내문 접지",0,0,0,.201f,.004f,.276f,cream);
        Piece(carPapers,"안내문 머리말",0,.0023f,.107f,.201f,.0005f,.053f,teal);
        Ink(carPapers,"중3 의대 준비반",0,.0029f,.108f,.166f,.024f,cream);
        Ink(carPapers,"진학 상담 예약 안내\n이도윤 학생   ·   다음 주 화요일",0,.0031f,.048f,.163f,.048f,ink);
        for(int i=0;i<4;i++)Piece(carPapers,"세부 일정",0,.0024f,.007f-i*.01f,.16f-.009f*i,.0005f,.0022f,ink);
        var fruit=Group("껍질을 깎은 사과",CarSeat+new Vector3(-.51f,.621f,.268f));
        fruit.SetParent(carPapers,true);
        var rim=new Color(.671f,.794f,.78f);
        Piece(fruit,"반찬통 밑판",0,0,0,.178f,.007f,.136f,rim);
        foreach(int i in new[]{-1,1}){
            Piece(fruit,"용기 옆면",i*.087f,.024f,0,.005f,.05f,.135f,rim);
            Piece(fruit,"용기 가장자리",0,.024f,i*.066f,.175f,.05f,.004f,rim);
            Piece(fruit,"잠금 탭",0,.031f,i*.07f,.057f,.025f,.007f,teal);
        }
        for(int i=0;i<4;i++){
            var p=fruit.position+new Vector3(-.059f+i*.039f,.032f,.002f*Mathf.Sin(i));
            var wedge=Shape("사과 조각",PrimitiveType.Sphere,p,new Vector3(.041f,.058f,.112f),new Color(.969f,.885f,.636f-i*.013f));
            wedge.SetParent(fruit,true);wedge.rotation=Quaternion.Euler(i*3,4,i*5+12);
        }
    }
    void ReceptionPhone(){
        var phone=Group("학원 내선 전화",DeskContact+new Vector3(.272f,.916f,.56f));
        Piece(phone,"전화기 받침",0,.021f,0,.219f,.042f,.178f,ink);
        Piece(phone,"액정 테두리",.034f,.043f,.057f,.128f,.007f,.042f,Color.black);
        Piece(phone,"내선 표시",.034f,.047f,.057f,.117f,.002f,.034f,new Color(.466f,.613f,.49f));
        Ink(phone,"내선   101",.034f,.049f,.057f,.082f,.019f,ink);
        for(int i=0;i<12;i++){
            float x=.034f+(i%3-1)*.034f,z=.016f-(i/3)*.026f;
            Piece(phone,"키패드",x,.047f,z,.028f,.009f,.021f,i==11?teal:cream);
            Ink(phone,i<9?(i+1).ToString():i==9?"*":i==10?"0":"#",x,.052f,z,.016f,.015f,ink);
        }
        phoneGrip=Group("직원 수화기",phone.position+new Vector3(-.071f,.068f,0));
        var shell=new Color(.20f,.242f,.269f);
        Piece(phoneGrip,"손잡이",0,.009f,0,.035f,.025f,.162f,shell);
        foreach(int s in new[]{-1,1}){
            var t=Shape("수화기 캡",PrimitiveType.Sphere,phoneGrip.position+Vector3.forward*.076f*s,new Vector3(.064f,.051f,.063f),shell);
            t.SetParent(phoneGrip,true);
        }
        phoneGrip.SetParent(phone,true);
    }
    internal void Act(string stage,int beat,Actor friend,AudioClip chalk){
        float t=Time.time-beatTime;
        float Ease(float delay,float duration)=>Mathf.SmoothStep(0,1,Mathf.Clamp01((t-delay)/duration));
        if(stage=="School"){
            float seconds=beat<2?0:beat>2?4:t;
            float fall=Mathf.Clamp01(seconds/.467f);
            if(fall>=1&&chalkStart<0){
                chalkStart=Time.time;
                if(chalk!=null)AudioSource.PlayClipAtPoint(chalk,Teacher.Root.position,PauseMenu.EffectsVolume);
            }
            classroomChalk.position=new Vector3(1199.75f,1.1f-1.092f*fall*fall+.044f*Mathf.Max(0,Mathf.Sin((seconds-.467f)*24))*Mathf.Clamp01((.61f-seconds)*9)*fall,4.7f-.15f*fall);
            classroomChalk.rotation=Quaternion.Euler(90*fall,0,45*fall);
            float wake=beat<2?0:beat==2?Ease(.46f,.24f):1;
            friend.SchoolLean((1-wake)*(23+Mathf.Sin(Time.time*2.3f)*3),beat>=3?-78*(beat==3?Ease(0,.4f):1):0);
            float flip=beat==2?Ease(.54f,.22f)*(1-Ease(1.38f,.51f)):0;
            notebook.localRotation=Quaternion.Euler(-42*flip,180,0);
            notebook.position=FriendSeat+new Vector3(0,.755f+flip*.184f,.50f-.15f*flip);
            invitation.gameObject.SetActive(beat>=8);
            if(beat>=8)invitation.position=SchoolSeat+new Vector3(.251f+(beat==8?.103f*(1-Ease(0,.37f)):0),.755f,.483f);
        }
        if(stage=="DeskTalk"){
            float reach=beat==3?Ease(0,.28f):beat>3&&beat<8?1:0;
            phoneGrip.localPosition=new Vector3(-.071f,.068f,.0f)+new Vector3(0,.013f,-.051f)*reach;
            phoneGrip.localRotation=Quaternion.identity;
        }
    }
}
}