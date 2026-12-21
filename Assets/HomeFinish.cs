using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class BackgroundRefinement {
    static void HomeTrim(){
        var brown=new Color(.31f,.219f,.137f);
        void Skirt(float x,float z,float w,float d){
            var edge=Box("원목 걸레받이",H(x,.056f,z),new Vector3(w,.106f,d),brown);
            StreetFinish.Wrap(edge,"oak_veneer_02",1.499f);
            Box("걸레받이 상단 몰딩",H(x,.112f,z),new Vector3(w+.005f,.009f,d+.006f),brown);
        }
        foreach(float s in new[]{-1f,1f}){
            Skirt(5.414f*s,0,.038f,9.839f);
            Skirt(0,4.913f*s,10.83f,.044f);
        }
        Skirt(1.339f,-3.549f,.04f,2.752f);
        Skirt(1.339f,-.226f,.04f,1.256f);
        Skirt(3.386f,.377f,4.052f,.052f);
        Skirt(3.349f,.576f,4.164f,.044f);
        for(int m=0;m<3;m++){
            float x=-3.186f+m*1.202f;
            float y=1.69f+(m==1?.093f:0f);
            var outer=Box("거실 액자",H(x,y,-4.871f),new Vector3(.851f,.962f,.054f),iron);
            StreetFinish.Wrap(outer,"oak_veneer_02",.997f);
            Box("액자 매트",H(x,y,-4.839f),new Vector3(.794f,.908f,.012f),chalk);
            Box("판화 바탕",H(x,y,-4.828f),new Vector3(.644f,.761f,.006f),new Color(.819f,.792f,.704f));
            var sun=Shape("판화의 해",PrimitiveType.Cylinder,H(x+.104f*(m-1),y+.141f,-4.821f),new Vector3(.219f,.002f,.219f),m!=1?teal:new Color(.714f,.311f,.18f));
            sun.rotation=Quaternion.Euler(90,0,0);
            for(int layer=0;layer<3;layer++){
                var geom=new Mesh();var verts=new Vector3[50];var idx=new int[144];
                for(int i=0;i<=24;i++){
                    float a=i/24f;
                    float h=.294f-.073f*layer+.051f*Mathf.Sin(5.4f*a+layer+m)+.019f*Mathf.Sin(a*11+layer*7+m);
                    verts[i*2]=new Vector3(.644f*(a-.5f),0,0);
                    verts[i*2+1]=verts[i*2]+Vector3.up*h;
                    if(i==24)continue;
                    int j=i*6,lo=2*i;
                    idx[j]=lo;idx[j+1]=lo+2;idx[j+2]=lo+1;
                    idx[j+3]=lo+1;idx[j+4]=lo+2;idx[j+5]=lo+3;
                }
                geom.vertices=verts;geom.triangles=idx;geom.RecalculateNormals();
                var hill=new GameObject("겹산 판화",typeof(MeshFilter),typeof(MeshRenderer));
                hill.transform.SetParent(BuildParent,true);
                hill.transform.position=H(x,y-.38f,-4.815f+layer*.002f);
                hill.GetComponent<MeshFilter>().sharedMesh=geom;
                hill.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(null,Color.Lerp(teal,chalk,.52f-.217f*layer));
            }
        }
        foreach(float z in new[]{-.347f}){
            var socket=H(1.163f,1.205f,z);
            Panel("전등 스위치",socket,new Vector3(.026f,.138f,.082f),chalk);
            Panel("스위치 버튼",socket-Vector3.right*.016f,new Vector3(.009f,.092f,.059f),mid);
        }
        InteriorFinish.Furniture("침대 발치 매트",H(3.616f,.011f,-1.441f),new Vector3(1.516f,.02f,.587f),2);
        for(int j=0;j<2;j++)foreach(int s in new[]{-1,1})
            Box("매트 무늬",H(3.616f+s*(.654f+.031f*j),.022f,-1.441f),new Vector3(.014f,.002f,.574f),mid);
    }
}
}