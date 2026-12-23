using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal static class StreetBatch {
    // Only architectural details with immutable transforms and materials.
    // Door leaves, cast, lights, shutters, hiding props and effects stay independent.
    static readonly HashSet<string> fixedParts=new HashSet<string>{
        "원경 아파트 기둥","발코니 난간 살","금속창과 깊은 유리","창틀 아래 빗물 턱",
        "유리창 가운데 세로살","타일 돌기","창호 분할","석재 물끊기","측면 창호 프레임",
        "상하 창호 분할","이중 유리","창호 중앙 프레임","아파트 남측 창틀","롤 블라인드 하단",
        "아파트 창 세로 프레임","배관 고정구","환기 루버","경계석 줄눈","우수구 덮개",
        "투입구","호수판","우편함 잠금쇠","생활도로 횡단보도","아파트 창 가로 프레임",
        "원경 아파트 발코니","발코니 측면 난간","아파트 남측 창유리","빗물받이 주철 살",
        "배경동 창호","콘크리트 층띠","보차도 화강석 경계석","주차장 도색","빗물받이",
        "주택 창틀","콘크리트 층 경계","쇼윈도 안쪽 마감","상가 복층 유리","덮개 배수홈",
        "상가 보차도 경계석","측구 그레이팅","아파트 입체 창유리","발코니 레일",
        "발코니 하단 레일","발코니 바닥 단차","보행자 점형블록","미서기창"
    };
    internal static void Bake(){
        var buckets=new Dictionary<(Material,int,int,int,int),List<MeshFilter>>();
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
            var t=r.transform;
            if(t.parent||t.childCount!=0||!r.enabled||r.forceRenderingOff||!fixedParts.Contains(t.name))continue;
            if(!r.sharedMaterial||r.HasPropertyBlock()||r.sharedMaterial.renderQueue>2500||r.sharedMaterials.Length!=1)continue;
            var f=r.GetComponent<MeshFilter>();
            if(!f||!f.sharedMesh||!f.sharedMesh.isReadable||f.sharedMesh.vertexCount!=24||f.sharedMesh.subMeshCount!=1)continue;
            var p=t.position;
            if(Mathf.Abs(p.x)>92||p.z>142||t.localToWorldMatrix.determinant<=0)continue;
            var key=(r.sharedMaterial,Mathf.FloorToInt(p.x/16),Mathf.FloorToInt(p.y/12),Mathf.FloorToInt(p.z/16),t.gameObject.layer);
            if(!buckets.TryGetValue(key,out var group))buckets[key]=group=new List<MeshFilter>();
            group.Add(f);
        }
        int pieces=0,output=0;
        foreach(var group in buckets.Values){
            if(group.Count<4||group.Count>2000)continue;
            var sample=group[0].GetComponent<MeshRenderer>();
            var src=new CombineInstance[group.Count];
            bool consistent=true;
            for(int i=0;i<group.Count;i++){
                var r=group[i].GetComponent<MeshRenderer>();
                consistent&=r.shadowCastingMode==sample.shadowCastingMode&&r.receiveShadows==sample.receiveShadows;
                src[i].mesh=group[i].sharedMesh;
                src[i].transform=group[i].transform.localToWorldMatrix;
            }
            if(!consistent)continue;
            var mesh=new Mesh{name="가로변 고정 마감"};
            mesh.CombineMeshes(src,true,true);
            if(mesh.vertexCount==0){Object.Destroy(mesh);continue;}
            mesh.UploadMeshData(true);
            var obj=new GameObject(mesh.name){layer=sample.gameObject.layer};
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=sample.sharedMaterial;
            renderer.shadowCastingMode=sample.shadowCastingMode;
            renderer.receiveShadows=sample.receiveShadows;
            foreach(var part in group)part.GetComponent<MeshRenderer>().enabled=false;
            pieces+=group.Count;output++;
        }
        Debug.Log("STREET fixed meshes "+pieces+" -> "+output);
    }
}
}