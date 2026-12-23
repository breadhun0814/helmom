#if HELMOM_QA
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
namespace Sightline {
internal sealed partial class SchoolMillwork {
    struct Panel {
        internal Vector3 lo,hi;
        internal Vector2[] face;
        internal string name;
    }
    static Dictionary<(int,int,int),List<Panel>> sections=new Dictionary<(int,int,int),List<Panel>>();
    static Dictionary<string,(float area,int hits,Vector3 first)> risks=new Dictionary<string,(float,int,Vector3)>();
    static int inspected;
    static float IntersectArea(Vector2[] left,Vector2[] right){
        float Turn(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        var verts=new List<Vector2>(left);
        float handed=Mathf.Sign(Turn(right[1]-right[0],right[2]-right[0]));
        for(int e=0;e<4&&verts.Count>2;e++){
            var o=right[e];var dir=right[(e+1)%4]-o;
            var outPts=new List<Vector2>();
            Vector2 prev=verts[verts.Count-1];
            float dp=handed*Turn(dir,prev-o);
            foreach(var next in verts){
                float dn=handed*Turn(dir,next-o);
                if((dp<0)!=(dn<0))outPts.Add(Vector2.Lerp(prev,next,dp/(dp-dn)));
                if(dn>=0)outPts.Add(next);
                prev=next;dp=dn;
            }
            verts=outPts;
        }
        float area=0;
        for(int j=2;j<verts.Count;j++)area+=Turn(verts[j-1]-verts[0],verts[j]-verts[0]);
        return Mathf.Abs(area)*.5f;
    }
    void AuditPanelFaces(string name){
        if(origin.x<1710||origin.x>1900)return;
        for(int i=0;i<triangles.Count-5;i+=3){
            int start=triangles[i];
            if(triangles[i+3]!=start||start+3>=n.Count)continue;
            i+=3;
            var normal=n[start];
            int axis=Mathf.Abs(normal.x)>.99999f?0:Mathf.Abs(normal.y)>.99999f?1:Mathf.Abs(normal.z)>.99999f?2:-1;
            if(axis<0)continue;
            var lo=v[start];var hi=lo;
            for(int k=1;k<4;k++){lo=Vector3.Min(lo,v[start+k]);hi=Vector3.Max(hi,v[start+k]);}
            int u=(axis+1)%3,w=(axis+2)%3;
            if((hi[u]-lo[u])*(hi[w]-lo[w])<.003f)continue;
            if((hi-lo)[axis]>.0002f)continue;
            lo+=origin;hi+=origin;
            int sign=normal[axis]>0?1:-1;
            var key=(axis,sign,Mathf.RoundToInt(lo[axis]*2000));
            if(!sections.TryGetValue(key,out var list))sections[key]=list=new List<Panel>();
            var face=new Vector2[4];
            for(int j=0;j<4;j++){
                var world=v[start+j]+origin;
                face[j]=new Vector2(world[u],world[w]);
            }
            inspected++;
            foreach(var other in list){
                float a=Mathf.Min(other.hi[u],hi[u])-Mathf.Max(other.lo[u],lo[u]);
                float b=Mathf.Min(other.hi[w],hi[w])-Mathf.Max(other.lo[w],lo[w]);
                if(a<=0||b<=0||a*b<.003f)continue;
                float area=IntersectArea(face,other.face);
                if(area<.003f)continue;
                string pair=name+" / "+other.name+" "+axis+" "+sign;
                risks.TryGetValue(pair,out var prev);
                risks[pair]=(prev.area+area,prev.hits+1,prev.hits==0?Vector3.Max(lo,other.lo):prev.first);
            }
            list.Add(new Panel{lo=lo,hi=hi,face=face,name=name});
        }
    }
    internal static void PanelReport(){
        Debug.Log("JOINERY inspected "+inspected+" groups "+risks.Count);
        foreach(var row in risks.OrderByDescending(r=>r.Value.area).Take(35))
            Debug.Log("JOIN "+row.Value.area.ToString("F3")+" x"+row.Value.hits+" "+row.Key+" "+row.Value.first);
        sections.Clear();risks.Clear();inspected=0;
    }
}
}
#endif