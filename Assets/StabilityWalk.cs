#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Clock=System.Diagnostics.Stopwatch;
namespace Sightline {
public sealed partial class Chapter2 {
 // Probe visible depth instability. Repeat with shadows off in a separate pass
 // to distinguish depth overlaps from cascade movement. Two renders, same pose.
 IEnumerator StabilityWalk(string folder,string[] args){
    int Arg(string option,int fallback){int i=System.Array.IndexOf(args,option);return i<0?fallback:int.Parse(args[i+1]);}
    int budget=Arg("-duration",1800),seed=Arg("-seed",35),rate=Arg("-rate",10);
    bool shadow=Arg("-shadow",1)!=0;
    bool portals=Arg("-doors-only",0)!=0;
    bool campus=Arg("-campus-only",0)!=0;
    if(!shadow)QualitySettings.shadows=ShadowQuality.Disable;
    int w=Arg("-width",768),h=w*9/16;
    var rt=new RenderTexture(w,h,24);
    var image=new Texture2D(w,h,TextureFormat.RGBA32,false);
    eyes.targetTexture=rt;eyes.enabled=false;eyes.fieldOfView=68;
    Application.targetFrameRate=rate;
    float clip=eyes.nearClipPlane;
    var rng=new System.Random(seed);
    var timer=Clock.StartNew();
    var log=new StreamWriter(Path.Combine(folder,"depth"+seed+".tsv"));
    log.WriteLine("area\tindex\tx\ty\tz\tyaw\ttilt\tchanged\tpeak\tms");
    float Between(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
    var previous=RenderTexture.active;
    var buffer=new Color32[w*h];
    var tiles=new int[144];
    var worst=new Dictionary<string,int>();
    int count=0;long last=0;
    void Frame(float near){
        eyes.nearClipPlane=near;eyes.Render();RenderTexture.active=rt;
        image.ReadPixels(new Rect(0,0,w,h),0,0,false);RenderTexture.active=previous;
    }
    void Probe(string name,Vector3 pos,float yaw,float tilt){
        var start=Clock.GetTimestamp();
        eyes.transform.SetPositionAndRotation(pos,Quaternion.Euler(tilt,yaw,0));
        Frame(clip);image.GetRawTextureData<Color32>().CopyTo(buffer);
        Frame(clip*1.014f);
        var data=image.GetRawTextureData<Color32>();
        System.Array.Clear(tiles,0,tiles.Length);int changed=0,peak=0;
        for(int i=0;i<data.Length;i++){
            var a=buffer[i];var b=data[i];
            if(System.Math.Abs(a.r-b.r)+System.Math.Abs(a.g-b.g)+System.Math.Abs(a.b-b.b)<58)continue;
            int slot=i%w*16/w+i/w*9/h*16;changed++;
            peak=System.Math.Max(peak,++tiles[slot]);
        }
        var ms=(Clock.GetTimestamp()-start)*1000.0/Clock.Frequency;
        log.WriteLine($"{name}\t{count}\t{pos.x:F4}\t{pos.y:F4}\t{pos.z:F4}\t{yaw:F3}\t{tilt:F3}\t{changed}\t{peak}\t{ms:F2}");
        worst.TryGetValue(name,out int high);
        if(peak>high&&peak>=12){
            worst[name]=peak;string stem=Path.Combine(folder,"peak"+seed+"-"+name);
            File.WriteAllBytes(stem+"B.jpg",image.EncodeToJPG(94));
            Frame(clip);File.WriteAllBytes(stem+"A.jpg",image.EncodeToJPG(94));
        }
        count++;eyes.nearClipPlane=clip;
        if(timer.ElapsedMilliseconds-last>60000){
            last=timer.ElapsedMilliseconds;log.Flush();Debug.Log("WALK "+seed+" "+count+" "+name+" "+last/1000);
        }
    }
    bool Clear(Vector3 p)=>!Physics.CheckCapsule(p+Vector3.up*.34f,p+Vector3.up*1.44f,.26f,(1<<8)|1,QueryTriggerInteraction.Ignore);
    if(campus){
        BeginFollowup(5);mother.Show(false);
        foreach(var key in schoolKeys)key.SetActive(false);
        if(Arg("-compare",0)>0){
            var switcher=followWorld.School.GetComponent<CampusShadows>();
            var baseDist=QualitySettings.shadowDistance;
            if(switcher)switcher.enabled=false;
            var split=QualitySettings.shadowCascades;
            var res=QualitySettings.shadowResolution;
            var proj=QualitySettings.shadowProjection;
            var mode=QualitySettings.shadows;
            Debug.Log($"LIGHT default {baseDist} {res} {split} {proj} {mode}");
            for(int trial=0;trial<13;trial++){
                QualitySettings.shadowDistance=trial switch{1 or 7=>30,2 or 8=>33,3 or 9=>36,4 or 10=>38,5 or 11=>41,_=>baseDist};
                QualitySettings.shadowCascades=trial>=6?4:split;
                QualitySettings.shadowProjection=proj;
                QualitySettings.shadows=trial==12?ShadowQuality.Disable:mode;
                rng=new System.Random(seed);
                for(int k=0;k<Arg("-views",180);k++){
                    var at=FollowupWorld.P(Between(-37.5f,37.5f),k%4,Between(-12.1f,-10.5f))+Vector3.up*Between(1.02f,1.65f);
                    if(k%5==0)at=FollowupWorld.P(Between(-41,41),0,Between(-60,-29))+Vector3.up*1.55f;
                    followWorld.ViewCampus(at);
                    Probe((k%5==0?"yard":"trial")+trial,at,Between(60,160),Between(4,55));
                    yield return null;
                }
                log.Flush();
                Debug.Log($"LIGHT {trial} {QualitySettings.shadowDistance} {QualitySettings.shadowCascades} {QualitySettings.shadowProjection}");
            }
            log.Dispose();Application.Quit();yield break;
        }
        Debug.Log("CAMPUS LIGHT live "+QualitySettings.shadowDistance+" splits "+QualitySettings.shadowCascades);
        var nodes=new List<Vector3>(followWorld.Nodes);
        var stairs=new List<Vector3>();
        foreach(var flight in followWorld.StairFlights)stairs.AddRange(flight);
        Physics.SyncTransforms();
        while(timer.Elapsed.TotalSeconds<budget){
            int f=rng.Next(4);string area="school";
            Vector3 p;
            switch(rng.Next(6)){
                case 0:area="stairs";p=stairs[rng.Next(stairs.Count)];break;
                case 1:area="yard";p=FollowupWorld.P(Between(-42,42),0,Between(-61,-19));break;
                case 2:area="windows";p=FollowupWorld.P(Between(-38,38),f,-11f);break;
                case 3:area="class";p=FollowupWorld.P(Between(-38,38),f,Between(5,12));break;
                default:p=nodes[rng.Next(nodes.Count)];break;
            }
            if(!Clear(p)||!Physics.Raycast(p+Vector3.up*.37f,Vector3.down,1.1f,AirMask,QueryTriggerInteraction.Ignore))continue;
            Vector3 at=p+Vector3.up*Between(.91f,1.62f);
            followWorld.ViewCampus(at);Probe(area,at,Between(-180,180),Between(-24,46));yield return null;
        }
    }else if(portals){
        Go(Zone.Street,AcademyDoor,0);
        while(timer.Elapsed.TotalSeconds<budget){
            foreach(var r in RearAccess.routes){
                if(r==null||!r.ready)continue;
                bool inside=rng.Next(2)==0;
                CityDistrict.Activate(inside&&r.id!=RearAccess.Academy?r.id:-1);
                Physics.SyncTransforms();
                var center=inside?r.inner:r.wall;
                var dir=inside?-r.normal:r.outward;
                var tangent=Vector3.Cross(Vector3.up,dir);
                for(int n=0;n<16&&timer.Elapsed.TotalSeconds<budget;n++){
                    var guess=center+dir*Between(.52f,4.2f)+tangent*Between(-2.1f,2.1f);
                    if(!WalkGrid.Floor(guess,out var floor)||!Clear(floor)||Mathf.Abs(floor.y-center.y)>.24f)continue;
                    var at=floor+Vector3.up*Between(.94f,1.66f);
                    float yaw=Quaternion.LookRotation(center-at).eulerAngles.y;
                    if(inside&&r.door!=null)r.door.localRotation=Quaternion.Euler(0,Between(0,-96),0);
                    Probe((inside?"in":"out")+r.id,at,yaw+Between(-29,29),Between(-19,39));
                    yield return null;
                }
                if(r.door!=null)r.door.localRotation=Quaternion.identity;
            }
        }
    }else{
        Go(Zone.Street,AcademyDoor,0);
        int phase=0;
        while(timer.Elapsed.TotalSeconds<budget){
            int site=phase%2==0?-1:phase%4==1?18:(phase/4)%22;
            phase++;
            if(site==11||site==12)continue;
            CityDistrict.Activate(site);Physics.SyncTransforms();
            int keys=rng.Next(6);
            int taken=0;
            for(int trial=0;trial<1200&&taken<(site<0?360:120)&&timer.Elapsed.TotalSeconds<budget;trial++){
                Vector3 p;string label;
                if(site>=0){
                    p=CityDistrict.Buildings[site].Inside+new Vector3(Between(-7,7),0,Between(-1,11.8f));
                    label="room"+site;
                }else{
                    switch(rng.Next(6)){
                        case 0:p=new Vector3(Between(-11,11),0,Between(-10,13));label="academy";break;
                        case 1:p=new Vector3(Between(-23,23),0,Between(20,47));label="estate";break;
                        case 2:p=new Vector3(Between(-49,49),0,Between(48,113));label="north";break;
                        case 3:p=new Vector3(Between(-52,-26),0,Between(21,58));label="market";break;
                        default:p=new Vector3(Between(25,52),0,Between(20,43));label="plaza";break;
                    }
                }
                if(!Physics.Raycast(p+Vector3.up*1.2f,Vector3.down,out var floor,4f,1<<9,QueryTriggerInteraction.Ignore)||!Clear(floor.point))continue;
                var at=floor.point+Vector3.up*Between(.91f,1.63f);
                eyes.transform.position=at;BlueHour.Tick(eyes,site<0,keys,.36f);
                Probe(label,at,Between(-180,180),Between(-25,46));taken++;yield return null;
            }
        }
    }
    log.Dispose();eyes.targetTexture=null;rt.Release();
    Debug.Log("WALK COMPLETE "+seed+" "+count);
    Application.Quit();
 }
}
}
#endif