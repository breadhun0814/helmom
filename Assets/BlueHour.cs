using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
namespace Sightline {
internal static class BlueHour {
    static Light sun;
    static ReflectionProbe streetProbe;
    static int captureStage;
    internal static void Reflect(){
        if(!QualitySettings.realtimeReflectionProbes)return;
        var p=streetProbe=new GameObject("학원가 차체 반사").AddComponent<ReflectionProbe>();
        p.transform.position=new Vector3(-9,1.93f,-9);
        p.mode=ReflectionProbeMode.Realtime;p.refreshMode=ReflectionProbeRefreshMode.ViaScripting;
        p.timeSlicingMode=ReflectionProbeTimeSlicingMode.IndividualFaces;
        p.resolution=128;p.size=new Vector3(10,6,9);p.boxProjection=true;
        p.intensity=.58f;p.nearClipPlane=.56f;p.farClipPlane=42;
        captureStage=0;p.RenderProbe();
    }
    static Color sunColor,mist;
    static float power,amount;
    static Transform horizon;
    static Mesh cloud;
    static Color32[] colors;
    static readonly List<Light> lamps=new List<Light>();
    internal static void Start(Light light){
        sun=light;sunColor=light.color;power=light.intensity;mist=RenderSettings.fogColor;
        StreetTree.Evening(0);WindowLight.Prepare();amount=0;lamps.Clear();horizon=null;
    }
    internal static void Register(Vector3 pos){
        var lamp=new GameObject("저녁 보행등").AddComponent<Light>();
        lamp.transform.position=pos-Vector3.up*.12f;
        lamp.transform.rotation=Quaternion.Euler(90,0,0);
        lamp.type=LightType.Spot;lamp.spotAngle=132;lamp.range=9;
        lamp.color=new Color(1,.768f,.493f);lamp.shadows=LightShadows.None;
        lamp.enabled=false;lamps.Add(lamp);
    }
    static void Sky(Camera cam){
        const int n=48,m=18;
        var v=new Vector3[(n+1)*(m+1)];colors=new Color32[v.Length];
        int[] ix=new int[n*m*6];int k=0;
        for(int i=0;i<=m;i++)for(int j=0;j<=n;j++){
            int a=i*(n+1)+j;float az=j*(2*Mathf.PI/n),y=Mathf.Lerp(-.35f,1,i/(float)m);
            float r=Mathf.Sqrt(Mathf.Max(0,1-y*y));
            v[a]=new Vector3(r*Mathf.Cos(az),y,r*Mathf.Sin(az));
            float band=Mathf.Exp(-Mathf.Abs(y-.05f)*6);
            Color c=Color.Lerp(new Color(.072f,.125f,.234f),new Color(.31f,.355f,.418f),band);
            colors[a]=Color.Lerp(c,new Color(.84f,.461f,.302f),band*Mathf.Pow(Mathf.Max(0,v[a].z),5)*.62f);
            if(i==m||j==n)continue;
            ix[k++]=a;ix[k++]=a+1;ix[k++]=a+n+1;
            ix[k++]=a+1;ix[k++]=a+n+2;ix[k++]=a+n+1;
        }
        cloud=new Mesh{name="해질녘 하늘",vertices=v,triangles=ix,colors32=colors};
        var material=new Material(District.WorldText){mainTexture=Texture2D.whiteTexture,renderQueue=2501};
        horizon=FamilySedan.Skin(null,cloud,material);
        horizon.localScale=Vector3.one*Mathf.Min(128,cam.farClipPlane*.94f);
        var renderer=horizon.GetComponent<Renderer>();
        renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
    }
    internal static void Tick(Camera cam,bool street,int keys,float dt){
        if(sun==null||cam==null)return;
        if(!street&&amount==0)return;
        float next=street?Mathf.MoveTowards(amount,Mathf.Clamp01(keys*.235f),dt*.135f):0;
        if(next>0&&horizon==null)Sky(cam);
        if(horizon!=null)horizon.position=cam.transform.position;
        if(next!=amount){
            amount=next;WindowLight.Set(amount);RunningLights.Dim(amount);StreetTree.Evening(amount);
            int stage=amount>.79f?2:amount>.36f?1:0;
            if(streetProbe!=null&&captureStage!=stage){
                captureStage=stage;streetProbe.RenderProbe();
            }
            sun.intensity=Mathf.Lerp(power,.22f,amount);
            sun.color=Color.Lerp(sunColor,new Color(.97f,.633f,.461f),amount);
            RenderSettings.fogColor=Color.Lerp(mist,new Color(.27f,.31f,.386f),amount);
            RenderSettings.fogEndDistance=Mathf.Lerp(61,48,amount);
            Daylight.Gradient(Color.Lerp(Daylight.Fill,new Color(.307f,.373f,.491f),amount));
            if(horizon!=null){
                horizon.gameObject.SetActive(amount>0);
                for(int i=0;i<colors.Length;i++)colors[i].a=(byte)(amount*244);
                cloud.colors32=colors;
            }
        }
        foreach(var l in lamps){
            if(l==null)continue;
            bool show=amount>.12f&&(cam.transform.position-l.transform.position).sqrMagnitude<26*26;
            if(l.enabled!=show)l.enabled=show;
            if(show)l.intensity=1.85f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.84f,amount));
        }
    }
}
}