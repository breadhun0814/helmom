using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    int[] campusLoot;
    int campusTaken;
    readonly List<GameObject> campusPickups=new List<GameObject>();
    static readonly int[] campusKinds={0,1,5,3,0,5,1,3,0,1,5,3};
    void ScatterLoot(){
        campusTaken=0;
        campusLoot=new int[campusKinds.Length];
        for(int f=0;f<4;f++){
            var options=new List<int>();
            for(int i=-9;i<=9;i++){
                var p=FollowupWorld.P(i*4,f,1.35f);
                if(WalkGrid.Floor(p,out var floor,.45f)&&Mathf.Abs(p.y-floor.y)<.15f)options.Add(i);
            }
            for(int j=0;j<3;j++){
                if(options.Count==0){campusLoot[f*3+j]=99;continue;}
                int x=options[Random.Range(0,options.Count)];
                campusLoot[f*3+j]=x;options.RemoveAll(t=>Mathf.Abs(x-t)<3);
            }
        }
        PlaceLoot();
    }
    void RestoreCampusLoot(SavePoint s){
        if(s.CampusLoot==null||s.CampusLoot.Length!=campusKinds.Length){ScatterLoot();return;}
        campusLoot=s.CampusLoot;campusTaken=s.CampusTaken;PlaceLoot();
    }
    void PlaceLoot(){
        for(int i=0;i<campusKinds.Length;i++){
            int kind=campusKinds[i];
            if(campusPickups.Count<=i){
                var item=new GameObject(SupplyNames[kind]);item.transform.SetParent(followWorld.School.transform,false);
                KitModels.Make(kind==5?6:kind,item.transform,Vector3.zero,1.68f);
                var lamp=item.AddComponent<Light>();lamp.range=1.15f;lamp.intensity=.64f;lamp.color=new Color(.39f,.91f,.85f);
                campusPickups.Add(item);
            }
            var g=campusPickups[i];g.transform.position=FollowupWorld.P(campusLoot[i]*4,i/3,1.35f)+Vector3.up*.08f;
            g.SetActive(Mathf.Abs(campusLoot[i])<=9&&(campusTaken&(1<<i))==0);
        }
    }
    void PickupCampus(Vector3 p){
        for(int i=0;i<campusPickups.Count;i++){
            var g=campusPickups[i];if(!g.activeSelf||Vector3.Distance(p,g.transform.position)>1.07f||supplies[campusKinds[i]]>=9)continue;
            if(Physics.Linecast(p+Vector3.up,g.transform.position+Vector3.up*.2f,1<<8))continue;
            Give(campusKinds[i]);campusTaken|=1<<i;g.SetActive(false);
        }
    }
}
}