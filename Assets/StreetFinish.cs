using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class StreetFinish {
    static readonly Dictionary<string,Material> loaded=new Dictionary<string,Material>();
    static readonly Dictionary<(Vector3,float),Mesh> uvMeshes=new Dictionary<(Vector3,float),Mesh>();
    static Texture2D Load(string id,string map){
        string file=Path.Combine(Application.streamingAssetsPath,"Surfaces",id+"_"+map+"_1k.jpg");
        var tex=new Texture2D(2,2,TextureFormat.RGB24,true,map!="diff");
        if(!ImageConversion.LoadImage(tex,File.ReadAllBytes(file),map!="rough"))throw new InvalidDataException(file);
        tex.wrapMode=TextureWrapMode.Repeat;tex.anisoLevel=8;return tex;
    }
    internal static Material Rubber(Color tint){
        var m=new Material(Get("asphalt_01")){color=tint};
        m.SetFloat("_BumpScale",.34f);m.SetFloat("_GlossMapScale",.31f);
        return m;
    }
    static Material Get(string id){
        if(loaded.TryGetValue(id,out var shared))return shared;
        var mat=new Material(Shader.Find("Standard")){name=id,mainTexture=Load(id,"diff")};
        var normal=Load(id,"nor_gl");
        mat.EnableKeyword("_NORMALMAP");mat.SetTexture("_BumpMap",normal);
        mat.SetFloat("_BumpScale",id=="red_bricks_02"?.78f:.54f);
        var rough=Load(id,"rough");
        var p=rough.GetPixels32();
        for(int i=0;i<p.Length;i++)p[i]=new Color32(0,0,0,(byte)(255-p[i].r));
        var smooth=new Texture2D(rough.width,rough.height,TextureFormat.RGBA32,true,true);
        smooth.SetPixels32(p);smooth.Apply(true,true);Object.Destroy(rough);
        mat.SetTexture("_MetallicGlossMap",smooth);mat.EnableKeyword("_METALLICGLOSSMAP");mat.SetFloat("_GlossMapScale",.72f);
        if(id=="terrazzo_tiles"){
            mat.color=new Color(1.31f,1.592f,1.846f);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap",mat.mainTexture);
            mat.SetColor("_EmissionColor",new Color(.278f,.371f,.458f));
            mat.SetFloat("_BumpScale",.27f);
        }
        mat.enableInstancing=true;loaded[id]=mat;return mat;
    }
    // World-size UVs on all six faces prevent the sides of deep buildings from stretching.
    static readonly Dictionary<(Vector3,float,Mesh),Mesh> mouldings=new Dictionary<(Vector3,float,Mesh),Mesh>();
    internal static void Veneer(Transform t,string id,float meters){
        var filter=t.GetComponent<MeshFilter>();
        if(filter.sharedMesh.vertexCount==24){Wrap(t,id,meters);return;}
        var source=filter.sharedMesh;
        var key=(source.bounds.size,meters,source);
        if(!mouldings.TryGetValue(key,out var cut)){
            cut=Object.Instantiate(source);
            var v=cut.vertices;var normals=cut.normals;var uv=new Vector2[v.Length];
            for(int i=0;i<v.Length;i++){
                var pt=v[i];var n=normals[i/49*49+24];
                if(Mathf.Abs(n.y)>.5f)uv[i]=new Vector2(pt.x,pt.z)/meters;
                else if(Mathf.Abs(n.x)>.5f)uv[i]=new Vector2(pt.z,pt.y)/meters;
                else uv[i]=new Vector2(pt.x,pt.y)/meters;
            }
            cut.uv=uv;cut.RecalculateTangents();mouldings[key]=cut;
        }
        filter.sharedMesh=cut;t.GetComponent<Renderer>().sharedMaterial=Get(id);
    }
    internal static void Wrap(Transform t,string id,float meters){
        var filter=t.GetComponent<MeshFilter>();
        if(filter==null||filter.sharedMesh==null||filter.sharedMesh.vertexCount!=24)return;
        var key=(t.localScale,meters);
        if(!uvMeshes.TryGetValue(key,out var mesh)){
            mesh=Object.Instantiate(filter.sharedMesh);
            var pos=mesh.vertices;var normal=mesh.normals;var uv=mesh.uv;
            for(int i=0;i<pos.Length;i++){
                var q=Vector3.Scale(pos[i]+Vector3.one*.5f,t.localScale);var n=normal[i];
                uv[i]=(Mathf.Abs(n.y)>.9f?new Vector2(q.x,q.z):Mathf.Abs(n.z)>.9f?new Vector2(-q.x*n.z,q.y):new Vector2(q.z*n.x,q.y))/meters;
            }
            mesh.uv=uv;mesh.RecalculateTangents();uvMeshes[key]=mesh;
        }
        filter.sharedMesh=mesh;
        t.GetComponent<MeshRenderer>().sharedMaterial=Get(id);
    }
    internal static void Apply(){
        CityArchitecture.DistrictEdge();
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
            var t=r.transform;var pos=t.position;
            if(Mathf.Abs(pos.x)>90||pos.z>135)continue;
            var name=r.name;
            if(t.gameObject.layer==9){
                if(name=="놀이터 바닥")PlaygroundFinish.Mat(t);
                else if(name.Contains("도로")||name.Contains("차도")||name.Contains("아스팔트")||name=="주변 지대")Wrap(t,"asphalt_01",3.2f);
                else if(name.Contains("보도")||name.Contains("인도")||name.Contains("보행로")||name.Contains("보행 연결"))Wrap(t,"herringbone_pavement_02",3.55f);
                else if(name=="낮은 지대"||name.Contains("경사로"))Wrap(t,"concrete_tiles_02",3.64f);
            }
            if(name=="서쪽 저층 주택"||name=="동쪽 상가"||name=="은하중학교 외벽"||name=="은하 제과점 외벽"||name=="문방구")
                Wrap(t,"red_bricks_02",2.44f);
            else if(name=="수학 학원"||name=="수학 학원 위층 외벽"||name=="큰길 맞은편 상가"||name.EndsWith(" 외벽")&&t.localScale.x>6)
                Wrap(t,"white_plaster_02",3.11f);
            else if(name.Contains("석재 건물 기단")||name.Contains("차도 경계석"))Wrap(t,"concrete_tiles_02",3.11f);
        }
        // Trees and tree grates sit off the crossing and the three original starting lanes.
        foreach(float x in new[]{-11.8f,-5.66f,5.15f,11.85f}){
            var p=new Vector3(x,-.019f,-13.124f);
            StreetTree.Build(p.x,p.z,p.y,x<0?5.43f:5.89f);
            Box("가로수 보호 덮개",p+Vector3.up*.019f,new Vector3(1.04f,.031f,1.041f),new Color(.188f,.205f,.183f));
            for(int j=0;j<9;j++)Box("덮개 배수홈",p+new Vector3(-.428f+.107f*j,.036f,0),new Vector3(.032f,.005f,.87f),new Color(.09f,.099f,.09f));
            var stem=new GameObject("가로수 줄기 충돌");stem.layer=8;stem.transform.position=p;
            var c=stem.AddComponent<CapsuleCollider>();c.height=2.75f;c.center=Vector3.up*1.375f;c.radius=.15f;
        }
        // Actual material depth at the academy threshold and the west corner return.
        var trim=new Color(.15f,.18f,.18f);
        for(int i=0;i<4;i++){
            var wall=Box("학원 기단 석재",new Vector3(-12.87f+i*.814f,.392f,-4.81f),new Vector3(.801f,.758f,.116f),trim);
            Wrap(wall,"concrete_tiles_02",2.36f);
        }
        for(int j=0;j<5;j++){
            float x=-12.4f+j*.72f;
            Box("학원 기다림 공간 창호",new Vector3(x,1.44f,-4.917f),new Vector3(.035f,1.307f,.084f),trim);
        }
    }
}
}
