using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    // The playground next to the academy is one level below the front street.
    // Stay beside the through route, away from the swing's posts and stair rail.
    static readonly Vector3 FriendSpot=new Vector3(4.97f,-1.37f,13.15f);
    static readonly Vector3 FriendStart=new Vector3(4.02f,-1.31f,17.01f);
    static Vector3 OnPlayground(Vector3 point){
        if(Physics.Raycast(point+Vector3.up*1.7f,Vector3.down,out var hit,3f,1<<9,QueryTriggerInteraction.Ignore))
            point.y=hit.point.y;
        return point;
    }
    void PlaceFriend(bool entering){
        if(entering){
            firstExit=false;motherLeftCar=false;pursued=false;mode=Mode.Watching;
            Go(Zone.Street,OnPlayground(FriendStart)+Vector3.up*.033f,166.2f);
        }
        mother.Show(false);
        minjae.Sit(false);
        minjae.Pose(OnPlayground(FriendSpot),player.transform.position-FriendSpot,0);
        minjae.Show(true);minjae.Animate();
    }
    bool AtMeeting=>storyStage==StoryStage.Walk||storyStage==StoryStage.WalkTalk||storyStage==StoryStage.AcademyApproach;
    float friendLook;
    void OrientFriend(float dt){
        if(!AtMeeting||zone!=Zone.Street)return;
        var towards=player.transform.position-minjae.Root.position;
        towards.y=0;
        if(towards.sqrMagnitude<.04f||towards.sqrMagnitude>36)return;
        var target=Quaternion.LookRotation(towards);
        if(Quaternion.Angle(target,minjae.Root.rotation)>2)
            minjae.Root.rotation=Quaternion.RotateTowards(minjae.Root.rotation,target,265f*dt);
        if(storyStage!=StoryStage.WalkTalk||friendLook<=0)return;
        if(Mathf.Abs(Input.GetAxisRaw("Mouse X"))+Mathf.Abs(Input.GetAxisRaw("Mouse Y"))>.18f){
            friendLook=0;return;
        }
        var focus=minjae.FaceFocus-Vector3.up*.116f-eyes.transform.position;
        float wanted=Mathf.Atan2(focus.x,focus.z)*Mathf.Rad2Deg;
        float tilt=-Mathf.Atan2(focus.y,towards.magnitude)*Mathf.Rad2Deg;
        float weight=1f-Mathf.Exp(-9f*dt);
        yaw=aimYaw=yaw+Mathf.Clamp(Mathf.DeltaAngle(yaw,wanted)*weight,-277*dt,277*dt);
        pitch=aimPitch=Mathf.Lerp(pitch,Mathf.Clamp(tilt,-12,16),weight);
        friendLook-=dt;
    }
    void ResumeMeeting(){
        if(!AtMeeting)return;
        float gap=FlatDistance(player.transform.position,FriendSpot);
        if(gap<.754f||storyStage==StoryStage.WalkTalk&&gap>1.89f){
            var at=OnPlayground(FriendSpot+new Vector3(-.472f,0,1.269f));
            Go(Zone.Street,at+Vector3.up*.038f,159.596f);
        }
        PlaceFriend(false);
        if(storyStage==StoryStage.WalkTalk)friendLook=.8f;
    }
}
}