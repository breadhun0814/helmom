using UnityEngine;

namespace Sightline {
public sealed partial class Chapter2 {
    readonly System.Random cityRandom=new System.Random();
    readonly string[] trackingTexts={
        "어디 가!!!","내 말을 안 듣는 거야?","찾았다.","도윤아, 거기서 딱 기다려.",
        "방금 어디로 갔는지 다 봤어.","전화는 왜 안 받아?","또 도망가려고?",
        "엄마가 데리러 갈게. 움직이지 마.","거기 있는 거 다 알아.","엄마랑 숨바꼭질하니?"
    };
    int textsLeft;
    bool drewTrackingText;
    string NextTrackingText(){
        if(textsLeft==0){
            // The previous draw is at index zero. Keep it out of the first draw.
            for(int i=trackingTexts.Length-1;i>0;i--){
                int j=cityRandom.Next(drewTrackingText&&i==trackingTexts.Length-1?1:0,i+1);
                (trackingTexts[i],trackingTexts[j])=(trackingTexts[j],trackingTexts[i]);
            }
            textsLeft=trackingTexts.Length;drewTrackingText=true;
        }
        return trackingTexts[--textsLeft];
    }

    District.Actor jumper;
    float jumpWait=3.1f,jumpElapsed;
    int jumpStage;
    const float Windup=.17f,Flight=1.20f,Recover=.20f;
    internal const float SpringRise=3f;
    Vector3 leapDirection;
    float leapPeak;
    Vector3 SpringTarget(District.Actor a,Vector3 waypoint){
        if(a!=jumper||jumpElapsed<Windup||jumpElapsed>Windup+Flight)return waypoint;
        return a.Root.position+leapDirection*1.35f;
    }
    bool CanReachDuringJump(District.Actor actor){
        if(jumper!=actor)return true;
        float t=Mathf.Clamp01((jumpElapsed-Windup)/Flight);
        float feet=actor.Root.position.y+4*t*(1-t)*SpringRise;
        return feet<=player.transform.position.y+1.26f;
    }
    float SpringPace(District.Actor a,float pace){
        if(a!=jumper)return pace;
        float u=Mathf.Clamp01((jumpElapsed-Windup)/Flight);
        return Mathf.Lerp(pace,leapPeak,4*u*(1-u));
    }
    void ResetStreetJump(){
        FinishVault();
        if(jumper!=null)jumper.Spring(0,0,0);
        jumper=null;jumpElapsed=0;jumpWait=cityRandom.Next(28,46)*.1f;
    }
    void TickStreetJump(float dt,bool active){
        vaultRest=Mathf.Max(0,vaultRest-dt);
        if(!active||followingExit||mode==Mode.Ending||zone!=Zone.Street||cover!=null||exitCutscene>0||followup!=0){
            if(jumper!=null)ResetStreetJump();
            return;
        }
        if(jumper==null){
            if((jumpWait-=dt)>0)return;
            jumpWait=.42f;
            int count=1+echoes.Length,first=cityRandom.Next(count);
            for(int n=0;n<count;n++){
                int i=(first+n)%count;
                var e=i==0?null:echoes[i-1];
                if(i==0?mode!=Mode.Chase:e==null||!e.active||e.insideBuilding>=0||!EchoSees(e))continue;
                var a=i==0?mother:e.actor;
                var p=a.Root.position;
                var to=player.transform.position-p;to.y=0;
                if(to.magnitude<10.35f||!CanSee(p,player.transform.position,PursuitSight))continue;
                bool longLeap=to.magnitude>=19f&&SeesRunway(a,to.normalized,24.25f);
                if(!longLeap&&!SeesRunway(a,to.normalized,13.1f))continue;
                leapPeak=longLeap?25.43f:11.45f;
                leapDirection=to.normalized;jumper=a;jumpStage=a.ActualStage;jumpElapsed=0;break;
            }
            if(jumper==null)return;
        }
        jumpElapsed+=dt;
        if(jumper.ActualStage!=jumpStage||jumpElapsed>=Windup+Flight+Recover){
            ResetStreetJump();jumpWait=cityRandom.Next(64,117)*.1f;return;
        }
        float t=Mathf.Clamp01((jumpElapsed-Windup)/Flight);
        float air=4*t*(1-t);
        float bend=jumpElapsed<Windup?Mathf.Sin(Mathf.PI*jumpElapsed/Windup):
            Mathf.Sin(Mathf.PI*Mathf.Sqrt(Mathf.Clamp01((jumpElapsed-Windup-Flight)/Recover)));
        float weight=Mathf.SmoothStep(0,1,Mathf.Min(jumpElapsed,Windup+Flight+Recover-jumpElapsed)/.13f);
        if(jumpElapsed>=Windup+Flight&&jumpElapsed-dt<Windup+Flight){
            if(jumper==mother)pathTime=0;
            else foreach(var e in echoes)if(e?.actor==jumper)e.path=0;
        }
        if(vaulting){
            var heading=Quaternion.RotateTowards(jumper.Root.rotation,Quaternion.LookRotation(leapDirection),dt*620f);
            jumper.Pose(ArcGround(t),heading*Vector3.forward,0);
        }
        jumper.Spring(weight,bend,air);
        if(jumpElapsed>=Windup+Flight&&jumpElapsed-dt<Windup+Flight)
            AudioSource.PlayClipAtPoint(step,jumper.Root.position,.96f*PauseMenu.EffectsVolume);
    }
    bool SeesRunway(District.Actor a,Vector3 dir,float runway=13.1f){
        var p=a.Root.position;
        var body=a.Root.GetComponent<CapsuleCollider>();
        if(!body||!body.enabled||Vector3.Dot(a.Root.forward,dir)<.88f)return false;
        var endPoint=p+dir*runway;
        if(endPoint.z< -15.35f||endPoint.z>122.5f||Mathf.Abs(endPoint.x)>(endPoint.z<19.8f?12.8f:53.6f))return false;
        if(!StreetTree.AirClear(p,p+dir*runway,body.radius))return false;
        int samples=Mathf.CeilToInt(runway/1.3f);
        for(int i=1;i<=samples;i++){
            if(!WalkGrid.Floor(p+dir*(runway*i/samples),out var end,body.radius,body.height)
               ||Mathf.Abs(end.y-p.y)>.25f)return false;
        }
        float radius=body.radius+.07f;
        Vector3 low=p+Vector3.up*(radius+.04f),high=p+Vector3.up*(body.height+SpringRise+.25f-radius);
        int mask=1<<District.ObstacleLayer;
        return !Physics.CheckCapsule(low,high,radius,mask,QueryTriggerInteraction.Ignore)
            &&!Physics.CapsuleCast(low,high,radius,dir,runway,mask,QueryTriggerInteraction.Ignore);
    }
}
internal sealed partial class Seojin4 {
    internal float springWeight,springBend,springAir;
    internal void Lift(float height)=>root.localPosition=Vector3.up*height;
    void SpringPose(){
        if(springWeight<=0||terror>=0)return;
        float flex=springBend,up=springAir;
        void Aim(int i,float x,float z=0){
            bones[i].localRotation=Quaternion.Slerp(bones[i].localRotation,Quaternion.Euler(x,0,z),springWeight);
        }
        bones[0].localPosition=Vector3.Lerp(bones[0].localPosition,rest[0]-Vector3.up*(.127f*flex),springWeight);
        Aim(0,10*up);Aim(1,6+16*flex+16*up);Aim(2,-3);Aim(4,-5-12*flex-20*up);
        for(int i=0;i<2;i++){
            int arm=5+6*i,leg=arm+3,sign=i==0?-1:1;
            Aim(arm,32*flex+(i==0?41:-105)*up,-sign*(12+9*up));
            Aim(arm+1,-24-(i==0?14:25)*up);Aim(arm+2,0);
            Aim(leg,-34*flex-(i==0?76:-15)*up);
            Aim(leg+1,68*flex+(i==0?66:48)*up);
            Aim(leg+2,-34*flex+(i==0?-4:21)*up);
        }
    }
}
}