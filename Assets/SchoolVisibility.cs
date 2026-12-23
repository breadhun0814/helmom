using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal sealed partial class FollowupWorld {
    // Restrict only furniture inside the enclosed classroom bays. Keep all shells, shafts,
    // doors, lighting, actors, triggers and physics alive independently of view selection.
    readonly List<MeshRenderer>[] furnishings={
        new List<MeshRenderer>(),new List<MeshRenderer>(),new List<MeshRenderer>(),new List<MeshRenderer>()};
    int renderFloors=15;
    void IndexSchoolRooms(){
        int total=0;
        foreach(Transform t in School.transform){
            if(!t.gameObject.activeSelf)continue;
            var r=t.GetComponent<MeshRenderer>();
            if(!r||!r.enabled||r.forceRenderingOff||t.GetComponent<TextMesh>())continue;
            var box=r.bounds;
            if(box.min.z<4.45f*SchoolScale||box.max.z>13.62f*SchoolScale||
               box.min.x<SchoolX-39.75f*SchoolScale||box.max.x>SchoolX+39.75f*SchoolScale)continue;
            int f=Mathf.FloorToInt((box.min.y+.01f)/FloorHeight);
            if(f<0||f>3||box.max.y>f*FloorHeight+3.08f)continue;
            furnishings[f].Add(r);total++;
        }
        Debug.Log("CAMPUS interior pieces "+total);
    }
    internal void ViewCampus(Vector3 eye,bool full=false){
        int mask=15;
        if(!full&&Mathf.Abs(eye.x-SchoolX)<49*SchoolScale&&eye.z>-43*SchoolScale&&eye.z<13.8f*SchoolScale&&eye.y>.2f&&eye.y<14.3f){
            int floor=Mathf.Clamp(Mathf.FloorToInt(eye.y/FloorHeight),0,3);
            mask=1<<floor;
            if(eye.y-floor*FloorHeight<.74f&&floor>0)mask|=1<<(floor-1);
            if(eye.y-floor*FloorHeight>2.85f&&floor<3)mask|=1<<(floor+1);
        }
        if(mask==renderFloors)return;
        for(int f=0;f<4;f++){
            int bit=1<<f;
            if(((mask^renderFloors)&bit)==0)continue;
            bool off=(mask&bit)==0;
            foreach(var r in furnishings[f])if(r)r.forceRenderingOff=off;
        }
        renderFloors=mask;
    }
}
}