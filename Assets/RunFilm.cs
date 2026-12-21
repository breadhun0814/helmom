#if HELMOM_QA
using System.IO;
using System.Collections;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    bool shootPace,paceSprint;
    Vector3 paceInput;
    IEnumerator RunFilm(){
        var folder=Path.Combine(Application.dataPath,"..","Preview","Run");
        Directory.CreateDirectory(folder);
        Time.captureFramerate=30;
        shootPace=true;
        var end=new WaitForEndOfFrame();
        var rt=RenderTexture.GetTemporary(1280,720,24);
        var frame=new Texture2D(1280,720,TextureFormat.RGB24,false);
        ChangeStory(StoryStage.Walk);
        hud.AdvanceTransition(1);
        int n=0;
        IEnumerator Take(int count){
            for(int i=0;i<count;i++){
                yield return end;
                var prior=RenderTexture.active;
                eyes.targetTexture=rt;
                var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None);
                foreach(var c in canvases)if(c.isRootCanvas&&c.renderMode==RenderMode.ScreenSpaceOverlay){
                    c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=eyes;c.planeDistance=.08f;
                }
                Canvas.ForceUpdateCanvases();eyes.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,1280,720),0,0,false);
                eyes.targetTexture=null;RenderTexture.active=prior;
                frame.Apply(false);
                File.WriteAllBytes(Path.Combine(folder,n.ToString("D4")+".jpg"),frame.EncodeToJPG(92));
                if(n++%60==0)Debug.Log("RUN FRAME "+(n-1)+" "+player.transform.position+" speed "+gaitSpeed+" wind "+wind+" tired "+winded);
                yield return null;
            }
        }
        yield return Take(24);
        paceInput=(FriendSpot-FriendStart).normalized;paceInput.y=0;
        yield return Take(25);
        paceInput=Vector3.zero;yield return Take(17);
        if(!Near(player.transform.position,minjae.Root.position,1.6f)){Debug.LogError("Missed conversation");yield break;}
        ReachStoryTarget();
        for(int k=0;k<6;k++){
            yield return Take(82);
            AdvanceStory();
        }
        yield return Take(17);
        BeginFollowup(5);
        var start=FollowupWorld.P(-35,3,0);
        PlaceFollowPlayer(start+Vector3.up*.06f,90);
        mother.Pose(FollowupWorld.P(-39,3,0),Vector3.right,0);
        schoolGrace=16;schoolSeen=start;noticeTime=0;
        hud.AdvanceTransition(1);
        yield return Take(9);
        paceInput=Vector3.right;paceSprint=true;
        yield return Take(250);
        paceInput=Vector3.zero;paceSprint=false;
        yield return Take(76);
        paceInput=Vector3.right;paceSprint=true;
        yield return Take(57);
        Debug.Log("RUN END "+n+" distance "+(player.transform.position.x-start.x));
        RenderTexture.ReleaseTemporary(rt);Destroy(frame);shootPace=false;
    }
}
}
#endif