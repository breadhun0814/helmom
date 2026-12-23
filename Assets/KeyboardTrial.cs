#if HELMOM_QA
using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
public sealed partial class Chapter2 {
    bool keyboardTrial;
    readonly List<Vector2> stops=new List<Vector2>();
    Vector2 Here=>new Vector2(player.transform.position.x-FollowupWorld.SchoolX,player.transform.position.z)/FollowupWorld.SchoolScale;
    int trialStep;
    KeyCode pending;
    bool trialHeld;
    float waitDoor,stuckTime;
    Vector2 delta;
    Vector3 lastPos;
    bool soak,missedGroup,circuit;
    float contactBypass;
    int passThroughs;
    int startSeed;
    int soakRound,doorRetries,waited,failures,limit;

    void SoakStart(int rounds){
        limit=rounds;soak=true;
        var args=System.Environment.GetCommandLineArgs();
        circuit=System.Array.IndexOf(args,"-circuit")>=0;
        int at=System.Array.IndexOf(args,"-first-seed");
        if(at>=0&&at+1<args.Length)int.TryParse(args[at+1],out startSeed);Application.runInBackground=true;AudioListener.volume=0;
        TrialStart();
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=60;Time.timeScale=1;
    }
    void RoundEnd(string reason){
        ContactAfterCatch(false);
        if(reason=="OK"&&missedGroup)reason="GROUP-MISS";
        Debug.Log("CONTACT PASSES "+passThroughs+" seed "+(startSeed+soakRound));
        if(reason!="OK")failures++;
        Debug.Log("SOAK "+soakRound+" "+reason+" pos "+Here+" step "+trialStep+" keys "+SchoolCount+" mask "+campusTaken+" hunters "+(1+visibleShadows));
        if(++soakRound>=limit||System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath,"..","EndCheck.txt"))){
            Debug.Log("SOAK COMPLETE "+limit+" failures "+failures);keyboardTrial=false;enabled=false;Application.Quit();return;
        }
        TrialStart();Time.timeScale=1;
    }
    int legFrames;
    void ContactAfterCatch(bool ignore){
        void Change(District.Actor actor){
            var capsule=actor.Root.GetComponent<CapsuleCollider>();
            if(capsule&&capsule.enabled)Physics.IgnoreCollision(player,capsule,ignore);
        }
        Change(mother);
        for(int j=0;j<visibleShadows;j++)Change(shadows[j].actor);
        Debug.Log("POSTCAPTURE return contact ignored "+ignore);
    }
    void SoakFrame(){
        if(trialHeld&&++legFrames>1500){RoundEnd("TIMEOUT");return;}
        if(!trialHeld)legFrames=0;
        if(waited==2&&Here.y> -15){if(!circuit)ContactAfterCatch(false);waited=4;}
        if(!trialHeld&&waitDoor<=0){
            if(stuckTime>.7f||doorRetries>3){RoundEnd("BLOCK");return;}
            var f=followWorld.NearestFixture(player.transform.position);
            var z=Here.y;
            if(f!=null&&f.Sliding&&!f.On&&((z>2.4f&&z<3&&NextMove()=="W")||(z>4.9f&&z<5.3f&&NextMove()=="S"))){
                doorRetries++;pending=KeyCode.E;
            }else if(circuit&&waited==0&&z< -49&&Here.x>19){waited=1;waitDoor=9;
            }else if(!circuit&&waited==0&&z< -26){
                waited++;waitDoor=47;
            }else if(waited==1&&z< -26){
                waited++;ReportGroup("yard");if(!circuit)ContactAfterCatch(true);
            }else if(NextMove()=="DONE"){
                if(waited==4||waited==2){waited=3;waitDoor=86;return;}
                ReportGroup("floor4");
                RoundEnd(SchoolCount==5&&campusTaken==4095&&visibleShadows==5&&player.transform.position.y>10?"OK":"MISSED");return;
            }else{
                doorRetries=0;pending=(KeyCode)System.Enum.Parse(typeof(KeyCode),NextMove());
            }
        }
        TrialFrame();
    }
    void ReportGroup(string label){
        bool At(Vector3 a)=>label=="yard"?a.z< -21&&Mathf.Abs(a.x-FollowupWorld.SchoolX)>8&&a.y<.4f:a.y>10;
        int arrived=At(mother.Root.position)?1:0;
        string report="";
        for(int i=-1;i<visibleShadows;i++){
            var pos=(i<0?mother:shadows[i].actor).Root.position;
            report+=" #"+(i+2)+" "+pos.ToString("F2")+" distance "+Vector3.Distance(player.transform.position,pos).ToString("F2");
        }
        Debug.Log("ARRIVAL "+label+report);
        foreach(var h in shadows)if(At(h.actor.Root.position))arrived++;
        Debug.Log("GROUP "+soakRound+" "+label+" "+arrived);
        if(arrived<6){missedGroup=true;
            foreach(var h in shadows)if(!At(h.actor.Root.position))
                Debug.Log("MISSED "+h.actor.Root.position+" target "+h.goal+" index "+h.index+" of "+h.path.Count+" seen "+h.seen+" wait "+h.yielding);
        }
    }
    void TrialStart(){
        if(!soak)circuit=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-circuit")>=0;
        missedGroup=false;contactBypass=passThroughs=0;trialStep=doorRetries=waited=legFrames=0;stuckTime=waitDoor=0;trialHeld=false;stops.Clear();
        keyboardTrial=runAudit=true;
        LockMouse(false);
        ChangeStory(StoryStage.Confront);
        Random.InitState(527+(soakRound+startSeed)*137);BeginFollowup(5);
        Time.timeScale=1.75f;schoolGrace=9999;followDelay=0;
        Debug.Log("TRIAL "+GraphicsSettingsName()+" starting "+Here);
        Vector2 cursor=Here;
        void Stop(float x,float z){
            if(Vector2.Distance(cursor,new Vector2(x,z))<.12f)return;
            stops.Add(cursor=new Vector2(x,z));
        }
        void X(float x)=>Stop(x,cursor.y);
        void Z(float z)=>Stop(cursor.x,z);
        X(-33.16f);Z(5.1f);Z(1.35f);
        for(int f=3;f>=0;f--){
            int sign=f%2==1?1:-1;
            var keys=new List<Vector2>();
            foreach(var k in schoolKeys){
                var p=k.transform.position-Vector3.up*.7f;
                if(Mathf.Abs(p.y-3.6f*f)>.15f)continue;
                var pos=new Vector2(p.x-FollowupWorld.SchoolX,p.z)/FollowupWorld.SchoolScale;
                keys.Add(pos);Debug.Log("KEY floor "+(1+f)+" "+pos);
            }
            keys.Sort((a,b)=>sign*a.x.CompareTo(sign*b.x));
            if(f==3)X(-37);
            foreach(var pt in keys){
                bool twin=pt.y>8.5f;
                float door=pt.x-(twin?(f==3?2.84f:6.84f)*sign:0);
                X(door);Z(2.65f);Z(pt.y);X(pt.x);
                if(circuit&&twin){X(pt.x+pt.x-door);Z(5.1f);}else X(door);
                Z(1.35f);
            }
            X(44*sign);
            if(f>0){
                float start=f%2==1?12:-12;
                Z(start);X(sign*(f%2==1?47:51));Z(-start);X(sign*44);Z(1.35f);
            }
        }
        X(-20);Z(-27);
        if(circuit){Z(-51);X(20);}
        Z(0);X(44);Z(-12);
        X(47);Z(12);X(51);Z(-12);X(47);Z(12);X(44);Z(0);X(-10);
        FollowupFrame(.016f);
        ReportStop();
    }
    string GraphicsSettingsName()=>UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline==null?"Built-in":"SRP";
    string NextMove(){
        if(trialStep>=stops.Count)return "DONE";
        var d=stops[trialStep]-Here;
        return Mathf.Abs(d.x)>Mathf.Abs(d.y)?(d.x>0?"D":"A"):(d.y>0?"W":"S");
    }
    void ReportStop(){
        if(!soak&&trialStep>0){
            var dir=System.IO.Path.Combine(Application.dataPath,"..","Kbd");
            System.IO.Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,"view-"+trialStep.ToString("D2")+"-"+waited+".png"));
        }
        string moms=mother.Root.position.ToString("F1");
        for(int i=0;i<visibleShadows;i++)moms+=" "+shadows[i].actor.Root.position.ToString("F1");
        var fixture=followWorld.NearestFixture(player.transform.position);
        Debug.Log("STOP "+trialStep+"/"+stops.Count+" pos "+Here+" y "+player.transform.position.y+" keys "+SchoolCount+" supplies "+campusTaken+" moms "+(1+visibleShadows)+" next "+NextMove()+" "+(trialStep<stops.Count?stops[trialStep].ToString():"")+" "+fixture?.Label+" "+fixture?.On+" group "+moms);
    }
    void OnGUI(){
        if(!keyboardTrial||soak)return;
        if(Event.current.type==EventType.KeyDown&&Event.current.keyCode!=KeyCode.None)pending=Event.current.keyCode;
        GUI.Box(new Rect(10,128,190,52),"QA "+trialStep+"/"+stops.Count+"  "+Here+"\n"+NextMove()+"  "+(trialHeld?"RUN":"STOP")+"   "+campusTaken);
    }
    void TrialFrame(){
        var key=pending;pending=KeyCode.None;
        if(key==KeyCode.F10){Debug.Log("TRIAL END");Application.Quit();return;}
        if(!trialHeld&&waitDoor<=0&&key!=KeyCode.None){
            Debug.Log((soak?"SIM ":"KEYDOWN ")+key+" "+Time.frameCount);
            if(key==KeyCode.E){
                var fixture=followWorld.NearestFixture(player.transform.position);
                if(fixture!=null){if(!Input.GetKeyDown(KeyCode.E))UseSchoolFixture(fixture,player.transform.position);waitDoor=.58f;}
            }
            if(key.ToString()==NextMove()){
                delta=key==KeyCode.D?Vector2.right:key==KeyCode.A?Vector2.left:key==KeyCode.W?Vector2.up:Vector2.down;
                aimYaw=yaw=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
                trialHeld=true;lastPos=player.transform.position;stuckTime=0;
            }
            if(key==KeyCode.T){
                if(Here.y< -26){waited=1;waitDoor=circuit?9:47;}
                else if(NextMove()=="DONE"){waited=3;waitDoor=86;}
                else waitDoor=1;
            }
        }
        if(!trialHeld&&waitDoor<=0)return;
        var dt=soak?.03f:Mathf.Min(.032f,Time.deltaTime);
        if(trialHeld){
            var remaining=Vector2.Dot(stops[trialStep]-Here,delta)*FollowupWorld.SchoolScale;
            if(remaining<=.035f){trialHeld=false;trialStep++;walkingVelocity=Vector3.zero;ReportStop();return;}
            dt=Mathf.Min(dt,remaining/EnduranceSpeed);
        }
        if(!soak&&waited==2&&Here.y> -15){if(!circuit)ContactAfterCatch(false);waited=4;}
        if(!trialHeld&&waited>0&&((waited==1&&Here.y< -26)||waited==3)){
            // Observe pursuit at the waypoint without pressing the controller into six bodies.
            followWorld.TickFixtures(dt);RunCampusPursuit(dt,player.transform.position);
        }else FollowupFrame(dt);
        if(trialHeld){
            if((player.transform.position-lastPos).sqrMagnitude<.000001f)stuckTime+=dt;else stuckTime=0;
            lastPos=player.transform.position;
            if(contactBypass>0){
                contactBypass-=dt;
                if(contactBypass<=0)ContactAfterCatch(false);
            }
            if(stuckTime>.35f&&soak&&!circuit&&contactBypass<=0&&passThroughs<8){
                // A real player would already have lost. Separate only the actor
                // collision for this post-capture probe, never a door or wall.
                bool touching=Vector3.Distance(mother.Root.position,player.transform.position)<1.1f;
                for(int i=0;i<visibleShadows;i++)touching|=Vector3.Distance(shadows[i].actor.Root.position,player.transform.position)<1.1f;
                if(touching){passThroughs++;contactBypass=.44f;ContactAfterCatch(true);stuckTime=0;}
            }
            if(stuckTime>.7f){Debug.LogWarning("BLOCKED");trialHeld=false;walkingVelocity=Vector3.zero;ReportStop();}
        }
        if(waitDoor>0){waitDoor-=dt;if(waitDoor<=0){
            if(!soak&&waited==1){
                ReportGroup("yard");waited=2;if(!circuit)ContactAfterCatch(true);
            }else if(!soak&&waited==3){ReportGroup("floor4");waited=5;}
            ReportStop();
        }}
    }
    const float EnduranceSpeed=6;
}
}
#endif