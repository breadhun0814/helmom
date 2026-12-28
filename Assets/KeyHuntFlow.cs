using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 ChaseKeyRun keyRun;int ambushStage;float ambushTime,keyScareTime;AudioSource keyAudio;AudioClip keyNoise;GameObject ambushCar;Light[] ambushLights;
 int keyAttempt;bool quickRetry;
 void RestartAfterClassroomCapture(){
  ResetEchoes();
  ResetSupplies();StarterKit(false);
  int[] previous=keyRun?.Spawns;int seenAmbush=ambushStage>0?2:0;
  ResetReturnRun();memoryInvestigating=false;memoryCooldown=4;routeBand=-1;
  keyAttempt++;keyRun?.Dispose();Physics.SyncTransforms();keyRun=new ChaseKeyRun(ChaseKeyRun.Reroll(previous));ambushStage=seenAmbush;ambushTime=keyScareTime=0;
  if(ambushCar!=null)ambushCar.SetActive(false);keyAudio?.Stop();voice.Stop();if(cover!=null)ExitCover();
  firstExit=pursued=motherLeftCar=true;rearEscaped=true;lessonSeated=false;storyPhone=true;storyInjured=storyEscorted=false;quickRetry=true;
  mother.Pose(Car+Vector3.forward*1.8f,Vector3.forward,0);mother.Show(true);District.DriverDoor(58);mode=Mode.Search;exposure=chaseTime=unseenTime=searchTime=0;graceTime=4;captureReveal=exitCutscene=0;walkingVelocity=Vector3.zero;
  ChangeStory(StoryStage.Pursuit);Go(Zone.AcademyHall,Interiors.HallClassDoor,170);voice.Stop();hud.AdvanceTransition(1);hud.ReturnPlan(false,-1,-1,false,3,0);hud.Sketch(false,player.transform.position,routeUses);
  Announce("열쇠 0 / 5 · 위치가 바뀌었다. 바로 학원 출입구로 달려가자.",2);SaveGame();
 }
 void RestartKeyHuntAfterCapture(){
  ResetEchoes();
  ResetSupplies();StarterKit(false);
  ResetReturnRun();
  memoryInvestigating=false;memoryCooldown=4;routeBand=-1;
  int[] old=keyRun?.Spawns;keyAttempt++;keyRun?.Dispose();Physics.SyncTransforms();keyRun=new ChaseKeyRun(ChaseKeyRun.Reroll(old));ambushStage=0;ambushTime=0;keyScareTime=0;if(ambushCar!=null)ambushCar.SetActive(false);keyAudio?.Stop();voice.Stop();if(cover!=null)ExitCover();
  Go(Zone.Street,AcademyDoor+Point(.21f,-.5f,.02f),0);mother.Pose(Car+Vector3.forward*1.8f,player.transform.position-Car,0);mother.Show(true);ChangeStory(StoryStage.Pursuit);graceTime=4;Announce("엄마에게 잡혔다. 모은 열쇠를 모두 빼앗겼다. 열쇠 0 / 5 · 위치가 바뀌었다. 다시 탈출하자.",4);SaveGame();
 }
 void PrepareKeyHunt(){if(keyRun==null){Physics.SyncTransforms();keyRun=new ChaseKeyRun();}keyRun.Active(true);if(keyAudio==null){keyAudio=player.gameObject.AddComponent<AudioSource>();keyAudio.spatialBlend=0;keyAudio.volume=.55f;keyNoise=MakeKeyNoise();}}
 void RestoreKeyHunt(SavePoint save){if(keyRun!=null)keyRun.Dispose();keyRun=new ChaseKeyRun(save.KeyLayout>=2&&save.KeyLayout<=3?save.KeySpawns:null,save.KeyMask);ambushStage=save.AmbushStage==2?2:0;ambushTime=0;keyScareTime=0;keyAttempt++;if(ambushCar!=null)ambushCar.SetActive(false);}
 Vector3 MapPosition(){
  if(zone==Zone.Street)return cover==null?player.transform.position:hiddenExit;
  if(zone==Zone.SnackShop)return Interiors.SnackEntrance;
  if(zone==Zone.CityInterior&&currentBuilding>=0&&!CityDistrict.Buildings[currentBuilding].FromHall)return CityDistrict.Buildings[currentBuilding].Entrance;
  return AcademyDoor;
 }
 void TickKeyHunt(float dt){
  bool active=storyStage==StoryStage.Pursuit;if(keyRun!=null)keyRun.Active(active);hud.Keys(keyRun?.Count??0,active,keyScareTime);keyScareTime=Mathf.Max(0,keyScareTime-dt);TickMotherMemory(dt);hud.Sketch(active&&journalOpen,MapPosition(),routeUses);if(active&&journalOpen&&keyRun!=null)hud.MapKeys(keyRun.Spawns,keyRun.Mask);
  TickReturnRun(dt,active);TickSupplies(dt,active);TickStreetJump(dt,active);if(TickEchoes(dt,active))return;if(!active)return;PrepareKeyHunt();keyRun.Animate(Time.time);
  if((zone==Zone.Street||zone==Zone.CityInterior||zone==Zone.AcademyHall)&&cover==null&&keyRun.Collect(player.transform.position))KeyScare(keyRun.Count);
  if(ambushStage==0&&zone==Zone.Street&&player.transform.position.z>1.3f&&player.transform.position.z<5.1f){ambushStage=1;ambushTime=3;Announce("차 잠금 소리가 앞에서 났다. 벽에 전조등이 비친다. 큰길 대신 골목 경사로나 놀이터 계단으로 돌아가자.",4);ShowAmbushCar();keyAudio.PlayOneShot(carDoor,.65f);}
  if(ambushStage==1&&zone==Zone.Street){ambushTime-=dt;if(ambushTime<=0){ambushStage=2;if(ambushCar!=null)ambushCar.SetActive(false);Announce("엄마가 익숙한 길 끝에서 기다린다. “거기로 갈 줄 알았어.”",4);if(cover==null){Vector3 spot=Point(4,13.5f,-1.37f);if(FlatDistance(spot,player.transform.position)<4)spot=Point(0,20.2f,-1.37f);if(FlatDistance(spot,player.transform.position)>4){mother.Pose(spot,player.transform.position-spot,0);BeginChase(player.transform.position,"엄마가 앞길에서 기다린다. 거기로 갈 줄 알았다는 듯 손짓한다. 골목이나 계단으로 우회하자.");graceTime=2.2f;}}}}
  if(ambushLights!=null)foreach(var light in ambushLights)light.intensity=ambushStage==1?2+Mathf.Sin(Time.time*8)*.4f:0;
 }
 void KeyScare(int count){
  if(count<5)Give(new[]{1,3,5,0}[count-1]);
  keyScareTime=count==3?.65f:count==5?1.5f:count==4?.9f:0;keyAudio.pitch=1;
  string[] moments={"도윤  잠깐, 엄마가 왜 둘이야…?  [8 선택 · F 켜기] 분신에 손전등 비추기","뒤에서 발소리가 세 번 따라왔다. 돌아보자 소리가 멎었다.","서진  도윤아, 거기 있었어?","가로등이 깜빡이고, 엄마가 마지막으로 본 곳을 향해 발걸음을 재촉한다.","마지막 열쇠가 맞물렸다. 은하분식 옆 통로를 열 수 있다. 엄마가 달려온다."};
  Announce(moments[count-1],4.2f);
  if(count==1){keyAudio.PlayOneShot(carDoor,.7f*PauseMenu.EffectsVolume);keyAudio.PlayOneShot(keyNoise,.35f*PauseMenu.EffectsVolume);}
  if(count==2){StartCoroutine(BehindSteps(player.transform.position-player.transform.forward*2));Announce("도윤  또 늘었어. 빛을 비춰도 계속 걸어오는 쪽이 진짜야.",4);}
  if(count==3){Announce("바로 곁에서 문이 열린다. 약 5m 앞에 또 다른 엄마가 나타난다. 뛰어!",4);graceTime=Mathf.Max(graceTime,3);}
  if(count==3)keyAudio.PlayOneShot(Resources.Load<AudioClip>("Voices/v016"),PauseMenu.VoiceVolume);
  if(count==4){ExcludeGiants();StartCoroutine(FlickerWarning());Announce("엄마들이 세 배로 커졌다. 이제 건물 안까지는 못 들어와. 후문을 찾아보자.",4);}
  if(count==5){StartCoroutine(UnlockAlarm());StartFinalReturn();}
  if(count==4&&cover==null){BeginChase(PursuitAnchor(),"가로등에서 전기 튀는 소리가 난다. 엄마가 열쇠 소리를 들었다.");graceTime=Mathf.Max(graceTime,2);}
 }
 void ShowAmbushCar(){if(ambushCar==null){var carRoot=District.Vehicle(10.5f,3.1f,0,new Color(.12f,.15f,.16f));ambushCar=carRoot.gameObject;ambushCar.name="앞길에서 기다리는 엄마 차";carRoot.rotation=Quaternion.Euler(0,180,0);ambushLights=new Light[2];for(int i=0;i<2;i++){var light=new GameObject("매복 차량 전조등").AddComponent<Light>();light.transform.SetParent(carRoot,false);light.transform.localPosition=new Vector3(i==0?-.6f:.6f,.6f,1.85f);light.type=LightType.Spot;light.spotAngle=55;light.range=15;ambushLights[i]=light;}}ambushCar.SetActive(true);}
 System.Collections.IEnumerator BehindSteps(Vector3 at){int attempt=keyAttempt;for(int i=0;i<3;i++){if(attempt!=keyAttempt)yield break;AudioSource.PlayClipAtPoint(step,at,.8f*PauseMenu.EffectsVolume);yield return new WaitForSeconds(.22f);}}
 System.Collections.IEnumerator FlickerWarning(){if(WatchPrefs.gentle)yield break;int attempt=keyAttempt;var clip=MakeEventTone(false);var light=new GameObject("열쇠 이벤트 깜빡이는 가로등").AddComponent<Light>();light.transform.position=player.transform.position+Vector3.up*2.5f;light.range=8;light.color=new Color(.75f,.87f,1);for(int i=0;i<4;i++){if(attempt!=keyAttempt)break;light.intensity=i%2==0?3:0;if(i%2==0){if(keyAudio!=null)keyAudio.PlayOneShot(clip,.5f*PauseMenu.EffectsVolume);else AudioSource.PlayClipAtPoint(clip,player.transform.position,.5f*PauseMenu.EffectsVolume);}yield return new WaitForSeconds(.32f);}Destroy(light.gameObject);Destroy(clip);}
 System.Collections.IEnumerator UnlockAlarm(){int attempt=keyAttempt;var clip=MakeEventTone(true);for(int i=0;i<5;i++){if(attempt!=keyAttempt)break;keyAudio.PlayOneShot(clip,(.35f+i*.08f)*PauseMenu.EffectsVolume);yield return new WaitForSeconds(.18f);}yield return new WaitForSeconds(.35f);Destroy(clip);}
 static AudioClip MakeEventTone(bool unlock){const int rate=22050;var data=new float[rate/4];uint noise=12345;for(int i=0;i<data.Length;i++){float t=i/(float)rate;noise=1664525*noise+1013904223;float n=(noise&65535)/32767.5f-1;data[i]=unlock?(Mathf.Sin(t*4200)+Mathf.Sin(t*6790))*.22f*Mathf.Exp(-t*24):n*.4f*Mathf.Exp(-t*16)*(Mathf.Sin(t*630)>0?1:.15f);}var clip=AudioClip.Create(unlock?"다섯 자물쇠 해제":"가로등 전기 스파크",data.Length,1,rate,false);clip.SetData(data,0);return clip;}
 static AudioClip MakeKeyNoise(){const int rate=22050;var samples=new float[rate];for(int i=0;i<samples.Length;i++){float t=i/(float)rate;float pulse=Mathf.Exp(-t*7);samples[i]=(Mathf.Sin(t*1733)*.18f+Mathf.Sin(t*283)*.16f+Mathf.Sin(t*71)*.12f)*pulse;}var clip=AudioClip.Create("열쇠 공포 효과음",samples.Length,1,rate,false);clip.SetData(samples,0);return clip;}
}
}
