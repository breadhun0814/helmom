using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 float quietBuff,revealBuff;
 bool RecorderLure(){if(zone!=Zone.Street||cover!=null){Announce("바깥 빈 바닥을 향해 사용하자.",2);return false;}Vector3 at=eyes.transform.position+eyes.transform.forward*8;if(!WalkGrid.Floor(at,out var safe))return false;AudioSource.PlayClipAtPoint(CanSound(),safe,PauseMenu.EffectsVolume);CanLanded(safe);EchoSound(safe,8);return true;}
 readonly int[] supplies=new int[7];readonly Dictionary<int,GameObject> supplyModels=new Dictionary<int,GameObject>();int supplyPicked,mutationStage=-1;float speedBoost,jumpBoost,signalBlock,trackingClock=15,trackingTime;Vector3 trackingTarget;bool airJumpUsed,trackingWarned;
 static readonly string[] SupplyNames={"질주 음료","점프 캡슐","신호 방해기","캔 꾸러미","녹음 미끼","소음 완충 패드","길찾기 스캐너"};
 int SupplyKind(int building)=>building==21?1:building==4||building==19||building==20?0:building==5||building==6||building==10?2:building%4==0?3:building%4==1?4:building%4==2?5:6;
 void SaveSupplies(SavePoint s){s.Supplies=(int[])supplies.Clone();s.SupplyPicked=supplyPicked;s.Buffs=new[]{speedBoost,jumpBoost,signalBlock};s.TrackingClock=trackingClock;s.QuietBuff=quietBuff;s.RevealBuff=revealBuff;}
 void RestoreSupplies(SavePoint s){for(int i=0;i<supplies.Length;i++)supplies[i]=s.Supplies!=null&&i<s.Supplies.Length?Mathf.Clamp(s.Supplies[i],0,9):0;quietBuff=Mathf.Clamp(s.QuietBuff,0,20);revealBuff=Mathf.Clamp(s.RevealBuff,0,12);supplyPicked=s.SupplyPicked;speedBoost=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[0],0,20):0;jumpBoost=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[1],0,25):0;signalBlock=s.Buffs!=null&&s.Buffs.Length>=3?Mathf.Clamp(s.Buffs[2],0,30):0;trackingClock=s.TrackingClock>0?Mathf.Clamp(s.TrackingClock,1,15):15;trackingTime=0;trackingWarned=false;foreach(var pair in supplyModels)pair.Value.SetActive((supplyPicked&(1<<pair.Key))==0);mutationStage=-1;}
 void ResetSupplies(){for(int i=0;i<supplies.Length;i++)supplies[i]=0;quietBuff=revealBuff=0;supplyPicked=0;speedBoost=jumpBoost=signalBlock=trackingTime=0;trackingClock=15;trackingWarned=false;airJumpUsed=false;mutationStage=-1;foreach(var item in supplyModels.Values)item.SetActive(true);}
 void EnsureSupply(){
  if(zone!=Zone.CityInterior||currentBuilding<0||(supplyPicked&(1<<currentBuilding))!=0||supplyModels.ContainsKey(currentBuilding))return;
  Vector3 p=KeySites.RoomPoint(currentBuilding,2);if(keyRun!=null)for(int variant=3;variant<14;variant++){bool close=false;for(int i=0;i<5;i++)if(keyRun.InLocation(i,currentBuilding)&&WalkGrid.Flat(p,keyRun.Position(i))<1.2f)close=true;if(!close)break;p=KeySites.RoomPoint(currentBuilding,variant);}
  int type=SupplyKind(currentBuilding);var root=new GameObject("도주 보급품 "+SupplyNames[type]);root.transform.SetParent(CityDistrict.Buildings[currentBuilding].InteriorRoot.transform,true);root.transform.position=p;var previous=District.BuildParent;District.BuildParent=root.transform;
  Color tint=type==0?new Color(.35f,.65f,.8f):type==1?new Color(.72f,.35f,.65f):type==2?new Color(.2f,.35f,.36f):new Color(.62f,.61f,.52f);
  if(type<2){District.Shape("보급품 병",PrimitiveType.Cylinder,p+Vector3.up*.21f,new Vector3(.15f,.19f,.15f),tint);District.Shape("병 뚜껑",PrimitiveType.Cylinder,p+Vector3.up*.42f,new Vector3(.10f,.025f,.10f),Color.white);District.Box("병 라벨",p+new Vector3(0,.23f,-.079f),new Vector3(.11f,.14f,.009f),Color.white);}
  else{District.Box("보급품 본체",p+Vector3.up*.2f,new Vector3(.29f,.3f,.2f),tint);District.Box("보급품 표시창",p+new Vector3(0,.23f,-.105f),new Vector3(.16f,.08f,.01f),new Color(.55f,.8f,.6f));}
  District.BuildParent=previous;var label=new GameObject("보급품 안내").AddComponent<TextMesh>();label.transform.SetParent(root.transform,true);label.transform.position=p+Vector3.up*.7f;label.font=District.KoreanFont;label.fontSize=40;label.characterSize=.014f;label.anchor=TextAnchor.MiddleCenter;label.text="E · "+SupplyNames[type];label.color=Color.white;label.GetComponent<Renderer>().sharedMaterial=District.WorldText;supplyModels[currentBuilding]=root;
 }
 bool PickupSupply(Vector3 at){if(!supplyModels.TryGetValue(currentBuilding,out var model)||!model.activeSelf||WalkGrid.Flat(at,model.transform.position)>1.4f)return false;int kind=SupplyKind(currentBuilding);supplies[kind]=Mathf.Min(9,supplies[kind]+1);supplyPicked|=1<<currentBuilding;model.SetActive(false);Announce(SupplyNames[kind]+" 획득 · F"+(kind+1)+"로 사용",3);return true;}
 bool UseSupply(int kind){if(kind<0||kind>=supplies.Length||supplies[kind]<=0||kind==3&&cans>=5)return false;if(kind==4&&!RecorderLure())return false;supplies[kind]--;if(kind==0)speedBoost=20;if(kind==1){jumpBoost=25;airJumpUsed=false;}if(kind==2)signalBlock=30;if(kind==3)cans=Mathf.Min(5,cans+2);if(kind==5)quietBuff=20;if(kind==6)revealBuff=12;Announce(SupplyNames[kind]+" 사용",2);return true;}
 void SendTracking(){
  trackingClock=15;trackingWarned=false;if(newPhone){trackingTime=0;return;}
  if(signalBlock>0){Announce("신호 방해기가 위치 전송을 막았다.",2);return;}
  trackingTarget=cover!=null?hiddenExit:PursuitAnchor();trackingTime=10;lastSeen=trackingTarget;memoryInvestigating=false;mode=Mode.Search;searchTime=0;pathTime=0;Phone("엄마","위치 확인했어. 그 근처에서 기다려.");Announce("휴대폰 위치가 전송됐다. 엄마들이 마지막 위치로 온다. 다른 길로 옮기자.",4);graceTime=Mathf.Max(graceTime,2);
 }
 void TickSupplies(float dt,bool active){
  if(!active){mother.Mutation(0);mutationStage=-1;hud.EscapeTools(false,supplies,0,0,0,15);return;}
  quietBuff=Mathf.Max(0,quietBuff-dt);revealBuff=Mathf.Max(0,revealBuff-dt);speedBoost=Mathf.Max(0,speedBoost-dt);jumpBoost=Mathf.Max(0,jumpBoost-dt);signalBlock=Mathf.Max(0,signalBlock-dt);trackingTime=Mathf.Max(0,trackingTime-dt);trackingClock-=dt;
  if(trackingClock<=3&&!trackingWarned&&signalBlock<=0){trackingWarned=true;Announce("위치 전송까지 3초. 신호 방해기가 있으면 F3로 사용하자.",2);}
  if(trackingClock<=0)SendTracking();for(int i=0;i<supplies.Length;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.F1+i)))UseSupply(i);EnsureSupply();
  foreach(var pair in supplyModels)if(pair.Value.activeInHierarchy){var text=pair.Value.GetComponentInChildren<TextMesh>();if(text!=null)text.transform.rotation=Quaternion.LookRotation(text.transform.position-eyes.transform.position);}
  int stage=keyRun?.Count??0;mother.Mutation(stage);routes.BodySize(stage);if(stage!=mutationStage){mutationStage=stage;pathTime=0;}
  hud.EscapeTools(true,supplies,speedBoost,jumpBoost,signalBlock,trackingClock,quietBuff,revealBuff);if(revealBuff>0&&keyRun!=null){int best=-1;float distance=float.PositiveInfinity;for(int i=0;i<5;i++)if((keyRun.Mask&(1<<i))==0){float d=WalkGrid.Flat(PursuitAnchor(),KeySites.Anchor(keyRun.Spawns[i]));if(d<distance){distance=d;best=i;}}if(best>=0){hud.IndoorHint(eyes,KeySites.Hint(keyRun.Spawns[best])+" · "+Mathf.CeilToInt(distance)+"m",KeySites.Anchor(keyRun.Spawns[best])+Vector3.up*2);}}
 }
}
}

