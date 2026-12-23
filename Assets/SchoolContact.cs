using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    // Continuous falloff along fixed wall junctions. Openings are explicitly masked.
    void ContactEdges(){
        var mat=FloorFinish.Contact();
        if(mat==null)return;
        for(int f=0;f<4;f++){
            var points=new List<Vector3>();
            var uv=new List<Vector2>();
            var triangles=new List<int>();
            var origin=P(0,f,0);
            void Shade(Vector3 a,Vector3 b,Vector3 fall,float strength){
                int k=points.Count;
                points.Add(a-origin);points.Add(b-origin);
                points.Add(b+fall-origin);points.Add(a+fall-origin);
                float inner=.50f-.48f*Mathf.Sqrt(1-Mathf.Sqrt(strength));
                uv.Add(new Vector2(.499f,inner));uv.Add(new Vector2(.501f,inner));
                uv.Add(new Vector2(.501f,0));uv.Add(new Vector2(.499f,0));
                triangles.AddRange(new[]{k,k+1,k+2,k+2,k+3,k});
            }
            void Edge(Vector3 a,Vector3 b,Vector3 toward,float height){
                var near=Vector3.up*(height+.003f);
                Shade(a+near,b+near,toward*.45f,.45f);
                Shade(a+near,b+near,toward*.084f,.3f);
                var high=Vector3.up*3.091f;
                Shade(a+high,b+high,toward*.39f,.32f);
            }
            int count=f==3?10:5;
            for(int r=0;r<count;r++){
                if(f<3&&r==4)continue;
                float width=80f/count;
                float left=-40+r*width+.104f;
                float right=left+width-.208f;
                var a=P(left,f,4.164f);var b=P(right,f,4.164f);
                var c=P(right,f,13.819f);var d=P(left,f,13.819f);
                Edge(a,d,Vector3.right,.025f);Edge(b,c,Vector3.left,.025f);
                Edge(d,c,Vector3.back,.025f);
                bool twin=f==3||f==2&&r<2;
                if(twin)Edge(a+Vector3.right*2.05f,b-Vector3.right*2.05f,Vector3.forward,.025f);
                else{
                    var mid=(a+b)*.5f;
                    Edge(a,mid-Vector3.right*1.15f,Vector3.forward,.025f);
                    Edge(b,mid+Vector3.right*1.15f,Vector3.forward,.025f);
                }
            }
            for(int i=0;i<10;i++){
                if(i==4||i==5||f==0&&(i==2||i==7)||f==3&&i>7)continue;
                var p=P(-36+i*8,f,-13.55f);
                Shade(p+new Vector3(-4.31f,.004f,0),p+new Vector3(4.31f,.004f,0),Vector3.forward*.74f,.41f);
            }
            var root=new GameObject("학교 바닥과 벽 접합부 음영",typeof(MeshFilter),typeof(MeshRenderer));
            root.transform.SetParent(School.transform,true);root.transform.position=origin;
            var mesh=new Mesh();mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
            mesh.RecalculateBounds();mesh.UploadMeshData(true);
            root.GetComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=root.GetComponent<MeshRenderer>();renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
    }
}
}