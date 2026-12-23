using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    // Rectangular viewing frustum in the hunter's local forward/right frame.
    bool InHunterView(District.Actor actor,float lift,Vector3 p){
        if(schoolHidden)return false;
        Vector3 o=actor.Root.position+Vector3.up*(Mathf.Max(1.08f,lift)+.42f);
        Vector3 chest=p+Vector3.up*1.18f;
        Vector3 delta=chest-o;
        float forward=Vector3.Dot(actor.Root.forward,delta);
        float across=Mathf.Abs(Vector3.Dot(actor.Root.right,delta));
        if(forward<0||forward>20||across>.41f+forward*1.43f||Mathf.Abs(delta.y)>1.13f+forward*.83f)return false;
        return !Physics.Linecast(o,chest,AirMask,QueryTriggerInteraction.Ignore)
            ||!Physics.Linecast(o,chest+Vector3.up*.37f,AirMask,QueryTriggerInteraction.Ignore);
    }
    static bool ClearFlight(Vector3 p,float altitude,Vector3 dir,float range){
        Vector3 c=p+Vector3.up*altitude;
        return !Physics.CapsuleCast(c-Vector3.up*.61f,c+Vector3.up*.61f,.255f,dir,out _,range,AirMask,QueryTriggerInteraction.Ignore);
    }
    bool IndoorGlide(District.Actor hunter,Vector3 goal,float dt,bool sees,float ceiling){
        var b=Brain;Vector3 from=hunter.Root.position;
        Vector3 d=goal-from;
        if(Mathf.Abs(d.y)>.14f||Mathf.Abs(from.y-Mathf.Round(from.y/3.6f)*3.6f)>.09f)return false;
        d.y=0;float distance=d.magnitude;
        if(distance<.16f||distance>21)return false;
        Vector3 dir=d/distance;
        float range=Mathf.Max(.04f,distance-.38f);
        // An uninterrupted air corridor can span several navigation nodes.
        if(!ClearFlight(from,b.lift,dir,range)||(b.lift<1.52f&&Physics.SphereCast(from+Vector3.up*.48f,.19f,dir,out _,Mathf.Min(range,1.48f),1<<8,QueryTriggerInteraction.Ignore))){
            float high=Mathf.Min(2.04f,ceiling-1.02f);
            if(high<1.65f||distance>12||!ClearFlight(from,high,dir,range))return false;
            if(Physics.SphereCast(from+Vector3.up*(b.lift+.61f),.26f,Vector3.up,out _,Mathf.Max(.01f,high-b.lift),AirMask,QueryTriggerInteraction.Ignore))return false;
            b.overflight=.26f;
            hunter.Pose(from,dir,0);
            return true;
        }
        float speed=sees?(5.28f+SchoolCount*.176f)*PursuitMultiplier:4.31f;
        float stop=sees?.74f:.05f;
        Vector3 move=dir*Mathf.Min(Mathf.Max(0,distance-stop),speed*dt);
        b.path.Clear();b.index=0;b.refresh=0;
        if(move.sqrMagnitude<.000001f){b.heading=Vector3.zero;return true;}
        if(!QueueForPassage(from,move,dt))hunter.Pose(from+move,dir,0);
        return true;
    }
}
}