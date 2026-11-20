using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
internal static class BuildingConversations {
 static Dictionary<int,List<string>> lines;
 internal static string Caption(int id,int turn){
  if(lines==null){lines=new Dictionary<int,List<string>>();foreach(string row in Resources.Load<TextAsset>("BuildingDialogue").text.Split('\n')){var p=row.TrimEnd('\r').Split('|');if(p.Length!=3||!int.TryParse(p[0],out int key))continue;if(!lines.ContainsKey(key))lines[key]=new List<string>();lines[key].Add(p[1]+"  "+p[2]);}}
  return lines.TryGetValue(id,out var list)?list[Mathf.Abs(turn)%list.Count]:"직원  잠시 쉬었다 가도 괜찮아요.";
 }
}
public sealed partial class Chapter2 {
 readonly Dictionary<int,int> buildingTalks=new Dictionary<int,int>();
 void TalkBuilding(){buildingTalks.TryGetValue(currentBuilding,out int turn);buildingTalks[currentBuilding]=turn+1;string caption=BuildingConversations.Caption(currentBuilding,turn);Announce(caption,4);voice.Play(caption,CityDistrict.Buildings[currentBuilding].Staff?.Root,.2f);}
}
}
