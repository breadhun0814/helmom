#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator PreviewCheck(){
        for(int n=0;n<28;n++)yield return null;
        Debug.Log("PREVIEW CHECK "+zone+" "+storyStage+" "+SaveKey+" "+player.transform.position+" paused="+pause.Open+" time="+Time.timeScale+" grace="+graceTime);
        if(pause.Open){
            SetPause(false);yield return null;
            Debug.Log("PREVIEW RESUME paused="+pause.Open+" time="+Time.timeScale+" grace="+graceTime);
        }
        var rt=new RenderTexture(1280,720,24);var prev=RenderTexture.active;
        eyes.targetTexture=rt;eyes.Render();RenderTexture.active=rt;
        var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,1280,720),0,0,false);
        RenderTexture.active=prev;eyes.targetTexture=null;
        File.WriteAllBytes(Path.Combine(Application.dataPath,"..","GalleryStart.png"),image.EncodeToPNG());
        Application.Quit();
    }
    IEnumerator DistrictReview(){
        enabled=false;
        AudioListener.pause=true;
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=12;
        var args=System.Environment.GetCommandLineArgs();
        if(System.Array.IndexOf(args,"-bakekit")>=0){yield return BakeKit();yield break;}
        bool reference=System.Array.IndexOf(args,"-baseline")>=0;
        string folder=Path.Combine(Application.dataPath,"..","Preview");
        Directory.CreateDirectory(folder);
        string key=reference?"Original":"District";
        ChangeStory(StoryStage.Confront);
        if(System.Array.IndexOf(args,"-trimcheck")>=0){
            var target=new Bounds(new Vector3(-13.05f,.65f,-6.28f),new Vector3(.68f,.56f,1.16f));
            foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
                if(renderer.bounds.Intersects(target))Debug.Log("TRIM "+renderer.name+" "+renderer.bounds+" enabled="+renderer.enabled);
            }
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-survey")>=0){
            ChangeStory(StoryStage.Pursuit);
            firstExit=true;graceTime=999;
            foreach(var r in RearAccess.routes){
                if(r==null)continue;
                bool academy=r.id==RearAccess.Academy;
                CityDistrict.Activate(academy?-1:r.id);
                Physics.SyncTransforms();
                Vector3 entry=academy?Interiors.HallExit:CityDistrict.Buildings[r.id].Inside;
                var path=WalkGrid.Find(entry,r.Approach);
                var endPos=path.Count==0?entry:path[path.Count-1];
                float gap=Vector3.Distance(r.Approach,endPos);
                Debug.Log("SITE "+r.id+" "+r.ready+" land "+r.landing+" GAP "+gap+" last "+endPos);
                currentBuilding=r.id;
                Go(academy?Zone.AcademyHall:Zone.CityInterior,r.Approach+Vector3.up*.05f,Mathf.Atan2(r.normal.x,r.normal.z)*Mathf.Rad2Deg);
                Physics.SyncTransforms();
                bool ok=r.ready&&gap<.19f&&RearStep(.25f,player.transform.position,true)&&zone==Zone.Street;
                int neighbor=NearbyBuilding(player.transform.position);
                var forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
                for(int tick=0;tick<60&&ok;tick++)DrivePlayer(1f/60,false,forward,false);
                Debug.Log("RUNWAY "+r.id+" "+FlatDistance(player.transform.position,r.landing)+" next="+NearbyBuilding(player.transform.position));
                Debug.Log("REAR CHECK "+r.id+" "+r.Direction+" wall="+r.wall+" side="+r.outward+" exit="+ok+" near="+neighbor+" yaw="+yaw);
                yield return null;
            }
            Application.Quit();yield break;
        }
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(body!=null)body.gameObject.SetActive(false);
        foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        if(System.Array.IndexOf(args,"-trace")>=0){yield return TraceStreet(folder);yield break;}
        if(System.Array.IndexOf(args,"-stability")>=0){yield return StabilityWalk(folder,args);yield break;}
        if(System.Array.IndexOf(args,"-motion")>=0){yield return MotionAudit(folder,args);yield break;}
        eyes.enabled=true;
        var rt=new RenderTexture(1280,720,24);
        var frame=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        eyes.targetTexture=rt;
        eyes.fieldOfView=68;
        IEnumerator View(string name,Vector3 pos,float yaw,float pitch){
            eyes.transform.SetPositionAndRotation(pos,Quaternion.Euler(pitch,yaw,0));
            for(int k=0;k<3;k++)yield return null;
            var last=RenderTexture.active;
            eyes.Render();RenderTexture.active=rt;
            frame.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
            RenderTexture.active=last;frame.Apply(false);
            File.WriteAllBytes(Path.Combine(folder,key+name+".png"),frame.EncodeToPNG());
            Debug.Log("REVIEW "+name+" at "+pos);
        }
        if(System.Array.IndexOf(args,"-laundry")>=0){
            CityDistrict.Activate(8);
            float x=CityDistrict.Buildings[8].Inside.x;
            yield return View("Wash",new Vector3(x-5.58f,1.36f,3.68f),0,23);
            yield return View("Rack",new Vector3(x-4.38f,1.48f,-5.27f),-19,10);
            yield return View("Dry",new Vector3(x+3.68f,1.59f,2.45f),5,11);
            yield return View("SideLaundry",new Vector3(x-2.82f,1.57f,3.34f),-52,16);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-landings")>=0){yield return LandingAudit(folder);yield break;}
        if(System.Array.IndexOf(args,"-gates")>=0){
            Go(Zone.Street,AcademyDoor,0);
            yield return View("NorthWall",new Vector3(1,.26f,40),12,2);
            yield return View("NorthExit",new Vector3(1,.26f,55),164,1);
            yield return View("Junction",new Vector3(0,.26f,62),0,0);
            yield return View("ParkEntry",new Vector3(-.55f,.24f,73),-26,1);
            yield return View("ParkPath",new Vector3(2,.24f,91),35,0);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-sight")>=0){
            ChangeStory(StoryStage.Pursuit);firstExit=true;cover=null;exitCutscene=0;
            var at=new Vector3(0,-1.37f,57);
            Go(Zone.Street,at+Vector3.forward*23,0);
            mother.Show(true);mother.Pose(at,Vector3.forward,0);
            mode=Mode.Search;quietBuff=0;
            Debug.Log("SIGHT search23="+SeesPlayer(at+Vector3.forward*23)+" search25="+SeesPlayer(at+Vector3.forward*25));
            mode=Mode.Chase;
            Debug.Log("SIGHT chase31="+SeesPlayer(at+Vector3.forward*31)+" chase33="+SeesPlayer(at+Vector3.forward*33));
            var e=new Echo{actor=mother,active=true,unseen=2};
            Debug.Log("SIGHT echo23="+EchoSees(e));
            cover=new District.Cover("QA",at,at,1,true);
            Debug.Log("SIGHT hidden="+SeesPlayer(player.transform.position)+" echoHidden="+EchoSees(e));
            cover=null;
            mother.Pose(new Vector3(-23.7f,-1.37f,35),Vector3.left,0);
            Debug.Log("SIGHT wall="+SeesPlayer(new Vector3(-27.5f,-1.37f,35)));
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-city-vault")>=0){
            ChangeStory(StoryStage.Pursuit);firstExit=true;
            mother.Show(true);cover=null;exitCutscene=0;
            int cases=0,passed=0;
            foreach(var track in new[]{(-12f,46f,-12f,53f),(12f,46f,12f,53f),(-23.7f,35f,-29f,35f),(23.7f,40.5f,27.4f,40.5f),(11f,12.5f,7.6f,12.5f),(11f,14f,6f,14f)}){
                cases++;
                if(!WalkGrid.Floor(Point(track.Item1,track.Item2),out var startAt)||
                    !WalkGrid.Floor(Point(track.Item3,track.Item4),out var aim)){
                    Debug.Log("VAULT SKIP "+track);continue;
                }
                ResetEchoes();vaultRest=0;jumpWait=30;mother.escapeRetry=0;mother.Mutation(0);
                Go(Zone.Street,aim+Vector3.up*.04f,0);
                mother.Pose(startAt,aim-startAt,0);BeginChase(aim,"test");graceTime=5;
                trackingTarget=aim;trackingTime=5;
                bool fired=false,contact=false;
                for(int n=0;n<180;n++){
                    currentTime+=1f/60;TickStreetJump(1f/60,true);MoveMother(aim,1f/60);
                    mother.Pursuit(true);mother.Animate();
                    if(vaulting)fired=true;
                    if(fired&&!vaulting)break;
                    var b=mother.Root.GetComponent<CapsuleCollider>();
                    var center=mother.Root.position+b.center;
                    float y=b.height*.5f-b.radius;
                    if(Physics.CheckCapsule(center-Vector3.up*y,center+Vector3.up*y,b.radius,1<<8,QueryTriggerInteraction.Ignore))contact=true;
                    if(cases==2&&(n==9||n==34||n==46||n==63||n==78||n==91))
                        yield return View("Vault"+n,startAt+new Vector3(4.46f,2.32f,3.1f),-95,2);
                    if(n%60==0)yield return null;
                }
                if(fired&&!contact&&!vaulting)passed++;
                Debug.Log($"REAL VAULT {track} fired={fired} contact={contact} end={mother.Root.position}");
            }
            Debug.Log("REAL VAULT COMPLETE "+passed+"/"+cases);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-vault")>=0){
            ChangeStory(StoryStage.Pursuit);firstExit=true;
            mother.Show(true);cover=null;exitCutscene=0;
            var startPos=new Vector3(0,-1.37f,57);
            var aim=startPos+Vector3.forward*12;
            Go(Zone.Street,aim,180);
            var wall=new GameObject("QA barrier"){layer=District.ObstacleLayer};
            var block=wall.AddComponent<BoxCollider>();
            int failures=0;
            for(int i=0;i<6;i++){
                ResetEchoes();vaultRest=0;jumpWait=30;mother.escapeRetry=0;
                mother.Pose(startPos,Vector3.forward,0);mother.Mutation(i>=4?4:0);
                bool high=i%2==1;
                float height=high?7:1.48f;
                float dist=i==2?.46f:1.29f;
                block.size=new Vector3(6,height,.28f);
                wall.transform.position=startPos+new Vector3(0,height*.5f,dist);
                BeginChase(aim,"test");graceTime=0;
                mother.blockedFor=0;
                Physics.SyncTransforms();
                bool fired=false,intersect=false;Vector3 dest=default;
                for(int j=0;j<180;j++){
                    currentTime+=1f/60;
                    mother.TrackProgress(1f/60);
                    if(!fired&&StartEscape(mother,aim)){fired=true;dest=vaultEnd;}
                    TickStreetJump(1f/60,true);mother.Animate();
                    if(fired&&!vaulting)break;
                    var b=mother.Root.GetComponent<CapsuleCollider>();
                    var center=mother.Root.position+b.center;
                    float y=b.height*.5f-b.radius;
                    if(Physics.CheckCapsule(center-Vector3.up*y,center+Vector3.up*y,b.radius,1<<8,QueryTriggerInteraction.Ignore))intersect=true;
                    if(j%60==0)yield return null;
                }
                bool ok=fired&&!intersect&&!vaulting&&(high?dest.z<startPos.z+dist:dest.z>startPos.z+dist);
                if(!ok)failures++;
                Debug.Log($"VAULT {i} success={ok} fired={fired} contact={intersect} dest={dest}");
            }
            Object.Destroy(wall);
            Debug.Log("VAULT COMPLETE failures="+failures);Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-swerve")>=0){
            ChangeStory(StoryStage.Pursuit);mother.Show(true);
            Go(Zone.Street,new Vector3(0,-1.37f,70),0);
            mother.Pose(new Vector3(0,-1.37f,57),Vector3.forward,0);
            ResetEchoes();mother.Mutation(0);BeginChase(player.transform.position,"test");
            jumpWait=.35f;graceTime=0;cover=null;exitCutscene=0;
            int halted=0;float peak=0,side=0;
            for(int j=0;j<300;j++){
                float x=j<41?0:Mathf.Sin((j-41)*.04f)*2.3f;
                GoTest(new Vector3(x,-1.37f,70+j*.065f));
                TickStreetJump(1f/60,true);
                var p=mother.Root.position;var forward=mother.Root.forward;
                MoveMother(player.transform.position,1f/60);
                if(FlatDistance(mother.Root.position,p)<.01f)halted++;
                peak=Mathf.Max(peak,Vector3.Angle(forward,mother.Root.forward));
                if(j>=41&&j<=85)side=Mathf.Max(side,Mathf.Abs(mother.Root.position.x));
                if(j%60==0)yield return null;
            }
            void GoTest(Vector3 pos){player.enabled=false;player.transform.position=pos;player.enabled=true;}
            Debug.Log("SWERVE stopped="+halted+" maxturn="+peak+" sidewaysAir="+side+" end="+mother.Root.position);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-smooth")>=0){
            ChangeStory(StoryStage.Pursuit);mother.Show(true);
            const float dt=1f/60;
            routes.BodySize(0);mother.Mutation(0);ResetEchoes();
            foreach(var track in new[]{(0f,54f,0f,72f),(8.55f,20.35f,8.55f,27.15f),(-5.8f,22f,6.9f,39.6f),(-4.5f,-6f,4.5f,9f),(34f,22f,39f,26f),(-18f,46f,-26f,54f)}){
                if(!WalkGrid.Floor(Point(track.Item1,track.Item2),out var startAt)||
                   !WalkGrid.Floor(Point(track.Item3,track.Item4),out var goal)){Debug.Log("SKIP "+track);continue;}
                if(startAt.x< -17){
                    var problem=new Vector3(-24.5f,-1.37f,46.96f);
                    var path=WalkGrid.Find(problem,goal,3000,.29f,1.62f);
                    Debug.Log("PROBLEM path="+path.Count+" "+string.Join(",",path));
                    foreach(var c in Physics.OverlapSphere(problem+Vector3.up*.56f,1.61f,(1<<8)|(1<<9)))Debug.Log("SURFACE "+c.name+" "+c.bounds);
                    for(float z=46.8f;z<48.3f;z+=.1f){
                        var pos=problem;pos.z=z;
                        Debug.Log("FLOOR "+z+" "+WalkGrid.Floor(pos,out var g)+" "+g);
                    }
                }
                Go(Zone.Street,goal+Vector3.up*.04f,0);
                mother.Pose(startAt,goal-startAt,0);lastSeen=goal;
                mode=Mode.Chase;pathTime=0;exitCutscene=0;graceTime=9;
                int frames=0,stops=0,worst=0,consecutive=0,turns=0;
                for(;frames<600&&FlatDistance(mother.Root.position,goal)>1.15f;frames++){
                    var old=mother.Root.position;var dir=mother.Root.forward;
                    unseenTime=0;MoveMother(goal,dt);
                    if(FlatDistance(old,mother.Root.position)<.01f){stops++;worst=Mathf.Max(worst,++consecutive);}else consecutive=0;
                    if(Vector3.Angle(dir,mother.Root.forward)>35)turns++;
                    if(frames%120==0){Debug.Log("TRACE STEP "+mother.Root.position+" to "+motherStep+" goal "+goal);yield return null;}
                }
                Debug.Log($"SMOOTH {track} frames={frames} stopped={stops} worst={worst} snap={turns} remain={FlatDistance(mother.Root.position,goal):F2}");
            }
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-indoor-hunt")>=0){
            ChangeStory(StoryStage.Pursuit);
            firstExit=true;cover=null;exitCutscene=0;mother.Show(true);
            int failures=0;
            bool limit=System.Array.IndexOf(args,"-giant-door")>=0;
            var order=new[]{0,1,2,3,4};
            foreach(var r in RearAccess.routes){
                if(r==null)continue;
                keyRun?.Dispose();keyRun=new ChaseKeyRun(order,limit?7:0);
                ResetEchoes();mother.Mutation(limit?3:0);pathTime=0;
                currentBuilding=r.id==RearAccess.Academy?-1:r.id;
                var door=FrontAt(r.id);
                Vector3 from=door;
                for(int k=0;k<16;k++){
                    var guess=door+Quaternion.Euler(0,22.5f*k,0)*Vector3.back*6.8f;
                    if(guess.z< -15||guess.z<19&&Mathf.Abs(guess.x)>12.9f)continue;
                    if(!WalkGrid.Floor(guess,out var test,.39f,1.85f))continue;
                    var trail=WalkGrid.Find(test,door,2000,.28f,1.62f);
                    if(trail.Count==0||FlatDistance(trail[trail.Count-1],door)>.7f)continue;
                    from=test;break;
                }
                mother.Pose(from,door-from,0);
                routes.BodySize(0);
                var target=r.Approach;
                Go(r.id==RearAccess.Academy?Zone.AcademyHall:Zone.CityInterior,target,180);
                Physics.SyncTransforms();graceTime=100;
                int j=0;
                for(;j<450;j++){
                    if(limit&&FlatDistance(mother.Root.position,door)<9)mother.Mutation(0);
                    InsidePursuit(1f/30,target);

                    if(motherInside&&CanSee(mother.Root.position,target,1.18f))break;
                    if(j%75==0)yield return null;
                }
                bool reached=j<450;
                var end=mother.Root.position;
                if(limit){
                    if(reached){
                        TickEchoes(.033f,true);
                        keyRun.Dispose();keyRun=new ChaseKeyRun(order,15);
                        ExcludeGiants();TickEchoes(.033f,true);
                        for(int i=0;i<100;i++){
                            mother.Mutation(4);routes.BodySize(mother.ActualStage);
                            InsidePursuit(.033f,target);
                        }
                        keyRun.Dispose();keyRun=new ChaseKeyRun(order,31);
                        TickEchoes(.033f,true);
                        for(int i=0;i<100;i++)InsidePursuit(.033f,target);
                    }
                    bool outOnly=reached&&!motherInside&&!followingExit&&Mathf.Abs(mother.Root.position.x)<60;
                    foreach(var e in echoes)if(e!=null&&e.active&&e.insideBuilding>=0)outOnly=false;
                    if(!outOnly)failures++;
                    Debug.Log("GIANT DOOR "+r.id+" success="+outOnly+" stage="+mother.ActualStage);
                    continue;
                }
                bool escaped=RearStep(.25f,player.transform.position,true)&&followingExit;
                for(int k=0;k<320&&followingExit;k++)WaitAtDoor(1f/30);
                bool outside=escaped&&!followingExit&&FlatDistance(mother.Root.position,r.landing)<.15f;
                if(!reached||!outside)failures++;
                Debug.Log("HUNT "+r.id+" from="+FlatDistance(from,door)+" reach="+reached+" ticks="+j+" end="+end+" target="+target+" outside="+outside);
            }
            if(!limit){
                var info=CityDistrict.Buildings[4];currentBuilding=4;
                Go(Zone.CityInterior,info.Inside,0);motherInside=true;graceTime=0;storyReady=true;
                mother.Pose(info.Inside+Vector3.forward*.69f,Vector3.back,0);
                int attempt=keyAttempt;
                InsidePursuit(.033f,info.Inside);
                bool ok=keyAttempt>attempt&&zone==Zone.AcademyHall&&keyRun.Count==0&&!followingExit&&!motherInside;
                Debug.Log("RETRY after indoor catch "+ok);
                if(!ok)failures++;
            }
            Debug.Log("HUNT COMPLETE failures="+failures);Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-spring")>=0){
            ChangeStory(StoryStage.Pursuit);
            Go(Zone.Street,new Vector3(0,-1.37f,70),0);
            cover=null;signalBlock=0;newPhone=false;firstExit=true;
            var used=new System.Collections.Generic.HashSet<string>();
            int errors=0;string prevText=null;
            for(int i=0;i<1000;i++){
                if(i%10==0)used.Clear();
                var message=NextTrackingText();
                if(!used.Add(message)||message==prevText)errors++;
                prevText=message;
            }
            int remaining=textsLeft;signalBlock=3;SendTracking();
            if(textsLeft!=remaining)errors++;
            signalBlock=0;SendTracking();
            if(trackingClock!=15||textsLeft==remaining)errors++;
            Debug.Log("TRACK 1000 failures="+errors);
            ResetEchoes();mother.Show(true);mother.Mutation(0);
            exitCutscene=0;graceTime=0;trackingTime=0;
            mother.Pose(new Vector3(0,-1.37f,57),Vector3.forward,0);
            BeginChase(player.transform.position,"test");jumpWait=.35f;
            Debug.Log("SIGN centralLane="+SeesRunway(mother,Vector3.forward,24.25f));
            for(int ix=-55;ix<=55;ix++){
                float x=ix*.5f;
                if(!WalkGrid.Floor(new Vector3(x,-1.37f,57),out var line))continue;
                mother.Pose(line,Vector3.forward,0);
                if(SeesRunway(mother,Vector3.forward,28f)&&CanSee(line,line+28*Vector3.forward,30))
                    Debug.Log("CLEAR STRAIGHT "+x);
            }
            mother.Pose(new Vector3(-20f,-1.37f,57),Vector3.forward,0);
            player.enabled=false;player.transform.position=new Vector3(-20f,-1.37f,84);player.enabled=true;
            lastSeen=player.transform.position;pathTime=0;
            var roof=new GameObject("QA ceiling"){layer=District.ObstacleLayer};
            roof.transform.position=mother.Root.position+Vector3.forward*6+Vector3.up*3.7f;
            var slab=roof.AddComponent<BoxCollider>();slab.size=new Vector3(5,.1f,3);
            Physics.SyncTransforms();
            Debug.Log("LOW CEILING blocked="+!SeesRunway(mother,Vector3.forward));
            roof.SetActive(false);Object.Destroy(roof);Physics.SyncTransforms();
            if(System.Array.IndexOf(args,"-rates")>=0){
                int issues=0;
                foreach(int hz in new[]{24,30,45,60,75,90,120,144}){
                    float baseline=0;
                    foreach(float range in new[]{17f,27f}){
                        float step=1f/hz;
                        ResetStreetJump();jumpWait=.35f;pathTime=0;
                        var start=new Vector3(-20f,-1.37f,57);
                        mother.Pose(start,Vector3.forward,0);
                        player.enabled=false;player.transform.position=start+Vector3.forward*range;player.enabled=true;
                        lastSeen=player.transform.position;Physics.SyncTransforms();
                        var rig=mother.Root.Find("한서진 4");
                        Vector3 takeoff=start;float peak=0,horizontal=0;bool lifted=false;
                        for(int k=0;k<3*hz;k++){
                            TickStreetJump(step,true);MoveMother(player.transform.position,step);
                            mother.Pursuit(true);mother.Animate();
                            float y=rig.localPosition.y;
                            if(y>.0001f&&!lifted){takeoff=mother.Root.position;lifted=true;}
                            if(y<=.0001f&&lifted){horizontal=FlatDistance(takeoff,mother.Root.position);break;}
                            peak=Mathf.Max(peak,y);
                        }
                        if(range<20)baseline=horizontal;
                        float ratio=horizontal/Mathf.Max(.001f,baseline);
                        bool ok=peak>2.98f&&peak<3.02f&&Mathf.Abs(horizontal-(range<20?11.18f:22.36f))<.65f&&(range<20||Mathf.Abs(ratio-2)<.055f);
                        if(!ok)issues++;
                        Debug.Log($"RATES hz={hz} range={range} distance={horizontal:F3} height={peak:F3} ratio={ratio:F3} ok={ok}");
                        yield return null;
                    }
                }
                Debug.Log("RATES COMPLETE failures="+issues);Application.Quit();yield break;
            }
            bool inAir=false;Vector3 startJump=Vector3.zero;
            float peakLift=0;
            for(int j=0;j<120;j++){
                TickStreetJump(1f/60,true);
                MoveMother(player.transform.position,1f/60);
                mother.Pursuit(true);mother.Animate();
                float yNow=mother.Root.Find("한서진 4").localPosition.y;
                peakLift=Mathf.Max(peakLift,yNow);
                bool nowAir=yNow>.0001f;
                if(!inAir&&nowAir)startJump=mother.Root.position;
                if(inAir&&!nowAir)Debug.Log("FLIGHT distance="+FlatDistance(startJump,mother.Root.position)+" rise="+peakLift);
                inAir=nowAir;
                if(j==19||j==26||j==46||j==66||j==86||j==106||j==118){
                    var p=mother.Root.position;
                    var lift=mother.Root.Find("한서진 4").localPosition.y;
                    if(j==66)Debug.Log("AIR catch allowed="+CanReachDuringJump(mother));
                    Debug.Log("SPRING "+j+" "+p+" lift="+lift+" wait="+jumpWait);
                    yield return View("Spring"+j,p+new Vector3(4.08f,2.11f,1.45f),-110,0);
                }
            }
            int count=0;float lastStart=-100,minGap=100;
            for(int tick=0;tick<7200;tick++){
                bool flying=jumper!=null;
                if(!flying&&mother.Root.position.z>59){
                    mother.Pose(new Vector3(-20f,-1.37f,57),Vector3.forward,0);
                    pathTime=0;
                }
                TickStreetJump(1f/60,true);
                if(!flying&&jumper!=null){
                    minGap=Mathf.Min(minGap,tick/60f-lastStart);lastStart=tick/60f;count++;
                }
                MoveMother(player.transform.position,1f/60);
                if(tick%300==0)yield return null;
            }
            Debug.Log("SPRING COMPLETE starts="+count+" shortest="+minGap+" cooldown="+jumpWait);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-chase-speed")>=0){
            ChangeStory(StoryStage.Pursuit);
            Go(Zone.Street,new Vector3(0,-1.37f,70),0);
            mother.Show(true);mother.Mutation(0);
            BeginChase(player.transform.position,"test");graceTime=30;exitCutscene=0;
            var start=new Vector3(0,-1.37f,57);
            mother.Pose(start,Vector3.forward,0);
            Physics.SyncTransforms();
            for(int k=0;k<60;k++)MoveMother(player.transform.position,1f/60);
            Debug.Log("SPRINT city "+FlatDistance(start,mother.Root.position));
            BeginFollowup(5);schoolGrace=999;schoolHidden=false;Physics.SyncTransforms();
            foreach(bool yard in new[]{false,true}){
                schoolMask=0;
                start=FollowupWorld.P(8,yard?0:1,yard?-51:0);
                mother.Pose(start,Vector3.left,0);Brain.lift=1.18f;Brain.open=yard?1:0;
                Brain.heading=Vector3.left;Brain.path.Clear();Brain.seen=start+Vector3.left*13;
                for(int k=0;k<60;k++)SchoolMother(1f/60,start+Vector3.left*13);
                Debug.Log("SPRINT "+(yard?"yard":"hall")+" "+FlatDistance(start,mother.Root.position));
            }
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-portals")>=0){
            Go(Zone.Street,AcademyDoor,0);
            foreach(var r in RearAccess.routes){
                if(r==null||!r.ready)continue;
                Vector3 side=Vector3.Cross(Vector3.up,r.outward);
                Vector3 view=r.wall+r.outward*3.19f+side*.41f+Vector3.up*1.57f;
                yield return View("Ext"+r.id,view,Quaternion.LookRotation(r.wall+Vector3.up*1.26f-view).eulerAngles.y,5);
                yield return View("Land"+r.id,r.landing+Vector3.up*1.51f,Quaternion.LookRotation(r.departure).eulerAngles.y,7);
            }
            foreach(var r in RearAccess.routes){
                if(r==null||!r.ready)continue;
                CityDistrict.Activate(r.id==22?-1:r.id);
                Physics.SyncTransforms();
                yield return View("In"+r.id,r.inner-r.normal*2.37f+Vector3.up*1.559f,Quaternion.LookRotation(r.normal).eulerAngles.y,9);
            }
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-proof")>=0){
            Go(Zone.Street,AcademyDoor,0);Physics.SyncTransforms();
            int j=0;
            foreach(var s in new (float x,float y,float z,float yaw,float tilt)[]{
                (2.28f,1.56f,1.88f,45,13),(5.86f,.21f,9.3f,23,5),(7.13f,-.44f,10.75f,0,15),
                (0,.25f,43,0,-5),(.2f,.24f,74,0,-7),(0,.23f,51,180,-6),(2.91f,1.56f,1,0,5),
                (5,.1f,13.35f,51,9),(2.25f,.21f,80.7f,-134,-4),(0,.15f,68,0,-5),
                (-8.7428f,-.1801f,6.3458f,65.388f,30.906f),(37,.25f,20.48f,0,-13),(3.74f,1.59f,3.68f,46,17),(5.21f,.04f,13.45f,6,9),(4.39f,1.318f,4.67f,53,16),(5.2f,.21f,10.42f,146,9),(-18.3f,.22f,53.3f,32,1),(-20,.23f,49,34,3),(-10,.2f,51,8,4),(-18,.21f,55,90,2),(-10,.25f,62,190,4),(-7,.24f,52,-50,2),(-18,.29f,59,27,4),(-17,.19f,57.5f,32,1),(-12,.21f,66,30,5),(-13,.25f,49,15,2),(-21,.21f,53.17f,39,2),(10.89f,1.542f,3.74f,-57,21),(11.2f,1.58f,4.42f,-66,23),(6.72f,1.54f,2.94f,9,24),(10.41f,.18f,9.82f,174,-6),(4.46f,.95f,6.75f,96,18)}){
                yield return View("Spot"+j++,new Vector3(s.x,s.y,s.z),s.yaw,s.tilt);
            }
            CityDistrict.Activate(14);
            var hub=CityDistrict.Buildings[14].Inside;
            yield return View("Bench",hub+new Vector3(2,1.33f,.11f),44,16);
            yield return View("Seat",hub+new Vector3(4.66f,1.45f,4.2f),180,24);
            CityDistrict.Activate(-1);Physics.SyncTransforms();
            yield return GiantAudit();
            yield return LivePackAudit();
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-avenue")>=0){
            ChangeStory(StoryStage.Confront);
            Go(Zone.Street,AcademyDoor,0);
            SurfacePairs(Path.Combine(folder,"roads.tsv"),new Vector3(0,0,44),75);
            int j=0;
            foreach(var s in new (float x,float y,float z,float yaw,float tilt)[]{
                (17,.29f,22,75,0),(37,.31f,20,0,-10),(46,.28f,23,-55,0),(38,.3f,25,0,-6),(28,.31f,24,66,0),(38,.3f,42,180,0),
                (-9,1.6f,-10,0,-4),(-4,1.6f,-6,100,4),(0,.21f,20,0,4),(-32,.2f,40,-29,-3),
                (24,.28f,43,70,1),(0,.25f,48,0,3),(0,.25f,80,0,0),(0,.25f,105,180,0),(38,.3f,24,90,4),(38,.3f,24,-90,4),(33,.25f,20.7f,26,-14),(36,.25f,23.4f,-105,3),(28,.24f,29,135,6),(0,.26f,44,0,2)}){
                yield return View("Road"+j++,new Vector3(s.x,s.y,s.z),s.yaw,s.tilt);
            }
            foreach(int id in new[]{18,4,5,6,7,8,9,10,11,12,0,13,14,15,16,17,19,20,21}){
                CityDistrict.Activate(id);Physics.SyncTransforms();
                var site=CityDistrict.Buildings[id];var entry=site.Inside+Vector3.up*1.55f;
                SurfacePairs(Path.Combine(folder,"room"+id+".tsv"),entry,13);
                yield return View("Room"+id,entry,0,7);
                yield return View("L"+id,entry+new Vector3(0,0,4),-67,4);
                yield return View("R"+id,entry+new Vector3(0,0,4),72,6);
                if(id==18){
                    yield return View("LobbyRear",entry+new Vector3(0,0,11),180,5);
                    var kp=KeySites.RoomPoint(id);Debug.Log("GALLERY key at "+kp);
                }
            }
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-campus")>=0){
            ChangeStory(StoryStage.Confront);
            BeginFollowup(2);
            yield return View("Dining",followWorld.PhonePoint+new Vector3(0,.78f,-1.08f),0,34);
            BeginFollowup(4);
            yield return View("Class",player.transform.position+Vector3.up*1.12f,-90,16);
            BeginFollowup(5);int i=0;
            if(System.Array.IndexOf(args,"-cleaner")>=0){
                yield return View("GymSeat",FollowupWorld.P(58,0,-33)+new Vector3(4,1.65f,-5.6f),137,6);
                yield return View("FieldSeat",FollowupWorld.P(32,0,-51)+new Vector3(-5,1.65f,-4),51,6);
                foreach(var e in followWorld.Cabinets){
                    if(!followWorld.InteriorAt(e.Key))continue;
                    string tag=followWorld.PersonalAt(e.Key)?(followWorld.HidePoints[e.Key].x<FollowupWorld.SchoolX?"West":"East"):"";
                    var floor=Mathf.RoundToInt(followWorld.HidePoints[e.Key].y/3.6f)+1;
                    var spot=followWorld.HidePoints[e.Key]+Vector3.forward*.74f;
                    PlaceFollowPlayer(spot,180);
                    RenderView(.02f);
                    yield return View(tag+"Outside"+floor,spot+Vector3.up*1.54f,180,16);
                    int hit=followWorld.ShelterNear(spot);
                    SetCampusCover(hit);RenderView(.02f);
                    if(!cabinetView||CabinetIndex!=e.Key)Debug.LogError("CABINET FAILED "+e.Key);
                    yield return View(tag+"Default"+floor,eyes.transform.position,yaw,pitch);
                    foreach(float a in new[]{0f,46f,-44f,-60f,60f,-78f,78f,-112f,112f}){
                        yaw=aimYaw=a;pitch=aimPitch=a==0?4:a==46?39:a==-44?35:0;
                        RenderView(.02f);
                        yield return View(tag+"Inside"+floor+"a"+a,eyes.transform.position,yaw,pitch);
                    }
                    SetCampusCover(-1);RenderView(.02f);
                    if(Mathf.Abs(eyes.nearClipPlane-.055f)>.001f)Debug.LogError("CABINET FAILED clip restore");
                    Debug.Log("CABINET "+tag+" floor "+floor+" id "+hit+" expected "+e.Key+" exited "+!cabinetView+" yaw "+yaw+" stationary "+(player.transform.position==spot));
                }
                Application.Quit();yield break;
            }
            if(System.Array.IndexOf(args,"-sash")>=0){
                foreach(var d in followWorld.Fixtures)if(d.Sliding)followWorld.SetDoor(d,true);
                for(int k=0;k<=6;k++){
                    if(k>0)followWorld.TickFixtures(.055f);
                    Physics.SyncTransforms();
                    Debug.Log("DOOR PLANES "+k);
                    followWorld.PlaneAudit(true);
                    yield return View("Slide"+k,FollowupWorld.P(-36,3,1.015f)+Vector3.up*1.56f,0,3);
                }
                followWorld.ResetFixtures();Physics.SyncTransforms();
            }

            if(System.Array.IndexOf(args,"-observer")>=0){
                var yard=followWorld.Yard;
                PlaceFollowPlayer(yard+Vector3.back*8,0);
                schoolMask=31;SyncShadows();
                mother.Pose(yard+Vector3.back*4,Vector3.back,0);mother.Fly(1.6f,0,1);mother.Animate();
                for(int step=0;step<150;step++)TickObserver(.1f,player.transform.position);
                yield return View("Watch",player.transform.position+Vector3.up*1.58f,0,-14);
                yield return View("WatchSide",yard+new Vector3(6,1.5f,-9),-40,-12);
                var door=followWorld.StaffDoor;var hall=FollowupWorld.P(-16,0,1.55f);
                PlaceFollowPlayer(hall,0);
                yield return View("FacultyDoor",hall+Vector3.up*1.6f,0,4);
                UseSchoolFixture(door,hall);
                for(int t=0;t<80;t++)followWorld.TickFixtures(.02f);
                yield return View("FacultyOpen",hall+Vector3.up*1.6f,0,4);
                Application.Quit();yield break;
            }
            if(System.Array.IndexOf(args,"-fly")>=0){
                foreach(int stage in new[]{0,1,2,3,4,5}){
                    foreach(bool field in new[]{false,true}){
                        Vector3 pt=field?followWorld.Yard:FollowupWorld.P(-8,3,0);
                        mother.Show(true);mother.Pose(pt,Vector3.back,0);mother.Nightmare(stage);
                        float h=field?2.4f:1.2f+.02f*stage;
                        mother.Fly(h,field?1:0,1);mother.Animate();
                        yield return View((field?"Sky":"Hall")+stage,pt+new Vector3(0,field?1.65f:1.37f,field?-3.51f:-2.11f),0,field?-12:5);
                        if(field)yield return View("Side"+stage,pt+new Vector3(3.45f,1.69f,-2.27f),-55,-10);
                    }
                }
                Application.Quit();yield break;
            }

            if(System.Array.IndexOf(args,"-portrait")>=0){
                var pt=FollowupWorld.P(-8,3,0);
                foreach(int stage in new[]{-1,0,5}){
                    mother.Show(true);mother.Pose(pt,Vector3.back,stage>0?1:0);mother.Nightmare(stage);mother.Animate();
                    yield return View("Face"+stage,pt+new Vector3(0,stage<0?1.49f:stage==0?1.53f:1.61f,-.54f),0,0);
                    yield return View("Run"+stage,pt+new Vector3(0,1.35f,-2.2f),0,10);
                }
                Application.Quit();yield break;
            }
            if(System.Array.IndexOf(args,"-stone")>=0){
                int idx=0;
                yield return View("Seam",new Vector3(1800,8.13f,-17.82f),90f,-3);
                yield return View("Glazing",new Vector3(1815.12f,8.13f,-11.88f),114f,8);
                int bay=0;
                foreach(var pose in new[]{(11f,-4.7f,191f),(10f,-11.89f,5f),(-9f,-5.9f,209f),(-12f,-10.6f,35f)})
                    yield return View("Bay"+bay++,FollowupWorld.P(pose.Item1,2,pose.Item2)+Vector3.up*1.56f,pose.Item3,7);
                int lobby=0;
                foreach(var pose in new[]{(0f,-17f,180f),(0f,-22f,0f),(0f,-25f,182f),(0f,-39f,180f),(4f,-33f,53f),(-3f,-31f,-94f),(1f,-41f,8f)})
                    yield return View("Lobby"+lobby++,FollowupWorld.P(pose.Item1,0,pose.Item2)+Vector3.up*1.56f,pose.Item3,5);
                for(int floor=0;floor<4;floor++){
                    bool top=floor==3;
                    yield return View("Lav"+floor,FollowupWorld.P(top?31:33,floor,top?-5.6f:5.6f)+Vector3.up*1.56f,top?214:-34,9);
                    yield return View("Sink"+floor,FollowupWorld.P(top?32:35,floor,top?-5.5f:5.5f)+Vector3.up*1.56f,top?117:63,9);
                }
                foreach(var pos in new[]{(-32,2,-.3f,180),(-16,0,-.3f,180),(28,0,-63,180),(58,0,-40,180),(-44,0,-34,270),(52,0,-19,65),(0,1,-18,270),(40,3,0,90),(-40,1,0,270),(0,0,-53,0),(30,0,-38,43)})
                    yield return View("Site"+idx++,FollowupWorld.P(pos.Item1,pos.Item2,pos.Item3)+Vector3.up*1.56f,pos.Item4,4);
                foreach(int wing in new[]{0,1,6}){
                    var flight=followWorld.StairFlights[wing];int j=0;
                    foreach(var k in new[]{1,3,6,9,10,13,flight.Count-2}){
                        var dir=flight[2].z>flight[1].z?0:180;
                        yield return View("Stone"+wing+"-"+j++,flight[k]+Vector3.up*1.54f,dir+(k>=10&&k<flight.Count-2?180:0),k==flight.Count-2?25:k==9?0:-6);
                    }
                }
                for(int j=0;j<7;j++)yield return View("Glass"+j,FollowupWorld.P(38.25f,1,7.15f+(j-3)*.28f)+Vector3.up*1.55f,90+(j-3)*6,4);
                Debug.Log("STONE COMPLETE");Application.Quit();yield break;
            }
            if(System.Array.IndexOf(args,"-rooms")>=0){
                string tag=System.Array.IndexOf(args,"-prior")>=0?"Before":"After";
                for(int floor=0;floor<4;floor++){
                    int count=floor==3?10:5;
                    for(int r=0;r<count;r++){
                        float x=-40+(r+.5f)*80/count;
                        float offset=floor==3?2.5f:5.65f;
                        yield return View(tag+floor+"Room"+r,FollowupWorld.P(x+offset,floor,5.39f)+Vector3.up*1.61f,-52,8);
                        yield return View(tag+floor+"Reverse"+r,FollowupWorld.P(x-offset,floor,12.6f)+Vector3.up*1.59f,127,8);
                    }
                }
                i=0;
                foreach(var a in new(float x,int f,float z,float yaw,float pitch)[]{
                  (-44,2,1.35f,-90,2),(-52,2,11,155,9),(47,1,12,180,3),(51,2,-12,180,1),
                  (0,0,-31,180,7),(18,0,-30,-23,2),(-19,0,-28,180,2),(14,1,-8,88,4),
                  (0,2,-1,179,3),(0,0,-1,180,4),(26,3,-8,80,3),(-31,0,-7,88,4),
                  (-29,3,1,-90,1),(-32,2,1,3,1),(5,3,9,92,9),(-15,0,10,180,9),
                  (32,1,6.58f,0,9),(32,1,6.58f,-63,8),(57,0,-28,120,8),(57,0,-39,46,7),
                  (-11,0,-52,30,-7),(6,0,-58,216,4),(-32,0,-42,-60,7),(-26,0,-25,-61,1),(36,1,7.15f,90,4),(37.7f,0,5.5f,90,5),(33,3,-7.15f,90,2),(29,0,7,175,5),(17,1,9,96,13),(-31,0,10,6,11),(-32,0,11.2f,0,15),
                  (38.29f,1,7.15f,90,34),(-34.5f,3,8,90,0),(-37.23f,0,9,-90,0),
                  (37.9f,1,7.15f,90,2),(-26,2,9,-90,6),(-23.2f,1,9,90,0),
                  (30,0,6.4f,63,1),(37.7f,2,6.2f,110,21),(-36.2f,3,9,-87,4),
                  (-2.5f,0,7.6f,12,3),(15,0,9,28,2),(0,1,9,4,0),(15,1,9,-17,0),
                  (29.5f,0,5.12f,-40,8),(29.5f,0,5.12f,104,3),(26,3,-6,66,6),(59,0,-34,89,-10),(58,0,-15,180,-6),(0,0,-33,180,4),(0,0,-40,0,-1),(0,1,-26,0,0),(27.685f,1,6.85f,0,3),(27.685f,1,9.9f,0,52),(27.685f,1,10.4f,180,20),(27.685f,1,6.90f,24,15),(27.685f,1,9.93f,180,24),(27.045f,3,-9.4f,0,21),(30,3,-5,175,4),(-34,0,-30,0,-3),(-37,0,-29,26,0),(-28,0,-26,-79,5),(-36,0,-41,-35,2),(-36,0,-54,100,1)
                })yield return View(tag+"Walk"+i++,FollowupWorld.P(a.x,a.f,a.z)+Vector3.up*1.55f,a.yaw,a.pitch);
                Debug.Log("ROOMS COMPLETE");Application.Quit();yield break;
            }
            foreach(var a in new(float x,int f,float z,float yaw,float pitch)[]{
                (-35,3,1,90,2),(0,0,-10,180,5),(0,0,-39,180,4),(32,0,7,24,5),
                (34,0,9,88,8),(-47,0,-12,0,0),(-3.2f,0,-18,180,0),(0,0,-51,0,-6),
                (-20,0,8,50,7),(-34,3,6,-65,7),(16,1,-1,135,4),(30,3,-5,165,5),(-20,0,-8,180,1),(20,0,-9,180,1),(0,2,-7,92,8),(58,0,-23,175,6),(20,0,-22,0,-7),(0,0,-30,0,0)
            })yield return View("Campus"+i++,FollowupWorld.P(a.x,a.f,a.z)+Vector3.up*1.53f,a.yaw,a.pitch);
            mother.Pose(FollowupWorld.P(0,0,0),Vector3.back,0);mother.Show(true);mother.Animate();
            yield return View("CampusMom",FollowupWorld.P(0,0,0)+new Vector3(0,1.43f,-1.52f),0,11);
            yield return View("FaceSchool",mother.FaceFocus+new Vector3(0,.01f,-.48f),0,0);
            schoolMask=31;SyncShadows();
            for(int j=0;j<5;j++){
                var a=shadows[j].actor;
                a.Pose(FollowupWorld.P((j<3?j-3:j-2)*1.35f,0,.69f),Vector3.back,0);a.Animate();
            }
            mother.Animate();
            yield return View("CampusSix",new Vector3(FollowupWorld.SchoolX-.55f,1.41f,-5.83f),0,5);
            Debug.Log("CAMPUS COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-west")>=0){
            Go(Zone.Street,new Vector3(-37,-1.31f,42),0);eyes.enabled=true;
            int shot=0;
            foreach(var a in new(float x,float z,float h,float yaw,float tilt)[]{
                (0,112,.19f,0,-3),(-7,117,.2f,0,1),(10,122.7f,.22f,180,2),(-32,114,.15f,0,2),
                (-37,45,.21f,180,6),(-37,26,.18f,0,1),(-48,38,.15f,44,1),(-29,36,.23f,-41,1),
                (-49,43,.18f,0,1),(-27,42,.18f,0,3),(-48,59,.2f,93,1),(-27,60,.18f,268,2),
                (-52,53,23,100,67),(-38,34,27,0,88),(-53,34,.18f,-80,4),(-27,30,.18f,67,1),
                (0,119,45,0,90),(-30,119,23,0,90),(30,119,23,0,90),(0,122.9f,.23f,180,4),(-19,116,.15f,39,4),(20,115,.2f,-42,4),(-48,115,.1f,0,1),(47,115,.12f,0,1)
            })yield return View("West"+shot++,new Vector3(a.x,a.h,a.z),a.yaw,a.tilt);
            foreach(int z in new[]{28,33,38,42,44,46,48,50,52,55,58,60}){
                string row="";
                for(int x=-54;x< -24;x++){
                    var p=new Vector3(x,-1.4f,z);
                    row+=WalkGrid.Floor(p,out _,.36f)?".":"X";
                }
                Debug.Log("LOT "+z+" "+row);
            }
            foreach(float side in new[]{-48f,-27f}){
                Go(Zone.Street,new Vector3(-37,-1.32f,43.5f),0);Physics.SyncTransforms();
                foreach(var goal in new[]{new Vector3(side,-1.4f,43.5f),new Vector3(side,-1.4f,60),new Vector3(-37,-1.4f,60)}){
                    var route=WalkGrid.Find(player.transform.position,goal,20000,.36f);
                    if(route!=null)foreach(var node in route){
                        for(int tick=0;tick<250&&FlatDistance(player.transform.position,node)>.09f;tick++){
                            var delta=node-player.transform.position;delta.y=0;
                            StepMovement(Vector3.ClampMagnitude(delta,.08f),.02f,false);
                        }
                    }
                    Debug.Log((FlatDistance(player.transform.position,goal)<.46f?"PASS":"FAIL")+" MARKET "+side+" to "+goal+" got "+player.transform.position);
                }
            }
            Debug.Log("WEST COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-faces")>=0){
            eyes.clearFlags=CameraClearFlags.SolidColor;eyes.backgroundColor=new Color(.281f,.306f,.33f);
            eyes.fieldOfView=34;int group=0;
            foreach(var role in new(string role,int variant)[]{("수업 중인 학생",0),("수업 중인 학생",1),("수업 중인 학생",2),("수업 중인 학생",3),("윤민재",0),("건물 직원",4),("분식집 사장님",0),("수학 선생님",0),("단지 관리인",0),("박은주",0),("건물 직원",9),("외삼촌",0)}){
                var pivot=new Vector3(0,110,0);
                var actor=District.Person(role.role,pivot,Color.gray,role.variant);
                if(group<4)actor.Sit(true);
                actor.Pose(pivot,Vector3.back,0);for(int step=0;step<16;step++)actor.Animate();
                yield return null;
                var point=actor.FaceFocus;
                point.y=pivot.y+(group<4?1.07f:Mathf.Max(1.28f,point.y-pivot.y-.04f));
                foreach(int angle in new[]{0,45,90,-90}){
                    var pos=point+Quaternion.Euler(0,angle,0)*Vector3.back*.83f;
                    yield return View("Face"+group+"_"+angle,pos,angle,0);
                }
                actor.Show(false);group++;
            }
            Debug.Log("FACES COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-urban")>=0){
            Go(Zone.Street,new Vector3(-37,-1.31f,42),0);
            if(System.Array.IndexOf(args,"-trace")>=0){yield return TraceStreet(folder);yield break;}
        if(System.Array.IndexOf(args,"-stability")>=0){yield return StabilityWalk(folder,args);yield break;}
        if(System.Array.IndexOf(args,"-motion")>=0){yield return MotionAudit(folder,args);yield break;}
        eyes.enabled=true;
            int i=0;
            foreach(var camera in new (float x,float z,float y,float yaw,float pitch)[]{
                (13,58,.15f,0,-8),(9,60,.17f,48,-6),(-37,39,.2f,0,-6),(-37,43,.15f,180,5),
                (-37,27,.15f,180,3),(-47,21,.15f,-109,0),(-29,23,.15f,135,0),(-14,22,.15f,180,5),
                (-10,17,.19f,208,2),(-11,5,1.54f,300,6),(6,-1,1.51f,180,4),(11,-5,1.55f,0,0),
                (11,3,1.54f,240,6),(2,2,1.57f,126,5),(10,15,.16f,100,0),
                (-37,60,.13f,0,-3),(37,59,.13f,0,-5),(37,85,.13f,0,-6),(-10,-10,1.58f,0,-5)
            })yield return View("Block"+i++,new Vector3(camera.x,camera.y,camera.z),camera.yaw,camera.pitch);
            int errors=0;
            foreach(float x in new[]{-53f,-48f,-37f,-31f,-26f,-14f,14f,21f,35f,52f}){
                Go(Zone.Street,new Vector3(x,-1.31f,21.4f),180);Physics.SyncTransforms();
                float maxStep=0;
                for(int j=0;j<55;j++){
                    var prev=player.transform.position;
                    DrivePlayer(.02f,true,Vector3.back,false);
                    maxStep=Mathf.Max(maxStep,WalkGrid.Flat(prev,player.transform.position));
                }
                if(maxStep>.21f)errors++;
                Debug.Log("EDGE "+x+" max="+maxStep+" final="+player.transform.position);
            }
            Debug.Log("URBAN COMPLETE fails="+errors);Application.Quit();yield break;
        }
        if(System.Array.IndexOf(args,"-backdoors")>=0){
            int passed=0,failed=0;
            firstExit=rearEscaped=motherLeftCar=pursued=true;
            ChangeStory(StoryStage.Pursuit);
            firstExit=true;
            ChangeStory(StoryStage.Pursuit);
            firstExit=true;graceTime=999;
            foreach(var r in RearAccess.routes){
                if(r==null)continue;
                bool academy=r.id==RearAccess.Academy;
                currentBuilding=academy?-1:r.id;
                var entry=academy?Interiors.HallExit:CityDistrict.Buildings[r.id].Inside;
                Go(academy?Zone.AcademyHall:Zone.CityInterior,entry,0);
                Physics.SyncTransforms();
                if(!r.ready||r.door==null){Debug.LogError("REAR FAIL missing "+r.id);failed++;continue;}
                var dir=r.normal;
                float angle=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                var start=r.inner-dir*2.54f+Vector3.up*1.51f;
                yield return View("Rear"+r.id+"Closed",start,angle,7);
                var path=WalkGrid.Find(entry,r.Approach,20000,.31f);
                var front=academy?AcademyDoor:CityDistrict.Buildings[r.id].Entrance;
                mother.Pose(front,Vector3.back,0);outsideLast=front;
                SendTracking();
                var signal=trackingTarget;
                foreach(var waypoint in path){
                    int budget=50;
                    while(WalkGrid.Flat(player.transform.position,waypoint)>.088f&&budget-->0){
                        var diff=waypoint-player.transform.position;diff.y=0;
                        StepMovement(Vector3.ClampMagnitude(diff,.076f),.02f,false);
                        RearStep(.02f,player.transform.position,false);
                    }
                }
                var at=player.transform.position;
                for(int j=0;j<16;j++)RearStep(.02f,at,false);
                yield return View("Rear"+r.id+"Open",start,angle,7);
                bool use=RearStep(.02f,at,true);
                bool ok=use&&zone==Zone.Street&&graceTime>=2.9f&&FlatDistance(player.transform.position,r.landing)<.1f&&FlatDistance(mother.Root.position,front)<.05f&&trackingTarget==signal;
                if(use){
                    yield return View("Rear"+r.id+"Outer",r.landing+r.outward*1.12f+Vector3.up*1.55f,Quaternion.LookRotation(-r.outward).eulerAngles.y,8);
                    for(int k=0;k<14;k++)StepMovement(r.departure*.06f,.02f,false);
                    ok&=FlatDistance(player.transform.position,r.landing)>.68f;
                }
                Debug.Log("REAR "+(ok?"PASS ":"FAIL ")+r.id+" at "+at+" target "+r.Approach+" land "+r.landing+" gap "+FlatDistance(r.landing,front));
                if(ok)passed++;else failed++;
            }
            Debug.Log("REAR COMPLETE "+passed+" pass "+failed+" fail");
            Application.Quit();yield break;
        }
        for(int i=0;i<CityDistrict.Buildings.Length;i++){
            var site=CityDistrict.Buildings[i];
            CityDistrict.Activate(i);Physics.SyncTransforms();
            if(site.Staff!=null){site.Staff.Pose(site.Staff.Root.position,Vector3.back,0);site.Staff.Animate();}
            var eye=site.Inside+Vector3.up*1.52f;
            yield return View(i+"A",eye,0,5);
            yield return View(i+"B",eye+new Vector3(0,-.06f,3.3f),-61,7);
            yield return View(i+"C",eye+new Vector3(0,0,5.24f),48,5);
            yield return View(i+"D",eye+new Vector3(0,0,7.9f),175,7);
            yield return View(i+"E",eye+new Vector3(0,-.04f,8.03f),-9,7);
        }
        eyes.targetTexture=null;rt.Release();Destroy(rt);Destroy(frame);
        Debug.Log("DISTRICT COMPLETE");Application.Quit();
    }
}
}
#endif
