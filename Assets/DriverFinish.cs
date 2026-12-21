using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class CarCabin {
 static void Footwell(float x){
    Part("운전석 바닥 패널",P(x,.056f,.742f),new Vector3(.846f,.114f,1.165f));
    Part("발판 가장자리",P(x,.092f,.159f),new Vector3(.819f,.066f,.148f));
    Part("운전석 고무매트",P(x,.119f,.721f),new Vector3(.781f,.02f,1.099f),1);
    for(int i=0;i<11;i++)
        Box("논슬립 매트 무늬",P(x,.129f,.331f+.034f*i),new Vector3(.582f,.003f,.007f),dark);
    foreach(float dx in new[]{-.157f,.125f,.273f}){
        float w=dx<0?.118f:dx>.2f?.055f:.137f;
        float z=dx<0?.589f:dx>.2f?.722f:.612f;
        float angle=dx<0?-36:-22;
        var pad=Part(dx<0?"왼발 받침":dx>.2f?"가속 페달":"브레이크 페달",P(x+dx,.245f,z),new Vector3(w,.164f,.032f));
        pad.rotation=Quaternion.Euler(-angle,0,0);
        DetailModels.Tube("페달 암",pad.position+Vector3.forward*.02f,P(x+dx,.534f,1.242f),.019f,metal);
        for(int j=0;j<5;j++){
            var tread=Box("페달 고무 패턴",pad.TransformPoint(0,-.05f+j*.025f,-.017f),new Vector3(w*.871f,.007f,.005f),metal);
            tread.rotation=pad.rotation;
        }
    }
 }
 static void DriverBelt(){
    // Route the strap over the coat and into the console buckle.
    Vector3 At(float x,float y,float z)=>P(-1.02f+x,y,-.121f+z);
    var path=new[]{
      At(-.463f,1.321f,-.481f),At(-.341f,1.215f,-.297f),
      At(-.231f,1.131f,-.042f),At(-.203f,1.098f,.027f),
      At(-.183f,1.066f,.064f),At(-.147f,1.022f,.089f),
      At(-.111f,.978f,.099f),At(-.074f,.934f,.114f),
      At(-.038f,.89f,.122f),At(-.002f,.846f,.132f),
      At(.034f,.802f,.138f),At(.071f,.758f,.14f),
      At(.111f,.714f,.144f),At(.158f,.676f,.146f),
      At(.203f,.65f,.137f),At(.243f,.629f,.069f),At(.303f,.577f,-.017f),At(.325f,.547f,-.052f)};
    var verts=new Vector3[2*path.Length];var uv=new Vector2[verts.Length];
    var triangles=new int[(path.Length-1)*12];int k=0;
    for(int i=0;i<path.Length;i++){
        var direction=(path[Mathf.Min(i+1,path.Length-1)]-path[Mathf.Max(i-1,0)]).normalized;
        var axis=Vector3.ProjectOnPlane(new Vector3(.77f,.63f,0),direction).normalized;
        int v=2*i;
        verts[v]=path[i]-path[0]-axis*.0225f;
        verts[v+1]=path[i]-path[0]+axis*.0225f;
        uv[v]=new Vector2(0,i);uv[v+1]=new Vector2(1,i);
        if(i==path.Length-1)continue;
        foreach(int d in new[]{0,1,2,2,1,3,0,2,1,2,3,1})triangles[k++]=v+d;
    }
    var ribbon=new Mesh{name="운전석 안전띠",vertices=verts,uv=uv,triangles=triangles};
    var norms=new Vector3[verts.Length];for(int j=0;j<norms.Length;j++)norms[j]=Vector3.forward;
    ribbon.normals=norms;ribbon.RecalculateBounds();
    var woven=new Material(cloth){color=new Color(.174f,.189f,.197f)};
    var t=FamilySedan.Skin(BuildParent,ribbon,woven);t.position=path[0];
    Part("금속 벨트 고리",path[path.Length-1]+Vector3.up*.016f,new Vector3(.031f,.043f,.048f),2);
 }
}
}