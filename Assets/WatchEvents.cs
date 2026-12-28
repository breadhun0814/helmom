using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
public sealed partial class Chapter2 {
    GameObject watchLayer;
    Image blackout,flashFill;
    RawImage fearEdge,snapshot;
    Text watchLine;
    RenderTexture evidence;
    Texture2D photograph;
    Image photoFrame;
    Camera stalker;
    District.Actor standIn;
    AudioClip gasp,alarm;
    Light emergency;
    int watchAttempt=-1,watchZone,watchKeys=-1,previousEvent=-1;
    float eventDelay,callLeft,ringDelay,photoLeft,cutLeft,breathWait,usedFlash,anxiety,alarmWait;
    int smoke,resumeStock,resumeKeys;
    bool hideFright;
    float lastStat;
    static AudioClip WatchSound(bool siren){
        const int hz=22050;
        var samples=new float[siren?hz*2:hz];
        var rng=new System.Random(497);
        float low=0,body=0,phase=0;
        for(int i=0;i<samples.Length;i++){
            float t=i/(float)hz;
            float n=(float)(rng.NextDouble()*2-1);
            low+=.37f*(n-low);body+=.08f*(n-body);
            phase+=6.283185f*(480+95*Mathf.Sin(t*6.283185f))/hz;
            float envelope=Mathf.Sin(Mathf.PI*i/samples.Length);
            samples[i]=siren?.16f*envelope*(Mathf.Sin(phase)+.26f*Mathf.Sin(phase*2)):
                (low-body)*(.82f*Mathf.Exp(-65*(t-.18f)*(t-.18f))+.57f*Mathf.Exp(-23*(t-.69f)*(t-.69f)))*envelope;
        }
        var clip=AudioClip.Create(siren?"비상 경보":"숨 고르기",samples.Length,1,hz,false);
        clip.SetData(samples,0);return clip;
    }
    void SetupWatch(){
        watchLayer=new GameObject("감시 · 위기",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        var canvas=watchLayer.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=-5;
        var scaler=watchLayer.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        T Panel<T>(string name) where T:Graphic{
            var o=new GameObject(name,typeof(RectTransform));o.transform.SetParent(watchLayer.transform,false);
            var g=o.AddComponent<T>();g.raycastTarget=false;
            var r=g.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.sizeDelta=Vector2.zero;
            return g;
        }
        blackout=Panel<Image>("정전");
        fearEdge=Panel<RawImage>("주변 시야");
        var tex=new Texture2D(96,64,TextureFormat.RGBA32,false);tex.wrapMode=TextureWrapMode.Clamp;
        for(int y=0;y<64;y++)for(int x=0;x<96;x++){
            float r=new Vector2(x/47.5f-1,y/31.5f-1).sqrMagnitude;
            tex.SetPixel(x,y,new Color(1,1,1,Mathf.SmoothStep(0,1,(r-.31f)/1.29f)));
        }
        tex.Apply(false,true);fearEdge.texture=tex;
        photoFrame=Panel<Image>("사진 테두리");
        photoFrame.color=new Color(.82f,.81f,.72f);photoFrame.enabled=false;
        var fr=photoFrame.rectTransform;fr.anchorMin=fr.anchorMax=new Vector2(0,.5f);fr.sizeDelta=new Vector2(306,176);fr.anchoredPosition=new Vector2(181,21);
        snapshot=Panel<RawImage>("발신자 사진");snapshot.enabled=false;
        var pic=snapshot.rectTransform;pic.anchorMin=pic.anchorMax=new Vector2(0,.5f);pic.sizeDelta=new Vector2(296,166);pic.anchoredPosition=new Vector2(181,21);
        watchLine=Panel<Text>("수신 안내");var rt=watchLine.rectTransform;
        rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);rt.anchoredPosition=new Vector2(0,176);rt.sizeDelta=new Vector2(680,54);
        watchLine.font=District.KoreanFont;watchLine.fontSize=19;watchLine.alignment=TextAnchor.MiddleCenter;
        watchLine.gameObject.AddComponent<Outline>().effectColor=new Color(0,0,0,.95f);
        flashFill=Panel<Image>("사용 확인");rt=flashFill.rectTransform;
        rt.anchorMin=rt.anchorMax=new Vector2(.5f,0);rt.anchoredPosition=new Vector2(0,105);
        gasp=WatchSound(false);alarm=WatchSound(true);
        emergency=new GameObject("비상등").AddComponent<Light>();emergency.type=LightType.Point;
        emergency.color=new Color(1,.105f,.034f);emergency.shadows=LightShadows.None;emergency.range=7;emergency.enabled=false;
    }
    Vector3 CutOff(int i,Vector3 from,Vector3 goal){
        if(zone!=Zone.Street||WatchPrefs.level==0||i%2!=0||(goal-from).sqrMagnitude<36||walkingVelocity.sqrMagnitude<1)return goal;
        Vector3 v=Vector3.ProjectOnPlane(walkingVelocity,Vector3.up).normalized;
        var ahead=goal+v*(WatchPrefs.level==2?3.6f:2.4f)+Vector3.Cross(Vector3.up,v)*(i==0?1:-1);
        bool large=keyRun!=null&&keyRun.Count>=4;
        if(!Physics.Linecast(goal+Vector3.up,ahead+Vector3.up,1<<8)&&WalkGrid.Floor(ahead,out var land,large?.88f:.35f,large?4.86f:1.95f))return land;
        return goal;
    }
    void WatchDanger(float distance,bool wall,float dt){
        if(watchLayer==null)return;
        float threat=Mathf.InverseLerp(14,1.5f,distance)*(wall?.44f:1f);
        anxiety=Mathf.MoveTowards(anxiety,threat,dt*2);
        float stress=Mathf.Max(anxiety,winded?.48f:0);
        breathWait-=dt;
        if(stress>.32f&&breathWait<=0){
            playerSteps.PlayOneShot(gasp,PauseMenu.EffectsVolume*stress*.78f);
            breathWait=Mathf.Lerp(2.3f,1.08f,stress);
        }
        float strength=WatchPrefs.gentle?.35f:1;
        fearEdge.color=new Color(.39f,.01f,.014f,stress*strength*(.55f+.09f*Mathf.Sin(Time.time*8)));
    }
    void TickWatch(){
        if(viewingCar||castPreview||hud==null||pause==null)return;
        bool active=InRun&&!titleOpen&&!badEnding;
        if(!active||pause.Open||journalOpen){
            if(watchLayer!=null&&watchLayer.activeSelf)watchLayer.SetActive(false);
            if(emergency!=null)emergency.enabled=false;
            if(!active){if(phantom!=null&&phantom.Root.gameObject.activeSelf)phantom.Root.gameObject.SetActive(false);watchZone=0;fogTime=0;WashroomGlass.Haunt=false;}
            return;
        }
        if(watchLayer==null)SetupWatch();
        if(!watchLayer.activeSelf)watchLayer.SetActive(true);
        int attempt=SchoolRun?schoolAttempt:keyAttempt,area=SchoolRun?2:1;
        float dt=Time.deltaTime;
        bool hidden=SchoolRun?schoolHidden:cover!=null;
        int keys=SchoolRun?SchoolCount:keyRun?.Count??0;
        if(watchZone!=area||watchAttempt!=attempt){
            watchZone=area;watchAttempt=attempt;watchKeys=-1;eventDelay=12;smoke=1;fogTime=0;
            alarmWait=callLeft=photoLeft=cutLeft=anxiety=usedFlash=0;previousEvent=-1;hideFright=false;
            Tip(WatchPrefs.Key(3)+" 지도    ·    숫자로 선택 후 "+WatchPrefs.Key(2)+" 사용    ·    9 연막",5);
        }
        if(keys!=watchKeys){
            watchKeys=keys;
            if(SchoolRun){
                for(int i=0;i<followWorld.People.Count-2;i++){
                    var pupil=followWorld.People[i];
                    pupil.Root.gameObject.SetActive(keys==0||keys==1&&i%2==0);
                }
                followWorld.Friend.Root.gameObject.SetActive(keys<2);
                if(keys==3)foreach(var fixture in followWorld.Fixtures){
                    if(fixture.Kind!=SchoolFixtureKind.Light||fixture.Target==null)continue;
                    int floor=Mathf.RoundToInt(fixture.At.y/FollowupWorld.FloorHeight);
                    if((floor&1)==1){fixture.On=false;followWorld.UpdateFixtureLight(fixture);}
                }
            }
            if(keys==5)WatchPrefs.Earn(SchoolRun?4:2);
            if(keys==3&&SchoolRun)cutLeft=2.4f;
            if(resumeStock>0){smoke=Mathf.Clamp(resumeStock-1,0,2);resumeStock=0;if(keys>=2&&resumeKeys<2)smoke=Mathf.Min(2,smoke+1);}
            else if(keys==2)smoke=Mathf.Min(2,smoke+1);
            if(keys>0)eventDelay=Mathf.Max(eventDelay,6);
        }
        WatchPrefs.seconds+=dt;
        if(WatchPrefs.seconds-lastStat>45){lastStat=WatchPrefs.seconds;WatchPrefs.Write();}
        bool street=!SchoolRun&&zone==Zone.Street;
        if(!SchoolRun&&street){
            foreach(var route in RearAccess.routes)
                if(route!=null&&route.ready&&(route.landing-player.transform.position).sqrMagnitude<10)hud.Visit(route.id);
        }
        if(!hidden)hideFright=false;
        else if(!hideFright){
            hideFright=true;
            if(UnityEngine.Random.value<.42f){
                AudioSource.PlayClipAtPoint(step,eyes.transform.position+eyes.transform.forward*1.4f,PauseMenu.EffectsVolume*.8f);
                Tip("바로 앞에서 소리가 멎었다.",2);
            }
        }
        if(hidden||!street||signalBlock>0){callLeft=photoLeft=0;}
        if(WatchPrefs.Down(5))SilenceCall();
        if(callLeft>0){
            ringDelay-=dt;callLeft-=dt;
            if(ringDelay<=0){ringDelay=1.35f;playerSteps.PlayOneShot(buzz,PauseMenu.EffectsVolume*.55f);}
            if(callLeft<=0){
                WatchPrefs.calls++;
                if(quietBuff<=0&&lureTime<=0){
                    trackingTarget=player.transform.position;trackingTime=Mathf.Max(trackingTime,4);
                    lastSeen=trackingTarget;pathTime=0;
                    if(mode!=Mode.Chase)mode=Mode.Search;
                    Tip("벨소리가 새어 나갔다. 자리를 옮기자.",3);
                }
                hud.Phone("엄마","부재중 전화  "+WatchPrefs.calls+"통");
            }
        }
        if((SchoolRun||street)&&!hidden&&keys<5&&callLeft<=0&&photoLeft<=0){
            eventDelay-=dt;
            if(eventDelay<=0&&tipLeft<=0&&noticeTime<=0&&(SchoolRun||trackingClock>6&&signalBlock<=0)){
                int pick=UnityEngine.Random.Range(0,3);
                if(pick==previousEvent)pick=(pick+1)%3;
                previousEvent=pick;
                eventDelay=UnityEngine.Random.Range(17f,28f)+(1-WatchPrefs.level)*4;
                if(SchoolRun){
                    if(pick==0){cutLeft=2;Tip("복도 전원이 끊겼다.",2);}
                    else if(pick==1){AudioSource.PlayClipAtPoint(carDoor,eyes.transform.position-eyes.transform.right*3,PauseMenu.EffectsVolume);Tip("뒤쪽 문이 닫혔다.",2);}
                    else {ShadowAtEnd();}
                }else if(pick==0){callLeft=4.2f;ringDelay=0;}
                else if(pick==1&&TakeEvidence()){photoLeft=4.2f;hud.Phone("엄마","도윤아, 뒤돌아봐.");}
                else {hud.Phone("엄마","너 지금 어디 있는지 엄마가 모를 것 같아?");playerSteps.PlayOneShot(buzz,.45f*PauseMenu.EffectsVolume);}
            }
        }
        cutLeft=Mathf.Max(0,cutLeft-dt);
        photoLeft=Mathf.Max(0,photoLeft-dt);
        usedFlash=Mathf.Max(0,usedFlash-dt);
        fogTime=Mathf.Max(0,fogTime-dt);
        if(phantom!=null&&phantom.Root.gameObject.activeSelf&&(hidden||Time.time>phantomUntil||!SchoolRun))phantom.Root.gameObject.SetActive(false);
        WashroomGlass.Haunt=SchoolRun&&keys>=2&&!hidden&&!WatchPrefs.gentle;
        if(!SchoolRun&&zone==Zone.CityInterior&&currentBuilding>=0)hud.Visit(currentBuilding);
        photoFrame.enabled=snapshot.enabled=photoLeft>0&&!bagOpen;
        watchLine.text=callLeft>0?"엄마   /   수신 중      ["+WatchPrefs.Key(5)+"] 무음   "+Mathf.CeilToInt(callLeft)+"초":
            photoLeft>0?"사진 한 장   ·   방금 전      ["+WatchPrefs.Key(5)+"] 닫기":fogTime>0?"연막   "+Mathf.CeilToInt(fogTime)+"초":"";
        flashFill.enabled=usedFlash>0;
        if(usedFlash>0){flashFill.color=new Color(.46f,.97f,.84f,usedFlash*1.6f);flashFill.rectTransform.sizeDelta=new Vector2(240*usedFlash,3);}
        bool red=keys>=4;
        bool dim=SchoolRun&&keys>=3&&OpenSky(player.transform.position)<.1f;
        float s=WatchPrefs.gentle?.38f:1;
        float shade=dim?.16f:0;
        if(dim&&keys==3&&Mathf.RoundToInt(player.transform.position.y/FollowupWorld.FloorHeight)%2==1)shade=.32f;
        if(cutLeft>0)shade+=.48f*Mathf.Min(1,cutLeft*2);
        if(SchoolRun&&keys==2&&!WatchPrefs.gentle)shade+=.09f*Mathf.Max(0,Mathf.Sin(Time.time*2));
        blackout.color=fogTime>0?new Color(.65f,.73f,.77f,.28f*Mathf.Min(fogTime,1)):new Color(.025f,.035f,.075f,s*shade);
        emergency.enabled=red;
        if(red){
            emergency.transform.position=eyes.transform.position+Vector3.up*.34f;
            emergency.intensity=s*(.6f+.36f*Mathf.Sin(Time.time*2.7f));
        }
        if(keys==5&&!hidden){
            alarmWait-=dt;
            if(alarmWait<=0){playerSteps.PlayOneShot(alarm,.54f*PauseMenu.EffectsVolume);alarmWait=8;}
        }
    }
    float fogTime,phantomUntil;
    District.Actor phantom;
    void ShadowAtEnd(){
        Vector3 f=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        Vector3 p=player.transform.position;
        for(int i=15;i>=6;i-=3){
            var at=p+f*i;
            if(!Physics.Raycast(at+Vector3.up,Vector3.down,out var hit,1.35f,1<<9)||Physics.Linecast(eyes.transform.position,hit.point+Vector3.up,1<<8))continue;
            ShowFigure(hit.point,-f,1.7f);Tip("복도 끝에서 누가 보고 있다.",2);
            return;
        }
    }
    float doorAfter;
    void DoorShadow(Vector3 at){
        if(!SchoolRun||schoolHidden||SchoolCount<1||WatchPrefs.gentle||Time.time<doorAfter||Time.time<phantomUntil||UnityEngine.Random.value>.24f)return;
        var f=Vector3.ProjectOnPlane(at-player.transform.position,Vector3.up).normalized;
        at+=f*1.5f;at.y=player.transform.position.y;
        if(!Physics.Raycast(at+Vector3.up,Vector3.down,out var hit,1.3f,1<<9)||Physics.CheckSphere(hit.point+Vector3.up,.3f,1<<8))return;
        ShowFigure(hit.point,-f,.72f);doorAfter=Time.time+35;
    }
    void ShowFigure(Vector3 pos,Vector3 facing,float duration){
            if(phantom==null){
                phantom=District.Mother(pos);
                foreach(var c in phantom.Root.GetComponentsInChildren<Collider>(true))c.enabled=false;
            }
            phantom.Root.gameObject.SetActive(true);phantom.Pose(pos,facing,0);phantom.Animate();phantomUntil=Time.time+duration;
    }
    bool TakeEvidence(){
        if(WatchPrefs.gentle||bagOpen)return false;
        var p=player.transform.position;
        var facing=Quaternion.Euler(0,yaw,0)*Vector3.forward;
        var focus=p+Vector3.up*1.13f;
        var at=focus-facing*3.35f+Vector3.up*1.2f;
        if(Physics.SphereCast(focus,.17f,(at-focus).normalized,out var obstacle,(at-focus).magnitude,1<<8)){
            if(obstacle.distance<1.5f)return false;
            at=focus+(at-focus).normalized*(obstacle.distance-.12f);
        }
        if(stalker==null){
            stalker=new GameObject("수신 사진").AddComponent<Camera>();stalker.enabled=false;
            evidence=new RenderTexture(416,234,16);photograph=new Texture2D(416,234,TextureFormat.RGB24,false);
            standIn=District.Person("이도윤",p,new Color(.19f,.24f,.3f),0);
            foreach(var c in standIn.Root.GetComponentsInChildren<Collider>(true))c.enabled=false;
        }
        var body=eyes.transform.root.Find("도윤의 1인칭 입체 몸체");
        bool show=body!=null&&body.gameObject.activeSelf;
        try{
            if(show)body.gameObject.SetActive(false);
            standIn.Root.gameObject.SetActive(true);standIn.Pose(p,facing,0);standIn.Animate();
            stalker.CopyFrom(eyes);stalker.enabled=false;stalker.targetTexture=evidence;stalker.aspect=16f/9;stalker.fieldOfView=41;
            stalker.transform.SetPositionAndRotation(at,Quaternion.LookRotation(focus-at));
            stalker.Render();
            var before=RenderTexture.active;
            try{
                RenderTexture.active=evidence;
                photograph.ReadPixels(new Rect(0,0,416,234),0,0);
                photograph.Apply(false,false);snapshot.texture=photograph;
            }finally{RenderTexture.active=before;}
        }finally{standIn.Root.gameObject.SetActive(false);if(show)body.gameObject.SetActive(true);}
        return true;
    }
    void Smoke(){
        if(smoke<=0||fogTime>0||cover!=null||schoolHidden){Tip("지금은 연막을 사용할 수 없습니다.");return;}
        smoke--;fogTime=4;usedFlash=.5f;quietBuff=Mathf.Max(quietBuff,4);
        if(SchoolRun){LoseCampusTrail();schoolGrace=Mathf.Max(schoolGrace,2);}
        else{trackingTime=0;signalBlock=Mathf.Max(signalBlock,4);graceTime=Mathf.Max(graceTime,2);mode=Mode.Search;searchTime=0;lastSeen=player.transform.position;}
        playerSteps.PlayOneShot(gasp,.65f*PauseMenu.EffectsVolume);
    }
    void StopWatchEffects(){
        WashroomGlass.Haunt=false;
        if(gasp==null&&evidence==null)return;
        WatchPrefs.Write();
        if(photograph!=null)Destroy(photograph);
        if(evidence!=null){if(stalker!=null)stalker.targetTexture=null;evidence.Release();Destroy(evidence);}
        if(fearEdge!=null)Destroy(fearEdge.texture);
        Destroy(gasp);Destroy(alarm);
    }
}
}