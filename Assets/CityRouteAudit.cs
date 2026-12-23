#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator CityRouteAudit(){
        ChangeStory(StoryStage.Confront);ChangeStory(StoryStage.Pursuit);enabled=false;
        int tests=0,failed=0;
        bool tour=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-tour")>=0;
        var frameTimes=new List<float>();int tourFrames=0;
        if(tour){
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=Application.isBatchMode?24:50;
            if(Application.isBatchMode){
                eyes.targetTexture=new RenderTexture(960,540,24);
                eyes.enabled=true;
            }
            foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))canvas.enabled=false;
        }
        void CaptureView(int idx){
            var rt=RenderTexture.GetTemporary(768,432,24);
            var previous=RenderTexture.active;var priorFrame=eyes.targetTexture;eyes.targetTexture=rt;
            eyes.Render();RenderTexture.active=rt;
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
            var path=System.IO.Path.Combine(Application.dataPath,"..","Preview","Walk"+idx+".png");
            System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
            Destroy(tex);eyes.targetTexture=priorFrame;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);
        }
        void Check(bool ok,string msg){
            tests++;if(!ok)failed++;
            Debug.Log((ok?"CITY PASS ":"CITY FAIL ")+msg);
        }
        bool arrived=false;
        IEnumerator Walk(Vector3 dest,string label,float tolerance){
            var start=player.transform.position;
            var path=WalkGrid.Find(start,dest,20000,.34f);
            int steps=0;
            foreach(var node in path){
                int stuck=0;
                while(WalkGrid.Flat(player.transform.position,node)>.1f&&stuck++<52){
                    var d=node-player.transform.position;d.y=0;
                    StepMovement(d.normalized*Mathf.Min(.082f,d.magnitude),.02f,false);
                    ++steps;
                    if(tour){
                        yaw=Mathf.LerpAngle(yaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,.14f);
                        pitch=Mathf.Lerp(pitch,zone==Zone.Street?4:9,.05f);
                        measuredVelocity=d.normalized*4.1f;gaitSpeed=4.1f;RenderView(.02f);
                        BlueHour.Tick(eyes,zone==Zone.Street,4,.02f);
                        AimBeam(zone==Zone.Street,tourFrames%540<145);
                        if(tourFrames%400==80){
                            Debug.Log("TOUR VIEW "+(tourFrames/400)+" "+label+" "+player.transform.position);
                            CaptureView(tourFrames/400);
                        }
                        tourFrames++;yield return null;
                        if(steps>2&&tourFrames%400!=81)frameTimes.Add(Time.unscaledDeltaTime*1000);
                    }else if(steps%155==0)yield return null;
                }
                if(stuck>=52){
                    Debug.Log("STALLED "+label+" next="+node+" actual="+player.transform.position);
                    foreach(var hit in Physics.OverlapCapsule(player.transform.position+Vector3.up*.45f,player.transform.position+Vector3.up*1.35f,.65f))
                        Debug.Log("BLOCK "+hit.name+" layer="+hit.gameObject.layer+" pos="+hit.transform.position);
                    break;
                }
            }
            arrived=WalkGrid.Flat(player.transform.position,dest)<tolerance&&Mathf.Abs(player.transform.position.y-dest.y)<.65f;
            Check(arrived,label+" at "+player.transform.position+" goal "+dest);
        }
        Vector3 origin=new Vector3(-7.37f,.06f,-5.97f);
        foreach(var spot in District.HidingPlaces){
            Go(Zone.Street,origin,0);Physics.SyncTransforms();
            yield return Walk(spot.Entry,"hide "+spot.Name,spot.Radius);
            if(arrived){
                var prev=player.transform.position;
                Hide(spot);
                Check(cover==spot&&!player.enabled,"enter "+spot.Name);
                ExitCover();
                Check(cover==null&&player.enabled&&WalkGrid.Flat(prev,player.transform.position)<.1f,"leave "+spot.Name);
            }
        }
        Go(Zone.Street,origin,0);Physics.SyncTransforms();
        yield return Walk(Gate,"north gate",.83f);
        for(int block=0;block<4;block++){
            var apt=CityDistrict.Buildings[block];currentBuilding=block;
            Go(Zone.CityInterior,apt.Inside,0);Physics.SyncTransforms();
            for(int unit=0;unit<3;unit++){
                float z=-5+unit*4.98f;
                yield return Walk(new Vector3(apt.Inside.x-3.45f,.04f,z),"residential approach "+block+"/"+unit,.37f);
                yield return Walk(new Vector3(apt.Inside.x-5.44f,.04f,z),"residential door "+block+"/"+unit,.31f);
                yield return Walk(new Vector3(apt.Inside.x-3.12f,.04f,z),"residential return "+block+"/"+unit,.34f);
            }
        }
        for(int id=0;id<KeySites.Total;id++){
            int b=KeySites.Building(id);
            var group=new int[5];for(int i=0;i<5;i++)group[i]=(id+i)%KeySites.Total;
            var testRun=new ChaseKeyRun(group);
            var target=testRun.Position(0)-Vector3.up*.7f;
            Go(Zone.Street,origin,0);Physics.SyncTransforms();
            if(b>=0){
                var info=CityDistrict.Buildings[b];
                if(info.FromHall){
                    yield return Walk(AcademyDoor,"academy entrance "+info.Name,1.03f);
                    Go(Zone.AcademyHall,Interiors.HallExit,0);Physics.SyncTransforms();
                    yield return Walk(info.Entrance,"hall "+info.Name,.47f);
                }else{
                    yield return Walk(info.Entrance,"front "+info.Name,1.32f);
                currentBuilding=b;Go(Zone.CityInterior,info.Inside,0);Physics.SyncTransforms();
                }
            }
            yield return Walk(target,"key "+id,.84f);
            Check(testRun.Collect(player.transform.position)&&(testRun.Mask&1)==1,"collect "+id);
            if(b>=0){
                var info=CityDistrict.Buildings[b];
                yield return Walk(info.FromHall?Interiors.HallExit:new Vector3(info.Inside.x,.03f,-7.01f),"exit "+info.Name,1.2f);
            }
            testRun.Dispose();yield return null;
        }
        int[] last=null;int count=0;
        for(int j=0;j<500;j++){
            var now=KeySites.Roll(last);bool good=KeySites.Valid(now);
            for(int i=0;i<5;i++){
                if(last!=null&&System.Array.IndexOf(last,now[i])>=0)good=false;
                for(int k=0;k<i;k++)if(WalkGrid.Flat(KeySites.Anchor(now[i]),KeySites.Anchor(now[k]))<22)good=false;
            }
            if(good)count++;last=now;
        }
        Check(count==500,"key spread "+count+"/500");
        Go(Zone.AcademyHall,Interiors.HallClassDoor,180);Physics.SyncTransforms();
        yield return Walk(Interiors.HallExit,"escape classroom through lobby",.94f);
        yield return Walk(StorySet.DeskContact+Vector3.back*.36f,"reach reception phone",.26f);
        Check(Near(player.transform.position,StorySet.DeskContact,1.6f),"in range to speak to clerk");
        BeginFollowup(2);Physics.SyncTransforms();
        yield return Walk(new Vector3(FollowupWorld.HouseX+2,.03f,1.843f),"reach new phone",.38f);
        Check(Vector3.Distance(player.transform.position,followWorld.PhonePoint)<2,"phone in interaction range");
        var beforePhone=player.transform.position;
        TakeNewPhone();
        Check(Vector3.Distance(beforePhone,player.transform.position)<.01f,"phone does not move player");
        Check(followup==3&&newPhone&&!followWorld.PhoneModel.gameObject.activeSelf,"phone pickup");
        yield return Walk(new Vector3(FollowupWorld.HouseX-2.31f,.03f,2.58f),"walk to bedroom",.42f);
        Check(Vector3.Distance(player.transform.position,followWorld.Bed)<2,"bed in interaction range");
        if(tour&&frameTimes.Count>0){
            frameTimes.Sort();Debug.Log("TOUR frames "+tourFrames+" median "+frameTimes[frameTimes.Count/2]+" ms p95 "+frameTimes[(int)(frameTimes.Count*.95f)]+" ms");
        }
        Debug.Log("CITY COMPLETE "+(tests-failed)+" pass "+failed+" fail");Application.Quit();
    }
}
}
#endif
