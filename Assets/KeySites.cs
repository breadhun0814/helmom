using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
internal static class KeySites {
 internal const int PerGroup=5,Total=32;
 static readonly int[] rooms={0,1,2,3,10,4,6,8,19,21,5,7,9,18,20};
 static readonly int[] extraRooms={11,12,13,14,15,16,17};
 static readonly Vector3[] near={new Vector3(-4.8f,-1.4f,16.7f),new Vector3(0,-1.37f,23.6f),new Vector3(0,-1.37f,34.5f),new Vector3(0,-1.37f,44.1f),new Vector3(8.65f,-1.35f,43.5f)};
 static readonly Vector3[] far={new Vector3(0,-1.37f,56),new Vector3(-25,-1.37f,72),new Vector3(25,-1.37f,88),new Vector3(0,-1.37f,104),new Vector3(-25,-1.37f,112)};
 internal static int Building(int id)=>id>=5&&id<20?rooms[id-5]:id>=25&&id<Total?extraRooms[id-25]:-1;
 internal static Vector3 Anchor(int id){int b=Building(id);return b==11||b==12?Chapter2.AcademyDoor:b>=0?CityDistrict.Buildings[b].Entrance:id<5?near[id]:far[id-20];}
 internal static bool Valid(int[] ids){if(ids==null||ids.Length!=5)return false;for(int i=0;i<5;i++){if(ids[i]<0||ids[i]>=Total)return false;for(int j=0;j<i;j++)if(ids[i]==ids[j])return false;}return true;}
 internal static int[] Roll(int[] previous){
  bool had=Valid(previous);var pool=new List<int>();for(int id=0;id<Total;id++){bool used=false;if(had)foreach(int old in previous)used|=id==old;if(!used)pool.Add(id);}
  for(int attempt=0;attempt<5000;attempt++){
   for(int i=pool.Count-1;i>0;i--){int j=Random.Range(0,i+1);int swap=pool[i];pool[i]=pool[j];pool[j]=swap;}
   int desiredInside=Random.Range(2,6);var chosen=new List<int>();int inside=0;float low=float.PositiveInfinity,high=float.NegativeInfinity;
   foreach(int id in pool){bool room=Building(id)>=0;if(room&&inside>=desiredInside||!room&&chosen.Count-inside>=5-desiredInside)continue;var anchor=Anchor(id);bool spaced=true;foreach(int other in chosen)if(WalkGrid.Flat(anchor,Anchor(other))<22){spaced=false;break;}if(!spaced)continue;chosen.Add(id);if(room)inside++;low=Mathf.Min(low,anchor.z);high=Mathf.Max(high,anchor.z);if(chosen.Count==5)break;}
   if(chosen.Count==5&&high-low>=40)return chosen.ToArray();
  }throw new System.InvalidOperationException("No widely distributed city key layout");
 }
 internal static Vector3 Position(int id){int b=Building(id);if(b<0){var p=Anchor(id);for(int ring=0;ring<8;ring++)for(int d=0;d<8;d++){float a=d*Mathf.PI/4;if(WalkGrid.Floor(p+new Vector3(Mathf.Cos(a)*ring*.25f,0,Mathf.Sin(a)*ring*.25f),out var q,.4f))return q;}throw new System.InvalidOperationException("Unsafe outdoor key "+id);}
  return RoomPoint(b);
 }
 internal static Vector3 RoomPoint(int b,int variant=0){
  if(b==11||b==12){
    var point=b==11?new Vector3(120.63f,.03f,3.39f):new Vector3(108.4f,.03f,3.42f);
    for(int i=0;i<6;i++){
        var p=point+Vector3.left*(i*.49f);
        if(WalkGrid.Floor(p,out var floor,.39f))return floor;
    }
    throw new System.InvalidOperationException("No academy aisle clearance "+b);
  }
  int active=CityDistrict.ActiveIndex;try{CityDistrict.Activate(b);Physics.SyncTransforms();var start=CityDistrict.Buildings[b].Inside;var queue=new Queue<Vector2Int>();var seen=new HashSet<Vector2Int>();var points=new Dictionary<Vector2Int,Vector3>();var available=new List<Vector3>();queue.Enqueue(Vector2Int.zero);seen.Add(Vector2Int.zero);if(!WalkGrid.Floor(start,out start,.4f))throw new System.InvalidOperationException("Blocked building entrance "+b);points[Vector2Int.zero]=start;
   while(queue.Count>0){var k=queue.Dequeue();var p=points[k];if(WalkGrid.Flat(p,start)>3)available.Add(p);foreach(var d in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right}){var n=k+d;if(seen.Contains(n)||Mathf.Abs(n.x)>11||n.y< -1||n.y>14)continue;seen.Add(n);if(WalkGrid.Floor(start+new Vector3(n.x*.6f,0,n.y*.6f),out var q,.4f)&&WalkGrid.Link(p,q,.4f)){points[n]=q;queue.Enqueue(n);}}}
   if(available.Count==0)throw new System.InvalidOperationException("No reachable interior key "+b);available.Sort((a,c)=>WalkGrid.Flat(c,start).CompareTo(WalkGrid.Flat(a,start)));return available[(b*13+variant*19)%Mathf.Min(available.Count,24)];
  }finally{CityDistrict.Activate(active);Physics.SyncTransforms();}
 }
 internal static string Hint(int id){int b=Building(id);return b==11?"은하 수학학원 · 2강의실":b==12?"은하 수학학원 · 자습실":b>=0?CityDistrict.Buildings[b].Name+" 내부":id<5?new[]{"서쪽 경사로 위","단지 남쪽 광장","단지 놀이터","단지 북쪽 길","103동 뒤편"}[id]:new[]{"마트와 사무실 사이","도서관 동쪽 길","약국 서쪽 길","북쪽 운동장 앞","세탁소 후문 동쪽"}[id-20];}
}
}



