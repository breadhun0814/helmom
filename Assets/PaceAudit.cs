#if HELMOM_QA
using UnityEngine;
using System.Collections;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator PaceAudit(System.Func<string,Vector3?,float,float,IEnumerator> shot){
        void Verify(bool ok,string msg)=>Debug.Log((ok?"PASS ":"FAIL ")+msg);
        const float dt=1f/60;
        runAudit=false;
        Verify(WantsPointerLock(true)&&!WantsPointerLock(false),"cursor focus loss and return");
        pause.SetOpen(true);Verify(!WantsPointerLock(true),"cursor released for settings");
        pause.SetOpen(false);Verify(WantsPointerLock(true),"cursor recapture on resume");
        titleOpen=true;Verify(!WantsPointerLock(true),"cursor released for title");titleOpen=false;
        var savedMode=mode;mode=Mode.Ending;Verify(!WantsPointerLock(true),"cursor released for ending");mode=savedMode;
        runAudit=true;
        bool WalkTo(Vector3 target,float stop=.145f){
            for(int i=0;i<580;i++){
                Vector3 diff=target-player.transform.position;diff.y=0;
                if(diff.magnitude<stop)return true;
                DrivePlayer(dt,false,diff.normalized,false);
                OrientFriend(dt);
            }
            return false;
        }
        ChangeStory(StoryStage.Walk);enabled=false;Physics.SyncTransforms();
        var spot=minjae.Root.position;
        Verify(!Physics.CheckCapsule(spot+Vector3.up*.27f,spot+Vector3.up*1.4f,.252f,1<<8,QueryTriggerInteraction.Ignore),"clear space around friend");
        Verify(WalkTo(spot,1.05f),"walk from spawn to friend "+player.transform.position);
        for(int i=0;i<30;i++)DrivePlayer(dt,false,(spot-player.transform.position).normalized,false);
        float gap=FlatDistance(spot,player.transform.position);
        Verify(gap>.92f&&gap<1.6f,"friend gap "+gap);
        for(int i=0;i<24;i++)DrivePlayer(dt,false,Vector3.zero,false);
        ReachStoryTarget();
        Verify(minjae.Root.GetComponent<CapsuleCollider>().height>1.54f&&minjae.Root.position==spot,"no sitting or jump");
        foreach(var side in new[]{Vector3.left,Vector3.back,Vector3.forward}){
            Go(Zone.Street,spot+side*1.17f+Vector3.up*.02f,0);
            ResumeMeeting();
            for(int i=0;i<65;i++)OrientFriend(dt);
            Verify(Vector3.Dot(minjae.Root.forward,side)>.985f,"faces approach "+side);
        }
        Go(Zone.Street,new Vector3(4,-1.32f,10.7f),0);
        ResumeMeeting();
        Verify(Near(player.transform.position,spot,1.6f),"legacy save");
        int beats=0;
        while(storyStage==StoryStage.WalkTalk&&beats++<20)AdvanceStory();
        Verify(storyStage==StoryStage.AcademyApproach,"conversation advanced "+beats);
        foreach(var goal in new[]{Point(3.96f,12),Point(3.96f,9.86f),Point(3.96f,4.42f),Point(3.95f,-2.9f),Point(2.9f,-5.5f),Point(-5.8f,-5.65f),AcademyDoor+Point(.25f,-.825f)}){
            bool ok=WalkTo(goal);
            Verify(ok,"waypoint "+goal+" player "+player.transform.position);
            if(!ok)break;
        }
        if(Near(player.transform.position,AcademyDoor,1.6f))ReachStoryTarget();
        Verify(storyStage==StoryStage.Briefing,"arrived at academy");
        foreach(int fps in new[]{30,60,120}){
            float t=1f/fps;
            CatchBreath(1);
            for(int i=0;i<8*fps;i++)WindStep(t,true,RunPace);
            Verify(!winded&&Mathf.Abs(wind-.6f)<.002f,"8s reserve "+fps+" "+wind);
            for(int i=0;i<12*fps;i++)WindStep(t,true,RunPace);
            Verify(winded&&wind==0,"exhaustion "+fps);
            int resumed=0,full=0;
            for(int i=1;i<=fps*5;i++){
                WindStep(t,false,WalkPace);
                if(!winded&&resumed==0)resumed=i;
                if(wind==1&&full==0)full=i;
            }
            Verify(resumed==Mathf.CeilToInt(1.5875f*fps),"walk resume "+fps+" at "+resumed*t);
            Verify(full==5*fps,"walk full "+fps+" at "+full*t);
            wind=0;winded=true;
            CatchBreath(.249f);Verify(winded,"below 25 percent");
            CatchBreath(.001f);Verify(!winded&&wind==.25f,"at 25 percent");
            for(int i=0;i<fps*5;i++)WindStep(t,false,0);
            Verify(wind==1,"rest to full "+fps);
        }
        StarterKit(false);ChangeStory(StoryStage.Pursuit);
        for(int k=0;k<=5;k++)
            Verify(CityChasePace(k)>WalkPace&&CityChasePace(k)<RunPace,"city pace at "+k+" keys "+CityChasePace(k));
        graceTime=90;trackingClock=12;
        hud.AdvanceTransition(1);
        void Loop(int frames, bool fast){
            for(int i=0;i<frames;i++){
                var direction=Quaternion.Euler(0,2*i,0)*Vector3.right;
                DrivePlayer(dt,fast,direction,false);
            }
        }
        Go(Zone.Street,new Vector3(-3.8f,.04f,-9.25f),0);
        Physics.SyncTransforms();
        Loop(60,false);
        Verify(Mathf.Abs(gaitSpeed-WalkPace)<.04f&&wind==1,"walk "+gaitSpeed);
        Go(Zone.Street,new Vector3(-3.8f,.04f,-7.4f),0);
        Loop(120,true);
        Verify(Mathf.Abs(gaitSpeed-RunPace)<.04f&&Mathf.Abs(wind-.9f)<.012f,"sprint "+gaitSpeed+" wind "+wind);
        Loop(1110,true);
        Verify(winded&&gaitSpeed<WalkPace+.05f,"forced walk "+gaitSpeed+" wind "+wind);
        var saved=new SavePoint();StoreWind(saved);
        var copy=JsonUtility.FromJson<SavePoint>(JsonUtility.ToJson(saved));
        RestoreWind(new SavePoint());Verify(wind==1&&!winded,"old save defaults");
        RestoreWind(copy);Verify(winded&&wind==saved.Wind&&rest==saved.Rest,"fatigue saved");
        for(int i=0;i<28;i++)DrivePlayer(dt,true,Vector3.zero,false);
        Verify(wind>0&&winded,"stationary with shift "+wind);
        WindStep(2,true,0);Verify(!winded&&wind>.39f,"blocked wall "+wind);
        Verify(UseSupply(0)&&wind==1&&speedBoost>0,"drink refills");
        speedBoost=0;
        enabled=true;
        Go(Zone.Street,new Vector3(-4.3f,.04f,-10.7f),-25);
        hud.AdvanceTransition(1);
        hud.Phone("엄마","도윤아, 어디야?");
        for(int i=0;i<35;i++)yield return null;
        hud.Phone("엄마","도윤아, 어디야?");
        for(int i=0;i<26;i++)yield return null;
        var phonePanel=GameObject.Find("도윤의 휴대폰");
        Verify(phonePanel!=null&&phonePanel.GetComponent<CanvasGroup>().alpha>.98f&&phonePanel.GetComponent<RectTransform>().anchoredPosition.y>168,"phone visible above stamina");
        if(phonePanel!=null)Debug.Log("PHONE POSITION "+phonePanel.GetComponent<RectTransform>().anchoredPosition+" alpha "+phonePanel.GetComponent<CanvasGroup>().alpha);
        WindStep(20,true,RunPace);rest=5;
        yield return shot("WindEmpty",null,0,0);
        rest=0;
        yield return shot("WindRest",null,0,0);
        foreach(var spotToTest in District.HidingPlaces){
            Hide(spotToTest);
            float initial=wind;
            gaitSpeed=RunPace;measuredVelocity=walkingVelocity=Vector3.forward*RunPace;
            rest=0;
            yield return shot("WindCover",null,0,0);
            Verify(cover!=null&&wind>initial&&gaitSpeed==0,"cover stops and recovers");
            ExitCover();break;
        }
        RestartAfterClassroomCapture();
        Verify(wind==1&&!winded,"street retry");
        BeginFollowup(5);schoolGrace=60;
        WindStep(9,true,RunPace);rest=6;
        yield return shot("WindSchool",null,0,0);
        Verify(Mathf.Abs(wind-(1-9f/WindLimit))<.01f&&GameObject.Find("도윤의 체력")!=null,"school HUD");
        var cooler=followWorld.Fixtures.Find(a=>a.Kind==SchoolFixtureKind.Cooler);
        var latch=followWorld.Fixtures.Find(a=>a.Kind==SchoolFixtureKind.Lock);
        Verify(cooler!=null&&latch!=null,"cooler and stall exist");
        if(cooler!=null){
            PlaceFollowPlayer(cooler.At,180);
            wind=0;winded=true;
            UseSchoolFixture(cooler,cooler.At);
            Verify(wind==.5f&&!winded&&speedBoost==6,"drink from cooler");
            UseSchoolFixture(cooler,cooler.At);
            Verify(wind==.5f,"cooler prevents repeat");
            followWorld.TickFixtures(6.07f);
            var savedFixtures=followWorld.FixtureStates();
            followWorld.ResetFixtures();
            Verify(cooler.Time==0,"cooler reset");
            followWorld.RestoreFixtureStates(savedFixtures);
            Verify(cooler.Time>=23.92f&&cooler.Time<=24.02f,"cooler saved "+cooler.Time);
            followWorld.TickFixtures(24.1f);
            UseSchoolFixture(cooler,cooler.At);
            Verify(wind==1,"cooler usable again");
        }
        if(latch!=null){
            PlaceFollowPlayer(latch.At,latch.Sign>0?180:0);
            UseSchoolFixture(latch,latch.At);followWorld.TickFixtures(1);
            wind=.1f;winded=true;rest=0;
            gaitSpeed=RunPace;measuredVelocity=walkingVelocity=Vector3.forward*RunPace;
            for(int i=0;i<32;i++)yield return null;
            yield return shot("WindStall",null,0,0);
            Verify(schoolHidden&&latch.Door.Locked&&wind>.1f&&gaitSpeed==0,"locked stall breathing "+wind);
            float view=eyes.transform.position.y-player.transform.position.y;
            Verify(Mathf.Abs(view-.87f)<.055f,"crouch height "+view);
            UseSchoolFixture(latch,latch.At);followWorld.TickFixtures(1);
            Verify(!schoolHidden&&!latch.Door.Locked,"left stall");
        }
        RetrySchool();Verify(wind==1&&!winded,"school retry");
        for(int i=0;i<36000;i++)AimBeam(true,true);
        Verify(lit&&beam.enabled&&beam.intensity>0,"unlimited beam 36000 ticks");
        AimBeam(false,true);Verify(!lit&&!beam.enabled,"beam disabled in cover");
        AimBeam(true,true);Verify(lit&&beam.enabled,"beam immediate reuse");
        AimBeam(true,false);Verify(!lit&&!beam.enabled,"beam switched off");
        PlaceFollowPlayer(FollowupWorld.P(-10,0,-11),90);
        Physics.SyncTransforms();
        for(int i=0;i<60;i++)DrivePlayer(1f/60,true,Vector3.right,false);
        Verify(Mathf.Abs(measuredVelocity.magnitude-6.5f)<.04f,"school sprint "+measuredVelocity.magnitude);
        Verify(Mathf.Abs(wind-.95f)<.002f,"school reserve after 1s "+wind);
        for(int i=0;i<19*60;i++)WindStep(1f/60,true,ActiveRunPace);
        Verify(winded&&wind==0,"school exhaustion at 20s");
        Debug.Log("PACE COMPLETE");
    }
}
}
#endif
