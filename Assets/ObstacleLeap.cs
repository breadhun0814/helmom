using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    Vector3 vaultStart,vaultEnd;
    bool vaulting;
    float vaultRest;
    static readonly float[] escapeAngles={0,24,-24,53,-53,83,-83,110,-110,145,-145,180};
    static readonly float[] escapeLengths={5.5f,3.8f,2.3f};
    Vector3 ArcGround(float u){
        // Rise first when pressed up against a railing. Clear it before descending.
        return Vector3.Lerp(vaultStart,vaultEnd,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.81f,u)));
    }
    bool ArcClear(District.Actor actor,CapsuleCollider capsule){
        float radius=capsule.radius;
        Vector3 lower=Vector3.up*(radius+.018f),upper=Vector3.up*(capsule.height-radius+.04f);
        int mask=1<<District.ObstacleLayer;
        var prev=vaultStart;
        for(int k=1;k<=24;k++){
            float t=k/24f;
            var foot=ArcGround(t)+Vector3.up*(SpringRise*4*t*(1-t));
            var change=foot-prev;
            if(Physics.CheckCapsule(foot+lower,foot+upper,radius,mask,QueryTriggerInteraction.Ignore)
                ||Physics.CapsuleCast(prev+lower,prev+upper,radius,change.normalized,out _,change.magnitude,mask,QueryTriggerInteraction.Ignore))return false;
            prev=foot;
        }
        return actor.LandingClear(vaultEnd,radius);
    }
    bool StartEscape(District.Actor actor,Vector3 destination){
        if(jumper!=null||vaultRest>0||zone!=Zone.Street||cover!=null||followup!=0||exitCutscene>0||!firstExit)return false;
        var from=actor.Root.position;
        var delta=destination-from;delta.y=0;
        float distance=delta.magnitude;
        if(distance<1.28f||distance>38||actor.escapeRetry>currentTime)return false;
        actor.escapeRetry=currentTime+.24f;
        var body=actor.Root.GetComponent<CapsuleCollider>();
        if(!body||!body.enabled)return false;
        var dir=delta/distance;
        float r=body.radius;
        if(!Physics.CapsuleCast(from+Vector3.up*(r+.02f),from+Vector3.up*(body.height-r),r,dir,
            out var hit,Mathf.Min(1.95f,distance),1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore))return false;
        // A high wall needs a sideways exit only after normal steering has failed.
        bool high=hit.collider.bounds.max.y>from.y+SpringRise-.1f;
        if(high&&actor.blockedFor<.32f)return false;
        vaultStart=from;
        foreach(float angle in escapeAngles){
            if(high&&Mathf.Abs(angle)<80)continue;
            if(!high&&Mathf.Abs(angle)>30&&actor.blockedFor<.32f)break;
            Vector3 direction=Quaternion.Euler(0,angle,0)*dir;
            foreach(float span in escapeLengths){
                if(span>distance+1.4f&&Mathf.Abs(angle)<70)continue;
                var goal=from+direction*span;
                if(goal.z< -15.4f||goal.z>122.7f||Mathf.Abs(goal.x)>(goal.z<19.8f?12.7f:53.6f))continue;
                if(!WalkGrid.Floor(goal,out vaultEnd,r+.09f,body.height+.12f)||Mathf.Abs(vaultEnd.y-from.y)>.46f)continue;
                if(!StreetTree.AirClear(from,vaultEnd,r)||!ArcClear(actor,body))continue;
                jumper=actor;jumpStage=actor.ActualStage;jumpElapsed=0;
                leapDirection=direction;vaulting=true;
                actor.reservedLanding=vaultEnd;actor.blockedFor=0;
                return true;
            }
        }
        actor.escapeRetry=currentTime+.65f;
        return false;
    }
    bool VaultMotion(District.Actor actor)=>vaulting&&jumper==actor;
    void FinishVault(){
        if(!vaulting)return;
        jumper.Pose(vaultEnd,leapDirection,0);
        jumper.reservedLanding=null;
        vaultRest=1.75f;
        vaulting=false;
    }
}
}