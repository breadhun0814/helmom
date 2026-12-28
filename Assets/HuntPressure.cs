using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    int selectedSupply=-1;
    bool bagOpen;
    float pulseLeft,escapeCooldown,closeWindow,sprintNoise,tipLeft;
    string packTip="";
    AudioClip pulseClip;
    readonly float[] timers=new float[6];
    bool SchoolRun=>followup==5;
    bool InRun=>SchoolRun||followup==0&&storyStage==StoryStage.Pursuit&&mode!=Mode.Ending;
    void ResetPressure(){
        beamLatch=false;AimBeam(false,false);
        pulseLeft=escapeCooldown=closeWindow=sprintNoise=tipLeft=0;
        selectedSupply=-1;bagOpen=false;
    }
    void StarterKit(bool school){
        ResetPressure();CatchBreath(1);
        System.Array.Clear(supplies,0,supplies.Length);
        supplies[0]=1;
        supplies[school?1:2]=1;
        if(school)supplies[5]=1;
        SelectNext(1);
    }
    void SelectNext(int step){
        int n=9, start=selectedSupply<0?(step>0?-1:0):selectedSupply;
        for(int j=1;j<=n;j++){
            int k=(start+n+j*step)%n;
            if(k==8){if(smoke>0){selectedSupply=k;return;}continue;}
            if(k==7||(k==6?cans>0:supplies[k]>0)){selectedSupply=k;return;}
        }
        selectedSupply=-1;
    }
    void Tip(string text,float duration=2.5f){packTip=text;tipLeft=duration;}
    void Give(int kind){
        supplies[kind]=Mathf.Min(9,supplies[kind]+1);
        if(selectedSupply<0)selectedSupply=kind;
        Tip("획득   "+SupplyNames[kind]+"    ["+(kind+1)+"]");
    }
    void UseQuick(int kind){
        if(kind<0||supplies[kind]==0){Tip("보급품이 없습니다");return;}
        if(kind==3&&cans>=5){Tip("캔은 5개까지 들 수 있습니다");return;}
        if(kind==2&&SchoolRun){Tip("새 휴대폰은 위치가 추적되지 않습니다");return;}
        if((kind==0&&speedBoost>0)||(kind==1&&jumpBoost>0)||(kind==2&&signalBlock>0)||
           (kind==5&&revealBuff>0)){Tip("이미 사용 중입니다");return;}
        bool perfect=kind==2&&trackingClock<=3&&trackingClock>0;
        if(!UseSupply(kind)){Tip("야외의 빈 바닥을 향해 사용하세요");return;}
        selectedSupply=kind;usedFlash=.5f;

        if(perfect){
            quietBuff=Mathf.Max(quietBuff,8);
            Tip("전송 직전 차단 성공   ·   8초간 발소리 완충",3);
        }else Tip(kind==0?"질주 음료  ·  스태미나 완전 회복  ·  20초 가속":SupplyNames[kind]+" 사용");
    }
    void PackInput(){
        if(journalOpen||!InRun)return;
        bool toggle=WatchPrefs.Down(4);
        int direct=-1;
        for(int i=0;i<9;i++)
            if(Input.GetKeyDown(KeyCode.Alpha1+i)||Input.GetKeyDown(KeyCode.Keypad1+i)){direct=i;break;}
        PackCommand(toggle,Input.mouseScrollDelta.y,direct,WatchPrefs.Down(2));
    }
    void PackCommand(bool toggle,float wheel,int direct,bool use){
        if(toggle)bagOpen=!bagOpen;
        if(selectedSupply<0)SelectNext(1);
        if(wheel!=0)SelectNext(wheel<0?1:-1);
        if(direct>=0&&direct<9)selectedSupply=direct;
        if(!use)return;
        if(selectedSupply==8){Smoke();return;}
        if(selectedSupply==7){
            if(cover==null&&!schoolHidden){beamLatch=!beamLatch;AimBeam(true,beamLatch);}
            else Tip("숨은 곳에서 나와 사용하세요");
        }else if(selectedSupply==6){
            if(cans<=0)Tip("빈 캔이 없습니다");
            else if(!SchoolRun&&!ThrowCan())Tip("밖에서 빈 곳을 향해 던지세요");
        }else UseQuick(selectedSupply);
    }
    static AudioClip Heartbeat(){
        const int rate=22050;
        float[] data=new float[rate/3];
        for(int i=0;i<data.Length;i++){
            float t=(float)i/rate;
            float Beat(float a,float hz)=>a<0?0:Mathf.Sin(a*hz*6.28318f)*Mathf.Exp(-28*a)*(1-Mathf.Exp(-330*a));
            data[i]=Beat(t,81)+.67f*Beat(t-.139f,67);
        }
        var clip=AudioClip.Create("긴장 심박",data.Length,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void LateUpdate(){
        PlayPointerRefresh();
        TickWatch();
        if(!castPreview&&!viewingCar&&eyes!=null)BlueHour.Tick(eyes,!titleOpen&&followup==0&&storyStage==StoryStage.Pursuit&&zone==Zone.Street,keyRun?.Count??0,Time.deltaTime);
        if(hud==null||castPreview||titleOpen)return;
        bool active=InRun&&!pause.Open&&!journalOpen;
        hud.PackVisible(active,bagOpen,!InRun&&!journalOpen&&mode!=Mode.Ending);
        hud.ShowWind(active,wind,winded,rest<=0&&wind<1);
        if(!active)return;
        float dt=Time.deltaTime;
        tipLeft-=dt;escapeCooldown-=dt;pulseLeft-=dt;
        Vector3 p=player.transform.position;
        Vector3 delta=mother.Root.position-p;
        float dist=SchoolRun||zone==Zone.Street&&firstExit?delta.magnitude:1000;
        if(!SchoolRun)foreach(var e in echoes){
            if(e==null||!e.active||!(zone==Zone.Street&&e.insideBuilding<0||zone==Zone.CityInterior&&e.insideBuilding==currentBuilding))continue;
            Vector3 d=e.actor.Root.position-p;
            if(d.magnitude<dist){delta=d;dist=d.magnitude;}
        }
        if(SchoolRun)for(int i=0;i<visibleShadows;i++){
            var d=shadows[i].actor.Root.position-p;
            if(d.sqrMagnitude<dist*dist){dist=d.magnitude;delta=d;}
        }
        bool hidden=SchoolRun?schoolHidden:cover!=null;
        bool blocked=dist<14&&Physics.Linecast(p+Vector3.up*1.2f,p+delta+Vector3.up*1.2f,1<<8);
        bool danger=dist<14&&!hidden;
        WatchDanger(hidden?1000:dist,blocked,dt);
        if(danger&&pulseLeft<=0){
            if(pulseClip==null)pulseClip=Heartbeat();
            float k=Mathf.InverseLerp(14,2,dist);
            pulseLeft=Mathf.Lerp(.98f,.399f,k);
            playerSteps.PlayOneShot(pulseClip,(.10f+k*.32f)*(blocked?.52f:1)*PauseMenu.EffectsVolume);
        }
        if(!hidden&&!blocked&&dist<3.4f&&escapeCooldown<=0&&(SchoolRun?schoolGrace:graceTime)<=0)closeWindow=3;
        else if(closeWindow>0){
            closeWindow-=dt;
            if(hidden||dist>=7||blocked&&dist>4){
                WatchPrefs.Earn(8);closeWindow=0;escapeCooldown=24;
                speedBoost=Mathf.Max(speedBoost,3.5f);
                quietBuff=Mathf.Max(quietBuff,5);
                Tip("아슬아슬한 탈출   ·   순간 질주와 소음 완충",3);
            }
        }
        Vector3 local=Quaternion.Euler(0,-yaw,0)*delta;
        string dir=Mathf.Abs(local.y)>2.8f?(local.y>0?"위층":"아래층"):
            Mathf.Abs(local.x)>Mathf.Abs(local.z)?(local.x>0?"오른쪽":"왼쪽"):(local.z>0?"앞쪽":"뒤쪽");
        string info=danger?dir+(blocked?(SchoolRun?"  ·  벽 너머 회전음":"  ·  벽 너머 발소리"):dist<4?"  ·  바로 근처!":SchoolRun?"  ·  회전음":"  ·  발소리"):"";
        if(tipLeft>0)info=packTip+(danger?"    /    "+dir:"");
        timers[0]=speedBoost;timers[1]=jumpBoost;timers[2]=signalBlock;timers[5]=revealBuff;
        string can=SchoolRun?(schoolSoundTime>0?"소리 유인":""):lureCooldown>0?Mathf.CeilToInt(lureCooldown)+"초":lureTime>0?"유인 중":"";
        if(!SchoolRun&&revealBuff>0&&keyRun!=null){
            float cost=float.MaxValue;Vector3 target=p;string marker=null;
            for(int i=0;i<5;i++){
                if((keyRun.Mask&(1<<i))!=0)continue;
                int site=keyRun.Spawns[i];
                int room=KeySites.Building(site);
                bool hall=zone==Zone.AcademyHall;
                bool onSite=hall?(room==11||room==12):zone==Zone.CityInterior&&room==currentBuilding;
                bool exit=(hall||zone==Zone.CityInterior)&&!onSite;
                Vector3 dest=onSite?keyRun.Position(i):exit?new Vector3(p.x,0,-7):KeySites.Anchor(site);
                if(exit)dest=hall?Interiors.HallExit:new Vector3(CityDistrict.Buildings[currentBuilding].Inside.x,0,-7);
                float d=WalkGrid.Flat(p,dest)+(exit?1000:0);
                if(d>=cost)continue;
                cost=d;target=dest;
                marker=(exit?"출입구":onSite?"열쇠":KeySites.Hint(site))+"  "+Mathf.CeilToInt(WalkGrid.Flat(p,dest))+"m";
            }
            if(marker!=null)hud.IndoorHint(eyes,marker,target+Vector3.up*1.45f);
        }
        hud.pulse=usedFlash;hud.smokeCount=smoke;hud.DrawPack(bagOpen,SchoolRun,SupplyNames,supplies,selectedSupply,cans,can,trackingClock,signalBlock,timers,info,danger,held,lit);
    }
    void SchoolScan(Vector3 p){
        if(revealBuff<=0||SchoolCount>=5)return;
        float best=float.MaxValue;int index=-1;
        for(int i=0;i<schoolKeys.Count;i++){
            if((schoolMask&(1<<i))!=0)continue;
            var d=schoolKeys[i].transform.position-p;
            float cost=d.magnitude+Mathf.Abs(d.y)*6;
            if(cost<best){index=i;best=cost;}
        }
        if(index<0)return;
        var at=schoolKeys[index].transform.position;
        int f=1+Mathf.RoundToInt((at.y-.7f)/FollowupWorld.FloorHeight);
        hud.IndoorHint(eyes,(f==4?"":f+"층 ")+followWorld.RoomNames[schoolSites[index]]+"  "+Mathf.CeilToInt(Vector3.Distance(at,p))+"m",at+Vector3.up);
    }
}
}
