using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class CarCabin {
 static Material plastic,cloth,wood;
 static readonly Color dark=new Color(.09f,.105f,.11f),metal=new Color(.43f,.47f,.48f);
 static Vector3 P(float x,float y,float z)=>new Vector3(1300+x,y,z);
 static Transform Part(string n,Vector3 p,Vector3 size,int material=0){var t=Box(n,p,size,dark);t.GetComponent<Renderer>().sharedMaterial=material==1?cloth:material==2?wood:plastic;InteriorFinish.Round(t,.035f);return t;}
 internal static void Build(){
  plastic=new Material(InteriorFinish.Material(3));plastic.SetColor("_Color",dark);plastic.SetFloat("_Scale",8);plastic.SetFloat("_Glossiness",.28f);
  cloth=new Material(InteriorFinish.Material(2));cloth.SetColor("_Color",new Color(.18f,.2f,.21f));cloth.SetFloat("_Scale",8);cloth.SetFloat("_Glossiness",.12f);
  wood=new Material(SchoolMaterials.Get(1));wood.SetColor("_Color",new Color(.24f,.17f,.12f));wood.SetFloat("_Scale",2);wood.SetFloat("_Glossiness",.6f);
  Ground("학교 앞 정차 공간",1300,0,20,22,-.35f,new Color(.4f,.43f,.42f));
  Part("승용차 실내 바닥",P(-.5f,-.1f,0),new Vector3(2.22f,.2f,3.1f),1);
  var roof=Part("승용차 천장 내장재",P(-.5f,1.65f,-.12f),new Vector3(2.25f,.09f,2.9f),1);
  foreach(float x in new[]{-1.02f,0f}){
   Part("성형 좌석 방석",P(x,.34f,-.07f),new Vector3(.62f,.22f,.69f),1);
   var back=Part("좌석 등받이",P(x,.78f,-.42f),new Vector3(.62f,.76f,.17f),1);back.rotation=Quaternion.Euler(-10,0,0);
   Part("좌석 헤드레스트",P(x,1.23f,-.51f),new Vector3(.36f,.24f,.15f),1);
   foreach(float side in new[]{-.23f,.23f})Part("좌석 사이드 볼스터",P(x+side,.44f,-.07f),new Vector3(.12f,.14f,.62f),1);
   Part("발밑 카펫 매트",P(x,.015f,.58f),new Vector3(.64f,.018f,.75f),1);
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
  foreach(float x in new[]{-1.59f,.59f}){
   Part("도어 하부 트림",P(x,.42f,-.02f),new Vector3(.12f,.83f,2.25f));
   Part("도어 팔걸이",P(x+(.5f+x>0?-.065f:.065f),.67f,-.03f),new Vector3(.17f,.11f,.68f),1);
   DetailModels.Tube("도어 레버 손잡이",P(x,.84f,.37f),P(x,.84f,.57f),.025f,metal,false);
   Part("측면 창 상단 프레임",P(x,1.58f,-.02f),new Vector3(.065f,.07f,2.3f));
   DetailModels.Tube("앞유리 A 필러",P(x,1.02f,1.45f),P(x,1.61f,.98f),.065f,dark,false);
   Part("측면 B 필러",P(x,1.18f,-.77f),new Vector3(.08f,.8f,.11f));
   EntranceDetails.GlassPanel("승용차 측면 유리",P(x,1.23f,-.03f),new Vector3(.018f,.61f,1.41f));
  }
  EntranceDetails.GlassPanel("승용차 전면 유리",P(-.5f,1.3f,1.43f),new Vector3(2.05f,.62f,.018f));
  Part("룸미러",P(-.5f,1.44f,1.11f),new Vector3(.26f,.075f,.03f));
  InteriorFinish.Lighting(1299.5f,0,0,4,4,true);
 }
 static void Wheel(){
  Vector3 center=P(-1.02f,.95f,.88f);for(int i=0;i<40;i++){float a=i*Mathf.PI*2/40,b=(i+1)*Mathf.PI*2/40;DetailModels.Tube("스티어링 휠 가죽 림",center+new Vector3(Mathf.Cos(a)*.18f,Mathf.Sin(a)*.18f,0),center+new Vector3(Mathf.Cos(b)*.18f,Mathf.Sin(b)*.18f,0),.027f,dark,false);}
  Shape("스티어링 휠 허브",PrimitiveType.Sphere,center,new Vector3(.16f,.1f,.05f),dark);
  foreach(float a in new[]{0f,Mathf.PI,Mathf.PI*1.5f})DetailModels.Tube("스티어링 휠 스포크",center,center+new Vector3(Mathf.Cos(a)*.165f,Mathf.Sin(a)*.165f,0),.03f,metal,false);
  Box("계기판 렌즈",P(-1.02f,1.03f,1.075f),new Vector3(.4f,.15f,.02f),new Color(.025f,.04f,.04f));
 }
}
}
