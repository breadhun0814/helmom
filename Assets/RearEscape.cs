using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    RearAccess.Route CurrentRear(){
        if(!InRun||SchoolRun||!firstExit||RearAccess.routes==null)return null;
        int index=zone==Zone.AcademyHall?RearAccess.Academy:zone==Zone.CityInterior?currentBuilding:-1;
        return index>=0&&index<RearAccess.routes.Length?RearAccess.routes[index]:null;
    }
    static bool InReach(RearAccess.Route r,Vector3 at){
        var offset=r.inner-at;
        var along=Vector3.Dot(offset,r.normal);
        return along>-.18f&&along<=1.59f&&Mathf.Abs(Vector3.Dot(offset,Vector3.Cross(Vector3.up,r.normal)))<.97f&&Mathf.Abs(offset.y)<1.34f;
    }
    bool RearStep(float dt,Vector3 at,bool interact){
        var r=CurrentRear();
        if(r==null||!r.ready||r.door==null)return false;
        bool near=InReach(r,at);
        float d=FlatDistance(at,r.inner);
        float target=d<2.78f?1:0;
        r.open=Mathf.MoveTowards(r.open,target,dt*(target>0?4.35f:2.44f));
        r.door.localRotation=Quaternion.Euler(0,Mathf.SmoothStep(0,-96,r.open),0);
        if(!near||!interact)return false;
        if(!WalkGrid.Floor(r.landing,out var foot,.29f,1.65f)){
            Announce("후문 밖이 막혀 있다. 정문으로 돌아가자.",2.2f);return true;
        }
        var direction=r.departure;
        var landing=foot+Vector3.up*.034f;
        var angle=Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg;
        Go(Zone.Street,landing,angle);
        outsideLast=landing;
        graceTime=Mathf.Max(graceTime,3f);
        r.open=0;r.door.localRotation=Quaternion.identity;
        Announce("후문으로 나왔다. 3초 동안 거리를 벌리자.",2f);
        return true;
    }
    void RearGuide(Vector3 location){
        var r=CurrentRear();
        if(r==null||!r.ready||r.door==null)return;
        if(InReach(r,location))hud.RearPrompt();
        else hud.IndoorHint(eyes,r.Direction+" 후문",r.inner+Vector3.up*1.78f);
    }
}
internal sealed partial class DemoHud {
    internal void RearPrompt(){prompt.text="E  후문으로 나가기";}
}
}