using UnityEngine;
using System.IO;
using System.Collections;
namespace Sightline {
public class FlightStudio : MonoBehaviour {
    District.Actor actor;
    Camera lens;
    int level=5;
    bool outside,turn=true,portrait;
    float angle=24,tilt=6,zoom=1;
    void Start(){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-face-view")>=0){portrait=true;angle=tilt=0;turn=false;}
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        RenderSettings.fog=false;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.42f,.46f,.49f);
        lens=new GameObject("studio").AddComponent<Camera>();lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=new Color(.137f,.174f,.211f);lens.fieldOfView=32;lens.nearClipPlane=.025f;
        void Soft(Vector3 r,Color c,float strength){
            var l=new GameObject("Softbox").AddComponent<Light>();l.type=LightType.Directional;
            l.transform.rotation=Quaternion.Euler(r);l.intensity=strength;l.color=c;
        }
        Soft(new Vector3(24,28,0),new Color(1,.926f,.85f),.69f);
        Soft(new Vector3(14,-53,0),new Color(.65f,.79f,1),.34f);
        Soft(new Vector3(36,159,0),new Color(.83f,.93f,1),1.12f);
        actor=District.Mother(Vector3.zero);actor.Pose(Vector3.zero,Vector3.back,0);actor.Show(true);
        AudioListener.pause=true;
#if HELMOM_QA
        if(Application.isBatchMode)StartCoroutine(Proof());
#endif
    }
    void Frame(){
        actor.Nightmare(level);
        actor.Fly(outside?1.4f:1.25f+.045f*Mathf.Sin(Time.time*2),outside?1:0,1);
        actor.Animate();
        Vector3 center=outside?new Vector3(0,1.44f,.21f):new Vector3(0,1.25f,0);
        if(portrait&&!outside)center=actor.FaceFocus;
        var rotation=Quaternion.Euler(tilt,-angle,0);
        lens.transform.SetPositionAndRotation(center-rotation*Vector3.forward*((outside?6.65f:portrait?.76f:4.03f)*zoom),rotation);
    }
    void Update(){
        if(Input.GetKeyDown(KeyCode.Escape))Application.Quit();
        if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Space)){outside=!outside;portrait=false;zoom=1;}
        for(int i=0;i<=5;i++)if(Input.GetKeyDown(KeyCode.Alpha0+i))level=i;
        if(Input.GetKeyDown(KeyCode.F)){portrait=!portrait;zoom=1;angle=0;tilt=0;turn=false;}
        if(Input.GetKeyDown(KeyCode.R))turn=!turn;
        if(Input.GetMouseButton(0)){turn=false;angle+=Input.GetAxisRaw("Mouse X")*4;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*3,-65,75);}
        if(turn)angle+=Time.deltaTime*20;
        zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.08f,.38f,2);
        Frame();
    }
#if HELMOM_QA
    IEnumerator Proof(){
        portrait=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-head")>=0;turn=false;enabled=false;yield return null;
        var rt=new RenderTexture(960,720,24);rt.antiAliasing=4;lens.targetTexture=rt;
        var texture=new Texture2D(960,720,TextureFormat.RGB24,false);
        foreach(bool field in new[]{false,true})foreach(int k in new[]{0,3,5})foreach(int view in new[]{0,40,90,180}){
            outside=field;level=k;angle=view;tilt=field?5:portrait?0:9;Frame();yield return null;Frame();lens.Render();
            RenderTexture.active=rt;texture.ReadPixels(new Rect(0,0,960,720),0,0);texture.Apply();RenderTexture.active=null;
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..","Preview",(portrait?"Close":"Rotor")+(field?"B":"A")+k+"-"+view+".png"),texture.EncodeToPNG());
            yield return null;
        }
        Debug.Log("STUDIO COMPLETE");Application.Quit();
    }
#endif
}
}