using UnityEngine;
using System.Collections.Generic;

namespace Sightline {
public sealed partial class Chapter2 {
    bool motherInside,followingExit,doorWarned;
    float doorDelay,doorTravel,indoorRefresh;
    Vector3 emerge,escapeHeading;
    List<Vector3> roomPath;
    int roomIndex;
    int PursuitSite => zone==Zone.AcademyHall||zone==Zone.Classroom?RearAccess.Academy:
        zone==Zone.CityInterior&&currentBuilding>=0?currentBuilding:-1;
    Vector3 FrontAt(int site)=>site==RearAccess.Academy||CityDistrict.Buildings[site].FromHall?AcademyDoor:CityDistrict.Buildings[site].Entrance;
    Vector3 EntryAt(int site)=>zone==Zone.Classroom?Interiors.RearDoor:site==RearAccess.Academy?Interiors.HallExit:CityDistrict.Buildings[site].Inside;
    bool TooBigForDoors=>(keyRun?.Count??0)>=4;
    void ExcludeGiants(){
        if(!TooBigForDoors)return;
        if(motherInside&&PursuitSite>=0){
            var door=FrontAt(PursuitSite);
            var dest=door;
            bool placed=false;
            for(int ring=0;ring<7&&!placed;ring++)for(int k=0;k<16;k++){
                var guess=door+Quaternion.Euler(0,k*22.5f,0)*Vector3.back*(2.4f+ring*.9f);
                if(guess.z< -15||guess.z<19.8f&&Mathf.Abs(guess.x)>12.6f)continue;
                if(!WalkGrid.Floor(guess,out var free,.88f,4.86f)||!SpawnClear(free)||!CanSee(free,door,9))continue;
                dest=free;placed=true;break;
            }
            mother.Pose(dest,door-dest,0);mother.Show(true);
            ClearBuildingHunt();pathTime=0;lastSeen=door;mode=Mode.Search;
        }
        foreach(var e in echoes)if(e!=null&&e.insideBuilding>=0){
            e.active=false;e.actor.Show(false);e.insideBuilding=-1;
        }
    }
    void ClearBuildingHunt(){
        motherInside=followingExit=doorWarned=false;
        doorDelay=doorTravel=indoorRefresh=0;roomPath=null;
    }
    void OnDoorChange(Zone next,Vector3 pos){
        if(!firstExit||storyStage!=StoryStage.Pursuit||followup!=0||next==zone)return;
        doorDelay=0;doorWarned=false;roomPath=null;pathTime=0;
        if(!motherInside)return;
        int site=PursuitSite;
        if(site<0)return;
        // The interior unloads on departure. Account for the route to the same door before emerging.
        var route=RearAccess.routes[site];
        bool rear=next==Zone.Street&&route!=null&&route.ready&&FlatDistance(pos,route.landing)<.35f;
        Vector3 goal=rear?route.Approach:EntryAt(site);
        var at=mother.Root.position;
        float distance=0;
        foreach(var point in WalkGrid.Find(at,goal,3500,.275f,1.62f)){
            distance+=FlatDistance(at,point);at=point;
        }
        doorTravel=.85f+(distance+FlatDistance(at,goal))/3.85f;
        emerge=next==Zone.Street?pos:FrontAt(site);
        escapeHeading=rear?route.departure:Vector3.back;
        followingExit=true;motherInside=false;
        mother.Show(false);roomPath=null;pathTime=0;
    }
    bool WaitAtDoor(float dt){
        if(!followingExit)return false;
        doorTravel-=dt;
        if(doorTravel>0)return true;
        if(!WalkGrid.Floor(emerge,out var p,.275f,1.62f))p=emerge;
        mother.Pose(p,escapeHeading,0);mother.Show(true);followingExit=false;
        pathTime=0;lastSeen=p+escapeHeading*3;searchTime=0;mode=Mode.Search;
        return true;
    }
    void InsidePursuit(float dt,Vector3 target){
        int site=PursuitSite;
        if(quickRetry&&zone==Zone.AcademyHall&&currentTime<12f)return;
        if(site<0||storyStage!=StoryStage.Pursuit){MoveMother(outsideLast,dt);return;}
        if(WaitAtDoor(dt))return;
        if(TooBigForDoors){
            ExcludeGiants();
            MoveMother(FrontAt(site),dt);
            return;
        }
        Vector3 at=mother.Root.position;
        if(!motherInside){
            Vector3 door=FrontAt(site);
            if(FlatDistance(at,door)>1.65f||!CanSee(at,door,1.7f)){
                if(lureTime>0){MoveMother(outsideLast,dt);return;}
                if(FlatDistance(at,door)<9&&mother.ActualStage<4){
                    if(!RoomStep(at,door,dt))return;
                }else{
                    routes.Guide(at,door,ref motherStep,ref pathTime,dt);
                }
                mother.MoveToward(motherStep,4.6f,dt);return;
            }
            if(!doorWarned){
                doorWarned=true;Announce("정문에서 문 여는 소리가 난다. 엄마가 들어온다!",2);
                AudioSource.PlayClipAtPoint(step,EntryAt(site),.75f*PauseMenu.EffectsVolume);
            }
            doorDelay+=dt;
            if(doorDelay<1.65f)return;
            var inside=EntryAt(site);
            if(zone==Zone.CityInterior)inside.z=-7.06f;
            if(!WalkGrid.Floor(inside,out var feet,.275f,1.62f))feet=EntryAt(site);
            mother.Mutation(0);mother.Pose(feet,target-feet,0);
            motherInside=true;mode=Mode.Chase;pathTime=0;roomPath=null;indoorRefresh=0;
            graceTime=Mathf.Max(1.45f,graceTime);
            return;
        }
        if(graceTime<=0&&CanSee(at,target,1.18f)){End(Result.Caught);return;}
        if(FlatDistance(at,target)<.9f)return;
        if(!RoomStep(at,target,dt))return;
        mother.MoveToward(motherStep,3.85f,dt);
        motherStepTime-=dt;
        if(motherStepTime<=0&&FlatDistance(at,mother.Root.position)>.005f){
            motherSteps.PlayOneShot(step,.85f);motherStepTime=.33f;
        }
    }
    bool RoomStep(Vector3 at,Vector3 target,float dt){
        if(Mathf.Abs(target.y-at.y)<.2f)target.y=at.y;
        indoorRefresh-=dt;
        if(WalkGrid.Link(at,target,.273f,1.62f)){
            roomPath=null;motherStep=target;
        }else{
            if(indoorRefresh<=0||roomPath==null){
                indoorRefresh=.54f;roomIndex=0;
                roomPath=WalkGrid.Find(at,target,3200,.31f,1.62f);
            }
            while(roomIndex<roomPath.Count&&FlatDistance(at,roomPath[roomIndex])<.018f)roomIndex++;
            if(roomIndex>=roomPath.Count)return false;
            motherStep=roomPath[roomIndex];
        }
        return true;
    }
}
}