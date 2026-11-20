using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Sightline {
public sealed partial class Chapter2 {
 static bool beginAfterReload;
 bool titleOpen;
 MainMenu mainMenu;
 void InitializeTitle(){
  if(beginAfterReload){beginAfterReload=false;return;}
  mainMenu=new MainMenu(NewStory,ContinueStory,()=>{mainMenu.Interactable(false);pause.TitleContext(true);SetPause(true);},ValidSave());
  titleOpen=true;TitleState(true);
 }
 bool ValidSave(){try{if(!PlayerPrefs.HasKey(SaveKey))return false;var s=JsonUtility.FromJson<SavePoint>(PlayerPrefs.GetString(SaveKey));return s!=null&&s.StoryVersion==1&&Enum.IsDefined(typeof(StoryStage),s.StoryStage)&&Enum.IsDefined(typeof(Zone),s.Zone)&&s.StoryBeat>=0&&(s.Zone!=Zone.CityInterior||(s.Building>=0&&s.Building<CityDistrict.Buildings.Length));}catch{return false;}}
 void TitleState(bool value){Time.timeScale=value?0:1;AudioListener.pause=value;LockMouse(!value);hud.Visible(!value);eyes.enabled=!value;}
 void NewStory(){PlayerPrefs.DeleteKey(SaveKey);PlayerPrefs.Save();beginAfterReload=true;titleOpen=false;Time.timeScale=1;AudioListener.pause=false;SceneManager.LoadScene("Chapter2");}
 void ContinueStory(){if(!ValidSave()){mainMenu.Error("저장 데이터를 읽을 수 없습니다. 새로 시작해 주세요.");return;}try{if(!LoadGame()){mainMenu.Error("저장 지점을 불러오지 못했습니다.");return;}titleOpen=false;mainMenu.Visible(false);pause.TitleContext(false);TitleState(false);}catch(Exception){mainMenu.Error("저장 데이터를 읽을 수 없습니다. 새로 시작해 주세요.");TitleState(true);}}
}
}
