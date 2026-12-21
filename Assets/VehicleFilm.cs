#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator VehicleFilm(){
        enabled=false;
        string dir=Path.Combine(Application.dataPath,"..","Frames");
        Directory.CreateDirectory(dir);
        InitViewer();
        carStatus.canvas.enabled=false;
        Time.captureFramerate=30;
        var rt=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32);
        rt.antiAliasing=4;rt.Create();
        var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
        var waiter=new WaitForEndOfFrame();
        var before=RenderTexture.active;
        int steps=720;
        for(int i=0;i<steps;i++){
            float t=i/30f;
            float Smooth(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            float span=Smooth(0,16.9f);
            carAzimuth=39-310*span+32*Smooth(17.3f,20.25f)-82*Smooth(20.6f,24f);
            // One revolution in reverse, holding the camera near the driver's door during its swing.
            carElevation=12f+4.5f*Mathf.Sin(Mathf.PI*2*span)-4.0f*Mathf.Sin(Mathf.PI*4*span);
            float door=Smooth(16.4f,17.59f)-Smooth(21.3f,22.437f);
            openCar=door>0;
            doorDegrees=58*door;
            carZoom=1.04f-.127f*(Smooth(17.69f,19.23f)-Smooth(20.45f,22.52f));
            DrawOrbit();
            yield return waiter;
            eyes.targetTexture=rt;eyes.Render();
            RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply(false);
            eyes.targetTexture=null;RenderTexture.active=before;
            File.WriteAllBytes(Path.Combine(dir,"Sedan"+i.ToString("0000")+".png"),image.EncodeToPNG());
            if(i%90==0)Debug.Log("VEHICLE FRAME "+i+" camera "+carAzimuth+" door "+doorDegrees);
        }
        rt.Release();Destroy(rt);Destroy(image);Time.captureFramerate=0;
        Debug.Log("FILM COMPLETE "+steps);Application.Quit();
    }
}
}
#endif
