using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class CarCabin {
 static Material plastic,cloth,wood,seatHide,dashHide,walnut;
 static void Surface(Transform part,string source,float scale,Color tint,ref Material cached){
    StreetFinish.Veneer(part,source,scale);
    var r=part.GetComponent<Renderer>();
    if(cached==null){
        cached=new Material(r.sharedMaterial){color=tint};
        cached.SetFloat("_BumpScale",source=="leather_white"?.417f:.205f);
        cached.SetFloat("_GlossMapScale",.92f);
    }
    r.sharedMaterial=cached;
 }
 static readonly Color dark=new Color(.153f,.166f,.184f),metal=new Color(.43f,.47f,.48f);
 static Vector3 P(float x,float y,float z)=>new Vector3(1300+x,y,z);
 static Transform Part(string n,Vector3 p,Vector3 size,int material=0){var t=Box(n,p,size,dark);t.GetComponent<Renderer>().sharedMaterial=material==1?cloth:material==2?wood:plastic;InteriorFinish.Round(t,.035f);
    if(material==1 && !n.Contains("천장")&&!n.Contains("카펫")&&!n.Contains("매트"))
        Surface(t,"leather_white",.472f,new Color(.408f,.367f,.338f),ref seatHide);
    else if(material==2) Surface(t,"oak_veneer_02",.796f,new Color(.463f,.363f,.283f),ref walnut);
    else if(n.Contains("대시보드 상부")||n.Contains("도어 하부")||n.Contains("글로브박스"))
        Surface(t,"leather_white",.268f,new Color(.204f,.222f,.237f),ref dashHide);
    return t;}
 internal static void Build(){
  plastic=new Material(InteriorFinish.Material(3));plastic.SetColor("_Color",dark);plastic.SetFloat("_Scale",8);plastic.SetFloat("_Glossiness",.28f);
  cloth=new Material(InteriorFinish.Material(2));cloth.SetColor("_Color",new Color(.41f,.415f,.399f));cloth.SetFloat("_Scale",8);cloth.SetFloat("_Glossiness",.12f);
  wood=new Material(SchoolMaterials.Get(1));wood.SetColor("_Color",new Color(.24f,.17f,.12f));wood.SetFloat("_Scale",2);wood.SetFloat("_Glossiness",.6f);
  Surroundings();
  Part("승용차 실내 바닥",P(-.5f,-.1f,-.25f),new Vector3(2.22f,.2f,3.64f),1);
  var roof=Part("승용차 천장 내장재",P(-.5f,1.65f,-.354f),new Vector3(2.25f,.09f,2.76f),1);
  foreach(float x in new[]{-1.02f,0f}){
   Part("성형 좌석 방석",P(x,.34f,-.07f),new Vector3(.62f,.22f,.69f),1);
   var back=Part("좌석 등받이",P(x,.78f,-.346f),new Vector3(.62f,.76f,.17f),1);back.rotation=Quaternion.Euler(-10,0,0);
   Part("좌석 헤드레스트",P(x,1.23f,-.424f),new Vector3(.36f,.24f,.15f),1);
   foreach(float side in new[]{-.23f,.23f})Part("좌석 사이드 볼스터",P(x+side,.44f,-.07f),new Vector3(.12f,.14f,.62f),1);
   SeatFinish(x);
   if(x==0)Part("발밑 카펫 매트",P(x,.015f,.58f),new Vector3(.64f,.018f,.75f),1);
   else Footwell(x);
  }
  Part("대시보드 상부 성형 패드",P(-.5f,.9f,1.31f),new Vector3(2.12f,.24f,.49f));
  Part("대시보드 하부",P(-.5f,.65f,1.36f),new Vector3(2.08f,.31f,.38f));
  Part("대시보드 우드 트림",P(-.5f,.82f,1.045f),new Vector3(2.03f,.06f,.032f),2);
  Part("조수석 글로브박스",P(.01f,.64f,1.15f),new Vector3(.75f,.25f,.06f));
  Box("글로브박스 손잡이",P(.01f,.72f,1.11f),new Vector3(.14f,.025f,.02f),metal);
  foreach(float x in new[]{-1.34f,-.76f,-.26f,.28f}){
   Box("대시보드 송풍구",P(x,.94f,1.047f),new Vector3(.18f,.115f,.025f),Color.black);
   for(int rib=0;rib<5;rib++)Box("송풍구 루버",P(x,.9f+rib*.019f,1.025f),new Vector3(.16f,.007f,.012f),metal);
  }
  Part("센터 디스플레이 베젤",P(-.51f,.94f,1.037f),new Vector3(.31f,.22f,.025f));
  Box("센터 디스플레이 화면",P(-.51f,.94f,1.02f),new Vector3(.27f,.175f,.009f),new Color(.08f,.15f,.17f));
  Part("공조 패널",P(-.51f,.71f,1.02f),new Vector3(.34f,.15f,.04f));
  foreach(float x in new[]{-.62f,-.4f}){var knob=Shape("공조 조절 다이얼",PrimitiveType.Cylinder,P(x,.71f,.99f),new Vector3(.05f,.013f,.05f),metal);knob.rotation=Quaternion.Euler(90,0,0);}
  Part("센터 콘솔",P(-.51f,.36f,.36f),new Vector3(.26f,.43f,1.04f));
  Part("센터 콘솔 우드",P(-.51f,.59f,.49f),new Vector3(.25f,.025f,.65f),2);
  DetailModels.Tube("기어 레버",P(-.51f,.59f,.65f),P(-.51f,.76f,.65f),.035f,metal,false);
  Shape("기어 손잡이",PrimitiveType.Sphere,P(-.51f,.78f,.65f),new Vector3(.09f,.07f,.1f),dark);
  foreach(float z in new[]{.25f,.06f})Shape("콘솔 컵홀더",PrimitiveType.Cylinder,P(-.51f,.61f,z),new Vector3(.13f,.009f,.13f),Color.black);
  Wheel();
  TrimCabin();
  for(int i=0;i<66;i++){
    float a=-1.49f+i*.03f;
    DetailModels.Tube("대시보드 봉제선",P(a,1.021f,1.137f),P(a+.019f,1.021f,1.137f),.0019f,stitch,false);
  }
  foreach(float x in new[]{-1.34f,-.76f,-.26f,.28f}){
    Part("송풍구 풍향 조절 탭",P(x,.938f,1.012f),new Vector3(.054f,.018f,.026f));
    Box("송풍구 탭 크롬 포인트",P(x,.938f,.998f),new Vector3(.044f,.004f,.003f),chrome);
  }
  Box("비상등 버튼",P(-.51f,.802f,1.001f),new Vector3(.085f,.036f,.021f),dark);
  var alert=new Color(.891f,.136f,.082f);
  Vector3 a0=P(-.524f,.792f,.989f), a1=P(-.51f,.813f,.989f), a2=P(-.496f,.792f,.989f);
  DetailModels.Tube("비상등 표시",a0,a1,.0024f,alert,false);
  DetailModels.Tube("비상등 표시",a1,a2,.0024f,alert,false);
  DetailModels.Tube("비상등 표시",a2,a0,.0024f,alert,false);
  DriverBelt();
  foreach(float x in new[]{-1.59f,.59f}){
   Part("도어 하부 트림",P(x,.42f,-.33f),new Vector3(.12f,.85f,3.53f));
   Part("도어 팔걸이",P(x+(.5f+x>0?-.065f:.065f),.67f,-.03f),new Vector3(.17f,.11f,.68f),1);
   DetailModels.Tube("도어 레버 손잡이",P(x,.84f,.37f),P(x,.84f,.57f),.025f,metal,false);
   Part("측면 창 상단 프레임",P(x,1.58f,-.354f),new Vector3(.105f,.1f,2.8f));
   DetailModels.Tube("앞유리 A 필러",P(x,1.02f,1.45f),P(x,1.61f,.98f),.065f,dark,false);
   Part("측면 B 필러",P(x,1.18f,-.613f),new Vector3(.151f,.8f,.14f));
   EntranceDetails.GlassPanel("승용차 측면 유리",P(x,1.19f,.209f),new Vector3(.018f,.752f,1.68f));
  }
  var wind=Box("승용차 전면 유리",P(-.5f,1.3f,1.224f),new Vector3(2.155f,.798f,.008f),Color.white);wind.rotation=Quaternion.Euler(-38,0,0);wind.GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
  Part("룸미러",P(-.5f,1.44f,.965f),new Vector3(.26f,.075f,.03f));
  InteriorFinish.Lighting(1299.5f,0,0,4,4,true);
 }
 static void Wheel(){
  Vector3 center=P(-1.02f,.953f,.344f);for(int i=0;i<40;i++){float a=i*Mathf.PI*2/40,b=(i+1)*Mathf.PI*2/40;DetailModels.Tube("스티어링 휠 가죽 림",center+new Vector3(Mathf.Cos(a)*.18f,Mathf.Sin(a)*.18f,0),center+new Vector3(Mathf.Cos(b)*.18f,Mathf.Sin(b)*.18f,0),.027f,dark,false);}
  foreach(float f in new[]{-1f,1f}){
   for(int j=0;j<3;j++){
    var key=Part("핸들 리모컨",center+new Vector3(f*.106f,.015f-.015f*j,-.017f),new Vector3(.044f,.013f,.009f));
    Box("음량 표식",key.position-Vector3.forward*.005f,new Vector3(.008f,.0018f,.001f),metal);
   }
   DetailModels.Tube("조향 레버",center+new Vector3(0,.011f,.115f),center+new Vector3(.194f*f,.048f,.119f),.019f,dark,false);
   DetailModels.Tube("레버 회전부",center+new Vector3(.155f*f,.041f,.118f),center+new Vector3(.218f*f,.05f,.118f),.031f,dark,false);
   for(int j=0;j<3;j++)
    DetailModels.Tube("레버 마디",center+new Vector3((.171f+j*.017f)*f,.044f+j*.002f,.118f),center+new Vector3((.173f+j*.017f)*f,.044f+j*.002f,.118f),.032f,metal);
  }
  for(int i=0;i<15;i++){
    float a=.8f+i*.103f;
    Vector3 Grip(float angle)=>center+new Vector3(Mathf.Cos(angle)*.173f,Mathf.Sin(angle)*.173f,-.0114f);
    DetailModels.Tube("가죽 이음매",Grip(a),Grip(a+.066f),.0015f,stitch,false);
  }
  Shape("스티어링 휠 허브",PrimitiveType.Sphere,center,new Vector3(.16f,.1f,.05f),dark);
  foreach(float a in new[]{0f,Mathf.PI,Mathf.PI*1.5f})DetailModels.Tube("스티어링 휠 스포크",center,center+new Vector3(Mathf.Cos(a)*.165f,Mathf.Sin(a)*.165f,0),.03f,metal,false);
  var badge=Shape("휠 배지",PrimitiveType.Cylinder,center-Vector3.forward*.026f,new Vector3(.045f,.0017f,.029f),metal);
  badge.rotation=Quaternion.Euler(90,0,0);
  var inset=Shape("배지 안쪽",PrimitiveType.Cylinder,center-Vector3.forward*.0278f,new Vector3(.04f,.0011f,.024f),dark);
  inset.rotation=badge.rotation;
  foreach(int i in new[]{-1,1})DetailModels.Tube("기하 문양",center+new Vector3(i*.011f,.005f,-.029f),center+new Vector3(0,-.005f,-.029f),.0029f,metal);
  Box("계기판 렌즈",P(-1.02f,1.03f,1.075f),new Vector3(.4f,.15f,.02f),new Color(.025f,.04f,.04f));
 }
}
}
