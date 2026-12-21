using System.Collections;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 int cans=3,guardRoute=-1,chosenRoute=-1;int[] lureUses=new int[3];
 bool finalReturn,lurePending;float lureCooldown,lureTime,returnLead,returnStepTime;
 Vector3 lureTarget;AudioClip canClatter;
 void SaveReturnRun(SavePoint s){s.LureState=true;s.Cans=cans;s.LureUses=(int[])lureUses.Clone();s.FinalReturn=finalReturn;s.GuardRoute=guardRoute;s.ChosenRoute=chosenRoute;}
 void RestoreReturnRun(SavePoint s){
  cans=s.LureState?Mathf.Clamp(s.Cans,0,5):3;lureUses=new int[3];if(s.LureUses!=null)for(int i=0;i<Mathf.Min(3,s.LureUses.Length);i++)lureUses[i]=Mathf.Clamp(s.LureUses[i],0,99);
  finalReturn=s.FinalReturn&&keyRun!=null&&keyRun.Complete;guardRoute=finalReturn?Mathf.Clamp(s.GuardRoute,0,1):-1;chosenRoute=finalReturn?Mathf.Clamp(s.ChosenRoute,-1,1):-1;
  lureTime=lureCooldown=0;lurePending=false;returnLead=3;if(finalReturn){ambushStage=2;memoryInvestigating=false;}
 }
 void ResetReturnRun(){cans=3;finalReturn=false;guardRoute=chosenRoute=-1;lureTime=lureCooldown=0;lurePending=false;}
 void TickReturnRun(float dt,bool active){
  lureCooldown=Mathf.Max(0,lureCooldown-dt);
  if(!active){lureTime=0;hud.ReturnPlan(false,-1,-1,false,cans,0);return;}
  if(keyRun!=null&&keyRun.Complete&&!finalReturn)StartFinalReturn();
  if(!journalOpen&&zone==Zone.Street&&Input.GetKeyDown(KeyCode.Q))ThrowCan();
  if(finalReturn&&zone==Zone.Street&&cover==null){var p=player.transform.position;if(p.z>3&&p.z<11){int route=p.x< -2?0:p.x>2?1:-1;if(route>=0&&route!=chosenRoute){chosenRoute=route;Announce(route==guardRoute?"엄마가 지키는 길을 선택했다. 캔 소리로 유인하거나 J를 보고 다른 길로 돌아가자.":"스케치에서 찾은 반대쪽 우회로다. 이 길로 은하분식에 돌아가자.",3);}}}
  hud.ReturnPlan(true,finalReturn?guardRoute:-1,chosenRoute,lureTime>0,cans,lureCooldown);
 }
 void StartFinalReturn(){
  if(finalReturn)return;finalReturn=true;guardRoute=routeUses[0]>=routeUses[1]?0:1;chosenRoute=-1;returnLead=3;memoryInvestigating=false;ambushStage=2;if(ambushCar!=null)ambushCar.SetActive(false);mode=Mode.Search;searchTime=0;pathTime=0;graceTime=Mathf.Max(graceTime,3);
  string caption="서진  네가 늘 다니는 길에서 기다릴게.";
  Announce("열쇠 5 / 5 · 마지막 귀환\n엄마가 "+(guardRoute==0?"골목 경사로":"놀이터 계단")+" 쪽으로 향한다. J 스케치의 반대 길을 보거나 Q로 소리를 내자.",6);voice.Play(caption,mother.Root,.3f);
 }
 bool ThrowCan(){
  if(storyStage!=StoryStage.Pursuit||zone!=Zone.Street||cover!=null||lurePending)return false;
  if(cans<=0){Announce("빈 캔을 모두 썼다. J 스케치에서 다른 길을 찾자.",2);return false;}
  if(lureCooldown>0){Announce("발소리를 듣고 잠깐 기다린 뒤 다시 던지자.",2);return false;}
  var ray=new Ray(eyes.transform.position,eyes.transform.forward);Vector3 at=ray.GetPoint(8);
  if(Physics.Raycast(ray,out var hit,8,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))at=hit.point+hit.normal*.25f;
  if(!Physics.Raycast(at+Vector3.up*2,Vector3.down,out var floor,8,1<<9,QueryTriggerInteraction.Ignore)){Announce("캔을 던질 바닥을 바라보자.",2);return false;}
  at=floor.point+Vector3.up*.09f;
  if(Physics.CheckSphere(at,.09f,1<<8,QueryTriggerInteraction.Ignore)||FlatDistance(player.transform.position,at)<1){Announce("조금 떨어진 빈 바닥을 향해 던지자.",2);return false;}
  cans--;lureCooldown=6;lurePending=true;StartCoroutine(FlyCan(eyes.transform.position+eyes.transform.forward*.3f,at,keyAttempt));return true;
 }
 IEnumerator FlyCan(Vector3 start,Vector3 end,int attempt){
  var can=GameObject.CreatePrimitive(PrimitiveType.Cylinder);can.name="도윤이 던진 빈 캔";Destroy(can.GetComponent<Collider>());can.transform.localScale=new Vector3(.08f,.12f,.08f);can.GetComponent<Renderer>().material.color=new Color(.56f,.61f,.6f);
  float elapsed=0;while(elapsed<.55f){if(attempt!=keyAttempt||storyStage!=StoryStage.Pursuit){lurePending=false;Destroy(can);yield break;}elapsed+=Time.deltaTime;float t=Mathf.Clamp01(elapsed/.55f);can.transform.position=Vector3.Lerp(start,end,t)+Vector3.up*Mathf.Sin(t*Mathf.PI)*1.1f;can.transform.rotation=Quaternion.Euler(t*700,0,t*230);yield return null;}
  lurePending=false;can.transform.position=end;CanLanded(end);Destroy(can,8);
 }
 bool CanLanded(Vector3 at){
  if(canClatter==null)canClatter=CanSound();
  var sound=new GameObject("캔이 바닥에 부딪힌 소리").AddComponent<AudioSource>();sound.transform.position=at;sound.spatialBlend=1;sound.rolloffMode=AudioRolloffMode.Linear;sound.minDistance=2;sound.maxDistance=26;sound.PlayOneShot(canClatter,PauseMenu.EffectsVolume);Destroy(sound.gameObject,2);
  if(storyStage!=StoryStage.Pursuit)return false;
  bool mainHears=zone==Zone.Street&&!SeesPlayer(player.transform.position)&&FlatDistance(mother.Root.position,at)<=24;bool echoesHear=AnyEchoHears(at);
  if(!mainHears&&!echoesHear){Announce("캔은 떨어졌지만 엄마의 주의를 돌리지 못했다. 시야 밖에서 가까운 곳에 던져야 한다.",3);return false;}
  int sector=at.x< -2?0:at.x>2?1:2;int used=lureUses[sector]++;
  if(used>=2){Announce("서진  또 그 소리네. 이번에는 안 속아.",3);return false;}
  float duration=used==0?8:4;EchoSound(at,duration);lureTarget=at;lureTime=mainHears?duration:0;memoryInvestigating=false;mode=Mode.Search;searchTime=0;pathTime=0;returnStepTime=0;
  string caption="서진  저쪽에서 무슨 소리가 났지?";Announce(caption+"\n엄마가 캔 소리를 확인한다. 지금 다른 길로 이동하자.",3);voice.Play(caption,mother.Root,.3f);return true;
 }
 bool ReturnMother(Vector3 location,float dt,bool sees){
  if(storyStage!=StoryStage.Pursuit||(!finalReturn&&lureTime<=0&&trackingTime<=0))return false;
  if(sees&&cover==null){lureTime=0;return false;}
  Vector3 target;
  if(lureTime>0){target=lureTarget;lureTime=Mathf.Max(0,lureTime-dt);}
  else if(trackingTime>0)target=trackingTarget;
  else{if(zone!=Zone.Street)return false;returnLead=Mathf.Max(0,returnLead-dt);if(returnLead>0)return true;target=guardRoute==0?new Vector3(-4.8f,-1.4f,12.5f):new Vector3(4,-1.4f,10.8f);}
  var old=mother.Root.position;if(FlatDistance(old,target)<.8f){mother.Pose(old,target-old,0);return true;}
  pathTime-=dt;if(pathTime<=0){motherStep=routes.Next(old,target);pathTime=.25f;}mother.MoveToward(motherStep,2.9f,dt);
  if(FlatDistance(old,mother.Root.position)>.01f){returnStepTime-=dt;if(returnStepTime<=0){motherSteps.PlayOneShot(step,.95f);returnStepTime=.43f;}}
  return true;
 }
 static AudioClip CanSound(){const int rate=22050;var data=new float[rate];for(int i=0;i<data.Length;i++){float t=i/(float)rate;float wave=Mathf.Sin(t*7280)+.55f*Mathf.Sin(t*11430);float envelope=Mathf.Exp(-t*32)+.7f*Mathf.Exp(-Mathf.Abs(t-.21f)*45)+.4f*Mathf.Exp(-Mathf.Abs(t-.44f)*48);data[i]=wave*envelope*.22f;}var clip=AudioClip.Create("빈 캔 세 번 구르는 소리",rate,1,rate,false);clip.SetData(data,0);return clip;}
}
}