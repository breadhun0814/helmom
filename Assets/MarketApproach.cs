using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class MarketApproach {
    static readonly Color rail=new Color(.098f,.156f,.16f),coal=new Color(.166f,.178f,.178f),
        zinc=new Color(.417f,.465f,.469f),paper=new Color(.939f,.934f,.865f),yellow=new Color(.962f,.687f,.111f),
        sign=new Color(.64f,.115f,.075f),light=new Color(.994f,.893f,.681f);
    static Transform B(string name,float x,float y,float z,float w,float h,float d,Color color,int layer=0)
        =>Box(name,new Vector3(x,y,z),new Vector3(w,h,d),color,layer);
    static void Fence(){
        for(int side=-1;side<=1;side+=2){
            const int bays=19;
            const float step=2.79f;
            const float length=bays*step;
            float mid=side*(1.48f+length*.5f);
            float leaf=side*.632f;
            var door=B("후문 양개 철문",leaf,-.386f,120.5f,1.249f,1.971f,.086f,rail,8);
            Finish(door,PhotoArt.Surface.Shutter,1f,1f,Color.white);
            foreach(float dz in new[]{-.062f,.062f}){
                foreach(float y in new[]{-1.31f,.549f})
                    B("철문 수평 틀",leaf,y,120.5f+dz,1.248f,.092f,.041f,rail);
                for(int n=-2;n<=2;n++)
                    B("철문 세로 틀",leaf+n*.289f,-.38f,120.5f+dz,.064f,1.769f,.04f,rail);
                B("당김 손잡이",side*.139f,-.37f,120.5f+dz*1.79f,.039f,.419f,.077f,zinc);
            }
            foreach(float y in new[]{-.98f,.245f})B("철문 경첩",side*1.26f,y,120.5f,.097f,.19f,.168f,zinc);
            var baseWall=B("생활로 후문 벽돌 기단",mid,-.985f,120.5f,length,.84f,.373f,coal,8);
            StreetFinish.Wrap(baseWall,"red_bricks_02",1.762f);
            var cap=B("화강석 두겁",mid,-.531f,120.5f,length-.422f,.106f,.479f,zinc);
            StreetFinish.Wrap(cap,"concrete_tiles_02",2.113f);
            var stop=new GameObject("후문 난간 충돌");stop.layer=8;stop.transform.position=new Vector3(mid,.04f,120.5f);
            stop.AddComponent<BoxCollider>().size=new Vector3(length,1.073f,.102f);
            for(int i=0;i<=bays;i++){
                float x=side*(1.48f+step*i);
                var post=B("벽돌 문설주",x,-.423f,120.5f,.423f,1.965f,.487f,coal);
                StreetFinish.Wrap(post,"red_bricks_02",1.683f);
                B("두겁 하부 물끊기",x,.569f,120.5f,.498f,.046f,.543f,rail);
                var crown=B("문주 마감석",x,.628f,120.5f,.557f,.097f,.589f,zinc);
                StreetFinish.Wrap(crown,"concrete_tiles_02",1.287f);
                if(i%2==0){
                    B("문주 조명 하우징",x,.737f,120.5f,.283f,.133f,.311f,rail);
                    B("방수 유백등",x,.872f,120.5f,.247f,.154f,.277f,light);
                    B("조명 상판",x,.976f,120.5f,.317f,.062f,.341f,rail);
                    BlueHour.Register(new Vector3(x,.873f,120.5f));
                }
                if(i==bays)continue;
                float cx=x+side*step*.5f;
                foreach(float h in new[]{-.373f,.316f,.499f})
                    B("각관 수평 레일",cx,h,120.5f,step-.423f,.061f,.096f,rail);
                for(int j=-6;j<=6;j++)
                    B("분체도장 세로살",cx+.17f*j,.051f,120.5f,.034f,.871f,.049f,rail);
            }
            for(int i=0;i<16;i++){
                float x=side*(3.1f+i*3.27f);
                StreetTree.Hedge(new Vector3(x,-.893f,121.122f),new Vector3(3.01f,.96f,.643f));
            }
            for(int i=0;i<3;i++){
                float x=side*(4.21f+i*4.256f);
                B("보도 수로",x,-1.351f,119.97f,3.994f,.026f,.182f,coal);
                for(int j=-11;j<=11;j++)B("배수구 강판",x+j*.169f,-1.331f,119.97f,.145f,.017f,.179f,zinc);
            }
        }
    }
    static void Paint(float x,float z,float w,float d,Color tone){
        B("주차장 도색",x,-1.396f,z,w,.006f,d,tone);
    }
    static void Stop(float x,float z){
        B("고무 주차 스토퍼",x,-1.349f,z,1.45f,.114f,.168f,coal);
        foreach(int s in new[]{-1,1})B("반사띠",x+.41f*s,-1.345f,z,.22f,.118f,.18f,yellow);
    }
    static void Island(float x,float z,float size,bool tree){
        var curb=B("녹지 경계석",x,-1.265f,z,size,.29f,1.395f,zinc,8);
        StreetFinish.Wrap(curb,"concrete_tiles_02",1.627f);
        var dirt=B("화단 식재층",x,-1.087f,z,size-.194f,.067f,1.201f,rail);
        StreetFinish.Wrap(dirt,"grass_path_2",1.124f);
        if(tree)StreetTree.Build(x,z,-1.06f,4.25f);
        foreach(int side in new[]{-1,1})StreetTree.Hedge(new Vector3(x+side*size*.266f,-.84f,z),new Vector3(size*.406f,.674f,.93f));
    }
    static void Parking(){
        var parking=B("마트 주차장 아스팔트",-39.1f,-1.436f,33.84f,25.42f,.062f,19.14f,coal);
        StreetFinish.Wrap(parking,"asphalt_01",4.022f);
        for(int i=0;i<=6;i++){
            float x=-50.98f+2.713f*i;
            Paint(x,30.12f,.095f,5.357f,paper);
            if(i<6)Stop(x+1.356f,28.18f);
        }
        Paint(-42.84f,27.434f,16.37f,.095f,paper);
        for(int i=0;i<=3;i++){
            float x=-50.98f+2.713f*i;
            Paint(x,39.566f,.099f,5.009f,paper);
            if(i<3)Stop(x+1.356f,41.512f);
            float east=-35.514f+2.713f*i;
            Paint(east,39.566f,.099f,5.009f,paper);
            if(i<3)Stop(east+1.356f,41.512f);
        }
        Paint(-46.923f,42.055f,8.202f,.087f,paper);
        Paint(-31.445f,42.055f,8.202f,.087f,paper);
        for(int k=0;k<8;k++)Paint(-37,36.768f+k*.716f,2.621f,.341f,paper);
        for(int k=0;k<7;k++)Paint(-50f+k*3.394f,34.951f,1.36f,.091f,yellow);
        foreach(var spot in new(float x,float z,int angle,Color c)[]{
            (-49.62f,30.12f,0,new Color(.307f,.322f,.355f)),(-44.2f,30.37f,180,paper),
            (-41.49f,30.21f,0,new Color(.19f,.278f,.329f)),(-36.1f,30.267f,0,zinc),
            (-46.91f,39.51f,180,sign),(-34.17f,39.475f,180,coal),(-28.73f,39.52f,180,paper)
        }){
            var car=Vehicle(spot.x,spot.z,-1.396f,spot.c);
            car.rotation=Quaternion.Euler(0,spot.angle,0);
        }
        Island(-46.29f,25.44f,6.642f,true);Island(-35.673f,25.44f,5.169f,true);
        Island(-51.199f,44.021f,3.833f,true);
        foreach(float x in new[]{-48.64f,-32.13f}){
            Lamp(x,25.47f,-1.378f);
        }
        foreach(float x in new[]{-38.64f,-35.36f}){
            B("보행로 볼라드",x,-1.017f,43.17f,.145f,.738f,.143f,coal,8);
            B("야간 반사띠",x,-.741f,43.17f,.151f,.095f,.149f,yellow);
        }
        var roof=B("카트 반납소 지붕",-43.041f,1.004f,45.819f,4.331f,.102f,1.361f,sign);
        B("반납소 캐노피 몰딩",-43.041f,.953f,45.101f,4.332f,.057f,.08f,paper);
        foreach(int s in new[]{-1,1})B("카트 보관소 지주",-43.041f+s*2.037f,-.214f,46.254f,.087f,2.333f,.087f,zinc);
        District.Sign("카트 반납",new Vector3(-43.04f,.759f,45.115f),.166f,paper,sign,1.647f);
        foreach(float x in new[]{-48.3f,-26.52f}){
            Paint(x,52.73f,.08f,13.75f,yellow);
            for(int k=0;k<6;k++)Paint(x+.243f,47.682f+k*1.903f,.324f,.063f,yellow);
        }
    }
    internal static void Build(){Fence();Parking();}
}
}