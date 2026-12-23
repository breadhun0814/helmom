#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator CampusSweep(){
        enabled=false;AudioListener.volume=0;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
        string[] args=System.Environment.GetCommandLineArgs();
        int param=System.Array.IndexOf(args,"-sweep-min");
        int seconds=param<0?300:60*int.Parse(args[param+1]);
        bool seams=System.Array.IndexOf(args,"-seams")>=0;
        var folder=Path.Combine(Application.dataPath,"..",seams?"Seams":"Sweep");
        Directory.CreateDirectory(folder);
        ChangeStory(StoryStage.Confront);BeginFollowup(5);
        mother.Show(false);
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(body)body.gameObject.SetActive(false);
        foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        var w=followWorld;
        bool accessible=System.Array.IndexOf(args,"-accessible")>=0;
        bool compare=System.Array.IndexOf(args,"-compare-rooms")>=0;
        long initial=0,filtered=0;
        w.PlaneAudit(true);
        var places=new List<Vector3>(w.Nodes);
        if(accessible)foreach(var key in schoolKeys)key.SetActive(false);
        foreach(var flight in w.StairFlights)places.AddRange(flight);
        for(int f=0;f<4;f++)for(int x=-40;x<=40;x+=3)
            foreach(float z in new[]{-11f,-4f,2.5f,5.6f,8.5f,12.1f})places.Add(FollowupWorld.P(x,f,z));
        for(int x=-47;x<49;x+=4)for(int z=-65;z<=-16;z+=4)places.Add(FollowupWorld.P(x,0,z));
        if(seams){
            places.Clear();
            for(int f=0;f<4;f++){
                foreach(float z in new[]{-18.9f,-18f,-17.4f,-16.5f,-15.9f,-14.5f,-13f})
                    places.Add(FollowupWorld.P(0,f,z));
                foreach(float x in new[]{-37f,-33f,-25f,-18f,-14f,9f,13f,14f,17f,29f,36f})
                    places.Add(FollowupWorld.P(x,f,-11));
                foreach(float x in new[]{-38f,-26f,-15f,0f,14f,26f,35f})
                    places.Add(FollowupWorld.P(x,f,1.3f));
            }
            foreach(int sign in new[]{-1,1})for(float x=8;x<=52;x+=2)
                foreach(float z in new[]{-15f,-17f,-19f,-20.5f})places.Add(FollowupWorld.P(x*sign,0,z));
            foreach(var flight in w.StairFlights)places.AddRange(flight);
            for(int z=-19;z>=-43;z--)places.Add(FollowupWorld.P(0,0,z));
        }
        var rng=new System.Random(405);
        for(int i=places.Count-1;i>0;i--){int j=rng.Next(i+1);var a=places[i];places[i]=places[j];places[j]=a;}
        eyes.enabled=false;eyes.fieldOfView=68;
        var rt=new RenderTexture(800,450,24);eyes.targetTexture=rt;
        var tex=new Texture2D(800,450,TextureFormat.RGB24,false);
        float near=eyes.nearClipPlane;
        Color32[] Frame(float n){
            eyes.nearClipPlane=n;
            var prev=RenderTexture.active;
            eyes.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,800,450),0,0,false);
            RenderTexture.active=prev;
            return tex.GetPixels32();
        }
        if(System.Array.IndexOf(args,"-light-lab")>=0){
            Debug.Log("LIGHT setup "+QualitySettings.shadowProjection+" cascades "+QualitySettings.shadowCascades+" quality "+QualitySettings.shadows);
            var original=QualitySettings.shadowProjection;
            var shadows=QualitySettings.shadows;
            var decals=new List<Renderer>();
            foreach(var r in w.School.GetComponentsInChildren<MeshRenderer>())if(r.name=="복도 유리창 투과광")decals.Add(r);
            float defaultDist=QualitySettings.shadowDistance;
            int defaultSplits=QualitySettings.shadowCascades;
            for(int pass=0;pass<9;pass++){
                QualitySettings.shadowDistance=pass==5?36:pass==6?43:defaultDist;
                QualitySettings.shadowCascades=pass==7?4:defaultSplits;
                if(pass==8)QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
                QualitySettings.shadowProjection=pass==1?ShadowProjection.StableFit:pass==2?ShadowProjection.CloseFit:original;
                QualitySettings.shadows=pass==3?ShadowQuality.Disable:shadows;
                foreach(var r in decals)r.enabled=pass!=4;
                int idx=0;
                foreach(var sample in new[]{(1815.12f,.93f,-11.88f,111,8),(1815.12f,1.53f,-11.88f,156,19),(1815.12f,5.13f,-11.88f,195,19),(1809.72f,.93f,-48.6f,126,8),(1743.84f,1.53f,-18.36f,191,45),(1800f,8.13f,-17.82f,90,-3)}){
                    var pos=new Vector3(sample.Item1,sample.Item2,sample.Item3);
                    w.ViewCampus(pos);
                    eyes.transform.SetPositionAndRotation(pos,Quaternion.Euler(sample.Item5,sample.Item4,0));yield return null;
                    Frame(near);var one=Frame(near);var two=Frame(near*1.014f);
                    int diff=0;
                    for(int j=0;j<one.Length;j++)if(System.Math.Abs(one[j].r-two[j].r)+System.Math.Abs(one[j].g-two[j].g)+System.Math.Abs(one[j].b-two[j].b)>=58)diff++;
                    Debug.Log("LIGHT "+pass+" pose "+idx+" diff "+diff);
                    File.WriteAllBytes(Path.Combine(folder,"light"+pass+"-"+idx+".jpg"),tex.EncodeToJPG(95));idx++;
                }
            }
            Application.Quit();yield break;
        }
        int done=0,worst=0,skip=0;
        var timer=System.Diagnostics.Stopwatch.StartNew();
        using(var table=new StreamWriter(Path.Combine(folder,"depth.tsv"))){
            table.AutoFlush=true;table.WriteLine("view\tx\ty\tz\tyaw\ttilt\tchanged\ttile\tpeak");
            for(int i=0;timer.Elapsed.TotalSeconds<seconds;i++){
                int pass=i/places.Count;
                if(i%places.Count==0){
                    foreach(var f in w.Fixtures)if(f.Sliding)w.SetDoor(f,pass%2==1);
                    w.TickFixtures(1);Physics.SyncTransforms();
                    if(pass==1)w.PlaneAudit(true);
                }
                var at=places[i%places.Count]+Vector3.up*(pass%3==2?.93f:1.53f);
                if(accessible){
                    var bottom=places[i%places.Count]+Vector3.up*.36f;
                    if(Physics.CheckCapsule(bottom,at,.283f,1<<8,QueryTriggerInteraction.Ignore)||
                       !Physics.Raycast(bottom,Vector3.down,1.1f,AirMask,QueryTriggerInteraction.Ignore)){
                        skip++;continue;
                    }
                }else if(Physics.CheckSphere(at,.235f,1<<8,QueryTriggerInteraction.Ignore)){skip++;continue;}
                float yawAngle=(pass*45+i%places.Count*17)%360;
                float tilt=(pass%4)*11-14;
                if(seams){
                    if(Mathf.Abs(at.x-1800)<.01f&&at.z> -21&&at.z< -16){
                        yawAngle=90+(pass%9-4)*11;
                        tilt=(pass%5)*8-19;
                    }else if(at.z< -15&&at.z> -22&&at.y<2){
                        tilt=12+(pass%5)*11;
                    }
                    if(i%places.Count==0){
                        var fixedSpot=new Vector3(1800,8.13f,-17.82f);
                        eyes.transform.SetPositionAndRotation(fixedSpot,Quaternion.Euler(-3,90,0));
                        var one=Frame(near);var two=Frame(near*1.014f);int drift=0;
                        for(int j=0;j<one.Length;j++)if(System.Math.Abs(one[j].r-two[j].r)+System.Math.Abs(one[j].g-two[j].g)+System.Math.Abs(one[j].b-two[j].b)>=58)drift++;
                        Debug.Log("SEAM central "+pass+" changed "+drift);
                    }
                }
                eyes.transform.SetPositionAndRotation(at,Quaternion.Euler(tilt,yawAngle,0));
                yield return null;
                Color32[] a,b;
                if(compare){
                    Color32[] Bench(bool all){
                        w.ViewCampus(at,all);
                        long start=timer.ElapsedTicks;
                        var pixels=Frame(near);
                        if(all)initial+=timer.ElapsedTicks-start;else filtered+=timer.ElapsedTicks-start;
                        return pixels;
                    }
                    if((done&1)==0){a=Bench(true);b=Bench(false);}else{b=Bench(false);a=Bench(true);}
                    if(done%500==499)Debug.Log("COMPARE "+(done+1)+" original "+(1000.0*initial/(done+1)/System.Diagnostics.Stopwatch.Frequency)+" filtered "+(1000.0*filtered/(done+1)/System.Diagnostics.Stopwatch.Frequency));
                }else{w.ViewCampus(at);a=Frame(near);b=Frame(near*(accessible?1.014f:1.31f));}
                int changed=0,peak=0,cell=0;var tiles=new int[160];
                for(int k=0;k<a.Length;k++){
                    if(System.Math.Abs(a[k].r-b[k].r)+System.Math.Abs(a[k].g-b[k].g)+System.Math.Abs(a[k].b-b[k].b)<58)continue;
                    int id=k%800/50+(k/800/45)*16;
                    changed++;if(++tiles[id]>peak){peak=tiles[id];cell=id;}
                }
                table.WriteLine(i+"\t"+at.x+"\t"+at.y+"\t"+at.z+"\t"+yawAngle+"\t"+tilt+"\t"+changed+"\t"+cell+"\t"+peak);
                if(changed>worst||peak>100||done%300==0){
                    worst=System.Math.Max(changed,worst);
                    string stem=Path.Combine(folder,i.ToString());
                    File.WriteAllBytes(stem+"b.jpg",tex.EncodeToJPG(93));
                    tex.SetPixels32(a);
                    File.WriteAllBytes(stem+"a.jpg",tex.EncodeToJPG(93));
                }
                if(++done%500==0)Debug.Log("SWEEP "+done+" pass "+pass+" max "+worst+" elapsed "+timer.Elapsed.TotalSeconds);
            }
        }
        Debug.Log("SWEEP COMPLETE "+done+" occupied "+skip+" worst "+worst);
        Application.Quit();
    }
}
}
#endif