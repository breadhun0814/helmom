using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class MoonGallery {
 static readonly Color ink=new Color(.109f,.149f,.168f), brass=new Color(.74f,.488f,.285f),chalk=new Color(.919f,.89f,.816f);
 // One continuous bronze ribbon per loop. Local coordinates leave the centre open.
 static void Orbit(Vector3 center,float radius,float angle,Color tint){
    var root=new GameObject("궤도 · 주조 금속").transform;
    root.SetParent(BuildParent,true);root.position=center;root.rotation=Quaternion.Euler(10,angle,-26);
    const int rows=80,cols=14;
    var mesh=new Mesh();var pts=new Vector3[rows*cols];var faces=new int[pts.Length*6];
    for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){
        float a=2*Mathf.PI*i/rows,b=2*Mathf.PI*j/cols;
        int k=i*cols+j,l=((i+1)%rows)*cols+j;
        float r=1+.105f*Mathf.Cos(b);
        pts[k]=new Vector3(.76f*r*Mathf.Cos(a),r*Mathf.Sin(a),.136f*Mathf.Sin(b))*radius;
        int m=i*cols+(j+1)%cols,n=((i+1)%rows)*cols+(j+1)%cols;
        faces[6*k]=k;faces[6*k+1]=l;faces[6*k+2]=m;
        faces[6*k+3]=m;faces[6*k+4]=l;faces[6*k+5]=n;
    }
    mesh.vertices=pts;mesh.triangles=faces;mesh.RecalculateNormals();mesh.UploadMeshData(true);
    root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
    var mat=new Material(Shader.Find("Standard")){color=tint};
    mat.SetFloat("_Glossiness",.54f);mat.SetFloat("_Metallic",.47f);
    root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
 }
 static void Exhibit(Vector3 p,float r){
    float h=r>1?.46f:.84f;
    var baseStone=Box("궤도 · 석재 좌대",p+Vector3.up*h*.5f,new Vector3(r*1.78f,h,r*1.68f),chalk,8);
    StreetFinish.Wrap(baseStone,"concrete_tiles_02",1.38f);
    var c=p+Vector3.up*(h+r*.986f);
    Orbit(c,r,24,brass);Orbit(c-Vector3.up*r*.35f,r*.68f,115,new Color(.174f,.398f,.391f));
    Box("궤도 · 명패",p+new Vector3(0,h*.69f,-r*.84f-.018f),new Vector3(.32f,.102f,.026f),brass);
 }
 internal static void Plaza(){
    const float y=-1.345f;
    var paving=Box("달빛 광장 석판",new Vector3(39.15f,y-.065f,24),new Vector3(27.7f,.13f,7.8f),chalk,9);
    StreetFinish.Wrap(paving,"concrete_tiles_02",3.24f);
    foreach(int j in new[]{-1,1}){
        var path=Box("미술관 유도 띠",new Vector3(38+j*1.26f,y+.003f,24),new Vector3(.127f,.008f,7.78f),ink);
        StreetFinish.Wrap(path,"red_bricks_02",1.9f);
    }
    Exhibit(new Vector3(31,y,24.12f),1.4f);
    Exhibit(new Vector3(45,y,24.12f),1.17f);
    foreach(int side in new[]{-1,1}){
        float x=38+side*10.54f;
        var p=new Vector3(x,y,23.48f);
        var bed=Box("정원 화강암 화단",p+Vector3.up*.217f,new Vector3(3.44f,.434f,1.85f),ink,8);
        StreetFinish.Wrap(bed,"concrete_tiles_02",1.68f);
        Box("화단 흙",p+Vector3.up*.432f,new Vector3(3.25f,.049f,1.61f),new Color(.206f,.144f,.091f));
        StreetTree.Build(x,23.48f,y+.431f,4.65f);
        StreetTree.Hedge(p+Vector3.up*.59f,new Vector3(3.19f,.43f,1.53f));
        SceneProps.Put("slatted-park-bench",new Vector3(x,y,21.68f),.84f,180,true);
    }
 }
 internal static void Facade(Vector3 o,float width){
    var wall=Box("달빛미술관 석회암 외피",o+new Vector3(0,6.105f,.113f),new Vector3(width,6.35f,.691f),chalk);
    StreetFinish.Wrap(wall,"concrete_tiles_02",3.17f);
    var m=new SchoolMillwork(o);
    m.Piece(o,0,2.94f,-.28f,width+.14f,.186f,1.31f,ink,.013f);
    m.Piece(o,0,2.901f,-.947f,width+.118f,.038f,.043f,brass);
    for(int i=-1;i<=1;i++){
        float x=i*6.84f;
        m.Piece(o,x,6.21f,-.274f,4.92f,5.36f,.104f,ink);
        Print(o+new Vector3(x,6.21f,-.35f),4.66f,5.09f,i+1,0);
        foreach(int s in new[]{-1,1})for(int j=0;j<4;j++)
            m.Piece(o,x+s*(2.54f+.205f*j),6.21f,-.407f,.081f,5.3f,.39f,brass,.006f);
    }
    m.Done("미술관 차양과 청동 루버",BuildParent);
 }

 // Three screen-printed landscapes, reused outside and in the exhibition.
 static Material[] art=new Material[3];
 static void Print(Vector3 p,float w,float h,int index,float yaw){
    if(!art[index]){
        const int n=384;
        var img=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,anisoLevel=4};
        var pixels=new Color32[n*n];
        var sky=index==0?new Color(.917f,.411f,.237f):index==1?new Color(.088f,.189f,.295f):new Color(.167f,.478f,.46f);
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float x=(i+.5f)/n,y=(j+.5f)/n;
            Color c=Color.Lerp(chalk,sky,y*1.26f);
            float dx=x-.36f-.153f*index,dy=y-.693f;
            if(dx*dx+dy*dy<.026f)c=index==1?chalk:new Color(1,.844f,.527f);
            for(int k=0;k<4;k++){
                float a=3.51f*index+k*1.29f+x*(5+k);
                if(y<.448f-k*.104f+.108f*Mathf.Sin(a)+.043f*Mathf.Sin(2.27f*a))
                    c=Color.Lerp(sky,ink,.24f+k*.24f);
            }
            pixels[j*n+i]=c*(.969f+.061f*((i*389+j*167+i*j*11)%257)/256f);
        }
        img.SetPixels32(pixels);img.Apply(true,true);
        art[index]=TexturedMaterial(img,Color.white);
    }
    var obj=Box("판화 · 우리 동네의 밤",p,new Vector3(w,h,.032f),chalk);
    obj.rotation=Quaternion.Euler(0,yaw,180);
    obj.GetComponent<Renderer>().sharedMaterial=art[index];
 }
 internal static void Interior(float x,float y){
    var o=new Vector3(x,y,0);
    var m=new SchoolMillwork(o);
    foreach(int s in new[]{-1,1}){
        m.Piece(o,s*6.644f,2.61f,0,.055f,.043f,12.49f,ink);
        for(int j=0;j<3;j++){
            float z=(j-1)*4.29f;
            m.Piece(o,s*7.716f,1.48f,z,.102f,1.834f,2.697f,ink,.009f);
            m.Piece(o,s*7.65f,1.48f,z,.039f,1.776f,2.643f,chalk);
            Print(o+new Vector3(s*7.61f,1.48f,z),2.39f,1.53f,s==1?j:2-j,s*90);
            m.Piece(o,s*7.699f,1.23f,z+1.63f,.044f,.141f,.245f,chalk);
            for(int k=-1;k<=1;k++)m.Piece(o,s*7.671f,1.23f+k*.019f,z+1.63f,.016f,.006f,.154f,ink);
            var lamp=o+new Vector3(s*6.644f,2.592f,z);
            var axis=new Vector3(s*.132f,-.146f,0);
            m.Rod(lamp,lamp+axis,.081f,ink,14);
            m.Rod(lamp+axis,lamp+axis*1.085f,.064f,new Color(1,.947f,.769f),14);
        }
        Exhibit(o+new Vector3(4.1f*s,0,2.38f*s),.73f);
        var seat=o+new Vector3(3.91f*s,0,-2.18f*s);
        var top=Box("관람용 참나무 벤치",seat+Vector3.up*.433f,new Vector3(.624f,.087f,2.2f),brass,8);
        StreetFinish.Wrap(top,"oak_veneer_02",1.83f);
        foreach(int k in new[]{-1,1})m.Piece(seat,0,.197f,k*.834f,.54f,.394f,.087f,ink,.009f);
    }
    // Exhibition title and a naturally lit slatted feature behind the guide.
    for(int i=0;i<20;i++)
        m.Piece(o,-6.9f+.19f*i,1.406f,7.323f,.126f,2.48f,.103f,i%3==0?brass:new Color(.457f,.307f,.209f),.007f);
    Sign("기획전   |   우리 동네의 밤",o+new Vector3(-5.11f,1.919f,7.196f),.205f,chalk,ink,3.157f);
    SceneProps.Put("potted-pilea-plant",o+new Vector3(-6.84f,0,6.86f),1.02f,33);
    m.Done("전시실 조명과 액자",BuildParent);
 }
}
}