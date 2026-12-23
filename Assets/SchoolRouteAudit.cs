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
        bool sample=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-sample")>=0;
        bool study=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-study")>=0;
        int totalFrames=0;
        if(study){
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=Application.isBatchMode?24:50;
            if(Application.isBatchMode){
                eyes.targetTexture=new RenderTexture(960,540,24);
                eyes.enabled=true;
            }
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
            var src=RenderTexture.active;var priorFrame=eyes.targetTexture;eyes.targetTexture=target;
            eyes.Render();RenderTexture.active=target;
            var tex=new Texture2D(800,450,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,800,450),0,0);tex.Apply();
            var path=System.IO.Path.Combine(Application.dataPath,"..","Preview","Test-"+label+".png");
            System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
            Destroy(tex);eyes.targetTexture=priorFrame;RenderTexture.active=src;RenderTexture.ReleaseTemporary(target);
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
                if(study&&(!sample||t%6==0||t==22)){
                    float dist=Vector3.Distance(mother.Root.position,p);
                    Observe(mother.Root.position,t==22?title:null);
                    if(dist<1.89f&&dist>1.74f&&t%2==0)Observe(mother.Root.position,title+" near");
                    yield return null;
                }else if(t%120==0)yield return null;
            }
            Check(t<=limit,title+" ticks "+t+" end "+mother.Root.position+" target "+p);
        }
        int edges=0;
        for(int node=0;node<w.Nodes.Count;node++)foreach(int linked in w.Edges[node]){
            var a=w.Nodes[node];var b=w.Nodes[linked];
            if(Mathf.Abs(a.y-b.y)>.32f){Debug.Log("INVALID LINK "+a+" "+b);edges++;}
        }
        Check(edges==0,"no cross-floor shortcut");
        var visitedNodes=new System.Collections.Generic.HashSet<int>();
        var todo=new System.Collections.Generic.Stack<int>();todo.Push(0);
        while(todo.Count>0){
            int i=todo.Pop();
            if(!visitedNodes.Add(i))continue;
            foreach(int j in w.Edges[i])todo.Push(j);
        }
        Check(visitedNodes.Count==w.Nodes.Count,"connected "+visitedNodes.Count+" of "+w.Nodes.Count);
        for(int i=0;i<w.Nodes.Count;i++)if(!visitedNodes.Contains(i))Debug.Log("ISOLATED "+i+" "+w.Nodes[i]);
        Check(w.StaffDoor!=null&&w.StaffDoor.Locked&&!w.SetDoor(w.StaffDoor,true),"staff room initially locked");
        var eyePoint=FollowupWorld.P(8,1,0);
        mother.Pose(eyePoint,Vector3.left,0);
        Check(InHunterView(mother,1.2f,eyePoint+Vector3.left*6),"visible in front");
        Check(!InHunterView(mother,1.2f,eyePoint+Vector3.right*6),"hidden behind");
        Check(!InHunterView(mother,1.2f,eyePoint+Vector3.forward*5),"outside side limit");
        mother.Pose(FollowupWorld.P(-16,0,1),Vector3.forward,0);
        Check(!InHunterView(mother,1.2f,FollowupWorld.P(-16,0,6)),"closed door occlusion");
        Check(!observer.Root.GetComponent<CapsuleCollider>().enabled&&observer.Root.Find("헬맘/비행체").gameObject.activeSelf,"observer non-contact aircraft");
        Check(Mathf.Abs(observer.Root.localScale.x-1.7f)<.01f&&observer.Root.Find("헬맘/비행체").position.y>6,"observer scale and altitude");
        var quiet=FollowupWorld.P(20,2,0);
        TickObserver(14.9f,quiet);
        Check(transmissions==0,"no early ping");
        TickObserver(.1f,quiet);
        Check(transmissions==1&&lead.seen==quiet,"silent ping at 15 seconds");
        schoolHidden=true;TickObserver(15,w.Yard);schoolHidden=false;
        Check(transmissions==1&&lead.seen==quiet,"hidden skips ping");
        TickObserver(15,w.Yard);
        Check(transmissions==2&&lead.seen==w.Yard,"ping resumes");
        var rearPing=FollowupWorld.P(8,1,0);
        StartCase(rearPing,eyePoint+Vector3.back*3);
        var reported=rearPing+Vector3.right*8;
        mother.Pose(rearPing,Vector3.left,0);
        quietBuff=9;reportTimer=.02f;
        RunCampusPursuit(.02f,reported);
        var leftBehind=rearPing+Vector3.left*3;
        for(int tick=0;tick<28;tick++)RunCampusPursuit(.02f,leftBehind);
        Check(mother.Root.position.x>rearPing.x+1&&lead.seen==reported,"out of view silent report pursued, no continuous tracking");
        quietBuff=0;
        var benchAt=FollowupWorld.P(-16,1,-9);
        StartCase(benchAt+Vector3.back*2,benchAt+Vector3.forward*2);
        float above=0;
        for(int tick=0;tick<95;tick++){
            SchoolMother(.02f,player.transform.position);
            if(Mathf.Abs(mother.Root.position.z-benchAt.z)<.38f)above=Mathf.Max(above,lead.lift);
        }
        Check(above>1.39f&&mother.Root.position.z>benchAt.z+.5f,"fly above bench "+above);
        StartCase(w.Yard,w.Yard+Vector3.right*12);
        for(int i=0;i<44;i++)SchoolMother(.02f,player.transform.position);
        Check(!mother.Root.Find("헬맘/비행체").gameObject.activeSelf&&lead.open>.96f&&lead.lift>2&&mother.Root.position.x>w.Yard.x+3,"field flight "+lead.lift);
        Check(mother.Root.GetComponent<CapsuleCollider>().center.y>2,"airborne collider");
        StartCase(FollowupWorld.P(-20,0,0),FollowupWorld.P(-8,0,0));
        for(int i=0;i<44;i++)SchoolMother(.02f,player.transform.position);
        Check(!mother.Root.Find("헬맘/비행체").gameObject.activeSelf&&mother.Root.Find("헬맘/어깨 변이").gameObject.activeSelf,"indoor rig restored");
        Check(lead.open<.01f&&lead.lift>.94f&&lead.lift<1.6f,"indoor hover "+lead.lift);
        int gaps=0,probes=0;
        void Fence(float x,float z,Vector3 toward){
            foreach(float h in new[]{.52f,1.58f,2.95f}){
                probes++;
                if(!Physics.Raycast(FollowupWorld.P(x,0,z)+Vector3.up*h,toward,1.8f,1<<8,QueryTriggerInteraction.Ignore))gaps++;
            }
        }
        for(int z=-67;z<=-15;z++){Fence(-48.7f,z,Vector3.left);if(z<=-46)Fence(48.7f,z,Vector3.right);}
        for(int x=-49;x<=49;x++)Fence(x,-66.8f,Vector3.back);
        for(int z=-18;z<=-15;z++)Fence(52.9f,z,Vector3.right);
        for(int x=54;x<=60;x++)Fence(x,-20,Vector3.forward);
        Fence(59.4f,-20,Vector3.right);
        Check(gaps==0,"perimeter gaps "+gaps+" of "+probes);
        int missed=0;
        for(int x=-49;x<=49;x++)for(int z=-67;z<=-20;z++){
            if(!Physics.Raycast(FollowupWorld.P(x,0,z)+Vector3.up*.46f,Vector3.down,.58f,1<<9))missed++;
        }
        Check(missed==0,"yard missing floor samples "+missed);
        foreach(var entry in w.Cabinets){
            var spot=w.HidePoints[entry.Key]+Vector3.forward*.31f;
            Check(w.ShelterNear(spot)==entry.Key&&w.NearestFixture(spot)==null&&WalkGrid.Floor(spot,out _,.28f),"usable shelter "+entry.Value+" "+entry.Key);
        }
        foreach(var run in new[]{(0,-65,Vector3.back),(-48,-31,Vector3.left),(48,-53,Vector3.right),(52,-17,Vector3.right),(58,-20,Vector3.forward)}){
            var here=FollowupWorld.P(run.Item1,0,run.Item2);
            PlaceFollowPlayer(here,0);
            for(int j=0;j<95;j++)StepMovement(run.Item3*.065f,.02f,j==9);
            Check(player.transform.position.y>-.3f&&Vector3.Distance(here,player.transform.position)<3.5f,"yard edge stops player "+here);
        }
        var testedCabinets=new HashSet<string>();
        foreach(var entry in w.Cabinets){
            if(!testedCabinets.Add(entry.Value))continue;
            Vector3 spot=w.HidePoints[entry.Key]+Vector3.forward*.31f;
            StartCase(spot+Vector3.forward*1.3f,spot);
            schoolGrace=0;int before=transmissions,attempt=schoolAttempt;
            SetCampusCover(w.ShelterNear(spot));reportTimer=.25f;
            for(int t=0;t<810;t++){RunCampusPursuit(.02f,spot);w.TickFixtures(.02f);if(t%120==0)yield return null;}
            Check(schoolHidden&&transmissions==before&&attempt==schoolAttempt&&Vector3.Distance(spot,mother.Root.position)>4,"16s hidden and pursuit moved away "+mother.Root.position);
            SetCampusCover(-1);Check(!schoolHidden,"leave shelter");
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
            foreach(var index in schoolSites)good&=!w.StaffSite(index)&&System.Array.IndexOf(old,index)<0;
            for(int q=0;q<12;q++){
                good&=campusPickups[q].activeSelf&&Mathf.Abs(campusLoot[q])<=9&&WalkGrid.Floor(campusPickups[q].transform.position,out _,.39f);
                for(int j=q/3*3;j<q;j++)good&=Mathf.Abs(campusLoot[q]-campusLoot[j])>=3;
            }
            if(!good){Check(false,"repeat school layout or blocked loot "+t);break;}
            if(t==249)Check(true,"school layouts 250");
            if(t%5==0)yield return null;
        }
        BeginFollowup(5);schoolGrace=999;
        for(int k=0;k<5;k++){
            Vector3 at=schoolKeys[k].transform.position-Vector3.up*.7f;
            PlaceFollowPlayer(at,0);CollectSchoolKeys(at);
            Check(w.StaffDoor.Locked==(k<4)&&!w.StaffDoor.On,"door key threshold "+(k+1));
            Check(visibleShadows==k+1&&SchoolCount==k+1&&shadows[k].actor.Root.gameObject.activeInHierarchy,"school key "+(k+1)+" hunters "+(visibleShadows+1));
        }
        var goalTop=FollowupWorld.P(0,3,0);
        TickObserver(15,goalTop);
        Check(lead.seen==goalTop&&shadows.TrueForAll(b=>b.seen==goalTop),"all six receive silent report");
        StartCase(FollowupWorld.P(-16,0,0),goalTop);
        for(int i=0;i<5;i++){
            shadows[i].Start(goalTop);
            shadows[i].actor.Pose(FollowupWorld.P(-8+i*8,0,0),Vector3.forward,0);
        }
        int arrived=0;
        for(int tick=0;tick<5200&&arrived<6;tick++){
            RunCampusPursuit(.02f,goalTop);w.TickFixtures(.02f);
            arrived=mother.Root.position.y>10?1:0;
            foreach(var brain in shadows)if(brain.actor.Root.position.y>10)arrived++;
            if(tick%100==0)yield return null;
        }
        Check(arrived==6,"group climb to 4F "+arrived);
        foreach(int side in new[]{-1,1,0}){
            float gx=20*side;
            float gz=side==0?-48:-27;
            Vector3 field=FollowupWorld.P(gx,0,gz);
            StartCase(FollowupWorld.P(gx,0,gz+9),field);lastReportTime=0;
            for(int i=0;i<5;i++){
                var actorStart=FollowupWorld.P((i-2)*12,0,0);
                shadows[i].Start(actorStart);shadows[i].actor.Pose(actorStart,Vector3.forward,0);
            }
            int reached=0;
            for(int tick=0;tick<3000&&reached!=6;tick++){
                RunCampusPursuit(.02f,field);w.TickFixtures(.02f);
                reached=Vector3.Distance(mother.Root.position,field)<3?1:0;
                foreach(var hunter in shadows)if(Vector3.Distance(hunter.actor.Root.position,field)<3)reached++;
                if(tick%120==0)yield return null;
            }
            Check(reached==6,"yard group "+side+" arrived "+reached);
            for(int t=0;t<24;t++)RunCampusPursuit(.02f,field);
            Check(!mother.Root.Find("헬맘/비행체").gameObject.activeSelf&&shadows.TrueForAll(b=>b.actor.Root.Find("헬맘/어깨 변이").gameObject.activeSelf)&&observer.Root.Find("헬맘/비행체").gameObject.activeSelf,"six hunters and one observer via "+side);
            if(reached<6)foreach(var h in shadows)Debug.Log("YARD "+h.actor.Root.position+" goal "+h.goal+" detour "+h.detour);
        }
        int catchAttempt=schoolAttempt;
        schoolGrace=0;
        for(int k=0;k<180&&schoolAttempt==catchAttempt;k++)RunCampusPursuit(.02f,player.transform.position);
        Check(schoolAttempt>catchAttempt&&SchoolCount==0&&visibleShadows==0,"catch without grace resets group and keys");
        for(int i=0;i<campusPickups.Count;i++)PickupCampus(campusPickups[i].transform.position);
        Check(campusTaken==4095,"collect all school supplies");
        var lootSave=new SavePoint();SaveFollowup(lootSave);RestoreCampusLoot(lootSave);
        Check(!campusPickups.Exists(a=>a.activeSelf),"school loot persists");
        BeginFollowup(5);schoolGrace=999;
        Check(visibleShadows==0&&campusTaken==0,"shadows and pickups reset");
        foreach(int x in new[]{-20,0,20}){
            float z=x==0?-45:-24;
            var from=FollowupWorld.P(x,0,0);var to=FollowupWorld.P(x,0,z);
            PlaceFollowPlayer(from,180);
            for(int j=0;j<910&&player.transform.position.z>to.z+.08f;j++)StepMovement(Vector3.back*.065f,.02f,false);
            Check(Vector3.Distance(player.transform.position,to)<.4f,"walk to yard "+x+" at "+player.transform.position);
            StartCase(from,to);yield return Chase("yard exit "+x,1800);
        }
        foreach(int s in new[]{-1,1}){
            var snag=FollowupWorld.P(s*45.28f,0,-1.15f)+Vector3.up*.20f;
            var safe=FollowupWorld.P(s*32,0,0);
            StartCase(snag,safe);yield return Chase("side rail recovery "+s,950);
        }
        for(int floor=0;floor<4;floor++){
            int wrong=0;
            for(int x=-44;x<=44;x++)for(int z=-13;z<=13;z++){
                var walk=FollowupWorld.P(x,floor,z)+Vector3.up*.08f;
                if(Mathf.Abs(w.Nodes[w.Nearest(walk)].y-floor*3.6f)>.18f)wrong++;
            }
            Check(wrong==0,"level-safe nodes "+(floor+1)+"F mismatches "+wrong);
        }
        var firstFloor=FollowupWorld.P(-10,0,0);var fourthFloor=FollowupWorld.P(-10,3,0);
        StartCase(firstFloor,fourthFloor);schoolSeen=firstFloor;
        int chaseTicks=0;
        while(chaseTicks++<6100&&Vector3.Distance(mother.Root.position,fourthFloor)>1.1f){
            RunCampusPursuit(.02f,fourthFloor);w.TickFixtures(.02f);
            if(chaseTicks%120==0)yield return null;
        }
        Check(chaseTicks<6100,"live search 1F to 4F "+mother.Root.position+" ticks "+chaseTicks);
        schoolMask=0;
        foreach(var door in w.Fixtures){
            if(!door.Sliding||door==w.StaffDoor)continue;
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
            Check(latch.Door.Busy.activeSelf&&!latch.Door.Free.activeSelf&&Quaternion.Angle(latch.Door.Tab.localRotation,Quaternion.identity)>85,"occupied "+n);
            for(int t=0;t<1500;t++){
                SchoolMother(.02f,latch.At);w.TickFixtures(.02f);
                safe&=schoolAttempt==attempt&&schoolHidden&&latch.Door.Locked;
                if(study&&(!sample||t%6==0||t==75)){
                    Observe(latch.Door.Closed,t==75?"Locked"+n:null);
                    yield return null;
                }else if(t%150==0)yield return null;
            }
            UseSchoolFixture(latch,latch.At);w.TickFixtures(1);
            Check(!latch.Door.Busy.activeSelf&&latch.Door.Free.activeSelf&&Quaternion.Angle(latch.Door.Tab.localRotation,Quaternion.identity)<1,"vacant "+n);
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
            // The previous chase leaves a live hunter exactly on the player's last waypoint.
            // Reset her to the starting floor before testing the reverse actor independently.
            mother.Pose(FollowupWorld.P(12,0,0),Vector3.back,0);Physics.SyncTransforms();
            PlaceFollowPlayer(start,0);
            bool moved=true;
            foreach(var point in w.Path(start,goal)){
                int time=0;
                while(Vector3.Distance(player.transform.position,point)>.23f&&time++<260){
                    var d=point-player.transform.position;d.y=0;
                    StepMovement(d.normalized*Mathf.Min(.055f,d.magnitude),.02f,false);
                    if(study&&(!sample||time%6==0)){
                        Observe(point,totalFrames%120==0?"Steps"+wing+"-"+totalFrames:null,2.75f);yield return null;
                    }else if(time%100==0)yield return null;
                }
                if(time>=260){moved=false;break;}
            }
            Check(moved,"player stair "+wing+" down="+reverse+" end "+player.transform.position);
        }
        for(int i=0;i<w.KeyCandidates.Count;i++){
            if(w.StaffSite(i))continue;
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
        BeginFollowup(5);schoolGrace=999;
        var hall=FollowupWorld.P(-16,0,2.8f);PlaceFollowPlayer(hall,0);
        Check(w.NearestFixture(hall)==w.StaffDoor,"office interaction from corridor");
        UseSchoolFixture(w.StaffDoor,hall);
        Check(!w.StaffDoor.On&&w.StaffDoor.Locked,"no entry without keys");
        schoolMask=31;SyncShadows();
        Check(!EnterStaffRoom(hall),"hall does not start story");
        UseSchoolFixture(w.StaffDoor,hall);
        for(int t=0;t<90;t++)w.TickFixtures(.02f);
        Physics.SyncTransforms();
        shootPace=paceSprint=true;paceInput=Vector3.forward;wind=1;winded=false;
        float fastest=0;
        for(int t=0;t<60&&followup==5;t++){
            FollowupFrame(.02f);
            fastest=Mathf.Max(fastest,gaitSpeed);
        }
        Check(fastest>5,"entered office at sprint "+fastest);
        Check(followup==6&&storyPhone&&!observer.Root.gameObject.activeSelf&&visibleShadows==0,"walk into office starts call and stops pursuit");
        var callPoint=player.transform.position;
        var cycle=playerBody.Cycle;
        bool stopped=gaitSpeed==0&&measuredVelocity==Vector3.zero;
        for(int t=0;t<100&&followup==6;t++){
            FollowupFrame(.02f);
            stopped&=player.transform.position==callPoint&&walkingVelocity==Vector3.zero&&gaitSpeed==0&&playerBody.Cycle==cycle&&!playerSteps.isPlaying;
        }
        Check(stopped&&followup==6,"no glide, gait or footfalls for 2s with sprint held in staff call");
        shootPace=paceSprint=false;paceInput=Vector3.zero;
        for(int scene=6;scene<=8;scene++){
            if(followup!=scene){Check(false,"unexpected stage "+followup);break;}
            for(int line=0;line<FollowLines[scene].Length;line++)AdvanceFollowupDialogue();
            Check(scene==8?mode==Mode.Ending:followup==scene+1,"story progression after "+scene);
        }
        Debug.Log("Rendered steps "+totalFrames);
        Debug.Log("ROUTE COMPLETE "+passed+" passed "+failed+" failed");
        Application.Quit();
    }
}
}
#endif
