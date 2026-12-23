using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    static bool IsBin(District.Cover spot)=>spot!=null&&spot.Bin;
    readonly Vector3[] patrolGoals=new Vector3[6];
    readonly float[] patrolTimes=new float[6];
    Vector3 SearchElsewhere(Vector3 old,int slot,float dt){
        float remaining=patrolTimes[slot]-=dt;
        if(remaining>0&&FlatDistance(patrolGoals[slot],old)>1.4f)return patrolGoals[slot];
        // Choose a reachable street in the direction away from the hiding place.
        Vector3 away=old-cover.Entry;away.y=0;
        if(away.sqrMagnitude<.1f)away=Vector3.forward;
        away.Normalize();
        float best=-1;
        Vector3 chosen=old;
        for(int n=0;n<16;n++){
            float angle=(n%2==0?1:-1)*((n+1)/2)*22.5f+slot*9;
            Vector3 dir=Quaternion.Euler(0,angle,0)*away;
            float clear=0;Vector3 p=old;
            for(int k=1;k<=30;k++){
                Vector3 trial=old+dir*(k*.65f);
                if(trial.z< -15||trial.z>119||Mathf.Abs(trial.x)>(trial.z<20?12.6f:53.5f)||
                   !WalkGrid.Floor(trial,out var next,.36f)||!WalkGrid.Link(p,next,.36f))break;
                p=next;clear=k*.65f;
            }
            float distance=FlatDistance(p,cover.Entry);
            float score=clear+Mathf.Min(20,distance)*.92f;
            if(clear>1&&distance>Mathf.Min(12,FlatDistance(old,cover.Entry))&&score>best){best=score;chosen=p;}
        }
        if(best<0)chosen=FlatDistance(cover.Entry,AcademyDoor)>16?AcademyDoor:CityDistrict.Buildings[1].Entrance;
        patrolTimes[slot]=6.5f;
        return patrolGoals[slot]=chosen;
    }
}
}