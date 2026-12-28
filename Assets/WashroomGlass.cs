using UnityEngine;
using UnityEngine.Rendering;
namespace Sightline {
    // One off-axis view spans the three panels. Its near plane is the wall surface.
    internal sealed class WashroomGlass:MonoBehaviour {
        internal static bool Haunt;
        static District.Actor watcher;
        Camera reflection;
        RenderTexture image;
        Material coating;
        Mesh glass;
        District.Actor pupil;
        float nextUpdate;
        Vector3 lastEye;
        Transform body;
        Quaternion lastTilt;
        internal static void Install(Transform school,Vector3 center){
            var panel=new GameObject("세면대 연속 반사면");
            panel.transform.SetParent(school,true);
            panel.transform.position=center;
            panel.AddComponent<WashroomGlass>();
        }
        const float spacing=1.65f*FollowupWorld.SchoolScale,halfW=.45f*FollowupWorld.SchoolScale,halfH=.45f,extent=spacing+halfW;
        internal static void PrepareSchool(Transform school){
            var mirrors=school.GetComponentsInChildren<WashroomGlass>(true);
            if(mirrors.Length==0)return;
            var model=District.Person("이도윤",mirrors[0].transform.position,new Color(.19f,.24f,.3f),0);
            model.Root.name="거울 속 도윤";
            model.Root.SetParent(school,true);
            foreach(var col in model.Root.GetComponentsInChildren<Collider>(true))col.enabled=false;
            model.Root.gameObject.SetActive(false);
            watcher=District.Mother(mirrors[0].transform.position);
            watcher.Root.SetParent(school,true);
            foreach(var col in watcher.Root.GetComponentsInChildren<Collider>(true))col.enabled=false;
            watcher.Root.gameObject.SetActive(false);
            foreach(var mirror in mirrors)mirror.pupil=model;
        }
        readonly Plane[] panes=new Plane[6];
        void Prepare(){
            image=new RenderTexture(1536,304,24);
            var material=Shader.Find("Unlit/Texture")??Shader.Find("Sprites/Default");
            if(material==null){enabled=false;return;}
            coating=new Material(material){mainTexture=image};
            if(coating.HasProperty("_Color"))coating.color=new Color(.855f,.921f,.925f,1);
            var points=new Vector3[12];var uv=new Vector2[12];var tris=new int[18];
            for(int j=0;j<3;j++){
                for(int i=0;i<4;i++){
                    float z=spacing*(j-1)+(i%2==0?-halfW:halfW);
                    points[j*4+i]=new Vector3(0,i<2?-halfH:halfH,z);
                    uv[j*4+i]=new Vector2(.5f+z/(extent*2),i<2?0:1);
                }
                int a=j*4;int t=j*6;
                tris[t]=a;tris[t+1]=a+1;tris[t+2]=a+2;
                tris[t+3]=a+2;tris[t+4]=a+1;tris[t+5]=a+3;
            }
            glass=new Mesh{vertices=points,uv=uv,triangles=tris};
            gameObject.AddComponent<MeshFilter>().sharedMesh=glass;
            var display=gameObject.AddComponent<MeshRenderer>();display.sharedMaterial=coating;
            display.shadowCastingMode=ShadowCastingMode.Off;display.receiveShadows=false;
            reflection=new GameObject("세면실 반사 시점").AddComponent<Camera>();
            reflection.enabled=false;reflection.transform.SetParent(transform,false);reflection.targetTexture=image;
            reflection.clearFlags=CameraClearFlags.SolidColor;reflection.backgroundColor=new Color(.324f,.371f,.38f);
            reflection.allowHDR=false;reflection.allowMSAA=false;

        }
        void LateUpdate(){
            var main=Camera.main;if(main==null)return;
            var eye=main.transform.position;var c=transform.position;var rel=c-eye;
            if(rel.x<.12f||rel.x>9.5f||Mathf.Abs(rel.y)>1.68f||Mathf.Abs(rel.z)>6.4f||
                Vector3.Dot(main.transform.forward,rel)<-.35f)return;
            if(pupil==null)return;
            GeometryUtility.CalculateFrustumPlanes(main,panes);
            if(!GeometryUtility.TestPlanesAABB(panes,new Bounds(c,new Vector3(.024f,halfH*2,extent*2))))return;
            if(Physics.Linecast(eye,c-Vector3.right*.074f,1<<8,QueryTriggerInteraction.Ignore)&&
               Physics.Linecast(eye,c-Vector3.right*.074f+Vector3.forward*spacing,1<<8,QueryTriggerInteraction.Ignore)&&
               Physics.Linecast(eye,c-Vector3.right*.074f-Vector3.forward*spacing,1<<8,QueryTriggerInteraction.Ignore))return;
            if(Time.unscaledTime<nextUpdate&&(eye-lastEye).sqrMagnitude<.000025f&&Quaternion.Angle(lastTilt,main.transform.rotation)<.25f)return;
            lastTilt=main.transform.rotation;
            nextUpdate=Time.unscaledTime+1f/36f;lastEye=eye;
            if(image==null)Prepare();
            if(reflection==null)return;
            var dir=main.transform.forward;dir.y=0;
            var feet=new Vector3(eye.x,c.y-1.478f,eye.z)-dir.normalized*.09f;
            if(!body)body=main.transform.root.Find("도윤의 1인칭 입체 몸체");
            bool visible=body!=null&&body.gameObject.activeSelf;
            if(visible)body.gameObject.SetActive(false);
            pupil.Root.gameObject.SetActive(true);
            try{
                pupil.Pose(feet,dir,0);pupil.Animate();
                pupil.Root.position+=Vector3.up*Mathf.Clamp(eye.y-pupil.FaceFocus.y-.038f,-.48f,.14f);
                float near=rel.x+.012f;
                reflection.transform.SetPositionAndRotation(eye+2*rel.x*Vector3.right,Quaternion.LookRotation(Vector3.left));
                reflection.nearClipPlane=near;reflection.farClipPlane=near+19;
                float k=near/rel.x;
                reflection.projectionMatrix=Matrix4x4.Frustum((rel.z-extent)*k,(rel.z+extent)*k,
                    (rel.y-halfH)*k,(rel.y+halfH)*k,near,near+19);
                if(Haunt&&watcher!=null){
                    watcher.Root.gameObject.SetActive(true);watcher.Pose(feet-Vector3.right*.85f+Vector3.forward*.42f,Vector3.right,0);watcher.Animate();
                }
                reflection.Render();
            }finally{if(watcher!=null)watcher.Root.gameObject.SetActive(false);pupil.Root.gameObject.SetActive(false);if(visible)body.gameObject.SetActive(true);}
        }
        void OnDestroy(){
            if(image!=null){image.Release();Destroy(image);}
            if(coating!=null)Destroy(coating);
            if(glass!=null)Destroy(glass);
        }
    }
}