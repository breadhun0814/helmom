using UnityEngine;
using UnityEngine.Rendering;
namespace Sightline {
 // Interior rooms stream in at separate coordinates. Cast the player's frustum
 // through the exit opening into the live street, keeping eye height and parallax.
 internal sealed class StreetView:MonoBehaviour {
    static Camera remote;
    RenderTexture surface;
    Material screen;
    static bool drawing;
    static int installed;
    bool rendered;
    Vector3 eye;
    float refresh;
    Mesh opening;
    Vector3 target;
    Quaternion heading;
    float halfWidth,halfHeight;
    static void Init(){
        if(remote!=null)return;
        remote=new GameObject("출입구 바깥쪽 시야").AddComponent<Camera>();
        remote.enabled=false;remote.allowHDR=false;remote.allowMSAA=false;remote.useOcclusionCulling=false;
        remote.renderingPath=RenderingPath.Forward;
    }
    void Setup(){
        surface=new RenderTexture(640,576,24){name="현관 밖 실시간 풍경",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        var flat=Shader.Find("Unlit/Texture")??Shader.Find("Sprites/Default");
        screen=new Material(flat!=null?flat:Shader.Find("Standard")){mainTexture=surface};
        if(flat==null){
            screen.color=Color.black;screen.SetFloat("_Glossiness",0);
            screen.EnableKeyword("_EMISSION");screen.SetTexture("_EmissionMap",surface);
            screen.SetColor("_EmissionColor",Color.white);
        }
    }
    internal static void Exit(Vector3 source,Vector3 landing,Vector3 outward,float w,float h,bool reverse=false,Vector3? localOut=null){
        Init();
        var panel=new GameObject("전실 너머 거리",typeof(MeshFilter),typeof(MeshRenderer));
        panel.transform.SetParent(District.BuildParent,true);
        panel.transform.position=source+Vector3.up*(h*.5f);
        panel.transform.rotation=localOut.HasValue?Quaternion.LookRotation(localOut.Value):Quaternion.Euler(0,reverse?0:180,0);
        float x=w*.5f,y=h*.5f;
        var mesh=new Mesh{name="전실 개구부",
            vertices=new[]{new Vector3(-x,-y,0),new Vector3(-x,y,0),new Vector3(x,y,0),new Vector3(x,-y,0)},
            uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},triangles=new[]{0,1,2,0,2,3}};
        mesh.RecalculateNormals();mesh.RecalculateBounds();panel.GetComponent<MeshFilter>().sharedMesh=mesh;
        var r=panel.GetComponent<MeshRenderer>();r.enabled=false;
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        var view=panel.AddComponent<StreetView>();
        view.Setup();r.sharedMaterial=view.screen;r.enabled=true;
        installed++; view.opening=mesh;
        view.target=landing+Vector3.up*y;
        view.heading=Quaternion.LookRotation(outward,Vector3.up);
        view.halfWidth=x;view.halfHeight=y;
    }

    void LateUpdate(){
        if(drawing||remote==null)return;
        Camera viewer=Camera.main;
        if(viewer==null)return;
        Vector3 p=transform.InverseTransformPoint(viewer.transform.position);
        float n=-p.z;
        if (transform.position.x<110 && viewer.transform.position.x>104.65f)return;
        if (transform.position.x>=110 && transform.position.x<120 && viewer.transform.position.x<109.5f)return;
        if(n<.041f||n>20.1f||Mathf.Abs(p.x)>10||Mathf.Abs(p.y)>2.3f)return;
        if(Vector3.Dot(viewer.transform.forward,transform.position-viewer.transform.position)<-halfWidth)return;
        if(rendered && Time.unscaledTime<refresh && (eye-p).sqrMagnitude<.000001f)return;
        rendered=true; eye=p; refresh=Time.unscaledTime+.08f;
        drawing=true;
        try{
            remote.targetTexture=surface;
            remote.transform.SetPositionAndRotation(target+heading*p,heading);
            remote.clearFlags=viewer.clearFlags;remote.backgroundColor=viewer.backgroundColor;
            remote.cullingMask=viewer.cullingMask&~(1<<5);
            remote.nearClipPlane=n;remote.farClipPlane=n+64;
            remote.projectionMatrix=Matrix4x4.Frustum(-halfWidth-p.x,halfWidth-p.x,-halfHeight-p.y,halfHeight-p.y,n,n+64);
            remote.Render();

        }finally{remote.targetTexture=null;drawing=false;}
    }
    void OnDestroy(){
        if(opening!=null)Destroy(opening);
        if(surface!=null){surface.Release();Destroy(surface);}
        if(screen!=null)Destroy(screen);
        installed=Mathf.Max(0,installed-1);
        if(remote!=null&&installed==0){
            Destroy(remote.gameObject);remote=null;
        }
    }
 }
}