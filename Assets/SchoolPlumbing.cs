using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    Transform Bowl(string name,Vector3 p,float radius,float depth,float zScale){
        bool sink=zScale<1;
        const int n=64;
        var v=new List<Vector3>();var t=new List<int>();
        void Ring(float r,float height,float square=0){
            int first=v.Count;
            for(int j=0;j<n;j++){
                float a=j*Mathf.PI*2/n,dx=Mathf.Cos(a),dz=Mathf.Sin(a);
                float k=1/Mathf.Pow(Mathf.Pow(Mathf.Abs(dx),10)+Mathf.Pow(Mathf.Abs(dz),10),.1f);
                v.Add(new Vector3(dx*radius*Mathf.Lerp(r,1.36f*k,square),height,dz*radius*zScale*Mathf.Lerp(r,1.54f*k,square)));
                if(first==0)continue;
                int b=first+j,c=first+(j+1)%n;
                t.Add(b-n);t.Add(c-n);t.Add(c);
                t.Add(b-n);t.Add(c);t.Add(b);
            }
        }
        Ring(0,-depth);Ring(.18f,-depth);Ring(.47f,-.91f*depth);Ring(.71f,-.65f*depth);Ring(.86f,-.37f*depth);
        Ring(.91f,-.015f);Ring(.94f,.001f);Ring(.975f,.009f);
        if(sink){
            Ring(1,.012f,.16f);Ring(1,.012f,.96f);Ring(1,.007f,1);
            Ring(1,-.031f,1);Ring(1,-.037f,.97f);Ring(1,-.039f,.18f);
        }else{
            Ring(1.014f,.01f);Ring(1.045f,.005f);Ring(1.05f,-.033f);
        }
        Ring(.96f,-depth*.48f);Ring(.79f,-depth*.81f);Ring(.55f,-depth*1.09f);
        Ring(.27f,-depth*1.17f);Ring(0,-depth*1.17f);
        var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetTriangles(t,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);
        var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        o.transform.SetParent(School.transform,true);o.transform.position=p;
        o.GetComponent<MeshFilter>().sharedMesh=mesh;
        o.GetComponent<Renderer>().sharedMaterial=Porcelain;
        var g=new SchoolMillwork(p);
        if(sink){
            g.Cup(p+Vector3.down*depth,.038f,.036f,.006f,grout,24);
            g.Cup(p+Vector3.down*(depth-.006f),.027f,.026f,.005f,satin,24);
            for(int j=0;j<6;j++){
                float a=Mathf.PI*j/3;
                g.Cup(p+new Vector3(.017f*Mathf.Sin(a),.011f-depth,.017f*Mathf.Cos(a)),.003f,.003f,.0015f,navy,6);
            }
            g.Cup(p+new Vector3(.368f,.01f,0),.045f,.034f,.028f,satin,16);
            g.Cup(p+new Vector3(.368f,.026f,0),.032f,.024f,.253f,grout,18);
            g.Piece(p,.325f,.324f,0,.145f,.019f,.039f,satin,.006f);
            g.Piece(p,.371f,.303f,0,.047f,.038f,.041f,grout,.006f);
            g.Cup(p+new Vector3(.014f,.198f,0),.018f,.024f,.041f,satin);
            g.Piece(p,.219f,.272f,.38f,.049f,.007f,.039f,sea,.002f);
            g.Piece(p,.22f,.122f,.311f,.068f,.101f,.006f,sea);
            g.Piece(p,.125f,.282f,.38f,.143f,.017f,.029f,grout,.004f);
            g.Piece(p,.061f,.271f,.38f,.021f,.021f,.028f,grout,.003f);
        }else{
            g.Cup(p+Vector3.down*(depth-.006f),.139f,.13f,.006f,new Color(.541f,.674f,.697f),32);
        }
        g.Done(name+" 부속",School.transform);
        return o.transform;
    }
}
}