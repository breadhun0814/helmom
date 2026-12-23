using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class StreetRefinement {
 static Material[] materials;
 internal static Material Surface(int kind){
  if(materials==null){materials=new Material[4];var atlas=PhotoArt.Load("NeighborhoodGroundAtlas");for(int i=0;i<4;i++){
   var tile=new Texture2D(atlas.width/2-12,atlas.height/2-12,TextureFormat.RGBA32,true);tile.SetPixels(atlas.GetPixels(i%2*atlas.width/2+6,(1-i/2)*atlas.height/2+6,tile.width,tile.height));tile.wrapMode=TextureWrapMode.Repeat;tile.anisoLevel=8;tile.Apply(true,true);var mat=new Material(Resources.Load<Shader>("WorldMaterial")){mainTexture=tile};mat.SetFloat("_Scale",i==1?1.4f:i==0?1.6f:1);mat.SetFloat("_Glossiness",i==2?.18f:.1f);materials[i]=mat;
  }Object.Destroy(atlas);}return materials[kind];
 }
 static Transform Paving(string name,float x,float z,float width,float depth,float top,int kind){var t=Box(name,new Vector3(x,top-.09f,z),new Vector3(width,.18f,depth),Color.white,9);t.GetComponent<Renderer>().sharedMaterial=Surface(kind);return t;}
 static void Curb(float x,float z,float width,float depth,float top){var t=Box("보차도 화강석 경계석",new Vector3(x,top-.035f,z),new Vector3(width,.07f,depth),Color.white);t.GetComponent<Renderer>().sharedMaterial=Surface(2);}
 internal static void Build(){
  foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
   var renderer=t.GetComponent<MeshRenderer>();if(renderer==null||t.position.x>90||t.position.x<-90)continue;
   if(t.gameObject.layer==9&&(t.name.Contains("도로")||t.name.Contains("차도")||t.name=="골목 아스팔트 경사로"))renderer.sharedMaterial=Surface(0);
   if(t.gameObject.layer==9&&(t.name.Contains("보행로")||t.name=="문방구 보도"||t.name.Contains("상가 순환 인도")||t.name.Contains("남쪽 상가 앞 인도")))renderer.sharedMaterial=Surface(1);
   if(t.name=="낮은 지대")renderer.sharedMaterial=Surface(3);
   if(t.name=="횡단보도"||t.name=="차선"){renderer.enabled=false;var collider=t.GetComponent<Collider>();if(collider!=null)collider.enabled=false;}
  }
  Paving("학원 앞 연속 보도",-4.7f,-5.18f,17.8f,.96f,.055f,1);
  Paving("분식집 앞 보도",7.2f,-7.83f,6.2f,.95f,.055f,1);
  Paving("분식집 서쪽 연결 보도",4.05f,-6.5075f,.9f,1.695f,.055f,1);
  Paving("문방구 서쪽 보행 연결",-3.63f,-.15f,1.14f,9.1f,.035f,1);
  Paving("문방구 동쪽 보행 연결",3.52f,-.15f,1.2f,9.1f,.035f,1);
  Paving("보행로와 골목 상단 연결",-3.63f,4.64f,1.14f,.48f,.035f,1);
  Paving("보행로와 놀이터 계단 연결",3.52f,4.66f,1.2f,.53f,.035f,1);
  for(int segment=0;segment<27;segment++){
   float x=-13.1f+segment;
   if(x> -4.1f&&x<2.3f)continue;
   if(x>3.6f&&x<10.4f)continue;
   Curb(x,-5.71f,.96f,.14f,.065f);
  }
  for(int segment=0;segment<6;segment++)Curb(4.65f+segment,-8.36f,.96f,.14f,.065f);
  // Crossing paint has no colliders; it cannot create tiny steps in movement.
  for(int stripe=0;stripe<7;stripe++){
   float x=-3.3f+stripe*.72f;var t=Box("차도 폭에 맞춘 횡단보도",new Vector3(x,.004f,-8.95f),new Vector3(.4f,.005f,5.8f),new Color(.83f,.83f,.76f));Object.Destroy(t.GetComponent<Collider>());
  }
  for(int dash=0;dash<10;dash++){
   float x=-12.2f+dash*2.65f;if(x>-4.2f&&x<2.3f)continue;var t=Box("생활도로 중앙선",new Vector3(x,.005f,-8.95f),new Vector3(1.5f,.005f,.09f),new Color(.76f,.58f,.2f));Object.Destroy(t.GetComponent<Collider>());
  }
  Paving("단지에서 상가로 이어지는 보행 연결",0,46.7f,6.5f,.6f,-1.37f,1);
  for(int side=-1;side<=1;side+=2){
   for(int segment=0;segment<21;segment++){float z=23+segment*1.1f;if(z>26&&z<28.5f||z>33&&z<35.5f||z>41&&z<44)continue;Curb(side*(z>25.8f&&z<44.95f?1.15f:3.29f),z,.08f,1.04f,-1.33f);}
  }
  // Drainage is placed beside the route rather than across the player's path.
  foreach(float x in new[]{-11.8f,-5.4f,6.4f,11.6f}){
   var frame=Box("학원 앞 측구",new Vector3(x,.008f,-5.94f),new Vector3(.56f,.018f,.24f),new Color(.2f,.23f,.22f));
   for(int bar=0;bar<9;bar++)Box("측구 그레이팅",new Vector3(x-.24f+bar*.06f,.02f,-5.94f),new Vector3(.019f,.009f,.21f),new Color(.4f,.43f,.4f));
  }
 }
}
}
