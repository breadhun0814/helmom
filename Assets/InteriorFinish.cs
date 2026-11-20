using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class InteriorFinish {
 static Material[] materials,labels;
 static Material[] frontLabels;
 internal static Material FrontLabel(int kind){if(frontLabels==null)frontLabels=new Material[8];int i=kind%8;if(frontLabels[i]==null){frontLabels[i]=new Material(Label(i));frontLabels[i].mainTextureScale=new Vector2(-1,-1);frontLabels[i].mainTextureOffset=new Vector2(1,1);}return frontLabels[i];}
 static Material[] floors;
 internal static void Floor(Transform t,bool carpet){if(floors==null)floors=new Material[2];int i=carpet?0:1;if(floors[i]==null){var mat=new Material(Resources.Load<Shader>("InteriorFloor")){mainTexture=Material(i).mainTexture};mat.SetFloat("_Carpet",carpet?1:0);mat.SetFloat("_TileSize",carpet?.5f:.6f);mat.SetFloat("_Glossiness",carpet?.04f:.34f);floors[i]=mat;}t.GetComponent<Renderer>().sharedMaterial=floors[i];}
 internal static Material Material(int kind){
  if(materials==null){materials=new Material[4];var atlas=PhotoArt.Load("InteriorFinishAtlas");for(int i=0;i<4;i++){
   var tile=new Texture2D(atlas.width/2-12,atlas.height/2-12,TextureFormat.RGBA32,true);tile.SetPixels(atlas.GetPixels(i%2*atlas.width/2+6,(1-i/2)*atlas.height/2+6,tile.width,tile.height));tile.wrapMode=TextureWrapMode.Repeat;tile.anisoLevel=8;tile.Apply(true,true);
   var mat=new Material(Resources.Load<Shader>("SchoolMaterial")){mainTexture=tile};mat.SetFloat("_Scale",i==0?2:i==2?3:.9f);mat.SetFloat("_Glossiness",i==1?.35f:.1f);materials[i]=mat;
  }Object.Destroy(atlas);}return materials[kind];
 }
 internal static void Apply(Transform t,int kind)=>t.GetComponent<Renderer>().sharedMaterial=Material(kind);
 internal static void Round(Transform t,float radius=.02f){var size=t.localScale;t.GetComponent<MeshFilter>().sharedMesh=SchoolInterior.Rounded(size,radius);t.localScale=Vector3.one;var collider=t.GetComponent<BoxCollider>();if(collider!=null)collider.size=size;}
 internal static Transform Furniture(string n,Vector3 p,Vector3 size,int kind){var t=Box(n,p,size,Color.white);Apply(t,kind);Round(t);return t;}
 internal static Material Label(int kind){
  if(labels==null){labels=new Material[8];var atlas=PhotoArt.Load("GroceryLabelAtlas");for(int i=0;i<8;i++){
   var tile=new Texture2D(atlas.width/4-8,atlas.height/2-8,TextureFormat.RGBA32,true);tile.SetPixels(atlas.GetPixels(i%4*atlas.width/4+4,(1-i/4)*atlas.height/2+4,tile.width,tile.height));tile.Apply(true,true);var m=TexturedMaterial(tile,Color.white);m.SetFloat("_Glossiness",.34f);labels[i]=m;
  }Object.Destroy(atlas);}return labels[kind%8];
 }
 internal static void Price(Vector3 p,int variant){
  Box("선반 가격표",p,new Vector3(.18f,.052f,.006f),new Color(.95f,.91f,.72f));
  var text=new GameObject("상품 가격 인쇄").AddComponent<TextMesh>();text.transform.SetParent(BuildParent,true);text.transform.position=p+Vector3.back*.004f;text.font=KoreanFont;text.fontSize=48;text.characterSize=.0045f;text.anchor=TextAnchor.MiddleCenter;text.color=new Color(.09f,.12f,.11f);text.text=(variant%3==0?"1,980":variant%3==1?"2,500":"3,900");text.GetComponent<Renderer>().sharedMaterial=WorldText;
 }
 internal static void Lighting(float x,float z,float floor,float width,float depth,bool warm){
  var probe=new GameObject("실내 재질 반사").AddComponent<ReflectionProbe>();probe.transform.SetParent(BuildParent);probe.transform.position=new Vector3(x,floor+1.4f,z);probe.mode=UnityEngine.Rendering.ReflectionProbeMode.Realtime;probe.refreshMode=UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;probe.timeSlicingMode=UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.NoTimeSlicing;probe.resolution=128;probe.size=new Vector3(width,3,depth);probe.boxProjection=true;probe.intensity=.5f;probe.farClipPlane=18;
  var key=new GameObject("실내 부드러운 주 조명").AddComponent<Light>();key.transform.SetParent(BuildParent);key.transform.position=new Vector3(x-1.7f,floor+2.7f,z);key.type=LightType.Point;key.range=width*.9f;key.intensity=.65f;key.color=warm?new Color(1,.94f,.84f):new Color(.95f,.98f,1);key.shadows=LightShadows.Soft;key.shadowStrength=.45f;key.renderMode=LightRenderMode.ForcePixel;key.shadowBias=.015f;key.shadowNormalBias=.035f;
 }
 internal static void Ceiling(float x,float y){
  Furniture("실내 흰색 흡음 천장",new Vector3(x,y+2.73f,0),new Vector3(16,.025f,15),3);
  for(int line=0;line<27;line++)Box("천장 흡음판 세로 이음",new Vector3(x-7.95f+line*.6f,y+2.713f,0),new Vector3(.009f,.004f,15),new Color(.64f,.65f,.63f));
  for(int line=0;line<26;line++)Box("천장 흡음판 가로 이음",new Vector3(x,y+2.713f,-7.5f+line*.6f),new Vector3(16,.004f,.009f),new Color(.64f,.65f,.63f));
 }
}
}
