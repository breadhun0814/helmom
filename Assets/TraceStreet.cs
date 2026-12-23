#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
 IEnumerator TraceStreet(string folder){
    Go(Zone.Street,AcademyDoor,0);
    QualitySettings.shadows=ShadowQuality.Disable;
    eyes.enabled=false;eyes.fieldOfView=68;
    var rt=new RenderTexture(768,432,24);eyes.targetTexture=rt;
    var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
    var prev=RenderTexture.active;
    float near=eyes.nearClipPlane;
    int cur=-1;
    foreach(string row in File.ReadAllLines(Path.Combine(folder,"trace.txt"))){
        var s=row.Split('\t');
        if(s.Length<7)continue;
        int id=s[0].StartsWith("room")?int.Parse(s[0].Substring(4)):-1;
        if(id!=cur){CityDistrict.Activate(id);cur=id;}
        var at=new Vector3(float.Parse(s[2]),float.Parse(s[3]),float.Parse(s[4]));
        if(at.x>1600&&followWorld==null){BeginFollowup(5);mother.Show(false);}
        eyes.transform.SetPositionAndRotation(at,Quaternion.Euler(float.Parse(s[6]),float.Parse(s[5]),0));
        yield return null;
        Physics.SyncTransforms();
        if(Physics.CheckSphere(at,.25f,1<<8,QueryTriggerInteraction.Ignore))Debug.Log("BLOCKED "+s[0]+s[1]);
        Color32[] Frame(float n,string suffix){
            eyes.nearClipPlane=n;eyes.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,768,432),0,0,false);
            RenderTexture.active=prev;
            File.WriteAllBytes(Path.Combine(folder,s[0]+s[1]+suffix+".jpg"),tex.EncodeToJPG(93));
            return tex.GetPixels32();
        }
        var a=Frame(near,"a");var b=Frame(near*1.014f,"b");
        var changed=new List<int>();
        for(int k=0;k<a.Length;k++)if(System.Math.Abs(a[k].r-b[k].r)+System.Math.Abs(a[k].g-b[k].g)+System.Math.Abs(a[k].b-b[k].b)>=58)changed.Add(k);
        Debug.Log("TRACE "+s[0]+s[1]+" diff "+changed.Count);
        if(changed.Count<6)continue;
        var meshes=FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        foreach(int k in new[]{changed[changed.Count/4],changed[changed.Count/2]}){
            var ray=eyes.ViewportPointToRay(new Vector3((k%768+.5f)/768,(k/768+.5f)/432,0));
            var hits=new List<(float dist,string name)>();
            foreach(var renderer in meshes){
                if(!renderer.enabled||renderer.forceRenderingOff||!renderer.bounds.IntersectRay(ray))continue;
                var f=renderer.GetComponent<MeshFilter>();
                if(!f||!f.sharedMesh)continue;
                var t=f.transform;
                Vector3 local=t.InverseTransformPoint(ray.origin),direction=t.InverseTransformVector(ray.direction);
                if(f.sharedMesh.bounds.IntersectRay(new Ray(local,direction),out float d)){
                    hits.Add((d/direction.magnitude,renderer.name+" "+t.position+" "+t.localScale));
                }
            }
            hits.Sort((x,y)=>x.dist.CompareTo(y.dist));
            for(int j=0;j<Mathf.Min(6,hits.Count);j++)Debug.Log("OVR "+hits[j].dist.ToString("F6")+" "+hits[j].name);
        }
    }
    Application.Quit();
 }
}
}
#endif