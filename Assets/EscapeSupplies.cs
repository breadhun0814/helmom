using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 float quietBuff,revealBuff;
 bool RecorderLure(){if(zone!=Zone.Street||cover!=null){Announce("바깥 빈 바닥을 향해 사용하자.",2);return false;}Vector3 at=eyes.transform.position+eyes.transform.forward*8;if(Physics.Linecast(eyes.transform.position,at,1<<8)||!WalkGrid.Floor(at,out var safe))return false;AudioSource.PlayClipAtPoint(CanSound(),safe,PauseMenu.EffectsVolume);CanLanded(safe);EchoSound(safe,8);return true;}
 readonly int[] supplies=new int[6];readonly Dictionary<int,GameObject> supplyModels=new Dictionary<int,GameObject>();int supplyPicked,mutationStage=-1;float speedBoost,jumpBoost,signalBlock,trackingClock=15,trackingTime;Vector3 trackingTarget;bool airJumpUsed,trackingWarned;
 static readonly string[] SupplyNames={"질주 음료","점프 캡슐","신호 방해기","캔 꾸러미","녹음 미끼","길찾기 스캐너"};
 int SupplyKind(int building)=>building==21?1:building==4||building==19||building==20?0:building==5||building==6||building==10?2:building%4==0?3:building%4==1?4:building%4==2?1:5;
 void SaveSupplies(SavePoint s){s.Supplies=(int[])supplies.Clone();s.SupplyPicked=supplyPicked;s.Buffs=new[]{speedBoost,jumpBoost,signalBlock};s.TrackingClock=trackingClock;s.QuietBuff=quietBuff;s.RevealBuff=revealBuff;}
 void RestoreSupplies(SavePoint s){ResetPressure();for(int i=0;i<supplies.Length;i++)supplies[i]=s.Supplies!=null&&i<s.Supplies.Length?Mathf.Clamp(s.Supplies[i==5&&s.Supplies.Length==7?6:i],0,9):0;quietBuff=Mathf.Clamp(s.QuietBuff,0,20);revealBuff=Mathf.Clamp(s.RevealBuff,0,12);supplyPicked=s.SupplyPicked;speedBoost=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[0],0,20):0;jumpBoost=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[1],0,25):0;signalBlock=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[2],0,30):0;trackingClock=s.TrackingClock>0?Mathf.Clamp(s.TrackingClock,1,15):15;trackingTime=0;trackingWarned=false;foreach(var pair in supplyModels)pair.Value.SetActive((supplyPicked&(1<<pair.Key))==0);mutationStage=-1;}
 void ResetSupplies(){for(int i=0;i<supplies.Length;i++)supplies[i]=0;quietBuff=revealBuff=0;supplyPicked=0;speedBoost=jumpBoost=signalBlock=trackingTime=0;trackingClock=15;trackingWarned=false;airJumpUsed=false;mutationStage=-1;foreach(var item in supplyModels.Values)item.SetActive(true);}
 void EnsureSupply(){
  if(zone!=Zone.CityInterior||currentBuilding<0||(supplyPicked&(1<<currentBuilding))!=0||supplyModels.ContainsKey(currentBuilding))return;
  Vector3 p=KeySites.RoomPoint(currentBuilding,2);if(keyRun!=null)for(int variant=3;variant<14;variant++){bool close=false;for(int i=0;i<5;i++)if(keyRun.InLocation(i,currentBuilding)&&WalkGrid.Flat(p,keyRun.Position(i))<1.2f)close=true;if(!close)break;p=KeySites.RoomPoint(currentBuilding,variant);}
  int type=SupplyKind(currentBuilding);var root=new GameObject("도주 보급품 "+SupplyNames[type]);root.transform.SetParent(CityDistrict.Buildings[currentBuilding].InteriorRoot.transform,true);root.transform.position=p;KitModels.Make(type==5?6:type,root.transform,Vector3.up*.012f,1.65f);
  var label=new GameObject("보급품 안내").AddComponent<TextMesh>();label.transform.SetParent(root.transform,true);label.transform.position=p+Vector3.up*.51f;label.font=District.KoreanFont;label.fontSize=40;label.characterSize=.014f;label.anchor=TextAnchor.MiddleCenter;label.text="E · "+SupplyNames[type];label.color=Color.white;label.GetComponent<Renderer>().sharedMaterial=District.WorldText;supplyModels[currentBuilding]=root;
 }
 bool PickupSupply(Vector3 at){if(!supplyModels.TryGetValue(currentBuilding,out var model)||!model.activeSelf||WalkGrid.Flat(at,model.transform.position)>1.4f)return false;int kind=SupplyKind(currentBuilding);if(supplies[kind]>=9){Tip("같은 물품은 9개까지 가능합니다");return true;}Give(kind);supplyPicked|=1<<currentBuilding;model.SetActive(false);Announce(SupplyNames[kind]+" 획득 · "+(kind+1)+" 선택 · F 사용",3);return true;}
 bool UseSupply(int kind){if(kind<0||kind>=supplies.Length||supplies[kind]<=0||kind==3&&cans>=5)return false;if(kind==4&&!RecorderLure())return false;supplies[kind]--;if(kind==0){speedBoost=20;CatchBreath(1);}if(kind==1){jumpBoost=25;airJumpUsed=false;}if(kind==2){signalBlock=30;trackingTime=0;}if(kind==3)cans=Mathf.Min(5,cans+2);if(kind==5)revealBuff=12;return true;}
 void SendTracking(){
  trackingClock=15;trackingWarned=false;if(newPhone||cover!=null){trackingTime=0;return;}
  if(signalBlock>0){Announce("신호 방해기가 위치 전송을 막았다.",2);return;}
  trackingTarget=PursuitAnchor();trackingTime=10;lastSeen=trackingTarget;memoryInvestigating=false;mode=Mode.Search;searchTime=0;pathTime=0;var message=NextTrackingText();
  Phone("엄마",message);
  voice.TrackingMessage(message);
  Announce("휴대폰 위치가 전송됐다. 엄마들이 마지막 위치로 온다. 다른 길로 옮기자.",4);graceTime=Mathf.Max(graceTime,2);
 }
 void TickSupplies(float dt,bool active){
  if(!active){mother.Mutation(0);mutationStage=-1;return;}
  quietBuff=Mathf.Max(0,quietBuff-dt);revealBuff=Mathf.Max(0,revealBuff-dt);speedBoost=Mathf.Max(0,speedBoost-dt);jumpBoost=Mathf.Max(0,jumpBoost-dt);signalBlock=Mathf.Max(0,signalBlock-dt);trackingTime=Mathf.Max(0,trackingTime-dt);
  PackInput();
  trackingClock-=dt;
  if(trackingClock<=3&&!trackingWarned&&signalBlock<=0){
    trackingWarned=true;playerSteps.PlayOneShot(buzz,.36f*PauseMenu.EffectsVolume);
    Tip(supplies[2]>0?"3 선택 후 F  ·  전송 직전 차단":"위치 전송 임박  ·  전송 후 자리를 옮기자",2);
  }
  if(trackingClock<=0)SendTracking();
  EnsureSupply();
  foreach(var pair in supplyModels)if(pair.Value.activeInHierarchy){var text=pair.Value.GetComponentInChildren<TextMesh>();if(text!=null)text.transform.rotation=Quaternion.LookRotation(text.transform.position-eyes.transform.position);}
  int stage=keyRun?.Count??0;
  if(!TooBigForDoors&&(motherInside||followingExit))stage=0;
  else if(!TooBigForDoors&&PursuitSite>=0&&firstExit&&FlatDistance(mother.Root.position,FrontAt(PursuitSite))<9)stage=0;
  mother.Mutation(stage);routes.BodySize(mother.ActualStage);if(mother.ActualStage!=mutationStage){mutationStage=mother.ActualStage;pathTime=0;}
 }
}
}
