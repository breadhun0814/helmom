using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    District.Actor otherOfficer;
    void FollowShot(){
        var world=followWorld;
        var desk=world.Locker;
        void Face(Vector3 p){
            var v=p-player.transform.position;
            float a=Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg;
            aimYaw=yaw+Mathf.DeltaAngle(yaw,a);aimPitch=0;
        }
        if(followup==4){
            if(followBeat==3)Face(world.Friend.Root.position);
            if(followBeat==5)Face(world.Teacher.Root.position);
            if(followBeat>=8){
                var entry=FollowupWorld.P(-38,3,4.91f);
                mother.Show(true);mother.Pose(entry,player.transform.position-entry,0);
                Face(entry);
            }
        }
        if(followup==6){
            world.Teacher.Pose(desk+new Vector3(-1.27f,.02f,-.87f),new Vector3(1,0,-.4f),0);
            world.Teacher.Show(true);
            if(followBeat>=4)Face(world.Teacher.Root.position);
        }
        if(followup==7||followup==8){
            if(otherOfficer==null||otherOfficer.Root==null){
                otherOfficer=District.Person("경찰관",world.Yard+Vector3.right*1.3f,new Color(.12f,.19f,.3f),1);
                otherOfficer.Root.SetParent(world.School.transform,true);
            }
            otherOfficer.Show(true);world.Officer.Show(true);
            if(followup==7){
                otherOfficer.Pose(world.Yard+new Vector3(1.31f,0,1.59f),Vector3.left,0);otherOfficer.Animate();
                if(followBeat==1)Face(mother.Root.position);
                if(followBeat==2)Face(world.Teacher.Root.position);
                if(followBeat==3)Face(world.Uncle.Root.position);
            }else if(followBeat==0){
                mother.Show(true);mother.Pose(world.Yard+Vector3.forward*2,Vector3.back,0);
                PlaceFollowPlayer(world.Yard+new Vector3(6.3f,0,-4.81f),-51);
                for(int i=0;i<2;i++){
                    var child=world.People[world.People.Count-2+i];
                    child.Pose(world.Yard+new Vector3(4.5f+1.1f*i,0,-2.1f),new Vector3(-1,0,.34f),0);
                }
            }else if(followBeat==5){
                foreach(var a in new[]{mother,otherOfficer,world.Officer})a.Show(false);
                world.Uncle.Root.SetParent(world.School.transform,true);
                world.Uncle.Show(true);world.Teacher.Show(true);
                var aisle=FollowupWorld.P(-16,0,8.95f);
                world.Teacher.Pose(aisle+new Vector3(.61f,.02f,0),Vector3.back,0);
                world.Uncle.Pose(aisle+new Vector3(-.61f,.02f,0),Vector3.back,0);
                PlaceFollowPlayer(aisle+new Vector3(0,0,-2.07f),0);hud.Transition();
            }
        }
    }
    void Escort(float dt){
        var end=followWorld.Yard+new Vector3(-8,0,-15);
        var next=Vector3.MoveTowards(mother.Root.position,end,dt*1.15f);
        var heading=(end-next).normalized;
        if(heading.sqrMagnitude<.01f)heading=Vector3.back;
        mother.Pose(next,heading,1);
        followWorld.Officer.Pose(next+Vector3.right*.97f,heading,1);
        otherOfficer.Pose(next-Vector3.right*.97f,heading,1);otherOfficer.Animate();
        var d=next-player.transform.position;
        if(d.sqrMagnitude>1)aimYaw=Mathf.MoveTowardsAngle(aimYaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,dt*12);
    }
}
}