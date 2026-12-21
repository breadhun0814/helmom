using UnityEngine;
namespace Sightline {
 // A stationary car. Render the actual rear bench and road once on entry.
 internal sealed class CabinMirror:MonoBehaviour {
    RenderTexture image;
    Material coating;
    Mesh mirror;
    int side;
    bool ready;
    internal static void Attach(Transform mount,int side,Vector2 span){
        var pane=new GameObject("후방 반사 유리",typeof(MeshFilter),typeof(MeshRenderer));
        pane.transform.SetParent(mount.parent,true);
        pane.transform.SetPositionAndRotation(mount.position-mount.forward*(side==0?.0067f:.0071f),mount.rotation);
        var self=pane.AddComponent<CabinMirror>(); self.side=side;
        float x=span.x*.5f,y=span.y*.5f;
        self.mirror=new Mesh{
            vertices=new[]{new Vector3(-x,-y,0),new Vector3(-x,y,0),new Vector3(x,y,0),new Vector3(x,-y,0)},
            uv=new[]{Vector2.right,Vector2.one,Vector2.up,Vector2.zero},
            triangles=new[]{0,1,2,0,2,3}
        };
        var shader=Shader.Find("Sprites/Default")??Shader.Find("Unlit/Texture");
        if(shader==null){Destroy(pane);return;}
        var r=pane.GetComponent<MeshRenderer>();
        r.enabled=false;
        self.mirror.RecalculateNormals();self.mirror.RecalculateBounds();
        pane.GetComponent<MeshFilter>().sharedMesh=self.mirror;
        self.coating=new Material(shader);
        if(self.coating.HasProperty("_Color"))self.coating.color=new Color(.813f,.865f,.902f,1f);
        r.sharedMaterial=self.coating;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    void LateUpdate(){
        var view=Camera.main;
        if(view==null || (view.transform.position-transform.position).sqrMagnitude>9){ready=false;return;}
        if(ready&&image!=null&&image.IsCreated())return;
        if(image==null){
            image=new RenderTexture(side==0?512:288,128,24);
            coating.mainTexture=image;
        }
        var cam=new GameObject("차량 거울 시야").AddComponent<Camera>();
        cam.enabled=false;
        cam.targetTexture=image;cam.nearClipPlane=.049f;cam.farClipPlane=56;
        cam.transform.SetPositionAndRotation(transform.position-Vector3.forward*.035f,Quaternion.Euler(side==0?4:6,180-side*13,0));
        cam.fieldOfView=side==0?10:23;cam.aspect=(float)image.width/image.height;
        cam.clearFlags=view.clearFlags;cam.backgroundColor=view.backgroundColor;
        cam.cullingMask=view.cullingMask&~(1<<5);cam.allowHDR=false;cam.allowMSAA=false;
        cam.Render();cam.targetTexture=null;
        Destroy(cam.gameObject);GetComponent<MeshRenderer>().enabled=true;ready=true;
    }
    void OnDestroy(){
        if(image!=null){image.Release();Destroy(image);}
        if(coating!=null)Destroy(coating);
        if(mirror!=null)Destroy(mirror);
    }
 }
}