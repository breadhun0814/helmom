#if HELMOM_QA
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
namespace Sightline {
internal sealed partial class FollowupWorld {
    internal void PlaneAudit(bool nested=false){
        var planes=new Dictionary<(int,int,int),List<Renderer>>();
        var counts=new Dictionary<string,(int n,float area,string example)>();
        int total=0;
        foreach(Transform t in School.GetComponentsInChildren<Transform>()){
            if(!nested&&t.parent!=School.transform)continue;
            var rend=t.GetComponent<MeshRenderer>();
            if(!rend||!rend.enabled||!t.gameObject.activeInHierarchy)continue;
            total++;
            var mesh=t.GetComponent<MeshFilter>();
            if(!mesh||mesh.sharedMesh==null||!mesh.sharedMesh.name.StartsWith("Cube")||(Quaternion.Angle(t.rotation,Quaternion.identity)>.1f&&!nested))continue;
            if(nested&&(Mathf.Abs(Vector3.Dot(t.up,Vector3.up))<.99999f||Mathf.Max(Mathf.Abs(t.forward.x),Mathf.Abs(t.forward.z))<.99999f))continue;
            for(int axis=0;axis<3;axis++)foreach(int sign in new[]{1,-1}){
                var box=rend.bounds;
                int u=(axis+1)%3,v=(axis+2)%3;
                if(box.size[u]*box.size[v]<.018f)continue;
                float pos=box.center[axis]+sign*box.extents[axis];
                var id=(axis,sign,Mathf.RoundToInt(pos*1000));
                if(!planes.TryGetValue(id,out var list))planes[id]=list=new List<Renderer>();
                foreach(var other in list){
                    var r=other.bounds;
                    float width=Mathf.Min(box.max[u],r.max[u])-Mathf.Max(box.min[u],r.min[u]);
                    float depth=Mathf.Min(box.max[v],r.max[v])-Mathf.Max(box.min[v],r.min[v]);
                    if(width<.005f||depth<.005f||width*depth<.015f)continue;
                    string key=other.name+" / "+rend.name+" axis="+axis;
                    counts.TryGetValue(key,out var prev);
                    counts[key]=(prev.n+1,prev.area+width*depth,box.center+" "+r.center);
                }
                list.Add(rend);
            }
        }
        Debug.Log("PLANES renderers "+total+" types "+counts.Count);
        foreach(var row in counts.OrderByDescending(k=>k.Value.area).Take(60))Debug.Log("OVERLAP "+row.Value.area.ToString("F2")+" "+row.Value.n+" "+row.Key+" "+row.Value.example);
    }
}
}
#endif