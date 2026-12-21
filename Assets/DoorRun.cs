#if HELMOM_QA
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator DoorRun(){
        ChangeStory(StoryStage.Confront);enabled=false;
        var fp=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(fp!=null)fp.gameObject.SetActive(false);
        foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))canvas.enabled=false;
        Time.captureFramerate=50;Application.targetFrameRate=50;
        var folder=Path.Combine(Application.dataPath,"..","Preview","Doors");
        Directory.CreateDirectory(folder);
        int count=0,failed=0;
        bool laneAudit=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-paving")>=0;
        if(laneAudit)folder=Directory.CreateDirectory(Path.Combine(Application.dataPath,"..","Preview","Paving")).FullName;
        IEnumerator Pair(string label,Vector3 center,float yaw){
            var forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            var right=Quaternion.Euler(0,yaw,0)*Vector3.right;
            var leaves=new List<SlidingLeaf>();
            foreach(var leaf in FindObjectsByType<SlidingLeaf>(FindObjectsSortMode.None)){
                if((leaf.ClosedPoint-center).sqrMagnitude<.43f)leaves.Add(leaf);
            }
            if(leaves.Count==0){failed++;Debug.Log("MISSING "+label);yield break;}
            center=leaves[0].ClosedPoint;
            foreach(float pace in new[]{1.62f,6.35f})foreach(int offset in new[]{-1,0,1}){
                int frames=Mathf.CeilToInt(2.81f/(pace*.02f));
                float open=1,closed=0;
                int snap=0;
                string obstruction=null;
                for(int k=-84;k<frames*2+88;k++){
                    float d=.37f+Mathf.Clamp(Mathf.Abs(frames-k)*pace*.02f,0,2.81f);
                    var pos=center-forward*d+right*(offset*.30f*d)+Vector3.up*1.526f;
                    if(laneAudit&&d>.43f&&k>=0&&k<=frames && obstruction==null){
                        var low=pos-Vector3.up*1.201f;
                        var hit=Physics.OverlapCapsule(low,pos,.244f,1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore);
                        if(hit.Length>0)obstruction=hit[0].name;
                    }
                    eyes.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(center+Vector3.up*1.316f-pos));
                    yield return null;
                    if(k==frames)foreach(var leaf in leaves)open=Mathf.Min(open,leaf.Fraction);
                    if(k==frames*2+86)foreach(var leaf in leaves)closed=Mathf.Max(closed,leaf.Fraction);
                    if(pace<2&&(k==0||k==frames-24)){
                        var rt=RenderTexture.GetTemporary(720,405,24);
                        var old=RenderTexture.active;eyes.targetTexture=rt;eyes.Render();RenderTexture.active=rt;
                        var copy=new Texture2D(720,405,TextureFormat.RGB24,false);
                        copy.ReadPixels(new Rect(0,0,720,405),0,0);copy.Apply();
                        File.WriteAllBytes(Path.Combine(folder,label+"_"+(offset+1)+"_"+(snap++)+".jpg"),copy.EncodeToJPG(94));
                        Destroy(copy);eyes.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
                    }
                }
                if(obstruction!=null)Debug.Log("OBSTRUCTION "+label+" "+offset+" "+obstruction);
                bool ok=obstruction==null&&open>=.93f&&closed<.012f;
                if(!ok)failed++;count++;
                Debug.Log((ok?"PANEL PASS ":"PANEL FAIL ")+label+" lane "+offset+" speed "+pace+" opened="+open+" shut="+closed);
            }
        }
        if(laneAudit){
            foreach(int i in new[]{6,7,19,20,21,4,5,8,9,18}){
                var building=CityDistrict.Buildings[i];
                yield return Pair("Front"+i,building.Entrance,0);
            }
            Debug.Log("PAVING COMPLETE "+count+" FAILED "+failed);Application.Quit();yield break;
        }
        yield return Pair("Academy",new Vector3(-9,0,-5.025f),0);
        yield return Pair("Snack",new Vector3(7.18f,0,-7.56f),0);
        yield return Pair("Lesson",new Vector3(103.1f,0,-5.36f),180);
        yield return Pair("Hall",new Vector3(112,0,4.9f),0);
        yield return Pair("Lobby",new Vector3(114.2f,0,-4.85f),180);
        yield return Pair("Food",new Vector3(143.4f,0,-4.01f),180);
        foreach(var site in CityDistrict.Buildings){
            if(site.FromHall)continue;
            int id=site.SiteIndex;
            float yaw=id switch{0 or 2 or 16=>90,1 or 3 or 15=>270,17=>180,_=>0};
            CityDistrict.Activate(-1);
            yield return Pair("Front"+id,site.Entrance,yaw);
            currentBuilding=id;Go(Zone.CityInterior,site.Inside,180);
            yield return Pair("Inside"+id,new Vector3(site.Inside.x,0,-7.47f),180);
        }
        Debug.Log("PANEL COMPLETE "+count+" FAILED "+failed);Application.Quit();
    }
}
}
#endif