using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    const int AirMask=(1<<8)|(1<<9);
    static float OpenSky(Vector3 p){
        float x=Mathf.Abs(p.x-FollowupWorld.SchoolX)/FollowupWorld.SchoolScale,z=-p.z/FollowupWorld.SchoolScale;
        if(p.y>.65f||x>45||z<15||z>68)return 0;
        float gap=Mathf.Min(z-15,Mathf.Max(x-6.5f,z-43.5f),45-x,68-z);
        return Mathf.SmoothStep(0,1,Mathf.Clamp01(gap/3));
    }
    void SchoolMother(float dt,Vector3 target){
        var a=currentShadow?.actor??mother;
        var b=Brain;
        Vector3 origin=a.Root.position;
        float outside=OpenSky(origin);
        float distance=Vector3.Distance(origin,target);
        bool sight=fogTime<=0&&InHunterView(a,b.lift,target);
        // Ground coordinates are the navigation footprint. Flight height drives both body and capture.
        float level=SchoolCount/5f;
        float bob=Mathf.Sin(Time.time*3.2f+a.Root.GetInstanceID()*.17f);
        float cruise=1.18f+.13f*level+.067f*bob;
        float approach=sight?Mathf.InverseLerp(1.1f,6,distance):1;
        float desired=Mathf.Lerp(cruise,1.29f+approach*(1.25f+level*.83f)+bob*.11f,outside);
        var direction=(sight?target:b.seen)-origin;direction.y=0;direction.Normalize();
        float free=5;
        for(int k=0;k<2;k++){
            var probe=origin+Vector3.up*.9f+(k==0?Vector3.zero:direction*.64f);
            if(Physics.SphereCast(probe,.19f,Vector3.up,out var roof,4,AirMask,QueryTriggerInteraction.Ignore))free=Mathf.Min(free,.9f+roof.distance);
        }
        if(free<3.3f)outside=0;
        b.open=Mathf.MoveTowards(b.open,outside,dt*2.4f);
        b.overflight=Mathf.Max(0,b.overflight-dt);
        if(b.overflight>0)desired=Mathf.Max(desired,2.04f);
        if(b.lift>desired&&Physics.SphereCast(origin+Vector3.up*(b.lift-.61f),.25f,Vector3.down,out _,b.lift-desired+.015f,AirMask,QueryTriggerInteraction.Ignore))desired=b.lift;
        desired=Mathf.Clamp(desired,.93f,Mathf.Max(.93f,free-1.02f));
        b.lift=Mathf.MoveTowards(Mathf.Max(.93f,b.lift),desired,dt*3.6f);
        // Fly directly above low field obstacles while the entire air corridor is clear.
        bool direct=sight&&b.open>.96f&&OpenSky(target)>.96f&&distance>.79f&&
            !Physics.SphereCast(origin+Vector3.up*b.lift,.69f,direction,out _,distance,AirMask,QueryTriggerInteraction.Ignore)&&
            !Physics.Linecast(origin+Vector3.up*1.18f,target+Vector3.up*1.18f,AirMask,QueryTriggerInteraction.Ignore);
        if(direct){
            schoolSeen=target;schoolSearch=0;schoolPath.Clear();schoolPathTime=0;RelayView(true,target);
            var delta=direction*Mathf.Min(distance-.74f,dt*(5.35f+level*1.2f)*PursuitMultiplier);
            if(!QueueForPassage(origin,delta,dt))a.Pose(origin+delta,direction,0);
        }else NavigateSchool(dt,target,sight,free);
        var now=a.Root.position;
        float clearance=1;
        for(int side=-1;side<=1;side+=2){
            if(Physics.Raycast(now+Vector3.up*(b.lift+.45f),a.Root.right*side,out var hit,1.54f,AirMask,QueryTriggerInteraction.Ignore))
                clearance=Mathf.Min(clearance,Mathf.Clamp01((hit.distance-.34f)/1.18f));
        }
        a.Fly(b.lift,0,clearance);
        var center=now+Vector3.up*b.lift;
        var chest=target+Vector3.up*1.14f;
        if(!schoolHidden&&schoolGrace<=0&&(center-chest).sqrMagnitude<1.21f&&
           !Physics.Linecast(center,chest,AirMask,QueryTriggerInteraction.Ignore)){RecordCapture();RetrySchool();}
    }
}
}