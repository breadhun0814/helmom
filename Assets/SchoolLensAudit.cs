#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    // Walkable eye points only; never replace a clipped shot with a nearby one.
    IEnumerator SchoolLensAudit(){
        enabled=false;AudioListener.volume=0;QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        var folder=Path.Combine(Application.dataPath,"..","WalkSurvey");
        Directory.CreateDirectory(folder);
        ChangeStory(StoryStage.Confront);BeginFollowup(5);
        mother.Show(false);
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(body!=null)body.gameObject.SetActive(false);
        foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        foreach(var f in followWorld.Fixtures)if(f.Sliding)followWorld.SetDoor(f,true);
        followWorld.TickFixtures(1);Physics.SyncTransforms();
        eyes.enabled=true;eyes.fieldOfView=68;
        var rt=new RenderTexture(960,540,24);eyes.targetTexture=rt;
        var tex=new Texture2D(960,540,TextureFormat.RGB24,false);
        int captured=0,issues=0,blocked=0;
        using(var table=new StreamWriter(Path.Combine(folder,"audit.tsv"))){
            table.AutoFlush=true;table.WriteLine("view\tx\ty\tz\tluma\tdeviation\tclosest\tstatus");
            IEnumerator Shot(string name,Vector3 at,float angle,float tilt){
                at+=Vector3.up*1.535f;
                if(Physics.CheckCapsule(at-Vector3.up*1.2f,at,.235f,1<<8,QueryTriggerInteraction.Ignore)){
                    blocked++;
                    table.WriteLine(name+"\t"+at.x+"\t"+at.y+"\t"+at.z+"\t-\t-\t-\toccupied");yield break;
                }
                followWorld.ViewCampus(at);
                eyes.transform.SetPositionAndRotation(at,Quaternion.Euler(tilt,angle,0));
                yield return null;
                var prev=RenderTexture.active;
                eyes.Render();RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,960,540),0,0,false);tex.Apply(false);
                RenderTexture.active=prev;
                var pixels=tex.GetPixels32();double sum=0,sq=0;int num=0;
                for(int i=0;i<pixels.Length;i+=83){
                    var c=pixels[i];double q=c.r*.2126+c.g*.7152+c.b*.0722;
                    sum+=q;sq+=q*q;num++;
                }
                var mean=sum/num;var dev=System.Math.Sqrt(System.Math.Max(0,sq/num-mean*mean));
                float depth=Physics.Raycast(at,eyes.transform.forward,out var hit,100,1<<8)?hit.distance:100;
                bool issue=mean<16||mean>228||dev<6||depth<.17f;
                if(issue){issues++;Debug.Log("LENS CHECK "+name+" luma "+mean+" deviation "+dev+" nearest "+depth);}
                table.WriteLine(name+"\t"+at.x+"\t"+at.y+"\t"+at.z+"\t"+mean.ToString("F2")+"\t"+dev.ToString("F2")+"\t"+depth.ToString("F2")+"\t"+(issue?"review":"ok"));
                File.WriteAllBytes(Path.Combine(folder,name+".jpg"),tex.EncodeToJPG(87));captured++;
            }
            for(int f=0;f<4;f++){
                int rooms=f==3?10:5;
                for(int i=0;i<rooms;i++){
                    float x=-40+(i+.5f)*80/rooms;
                    bool twin=f==3||f==2&&i<=1;
                    string tag="F"+(f+1)+"R"+(i+1).ToString("00")+"-";
                    float d=twin?(f==3?2.84f:6.84f):0;
                    yield return Shot(tag+"entry",FollowupWorld.P(x-d,f,2.55f),0,1);
                    yield return Shot(tag+"door",FollowupWorld.P(x+d,f,5.16f),twin?-44:0,6);
                    yield return Shot(tag+"inside",FollowupWorld.P(x,f,twin?9:7.95f),twin?-90:0,4);
                    yield return Shot(tag+"reverse",FollowupWorld.P(x,f,twin?9:7.95f),twin?90:180,4);
                    foreach(int s in new[]{-1,1}){
                        float side=x+s*(f==3?2.87f:6.52f);
                        if(f==3&&s<0||f==0&&i==0||f==0&&i==1&&s>0||f==2&&i<2&&s<0||f==2&&i==2&&s>0||f==2&&i==3&&s>0){
                            yield return Shot(tag+(s<0?"aisleA":"aisleB"),FollowupWorld.P(x+s*1.25f,f,11.9f),180+s*53,11);
                        }
                        yield return Shot(tag+(s<0?"windowA":"windowB"),FollowupWorld.P(side,f,12.92f),180+s*51,9);
                        yield return Shot(tag+(s<0?"desksA":"desksB"),FollowupWorld.P(side,f,8.86f),-s*87,9);
                    }
                }
                for(int j=0;j<9;j++){
                    int x=(j-4)*9;
                    yield return Shot("H"+(f+1)+"-"+j,FollowupWorld.P(x,f,1.35f),j%2==0?78:-111,5);
                    yield return Shot("A"+(f+1)+"-"+j,FollowupWorld.P(x,f,-11.3f),j%2==0?40:-27,5);
                }
                for(int j=0;j<(f==0?5:1);j++)yield return Shot("C"+(f+1)+"-"+j,FollowupWorld.P(0,f,-17-j*5.73f),j%2==0?173:9,7);
                Debug.Log("LENS floor "+(f+1)+" captured "+captured+" skipped "+blocked+" flagged "+issues);
            }
            int route=0;
            foreach(var flight in followWorld.StairFlights){
                for(int i=1;i<flight.Count-1;i+=2){
                    var pos=flight[i];
                    var dir=(flight[Mathf.Min(i+1,flight.Count-2)]-flight[Mathf.Max(1,i-1)]).normalized;
                    yield return Shot("Stair"+route+"-"+i,pos,dir.z>0?0:180,-3);
                    yield return Shot("Back"+route+"-"+i,pos,dir.z>0?180:0,18);
                }
                route++;
            }
            foreach(int x in new[]{-43,-27,-20,-11,0,11,20,27,43})
                for(int i=0;i<5;i++){
                    int z=-23-i*10;
                    if(x==0&&i<3)continue;
                    yield return Shot("Y"+x+"-"+i,FollowupWorld.P(x,0,z),i%2==0?-x:180+x,-3);
                }
        }
        Debug.Log("LENS COMPLETE captured "+captured+" skipped "+blocked+" flagged "+issues);
        Application.Quit();
    }
}
}
#endif