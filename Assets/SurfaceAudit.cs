#if HELMOM_QA
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace Sightline {
public sealed partial class Chapter2 {
    void SurfacePairs(string path,Vector3 where,float radius){
        var grid=new Dictionary<(int,int,int),List<MeshRenderer>>();
        var counts=new Dictionary<string,int>();
        var all=FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        using var wr=new StreamWriter(path);
        if(path.EndsWith("roads.tsv"))File.WriteAllLines(path+".counts",all.Where(r=>r.enabled&&!r.transform.parent&&r.transform.childCount==0&&r.sharedMaterial&&r.GetComponent<MeshFilter>()&&r.GetComponent<MeshFilter>().sharedMesh.isReadable&&r.bounds.SqrDistance(where)<radius*radius).GroupBy(r=>r.name).OrderByDescending(g=>g.Count()).Select(g=>g.Count()+" "+g.Key));
        int seen=0,blank=0;
        foreach(var r in all){
            if(!r.enabled||r.forceRenderingOff||!r.gameObject.activeInHierarchy||r.bounds.SqrDistance(where)>radius*radius)continue;
            seen++;var t=r.transform;
            if(!r.sharedMaterial||r.sharedMaterial.name=="Default-Material")blank++;
            var mesh=r.GetComponent<MeshFilter>();
            if(!mesh||!mesh.sharedMesh||mesh.sharedMesh.vertexCount!=24)continue;
            var b=r.bounds;
            for(int a=0;a<3;a++)for(int side=-1;side<=1;side+=2){
                if(Mathf.Max(Mathf.Abs(t.right[a]),Mathf.Max(Mathf.Abs(t.up[a]),Mathf.Abs(t.forward[a])))<.999999f)continue;
                int u=(a+1)%3,v=(a+2)%3;
                if(b.size[u]*b.size[v]<.01f)continue;
                float h=b.center[a]+b.extents[a]*side;
                var id=(a,side,Mathf.RoundToInt(h*2000));
                if(!grid.TryGetValue(id,out var group))grid.Add(id,group=new List<MeshRenderer>());
                foreach(var q in group){
                    var box=q.bounds;
                    var intersection=Vector3.Min(b.max,box.max)-Vector3.Max(b.min,box.min);
                    float area=intersection[u]*intersection[v];
                    if(intersection[u]<.003f||intersection[v]<.003f||area<.008f)continue;
                    wr.WriteLine(area.ToString("F4")+"\t"+a+"\t"+side+"\t"+h+"\t"+q.name+"\t"+r.name+"\t"+box.center+"\t"+b.center+"\t"+(q.sharedMaterial==r.sharedMaterial));
                }
                group.Add(r);
            }
        }
        Debug.Log("SURFACE "+path+" total="+seen+" default="+blank);
    }
}
}
#endif