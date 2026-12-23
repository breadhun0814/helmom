#if HELMOM_QA
using System.Collections;
using System.IO;
using UnityEngine;
using Clock=System.Diagnostics.Stopwatch;
namespace Sightline {
public sealed partial class Chapter2 {
 IEnumerator MotionAudit(string folder,string[] args){
    int Arg(string label,int fallback){int i=System.Array.IndexOf(args,label);return i<0?fallback:int.Parse(args[i+1]);}
    int height=Arg("-pixels",720),width=height*16/9;
    int loops=Arg("-laps",3),samples=Arg("-samples",220);
    var target=new RenderTexture(width,height,24);
    var probe=new Texture2D(1,1,TextureFormat.RGB24,false);
    eyes.enabled=false;eyes.targetTexture=target;eyes.fieldOfView=68;
    Application.targetFrameRate=Arg("-rate",24);
    Go(Zone.Street,AcademyDoor,0);
    var last=RenderTexture.active;
    using(var log=new StreamWriter(Path.Combine(folder,Arg("-campusonly",0)==1?(System.Array.IndexOf(args,"-loose")>=0?"loose.tsv":"compact.tsv"):"motion.tsv"))){
        log.WriteLine("route\tlap\tindex\tms\tinterval\tgc");
        IEnumerator Track(string label,Vector3 a,Vector3 b,float yaw,float sweep){
            yield return null;
            for(int lap=0;lap<loops;lap++){
                for(int i=-12;i<samples;i++){
                    float u=Mathf.Max(i,0)/(samples-1f);
                    var at=Vector3.Lerp(a,b,u);
                    var start=Clock.GetTimestamp();
                    if(followWorld!=null&&a.x>1600)followWorld.ViewCampus(at);
                    eyes.transform.SetPositionAndRotation(at,Quaternion.Euler(5+9*Mathf.Sin(6.28f*u),yaw+sweep*u,0));
                    eyes.Render();
                    RenderTexture.active=target;
                    probe.ReadPixels(new Rect(0,0,1,1),0,0,false);
                    RenderTexture.active=last;
                    double ms=(Clock.GetTimestamp()-start)*1000.0/Clock.Frequency;
                    if(Arg("-campusonly",0)==1&&lap==0&&i>=0&&i%Mathf.Max(1,samples/5)==0){
                        RenderTexture.active=target;
                        var full=new Texture2D(width,height,TextureFormat.RGB24,false);
                        full.ReadPixels(new Rect(0,0,width,height),0,0,false);
                        File.WriteAllBytes(Path.Combine(folder,(System.Array.IndexOf(args,"-loose")>=0?"loose":"compact")+label+i+".png"),full.EncodeToPNG());
                        Destroy(full);RenderTexture.active=last;
                    }
                    if(i>=0)log.WriteLine($"{label}\t{lap}\t{i}\t{ms:F3}\t{Time.unscaledDeltaTime*1000:F3}\t{System.GC.CollectionCount(0)}");
                    yield return null;
                }
                log.Flush();Debug.Log("MOTION "+label+" "+lap+" "+Time.realtimeSinceStartup);
            }
        }
        if(Arg("-campusonly",0)==0){
        yield return Track("academy",new Vector3(2,1.55f,-9),new Vector3(-1,1.55f,6),-86,160);
        yield return Track("plaza",new Vector3(34,.23f,20.8f),new Vector3(40,.24f,27.4f),-55,97);
        yield return Track("estate",new Vector3(-17,.21f,23.6f),new Vector3(17,.21f,23.6f),33,125);
        yield return Track("avenue",new Vector3(0,.24f,46),new Vector3(0,.24f,82),-104,190);
        foreach(int site in new[]{18,4,5}){
            CityDistrict.Activate(site);Physics.SyncTransforms();
            var start=CityDistrict.Buildings[site].Inside+Vector3.up*1.55f;
            yield return Track("room"+site,start,start+Vector3.forward*10,-95,215);
        }
        CityDistrict.Activate(-1);
        }
        BeginFollowup(5);mother.Show(false);
        var counts=new System.Collections.Generic.Dictionary<string,int>();
        foreach(Transform t in followWorld.School.transform){
            var r=t.GetComponent<MeshRenderer>();
            if(!r||!r.enabled||r.forceRenderingOff||!r.sharedMaterial||t.childCount>0||r.HasPropertyBlock())continue;
            var k=t.name+" "+r.sharedMaterial.name;
            counts.TryGetValue(k,out int n);counts[k]=n+1;
        }
        foreach(var kv in counts)if(kv.Value>=50)Debug.Log("PART "+kv.Value+" "+kv.Key);
        if(Arg("-campusonly",0)==1)yield return Track("desks",new Vector3(1761,12.33f,5.4f),new Vector3(1761,12.33f,12.7f),10,154);
        yield return Track("hall",new Vector3(1770,12.33f,-11),new Vector3(1830,12.33f,-11),64,56);
        yield return Track("windows",new Vector3(1816,8.13f,-11.88f),new Vector3(1834,8.13f,-11.88f),144,72);
        yield return Track("yard",new Vector3(1774,1.53f,-41),new Vector3(1828,1.53f,-41),-53,110);
    }
    eyes.targetTexture=null;target.Release();Debug.Log("MOTION COMPLETE");
    Application.Quit();
 }
}
}
#endif