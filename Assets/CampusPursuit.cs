using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    sealed class CampusBrain {
        internal District.Actor actor;
        internal float search,refresh,foot,detour;
        internal Vector3 seen,goal,heading;
        internal float yielding,lift,open,overflight;

        internal List<Vector3> path=new List<Vector3>();
        internal int index;
        internal void Start(Vector3 at){overflight=lift=open=0;seen=at;path.Clear();heading=Vector3.zero;yielding=0;search=refresh=foot=detour=index=0;}
    }
    readonly CampusBrain lead=new CampusBrain();
    readonly List<CampusBrain> shadows=new List<CampusBrain>();
    CampusBrain currentShadow;
    CampusBrain Brain=>currentShadow??lead;
    float schoolSearch{get=>Brain.search;set=>Brain.search=value;}
    float schoolPathTime{get=>Brain.refresh;set=>Brain.refresh=value;}
    float schoolFoot{get=>Brain.foot;set=>Brain.foot=value;}
    float detourCooldown{get=>Brain.detour;set=>Brain.detour=value;}
    Vector3 schoolSeen{get=>Brain.seen;set=>Brain.seen=value;}
    Vector3 schoolPathGoal{get=>Brain.goal;set=>Brain.goal=value;}
    List<Vector3> schoolPath{get=>Brain.path;set=>Brain.path=value;}
    int schoolPathIndex{get=>Brain.index;set=>Brain.index=value;}
    int visibleShadows;
    float lastReportTime;
    Vector3 lastReport;
    // Only share an actual sighting. No live location while behind cover.
    void RelayView(bool sees,Vector3 target){
        if(visibleShadows==0||schoolHidden||schoolSoundTime>0)return;
        if(sees){
            lastReport=target;lastReportTime=5;
            if(gateTime>0&&target.z> -14)gateTime=0;
        }else if(gateTime>0&&lastReportTime<=0){
            schoolSeen=GateSector();schoolSearch=0;
        }else if(lastReportTime>0){
            schoolSeen=lastReport;schoolSearch=0;
        }
    }
    Vector3 GateSector(){
        if(currentShadow==null)return gateSearch;
        int i=shadows.IndexOf(currentShadow);
        // Follow a common path through the narrow exit, then inspect separate
        // sectors outside. Use the last audible gate, never a hidden player's pose.
        var sector=gateSearch+new Vector3((i-2)*2.06f,0,-(i%2==0?3.32f:1.49f));
        if(WalkGrid.Floor(sector,out var ground,.36f)&&Mathf.Abs(ground.y-gateSearch.y)<.18f
           &&WalkGrid.Link(gateSearch,ground))return ground;
        return gateSearch;
    }
    // Keep the leader in pursuit. Spread the others only on clear, level ground.
    bool FieldApproach(Vector3 origin,Vector3 target,out Vector3 spot){
        spot=target;
        int index=currentShadow==null?-1:shadows.IndexOf(currentShadow);
        if(index<0||Mathf.Abs(origin.y-target.y)>.25f||(origin-target).sqrMagnitude>81)return false;
        float z=target.z/FollowupWorld.SchoolScale;
        float x=Mathf.Abs(target.x-FollowupWorld.SchoolX)/FollowupWorld.SchoolScale;
        bool hall=z<1.7f&&z> -1.7f&&x<40;
        if(hall){
            // When the lead is behind, the nearest shadow must still be able to catch.
            if(visibleShadows<2||Vector3.Distance(mother.Root.position,target)>1.2f)return false;
        }else if(target.y>.4f||z> -22||z< -65||x>43||(x<9&&z> -46))return false;
        var t=target+Quaternion.Euler(0,72f*index+36f,0)*Vector3.forward*1.32f;
        if(!WalkGrid.Floor(t,out var hit,.35f)||Mathf.Abs(hit.y-target.y)>.18f)return false;
        if(hall&&!WalkGrid.Link(hit,target,.29f))return false;
        var d=hit-origin;
        if(Physics.CapsuleCast(origin+Vector3.up*.32f,origin+Vector3.up*1.3f,.28f,d.normalized,d.magnitude,1<<8))return false;
        spot=hit;
        return true;
    }
    bool QueueForPassage(Vector3 origin,Vector3 move,float dt){
        var me=Brain;
        me.heading=move.normalized;
        if(visibleShadows==0)return false;
        for(int i=-1;i<visibleShadows;i++){
            var other=i<0?lead:shadows[i];
            if(other==me||Vector3.Dot(other.heading,me.heading)<.53f)continue;
            Vector3 diff=(i<0?mother:other.actor).Root.position-origin;
            float ahead=Vector3.Dot(diff,me.heading);
            if(ahead<=0||ahead>1.02f||diff.sqrMagnitude-ahead*ahead>.36f)continue;
            // Stop before a bend or doorway. Release if the leader is stationary.
            me.yielding+=dt;
            return me.yielding<1.1f;
        }
        me.yielding=0;
        return false;
    }
    void ClearCampusPursuit(){
        if(observer!=null)observer.Root.gameObject.SetActive(false);
        foreach(var s in shadows){s.actor.Nightmare(-1);s.actor.Show(false);}
        lead.overflight=lead.lift=lead.open=0;
        visibleShadows=0;lastGateZ=gateTime=0;lastReportTime=0;lead.heading=Vector3.zero;lead.yielding=0;
        mother.Nightmare(-1);
        foreach(var item in campusPickups)item.SetActive(false);
    }
    void SyncShadows(){
        followWorld.GateOffice(SchoolCount==5);
        mother.Nightmare(SchoolCount);
        while(visibleShadows<SchoolCount){
            int i=visibleShadows++;
            Vector3 p=player.transform.position;
            int floor=Mathf.Clamp(Mathf.RoundToInt(p.y/FollowupWorld.FloorHeight),0,3);
            float x=(i%2==0?-1:1)*(i<2?32:24);
            if(i==4)x=0;
            var start=FollowupWorld.P(x,floor,0);
            if(Vector3.Distance(p,start)<12)start=FollowupWorld.P(x>0?-40:40,floor,0);
            bool Occupied(Vector3 pt){
                if(Vector3.Distance(pt,mother.Root.position)<1.25f)return true;
                for(int j=0;j<i;j++)if(Vector3.Distance(pt,shadows[j].actor.Root.position)<1.25f)return true;
                return false;
            }
            if(Occupied(start))for(int j=-40;j<=40;j+=8){
                var alt=FollowupWorld.P(j,floor,0);
                if(Vector3.Distance(p,alt)>12&&!Occupied(alt)){start=alt;break;}
            }
            if(i==shadows.Count){
                var actor=District.Mother(start);
                actor.Root.name="학교의 그림자 "+(i+1);
                actor.Root.SetParent(followWorld.School.transform,true);
                shadows.Add(new CampusBrain{actor=actor});
            }
            var s=shadows[i];s.Start(p);
            s.actor.Pose(start,p-start,0);s.actor.Show(true);s.actor.Pursuit(true);
        }
        for(int i=0;i<visibleShadows;i++)shadows[i].actor.Nightmare(SchoolCount);
    }
    float lastGateZ,gateTime;
    Vector3 gateSearch;
    void GateBell(Vector3 p){
        float z=p.z/FollowupWorld.SchoolScale;
        float x=(p.x-FollowupWorld.SchoolX)/FollowupWorld.SchoolScale;
        float line=Mathf.Abs(x)<2?-43:-14;
        float dx=line== -43?0:Mathf.Sign(x)*20;
        bool crossed=lastGateZ>line&&z<=line&&lastGateZ-z<1.4f&&Mathf.Abs(dx-x)<1.8f;
        lastGateZ=z;
        if(!crossed||schoolHidden||quietBuff>0||p.y>.8f||schoolSoundTime>0)return;
        // The chime gives away this doorway once, never the subsequent route.
        // Investigate just beyond the gate, even when the runner is out of sight.
        lastReport=FollowupWorld.P(dx,0,line== -43?-47:-23.75f);lastReportTime=12;gateSearch=lastReport;gateTime=31;
        AudioSource.PlayClipAtPoint(FacilitySound(3),p+Vector3.up*1.95f,.49f*PauseMenu.EffectsVolume);
        Tip("현관 벨이 울렸다. 출구에서 멀어지자.",2.6f);
    }
    void RunCampusPursuit(float dt,Vector3 p){
        if(!schoolHidden)GateBell(p);
        gateTime=schoolHidden||schoolSoundTime>0?0:Mathf.Max(0,gateTime-dt);
        int attempt=schoolAttempt;
        lastReportTime=schoolHidden||schoolSoundTime>0?0:Mathf.Max(0,lastReportTime-dt);
        if(visibleShadows!=SchoolCount)SyncShadows();
        TickObserver(dt,p);
        SchoolMother(dt,p);
        for(int i=0;i<visibleShadows&&attempt==schoolAttempt;i++){
            var s=shadows[i];currentShadow=s;
            try{
                SchoolMother(dt,p);
                s.actor.Animate();
            }finally{currentShadow=null;}
        }
    }
}
}
