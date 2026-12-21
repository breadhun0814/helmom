using UnityEngine;
using System.Collections.Generic;
using static Sightline.District;
namespace Sightline {
internal static partial class BackgroundRefinement {
    // Four pencil panels on Do-yun's pin board, built as one small mesh.
    static void Panels(){
        Oak("연필 스케치판",H(2.632f,1.411f,.339f),new Vector3(1.488f,.696f,.046f));
        var pts=new List<Vector3>();var tri=new List<int>();
        for(int j=0;j<4;j++){
            float x=2.107f+j*.35f;
            Box("네 컷 원고 "+(j+1),H(x,1.426f,.311f),new Vector3(.308f,.431f,.003f),chalk);
            Shape("압정",PrimitiveType.Sphere,H(x,1.621f,.306f),Vector3.one*.021f,j==3?teal:iron);
            void Stroke(float a,float b,float u,float v,float w=.0021f){
                var start=H(x+a,1.423f+b,.307f);var end=H(x+u,1.423f+v,.307f);
                var n=Vector3.Cross(end-start,Vector3.forward).normalized*w*.5f;
                int k=pts.Count;
                pts.Add(start+n);pts.Add(start-n);pts.Add(end+n);pts.Add(end-n);
                tri.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});
            }
            void Oval(float u,float v,float w,float h,float a=0,float b=360,float pen=.0022f){
                for(int i=0;i<24;i++){
                    float f=Mathf.Lerp(a,b,i/24f)*Mathf.Deg2Rad,g=Mathf.Lerp(a,b,(i+1)/24f)*Mathf.Deg2Rad;
                    Stroke(u+Mathf.Cos(f)*w,v+Mathf.Sin(f)*h,u+Mathf.Cos(g)*w,v+Mathf.Sin(g)*h,pen);
                }
            }
            foreach(int s in new[]{-1,1}){
                Stroke(-.135f,s*.172f,.135f,s*.172f);
                Stroke(.135f*s,-.172f,.135f*s,.172f);
            }
            if(j<2){
                float y=j==0?.051f:-.071f;
                Stroke(-.123f,.127f,-.048f,.113f,.007f);
                Stroke(-.048f,.113f,-.039f,.078f,.007f);
                Stroke(-.039f,.078f,-.078f,.068f,.007f);
                Stroke(-.078f,.068f,-.123f,.081f,.007f);
                Oval(.011f,y,.014f,.014f,119,297);
                Oval(.064f,y-.03f,.014f,.014f,298,479);
                Stroke(.018f,y+.013f,.071f,y-.017f);
                Stroke(.004f,y-.013f,.057f,y-.043f);
                Stroke(-.103f,-.134f,.111f,-.134f,.004f);
                if(j==1)for(int i=0;i<4;i++)Stroke(.008f+.024f*i,.091f,.023f+.024f*i,.012f-.014f*i);
            }else{
                Stroke(-.107f,-.113f,.108f,-.113f,.006f);
                Stroke(-.097f,-.118f,-.097f,-.164f);
                Stroke(.098f,-.118f,.098f,-.164f);
                float y=j==2?.019f:-.033f;
                Oval(0,y,.078f,.072f);
                Oval(0,y+.009f,.078f,.066f,8,174,.01f);
                for(int i=-3;i<=3;i++)Stroke(.017f*i,y+.055f,.017f*i-.006f,y+.035f,.005f);
                foreach(int s in new[]{-1,1}){
                    if(j==2)Oval(.032f*s,y,.007f,.011f,0,360,.004f);
                    else Oval(.032f*s,y,.017f,.007f,180,360);
                    Stroke(.039f*s,y-.065f,.077f*s,-.108f,.004f);
                }
                Oval(0,y-.031f,.011f,.006f);
                if(j==3)for(int i=0;i<2;i++){
                    float u=.027f+i*.046f,v=.07f+i*.041f;
                    Stroke(u,v,u+.029f,v);Stroke(u+.029f,v,u,v-.027f);Stroke(u,v-.027f,u+.029f,v-.027f);
                }
            }
        }
        var mesh=new Mesh();mesh.SetVertices(pts);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();
        var go=new GameObject("도윤이 그린 분필 이야기",typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(BuildParent,true);
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        go.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(null,iron);
    }
}
}