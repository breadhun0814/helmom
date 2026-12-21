using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    internal Transform PhoneModel;
    void HousePlan(Vector3 center){
        Vector3 P0(float x,float z,float h=0)=>center+new Vector3(x,h,z);
        var soft=new Color(.83f,.812f,.735f);
        var oak=new Color(.355f,.23f,.154f);
        var night=new Color(.114f,.183f,.244f);
        var pale=new Color(.957f,.91f,.79f);
        Transform Wood(string name,Vector3 at,Vector3 size,bool solid=false){
            var t=ColorPart(name,at,size,oak,solid);t.GetComponent<MeshRenderer>().sharedMaterial=SchoolMaterials.Get(1);return t;
        }
        void Light(float x,float z,float power,Color tint,float y=2.255f){
            var glow=new GameObject("집 안 반사광").AddComponent<Light>();
            glow.transform.SetParent(House.transform,true);glow.transform.position=P0(x,z,y);
            glow.range=6.8f;glow.intensity=power;glow.color=tint;
        }
        void Window(float x,float w){
            var p=P0(x,5.783f,1.60f);
            ColorPart("창문 외곽",p,new Vector3(w,1.74f,.09f),navy);
            ColorPart("이중창 야간 유리",p+Vector3.back*.065f,new Vector3(w-.11f,1.644f,.049f),night);
            for(int i=-1;i<=1;i++)ColorPart("창 사이 세로틀",p+new Vector3(i*w*.238f,0,-.11f),new Vector3(.04f,1.70f,.065f),soft);
            for(int i=0;i<13;i++){
                var slat=ColorPart("블라인드",p+new Vector3(0,.774f-i*.08f,-.154f),new Vector3(w-.05f,.062f,.046f),pale);
                slat.rotation=Quaternion.Euler(-23,0,0);
            }
            Wood("창가 선반",p+new Vector3(0,-.9f,-.081f),new Vector3(w+.178f,.078f,.366f));
        }
        // Bedroom wall segments terminate at the jambs. Nothing protrudes into the route to the bed.
        B("침실 동쪽 칸막이",P0(-.93f,3.742f,1.411f),new Vector3(.16f,2.822f,4.49f));
        B("침실 출입구 왼쪽 벽",P0(-4.9875f,1.55f,1.411f),new Vector3(4.025f,2.822f,.158f));
        B("침실 출입구 오른쪽 벽",P0(-1.285f,1.55f,1.411f),new Vector3(.712f,2.822f,.158f));
        B("침실 입구 상인방",P0(-2.307f,1.55f,2.565f),new Vector3(1.36f,.516f,.158f));
        Frame(P0(-2.307f,1.55f),1.35f);
        Wood("침실 미닫이 문짝",P0(-3.71f,1.42f,1.122f),new Vector3(1.364f,2.245f,.068f));
        ColorPart("미닫이문 손잡이",P0(-3.162f,1.361f,1.01f),new Vector3(.041f,.288f,.048f),navy);
        ColorPart("미닫이문 레일",P0(-3.034f,1.41f,2.342f),new Vector3(2.921f,.061f,.161f),oak);
        SceneProps.Put("double-bed-with-headboard",P0(-3.12f,4.419f),1.101f,180,true);
        SceneProps.Put("sliding-door-wardrobe",P0(-6.373f,3.521f),2.312f,90,true);
        Wood("침대 옆 협탁",P0(-4.62f,5.051f,.277f),new Vector3(.65f,.554f,.59f),true);
        SceneProps.Put("bedside-table-lamp",P0(-4.622f,5.05f,.557f),.493f);
        Wood("침실 수납 벤치",P0(-4.786f,2.822f,.24f),new Vector3(.69f,.48f,.97f),true);
        SceneProps.Put("folded-bath-towel",P0(-4.715f,2.86f,.482f),.141f,16);
        Window(-3.28f,3.321f);Window(2.164f,3.798f);
        Light(-4.614f,4.75f,1.217f,new Color(1,.72f,.433f),1.24f);
        Light(-2.193f,2.84f,.53f,pale);
        SceneProps.Put("modern-gray-sofa",P0(-4.191f,-3.674f),.974f,0,true);
        SceneProps.Put("tv-stand-cabinet",P0(-5.001f,.928f),.614f,180,true);
        ColorPart("TV 베젤",P0(-5.01f,1.292f,1.422f),new Vector3(1.91f,1.078f,.074f),navy);
        ColorPart("꺼진 TV",P0(-5.01f,1.246f,1.422f),new Vector3(1.84f,1.014f,.03f),new Color(.055f,.073f,.081f));
        var rug=ColorPart("거실 카펫",P0(-4.194f,-1.674f,.016f),new Vector3(3.48f,.024f,2.256f),soft);
        rug.GetComponent<Renderer>().sharedMaterial=PlayerBody.Fabric(PhotoArt.Wear[3],new Color(.72f,.64f,.548f));
        Wood("거실 낮은 탁자",P0(-4.24f,-1.629f,.351f),new Vector3(1.49f,.073f,.786f),true);
        foreach(int i in new[]{-1,1})Wood("탁자 받침",P0(-4.24f+i*.59f,-1.629f,.178f),new Vector3(.093f,.343f,.61f),true);
        SceneProps.Put("potted-pilea-plant",P0(-6.21f,-3.08f),1.13f,40,true);
        SceneProps.Put("wooden-shoe-cabinet",P0(1.943f,-5.452f),.99f,0,true);
        SceneProps.Put("potted-pilea-plant",P0(2.31f,-5.482f,1),.452f);
        ColorPart("현관 방화문",P0(.12f,-5.842f,1.088f),new Vector3(1.18f,2.176f,.095f),navy);
        ColorPart("현관 도어락",P0(.546f,-5.763f,1.037f),new Vector3(.113f,.368f,.104f),chromeHome);
        FinishPart("현관 타일",P0(.148f,-5.022f,.009f),new Vector3(1.76f,.019f,1.576f),FloorFinish.Ceramic(1.76f,1.58f));
        Table(P0(2.012f,3),1.8f,.86f);
        foreach(float x in new[]{1.509f,2.461f})Chair(P0(x,3.736f));
        ColorPart("휴대폰 밑에 깔린 노트",P0(2.023f,2.968f,.792f),new Vector3(.339f,.019f,.301f),sea);
        PhoneModel=ColorPart("새 휴대폰",P0(2,3,.814f),new Vector3(.082f,.021f,.163f),navy);
        InteriorFinish.Round(PhoneModel,.008f);
        var display=ColorPart("잠금 화면",P0(2,3,.826f),new Vector3(.072f,.004f,.147f),new Color(.281f,.636f,.731f));
        display.SetParent(PhoneModel,true);
        SceneProps.Put("instant-noodle-cup",P0(2.638f,3.033f,.781f),.161f);
        SceneProps.Put("white-top-freezer-refrigerator",P0(6.224f,-3.331f),1.931f,-90,true);
        for(int j=0;j<6;j++){
            var p=P0(6.376f,j*.856f-1.72f,.458f);
            Wood("하부 수납장",p,new Vector3(.927f,.916f,.847f),true);
            ColorPart("하부장 매입 손잡이",p+new Vector3(-.487f,.309f,0),new Vector3(.034f,.024f,.331f),navy);
            ColorPart("상부 수납장",p+new Vector3(.16f,1.668f,0),new Vector3(.59f,.732f,.846f),soft,true);
        }
        ColorPart("아일랜드 상판",P0(6.34f,.419f,.952f),new Vector3(.979f,.078f,5.205f),chalkWhite,true);
        SceneProps.Put("stainless-steel-kitchen-sink",P0(6.33f,.71f,.901f),.614f,-90);
        SceneProps.Put("toaster-oven",P0(6.33f,-1.404f,.993f),.429f,-90);
        SceneProps.Put("electric-coffee-grinder",P0(6.31f,2.273f,.993f),.345f,-90);
        foreach(var q in new[]{P0(-3.97f,-1.531f,2.736f),P0(2.15f,2.864f,2.736f),P0(4.321f,-1.381f,2.736f)}){
            LightingStrip(q,1.031f);
            Light(q.x-HouseX,q.z,.86f,new Color(1,.861f,.712f));
        }
        for(int edge=-1;edge<=1;edge+=2){
            Wood("마루 걸레받이",P0(6.866f*edge,0,.068f),new Vector3(.065f,.136f,11.84f));
            Wood("마루 걸레받이",P0(0,5.863f*edge,.068f),new Vector3(13.73f,.136f,.065f));
        }
    }
    static readonly Color chromeHome=new Color(.582f,.593f,.607f);
}
}
