using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
internal static class BuildingConversations {
 static readonly string[] gallery={"미술관 직원  뒤쪽 유리문으로 나가면 바로 뒷길이야. 조심해서 가렴.","미술관 직원  어머, 너도 그림 그리니? 저녁 하늘 색을 참 잘 골랐네.","미술관 직원  누가 널 찾으러 왔었어. 일단 여기서 숨 좀 돌리자."};
 static Dictionary<int,List<string>> lines;
 internal static string Caption(int id,int turn){
  if(id==18)return gallery[Mathf.Abs(turn)%gallery.Length];
  if(lines==null){lines=new Dictionary<int,List<string>>();foreach(string row in Resources.Load<TextAsset>("BuildingDialogue").text.Split('\n')){var p=row.TrimEnd('\r').Split('|');if(p.Length!=3||!int.TryParse(p[0],out int key))continue;if(!lines.ContainsKey(key))lines[key]=new List<string>();lines[key].Add(p[1]+"  "+p[2]);}}
  return lines.TryGetValue(id,out var list)?list[Mathf.Abs(turn)%list.Count]:"직원  잠시 쉬었다 가도 괜찮아요.";
 }
}
public sealed partial class Chapter2 {
 readonly Dictionary<int,int> buildingTalks=new Dictionary<int,int>();
 void TalkBuilding(){buildingTalks.TryGetValue(currentBuilding,out int turn);buildingTalks[currentBuilding]=turn+1;string caption=BuildingConversations.Caption(currentBuilding,turn);Announce(caption,4);voice.Play(caption,CityDistrict.Buildings[currentBuilding].Staff?.Root,.2f);}
}
}
