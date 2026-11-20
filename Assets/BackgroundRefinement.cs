using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class BackgroundRefinement {
 internal static void Home(){
  Color enamel=new Color(.82f,.83f,.79f),metal=new Color(.22f,.25f,.24f);
  foreach(var renderer in BuildParent.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="냉장고"){var mat=TexturedMaterial(null,enamel);mat.SetFloat("_Glossiness",.42f);renderer.sharedMaterial=mat;}
  foreach(float x in new[]{1246.1f}){
   Box("냉장실 냉동실 분리선",new Vector3(x,1.39f,3.432f),new Vector3(1.06f,.016f,.012f),metal);
   foreach(float y in new[]{.98f,1.59f})Box("냉장고 세로 손잡이",new Vector3(x+.4f,y,3.4f),new Vector3(.04f,.29f,.045f),metal);
  }
  for(int i=0;i<5;i++){
   float x=1247.06f+i*.51f;StoryMaterials.Apply(Box("주방 수납장 문짝",new Vector3(x,.46f,4.084f),new Vector3(.49f,.77f,.026f),enamel),0);
   DetailModels.Tube("주방 손잡이",new Vector3(x-.12f,.7f,4.05f),new Vector3(x+.12f,.7f,4.05f),.014f,metal);
  }
  var fabric=new Material(StoryMaterials.Surface(3));fabric.SetColor("_Color",new Color(.43f,.47f,.44f));fabric.SetFloat("_Scale",2.8f);
  Transform Cushion(string n,Vector3 p,Vector3 size){var t=Box(n,p,size,enamel);InteriorFinish.Apply(t,2);InteriorFinish.Round(t,.08f);return t;}
  Cushion("거실 패브릭 소파 하부",new Vector3(1248,.26f,-4.18f),new Vector3(2.3f,.32f,.85f));
  foreach(float x in new[]{1247.27f,1248f,1248.73f})Cushion("소파 등받이 쿠션",new Vector3(x,.77f,-4.48f),new Vector3(.7f,.59f,.21f)).rotation=Quaternion.Euler(-7,0,0);
  foreach(float x in new[]{1247.27f,1248f,1248.73f})Cushion("소파 좌방석",new Vector3(x,.47f,-4.15f),new Vector3(.7f,.14f,.68f));
  foreach(float x in new[]{1246.85f,1249.15f})Cushion("소파 팔걸이",new Vector3(x,.55f,-4.18f),new Vector3(.15f,.5f,.88f));
  Cushion("침대 베개",new Vector3(1253,.74f,-4.13f),new Vector3(.7f,.16f,.4f));
  var pillow=Cushion("소파 장식 쿠션",new Vector3(1247.12f,.72f,-4.12f),new Vector3(.36f,.34f,.14f));pillow.rotation=Quaternion.Euler(-12,0,-13);
  InteriorFinish.Furniture("거실 러그",new Vector3(1248,.009f,-3.22f),new Vector3(2.85f,.018f,1.65f),2);
  StoryMaterials.Apply(Box("거실 액자 프레임",new Vector3(1248,1.78f,-4.86f),new Vector3(1.15f,.73f,.035f),metal),1);
  Box("거실 액자 매트",new Vector3(1248,1.78f,-4.832f),new Vector3(1.05f,.63f,.016f),enamel);
  Box("액자 속 추상화",new Vector3(1248,1.78f,-4.819f),new Vector3(.73f,.4f,.007f),new Color(.37f,.43f,.36f));
  var lampTable=Box("소파 옆 협탁",new Vector3(1246.22f,.34f,-4.05f),new Vector3(.48f,.68f,.48f),enamel);StoryMaterials.Apply(lampTable,1);InteriorFinish.Round(lampTable,.025f);
  Shape("협탁 스탠드 받침",PrimitiveType.Cylinder,new Vector3(1246.22f,.7f,-4.05f),new Vector3(.21f,.015f,.21f),metal);
  DetailModels.Tube("협탁 스탠드 기둥",new Vector3(1246.22f,.72f,-4.05f),new Vector3(1246.22f,1.05f,-4.05f),.025f,metal);
  var shade=Shape("패브릭 스탠드 갓",PrimitiveType.Cylinder,new Vector3(1246.22f,1.12f,-4.05f),new Vector3(.28f,.15f,.28f),enamel);InteriorFinish.Apply(shade,2);
  foreach(float x in new[]{1246f,1252f}){
   Box("벽 콘센트 커버",new Vector3(x,.28f,4.84f),new Vector3(.11f,.15f,.02f),enamel);
   foreach(float dx in new[]{-.02f,.02f})Box("콘센트 구멍",new Vector3(x+dx,.28f,4.826f),new Vector3(.009f,.025f,.003f),metal);
  }
  for(int i=0;i<4;i++){
   float x=1247.1f+i*.58f;InteriorFinish.Furniture("주방 상부 수납장",new Vector3(x,1.95f,4.65f),new Vector3(.56f,.75f,.42f),3);
   Box("주방 상부장 손잡이",new Vector3(x,1.64f,4.41f),new Vector3(.2f,.014f,.025f),metal);
  }
  for(int i=0;i<9;i++){
   float x=1247.03f+i*.26f;Box("주방 벽 타일 줄눈",new Vector3(x,1.23f,4.88f),new Vector3(.005f,.58f,.008f),enamel);
  }
  var basin=Box("싱크볼 안쪽",new Vector3(1248.6f,.955f,4.4f),new Vector3(.45f,.012f,.35f),metal);InteriorFinish.Round(basin,.025f);
  foreach(float side in new[]{-1f,1f})for(int fold=0;fold<5;fold++){
   float x=1252+side*1.05f+(fold-2)*.045f;var curtain=Shape("거실 커튼 주름",PrimitiveType.Cylinder,new Vector3(x,1.8f,4.74f),new Vector3(.075f,.92f,.075f),enamel);InteriorFinish.Apply(curtain,2);
  }
  DetailModels.Tube("커튼 봉",new Vector3(1250.65f,2.76f,4.74f),new Vector3(1253.35f,2.76f,4.74f),.023f,metal);
  foreach(var renderer in BuildParent.GetComponentsInChildren<MeshRenderer>()){
   if(renderer.name.Contains("소파")||renderer.name=="침대 베개")continue;
   if(renderer.name=="의자 좌판"||renderer.name=="의자 등받이"){InteriorFinish.Apply(renderer.transform,2);InteriorFinish.Round(renderer.transform,.025f);}
   if(renderer.name.Contains("벽")&&!renderer.name.Contains("콘센트")&&!renderer.name.Contains("타일"))InteriorFinish.Apply(renderer.transform,3);
  }
  InteriorFinish.Lighting(1250,0,0,11,10,true);
 }
}
}
