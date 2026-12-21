using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class CarCabin {
 static readonly Color chrome=new Color(.62f,.643f,.648f),stitch=new Color(.433f,.405f,.373f);
 static void SeatFinish(float x){
    foreach(float s in new[]{-1f,1f}){
        float edge=x+s*.222f;
        Part("등받이 옆 볼스터",P(edge,.794f,-.281f),new Vector3(.105f,.642f,.176f),1).rotation=Quaternion.Euler(-11,0,s*4);
        DetailModels.Tube("헤드레스트 높이 조절봉",P(x+s*.088f,1.047f,-.402f),P(x+s*.088f,1.239f,-.422f),.015f,metal);
        DetailModels.Tube("옆선 봉제선",P(edge,.505f,-.131f),P(edge,1.09f,-.253f),.004f,stitch,false);
        DetailModels.Tube("시트 좌판 스티치",P(edge,.51f,-.18f),P(edge,.51f,.199f),.003f,stitch,false);
        Part("좌석 레일",P(edge,.129f,-.096f),new Vector3(.075f,.202f,.685f));
    }
    float inner=x<-.5f?1:-1;
    Part("벨트 버클",P(x+.325f*inner,.475f,-.173f),new Vector3(.054f,.136f,.081f));
    Box("버클 해제 버튼",P(x+.325f*inner,.545f,-.173f),new Vector3(.042f,.012f,.057f),new Color(.56f,.041f,.032f));
    Part("앞좌석 하부 커버",P(x,.193f,-.074f),new Vector3(.595f,.126f,.643f));
    Part("앞좌석 수납 포켓",P(x,.724f,-.453f),new Vector3(.491f,.279f,.051f),1).rotation=Quaternion.Euler(-10,0,0);
 }
 static void TrimCabin(){
    var pearl=new Material(cloth){color=new Color(.88f,.858f,.794f)};
    var soft=new Material(plastic){color=new Color(.294f,.306f,.316f)};
    void Lining(Transform t){t.GetComponent<Renderer>().sharedMaterial=pearl;}
    Lining(BuildParent.Find("승용차 천장 내장재"));
    Part("엔진룸 격벽",P(-.5f,.442f,1.432f),new Vector3(2.18f,.954f,.224f));
    Part("뒷좌석 하부",P(-.5f,.171f,-1.386f),new Vector3(2.186f,.353f,.819f));
    Part("리어 시트",P(-.5f,.369f,-1.348f),new Vector3(2.101f,.211f,.699f),1);
    Part("트렁크 격벽",P(-.5f,.501f,-1.876f),new Vector3(2.226f,1.023f,.307f));
    Part("후면 패키지 트레이",P(-.5f,1.019f,-1.949f),new Vector3(2.188f,.075f,.695f));
    Part("후면 유리 받침",P(-.5f,.956f,-2.197f),new Vector3(2.205f,.165f,.183f));
    var rear=Box("열선 뒷유리",P(-.5f,1.323f,-1.99f),new Vector3(2.182f,.847f,.011f),Color.white);
    rear.GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;rear.rotation=Quaternion.Euler(43,0,0);
    for(int i=0;i<9;i++){
        float y=1.093f+.055f*i;
        Box("후면 유리 열선",P(-.5f,y,-1.972f+(y-1.323f)*.933f),new Vector3(2.109f,.0018f,.0018f),new Color(.319f,.191f,.116f));
    }
    for(int i=-1;i<=1;i++){
        float cx=-.5f+.686f*i;
        Part("뒷좌석 등받이",P(cx,.756f,-1.592f),new Vector3(.678f,.679f,.206f),1).rotation=Quaternion.Euler(-13,0,0);
        Part("뒷좌석 머리 받침",P(cx,1.167f,-1.677f),new Vector3(.385f,.205f,.167f),1);
        foreach(int s in new[]{-1,1}){
            float x=cx+.224f*s;
            DetailModels.Tube("뒷좌석 파이핑",P(x,.483f,-1.423f),P(x,1.04f,-1.554f),.005f,stitch,false);
            Part("좌석 등받이 옆선",P(cx+.286f*s,.74f,-1.543f),new Vector3(.103f,.561f,.189f),1).rotation=Quaternion.Euler(-13,0,0);
        }
    }
    foreach(float s in new[]{-1f,1f}){
        float x=-.5f+1.081f*s;
        Lining(Part("후측면 내장재",P(x,1.225f,-1.684f),new Vector3(.127f,.826f,.462f)));
        var cPost=Part("후방 필러",P(x,1.278f,-1.941f),new Vector3(.133f,.91f,.328f));cPost.rotation=Quaternion.Euler(43,0,0);Lining(cPost);
        EntranceDetails.GlassPanel("뒷문 유리",P(x,1.172f,-1.097f),new Vector3(.013f,.828f,.983f));
        Part("뒷문 팔걸이",P(x-.073f*s,.606f,-1.058f),new Vector3(.153f,.13f,.691f),1);
        Part("뒷문 창턱",P(x,.857f,-1.146f),new Vector3(.138f,.068f,1.14f));
        Part("앞문 창턱",P(x,.857f,.325f),new Vector3(.151f,.069f,1.738f));
        Part("앞문 가죽 패널",P(x-.068f*s,.567f,.206f),new Vector3(.047f,.472f,1.442f),1);
        Part("앞문 몰딩",P(x-.103f*s,.81f,.198f),new Vector3(.033f,.039f,1.445f),2);
        Part("도어 캐치 홈",P(x-.108f*s,.765f,.417f),new Vector3(.022f,.083f,.245f));
        DetailModels.Tube("크롬 도어 캐치",P(x-.137f*s,.768f,.338f),P(x-.152f*s,.793f,.488f),.019f,chrome);
        Part("스위치 패널",P(x-.124f*s,.731f,.174f),new Vector3(.073f,.028f,.239f));
        for(int j=0;j<3;j++)Part("유리창 버튼",P(x-.125f*s,.752f,.111f+j*.061f),new Vector3(.045f,.021f,.043f)).GetComponent<Renderer>().sharedMaterial=soft;
        var pillar=Part("전방 필러",P(x,1.256f,1.168f),new Vector3(.125f,.982f,.139f));pillar.rotation=Quaternion.Euler(-38,0,0);Lining(pillar);
        Lining(Part("안전벨트 높이 조절 장치",P(x-.061f*s,1.328f,-.617f),new Vector3(.057f,.165f,.112f)));
        Part("안전띠",P(x-.09f*s,.886f,-.596f),new Vector3(.013f,.964f,.05f),1);
        Lining(Part("손잡이",P(x-.15f*s,1.532f,.061f),new Vector3(.038f,.032f,.275f)));
        foreach(float a in new[]{-.06f,.18f})Lining(Part("손잡이 고정부",P(x-.15f*s,1.577f,a),new Vector3(.055f,.093f,.041f)));
        Lining(Part("선바이저",P(-.5f+s*.536f,1.584f,.748f),new Vector3(.641f,.051f,.314f)));
        var mirror=Part("외부 미러",P(x+.166f*s,.999f,.76f),new Vector3(.316f,.167f,.114f));
        mirror.rotation=Quaternion.Euler(0,27*s,0);
        var lens=Box("외부 미러 렌즈",mirror.position-mirror.forward*.061f,new Vector3(.274f,.125f,.013f),new Color(.41f,.489f,.497f));
        lens.rotation=mirror.rotation;InteriorFinish.Round(lens,.006f);
        CabinMirror.Attach(lens,(int)s,new Vector2(.257f,.111f));
    }
    Instruments();
    Part("룸미러 고정대",P(-.5f,1.496f,1.013f),new Vector3(.044f,.124f,.048f));
    var rearGlass=Box("후사경",P(-.5f,1.44f,.946f),new Vector3(.24f,.059f,.012f),new Color(.343f,.408f,.422f));
    CabinMirror.Attach(rearGlass,0,new Vector2(.234f,.054f));
    Lining(Part("맵 램프 하우징",P(-.5f,1.576f,.552f),new Vector3(.241f,.083f,.329f)));
    foreach(float c in new[]{-.566f,-.434f})Box("독서등 커버",P(c,1.532f,.547f),new Vector3(.082f,.014f,.14f),chrome);

 }
}
}