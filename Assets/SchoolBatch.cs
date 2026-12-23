using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void BatchSchool(){
#if HELMOM_QA
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-district-review")>=0){
            PlaneAudit();
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-joinery")>=0){
                PlaneAudit(true);
                SchoolMillwork.PanelReport();
            }
        }
#endif
        bool bundle=true;
#if HELMOM_QA
        bundle=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-loose")<0;
#endif
        var parts=new Dictionary<(Material,int,int,int),List<MeshFilter>>();
        var moving=new HashSet<Transform>();
        foreach(var f in Fixtures)if(f.Target)moving.Add(f.Target);
        var fixedMaterials=new HashSet<Material>();
        for(int i=0;i<7;i++)fixedMaterials.Add(SchoolMaterials.Get(i));
        var root=School.transform;
        foreach(Transform t in root){
            if(!t.gameObject.activeSelf||moving.Contains(t)||t.childCount!=0)continue;
            var r=t.GetComponent<MeshRenderer>();
            if(!r||!r.enabled||(!fixedMaterials.Contains(r.sharedMaterial)&&!(bundle&&(r.sharedMaterial==deskFoot||r.sharedMaterial==seatFoot)))||r.HasPropertyBlock())continue;
            var m=t.GetComponent<MeshFilter>();
            if(!m||!m.sharedMesh||(m.sharedMesh.name!="Cube"&&!(bundle&&t.name=="책상 강관 다리"))||!m.sharedMesh.isReadable)continue;
            var p=t.position;
            bool leg=t.name=="책상 강관 다리"||r.sharedMaterial==deskFoot||r.sharedMaterial==seatFoot;
            int cell=leg?4:12;
            var key=(r.sharedMaterial,Mathf.FloorToInt(p.x/cell),Mathf.FloorToInt((p.y+.15f)/FloorHeight),Mathf.FloorToInt(p.z/cell));
            if(!parts.TryGetValue(key,out var group))parts[key]=group=new List<MeshFilter>();
            group.Add(m);
        }
        int count=0,batches=0;
        foreach(var group in parts.Values){
            if(group.Count<5||group.Count>1800)continue;
            int vertices=0;
            foreach(var part in group)vertices+=part.sharedMesh.vertexCount;
            if(vertices>65000)continue;
            var src=new CombineInstance[group.Count];
            for(int i=0;i<src.Length;i++){
                src[i].mesh=group[i].sharedMesh;
                src[i].transform=root.worldToLocalMatrix*group[i].transform.localToWorldMatrix;
            }
            var mesh=new Mesh{name="교내 고정 마감"};
            mesh.CombineMeshes(src,true,true);
            if(mesh.vertexCount==0){Object.Destroy(mesh);continue;}
            mesh.UploadMeshData(true);
            var obj=new GameObject(mesh.name);
            obj.transform.SetParent(root,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=group[0].GetComponent<MeshRenderer>().sharedMaterial;
            foreach(var m in group)m.GetComponent<MeshRenderer>().enabled=false;
            batches++;count+=group.Count;
        }
        Debug.Log("CAMPUS batches "+count+" -> "+batches);
    }
}
}