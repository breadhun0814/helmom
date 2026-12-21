using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
internal static class WalkGrid {
 internal static bool Floor(Vector3 at,out Vector3 p,float radius=.29f,float height=1.62f){p=at;if(!Physics.Raycast(at+Vector3.up*3,Vector3.down,out var hit,6,1<<9,QueryTriggerInteraction.Ignore)||hit.normal.y<.85f)return false;p.y=hit.point.y;return !Physics.CheckCapsule(p+Vector3.up*(radius+.03f),p+Vector3.up*(height-radius),radius,1<<8,QueryTriggerInteraction.Ignore);}
 internal static bool Link(Vector3 a,Vector3 b,float radius=.29f,float height=1.62f){if(Mathf.Abs(a.y-b.y)>.34f)return false;Vector3 d=b-a;return d.sqrMagnitude<.00001f||!Physics.CapsuleCast(a+Vector3.up*(radius+.03f),a+Vector3.up*(height-radius),radius,d.normalized,out _,d.magnitude,1<<8,QueryTriggerInteraction.Ignore);}
 internal static List<Vector3> Find(Vector3 start,Vector3 goal,int limit=7000,float radius=.29f,float height=1.62f){
  float cell=Flat(start,goal)<8f?.305f:.65f;var points=new Dictionary<Vector2Int,Vector3>();var costs=new Dictionary<Vector2Int,float>();var parents=new Dictionary<Vector2Int,Vector2Int>();var closed=new HashSet<Vector2Int>();var open=new List<Vector2Int>();Vector2Int zero=Vector2Int.zero;points[zero]=start;costs[zero]=0;open.Add(zero);Vector2Int best=zero;float nearest=Flat(start,goal);
  float minX=Mathf.Min(start.x,goal.x)-12,maxX=Mathf.Max(start.x,goal.x)+12,minZ=Mathf.Min(start.z,goal.z)-12,maxZ=Mathf.Max(start.z,goal.z)+12;
  while(open.Count>0&&closed.Count<limit){int pick=0;float rank=float.PositiveInfinity;for(int i=0;i<open.Count;i++){float score=costs[open[i]]+Flat(points[open[i]],goal);if(score<rank){rank=score;pick=i;}}var key=open[pick];open.RemoveAt(pick);if(!closed.Add(key))continue;var p=points[key];float remaining=Flat(p,goal);if(remaining<nearest){nearest=remaining;best=key;}if(remaining<.8f&&Link(p,goal,radius,height)){points[new Vector2Int(int.MaxValue,0)]=goal;parents[new Vector2Int(int.MaxValue,0)]=key;best=new Vector2Int(int.MaxValue,0);break;}
   for(int dx=-1;dx<=1;dx++)for(int dz=-1;dz<=1;dz++){if(dx==0&&dz==0)continue;var n=key+new Vector2Int(dx,dz);if(closed.Contains(n))continue;var at=start+new Vector3(n.x*cell,0,n.y*cell);if(at.x<minX||at.x>maxX||at.z<minZ||at.z>maxZ)continue;if(!points.TryGetValue(n,out var q)){if(!Floor(at,out q,radius,height)){closed.Add(n);continue;}points[n]=q;}if(!Link(p,q,radius,height))continue;float distance=costs[key]+Vector3.Distance(p,q);if(costs.TryGetValue(n,out float old)&&distance>=old)continue;costs[n]=distance;parents[n]=key;open.Add(n);}
  }
  var path=new List<Vector3>();while(best!=zero&&parents.ContainsKey(best)){path.Add(points[best]);best=parents[best];}path.Reverse();return path;
 }
 internal static float Flat(Vector3 a,Vector3 b)=>new Vector2(a.x-b.x,a.z-b.z).magnitude;
}
}



