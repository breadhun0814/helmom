using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Sightline {
public sealed partial class Chapter2 {
 static bool beginAfterReload,returnToTitle;
 bool titleOpen;
 MainMenu mainMenu;
 void InitializeTitle(){
  bool forceTitle=returnToTitle;
  returnToTitle=false;
  if(!forceTitle&&!beginAfterReload&&Array.IndexOf(Environment.GetCommandLineArgs(),"-gallery-preview")>=0){
   ChangeStory(StoryStage.Confront);StarterKit(false);ChangeStory(StoryStage.Pursuit);
   Go(Zone.Street,new Vector3(37.88f,-1.343f,20.73f),0);
   pitch=aimPitch=-11;graceTime=7;outsideLast=player.transform.position;
   titleOpen=false;pause.TitleContext(false);TitleState(false);RenderView(0);
   Announce("달빛미술관  ·  1차 추격전 자유 체험",2.5f);
   if(Array.IndexOf(Environment.GetCommandLineArgs(),"-wait-player")>=0)SetPause(true);
   Debug.Log("GALLERY READY "+CityDistrict.Buildings[18].Name+" "+zone+" "+player.transform.position+" paused="+pause.Open);
#if HELMOM_QA
   if(Application.isBatchMode)StartCoroutine(PreviewCheck());
#endif
   return;
  }
  if(!forceTitle&&!beginAfterReload&&Array.IndexOf(Environment.GetCommandLineArgs(),"-snack-preview")>=0){
   ChangeStory(StoryStage.Decision);
   titleOpen=false;pause.TitleContext(false);TitleState(false);return;
  }
  bool lockerPreview=Array.IndexOf(Environment.GetCommandLineArgs(),"-locker-preview")>=0;
  if(!forceTitle&&(lockerPreview||Array.IndexOf(Environment.GetCommandLineArgs(),"-cleaner-preview")>=0)){
   ChangeStory(StoryStage.Confront);newPhone=true;BeginFollowup(5);
   titleOpen=false;pause.TitleContext(false);TitleState(false);
   foreach(var e in followWorld.Cabinets){
    if(!(lockerPreview?followWorld.PersonalAt(e.Key):followWorld.CleanerAt(e.Key))||followWorld.HidePoints[e.Key].y<10)continue;
    PlaceFollowPlayer(followWorld.HidePoints[e.Key]+Vector3.forward*.74f,180);
    SetCampusCover(e.Key);RenderView(.02f);break;
   }
   return;
  }
  if(!forceTitle&&Array.IndexOf(Environment.GetCommandLineArgs(),"-school-chase-start")>=0){
   ChangeStory(StoryStage.Confront);newPhone=true;BeginFollowup(5);
   titleOpen=false;pause.TitleContext(false);TitleState(false);
   schoolGrace=6;SetPause(true);
   Debug.Log("SCHOOL CHASE READY stage="+followup+" keys="+schoolMask+" count="+schoolKeys.Count+" paused="+pause.Open+" location="+player.transform.position);
   return;
  }
  if(schoolLaunch&&!forceTitle){
   beginAfterReload=false;
   bool restored=false;
   foreach(var slot in new[]{SaveKey,StorySlot}){
    if(!PlayerPrefs.HasKey(slot))continue;
    try{
     var data=PlayerPrefs.GetString(slot);
     var checkpoint=JsonUtility.FromJson<SavePoint>(data);
     if(checkpoint==null||checkpoint.Followup<4||checkpoint.Followup>(slot==SaveKey?8:5))continue;
     if(slot!=SaveKey)PlayerPrefs.SetString(SaveKey,data);
     if(ValidSave()&&LoadGame()&&followup>=4){restored=true;break;}
    }catch(Exception ex){Debug.LogWarning(ex.Message);}
   }
   if(!restored){ChangeStory(StoryStage.Confront);BeginFollowup(4);}
   titleOpen=false;pause.TitleContext(false);TitleState(false);
   if(followup==5){schoolGrace=6;SetPause(true);}
   Debug.Log("SCHOOL READY stage="+followup+" restored="+restored+" paused="+pause.Open+" location="+player.transform.position);
   return;
  }
  if(beginAfterReload){beginAfterReload=false;return;}
  mainMenu=new MainMenu(NewStory,ContinueStory,()=>{mainMenu.Interactable(false);pause.TitleContext(true);SetPause(true);},ValidSave());
  mainMenu.AddWatch(Practice);titleOpen=true;TitleState(true);
 }
 bool ValidSave(){try{if(!PlayerPrefs.HasKey(SaveKey))return false;var s=JsonUtility.FromJson<SavePoint>(PlayerPrefs.GetString(SaveKey));return s!=null&&s.StoryVersion==1&&Enum.IsDefined(typeof(StoryStage),s.StoryStage)&&Enum.IsDefined(typeof(Zone),s.Zone)&&s.StoryBeat>=0&&(s.Zone!=Zone.CityInterior||(s.Building>=0&&s.Building<CityDistrict.Buildings.Length));}catch{return false;}}
 void TitleState(bool value){Time.timeScale=value?0:1;AudioListener.pause=value;LockMouse(!value);hud.Visible(!value);eyes.enabled=!value;}
 void NewStory(){PlayerPrefs.DeleteKey(SaveKey);PlayerPrefs.Save();beginAfterReload=true;titleOpen=false;Time.timeScale=1;AudioListener.pause=false;SceneManager.LoadScene("Chapter2");}
 void ContinueStory(){if(!ValidSave()){mainMenu.Error("저장 데이터를 읽을 수 없습니다. 새로 시작해 주세요.");return;}try{if(!LoadGame()){mainMenu.Error("저장 지점을 불러오지 못했습니다.");return;}titleOpen=false;mainMenu.Visible(false);pause.TitleContext(false);TitleState(false);}catch(Exception){mainMenu.Error("저장 데이터를 읽을 수 없습니다. 새로 시작해 주세요.");TitleState(true);}}
}
}
