#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator SchoolRouteAudit(){
        ChangeStory(StoryStage.Confront);BeginFollowup(5);schoolGrace=99999;
        enabled=false;
        var w=followWorld;int passed=0,failed=0;
        bool study=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-study")>=0;
        int totalFrames=0;
        if(study){
            Application.targetFrameRate=50;
            foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))canvas.enabled=false;
        }
        void Observe(Vector3 towards,string capture=null,float pace=0){
            var d=towards-player.transform.position;
            if(new Vector2(d.x,d.z).sqrMagnitude>.001f)yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            pitch=Mathf.Clamp(5-Mathf.Atan2(d.y,Mathf.Max(.01f,new Vector2(d.x,d.z).magnitude))*Mathf.Rad2Deg,-23,31);
            measuredVelocity=d.normalized*pace;gaitSpeed=pace;
            RenderView(.02f);totalFrames++;
            if(capture==null)return;
            string label=capture.Replace("/","-").Replace(":","-").Replace("\\","-");
            var target=RenderTexture.GetTemporary(800,450,24);
            var src=RenderTexture.active;eyes.targetTexture=target;
            eyes.Render();RenderTexture.active=target;
            var tex=new Texture2D(800,450,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,800,450),0,0);tex.Apply();
            var path=System.IO.Path.Combine(Application.dataPath,"..","Preview","Test-"+label+".png");
            System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
            Destroy(tex);eyes.targetTexture=null;RenderTexture.active=src;RenderTexture.ReleaseTemporary(target);
        }
        void Check(bool ok,string msg){
            Debug.Log((ok?"ROUTE PASS ":"ROUTE FAIL ")+msg);
            if(ok)passed++;else failed++;
        }
        void StartCase(Vector3 from,Vector3 to){
            PlaceFollowPlayer(to,0);
            detourCooldown=0;schoolHidden=false;schoolGrace=999;schoolPath.Clear();schoolPathTime=schoolSearch=schoolSoundTime=0;
            schoolSeen=to;mother.Pose(from,Vector3.forward,0);mother.Show(true);
            Physics.SyncTransforms();
        }
        IEnumerator Chase(string title,int limit,float radius=.8f){
            var p=player.transform.position;int t=0;
            while(Vector3.Distance(mother.Root.position,p)>radius&&t++<limit){
                schoolSearch=0;
                SchoolMother(.02f,p);w.TickFixtures(.02f);
                if(study){
                    float dist=Vector3.Distance(mother.Root.position,p);
                    Observe(mother.Root.position,t==22?title:null);
                    if(dist<1.89f&&dist>1.74f&&t%2==0)Observe(mother.Root.position,title+" near");
                    yield return null;
                }else if(t%120==0)yield return null;
            }
            Check(t<=limit,title+" ticks "+t+" end "+mother.Root.position+" target "+p);
        }
        var saved=new SavePoint();SaveFollowup(saved);
        saved.SchoolLayout=2;saved.SchoolHidden=true;saved.SchoolHideFixture=9999;
        saved.Location=new Vector3(-350,0,200);
        saved.SchoolMask=3;
        RestoreFollowup(saved);
        Check(schoolMask==3&&!schoolHidden&&schoolHideFixture==-1&&Vector3.Distance(player.transform.position,w.Seat)<.15f,"migrate older school saves");
        for(int t=0;t<250;t++){
            var old=schoolSites;BuildSchoolKeys(true);
            bool good=new HashSet<int>(schoolSites).Count==5;
            foreach(var index in schoolSites)good&=System.Array.IndexOf(old,index)<0;
            if(!good){Check(false,"repeat school layout "+t);break;}
            if(t==249)Check(true,"school layouts 250");
            if(t%5==0)yield return null;
        }
        schoolMask=0;
        foreach(var door in w.Fixtures){
            if(!door.Sliding)continue;
            w.ResetFixtures();
            StartCase(door.Closed+Vector3.back*2.43f,door.Closed+Vector3.forward*2.36f);
            yield return Chase(door.Label+" in",460);
            w.ResetFixtures();StartCase(door.Closed+Vector3.forward*2.36f,door.Closed+Vector3.back*2.43f);
            yield return Chase(door.Label+" out",460);
        }
        int n=0;
        foreach(var latch in w.Fixtures){
            if(latch.Kind!=SchoolFixtureKind.Lock)continue;
            w.ResetFixtures();StartCase(latch.Door.Closed+Vector3.back*latch.Sign*.92f,latch.At);
            UseSchoolFixture(latch,latch.At);w.TickFixtures(1);schoolGrace=0;
            int attempt=schoolAttempt;
            bool safe=true;
            for(int t=0;t<1500;t++){
                SchoolMother(.02f,latch.At);w.TickFixtures(.02f);
                safe&=schoolAttempt==attempt&&schoolHidden&&latch.Door.Locked;
                if(study){
                    Observe(latch.Door.Closed,t==75?"Locked"+n:null);
                    yield return null;
                }else if(t%150==0)yield return null;
            }
            UseSchoolFixture(latch,latch.At);w.TickFixtures(1);
            Check(safe&&!latch.Door.Locked&&!schoolHidden,"stall "+n+" hidden 30s");
            StartCase(latch.Door.Closed+Vector3.back*latch.Sign*1.13f,latch.At);
            yield return Chase("stall "+n+" unlocked",490);
            n++;
        }
        w.ResetFixtures();
        for(int wing=0;wing<3;wing++)foreach(bool reverse in new[]{false,true}){
            var bot=w.StairFlights[wing==2?6:wing][0];
            var topFlight=w.StairFlights[wing==2?8:4+wing];var top=topFlight[topFlight.Count-1];
            var start=reverse?top:bot;var goal=reverse?bot:top;
            StartCase(start,goal);
            yield return Chase("stairs "+wing+" down="+reverse,7000);
            PlaceFollowPlayer(start,0);
            bool moved=true;
            foreach(var point in w.Path(start,goal)){
                int time=0;
                while(Vector3.Distance(player.transform.position,point)>.23f&&time++<260){
                    var d=point-player.transform.position;d.y=0;
                    StepMovement(d.normalized*Mathf.Min(.055f,d.magnitude),.02f,false);
                    if(study){
                        Observe(point,totalFrames%120==0?"Steps"+wing+"-"+totalFrames:null,2.75f);yield return null;
                    }else if(time%100==0)yield return null;
                }
                if(time>=260){moved=false;break;}
            }
            Check(moved,"player stair "+wing+" down="+reverse+" end "+player.transform.position);
        }
        for(int i=0;i<w.KeyCandidates.Count;i++){
            var target=w.KeyCandidates[i];
            var start=new Vector3(target.x,target.y,0);
            w.ResetFixtures();
            StartCase(start,target);
            yield return Chase("room "+w.RoomNames[i],950);
        }
        for(int i=0;i<w.KeyCandidates.Count;i++){
            var key=w.KeyCandidates[i];
            foreach(int side in new[]{-1,1}){
                var target=key+new Vector3(2.7f*side,0,1.54f);
                if(Physics.CheckCapsule(target+Vector3.up*.36f,target+Vector3.up*1.39f,.32f,1<<8))continue;
                StartCase(key,target);
                yield return Chase("furniture "+w.RoomNames[i]+" side "+side,430);
            }
        }
        Debug.Log("Rendered steps "+totalFrames);
        Debug.Log("ROUTE COMPLETE "+passed+" passed "+failed+" failed");
        Application.Quit();
    }
}
}
#endif