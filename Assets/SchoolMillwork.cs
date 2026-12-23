using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
 // Static, metre-sized detailing. One indexed mesh per architectural bay, no extra physics bodies.
 internal sealed partial class SchoolMillwork {
    static Texture2D atlas;
    static bool dirty;
    static Material finish;
    static readonly Dictionary<Color32,Vector2> swatches=new Dictionary<Color32,Vector2>();
    readonly List<Vector3> v=new List<Vector3>(),n=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<int> triangles=new List<int>();
    readonly Vector3 origin;
    internal SchoolMillwork(Vector3 point){origin=point;}
    static Vector2 Ink(Color tint){
        if(atlas==null){
            swatches.Clear();atlas=new Texture2D(64,64,TextureFormat.RGBA32,false);
            atlas.filterMode=FilterMode.Point;atlas.wrapMode=TextureWrapMode.Clamp;
            finish=new Material(Shader.Find("Standard")){name="은하중 도장 및 집기",mainTexture=atlas};
            finish.SetFloat("_Glossiness",.27f);
        }
        Color32 c=tint;
        if(swatches.TryGetValue(c,out var value))return value;
        int i=swatches.Count;
        if(i>=4096)return new Vector2(.5f/64,.5f/64);
        atlas.SetPixel(i%64,i/64,c);dirty=true;
        value=new Vector2((i%64+.5f)/64,(i/64+.5f)/64);
        swatches.Add(c,value);
        return value;
    }
    void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 normal,Vector2 tex,bool tri=false){
        int k=v.Count;
        bool flip=Vector3.Dot(Vector3.Cross(b-a,c-a),normal)<0;
        v.Add(a);v.Add(b);v.Add(c);if(!tri)v.Add(d);
        for(int j=0;j<(tri?3:4);j++){uv.Add(tex);n.Add(normal);}
        triangles.Add(k);triangles.Add(k+(flip?2:1));triangles.Add(k+(flip?1:2));
        if(!tri){triangles.Add(k);triangles.Add(k+(flip?3:2));triangles.Add(k+(flip?2:3));}
    }
    internal void WallStripe(Vector3 a,Vector3 b,float height,float side,Color color){
        var h=Vector3.up*height;
        a-=origin;b-=origin;
        Face(a,b,b+h,a+h,Vector3.right*side,Ink(color));
    }
    // Fully closed chamfered profile, including the triangular corners.
    internal void Slab(Vector3 p,Vector3 size,Color color,float bevel=0,float yaw=0){
        p-=origin;
        Vector3 h=size*.5f;
        float r=Mathf.Min(bevel,Mathf.Min(h.x,Mathf.Min(h.y,h.z))*.92f);
        Quaternion q=Quaternion.Euler(0,yaw,0);
        var tex=Ink(color);
        Vector3 Axis(int i)=>q*(i==0?Vector3.right:i==1?Vector3.up:Vector3.forward);
        for(int i=0;i<3;i++){
            int j=(i+1)%3,k=(i+2)%3;
            Vector3 a=Axis(i),b=Axis(j),c=Axis(k),u=b*(h[j]-r),w=c*(h[k]-r);
            for(int s=-1;s<=1;s+=2){
                var center=p+a*(h[i]*s);
                Face(center-u-w,center+u-w,center+u+w,center-u+w,a*s,tex);
                if(r<=0)continue;
                for(int t=-1;t<=1;t+=2){
                    var outer=center+u*t;
                    var inner=outer+(b*t-a*s)*r;
                    Face(outer-w,inner-w,inner+w,outer+w,(a*s+b*t).normalized,tex);
                    if(i!=0)continue;
                    for(int z=-1;z<=1;z+=2){
                        var tip=outer+w*z;
                        Face(tip,inner+w*z,tip+(c*z-a*s)*r,tip,(a*s+b*t+c*z).normalized,tex,true);
                    }
                }
            }
        }
    }
    internal void Piece(Vector3 at,float x,float y,float z,float width,float height,float depth,Color c,float edge=0,float yaw=0){
        Slab(at+new Vector3(x,y,z),new Vector3(width,height,depth),c,edge,yaw);
    }
    internal void Rod(Vector3 start,Vector3 end,float radius,Color tint,int sides=7){
        var axis=(end-start).normalized;
        var u=Vector3.Cross(axis,Mathf.Abs(axis.y)>.96f?Vector3.right:Vector3.up).normalized;
        var w=Vector3.Cross(axis,u);var tex=Ink(tint);start-=origin;end-=origin;
        Vector3 Rad(float angle)=>radius*(Mathf.Cos(angle)*u+Mathf.Sin(angle)*w);
        for(int i=0;i<sides;i++){
            var a=Rad(i*Mathf.PI*2/sides);var b=Rad((i+1)*Mathf.PI*2/sides);
            Face(start+a,start+b,end+b,end+a,(a+b).normalized,tex);
            Face(start,start+a,start+b,start,-axis,tex,true);
            Face(end,end+a,end+b,end,axis,tex,true);
        }
    }
    internal void Cup(Vector3 p,float bottom,float top,float height,Color color,int sections=12){
        var tex=Ink(color);p-=origin;
        var head=p+Vector3.up*height;
        for(int i=0;i<sections;i++){
            float a=i*Mathf.PI*2/sections,b=(i+1)*Mathf.PI*2/sections;
            var x=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var y=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            Face(p+bottom*x,p+bottom*y,head+top*y,head+top*x,((x+y)*height+Vector3.up*(bottom-top)*2).normalized,tex);
            Face(head,head+top*x,head+top*y,head,Vector3.up,tex,true);
            Face(p,p+bottom*x,p+bottom*y,p,Vector3.down,tex,true);
        }
    }
    internal void Done(string name,Transform parent){
        if(v.Count==0)return;
#if HELMOM_QA
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-joinery")>=0)AuditPanelFaces(name);
#endif
        if(dirty){atlas.Apply(false,false);dirty=false;}
        var mesh=new Mesh{name=name};
        if(v.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetNormals(n);mesh.SetTriangles(triangles,0);
        mesh.RecalculateBounds();mesh.UploadMeshData(true);
        var root=new GameObject(name);root.transform.SetParent(parent,true);root.transform.position=origin;
        root.AddComponent<MeshFilter>().sharedMesh=mesh;
        root.AddComponent<MeshRenderer>().sharedMaterial=finish;
    }
 }
}