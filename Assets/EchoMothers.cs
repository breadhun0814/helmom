using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 sealed class Echo {internal District.Actor actor;internal PursuitRoutes routes;internal Vector3 seen,step,sound;internal float path,unseen,search,lure,feet;internal bool active;internal int insideBuilding=-1;}
 readonly Echo[] echoes=new Echo[5];
 Vector3 PursuitAnchor()=>zone==Zone.CityInterior&&currentBuilding>=0?CityDistrict.Buildings[currentBuilding].Entrance:zone==Zone.Street?player.transform.position:outsideLast;
 bool SpawnClear(Vector3 p){if(FlatDistance(p,mother.Root.position)<3)return false;foreach(var e in echoes)if(e!=null&&e.active&&FlatDistance(p,e.actor.Root.position)<3)return false;return true;}
 int PursuerCount=>1+(keyRun?.Count??0);
 void ResetEchoes(){ClearBuildingHunt();ResetStreetJump();foreach(var e in echoes)if(e!=null){e.active=false;e.actor.Show(false);e.lure=e.search=e.unseen=0;}}
 Vector3 EchoSpawn(int index){if(index==2&&(keyRun?.Count??0)==3&&zone==Zone.CityInterior){var anchorInside=player.transform.position;for(int ring=0;ring<7;ring++)for(int d=0;d<16;d++){float a=d*Mathf.PI/8;var at=anchorInside+new Vector3(Mathf.Cos(a)*(5+ring*.5f),0,Mathf.Sin(a)*(5+ring*.5f));if(!WalkGrid.Floor(at,out var safe,.34f,1.95f)||!SpawnClear(safe))continue;var path=WalkGrid.Find(safe,anchorInside,2500,.34f,1.95f);if(path.Count>0&&WalkGrid.Flat(path[path.Count-1],anchorInside)<.8f)return safe;}}var anchor=PursuitAnchor();bool close=index==2&&(keyRun?.Count??0)==3;for(int ring=0;ring<9;ring++)for(int d=0;d<12;d++){
  float a=(d+index*5)*Mathf.PI/6;Vector3 point=anchor+new Vector3(Mathf.Cos(a)*(close?5+ring*.5f:12+ring*3),0,Mathf.Sin(a)*(close?5+ring*.5f:12+ring*3));
  if(point.x< -54||point.x>54||point.z< -14||point.z>121)continue;
  if(zone==Zone.Street&&Vector3.Dot((point-anchor).normalized,player.transform.forward)>.35f)continue;
  if(WalkGrid.Floor(point,out var safe,(keyRun?.Count??0)>=4?.88f:.34f,(keyRun?.Count??0)>=4?4.86f:1.95f)&&SpawnClear(safe))return safe;
 }for(int j=0;j<5;j++){var p=KeySites.Position(20+(index+j)%5);if(WalkGrid.Floor(p,out var safe,.88f,4.86f)&&SpawnClear(safe))return safe;}return Vector3.positiveInfinity;}
 bool EchoSees(Echo e)=>fogTime<=0&&(zone==Zone.Street&&e.insideBuilding<0||zone==Zone.CityInterior&&e.insideBuilding==currentBuilding)&&cover==null&&CanSee(e.actor.Root.position,player.transform.position,quietBuff>0&&e.unseen>0?6:zone==Zone.CityInterior?20f:e.unseen>0?SearchSight:PursuitSight);
 bool EchoHears(Echo e,Vector3 at)=>e!=null&&e.active&&!EchoSees(e)&&FlatDistance(e.actor.Root.position,at)<=24;
 bool AnyEchoHears(Vector3 at){foreach(var e in echoes)if(EchoHears(e,at))return true;return false;}
 void EchoSound(Vector3 at,float duration){foreach(var e in echoes)if(EchoHears(e,at)){e.sound=at;e.lure=duration;e.path=0;}}
 bool TickEchoes(float dt,bool active){
  int desired=active?PursuerCount-1:0;hud.Pursuers(active?desired+1:0);hud.KeyNotes(active&&keyRun!=null?keyRun.SearchNotes():null);
  for(int i=0;i<echoes.Length;i++){
   if(i>=desired){if(echoes[i]!=null){echoes[i].active=false;echoes[i].actor.Show(false);}continue;}
   var e=echoes[i];if(e==null){var spawn=EchoSpawn(i);if(float.IsInfinity(spawn.x))continue;e=new Echo{actor=District.Mother(spawn),routes=new PursuitRoutes()};echoes[i]=e;e.actor.Root.name="엄마 분신 "+(i+2);}
   if(e.insideBuilding>=0&&(zone!=Zone.CityInterior||e.insideBuilding!=currentBuilding||(keyRun?.Count??0)>=4)){e.active=false;e.insideBuilding=-1;e.actor.Show(false);}
   if(!e.active){var spawn=EchoSpawn(i);if(float.IsInfinity(spawn.x)){e.actor.Show(false);continue;}e.actor.Pose(spawn,Vector3.forward,0);e.insideBuilding=i==2&&(keyRun?.Count??0)==3&&zone==Zone.CityInterior&&Mathf.Abs(spawn.x-player.transform.position.x)<16?currentBuilding:-1;e.active=true;e.seen=PursuitAnchor();e.unseen=e.search=0;e.path=0;graceTime=Mathf.Max(graceTime,3);}
   e.actor.Show(true);e.actor.Mutation(keyRun?.Count??0);e.routes.BodySize(e.actor.ActualStage);Vector3 goal=e.seen;bool sees=EchoSees(e);
   if(IsBin(cover)){e.seen=goal=SearchElsewhere(e.actor.Root.position,i+1,dt);e.lure=0;}
   else if(sees){e.seen=player.transform.position;goal=CutOff(i,e.actor.Root.position,e.seen);e.unseen=e.search=0;e.lure=0;}
   else if(e.lure>0){e.lure=Mathf.Max(0,e.lure-dt);goal=e.sound;}
   else if(trackingTime>0){goal=trackingTarget;e.seen=goal;}
   else{e.unseen+=dt;e.search+=dt;if(e.search>4){int candidate=(i*6+Mathf.FloorToInt(e.search/4))%ChaseKeyRun.Candidates.Length;var p=ChaseKeyRun.SafeFloor(candidate);if(FlatDistance(p,e.seen)<18)goal=p;}if(zone!=Zone.Street)goal=e.insideBuilding>=0?player.transform.position:PursuitAnchor();}
   if(!IsBin(cover)&&!sees&&FlatDistance(e.actor.Root.position,goal)<4){var spaced=goal+new Vector3(Mathf.Cos(i*1.256f)*2,0,Mathf.Sin(i*1.256f)*2);if(WalkGrid.Floor(spaced,out var safe,.4f,1.95f))goal=safe;}
   if(VaultMotion(e.actor)){e.actor.Animate();continue;}
   if(HoldEcho(e))continue;
   e.actor.TrackProgress(dt);
   if((sees||trackingTime>0)&&StartEscape(e.actor,goal))continue;
   var before=e.actor.Root.position;e.routes.Guide(before,goal,ref e.step,ref e.path,dt);e.actor.MoveToward(SpringTarget(e.actor,e.step),SpringPace(e.actor,sees?4.8f*PursuitMultiplier:3.9f),dt);
   if(FlatDistance(before,e.actor.Root.position)>.01f){e.feet-=dt;if(e.feet<=0){AudioSource.PlayClipAtPoint(step,e.actor.Root.position,.7f*PauseMenu.EffectsVolume);e.feet=sees?.27f:.43f;}}
   e.actor.Pursuit(true);e.actor.Animate();
   if((zone==Zone.Street||zone==Zone.CityInterior&&e.insideBuilding==currentBuilding)&&cover==null&&graceTime<=0&&CanReachDuringJump(e.actor)&&CanSee(e.actor.Root.position,player.transform.position,1.28f)){End(Result.Caught);return true;}
  }return false;
 }
}
}

