using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class EstateFinish {
 static Material[] mats;
 internal static Material Get(int kind){if(mats==null){mats=new Material[4];var atlas=PhotoArt.Load("EstateSurfaceAtlas");for(int i=0;i<4;i++){var tile=new Texture2D(atlas.width/2-12,i==1?Mathf.RoundToInt(atlas.height*.065f):atlas.height/2-12,TextureFormat.RGBA32,true);tile.SetPixels(atlas.GetPixels(i%2*atlas.width/2+6,(1-i/2)*atlas.height/2+6,tile.width,tile.height));tile.wrapMode=TextureWrapMode.Repeat;tile.anisoLevel=8;tile.Apply(true,true);var m=new Material(Resources.Load<Shader>("WorldMaterial")){mainTexture=tile};m.SetFloat("_Scale",i==0?2:i==1?1.5f:1);m.SetFloat("_RotateTop",i==1?1:0);m.SetFloat("_Glossiness",i==2?.36f:i==1?.22f:.08f);mats[i]=m;}Object.Destroy(atlas);}return mats[kind];}
 internal static void Apply(Transform t,int kind)=>t.GetComponent<Renderer>().sharedMaterial=Get(kind);
 internal static void Bench(float x,float z){
  const float ground=-1.4f;var steel=new Color(.2f,.24f,.23f);float side=x>0?1:-1;
  var body=Box("벤치 좌판 충돌",new Vector3(x,ground+.43f,z),new Vector3(.5f,.08f,1.75f),steel,8);body.GetComponent<Renderer>().enabled=false;
  for(int plank=0;plank<5;plank++){var board=Box("벤치 개별 목재 좌판",new Vector3(x+(plank-2)*.095f,ground+.46f,z),new Vector3(.085f,.045f,1.75f),Color.white);Apply(board,1);InteriorFinish.Round(board,.008f);}
  for(int plank=0;plank<3;plank++){var board=Box("벤치 등받이 목재",new Vector3(x+side*.26f,ground+.62f+plank*.11f,z),new Vector3(.045f,.095f,1.75f),Color.white);Apply(board,1);InteriorFinish.Round(board,.008f);}
  foreach(float end in new[]{-.64f,.64f}){
   foreach(float across in new[]{-.17f,.17f})DetailModels.Tube("벤치 금속 다리",new Vector3(x+across,ground+.025f,z+end),new Vector3(x+across,ground+.43f,z+end),.035f,steel,false);
   DetailModels.Tube("벤치 등받이 지지대",new Vector3(x+side*.22f,ground+.26f,z+end),new Vector3(x+side*.28f,ground+.9f,z+end),.03f,steel,false);
  }
 }
 internal static void Refine(){
  foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   if(r.transform.position.z<25||r.transform.position.z>46||Mathf.Abs(r.transform.position.x)>10)continue;
   string n=r.name;if(n.Contains("목재")||n.Contains("충돌"))continue;
   if(n=="수풀"||n=="수풀 안쪽"){r.enabled=false;StreetTree.Hedge(r.transform.position,r.transform.localScale);continue;}
   if(n=="중앙 놀이터 탄성 포장")Apply(r.transform,0);
   if(n.Contains("놀이집")&&(n.Contains("측벽")||n.Contains("뒤 벽")||n.Contains("받침"))||n.Contains("모래밭 나무 경계")||n=="쉼터 나무 벤치")Apply(r.transform,1);
   if(n.Contains("그네 사선")||n.Contains("그네 상부")||n.Contains("그네 보강")||n.Contains("미끄럼틀 난간")||n.Contains("계단 손잡이")||n.Contains("놀이집 지붕"))Apply(r.transform,2);
  }
  Walk("놀이터 중앙 산책로",0,35.35f,2.2f,18.9f);
  Walk("놀이터 동쪽 가장자리 길",8.65f,35.35f,.8f,18.9f);Walk("놀이터 서쪽 가장자리 길",-8.85f,35.35f,.8f,18.9f);
  foreach(float z in new[]{25.5f,45.2f})Walk("놀이터 가로 연결길",-.1f,z,18.3f,.8f);
 }
 static void Walk(string n,float x,float z,float w,float d){var t=Box(n,new Vector3(x,-1.445f,z),new Vector3(w,.19f,d),Color.white,9);t.GetComponent<Renderer>().sharedMaterial=StreetRefinement.Surface(1);}
 internal static void Windows(float x,float z,float width,float depth,float height){
  bool east=x>0;float direction=east?-1:1;float face=x+direction*(width*.5f+.045f);int levels=Mathf.FloorToInt((height-2.3f)/2.92f)+1;
  var glass=new Material(Shader.Find("Standard")){color=new Color(.23f,.32f,.35f)};glass.SetFloat("_Glossiness",.75f);glass.SetFloat("_Metallic",.25f);Color frame=new Color(.57f,.61f,.6f);
  for(int level=0;level<levels;level++){
   float y=-1.4f+1.35f+level*2.92f;
   if(level>0)foreach(float bay in new[]{-.235f,.235f}){
    float center=z+depth*bay,length=depth*.315f;var pane=Box("아파트 입체 창유리",new Vector3(face,y,center),new Vector3(.035f,1.85f,length),frame);pane.GetComponent<Renderer>().sharedMaterial=glass;WindowLight.Fit(pane);
    foreach(float edge in new[]{-.5f,0,.5f})Box("아파트 창 세로 프레임",new Vector3(face+direction*.035f,y,center+length*edge),new Vector3(.06f,1.92f,.04f),frame);
    foreach(float edge in new[]{-.95f,.95f})Box("아파트 창 가로 프레임",new Vector3(face+direction*.035f,y+edge,center),new Vector3(.06f,.04f,length+.05f),frame);
   }
   for(int bay=0;bay<3;bay++){
    float center=x+(bay-1)*width*.28f;var pane=Box("아파트 남측 창유리",new Vector3(center,y,z-depth*.5f-.035f),new Vector3(width*.2f,1.65f,.035f),frame);pane.GetComponent<Renderer>().sharedMaterial=glass;WindowLight.Fit(pane);
    foreach(float side in new[]{-1f,1f})Box("아파트 남측 창틀",new Vector3(center+side*width*.1f,y,z-depth*.5f-.06f),new Vector3(.04f,1.72f,.06f),frame);
   }
  }
 }
}
}
