using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void SchoolGrounds(){
        CampusLandscape();
        CampusBoundary();
        Vector3 door=P(0,0,-43);
        var stone=new Color(.66f,.616f,.535f);
        var line=new Color(.923f,.909f,.789f);
        var wall=new Color(.654f,.347f,.266f);
        var blue=new Color(.139f,.283f,.341f);
        var sand=new Color(.689f,.493f,.306f);
        void Strip(string name,Vector3 point,float width,float height,float depth,Color color){
            ColorPart(name,point,new Vector3(width,height,depth),color);
        }
        void Stripe(Vector3 a,Vector3 b,float width,Color color){
            Vector3 d=b-a;
            ColorPart("코트 라인",(a+b)*.5f,new Vector3(width,.007f,d.magnitude+.009f),color).rotation=Quaternion.LookRotation(d);
        }
        void Circle(Vector3 p,float radius,float start,float end){
            Vector3 Edge(float t)=>p+new Vector3(Mathf.Sin(t),0,Mathf.Cos(t))*radius;
            for(int i=0;i<36;i++)Stripe(Edge(Mathf.Lerp(start,end,i/36f)),Edge(Mathf.Lerp(start,end,(i+1)/36f)),.061f,line);
        }
        // The stair enclosure faces the courtyard. Leave the central opening clear.
        for(int s=-1;s<=1;s+=2){
            foreach(float dx in new[]{3.14f,6.36f}){
                var pilaster=ColorPart("본관 현관 벽돌 기둥",door+new Vector3(s*dx,7.108f,-.256f),new Vector3(1.061f,14.18f,.51f),wall);
                StreetFinish.Wrap(pilaster,"red_bricks_02",2.34f);
            }
            for(int level=0;level<4;level++){
                var win=door+new Vector3(s*4.83f,level*FloorHeight+1.86f,-.228f);
                Strip("계단실 외부 창틀",win,2.68f,2.15f,.195f,navy);
                for(int k=-1;k<=1;k++)Strip("계단실 반사 유리",win+new Vector3(k*.853f,0,-.123f),.812f,2.01f,.049f,blue);
                Strip("계단실 가로 창틀",win+new Vector3(0,.465f,-.16f),2.67f,.061f,.034f,stone);
                Strip("돌출 창턱",win+new Vector3(0,-1.127f,-.081f),3.373f,.098f,.442f,stone);
            }
            for(int j=0;j<5;j++){
                var flag=door+new Vector3(s*(9.615f+j*1.025f),0,-2.194f);
                var bed=ColorPart("화단 낮은 담",flag+Vector3.up*.211f,new Vector3(1.024f,.422f,1.15f),stone,true);
                StreetFinish.Wrap(bed,"concrete_tiles_02",1.17f);
                var guard=bed.GetComponent<BoxCollider>();
                guard.center=new Vector3(0,.497f,0);guard.size=new Vector3(1,1.994f,1);
                Strip("관목 흙",flag+Vector3.up*.433f,1.024f,.025f,.919f,new Color(.213f,.17f,.128f));
                StreetTree.Hedge(flag+Vector3.up*.674f,new Vector3(1.04f,.54f,.689f));
            }
            var marker=door+new Vector3(s*2.34f,1.414f,-.287f);
            Strip("현관 고정 유리",marker,.52f,2.833f,.145f,blue);
            Strip("출입문 세로틀",marker+Vector3.right*s*.25f,.041f,2.844f,.161f,navy);
            foreach(float y in new[]{-.793f,.491f})Strip("현관 유리 시인성 띠",marker+new Vector3(0,y,-.09f),.51f,.057f,.035f,line);
        }
        Strip("현관 캐노피",door+new Vector3(0,3.021f,-1.356f),7.77f,.247f,3.29f,navy);
        Strip("현관 캐노피 조명",door+new Vector3(0,2.885f,-1.407f),6.74f,.04f,.422f,chalkWhite);
        Strip("학교 현판 테두리",door+new Vector3(0,4.257f,-.315f),5.06f,1.14f,.279f,navy);
        Words("은 하 중 학 교",door+new Vector3(0,4.257f,-.473f),.119f,true);
        var dial=door+new Vector3(0,11.31f,-.241f);
        Shape("본관 시계 베젤",PrimitiveType.Cylinder,dial,new Vector3(2.931f,.098f,2.931f),navy).rotation=Quaternion.Euler(90,0,0);
        Shape("본관 시계판",PrimitiveType.Cylinder,dial+Vector3.back*.112f,new Vector3(2.711f,.045f,2.711f),line).rotation=Quaternion.Euler(90,0,0);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            ColorPart("시계 인덱스",dial+new Vector3(Mathf.Sin(a)*1.15f,Mathf.Cos(a)*1.15f,-.17f),new Vector3(.049f,.196f,.026f),navy).rotation=Quaternion.Euler(0,0,-i*30);
        }
        ColorPart("시침",dial+new Vector3(-.361f,.181f,-.192f),new Vector3(.082f,.811f,.031f),navy).rotation=Quaternion.Euler(0,0,63.43f);
        Strip("분침",dial+new Vector3(0,-.57f,-.209f),.057f,1.148f,.043f,berry);
        Strip("학교 지붕 코핑",door+new Vector3(0,14.175f,-.253f),12.8f*SchoolScale,.22f,.619f,stone);
        for(int j=0;j<10;j++){
            if(j==4||j==5)continue;
            var panel=P(-36+j*8,0,-14)+Vector3.back*.215f;
            for(int f=0;f<4;f++){
                if(f==0&&(j==2||j==7))continue;
                var slab=ColorPart("운동장 쪽 벽돌 하단",panel+Vector3.up*(f*FloorHeight+.593f),new Vector3(8*SchoolScale-.028f,1.14f,.17f),wall);
                StreetFinish.Wrap(slab,"red_bricks_02",2.34f);
                Strip("외벽 창문 물끊기",panel+Vector3.up*(f*FloorHeight+1.143f),8*SchoolScale-.01f,.081f,.331f,stone);
                for(int v=-1;v<=1;v++)Strip("외부 창틀 보강",panel+new Vector3(v*2.47f,f*FloorHeight+1.99f,0),.088f,1.72f,.133f,blue);
            }
        }
        var boundary=P(0,0,-67.72f);
        var baseWall=B("운동장 남쪽 담장",boundary+Vector3.up*.39f,new Vector3(99.15f,.78f,.38f),2);
        StreetFinish.Wrap(baseWall,"concrete_tiles_02",2.25f);
        Strip("담장 두겁",boundary+Vector3.up*.81f,100*SchoolScale,.088f,.54f,stone);
        foreach(float h in new[]{.93f,1.45f,1.96f})
            Strip("펜스 가로대",boundary+Vector3.up*h,100*SchoolScale,.052f,.064f,blue);
        for(int j=-100;j<=100;j++){
            bool post=j%5==0;
            Strip("운동장 펜스",boundary+new Vector3(j*.5f*SchoolScale,1.42f,0),post?.095f:.033f,post?1.33f:1.09f,post?.095f:.033f,blue);
        }
        for(int j=-7;j<=7;j++)
            StreetTree.Build(P(j*6.8f,0,0).x,P(0,0,-71-(j%2)).z,-.18f,6.1f+Mathf.Abs(j*7%5)*.713f);
        foreach(int s in new[]{-1,1}){
            foreach(int x in new[]{11,30,37}){
                var bed=P(s*x,0,-17);
                var kerb=B("현관 화단",bed+Vector3.up*.18f,new Vector3(4.42f,.42f,1.8f),2);
                StreetFinish.Wrap(kerb,"concrete_tiles_02",1.1f);
                Strip("화단 흙",bed+Vector3.up*.4f,4.45f,.05f,1.62f,new Color(.17f,.13f,.09f));
                StreetTree.Build(bed.x,bed.z,.42f,4.7f+x*.026f);
            }
        }
        var pitchMat=TexturedMaterial(PhotoArt.GetSurface(PhotoArt.Surface.Concrete),sand);
        pitchMat.mainTextureScale=new Vector2(16,11);
        foreach(Transform slab in School.transform)if(slab.name=="운동장 흙바닥")slab.GetComponent<Renderer>().sharedMaterial=pitchMat;
        foreach(int s in new[]{-1,1}){
            SceneProps.Put("soccer-goal-net",P(s*23,0,-55),2.38f,-90*s,true);
            Stripe(P(s*23,0,-45)+Vector3.up*.017f,P(s*23,0,-65)+Vector3.up*.017f,.087f,line);
            Stripe(P(-23,0,-55+s*10)+Vector3.up*.017f,P(23,0,-55+s*10)+Vector3.up*.017f,.087f,line);
            for(int j=0;j<5;j++){
                var elm=P(s*(s>0&&j<3?40:44),0,-25-9*j);
                StreetTree.Build(elm.x,elm.z,-.06f,5.83f+Mathf.Sin(j*9+s)*.78f);
            }
            for(int j=0;j<2;j++)Seating(P(s*32,0,-51-j*8),-90*s,false);
        }
        Circle(P(0,0,-55)+Vector3.up*.018f,5.35f,0,Mathf.PI*2);
        // Hall interior. Court paint lies above the wood finish, below the player.
        var court=P(58,0,-33);
        var floor=School.transform.Find("체육관 바닥");
        if(floor!=null)floor.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(0);
        Stripe(court+new Vector3(0,.024f,-7.3f),court+new Vector3(0,.024f,7.3f),.062f,line);
        Circle(court+Vector3.up*.024f,2.17f,0,Mathf.PI*2);
        for(int s=-1;s<=1;s+=2){
            Circle(court+new Vector3(s*6.642f,.025f,0),1.799f,0,2*Mathf.PI);
            Circle(court+new Vector3(s*9.265f,.024f,0),6.129f,0,-s*Mathf.PI);
            for(int edge=-1;edge<=1;edge+=2)Strip("골밑 구역",court+new Vector3(s*8.65f,.014f,edge*1.79f),3.979f,.012f,.061f,blue);
            foreach(float x in new[]{-8.4f,0,8.4f}){
                var p=court+new Vector3(x,0,s*(12*SchoolScale-2.46f));
                if(s<0&&x!=0)Seating(p,0,true);
                if(x==0&&s>0)continue;
                Strip("체육관 창틀",p+new Vector3(0,4.7f,s*2.303f),7.295f,2,.144f,navy);
                for(int i=-2;i<=2;i++)Strip("체육관 채광창",p+new Vector3(i*1.405f,4.7f,s*2.213f),1.322f,1.868f,.041f,new Color(.648f,.758f,.759f));
            }
            for(int j=-4;j<=4;j++)Strip("벽면 보호 패드",court+new Vector3(s*12*SchoolScale-.24f,1.035f,j*2.92f),.184f,2.06f,2.876f,blue);
        }
        for(int i=-3;i<=3;i++){
            Strip("체육관 천장 트러스",court+new Vector3(0,6.641f,i*4.35f),24*SchoolScale-.25f,.359f,.184f,navy);
            for(int j=-1;j<=1;j++)LightingStrip(court+new Vector3(j*8,6.402f,i*4.35f),2.14f);
        }
    }
}
}
