using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    // Shallow, feathered light patches projected from each pane onto the waxed floor.
    // Separate the floors so an upper room cannot receive a lower window's light.
    void SunlitCorridors(){
        var shader=Shader.Find("Sprites/Default");if(shader==null)return;
        var light=new Material(shader){name="교내 창틀 투과광"};
        var texture=new Texture2D(64,64,TextureFormat.RGBA32,true);
        texture.wrapMode=TextureWrapMode.Clamp;
        for(int i=0;i<64;i++)for(int j=0;j<64;j++){
            float u=i/63f,v=j/63f;
            float edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));
            float fall=Mathf.SmoothStep(0,1,edge*14f)*(1-.42f*v);
            texture.SetPixel(i,j,new Color(1,.876f,.653f,.215f*fall));
        }
        texture.Apply(true,true);light.mainTexture=texture;
        for(int f=0;f<4;f++){
            var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
            void Pane(Vector3 p,float width,float length){
                int n=v.Count;
                for(int j=0;j<4;j++){
                    int a=j%2,b=j/2;
                    v.Add(p+new Vector3((a-.5f)*width-.674f*length*b,.009f,length*b));
                    uv.Add(new Vector2(a,b));
                }
                foreach(int k in new[]{0,2,1,1,2,3})ix.Add(k+n);
            }
            for(int k=0;k<10;k++){
                if(k==4||k==5||f==0&&(k==2||k==7)||f==3&&k>=8)continue;
                float cx=-36+8*k;
                var at=P(cx,f,-12.92f);
                for(int j=-1;j<=1;j++){
                    var patch=at+new Vector3(2.63f*j-.85f,0,0);
                    Pane(patch,2.57f,.78f);
                    Pane(patch+new Vector3(-.572f,0,.844f),2.57f,1.176f);
                }
            }
            var mesh=new Mesh{name="창호별 채광"};
            mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.UploadMeshData(true);
            var go=new GameObject("복도 유리창 투과광");go.transform.SetParent(School.transform,true);
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rr=go.AddComponent<MeshRenderer>();rr.sharedMaterial=light;
            rr.shadowCastingMode=ShadowCastingMode.Off;rr.receiveShadows=false;
        }
    }
    void SchoolCorridorTrim(){
        SunlitCorridors();
        for(int f=0;f<4;f++){
            Color tone=f==0?enamel:f==1?steelBlue:f==2?new Color(.477f,.304f,.179f):new Color(.264f,.235f,.34f);
            for(int wing=-1;wing<=1;wing+=2){
                var root=P(wing*20,f,-5);
                var fit=new SchoolMillwork(root);
                // Exposed structure at the corridor perimeter and over the locker bays.
                for(int q=1;q<=5;q++){
                    var p=P(wing*q*8,f,-13.64f);
                    fit.Piece(p,0,2.063f,0,.484f,2.074f,.562f,chalkWhite,.018f);
                    fit.Piece(p,0,.523f,0,.491f,1.046f,.578f,new Color(.591f,.653f,.599f),.026f);
                    fit.Piece(p,0,.075f,0,.512f,.127f,.594f,grout,.011f);
                    fit.Piece(p,0,1.036f,0,.506f,.071f,.592f,tone,.009f);
                    for(int j=0;j<2;j++){
                        float z=j==0?-8.22f:.56f;
                        fit.Piece(P(wing*q*8,f,z),0,2.978f,0,.384f,.223f,9.41f,warmWhite,.012f);
                    }
                }
                foreach(float z in new[]{-13.149f,-4.48f,3.697f}){
                    fit.Piece(P(wing*20,f,z),0,2.914f,0,43.18f,.354f,.386f,chalkWhite,.018f);
                    fit.Piece(P(wing*20,f,z),0,2.749f,0,43.17f,.028f,.399f,satin,.007f);
                }
                for(int k=0;k<4;k++){
                    if(f==0&&k==1||f==3&&wing>0&&k>=2)continue;
                    var win=P(wing*(12+8*k),f,-13.57f);
                    fit.Piece(win,0,.602f,0,8.24f,1.013f,.101f,new Color(.52f,.589f,.55f));
                    fit.Piece(win,0,1.118f,.024f,8.22f,.063f,.263f,stoneCap,.007f);
                    fit.Piece(win,0,.078f,.028f,8.28f,.116f,.094f,grout,.008f);
                    for(int j=-1;j<=1;j++){
                        var sash=win+new Vector3(j*2.609f,1.93f,-.132f);
                        fit.Piece(sash,0,0,0,2.581f,.045f,.067f,steelBlue,.005f);
                        fit.Piece(sash,1.29f,0,0,.042f,1.581f,.072f,steelBlue,.004f);
                        fit.Piece(sash,1.239f,-.178f,.051f,.033f,.231f,.041f,satin,.009f);
                    }
                }
                for(int k=0;k<4;k++){
                    if(f==3&&wing>0&&k>=2)continue;
                    var p=P(wing*(4+10*k),f,-10.53f);
                    fit.Piece(p,0,3.065f,0,.666f,.054f,.666f,grout,.012f);
                    fit.Piece(p,0,3.028f,0,.603f,.032f,.603f,warmWhite);
                    for(int j=0;j<12;j++)fit.Piece(p,0,3.008f,-.239f+j*.044f,.526f,.007f,.013f,satin);
                }
                fit.Done("복도 구조보와 창대, 환기시설",School.transform);
            }
            var center=P(0,f,-13.63f);
            var trim=new SchoolMillwork(center);
            for(int s=-1;s<=1;s+=2){
                trim.Piece(center,s*1.802f,1.224f,0,.156f,2.45f,.43f,steelBlue,.011f);
                trim.Piece(center,s*1.797f,1.224f,.213f,.058f,2.45f,.029f,satin,.006f);
                trim.Piece(center,s*5.71f,1.56f,-.13f,.469f,3.118f,.561f,warmWhite,.016f);
                trim.Piece(center,s*5.71f,.59f,-.13f,.485f,1.18f,.572f,tone,.011f);
                trim.Piece(center,s*5.71f,.112f,-.13f,.495f,.21f,.59f,steelBlue,.009f);
                var kiosk=center+Vector3.right*(s*5.073f);
                trim.Piece(kiosk,0,1.27f,-.203f,.687f,1.829f,.189f,steelBlue,.021f);
                trim.Piece(kiosk,0,1.27f,-.098f,.623f,1.764f,.031f,chalkWhite,.011f);
                trim.Piece(kiosk,0,1.549f,-.077f,.429f,.211f,.018f,bookRed,.007f);
                trim.Piece(kiosk,0,.988f,-.074f,.433f,.451f,.021f,bookRed,.006f);
                trim.Piece(kiosk,-.213f,1.307f,-.051f,.032f,.105f,.031f,steelBlue,.007f);
                var lamp=Shape("비상 표시등",PrimitiveType.Sphere,kiosk+new Vector3(0,1.936f,-.021f),new Vector3(.137f,.137f,.089f),berry);
                Words("소화전",kiosk+new Vector3(0,.99f,-.047f),.019f,true);
                School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
            }
            trim.Piece(center,0,2.408f,0,3.742f,.128f,.429f,steelBlue,.013f);
            trim.Done("중앙 계단 방화문틀과 양쪽 소화전",School.transform);
        }
    }
    static readonly Color stoneCap=new Color(.641f,.619f,.559f);
}
}