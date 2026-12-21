#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator LightFilm(){
        enabled=false;
        string dir=Path.Combine(Application.dataPath,"..","Preview","LightFrames");
        Directory.CreateDirectory(dir);
        InitViewer();carStatus.canvas.enabled=false;
        Time.captureFramerate=30;
        var rt=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32);
        rt.antiAliasing=4;rt.Create();
        var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
        var waiter=new WaitForEndOfFrame();
        var before=RenderTexture.active;
        int steps=630;
        float heldAt=0,delta=0,released=0;
        for(int i=0;i<steps;i++){
            float t=i/30f;
            float Smooth(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            if(i<210){
                carAzimuth=28+126*Smooth(0,7);
                carElevation=10+5*Mathf.Sin(t*.51f);
                evening=t>=1.8f;
                doorDegrees=58*(Smooth(2.7f,3.84f)-Smooth(4.48f,5.64f));
                DrawOrbit();
            }else if(i<300){
                float f=Smooth(6.9f,10.16f);
                eyes.fieldOfView=62;
                eyes.transform.SetPositionAndRotation(new Vector3(.07f+f,.195f,30.92f+f*.55f),Quaternion.Euler(5,20+f*23,0));
                BlueHour.Tick(eyes,true,4,.04f);
            }else if(i<459){
                if(i==300){
                    zone=Zone.Street;graceTime=600;
                    player.enabled=false;player.transform.position=new Vector3(-4.1f,.08f,-5.77f);player.enabled=true;
                    var p=new Vector3(-4.1f,.02f,-12.19f);
                    keyRun?.Dispose();keyRun=new ChaseKeyRun(null,1);keyRun.Active(false);
                    var e=echoes[0]=new Echo{actor=District.Mother(p),routes=new PursuitRoutes(),seen=player.transform.position,active=true};
                    e.actor.Pose(p,Vector3.forward,0);Physics.SyncTransforms();
                }
                var a=echoes[0].actor;
                var at=player.transform.position+Vector3.up*1.5f;
                eyes.fieldOfView=54;
                eyes.transform.SetPositionAndRotation(at,Quaternion.LookRotation(a.Root.position+Vector3.up*1.20f-at));
                BlueHour.Tick(eyes,true,4,.0333f);
                bool on=(i>=315&&i<380)||i>=393;
                AimBeam(true,on,1f/30);
                Vector3 from=a.Root.position;
                TickEchoes(1f/30,true);
                float moved=Vector3.Distance(a.Root.position,from);
                if(on){if(held>0)heldAt++;delta+=moved;}
                else if(i>=380)released+=moved;
                if(i%15==0)Debug.Log("LIGHT ECHO "+i+" held "+held+" range "+WalkGrid.Flat(a.Root.position,at));
            }else{
                if(i==459){
                    Debug.Log((heldAt==131&&delta<.01f&&released>.3f?"PASS ":"FAIL ")+"light film "+heldAt+" held drift "+delta+" released "+released);
                    AimBeam(false,false,0);ResetEchoes();BlueHour.Tick(eyes,false,0,1);
                    BeginFollowup(5);schoolGrace=100;mother.Show(false);
                    foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
                }
                float s=Smooth(15.3f,20.96f);
                var origin=FollowupWorld.P(-36,3,-1)+Vector3.up*1.58f;
                eyes.fieldOfView=67;
                eyes.transform.SetPositionAndRotation(origin+Vector3.right*(s*1.1f),Quaternion.Euler(2,8+s*29,0));
                AimBeam(true,i>=483&&i<601,.0333f);
                if(i==536)foreach(var door in followWorld.Fixtures)if(door.Sliding&&door.Label.Contains("4층 1반"))followWorld.SetDoor(door,true);
                followWorld.TickFixtures(1f/30);
            }
            yield return waiter;
            eyes.targetTexture=rt;eyes.Render();
            RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply(false);
            eyes.targetTexture=null;RenderTexture.active=before;
            File.WriteAllBytes(Path.Combine(dir,"Light"+i.ToString("0000")+".png"),image.EncodeToPNG());
            if(i%60==0)Debug.Log("LIGHT FRAME "+i);
        }
        rt.Release();Destroy(rt);Destroy(image);Time.captureFramerate=0;
        Debug.Log("LIGHT FILM COMPLETE "+steps);Application.Quit();
    }
}
}
#endif