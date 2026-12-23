using UnityEngine;
using static Sightline.Chapter2;
namespace Sightline {
internal static class RearAccess {
    internal const int Academy=22;
    // Facade sign as seen looking through the main entrance (+Z for the shops).
    internal static int Side(int site)=>site switch {
        4 or 5 or 7 or 10 or 13 or 20=>1,
        6 or 9 or 19 or 21=>-1,
        _=>0
    };
    internal sealed class Route {
        internal int id;
        internal Vector3 inner, normal, wall, outward, landing, departure;
        internal Vector3 Approach=>inner-normal*1.11f;
        internal string label;
        internal bool ready;
        internal string Direction=>normal.x<-.5f?"왼쪽":normal.x>.5f?"오른쪽":"뒤쪽";
        internal Transform door;
        internal float open;
        internal Route(int index,float x,float z,float dx,float dz,float offset){
            id=index;
            normal=Vector3.forward;
            if(index<=3||index==15)offset=.54f;
            inner=id==Academy?Point(115.315f,4.798f):Point(CityDistrict.Buildings[id].Inside.x+offset,7.275f);
            label=id==Academy?"은하 수학 학원":CityDistrict.Buildings[id].Name;
            int side=Side(index);
            if(side!=0){
                normal=Vector3.right*side;
                float aisle=index switch{4=>5.64f,5=>.01f,6=>-5.68f,7=>4.63f,9=>-5.66f,10=>4.05f,13=>5.31f,20=>1.893f,_=>4.49f};
                inner=Point(CityDistrict.Buildings[id].Inside.x+side*7.68f,aisle);
            }
            outward=new Vector3(dx,0,dz);
            wall=Point(x,z,index<=10||index==14||index==16||index>=18&&index<22?-1.4f:0);
        }
        // Face into the alley when the opposite wall is too close for a running start.
        Vector3 ClearDirection(){
            float best=-1;
            Vector3 chosen=outward;
            // The eastern storefront faces a low park rail outside the walk grid. Follow the sidewalk.
            foreach(int angle in id==16?new[]{90,-90,75,-75,55,-55,0}:new[]{0,30,-30,55,-55,75,-75,90,-90}){
                var dir=Quaternion.Euler(0,angle,0)*outward;
                var last=landing;
                int n=0;
                while(n<12){
                    var p=landing+dir*((n+1)*.45f);
                    if(!Within(p)||!WalkGrid.Floor(p,out var floor,.34f,1.76f)||!WalkGrid.Link(last,floor))break;
                    last=floor;n++;
                }
                float score=n-Mathf.Abs(id==16?90-Mathf.Abs(angle):angle)*.025f;
                if(score>best){best=score;chosen=dir;}
                if(n==12)break;
            }
            return chosen;
        }
        internal bool Resolve(){
            Vector3 side=Vector3.Cross(Vector3.up,outward);
            for(int k=0;k<=12;k++){
                float slide=((k+1)/2)*.53f*(k%2==0?1:-1);
                if((id==13||id==Academy||id==14)&&Mathf.Abs(slide)>1.1f)break;
                if(id!=13&&Side(id)!=0&&Mathf.Abs(slide)>CityDistrict.Buildings[id].Footprint.height*.5f-1.35f)break;
                Vector3 at=wall+side*slide;
                if(!WalkGrid.Floor(at+outward*1.27f,out var a,.37f,1.76f))continue;
                if(!WalkGrid.Floor(at+outward*.58f,out var b,.29f,1.68f)||!WalkGrid.Link(a,b))continue;
                if(!WalkGrid.Floor(at+outward*2.19f,out var c,.31f,1.69f)||!WalkGrid.Link(a,c))continue;
                if(Mathf.Abs(a.y-wall.y)>.25f||!Within(a)||!Within(c))continue;
                bool free=true;
                foreach(float s in new[]{-.66f,0,.66f}){
                    var eye=at+side*s+Vector3.up*1.15f;
                    if(!Physics.Raycast(eye+outward*.68f,-outward,out var hit,1.18f,1<<8,QueryTriggerInteraction.Ignore)||Mathf.Abs(hit.distance-.68f)>.27f)free=false;
                }
                if(!free)continue;
                wall=at;wall.y=b.y;landing=a;departure=ClearDirection();ready=true;return true;
            }
            return false;
        }
    }
    static bool Within(Vector3 at)=>Mathf.Abs(at.x)<(at.z<19.8f?12.91f:53.9f)&&at.z> -15.55f&&at.z<122.9f;
    internal static Route[] routes;
    internal static void Build(){
        routes=new Route[Academy+1];
        void Add(int i,float x,float z,float dx=0,float dz=1,float offset=1.47f){
            int side=Side(i);
            if(side!=0&&i!=13){
                var rect=CityDistrict.Buildings[i].Footprint;
                x=side<0?rect.xMin:rect.xMax;
                z=rect.center.y+.24f;
                dx=side;dz=0;
            }
            var r=routes[i]=new Route(i,x,z,dx,dz,offset);
            if(!r.Resolve())Debug.LogWarning("Rear site not clear "+i);
        }
        Add(0,14.05f,32.1f);Add(1,-14.45f,31.5f);
        Add(2,15.2f,43.55f);Add(3,-15,44.275f);
        Add(4,-37,58.1f);Add(5,37,57.25f,0,1,.547f);Add(6,-38,87.5f);Add(7,38,83.15f);
        Add(8,-38,112,0,1,.29f);Add(9,37,112);Add(10,13,76);
        Add(13,2.85f,.05f,1,0);Add(14,-.14f,13.925f,0,1,.547f);
        Add(15,-13.25f,-6.28f,1,0);Add(16,12.25f,15.55f,-1,0);
        Add(17,-11.31f,-16,0,1,.547f);Add(18,38,39.3f,0,1,-1.69f);
        Add(19,-37,67.35f);Add(20,37,66.05f);Add(21,37,93.05f);
        Add(Academy,-10.65f,-1.25f);
        foreach(var route in routes)if(route!=null&&route.ready)RearDoorModel.Exterior(route);
        RearDoorModel.Inside(routes[Academy]);
    }
}
}