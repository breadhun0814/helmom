#if HELMOM_QA
using System.Collections;
using System.IO;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator InteriorFilm(){
        var dest=Path.Combine(Application.dataPath,"..","Preview","Interiors");
        Directory.CreateDirectory(dest);
        int n=0;enabled=false;
        Time.captureFramerate=30;
        foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        var rt=RenderTexture.GetTemporary(1920,1080,24);
        var frame=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        var end=new WaitForEndOfFrame();
        IEnumerator Take(string name,StoryStage stage,Vector3 p,Vector3 q,float yaw0,float yaw1,float pitch0,float pitch1,int count,float lens=55){
            ChangeStory(stage);enabled=false;
            if(body!=null)body.gameObject.SetActive(false);
            Debug.Log("SHOT "+n+" "+name);
            for(int i=-21;i<count;i++){
                float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(i/(float)(count-1)));
                eyes.transform.SetPositionAndRotation(Vector3.Lerp(p,q,t),Quaternion.Euler(Mathf.Lerp(pitch0,pitch1,t),Mathf.Lerp(yaw0,yaw1,t),0));
                eyes.fieldOfView=lens;
                if(stage==StoryStage.CarRide){
                    float beat=Mathf.Max(i,0)/30f;
                    float phrase=Mathf.SmoothStep(0,1,Mathf.Clamp01(beat*5))*Mathf.Clamp01((count-i)/14f);
                    float jaw=Mathf.Pow(.5f+.5f*Mathf.Sin(beat*22),1.4f)*phrase;
                    mother.Speech(new DialogueVoice.Face(new SpeechTiming.Mouth(jaw,.25f*jaw,.17f*jaw),.54f*phrase,0,DialogueVoice.Feeling.Firm,eyes.transform.position,default));
                }
                mother.Animate();minjae.Animate();
                yield return end;
                if(i<0)continue;
                if(stage==StoryStage.Home&&name=="slider"){
                    var door=GameObject.Find("침실 미닫이 문짝");
                    if(door==null){Debug.LogError("Door missing");Application.Quit();yield break;}
                    float z=door.transform.position.z;
                    if(i==0||i==count-1)Debug.Log("SLIDER "+i+" z="+z);
                    if(Mathf.Abs(eyes.transform.position.x-1251.136f)<.28f && z> -2.649f)Debug.LogError("Sliding door obstructs route at "+i);
                }
                var old=RenderTexture.active;eyes.targetTexture=rt;eyes.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
                eyes.targetTexture=null;RenderTexture.active=old;
                frame.Apply(false);
                File.WriteAllBytes(Path.Combine(dest,"cut"+(n++).ToString("D5")+".jpg"),frame.EncodeToJPG(96));
                yield return null;
            }
        }
        yield return Take("friend",StoryStage.School,new Vector3(1200.59f,1.123f,-1.168f),new Vector3(1200.49f,1.092f,-.74f),107,128,8,14,102,64);
        yield return Take("seat",StoryStage.School,new Vector3(1199.12f,1.197f,.206f),new Vector3(1199.076f,.825f,.393f),87,94,18,3,104,62);
        yield return Take("driver",StoryStage.CarRide,new Vector3(1300,1.112f,.042f),new Vector3(1299.948f,1.171f,.079f),-89,-63,11,3,154,65);
        yield return Take("console",StoryStage.CarRide,new Vector3(1299.412f,1.302f,-.054f),new Vector3(1299.852f,1.209f,.068f),-33,-11,25,4,114,62);
        yield return Take("living",StoryStage.Home,new Vector3(1249.94f,1.508f,-1.45f),new Vector3(1249.88f,1.485f,-1.72f),237,214,14,12,108,62);
        yield return Take("kitchen",StoryStage.Home,new Vector3(1250.15f,1.53f,1.118f),new Vector3(1249.121f,1.485f,2.043f),-42,-18,8,12,112,62);
        yield return Take("slider",StoryStage.Home,new Vector3(1249.05f,1.556f,-1.551f),new Vector3(1252.679f,1.517f,-1.551f),90,90,7,11,126,67);
        yield return Take("study",StoryStage.Home,new Vector3(1252.023f,1.464f,-1.504f),new Vector3(1253.171f,1.415f,-1.543f),21,-15,14,12,90,55);
        yield return Take("tutor",StoryStage.EscapeLesson,new Vector3(103.49f,1.58f,3.609f),new Vector3(102.34f,1.427f,3.577f),-139,-153,12,11,102,66);
        yield return Take("pupil",StoryStage.EscapeLesson,new Vector3(99.193f,.941f,-2.162f),new Vector3(99.273f,1.077f,-1.836f),84,98,7,12,93,64);
        yield return Take("front",StoryStage.Confront,new Vector3(-9.238f,1.526f,-8.105f),new Vector3(-8.989f,1.49f,-5.877f),4,-1,5,11,118,68);
        yield return Take("entry",StoryStage.Confront,new Vector3(5.194f,.147f,27.309f),new Vector3(7.887f,.127f,27.15f),93,90,6,8,121,65);
        Debug.Log("FILM COMPLETE "+n);RenderTexture.ReleaseTemporary(rt);Destroy(frame);Application.Quit();
    }
}
}
#endif