using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class AcademyStreetscape {
 static readonly Color metal=new Color(.21f,.25f,.25f),ivory=new Color(.8f,.8f,.74f);
 internal static void Build(){
  foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   var printed=r.GetComponent<TextMesh>();
   if(r.transform.position.z<0&&(r.name=="은하 문방구 간판"||printed?.text=="은하 문방구")){r.enabled=false;continue;}
   if(r.name=="배송 사무실 간판"||printed?.text=="배송 사무실"){r.enabled=false;continue;}
   if(r.name=="문틀"&&Mathf.Abs(r.transform.position.x+9)<.2f)r.sharedMaterial=TexturedMaterial(null,new Color(.08f,.12f,.13f));
   if(r.name=="옆문 유리"&&Mathf.Abs(r.transform.position.x+9)<.2f){r.enabled=false;continue;}
   if(r.transform.position.x<0&&r.transform.position.z<0&&(r.name=="수학 학원 간판"||r.GetComponent<TextMesh>()?.text=="수학 학원")){r.enabled=false;continue;}
   if(r.GetComponent<TextMesh>()!=null)continue;
   if(r.name=="수학 학원"||r.name=="수학 학원 위층 외벽"||r.name=="동쪽 상가"||r.name=="큰길 맞은편 상가")SchoolMaterials.Apply(r.transform,2);
   if(r.name=="옆 건물 창"||r.name=="맞은편 점포 창"||r.name=="대로 상가 창")WindowFrame(r.transform);
  }
  Sign("은하 수학 학원",new Vector3(-10.5f,3.22f,-5.08f),.29f,ivory,new Color(.1f,.24f,.27f),4.4f);
  Sign("중등 수학 · 상담 안내",new Vector3(-10.5f,2.3f,-5.08f),.16f,ivory,metal,3.8f);
  Blade("수학\n학원",new Vector3(-13.12f,3.8f,-5.08f),new Color(.13f,.29f,.32f));
  Sign("은하 문방구",new Vector3(0,2.55f,-1.68f),.25f,ivory,new Color(.34f,.27f,.19f),4.3f);
  Sign("배송 사무실",new Vector3(0,2.45f,5.10f),.24f,ivory,metal,3.3f);
  foreach(float x in new[]{-1.1f,1.1f})DetailModels.Tube("배송 사무실 간판 고정대",new Vector3(x,1.93f,5.18f),new Vector3(x,2.65f,5.18f),.035f,metal);
  foreach(float x in new[]{-12.9f,-8.1f}){
   DetailModels.Tube("학원 외벽 빗물 홈통",new Vector3(x,.1f,-4.82f),new Vector3(x,5.62f,-4.82f),.055f,metal);
   foreach(float y in new[]{.7f,2.8f,4.8f})Box("홈통 벽 고정구",new Vector3(x,y,-4.8f),new Vector3(.1f,.035f,.09f),metal);
  }
  Pole(new Vector3(-12.95f,.055f,-5.38f));Pole(new Vector3(11.35f,0,-8.05f));
  Cable(new Vector3(-12.95f,5.8f,-5.38f),new Vector3(11.35f,5.8f,-8.05f));
  Cable(new Vector3(-12.95f,5.5f,-5.38f),new Vector3(-8.9f,5.48f,-4.85f));
 }
 static void WindowFrame(Transform window){
  Vector3 p=window.position,s=window.localScale;bool side=s.x<.15f;var glass=new Material(EntranceDetails.Glass);glass.color=new Color(.33f,.45f,.48f,.55f);window.GetComponent<Renderer>().sharedMaterial=glass;
  foreach(float sign in new[]{-1f,1f}){
   var size=side?new Vector3(.075f,.045f,s.z+.09f):new Vector3(s.x+.09f,.045f,.075f);
   Box("상가 창 상하 알루미늄 프레임",p+Vector3.up*(s.y*.5f*sign),size,metal);
   Vector3 offset=side?Vector3.forward*(s.z*.5f*sign):Vector3.right*(s.x*.5f*sign);
   Box("상가 창 좌우 알루미늄 프레임",p+offset,side?new Vector3(.075f,s.y,.045f):new Vector3(.045f,s.y,.075f),metal);
  }
 }
 static void Blade(string words,Vector3 p,Color color){Box("돌출 간판 입체 함체",p,new Vector3(.72f,1.35f,.18f),color);foreach(float y in new[]{-.42f,.42f})DetailModels.Tube("돌출 간판 벽 고정 브래킷",p+new Vector3(0,y,.08f),p+new Vector3(0,y,.4f),.035f,metal);var t=new GameObject("돌출 간판 글자").AddComponent<TextMesh>();t.transform.position=p+Vector3.back*.095f;t.font=KoreanFont;t.fontSize=64;t.characterSize=.027f;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.text=words;t.color=ivory;t.GetComponent<Renderer>().sharedMaterial=WorldText;}
 static void Pole(Vector3 p){
  var concrete=DetailModels.Tube("학원가 콘크리트 전봇대",p,p+Vector3.up*6.3f,.22f,ivory,false);concrete.GetComponent<Renderer>().sharedMaterial=StreetRefinement.Surface(2);concrete.gameObject.layer=8;
  DetailModels.Tube("전봇대 완철",p+new Vector3(-.65f,5.7f,0),p+new Vector3(.65f,5.7f,0),.055f,metal);
  foreach(float side in new[]{-.5f,0,.5f})Shape("전봇대 도자기 애자",PrimitiveType.Cylinder,p+new Vector3(side,5.82f,0),new Vector3(.09f,.09f,.09f),ivory);
  Box("전봇대 통신 접속함",p+new Vector3(.15f,1.55f,0),new Vector3(.19f,.38f,.21f),metal);
  DetailModels.Tube("전봇대 가로등 암",p+Vector3.up*4.8f,p+new Vector3(.6f,4.8f,0),.042f,metal);
  Shape("전봇대 LED 조명",PrimitiveType.Sphere,p+new Vector3(.65f,4.77f,0),new Vector3(.36f,.07f,.2f),ivory);
  for(int rung=0;rung<6;rung++)DetailModels.Tube("전봇대 발판",p+new Vector3(-.16f,2+rung*.35f,0),p+new Vector3(.16f,2+rung*.35f,0),.022f,metal);
 }
 static void Cable(Vector3 a,Vector3 b){for(int segment=0;segment<12;segment++){Vector3 At(float t)=>Vector3.Lerp(a,b,t)-Vector3.up*(Mathf.Sin(t*Mathf.PI)*.35f);var wire=DetailModels.Tube("공중 전선",At(segment/12f),At((segment+1)/12f),.015f,metal,false);Object.Destroy(wire.GetComponent<Collider>());}}
}
}
