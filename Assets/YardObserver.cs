using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    internal SchoolFixture StaffDoor;
    internal bool StaffSite(int site)=>RoomNames[site]=="교무실";
    internal bool InsideStaff(Vector3 point,float threshold=4.45f){
        var v=point-P(-16,0,0);
        return v.y<2.7f&&v.y>-.6f&&Mathf.Abs(v.x)<8*SchoolScale&&v.z>threshold*SchoolScale&&v.z<14*SchoolScale;
    }
    internal void GateOffice(bool unlocked){
        var a=StaffDoor;
        a.Locked=!unlocked;
        if(!unlocked){
            a.On=false;a.Target.position=a.Closed;
            Physics.SyncTransforms();
        }
    }
}
public sealed partial class Chapter2 {
    District.Actor observer;
    float reportTimer,orbitPhase;
    int transmissions;
    Vector3 surveillanceSite;
    const float ReportPeriod=15,ObserverScale=1.7f;
    void StartObserver(){
        if(observer==null){
            observer=District.Mother(followWorld.Yard);
            observer.Root.name="운동장 상공 감시자";
            observer.Root.SetParent(followWorld.School.transform,true);
            observer.Root.localScale=Vector3.one*ObserverScale;
            observer.Root.GetComponent<CapsuleCollider>().enabled=false;
            foreach(var r in observer.Root.GetComponentsInChildren<MeshRenderer>(true))r.enabled=false;
        }
        observer.Root.gameObject.SetActive(true);
        reportTimer=ReportPeriod;orbitPhase=0;transmissions=0;
        surveillanceSite=followWorld.Yard;
        observer.Pose(followWorld.Yard,Vector3.forward,0);
        FlyObserver(0);
    }
    void FlyObserver(float dt){
        orbitPhase+=dt*.39f;
        var here=observer.Root.position;
        var aim=schoolHidden?followWorld.Yard:surveillanceSite;
        float x=Mathf.Clamp((aim.x-FollowupWorld.SchoolX)/FollowupWorld.SchoolScale,-30,30);
        float z=Mathf.Clamp(aim.z/FollowupWorld.SchoolScale,-58,-52);
        var circle=FollowupWorld.P(x+5*Mathf.Sin(orbitPhase),0,z+3*Mathf.Cos(orbitPhase));
        var next=Vector3.MoveTowards(here,circle,dt*7.3f);
        var dir=(schoolHidden?aim:player.transform.position)-next;dir.y=0;
        observer.Pose(next,Vector3.RotateTowards(observer.Root.forward,dir.normalized,dt*2.2f,0),0);
        observer.Nightmare(SchoolCount);
        observer.Fly((6.9f+.45f*Mathf.Sin(orbitPhase*2))/ObserverScale,1,1);
        observer.Animate();
    }
    void TickObserver(float dt,Vector3 playerAt){
        if(observer==null||!observer.Root.gameObject.activeSelf)return;
        reportTimer-=dt;
        if(reportTimer<=.0001f){
            reportTimer+=ReportPeriod;
            if(!schoolHidden){
                transmissions++;
                surveillanceSite=FollowupWorld.PursuitGround(playerAt);
                schoolSoundTime=gateTime=lastReportTime=0;
                void Alert(CampusBrain hunter){
                    hunter.seen=surveillanceSite;hunter.search=hunter.refresh=hunter.detour=0;
                    if((hunter.goal-surveillanceSite).sqrMagnitude>.25f){
                        hunter.path.Clear();hunter.index=0;
                    }
                }
                Alert(lead);
                for(int i=0;i<visibleShadows;i++)Alert(shadows[i]);
                Tip("감시자가 위치를 보냈다. 지금 자리를 벗어나자.",2.4f);
                AudioSource.PlayClipAtPoint(FacilitySound(3),playerAt+Vector3.up*1.55f,.41f*PauseMenu.EffectsVolume);
            }else Tip("몸을 숨겨 감시자의 시선을 피했다.",2);
        }
        FlyObserver(dt);
    }
    bool EnterStaffRoom(Vector3 p){
        if(followup!=5||SchoolCount!=5||!followWorld.StaffDoor.On||!followWorld.InsideStaff(p))return false;
        BeginFollowup(6);return true;
    }
}
}