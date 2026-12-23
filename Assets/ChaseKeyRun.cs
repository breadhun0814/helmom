using System;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed class ChaseKeyRun {
 internal static readonly Vector2[] Candidates={new Vector2(-3.63f,-4.1f),new Vector2(3.52f,-2.3f),new Vector2(-6.8f,-5.18f),new Vector2(-4.8f,10.2f),new Vector2(4,4.5f),new Vector2(-4.8f,16.7f),new Vector2(0,23.6f),new Vector2(8.65f,26),new Vector2(-8.85f,26),new Vector2(0,34.5f),new Vector2(8.65f,34),new Vector2(-8.85f,34),new Vector2(0,44.1f),new Vector2(8.65f,43.5f),new Vector2(-8.85f,41)};
 readonly GameObject root;readonly Transform[] keys=new Transform[5];readonly Vector3[] positions=new Vector3[5];
 readonly Transform[] markers=new Transform[5];readonly GameObject lockedGate;
 internal int[] Spawns {get;private set;}
 internal int Mask {get;private set;}
 internal int Count {get{int count=0;for(int i=0;i<5;i++)if((Mask&(1<<i))!=0)count++;return count;}}
 internal bool Complete=>Count==5;
 internal static int[] Reroll(int[] previous)=>KeySites.Roll(previous);
 internal ChaseKeyRun(int[] saved=null,int mask=0){
  root=new GameObject("추격 열쇠 5개");Spawns=new int[5];bool valid=KeySites.Valid(saved);
  Mask=mask&31;int[] selected=valid?saved:KeySites.Roll(null);
  for(int i=0;i<5;i++){
   Spawns[i]=selected[i];Vector3 p=KeySites.Position(Spawns[i]);
   positions[i]=p+Vector3.up*.7f;var key=new GameObject("탈출 열쇠 "+(i+1)).transform;key.SetParent(root.transform);key.position=positions[i];keys[i]=key;
   var previous=BuildParent;BuildParent=key;Color gold=new Color(.82f,.57f,.16f);
   for(int ring=0;ring<16;ring++){float a=ring*Mathf.PI*2/16,b=(ring+1)*Mathf.PI*2/16;DetailModels.Tube("열쇠 고리",positions[i]+new Vector3(Mathf.Cos(a)*.09f,.12f+Mathf.Sin(a)*.09f,0),positions[i]+new Vector3(Mathf.Cos(b)*.09f,.12f+Mathf.Sin(b)*.09f,0),.022f,gold,false);}
   DetailModels.Tube("열쇠 몸통",positions[i]+Vector3.up*.03f,positions[i]+Vector3.down*.16f,.028f,gold,false);
   Box("열쇠 이빨",positions[i]+new Vector3(.035f,-.13f,0),new Vector3(.07f,.025f,.025f),gold);Box("열쇠 이빨",positions[i]+new Vector3(.025f,-.075f,0),new Vector3(.05f,.025f,.025f),gold);
   foreach(var collider in key.GetComponentsInChildren<Collider>())UnityEngine.Object.Destroy(collider);
   var glow=key.gameObject.AddComponent<Light>();glow.color=new Color(1,.72f,.3f);glow.range=2;glow.intensity=.7f;BuildParent=previous;key.gameObject.SetActive((Mask&(1<<i))==0);
   var marker=new GameObject("열쇠 근거리 표식").AddComponent<TextMesh>();marker.transform.SetParent(key,true);marker.transform.position=positions[i]+Vector3.up*.43f;marker.font=KoreanFont;marker.fontSize=48;marker.characterSize=.012f;marker.anchor=TextAnchor.MiddleCenter;marker.text="열쇠";marker.color=gold;marker.GetComponent<Renderer>().sharedMaterial=WorldText;markers[i]=marker.transform;
  }
  lockedGate=new GameObject("열쇠 다섯 개로 여는 통로 잠금장치");lockedGate.transform.SetParent(root.transform);var parent=BuildParent;BuildParent=lockedGate.transform;
  Box("통로 잠금 가로대",new Vector3(7.2f,1.1f,-7.79f),new Vector3(1.13f,.045f,.055f),new Color(.3f,.32f,.31f));
  for(int i=0;i<5;i++){var p=new Vector3(6.76f+i*.22f,1.02f,-7.835f);Box("통로 자물쇠",p,new Vector3(.105f,.13f,.04f),new Color(.6f,.43f,.18f));DetailModels.Tube("자물쇠 고리",p+new Vector3(-.035f,.04f,0),p+new Vector3(-.035f,.12f,0),.015f,Color.gray,false);DetailModels.Tube("자물쇠 고리",p+new Vector3(.035f,.04f,0),p+new Vector3(.035f,.12f,0),.015f,Color.gray,false);DetailModels.Tube("자물쇠 고리",p+new Vector3(-.035f,.12f,0),p+new Vector3(.035f,.12f,0),.015f,Color.gray,false);}
  BuildParent=parent;lockedGate.SetActive(!Complete);
 }
 internal void Active(bool value)=>root.SetActive(value);
 internal void Animate(float time){var camera=Camera.main;for(int i=0;i<5;i++)if(keys[i].gameObject.activeSelf){keys[i].position=positions[i]+Vector3.up*(Mathf.Sin(time*2+i)*.07f);keys[i].rotation=Quaternion.Euler(0,time*55,0);if(camera!=null){markers[i].gameObject.SetActive(Vector3.Distance(camera.transform.position,positions[i])<9);markers[i].rotation=Quaternion.LookRotation(markers[i].position-camera.transform.position);}}}
 internal bool Collect(Vector3 player){for(int i=0;i<5;i++)if((Mask&(1<<i))==0){Vector3 delta=positions[i]-player;if(Mathf.Abs(delta.y)<1.1f&&new Vector2(delta.x,delta.z).magnitude<.78f&&!Physics.Linecast(player+Vector3.up*.7f,positions[i],1<<8,QueryTriggerInteraction.Ignore)){Mask|=1<<i;keys[i].gameObject.SetActive(false);lockedGate.SetActive(!Complete);return true;}}return false;}
 internal string SearchNotes(){string result="열쇠가 흩어진 장소\n\n";for(int i=0;i<5;i++)result+=((Mask&(1<<i))!=0?"완료  ":(i+1)+"    ")+KeySites.Hint(Spawns[i])+"\n\n";return result+"건물 출입구에서 E · 내부도 둘러보자";}
 internal Vector3 Position(int index)=>positions[index];
 internal bool InLocation(int index,int building)=>KeySites.Building(Spawns[index])==building;
 // A full standing capsule, rather than just the key's centre, must fit here.
 internal static bool ClearFloor(Vector3 p){
  if(!Physics.Raycast(p+Vector3.up*2,Vector3.down,out var floor,3,1<<9,QueryTriggerInteraction.Ignore)||Mathf.Abs(floor.point.y-p.y)>.16f||floor.normal.y<.9f)return false;
  return !Physics.CheckCapsule(p+Vector3.up*.36f,p+Vector3.up*1.36f,.34f,1<<8,QueryTriggerInteraction.Ignore)
   &&!Physics.CheckSphere(p+Vector3.up*.7f,.24f,1<<8,QueryTriggerInteraction.Ignore);
 }
 internal static Vector3 SafeFloor(int index){
  Vector2 point=Candidates[index];
  // Deterministic offsets also keep saved layouts stable after loading.
  for(int ring=0;ring<=4;ring++)for(int direction=0;direction<(ring==0?1:8);direction++){
   float angle=direction*Mathf.PI/4;var p=new Vector3(point.x+Mathf.Cos(angle)*ring*.2f,0,point.y+Mathf.Sin(angle)*ring*.2f);
   if(Physics.Raycast(p+Vector3.up*8,Vector3.down,out var floor,14,1<<9,QueryTriggerInteraction.Ignore)){p.y=floor.point.y;if(ClearFloor(p))return p;}
  }
  throw new InvalidOperationException("No safe key floor at candidate "+index);
 }
 internal void Dispose()=>UnityEngine.Object.Destroy(root);
}
}

