using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    float arrivalClock=-1;
    bool latchPlayed;
    static readonly Vector3 ArrivalEnd=new Vector3(-7.36f,.01f,-7.171f);
    void ArrivalStart(){
        ChangeStory(StoryStage.Confront);
        arrivalClock=0;latchPlayed=false;
        mother.Show(false);mother.Consultation(false);District.DriverDoor(0);
        storyInputDelay=2.42f;
    }
    void ArrivalStep(float dt){
        if(storyStage!=StoryStage.Confront||arrivalClock<0)return;
        arrivalClock+=dt;
        float t=arrivalClock;
        if(!latchPlayed&&t>=.31f){
            latchPlayed=true;
            AudioSource.PlayClipAtPoint(carDoor,Car,.76f*PauseMenu.EffectsVolume);
        }
        float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.325f,.94f,t));
        District.DriverDoor(58*open);
        if(t<.86f)return;
        mother.Show(true);mother.Consultation(true);
        var a=new Vector3(-7.696f,.012f,-8.866f);
        var b=new Vector3(-6.758f,.012f,-8.606f);
        var c=new Vector3(-6.822f,.012f,-7.948f);
        float walk=Mathf.InverseLerp(.86f,2.506f,t);
        Vector3 Path(float u){
            if(u<.373f)return Vector3.Lerp(a,b,u/.373f);
            if(u<.614f)return Vector3.Lerp(b,c,(u-.373f)/.241f);
            return Vector3.Lerp(c,ArrivalEnd,Mathf.SmoothStep(0,1,(u-.614f)/.386f));
        }
        var p=Path(walk);
        var forward=Path(walk+.063f)-Path(walk-.061f);
        var look=Vector3.Slerp(forward.normalized,(player.transform.position-p).normalized,Mathf.InverseLerp(.57f,.969f,walk));
        mother.Pose(p,look,0);
        mother.SchoolStride(Vector3.Distance(Path(walk-dt/1.646f),p),dt);
        if(walk>=1)arrivalClock=-1;
    }
}
}
