using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal static class FloorFinish {
    static Material shade, tile;
    internal static Material Contact(){
        if(shade!=null)return shade;
        var shader=Shader.Find("Sprites/Default")??Shader.Find("UI/Default");
        if(shader==null)return null;
        var tex=new Texture2D(64,64,TextureFormat.RGBA32,true);
        for(int y=0;y<64;y++)for(int x=0;x<64;x++){
            float dx=(x-31.5f)/31f,dy=(y-31.5f)/31f;
            float r=Mathf.Clamp01(1-dx*dx-dy*dy);
            tex.SetPixel(x,y,new Color(.055f,.049f,.043f,r*r*.41f));
        }
        tex.wrapMode=TextureWrapMode.Clamp;tex.Apply(true,true);
        shade=new Material(shader){mainTexture=tex};
        return shade;
    }
    internal static void Shade(Transform root){
        if(Contact()==null)return;
        var points=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
        void Patch(Vector3 at,float w,float d){
            int first=points.Count;
            for(int i=0;i<4;i++){
                int x=i&1,z=i>>1;
                points.Add(root.InverseTransformPoint(at+new Vector3((x-.5f)*w,0,(z-.5f)*d)));uv.Add(new Vector2(x,z));
            }
            foreach(int i in new[]{0,2,1,1,2,3})ix.Add(first+i);
        }
        foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
            string name=r.name;
            if(name=="성형 플라스틱 의자 좌판"||name=="학원 쿠션 좌판"||name=="학교 책상 연녹색 라미네이트 상판"||
               name=="학생 책상 상판"||name=="school-backpack"||name=="wooden-dining-chair"||name=="oak-dining-table"||
               name=="modern-gray-sofa"||name=="double-bed-with-headboard"||name=="white-top-freezer-refrigerator"||
               name=="tv-stand-cabinet"||name=="주방 하부장"||name=="sliding-door-wardrobe"||name=="wooden-shoe-cabinet"||
               name=="책상 금속 다리"||name=="세면대 지지대"||name=="학생 의자 곡면 좌판"||name=="모서리를 다듬은 책상 상판"||
               name=="office-desk-chair"||name=="개인 서랍장"||name=="세탁기 본체"||name=="제과대 목재장"||name=="진열대 뒤 철판"||
               name=="약품 진열장 뒤판"||name=="metal-school-locker"||name=="급식실 긴 의자"||name=="원목 테이블"||name=="급식 식탁"||
               name=="office-photocopier"||name=="upright-piano"||name=="adjustable-hospital-bed"||name=="벤치 하부"||name=="shopping-cart"){
                var b=r.bounds;var p=b.center;float y=p.y;
                if(Physics.Raycast(new Vector3(p.x,y+.05f,p.z),Vector3.down,out var h,2,1<<9)){
                    var size=b.size;
                    Patch(h.point+Vector3.up*.005f,size.x*1.75f+.35f,size.z*1.75f+.38f);
                }
            }
        }
        if(points.Count==0)return;
        var node=new GameObject("실내 가구 접지 그림자",typeof(MeshFilter),typeof(MeshRenderer));
        node.transform.SetParent(root,false);
        var mesh=new Mesh();mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);
        mesh.RecalculateBounds();node.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=node.GetComponent<MeshRenderer>();renderer.sharedMaterial=shade;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    internal static Material Ceramic(float width,float height,bool ceiling=false){
        if(tile==null){
            var tex=new Texture2D(512,512,TextureFormat.RGBA32,true);
            var pixels=new Color32[512*512];var rand=new System.Random(8893);
            for(int j=0;j<512;j++)for(int i=0;i<512;i++){
                int a=i%128,b=j%128;
                int g=Mathf.Min(a,127-a,b,127-b);
                int tone=g==0?128:g==1?191:214+rand.Next(-6,6);
                if(rand.Next(100)<4&&g>2)tone-=rand.Next(9,39);
                pixels[j*512+i]=new Color32((byte)tone,(byte)(tone+2),(byte)(tone+1),255);
            }
            tex.SetPixels32(pixels);tex.anisoLevel=8;tex.Apply(true,true);tile=District.TexturedMaterial(tex,Color.white);
            tile.SetFloat("_Glossiness",.32f);
        }
        var mat=new Material(tile);
        mat.mainTextureScale=new Vector2(width,height)/(ceiling?2.4f:1.39f);
        if(ceiling){mat.SetFloat("_Glossiness",.07f);mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",Color.white*.13f);}
        return mat;
    }
}
}
