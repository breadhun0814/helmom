using UnityEngine;
using System.Collections.Generic;
using static Sightline.District;
namespace Sightline {
internal static class LaundryClothes {
    static readonly Color wire=new Color(.45f,.48f,.48f),wood=new Color(.59f,.395f,.222f),
        thread=new Color(.75f,.73f,.68f),tag=new Color(.94f,.91f,.76f);
    static readonly Color[] fabric={new Color(.64f,.699f,.742f),new Color(.205f,.261f,.304f),
        new Color(.728f,.585f,.474f),new Color(.452f,.52f,.441f),new Color(.802f,.78f,.74f)};
    static readonly Mesh[] patterns=new Mesh[3];
    static Mesh Cut(int type){
        if(patterns[type])return patterns[type];
        var vertices=new List<Vector3>();var faces=new List<int>();var uv=new List<Vector2>();
        const int count=24;
        void Tube(Vector4[] rows){
            int start=vertices.Count;
            for(int j=0;j<rows.Length;j++){
                var ring=rows[j];
                for(int k=0;k<=count;k++){
                    float t=k*Mathf.PI*2/count;
                    float wave=1+.074f*Mathf.Sin(7*t+ring.y*2.8f)+.065f*Mathf.Cos(5*t+type);
                    vertices.Add(new Vector3(ring.x+ring.z*Mathf.Cos(t),ring.y+.005f*Mathf.Sin(3*t),ring.w*wave*Mathf.Sin(t)));
                    uv.Add(new Vector2(k/(float)count,.94f+ring.y));
                    if(j==0||k==count)continue;
                    int a=start+j*(count+1)+k;
                    faces.Add(a);faces.Add(a-count-1);faces.Add(a+1);
                    faces.Add(a+1);faces.Add(a-count-1);faces.Add(a-count);
                }
            }
        }
        float end=-.68f-type*.105f;
        Tube(new[]{new Vector4(0,.021f,.002f,.002f),new Vector4(0,.015f,.083f,.058f),new Vector4(0,-.052f,.09f,.072f),
            new Vector4(0,-.105f,.231f,.075f),new Vector4(0,-.224f,.223f,.081f),new Vector4(0,-.42f,.201f,.071f),
            new Vector4(0,end,.214f,.087f),new Vector4(0,end-.014f,.002f,.002f)});
        foreach(float s in new[]{-1,1})Tube(new[]{new Vector4(s*.181f,-.09f,.027f,.027f),
            new Vector4(s*.209f,-.121f,.044f,.065f),new Vector4(s*.237f,-.211f,.056f,.065f),
            new Vector4(s*.254f,-.418f,.052f,.057f),new Vector4(s*.249f,-.649f,.042f,.052f),
            new Vector4(s*.249f,-.67f,.001f,.001f)});
        var mesh=new Mesh{name="의류 입체 패턴"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);
        mesh.SetTriangles(faces,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        return patterns[type]=mesh;
    }
    internal static void Rack(float x,float y,float z){
        var pos=new Vector3(x,y,z);
        var rack=new SchoolMillwork(pos);
        foreach(float s in new[]{-1,1}){
            var foot=pos+new Vector3(s*.855f,.078f,0);
            rack.Rod(foot,foot+Vector3.up*1.608f,.025f,wire);
            rack.Rod(foot-Vector3.forward*.296f,foot+Vector3.forward*.296f,.026f,wire);
            foreach(float dz in new[]{-.264f,.264f}){
                var pivot=foot+new Vector3(0,-.036f,dz);
                rack.Rod(pivot-Vector3.right*.018f,pivot+Vector3.right*.018f,.043f,Color.black);
            }
        }
        var center=pos+Vector3.up*1.68f;
        rack.Rod(center-Vector3.right*.89f,center+Vector3.right*.89f,.022f,wire,12);
        var solid=new GameObject("세탁물 이동 행거"){layer=ObstacleLayer};
        solid.transform.SetParent(BuildParent,true);solid.transform.position=pos+Vector3.up*.84f;
        solid.AddComponent<BoxCollider>().size=new Vector3(1.762f,1.68f,.56f);
        for(int i=0;i<7;i++){
            var anchor=center+new Vector3((i-3)*.228f,-.128f,0);
            var rot=Quaternion.Euler(0,67+7*Mathf.Sin(i*2+z),0);
            Vector3 Local(float a,float b,float d=0)=>anchor+rot*new Vector3(a,b,d);
            var hook=anchor;
            for(int k=0;k<=10;k++){
                float angle=-1.37f+k*.487f;
                Vector3 pt=anchor+new Vector3(.036f*Mathf.Cos(angle),.128f+.036f*Mathf.Sin(angle),0);
                rack.Rod(hook,pt,.005f,wire);hook=pt;
            }
            foreach(float side in new[]{-1,1})rack.Rod(anchor,Local(side*.218f,-.105f),.012f,wood);
            int kind=(i+Mathf.Abs(Mathf.RoundToInt(z)))%3;
            var cloth=new GameObject("수선 완료 셔츠");cloth.transform.SetParent(BuildParent,true);
            cloth.transform.SetPositionAndRotation(anchor,rot);
            cloth.AddComponent<MeshFilter>().sharedMesh=Cut(kind);
            cloth.AddComponent<MeshRenderer>().sharedMaterial=PlayerBody.Fabric(PhotoArt.Wear[kind],fabric[(i+kind)%5]);
            rack.Rod(Local(0,.006f,-.06f),Local(-.043f,-.112f,-.099f),.002f,thread);
            rack.Slab(Local(-.043f,-.14f,-.099f),new Vector3(.042f,.066f,.003f),tag,0,rot.eulerAngles.y);
            for(int n=0;n<5;n++){
                var button=Local(0,-.143f-.094f*n,-.097f);
                rack.Rod(button,button+rot*Vector3.forward*.016f,.006f,thread);
            }
        }
        rack.Done("세탁소 옷걸이와 보관증",BuildParent);
    }
}
}