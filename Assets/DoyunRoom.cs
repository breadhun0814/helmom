using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class BackgroundRefinement {
 static void Bedroom(){
    void Partition(Vector3 at,Vector3 size){
        var wall=Box("침실 칸막이",at,size,chalk,8);StreetFinish.Wrap(wall,"beige_wall_001",2.72f);
    }
    Partition(H(1.25f,1.58f,-3.557f),new Vector3(.149f,3.16f,2.801f));
    Partition(H(1.25f,1.58f,-.238f),new Vector3(.149f,3.16f,1.42f));
    Partition(H(1.25f,2.726f,-1.552f),new Vector3(.149f,.898f,1.23f));
    Partition(H(3.36f,1.58f,.478f),new Vector3(4.254f,3.16f,.155f));
    foreach(float z in new[]{-2.158f,-.944f})Oak("침실 문선",H(1.25f,1.15f,z),new Vector3(.21f,2.3f,.071f));
    Oak("침실 상부 문선",H(1.25f,2.276f,-1.551f),new Vector3(.21f,.072f,1.254f));
    var slider=new GameObject("침실 미닫이 문짝").transform;
    slider.SetParent(BuildParent,true);
    slider.position=H(1.136f,0,-1.551f);
    Oak("침실 미닫이",slider.position+Vector3.up*1.119f,new Vector3(.061f,2.218f,1.208f)).SetParent(slider,true);
    foreach(int side in new[]{-1,1}){
        var slot=slider.position+new Vector3(side*.033f,1.023f,.458f);
        Panel("매립 손잡이",slot,new Vector3(.012f,.178f,.049f),mid).SetParent(slider,true);
        Panel("손잡이 홈",slot+Vector3.right*side*.007f,new Vector3(.005f,.143f,.033f),iron).SetParent(slider,true);
        foreach(float z in new[]{-.538f,.538f})
            Panel("문짝 모서리 세로대",slider.position+new Vector3(side*.032f,1.119f,z),new Vector3(.006f,2.211f,.015f),mid).SetParent(slider,true);
    }
    slider.gameObject.AddComponent<SlidingLeaf>().StartAt(slider.position,-1.187f,true);
    Panel("침실 레일",H(1.136f,2.25f,-2.114f),new Vector3(.093f,.061f,2.504f),mid);
    SceneProps.Put("double-bed-with-headboard",H(3.119f,0,-3.631f),1.12f,0,true);
    SceneProps.Put("sliding-door-wardrobe",H(4.989f,.005f,-3.654f),2.329f,-90,true);
    Oak("침대 협탁",H(1.773f,.261f,-4.203f),new Vector3(.549f,.522f,.571f),8);
    SceneProps.Put("bedside-table-lamp",H(1.775f,.522f,-4.193f),.493f);
    Bulb(H(1.815f,1.022f,-4.001f),3.655f,.934f,new Color(1,.684f,.385f));
    Oak("도윤의 작업대",H(2.695f,.773f,-.081f),new Vector3(1.899f,.057f,.759f),8);
    Oak("왼쪽 서랍통",H(2.013f,.371f,-.065f),new Vector3(.443f,.741f,.684f),8);
    for(int i=0;i<3;i++){
        Panel("문구 서랍",H(2.014f,.157f+.23f*i,-.421f),new Vector3(.427f,.213f,.039f),chalk);
        Panel("서랍 손잡이",H(2.014f,.213f+.23f*i,-.455f),new Vector3(.113f,.018f,.043f),iron);
    }
    Oak("작업대 측판",H(3.567f,.377f,-.066f),new Vector3(.048f,.749f,.664f),8);
    SceneProps.Put("office-desk-chair",H(2.664f,.003f,-.886f),1.098f,-17,true);
    SceneProps.Put("desk-lamp",H(3.269f,.802f,-.019f),.452f,236);
    Bulb(H(3.086f,1.192f,-.226f),1.884f,.482f,new Color(1,.859f,.627f));
    SceneProps.Put("school-backpack",H(3.964f,.002f,-.712f),.476f,193);
    SceneProps.Put("stack-of-books",H(4.784f,1.289f,.167f),.213f,17);
    SceneProps.Put("desk-globe",H(4.662f,2.076f,.173f),.373f,130);
    var shades=new[]{teal,chalk,iron,new Color(.581f,.257f,.145f),new Color(.237f,.342f,.486f),mid};
    Shape("필통",PrimitiveType.Cylinder,H(2.963f,.863f,.113f),new Vector3(.098f,.062f,.099f),iron);
    for(int k=0;k<6;k++)DetailModels.Tube("색연필",H(2.945f+k*.006f,.835f,.11f),H(2.897f+k*.023f,1.007f+k%3*.013f,.116f+.015f*Mathf.Sin(k)),.009f,shades[k],false);
    Panels();
    DetailModels.Tube("샤프",H(2.288f,.809f,-.204f),H(2.322f,.809f,-.062f),.009f,iron,false);
    DetailModels.Tube("샤프 촉",H(2.288f,.809f,-.204f),H(2.286f,.809f,-.214f),.004f,mid);
    Panel("지우개",H(2.351f,.811f,-.052f),new Vector3(.041f,.015f,.022f),chalk);
    Panel("지우개 종이",H(2.344f,.812f,-.052f),new Vector3(.024f,.016f,.023f),teal);
    foreach(float x in new[]{4.11f,5.167f})Oak("책장 옆판",H(x,1.052f,.196f),new Vector3(.048f,2.104f,.357f),8);
    for(int k=0;k<6;k++){
        float y=.088f+.394f*k;
        Oak("책장 선반",H(4.638f,y,.192f),new Vector3(1.048f,.031f,.355f),8);
        if(k==5)break;
        for(int j=0;j<10-k;j++){
            float h=.227f+.063f*(.5f+.5f*Mathf.Sin(k*2+j*11));
            float x=4.191f+j*.079f;
            Panel("교과서와 만화책",H(x,y+.018f+h*.5f,.137f),new Vector3(.073f,h,.214f),shades[(k*5+j)%6]);
            Box("책등 라벨",H(x,y+.088f,.026f),new Vector3(.056f,.019f,.004f),chalk);
        }
    }
 }
 static void CurtainLining(int side){
    const int nx=36,ny=24;
    var v=new Vector3[(nx+1)*(ny+1)];
    var uv=new Vector2[v.Length];var ix=new int[nx*ny*6];
    int k=0;
    for(int r=0;r<=ny;r++)for(int j=0;j<=nx;j++){
        float u=j/(float)nx,t=r/(float)ny;
        float band=Mathf.SmoothStep(0,1,Mathf.Abs(t-.39f)*1.61f);
        float fold=(u*6+.13f*Mathf.Sin(t*7))*2*Mathf.PI;
        float inner=Mathf.Lerp(.921f,.079f,band);
        float x=Mathf.Lerp(inner,1.383f,u);
        int a=r*(nx+1)+j;
        v[a]=new Vector3(side*x,.324f+2.524f*t-.019f*Mathf.Cos(fold),.105f+.034f*Mathf.Sin(fold));
        uv[a]=new Vector2(2*u,t*4);
        if(r<ny&&j<nx){
            int b=a+1,c=a+nx+1,d=c+1;
            ix[k++]=a;ix[k++]=side>0?c:b;ix[k++]=side>0?b:c;
            ix[k++]=b;ix[k++]=side>0?c:d;ix[k++]=side>0?d:c;
        }
    }
    var mesh=new Mesh{name="안감",vertices=v,uv=uv,triangles=ix};
    mesh.RecalculateNormals();mesh.RecalculateBounds();
    var curtain=new GameObject("커튼 안감",typeof(MeshRenderer),typeof(MeshFilter)).transform;
    curtain.SetParent(BuildParent,true);curtain.position=H(2,0,4.564f);
    curtain.GetComponent<MeshFilter>().sharedMesh=mesh;
    var linen=new Material(InteriorFinish.Material(2)){color=new Color(.862f,.843f,.809f)};
    curtain.GetComponent<Renderer>().sharedMaterial=linen;
 }
 static void Lookout(){
    foreach(float x in new[]{.931f,1.994f,3.061f})
        Panel("발코니 창틀",H(x,1.9f,4.848f),new Vector3(.074f,1.662f,.119f),mid);
    foreach(float y in new[]{1.088f,2.681f})
        Panel("하이새시",H(2,y,4.842f),new Vector3(2.191f,.089f,.134f),chalk);
    var curtain=SceneProps.Put("window-curtains",H(2,.265f,4.564f),2.697f,180);
    curtain.localScale=Vector3.Scale(curtain.localScale,new Vector3(1.279f,1,.78f));
    // A continuous lining closes the irregular gaps between individual fabric folds.
    for(int side=-1;side<=1;side+=2)CurtainLining(side);
    SceneProps.Put("wooden-shoe-cabinet",H(1.991f,.003f,3.979f),.803f,180,true);
    SceneProps.Put("potted-pilea-plant",H(3.991f,.002f,4.05f),1.206f);
    var rear=H(2,1.234f,3.621f);var front=H(2,1.416f,4.184f);
    DetailModels.Tube("망원경 본체",rear,front,.117f,iron);
    var aim=(front-rear).normalized;
    DetailModels.Tube("경통",rear+aim*.097f,front-aim*.066f,.124f,chalk,false);
    DetailModels.Tube("접안렌즈",rear-aim*.092f,rear,.059f,iron,false);
    DetailModels.Tube("렌즈",rear-aim*.096f,rear-aim*.092f,.044f,teal,false);
    for(int i=0;i<3;i++){
        float a=i*2.0944f;
        DetailModels.Tube("삼각대",H(2,1.275f,3.933f),H(2+Mathf.Sin(a)*.194f,.812f,3.971f+Mathf.Cos(a)*.181f),.024f,mid);
    }
    DetailModels.Tube("각도 조절 손잡이",H(2,1.228f,3.937f),H(1.799f,1.04f,3.601f),.02f,iron);
 }
}
}