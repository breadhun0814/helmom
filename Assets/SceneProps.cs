using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace Sightline {
internal static class SceneProps {
    static readonly Dictionary<string,(Mesh mesh,Material mat)> cache=new Dictionary<string,(Mesh,Material)>();
    internal static Transform Put(string id,Vector3 ground,float height,float yaw=0,bool solid=false){
        if(!cache.TryGetValue(id,out var asset)){
            string path=Path.Combine(Application.streamingAssetsPath,"Props",id+".bytes");
            using(var r=new BinaryReader(File.OpenRead(path))){
                var mesh=FamilySedan.Read(r,id);
                var color=FamilySedan.Map(r,0);
                var mat=new Material(Shader.Find("Standard")){name=id,mainTexture=color};
                if(r.BaseStream.Position<r.BaseStream.Length){
                    var metal=FamilySedan.Map(r,1);
                    var normal=FamilySedan.Map(r,2);
                    mat.EnableKeyword("_NORMALMAP");mat.SetTexture("_BumpMap",normal);
                    mat.SetFloat("_BumpScale",.65f);
                    mat.EnableKeyword("_METALLICGLOSSMAP");mat.SetTexture("_MetallicGlossMap",metal);
                    mat.SetFloat("_GlossMapScale",id=="white-suv"||id=="white-city-car"?.8f:.62f);
                    mat.SetTexture("_OcclusionMap",metal);mat.SetFloat("_OcclusionStrength",.5f);
                }
                mesh.UploadMeshData(true);
                mat.enableInstancing=true;
                mat.SetFloat("_Glossiness",id=="shopping-cart"?.47f:.17f);
                asset=(mesh,mat);cache.Add(id,asset);
            }
        }
        var t=FamilySedan.Skin(District.BuildParent,asset.mesh,asset.mat);
        t.position=ground;t.rotation=Quaternion.Euler(0,yaw,0);
        t.localScale=Vector3.one*(height/asset.mesh.bounds.size.y);
        if(solid){t.gameObject.layer=8;t.gameObject.AddComponent<BoxCollider>();}
        return t;
    }
}
}