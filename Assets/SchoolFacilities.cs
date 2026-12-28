using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 int schoolHideFixture=-1;static readonly Dictionary<int,AudioClip> facilitySounds=new Dictionary<int,AudioClip>();
 static AudioClip FacilitySound(int kind){if(facilitySounds.TryGetValue(kind,out var clip))return clip;int rate=22050;var data=new float[rate*(kind==1?2:1)];uint seed=721;for(int i=0;i<data.Length;i++){seed=1664525*seed+1013904223;float noise=(seed&65535)/32767.5f-1,t=i/(float)rate;data[i]=kind==0?noise*.17f+Mathf.Sin(t*780)*.025f:kind==1?(noise*.25f+Mathf.Sin(t*110)*.12f)*Mathf.Exp(-t*.7f):Mathf.Sin(t*(kind==2?680:1050))*.15f*Mathf.Exp(-t*4);}clip=AudioClip.Create(kind==0?"수전의 흐르는 물":kind==1?"화장실 물 내림":"학교 설비 소리",data.Length,1,rate,false);clip.SetData(data,0);facilitySounds[kind]=clip;return clip;}
 void SchoolNoise(Vector3 at,float duration,bool loud=false){AudioSource.PlayClipAtPoint(FacilitySound(loud?2:1),at+Vector3.up*.8f,PauseMenu.EffectsVolume*.6f);if(loud||Vector3.Distance(mother.Root.position,at)<24){schoolSound=at;schoolSoundTime=duration;schoolSearch=0;schoolPath.Clear();schoolPathTime=0;}}
 bool UseSchoolFixture(SchoolFixture a,Vector3 p){if(a==null)return false;switch(a.Kind){
 case SchoolFixtureKind.Door:if(a==followWorld.StaffDoor&&SchoolCount<5){Announce("교무실이 잠겨 있다. 학교 열쇠 "+SchoolCount+" / 5",2);return true;}if(a.Locked){Announce("안쪽에서 잠겨 있다.",2);return true;}if(!followWorld.SetDoor(a,!a.On)){Announce("문 앞을 비운 뒤 닫자.",2);return true;}AudioSource.PlayClipAtPoint(FacilitySound(3),a.At,PauseMenu.EffectsVolume*.3f);if(a.On&&a!=followWorld.StaffDoor)DoorShadow(a.At);Announce(a.On?"문을 열었다.":"문을 닫았다. 엄마는 일반 문을 다시 열 수 있다.",2);break;
 case SchoolFixtureKind.Lock:if(a.Door==null)return false;if((p.z-a.Door.Closed.z)*a.Sign<.45f){Announce("칸 안으로 들어가 잠금장치를 사용하자.",2);return true;}if(a.Door.Locked){a.Door.Locked=false;followWorld.SetDoor(a.Door,true);schoolHidden=false;schoolHideFixture=-1;Announce("잠금을 풀고 나갈 준비를 했다.",2);}else{if(!followWorld.SetDoor(a.Door,false)){Announce("문에서 조금 떨어져 잠그자.",2);return true;}a.Door.Locked=true;schoolHidden=true;schoolHideFixture=followWorld.Fixtures.IndexOf(a);LoseCampusTrail();walkingVelocity=Vector3.zero;Announce("칸 문을 잠그고 몸을 낮췄다. 위치 전송이 차단됐다.",3);}break;
 case SchoolFixtureKind.Tap:a.On=!a.On;a.Time=6;a.Target.gameObject.SetActive(a.On);if(a.On){a.Audio.clip=FacilitySound(0);a.Audio.volume=.28f*PauseMenu.EffectsVolume;a.Audio.Play();if(Vector3.Distance(mother.Root.position,a.At)<24){schoolSound=a.At;schoolSoundTime=6;schoolSearch=0;schoolPath.Clear();}}else a.Audio.Stop();Announce(a.On?"수도에서 물이 흐른다. 물소리로 근처 엄마를 유인할 수 있다.":"수도를 잠갔다.",3);break;
 case SchoolFixtureKind.Flush:SchoolNoise(a.At,7);Announce("물 내리는 소리가 화장실에 울린다.",3);break;
 case SchoolFixtureKind.Light:a.On=!a.On;followWorld.UpdateFixtureLight(a);AudioSource.PlayClipAtPoint(FacilitySound(3),a.At,.2f*PauseMenu.EffectsVolume);Announce(a.Label+" · "+(a.On?"켜짐":"꺼짐"),2);break;
 case SchoolFixtureKind.Alarm:SchoolNoise(a.At,10,true);Announce(a.Note+" 소리가 나는 동안 다른 계단으로 돌아가자.",4);break;
 case SchoolFixtureKind.Supply:if(a.Used){Announce("이미 챙긴 보급함이다.",2);return true;}a.Used=true;if(a.Target!=null)a.Target.gameObject.SetActive(false);Give(1);cans=Mathf.Min(5,cans+2);schoolGrace=Mathf.Max(schoolGrace,3);Announce("빈 캔과 점프 캡슐을 챙겼다. 잠깐 숨을 돌릴 수 있다.",3);break;
 case SchoolFixtureKind.Cooler:if(a.Time>0){Announce(Mathf.CeilToInt(a.Time)+"초 뒤에 다시 마실 수 있다.",2);return true;}a.Time=30;CatchBreath(.5f);speedBoost=Mathf.Max(6,speedBoost);Announce("물을 마시고 숨을 골랐다. 6초 동안 발걸음이 빨라진다.",3);break;
 case SchoolFixtureKind.Read:Announce(a.Note,6);break;
 }SaveGame();return true;}
}
}
