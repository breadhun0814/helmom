using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 int searchSweep=-1;
 Vector3 PersistentSearchPoint(){
  int phase=Mathf.FloorToInt(searchTime/4);
  if(searchTime<4){searchSweep=-1;return lastSeen;}
  if(phase!=searchSweep){searchSweep=phase;pathTime=0;if(phase==1||phase==3){string caption="서진  엄마는 아직 안 갔어.";Announce(caption,3);voice.Play(caption,mother.Root,.3f);}}
  // Search nearby known walkways; never use the hidden player's position.
  Vector3 best=lastSeen;float score=float.PositiveInfinity;
  for(int i=0;i<ChaseKeyRun.Candidates.Length;i++){
   Vector2 p=ChaseKeyRun.Candidates[i];Vector3 point=new Vector3(p.x,0,p.y);float distance=FlatDistance(point,lastSeen);
   if(distance<2||distance>13)continue;
   float rank=distance+((i+phase*3)%7)*1.7f;
   if(rank<score){score=rank;best=ChaseKeyRun.SafeFloor(i);}
  }
  return best;
 }
}
}
