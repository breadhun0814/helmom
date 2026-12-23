#if HELMOM_QA
using UnityEngine;
using System.IO;
using System.Collections;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator BakeKit(){
        var studio=new GameObject("장비 촬영대");
        studio.transform.position=new Vector3(0,400,0);
        var lens=studio.AddComponent<Camera>();lens.enabled=false;
        lens.cullingMask=1<<30;lens.orthographic=true;lens.nearClipPlane=.01f;lens.farClipPlane=4;
        lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Color.clear;lens.allowHDR=false;
        RenderSettings.fog=false;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.619f,.642f,.69f);
        foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None))l.enabled=false;
        void LightBox(float x,float y,float power,Color c){
            var l=new GameObject("소프트박스").AddComponent<Light>();l.type=LightType.Directional;
            l.transform.rotation=Quaternion.Euler(x,y,0);l.cullingMask=1<<30;l.intensity=power;l.color=c;
        }
        LightBox(31,38,1.07f,new Color(1,.934f,.874f));
        LightBox(22,-64,.74f,new Color(.802f,.909f,1));
        LightBox(36,155,1.39f,new Color(.945f,.945f,1));
        var dest=Path.Combine(Application.dataPath,"..","Preview");
        var rt=new RenderTexture(320,320,24,RenderTextureFormat.ARGB32){antiAliasing=4};
        var tex=new Texture2D(320,320,TextureFormat.RGBA32,false);
        lens.targetTexture=rt;
        for(int k=0;k<9;k++){
            Vector3 at=new Vector3(0,400,0);
            var obj=KitModels.Make(k,null,at);
            foreach(var child in obj.GetComponentsInChildren<Transform>())child.gameObject.layer=30;
            yield return null;
            var mesh=obj.GetComponentsInChildren<MeshRenderer>();
            Bounds b=mesh[0].bounds;
            foreach(var r in mesh)b.Encapsulate(r.bounds);
            var rot=Quaternion.Euler(k==5?37:k==8?34:16,k==1?-18:22,k==5?0:-12);
            var ext=new Bounds(Vector3.zero,Vector3.zero);
            foreach(var r in mesh)if(r.GetComponent<MeshFilter>()?.sharedMesh!=null)foreach(Vector3 v in r.GetComponent<MeshFilter>().sharedMesh.vertices)
                ext.Encapsulate(Quaternion.Inverse(rot)*(r.transform.TransformPoint(v)-b.center));
            lens.transform.SetPositionAndRotation(b.center+rot*(ext.center-Vector3.forward),rot);
            lens.orthographicSize=Mathf.Max(ext.extents.x,ext.extents.y)*1.09f;
            var last=RenderTexture.active;lens.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,320,320),0,0);tex.Apply();RenderTexture.active=last;
            File.WriteAllBytes(Path.Combine(dest,"Tool"+k+".png"),tex.EncodeToPNG());
            obj.SetActive(false);Destroy(obj);yield return null;
        }
        Debug.Log("KIT COMPLETE");Application.Quit();
    }
}
}
#endif