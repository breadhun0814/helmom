using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class CityArchitecture {
    static readonly Color dark=new Color(.102f,.139f,.162f),pale=new Color(.941f,.918f,.839f),brick=new Color(.658f,.174f,.116f),
        fern=new Color(.088f,.292f,.243f),gold=new Color(.97f,.687f,.204f),glass=new Color(.176f,.265f,.32f);
    static Transform Slab(string n,Vector3 p,float w,float h,float d,Color c)=>Box(n,p,new Vector3(w,h,d),c);
    internal static void Front(float x,float z,float width,int kind,int index){
        var origin=new Vector3(x,-1.4f,z);
        Vector3 A(float dx,float y,float dz)=>origin+new Vector3(dx,y,dz);
        bool gallery=kind==5,market=index==4;
        Color accent=gallery?dark:market?brick:kind==8?fern:kind==6?new Color(.42f,.245f,.15f):kind==7?new Color(.19f,.25f,.20f):dark;
        // Closing the gap between the stepped building footprint and street-facing glazing.
        foreach(int side in new[]{-1,1}){
            Slab("포치 벽체 안쪽",A(side*1.18f,1.1f,.241f),.126f,2.18f,.45f,accent);
            var stone=Slab("현관 측면 마감",A(side*1.437f,1.18f,-.139f),.393f,2.36f,.409f,pale);
            StreetFinish.Wrap(stone,"concrete_tiles_02",2.27f);
            Slab("모서리 수직 마감",A(side*(width/2-.23f),1.44f,-.05f),.394f,2.9f,.247f,accent);
            Slab("창 아래 오염 방지대",A(side*(width*.25f+.9f),.39f,-.07f),width*.5f-1.925f,.55f,.226f,accent);
        }
        if(market){
            Slab("마트 1층 캐노피",A(0,2.7f,-.65f),width+.25f,.34f,1.91f,brick);
            Slab("마트 캐노피 라인",A(0,2.535f,-1.61f),width+.245f,.071f,.053f,gold);
            Slab("대형 간판 외장 패널",A(0,3.51f,-.312f),width+.15f,1.34f,.736f,pale);
            Sign("은 하 마 트",A(0,3.51f,-.74f),.59f,brick,pale,6.02f);
            Sign("신선식품  ·  생활용품",A(-5.99f,3.51f,-.735f),.24f,pale,brick,4.37f);
            Sign("오전 9시  —  밤 11시",A(6.07f,3.51f,-.735f),.237f,pale,brick,4.37f);
            for(int i=0;i<4;i++)SceneProps.Put("shopping-cart",A(-7.65f+i*.895f,.03f,-1.13f),1.06f,184,true);
            SceneProps.Put("outdoor-vending-machine",A(7.03f,.028f,-1.06f),1.84f,180,true);
        }else if(gallery){
            MoonGallery.Facade(origin,width);
        }else if(kind>=6){
            Slab("상가 어닝",A(0,2.32f,-.51f),width-.31f,.076f,1.29f,accent).rotation=Quaternion.Euler(-12,0,0);
            Slab("상가 어닝 끝",A(0,2.098f,-1.125f),width-.319f,.176f,.054f,accent);
            if(kind==8){
                Slab("녹십자 가로",A(-4.02f,2.97f,-.34f),1.07f,.35f,.177f,fern);
                Slab("녹십자 세로",A(-4.02f,2.98f,-.36f),.35f,1.071f,.177f,fern);
            }else{
                SceneProps.Put("potted-pilea-plant",A(-2.06f,.043f,-.967f),.98f);
                SceneProps.Put("slatted-park-bench",A(3.44f,.023f,-1.08f),.842f,180,true);
            }
        }
        if(index==5){
            Slab("업무동 현관 처마",A(0,2.95f,-1),6.3f,.18f,2.64f,dark);
            Sign("SAEBIT    OFFICE",A(0,3.388f,-.56f),.34f,pale,dark,5.52f);
            for(int i=0;i<9;i++)Slab("수직 일사 차단 핀",A(-7.35f+i*.417f,5.66f,-.239f),.14f,7.59f,.569f,dark);
        }
    }
    internal static void DistrictEdge(){
        for(int side=-1;side<=1;side+=2){
            for(int j=0;j<11;j++){
                float x=side*(j<2?32:60),z=-7+j*13.4f;
                float h=7.2f+((j*5+side*3+3)%6)*2.18f;
                var body=Slab("주거지 배경 건물",new Vector3(x,h*.5f-1.72f,z),9.45f,h,12.24f,pale);
                StreetFinish.Wrap(body,j%3==0?"red_bricks_02":"white_plaster_02",3.18f);
                for(int row=0;row*2.8f<h-2.4f;row++){
                    var p=new Vector3(x-side*4.74f,.08f+row*2.8f,z);
                    Slab("원경 아파트 발코니",p,.186f,1.49f,10.7f,glass);
                    for(int k=-2;k<=2;k++)Slab("원경 아파트 기둥",p+new Vector3(-side*.117f,0,k*2.21f),.128f,1.82f,.126f,pale);
                }
            }
        }
        SceneProps.Put("modern-commuter-scooter",new Vector3(10.89f,.023f,-6.19f),1.255f,135,true);
        SceneProps.Put("wheeled-trash-bin",new Vector3(-12.81f,.012f,-7.62f),1.123f,87,true);
        foreach(float x in new[]{-4.037f,2.27f}){
            var pos=new Vector3(x,.036f,x<0?-5.32f:-12.79f);
            DetailModels.Tube("보행 신호등 기둥",pos,pos+Vector3.up*2.46f,.073f,dark);
            SceneProps.Put("pedestrian-crossing-signal",pos+Vector3.up*1.77f,.813f,x<0?180:0);
        }
        SceneProps.Put("metal-bus-stop-shelter",new Vector3(25.298f,-1.36f,51.85f),2.48f,-90,true);
        SceneProps.Put("slatted-park-bench",new Vector3(-25.86f,-1.36f,69.49f),.91f,90,true);
    }
}
}
