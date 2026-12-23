#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator LandingAudit(string folder){
        ChangeStory(StoryStage.Pursuit);
        Go(Zone.Street,new Vector3(0,-1.37f,62),0);
        firstExit=true;cover=null;exitCutscene=0;
        mother.Show(true);ResetEchoes();
        var dice=new System.Random(2240);
        int done=0,contacts=0,jumps=0,returns=0,stalled=0;
        using var log=new StreamWriter(Path.Combine(folder,"landings.tsv"));
        log.WriteLine("case\tstage\tx\tz\tgx\tgz\tvault\tcontact\tdelta\tfinalX\tfinalZ");
        for(int j=0;j<320;j++){
            int stage=j%2==0?0:4;
            float r=stage==0?.32f:.89f,h=stage==0?1.75f:4.9f;
            Vector3 from=default,aim=default;
            bool clear=false;
            for(int probe=0;probe<80&&!clear;probe++){
                float Range(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)dice.NextDouble());
                int side=dice.Next(2)==0?1:-1;
                float w=Range(r+.24f,r+1.8f);
                float z=Range(32,45.8f);
                Vector3 dir;
                switch(j/2%5){
                    case 0:from=Point(side*Range(3,23),47.4f-w);dir=Vector3.forward;break;
                    case 1:from=Point(side*Range(3,23),47.4f+w);dir=Vector3.back;break;
                    case 2:from=Point(side*(25-w),z);dir=Vector3.right*side;break;
                    case 3:from=Point(side*(25+w),z);dir=Vector3.left*side;break;
                    default:from=Point(9.75f+w,Range(10,15));dir=Vector3.left;break;
                }
                aim=from+Quaternion.Euler(0,Range(-23,23),0)*dir*Range(3.7f,8.8f);
                clear=WalkGrid.Floor(from,out from,r,h)&&WalkGrid.Floor(aim,out aim,.31f,1.67f);
            }
            if(!clear)continue;
            bool focus=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-focus-land")>=0;
            if(focus&&j!=16&&j!=89)continue;
            done++;
            player.enabled=false;player.transform.position=aim+Vector3.up*.04f;player.enabled=true;
            ResetStreetJump();mother.Mutation(0);mother.Pose(from,aim-from,0);mother.Mutation(stage);
            routes.BodySize(mother.ActualStage);pathTime=0;mother.escapeRetry=0;
            mother.blockedFor=0;vaultRest=0;jumpWait=25;mode=Mode.Chase;unseenTime=0;lastSeen=aim;
            trackingTarget=aim;trackingTime=10;graceTime=8;
            Physics.SyncTransforms();
            bool vault=false,contact=false;
            var body=mother.Root.GetComponent<CapsuleCollider>();
            float dt=new[]{1/30f,1/60f,1/90f}[j%3];
            int ticks=0;
            for(;ticks*dt<(focus?13:7);ticks++){
                currentTime+=dt;TickStreetJump(dt,true);
                MoveMother(aim,dt);mother.Pursuit(true);mother.Animate();
                if(vaulting){
                    vault=true;
                    var center=mother.Root.position+body.center;
                    float y=body.height/2-body.radius;
                    if(Physics.CheckCapsule(center-Vector3.up*y,center+Vector3.up*y,body.radius-.002f,1<<8,QueryTriggerInteraction.Ignore))contact=true;
                }
                if(focus&&ticks%30==0)Debug.Log($"FOCUS {j} frame={ticks} at={mother.Root.position} step={motherStep} vault={vaulting} cooldown={vaultRest} visible={SeesPlayer(aim)}");
                if(ticks%9==0){
                    var p=mother.Root.position;
                    eyes.transform.SetPositionAndRotation(p+new Vector3(4.6f,2.38f,3.4f),Quaternion.LookRotation(new Vector3(-4.6f,-.45f,-3.4f)));
                    eyes.Render();yield return null;
                }
                if(!vaulting&&FlatDistance(aim,mother.Root.position)<1.2f)break;
            }
            if(vault)jumps++;
            if(contact)contacts++;
            if(FlatDistance(aim,mother.Root.position)<1.25f)returns++;
            float travel=FlatDistance(from,mother.Root.position);
            if(travel<.48f)stalled++;
            log.WriteLine($"{j}\t{stage}\t{from.x:F3}\t{from.z:F3}\t{aim.x:F3}\t{aim.z:F3}\t{vault}\t{contact}\t{travel:F3}\t{mother.Root.position.x:F3}\t{mother.Root.position.z:F3}");
            if(j%10==0){log.Flush();Debug.Log($"LAND {done} jump={jumps} contact={contacts} stationary={stalled}");}
        }
        Debug.Log($"LAND COMPLETE {done} jump={jumps} contact={contacts} stationary={stalled} near={returns}");
        Application.Quit();
    }
}
}
#endif