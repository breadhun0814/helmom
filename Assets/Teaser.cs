#if HELMOM_QA
using System.IO;
using System.Collections;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 IEnumerator Teaser(){
    bool school=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-second")>=0;
    Time.captureFramerate=24;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
    shootPace=true;var rt=RenderTexture.GetTemporary(1280,720,24);
    var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
    var path=Path.Combine(Application.dataPath,"..","Reel");Directory.CreateDirectory(path);
    IEnumerator Take(string name,int seconds,float from,float to,float up,float down,Vector3 move,bool ui=false,int track=0){
        paceInput=move;paceSprint=move.sqrMagnitude>.8f;
        hud.AdvanceTransition(1);noticeTime=0;graceTime=20;schoolGrace=20;
        int count=24*seconds;
        var canvas=FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for(int i=-3;i<count;i++){
            float t=Mathf.SmoothStep(0,1,(float)i/count);
            yaw=aimYaw=Mathf.Lerp(from,to,t);pitch=aimPitch=Mathf.Lerp(up,down,t);
            if(track!=0){
                var target=track==1?mother.Root.position+Vector3.up*(name.StartsWith("giant")?2.84f:1.27f):observer.Root.Find("헬맘/비행체").position;
                var dir=target-eyes.transform.position;
                yaw=aimYaw=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                pitch=aimPitch=-Mathf.Asin(dir.normalized.y)*Mathf.Rad2Deg;
            }
            yield return null;
            if(i<0)continue;
            if(name.StartsWith("pass")){
                int variant=name[4]-'0';
                var o=followWorld.CabinetCenter(CabinetIndex);
                float u=i/47f;
                float x=(u-.5f)*(variant==0?6.8f:5.6f);
                var pos=o+new Vector3(-.345f+x,.08f,variant==0?2.25f:1.68f);
                mother.Pose(pos,new Vector3(1,0,-.55f*Mathf.Sin(u*Mathf.PI)),0);
                mother.Fly((variant==2?1.04f:1.20f)+.029f*Mathf.Sin(6.28f*u),0,1);
                mother.Animate();
            }
            var old=RenderTexture.active;
            eyes.targetTexture=rt;
            foreach(var c in canvas)if(c&&c.isRootCanvas&&c.renderMode!=RenderMode.WorldSpace){if(!ui){c.renderMode=RenderMode.ScreenSpaceOverlay;continue;}
                c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=eyes;c.planeDistance=.08f;}
            eyes.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,1280,720),0,0,false);tex.Apply(false);
            eyes.targetTexture=null;RenderTexture.active=old;
            File.WriteAllBytes(Path.Combine(path,(school?"b":"")+name+i.ToString("D4")+".jpg"),tex.EncodeToJPG(94));
            if(i==0||i==count-1)Debug.Log("FILM "+name+" "+i+" pos "+player.transform.position+" mode "+storyStage+" / "+followup);
        }
        paceInput=Vector3.zero;
    }
    var none=Vector3.zero;var fwd=Vector3.forward;var right=Vector3.right;
    ChangeStory(StoryStage.Confront);
    if(school){
        BeginFollowup(5);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-locker-pass")>=0){
            foreach(var e in followWorld.Cabinets){
                if(!followWorld.PersonalAt(e.Key)||followWorld.HidePoints[e.Key].y<10)continue;
                PlaceFollowPlayer(followWorld.HidePoints[e.Key]+fwd*.74f,180);
                SetCampusCover(e.Key);RenderView(.02f);mother.Show(true);
                for(int j=0;j<3;j++){
                    mother.Nightmare(j==0?1:2);
                    yield return Take("pass"+j,2,-8,9,3,2,none);
                }
                break;
            }
            RenderTexture.ReleaseTemporary(rt);Destroy(tex);yield break;
        }
        Vector3 P(float x,int f,float z)=>FollowupWorld.P(x,f,z);
        void Spawn(float x,int f,float z,float angle,float mx,float mz){
            PlaceFollowPlayer(P(x,f,z),angle);mother.Pose(P(mx,f,mz),Vector3.right,0);
            schoolSeen=player.transform.position;schoolGrace=30;schoolPath.Clear();schoolPathTime=0;
        }
        Spawn(-34,3,9,-90,16,0);
        yield return Take("room",5,-113,-56,8,3,none);
        Spawn(-36,3,.4f,0,-8,0);
        foreach(var d in followWorld.Fixtures)if(d.Sliding)followWorld.SetDoor(d,true);
        yield return Take("door",5,0,0,2,3,fwd*.42f);
        Spawn(-16,0,0,0,7,0);
        yield return Take("staff",4,-30,21,0,-4,none);
        Spawn(-27,3,0,90,32,0);
        yield return Take("hallway",6,85,92,4,0,right,true);
        var key=schoolKeys[0].transform.position;
        PlaceFollowPlayer(key-Vector3.up*.68f-fwd*2.5f,0);
        yield return Take("prize",4,0,0,16,31,fwd*.20f,false);
        Spawn(-19,0,-55,90,10,-55);
        schoolMask=15;SyncShadows();
        yield return Take("swarm",6,90,90,0,0,right*.16f,false,1);
    }else{
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-giant-pass")>=0){
            keyRun=new ChaseKeyRun(new[]{1,2,3,20,24},15);
            rearEscaped=true;lessonSeated=false;StarterKit(false);ChangeStory(StoryStage.Pursuit);
            for(int v=0;v<4;v++){
                var begin=Point(0,v==0?85:v==1?64:v==2?95:69,-1.31f);
                Go(Zone.Street,begin,180);mother.Show(true);
                mother.Pose(begin-fwd*(v==3?14:21),fwd,0);BeginChase(begin,"");
                yield return Take("giant"+v,5,180,180,0,0,fwd*(v==0?.68f:v==1?.55f:v==2?.89f:.83f),false,1);
                Debug.Log("GIANT stage="+mutationStage+" keys="+keyRun.Count+" mother="+mother.Root.position);
            }
            RenderTexture.ReleaseTemporary(rt);Destroy(tex);yield break;
        }
        ChangeStory(StoryStage.HallExit);
        yield return Take("hallout",4,185,158,0,3,none);
        ChangeStory(StoryStage.Confront);
        Go(Zone.Street,Point(-10,-13,.03f),0);
        yield return Take("sign",5,-8,15,-18,3,fwd*.36f);
        rearEscaped=true;lessonSeated=false;StarterKit(false);ChangeStory(StoryStage.Pursuit);
        Go(Zone.Street,Point(-5,-6,.03f),90);
        mother.Pose(Point(-14,-6),right,0);
        yield return Take("cross",5,89,103,2,3,right*.56f);
        Go(Zone.Street,Point(0,39,-1.3f),0);
        mother.Pose(Point(-20,0),right,0);
        ToggleJournal();yield return Take("atlas",4,0,0,0,0,none,true);ToggleJournal();
        ChangeStory(StoryStage.WalkTalk);
        yield return Take("friend",4,0,0,0,0,none);
    }
    Debug.Log("FILM DONE");RenderTexture.ReleaseTemporary(rt);Destroy(tex);
 }
}
}
#endif