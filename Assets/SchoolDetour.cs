using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    float detourCooldown;
    // Resolve the short final leg around desks and stall partitions. Never jump
    // floors or cross walls. Long distances still use the school's stair graph.
    static bool ClearStep(Vector3 from,Vector3 to){
        var delta=to-from;
        return delta.sqrMagnitude<.0001f||!Physics.CapsuleCast(from+Vector3.up*.32f,from+Vector3.up*1.31f,.27f,delta.normalized,delta.magnitude,1<<8);
    }
    static readonly Vector2Int[] Around={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left,
        new Vector2Int(1,1),new Vector2Int(-1,1),new Vector2Int(-1,-1),new Vector2Int(1,-1)};
    bool TryDetour(Vector3 from,Vector3 end,bool final){
        if(detourCooldown>0||Mathf.Abs(from.y-end.y)>.20f||Vector3.Distance(from,end)>16)return false;
        detourCooldown=.38f;
        const float step=.36f;
        var previous=new Dictionary<Vector2Int,Vector2Int>();
        var cost=new Dictionary<Vector2Int,float>();
        var open=new SortedSet<(float rank,int order,int x,int z)>();
        var visited=new HashSet<Vector2Int>();
        int serial=0;
        Vector3 PointAt(Vector2Int k)=>from+new Vector3(k.x*step,0,k.y*step);
        open.Add((0,0,0,0));cost[Vector2Int.zero]=0;
        while(open.Count>0&&visited.Count<740){
            var top=open.Min;open.Remove(top);
            var k=new Vector2Int(top.x,top.z);
            if(!visited.Add(k))continue;
            var p=PointAt(k);var distance=Vector3.Distance(p,end);
            if(distance<(final?.61f:.22f)||distance<4&&ClearStep(p,end)){
                var path=new List<Vector3>();
                if(distance>=(final?.61f:.22f))path.Add(end);
                while(k!=Vector2Int.zero){path.Add(PointAt(k));k=previous[k];}
                path.Reverse();
                if(path.Count==0)return false;
                int next=schoolPathIndex+1;
                if(!final&&next<schoolPath.Count)path.AddRange(schoolPath.GetRange(next,schoolPath.Count-next));
                schoolPath=path;schoolPathIndex=0;schoolPathTime=.45f;
                return true;
            }
            foreach(var move in Around){
                var q=k+move;if(visited.Contains(q))continue;
                var pos=PointAt(q);
                float price=cost[k]+(move.sqrMagnitude==2?step*1.4142f:step);
                if(cost.TryGetValue(q,out float current)&&current<=price)continue;
                if(!ClearStep(p,pos))continue;
                if(!Physics.Raycast(pos+Vector3.up*.27f,Vector3.down,out var floor,.53f,1<<9)||Mathf.Abs(floor.point.y-from.y)>.12f)continue;
                cost[q]=price;previous[q]=k;
                open.Add((price+Vector3.Distance(pos,end)*1.075f,++serial,q.x,q.y));
            }
        }
        return false;
    }
}
}