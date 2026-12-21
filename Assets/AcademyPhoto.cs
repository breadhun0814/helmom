#if HELMOM_QA
using UnityEngine;
using System.IO;
using System.Collections;
namespace Sightline {
 public sealed partial class Chapter2 {
    IEnumerator AcademyPhoto(){
        Application.runInBackground=true;enabled=false;
        ChangeStory(StoryStage.Confront);storySet.Show("");mother.Consultation(false);mother.Show(false);minjae.Show(false);
        foreach(var cv in FindObjectsByType<Canvas>(FindObjectsSortMode.None))cv.enabled=false;
        foreach(var r in player.GetComponentsInChildren<Renderer>())r.enabled=false;
        eyes.fieldOfView=68;
        var dir=Path.Combine(Application.dataPath,"..","Preview","Academy");
        Directory.CreateDirectory(dir);
        var target=new RenderTexture(2560,1440,24);target.antiAliasing=4;target.Create();
        var pixels=new Texture2D(2560,1440,TextureFormat.RGB24,false);
        void Frame(string id,float x,float y,float z,float yaw,float tilt,float fov=68,float door=0){
            District.DriverDoor(door);
            eyes.fieldOfView=fov;
            eyes.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(tilt,yaw,0));
            var old=RenderTexture.active;
            eyes.targetTexture=target;eyes.Render();RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,2560,1440),0,0);pixels.Apply();
            eyes.targetTexture=null;RenderTexture.active=old;
            File.WriteAllBytes(Path.Combine(dir,id+".png"),pixels.EncodeToPNG());
            Debug.Log("ARCHIVE "+id);
        }
        for(int i=0;i<28;i++)yield return null;
        Frame("01-Academy",-8.45f,1.58f,-14.45f,-14,-6,60);
        Frame("02-Entrance",-7.44f,1.63f,-10.21f,-32,-10,67);
        Frame("03-FrontStreet",-5.08f,1.57f,-12.05f,-36,-3,68);
        Frame("04-OldCar",-6.7f,1.53f,-5.62f,-146,10,68,58);
        Frame("05-OldView",-6.28f,1.65f,-12.615f,-32,3,68,58);
        Frame("06-LookingOut",-8.98f,1.61f,-5.56f,138,1,75);
        Frame("07-Street",-1.64f,1.63f,-9.67f,-71,-3,70);
        Frame("08-Crosswalk",-6.01f,1.55f,-10.82f,32,1,72);
        Frame("09-AcademyWide",-7.69f,2.44f,-14.21f,-17,-3,71);
        Frame("10-Alley",-5.51f,1.641f,-3.651f,0,5);
        Frame("11-Road",-5,1.68f,-6,196,0);
        Frame("12-Storefront",-8.31f,1.62f,-8.812f,-27,-17,72);
        BlueHour.Tick(eyes,true,5,10);
        for(int i=0;i<30;i++)yield return null;
        Frame("13-Evening",-5.08f,1.57f,-12.05f,-36,-3,68);
        Frame("14-NightCar",-6.7f,1.53f,-5.62f,-146,10,68,58);
        Debug.Log("ACADEMY DONE");Application.Quit();
    }
 }
}

#endif