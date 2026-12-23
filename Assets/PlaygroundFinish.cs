using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class PlaygroundFinish {
    internal static void UpperWalk(){
        // Full-depth return from the end of the road to the brick wall.
        // The left end butts against the stair curb, the right end against the shop.
        const float x0=5.57f,x1=12.25f,z0=5f,z1=6.786f;
        float x=(x0+x1)*.5f,z=(z0+z1)*.5f;
        var slab=Box("계단 옆 콘크리트 옹벽",new Vector3(x,-.739f,z),
            new Vector3(x1-x0,1.354f,z1-z0),Color.white,9);
        StreetFinish.Wrap(slab,"concrete_tiles_02",2.561f);
        var paving=Box("옹벽 상부 보도",new Vector3(x,-.02f,z),new Vector3(x1-x0,.084f,z1-z0),Color.white,9);
        StreetFinish.Wrap(paving,"herringbone_pavement_02",3.55f);
        var trim=new Color(.253f,.291f,.303f);
        // A short return guard protects the drop where the masonry ends.
        var curb=Box("옹벽 끝 연석",new Vector3(11.011f,.103f,6.704f),
            new Vector3(2.454f,.17f,.157f),trim,8);
        StreetFinish.Wrap(curb,"concrete_tiles_02",1.42f);
        var guard=Box("추락 방지 난간 경계",new Vector3(11.011f,.605f,6.701f),
            new Vector3(2.454f,.91f,.141f),trim,8);
        guard.GetComponent<Renderer>().enabled=false;
        var m=new SchoolMillwork(new Vector3(x,0,z));
        for(int j=0;j<=14;j++){
            float px=9.856f+.164f*j;
            m.Rod(new Vector3(px,.183f,6.70f),new Vector3(px,.974f,6.70f),j%7==0?.033f:.014f,trim,10);
        }
        foreach(float h in new[]{.311f,.976f})
            m.Rod(new Vector3(9.782f,h,6.70f),new Vector3(12.239f,h,6.70f),h>.5f?.042f:.021f,trim,12);
        var g=new Vector3(x,0,6.291f);
        m.Piece(g,0,.026f,0,6.396f,.009f,.156f,trim);
        for(int i=-62;i<=62;i++)
            m.Piece(g,.051f*i,.033f,0,.024f,.006f,.142f,new Color(.459f,.46f,.432f));
        m.Done("놀이터 옹벽 난간과 우수 배수구",BuildParent);
    }
    // Keep the existing collision plane. Four submeshes cover all 180 bevelled rubber tiles.
    internal static void Mat(Transform floor){
        var render=floor.GetComponent<MeshRenderer>();
        render.sharedMaterial=TexturedMaterial(Texture2D.whiteTexture,new Color(.086f,.121f,.109f));
        var obj=new GameObject("놀이터 탄성 고무 타일",typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(BuildParent,false);
        obj.transform.position=new Vector3(3.2f,-1.37f,9.85f);
        var verts=new List<Vector3>();
        var uv=new List<Vector2>();
        var indices=new List<int>[4];
        var materials=new Material[4];
        var palette=new[]{new Color(1.15f,1.66f,1.34f),new Color(1.12f,1.55f,1.28f),new Color(1.98f,1.19f,.87f),new Color(1.86f,1.11f,.82f)};
        for(int i=0;i<4;i++){
            indices[i]=new List<int>();
            materials[i]=StreetFinish.Rubber(palette[i]);
        }
        for(int z=0;z<15;z++)for(int x=0;x<12;x++){
            float u=(x+.5f)*.55f,v=(z+.5f)*.50f;
            bool landing=x>=5&&x<=8&&z<=8;
            var tris=indices[(landing?2:0)+((x*11+z*3+z*x*5)%7<3?1:0)];
            int first=verts.Count;
            void Corner(float a,float b,float h){
                verts.Add(new Vector3(u+a,h,v+b));
                uv.Add(new Vector2(u+a,v+b)/2.31f);
            }
            void Rim(float w,float d,float h){
                Corner(-w,-d,h);Corner(-w,d,h);Corner(w,d,h);Corner(w,-d,h);
            }
            Rim(.273f,.248f,.0002f);
            Rim(.269f,.244f,.0047f);
            for(int j=0;j<4;j++){
                int a=first+j,b=first+(j+1)%4;
                tris.Add(a);tris.Add(b);tris.Add(b+4);
                tris.Add(a);tris.Add(b+4);tris.Add(a+4);
            }
            for(int j=1;j<3;j++){
                tris.Add(first+4);tris.Add(first+4+j);tris.Add(first+5+j);
            }
        }
        var m=new Mesh{name="충격 흡수 매트"};
        m.SetVertices(verts);m.SetUVs(0,uv);m.subMeshCount=4;
        for(int i=0;i<4;i++)m.SetTriangles(indices[i],i);
        m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
        obj.GetComponent<MeshFilter>().sharedMesh=m;
        obj.GetComponent<MeshRenderer>().sharedMaterials=materials;
    }
    internal static void BackWall(){
        var zinc=new Color(.437f,.451f,.438f);
        var shade=new Color(.115f,.13f,.124f);
        var brick=Box("놀이터에 면한 벽돌 마감",new Vector3(2.754f,.509f,9.55f),new Vector3(.018f,2.987f,8.734f),Color.white);
        StreetFinish.Wrap(brick,"red_bricks_02",2.53f);
        var drain=13.615f;
        DetailModels.Tube("빗물 홈통",new Vector3(2.845f,-1.206f,drain),new Vector3(2.845f,2.045f,drain),.104f,zinc);
        foreach(float h in new[]{-.78f,.66f,1.88f}){
            DetailModels.Tube("홈통 고정 밴드",new Vector3(2.845f,h,drain),new Vector3(2.845f,h+.039f,drain),.121f,shade);
            Box("홈통 벽체 고정쇠",new Vector3(2.804f,h+.02f,drain),new Vector3(.09f,.035f,.188f),zinc);
        }
        DetailModels.Tube("홈통 하부 엘보",new Vector3(2.845f,-1.176f,drain),new Vector3(2.98f,-1.32f,drain),.114f,zinc);
        Box("우수받이",new Vector3(2.992f,-1.394f,drain),new Vector3(.314f,.022f,.38f),shade);
        for(int i=-4;i<=4;i++)
            Box("집수정 격자",new Vector3(2.992f,-1.376f,drain+i*.038f),new Vector3(.307f,.012f,.017f),zinc);
        foreach(float z in new[]{10.215f,12.35f}){
            Box("지하 창틀",new Vector3(2.785f,.988f,z),new Vector3(.063f,.68f,1.425f),shade);
            Box("망입 유리",new Vector3(2.82f,.988f,z),new Vector3(.014f,.608f,1.348f),new Color(.284f,.361f,.368f));
            Box("창대",new Vector3(2.823f,.64f,z),new Vector3(.163f,.044f,1.538f),zinc);
            for(int j=-2;j<=2;j++)Box("고정 창살",new Vector3(2.847f,.988f,z+j*.255f),new Vector3(.032f,.665f,j==0?.039f:.017f),zinc);
            Box("가로대",new Vector3(2.832f,1.126f,z),new Vector3(.028f,.024f,1.415f),shade);
        }
    }
}
}