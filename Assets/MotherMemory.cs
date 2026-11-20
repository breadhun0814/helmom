using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 readonly Dictionary<string,int> coverUses=new Dictionary<string,int>();
 int[] routeUses=new int[2];
 int routeBand=-1;float memoryCooldown,memoryLead,memoryDuration,memoryFootTime;
 Vector3 memoryTarget;bool memoryInvestigating,memoryWarnedNear;string memoryCaption;
 void SaveMotherMemory(SavePoint save){var names=new List<string>(coverUses.Keys);save.MemoryCovers=names.ToArray();save.MemoryUses=new int[names.Count];for(int i=0;i<names.Count;i++)save.MemoryUses[i]=coverUses[names[i]];save.RouteUses=(int[])routeUses.Clone();}
 void RestoreMotherMemory(SavePoint save){coverUses.Clear();if(save.MemoryCovers!=null&&save.MemoryUses!=null)for(int i=0;i<Mathf.Min(save.MemoryCovers.Length,save.MemoryUses.Length);i++)if(!string.IsNullOrEmpty(save.MemoryCovers[i]))coverUses[save.MemoryCovers[i]]=Mathf.Clamp(save.MemoryUses[i],0,99);routeUses=new int[2];if(save.RouteUses!=null)for(int i=0;i<Mathf.Min(2,save.RouteUses.Length);i++)routeUses[i]=Mathf.Clamp(save.RouteUses[i],0,99);memoryInvestigating=false;memoryCooldown=4;routeBand=-1;}
 void RememberCover(District.Cover spot){if(storyStage!=StoryStage.Pursuit)return;coverUses.TryGetValue(spot.Name,out int count);coverUses[spot.Name]=Mathf.Min(99,count+1);if(count>=1)PlanMemorySearch(spot.Entry,"서진  같은 데로 숨을 줄 알았어. 엄마가 그쪽부터 볼게.");}
 void TickMotherMemory(float dt){
  memoryCooldown=Mathf.Max(0,memoryCooldown-dt);
  if(storyStage!=StoryStage.Pursuit){memoryInvestigating=false;routeBand=-1;return;}
  if(zone!=Zone.Street){routeBand=-1;return;}
  var p=player.transform.position;
  // Count crossings, not every frame or every small turn along the same road.
  if(p.z<3||p.z>11){routeBand=-1;return;}
  int band=p.x< -2?0:p.x>2?1:-1;
  if(cover!=null||band<0||band==routeBand)return;
  routeBand=band;routeUses[band]=Mathf.Min(99,routeUses[band]+1);
  if(!finalReturn&&routeUses[band]>=2)PlanMemorySearch(band==0?new Vector3(-4.8f,-1.4f,12.5f):new Vector3(4,-1.4f,10.8f),"서진  또 그 길이네. 네가 어디로 가는지 엄마는 알아.");
 }
 void PlanMemorySearch(Vector3 target,string caption){
  if(finalReturn||memoryCooldown>0||memoryInvestigating)return;
  memoryTarget=target;memoryCaption=caption;memoryLead=3;memoryDuration=15;memoryInvestigating=true;memoryCooldown=18;memoryFootTime=0;memoryWarnedNear=FlatDistance(player.transform.position,mother.Root.position)<=12;
  // Planning never moves the mother or uncovers a hiding player.
  Announce(caption+"\n발소리가 가까워지기 전에 다른 길을 찾자. J · 도윤의 동네 스케치",4.5f);
  voice.Play(caption,mother.Root,.3f);graceTime=Mathf.Max(graceTime,3);pathTime=0;
 }
 bool MemorySearch(Vector3 location,float dt,bool sees){
  if(!memoryInvestigating||storyStage!=StoryStage.Pursuit)return false;
  if(!memoryWarnedNear&&FlatDistance(location,mother.Root.position)<=12){memoryWarnedNear=true;memoryLead=2.5f;Announce(memoryCaption+"\n발소리가 가까워진다. 다른 길로 돌아가자.",4);voice.Play(memoryCaption,mother.Root,.3f);graceTime=Mathf.Max(graceTime,2.5f);}
  if(sees&&cover==null){memoryInvestigating=false;return false;}
  memoryLead=Mathf.Max(0,memoryLead-dt);
  if(memoryLead>0){mother.Pose(mother.Root.position,memoryTarget-mother.Root.position,0);return true;}
  memoryDuration-=dt;
  if(memoryDuration<=0){memoryInvestigating=false;mode=Mode.Search;searchTime=0;pathTime=0;return false;}
  var old=mother.Root.position;
  // Stop outside the entrance; hidden players remain invisible even at close range.
  if(FlatDistance(old,memoryTarget)<1.8f){mother.Pose(old,memoryTarget-old,0);return true;}
  pathTime-=dt;if(pathTime<=0){motherStep=routes.Next(old,memoryTarget);pathTime=.25f;}
  mother.MoveToward(motherStep,2.65f,dt);
  if(FlatDistance(old,mother.Root.position)>.01f){memoryFootTime-=dt;if(memoryFootTime<=0){motherSteps.PlayOneShot(step,.95f);memoryFootTime=.48f;}}
  return true;
 }
}
}
