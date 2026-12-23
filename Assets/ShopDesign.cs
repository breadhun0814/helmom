using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class ShopDesign {
    readonly float x;
    readonly int kind;
    static readonly Color ink=new Color(.092f,.119f,.123f),bone=new Color(.91f,.884f,.808f),brass=new Color(.707f,.504f,.248f),milk=new Color(.94f,.945f,.921f),mint=new Color(.124f,.367f,.322f),metal=new Color(.48f,.525f,.523f);
    static Material glow,opal;
    Color accent=>kind==6?new Color(.396f,.194f,.119f):kind==7?new Color(.075f,.134f,.136f):mint;
    ShopDesign(float center,int type){x=center;kind=type;}
    Transform B(string name,float dx,float h,float z,float w,float height,float depth,Color c,float radius=0){
        var t=Box(name,new Vector3(x+dx,h,z),new Vector3(w,height,depth),c);
        if(radius>0)InteriorFinish.Round(t,radius);
        return t;
    }
    void Oak(Transform p,float size=1.5f)=>StreetFinish.Veneer(p,"oak_veneer_02",size);
    Transform Jar(string name,float dx,float h,float z,float w,float height,Color tint){
        return Shape(name,PrimitiveType.Cylinder,new Vector3(x+dx,h,z),new Vector3(w,height*.5f,w),tint);
    }
    void Print(string text,float dx,float h,float z,float scale,Color c){
        var m=new GameObject("매장 표시 "+text).AddComponent<TextMesh>();
        m.transform.SetParent(BuildParent,false);m.transform.position=new Vector3(x+dx,h,z);
        m.characterSize=scale/6.4f;m.fontSize=64;m.font=KoreanFont;m.anchor=TextAnchor.MiddleCenter;
        m.GetComponent<MeshRenderer>().sharedMaterial=WorldText;m.text=text;m.color=c;
    }
    static Material Lit(bool warm){
        var m=warm?glow:opal;
        if(m!=null)return m;
        m=TexturedMaterial(Texture2D.whiteTexture,Color.white);
        m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",warm?new Color(.86f,.626f,.318f):new Color(.529f,.601f,.628f));
        if(warm)glow=m;else opal=m;
        return m;
    }
    void Pendant(float dx,float z,float y){
        Jar("펜던트 로제트",dx,2.798f,z,.105f,.042f,ink);
        Jar("직조 전선",dx,(2.79f+y+.124f)*.5f,z,.009f,2.79f-y-.124f,ink);
        Jar("전구 소켓",dx,y+.115f,z,.071f,.078f,brass);
        Jar("접힌 금속 갓",dx,y+.048f,z,.221f,.085f,accent);
        Jar("갓 테두리",dx,y,z,.239f,.018f,brass);
        Jar("펜던트 확산 유리",dx,y-.012f,z,.21f,.015f,milk).GetComponent<Renderer>().sharedMaterial=Lit(true);
    }
    void Cup(float dx,float top,float z,bool lid){
        Jar("컵 밑굽",dx,top+.004f,z,.071f,.008f,bone);
        Jar("종이컵",dx,top+.068f,z,.086f,.126f,milk);
        Jar("크라프트 컵홀더",dx,top+.061f,z,.091f,.06f,brass);
        Jar("종이컵 테두리",dx,top+.134f,z,.093f,.009f,bone);
        Jar(lid?"뚜껑":"커피",dx,top+.14f,z,lid?.098f:.079f,lid?.011f:.003f,ink);
        if(lid)Jar("테이크아웃 덮개",dx,top+.151f,z,.089f,.014f,ink);
    }
    void Counter(){
        var face=B("카운터 전면 패널",0,.557f,4.077f,4.912f,.914f,.043f,accent);
        if(kind!=8)Oak(face,1.86f);
        B("카운터 발끝 보호대",0,.058f,4.089f,4.91f,.112f,.022f,ink);
        B("상판 하부 금속 몰딩",0,1.021f,4.053f,4.96f,.029f,.042f,kind==8?metal:brass);
        for(int i=-2;i<=2;i++)B("카운터 패널 줄눈",i*.938f,.55f,4.053f,.009f,.89f,.008f,ink);
        B("카운터 표찰",0,.674f,4.039f,1.67f,.302f,.043f,accent,.013f);
        Print(kind==8?"처방전 접수":kind==6?"은 하 제 과":"모 퉁 이   커 피",0,.676f,4.012f,.155f,milk);
        Print("결제 대기",-1.91f,1.445f,4.459f,.069f,milk);
        B("카드 리더기",-1.466f,1.139f,4.235f,.154f,.081f,.196f,ink,.012f);
        B("리더기 액정",-1.466f,1.183f,4.262f,.115f,.008f,.081f,mint);
        for(int i=0;i<3;i++)B("결제 버튼",-1.507f+.041f*i,1.184f,4.19f,.029f,.01f,.026f,i==2?mint:metal);
        if(kind!=8)for(int s=-1;s<=1;s++)Pendant(s*1.54f,4.36f,2.104f);
        if(kind==7){
            SceneProps.Put("electric-coffee-grinder",new Vector3(x+1.418f,1.10f,4.58f),.494f,192);
            B("에스프레소 머신 받침",.69f,1.123f,4.61f,.903f,.049f,.45f,ink,.018f);
            B("에스프레소 머신 본체",.69f,1.352f,4.744f,.876f,.452f,.192f,metal,.032f);
            B("에스프레소 머신 헤드",.69f,1.491f,4.594f,.902f,.174f,.449f,accent,.022f);
            for(int s=-1;s<=1;s+=2){
                Jar("추출구",.69f+s*.22f,1.374f,4.493f,.127f,.069f,metal);
                B("포터필터 손잡이",.69f+s*.22f,1.365f,4.362f,.034f,.035f,.204f,ink,.011f);
                Cup(.69f+s*.22f,1.148f,4.496f,false);
            }
            B("픽업 쟁반",-.709f,1.11f,4.39f,.754f,.023f,.415f,ink,.009f);
            Cup(-.871f,1.123f,4.331f,true);Cup(-.577f,1.123f,4.45f,true);
        }else if(kind==6){
            for(int i=0;i<2;i++){
                float at=i==0?-.624f:.42f;
                B("포장 선물상자",at,1.192f,4.476f,.716f,.184f,.434f,bone,.012f);
                B("선물 상자 뚜껑",at,1.29f,4.476f,.731f,.045f,.45f,accent);
                B("선물 띠지",at+.14f,1.314f,4.476f,.081f,.006f,.459f,brass);
                B("선물 띠지 앞면",at+.14f,1.21f,4.244f,.081f,.209f,.011f,brass);
            }
            SceneProps.Put("toaster-oven",new Vector3(x+1.39f,1.1f,4.556f),.366f,180);
        }else{
            B("처방전 바구니",-.734f,1.119f,4.41f,.49f,.038f,.36f,mint,.012f);
            B("처방전 용지",-.723f,1.142f,4.4f,.277f,.009f,.209f,milk);
            for(int i=0;i<4;i++){
                float a=.268f+i*.238f;
                B("복약 봉투",a,1.233f,4.54f,.186f,.267f,.088f,bone,.009f);
                B("봉투 인쇄",a,1.244f,4.492f,.182f,.056f,.007f,mint);
                Print("늘봄",a,1.245f,4.484f,.036f,milk);
            }
            B("상담 칸막이",1.458f,1.352f,4.509f,.051f,.507f,.769f,metal,.014f);
        }
    }
    internal static void Checkout(float center,int type)=>new ShopDesign(center,type).Counter();
    internal static void CafeTable(float a,float z,int i){
        var room=new ShopDesign(a,7);
        var top=Box("카페 손님 탁자",new Vector3(a,.712f,z),new Vector3(1.09f,.066f,.77f),bone,8);
        InteriorFinish.Round(top,.022f);room.Oak(top);
        room.Jar("테이블 원형 받침",0,.025f,z,.567f,.051f,ink);
        room.Jar("테이블 지주",0,.361f,z,.087f,.63f,ink);
        room.Pendant(0,z,2.03f);
        foreach(int s in new[]{-1,1})SceneProps.Put("wooden-dining-chair",new Vector3(a+s*.805f,0,z),.864f,-90*s+(i%3-1)*5);
        if(i%2==0)room.Cup(-.211f,.747f,z+.038f,false);
        if(i==3)SceneProps.Put("open-laptop-computer",new Vector3(a,.747f,z),.255f,94);
    }
}
}
