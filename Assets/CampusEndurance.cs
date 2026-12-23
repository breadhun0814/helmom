#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    // Reproducible camera traversal. Physics-based traversal is checked separately by SchoolRouteAudit.
    IEnumerator CampusEndurance(){
        enabled=false;AudioListener.volume=0;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=30;
        ChangeStory(StoryStage.Confront);BeginFollowup(5);schoolGrace=999999;
        foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        eyes.targetTexture=new RenderTexture(1280,720,24);eyes.enabled=false;
        eyes.targetTexture.Create();
        var w=followWorld;
        foreach(var key in schoolKeys)key.SetActive(false);
        schoolMask=31;SyncShadows();
        var folder=Path.Combine(Application.dataPath,"..","RenderCircuit");
        Directory.CreateDirectory(folder);
        var watch=System.Diagnostics.Stopwatch.StartNew();
        var args=System.Environment.GetCommandLineArgs();
        int param=System.Array.IndexOf(args,"-circuit-min");
        int limit=param<0?1200:60*int.Parse(args[param+1]);
        const float dt=1f/30;
        int total=0,round=0;
        var views=new List<(string name,List<Vector3> path)>();
        for(int floor=0;floor<4;floor++){
            var hall=new List<Vector3>();
            foreach(int x in new[]{-39,-26,-13,0,13,26,39})hall.Add(FollowupWorld.P(x,floor,1.65f));
            views.Add(("hall"+floor,hall));
            foreach(var door in w.Fixtures)if(door.Sliding&&door!=w.StaffDoor&&Mathf.Abs(door.Closed.y-floor*3.6f)<.2f){
                views.Add(("door"+views.Count,new List<Vector3>{door.Closed+Vector3.back*2.22f,door.Closed+Vector3.forward*1.28f}));
            }
            foreach(var run in w.StairFlights)if(Mathf.Abs(run[0].y-floor*3.6f)<.33f)
                views.Add(("stair"+views.Count,new List<Vector3>(run)));
        }
        views.Add(("lobby",new List<Vector3>{FollowupWorld.P(0,0,-13),FollowupWorld.P(0,0,-44.8f)}));
        views.Add(("yard",new List<Vector3>{FollowupWorld.P(-35,0,-54),FollowupWorld.P(35,0,-54)}));
        var output=new StreamWriter(Path.Combine(folder,"renders.tsv"));output.AutoFlush=true;
        output.WriteLine("cycle\tzone\tframes\tp50ms\tp95ms\tmaxms\tover100ms\trenderHeapMB");
        Debug.Log("CIRCUIT begin "+views.Count+" routes");
        var frame=new Texture2D(1280,720,TextureFormat.RGB24,false);
        while(watch.Elapsed.TotalSeconds<limit){
            int id=0;
            foreach(var sample in views){
                if(watch.Elapsed.TotalSeconds>=limit)break;
                var pts=sample.path;
                if(round>0)pts.Reverse();
                foreach(var d in w.Fixtures)if(d.Sliding){
                    bool close=(sample.name.StartsWith("hall")&&round%2==0);
                    w.SetDoor(d,!close);
                }
                w.TickFixtures(1);Physics.SyncTransforms();
                if(round==0&&id<2)w.PlaneAudit(true);
                var times=new List<float>();
                int spikes=0;
                float seconds=0;
                var last=pts[0];
                PlaceFollowPlayer(last,0);
                float speed=(round%2==0?3.3f:5.65f);
                for(int edge=1;edge<pts.Count;edge++){
                    var start=pts[edge-1];var end=pts[edge];
                    var dir=end-start;
                    int steps=Mathf.Max(1,Mathf.CeilToInt(dir.magnitude/(speed*dt)));
                    for(int i=1;i<=steps;i++){
                        float t=i/(float)steps;
                        var point=Vector3.Lerp(start,end,t);
                        player.transform.position=point;
                        float face=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                        yaw=aimYaw=Mathf.LerpAngle(yaw,face+.48f*round%12+Mathf.Sin(seconds*1.6f)*42,i==1&&edge==1?1:.23f);
                        pitch=aimPitch=6+Mathf.Sin(seconds*1.4f+round)*16;
                        measuredVelocity=(point-last)/dt;gaitSpeed=speed;
                        last=point;seconds+=dt;
                        w.TickFixtures(dt);
                        RunCampusPursuit(dt,point);
                        mother.Animate();RenderView(dt);eyes.Render();
                        yield return null;
                        if(seconds>.18f){
                            float ms=1000*Time.unscaledDeltaTime;
                            times.Add(ms);if(ms>100)spikes++;
                        }
                        total++;
                    }
                }
                if(times.Count>0){
                    times.Sort();
                    output.WriteLine(round+"\t"+sample.name+"\t"+times.Count+"\t"+times[times.Count/2]+"\t"+times[(int)(times.Count*.95f)]+"\t"+times[times.Count-1]+"\t"+spikes+"\t"+System.GC.GetTotalMemory(false)/1048576);
                }
                if(round<2||spikes>1&&round<3){
                    var old=RenderTexture.active;RenderTexture.active=eyes.targetTexture;
                    frame.ReadPixels(new Rect(0,0,1280,720),0,0,false);RenderTexture.active=old;
                    File.WriteAllBytes(Path.Combine(folder,round+"-"+sample.name+".jpg"),frame.EncodeToJPG(85));
                }
                if(++id%10==0)Debug.Log("CIRCUIT "+round+" route "+id+" frames "+total+" seconds "+watch.Elapsed.TotalSeconds);
            }
            round++;
            if(System.Array.IndexOf(args,"-single-tour")>=0)break;
        }
        output.Dispose();
        Debug.Log("CIRCUIT COMPLETE "+round+" rounds including last partial "+total+" frames");
        Application.Quit();
    }
}
}
#endif