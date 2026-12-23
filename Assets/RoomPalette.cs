using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class ShopDesign {
    internal static void Floor(Transform t,int kind){
        string surface=kind switch {
            4 or 6 or 7=>"laminate_floor_03",
            0 or 3 or -1=>"concrete_tiles_02",
            _=>"terrazzo_tiles"
        };
        StreetFinish.Wrap(t,surface,surface=="concrete_tiles_02"?3.62f:surface=="terrazzo_tiles"?3.25f:2.65f);
        var m=t.GetComponent<Renderer>().material;
        m.DisableKeyword("_EMISSION");
        m.SetColor("_EmissionColor",Color.black);
        m.SetFloat("_GlossMapScale",.34f);m.SetFloat("_BumpScale",.24f);
        m.color=kind switch{
            5=>new Color(1.05f,1.04f,1.0f),
            6=>new Color(.91f,.86f,.78f),
            7=>new Color(.73f,.674f,.601f),
            -1 or 3 or 0=>new Color(1.16f,1.18f,1.18f),
            _=>new Color(1.23f,1.39f,1.48f)
        };
    }
    internal static void FinishRoom(CityDistrict.BuildingInfo site){
        var room=new ShopDesign(site.Inside.x,site.Kind);
        room.Dress(site);
    }
    void Dress(CityDistrict.BuildingInfo site){
        bool lounge=kind==7||kind==6;
        bool suspended=kind==1||site.Market;
        bool exhibitOrClass=kind==4||kind==5;
        Color paint=kind switch{
            3=>new Color(.518f,.668f,.678f),2 or 8=>new Color(.519f,.702f,.664f),6=>new Color(.654f,.402f,.286f),
            7=>new Color(.297f,.426f,.397f),5=>new Color(.37f,.305f,.249f),4=>new Color(.571f,.674f,.712f),_=>new Color(.682f,.644f,.563f)};
        foreach(var light in BuildParent.GetComponentsInChildren<Light>(true)){
            if(light.type!=LightType.Point)continue;
            light.intensity*=lounge?.687f:.782f;
            if(lounge)light.color=Color.Lerp(light.color,new Color(1,.768f,.514f),.53f);
        }
        foreach(var r in BuildParent.GetComponentsInChildren<MeshRenderer>(true)){
            if(r.name=="실내 벽"||r.name=="출입구 옆 실내 벽"||r.name=="현관 상부 벽"){
                StreetFinish.Wrap(r.transform,"beige_wall_001",2.53f);
            }
            if(r.name=="등기구"){
                r.sharedMaterial=Lit(lounge);
                if(!suspended)r.transform.position+=Vector3.down*.045f;
            }
            if(r.name=="걸레받이")StreetFinish.Wrap(r.transform,"oak_veneer_02",1.78f);
            if(r.name=="쿠션 좌판"||r.name=="쿠션 등받이"){
                Color tint=r.sharedMaterial.color;
                StreetFinish.Veneer(r.transform,"rough_linen",.801f);
                r.material.color=tint*1.58f;
            }
        }
        if(!suspended){
            var ceiling=B("실내 마감 천장",0,2.838f,0,15.91f,.038f,14.92f,milk);
            if(lounge)StreetFinish.Wrap(ceiling,"beige_wall_001",2.82f);
            else ceiling.GetComponent<Renderer>().sharedMaterial=FloorFinish.Ceramic(16,15,true);
            foreach(float dz in new[]{-5.36f,1.429f}){
                float cx=2.142f;
                B("환기구 프레임",cx,2.804f,dz,.746f,.04f,.524f,metal);
                B("환기구 속판",cx,2.78f,dz,.719f,.018f,.488f,ink);
                for(int i=-4;i<=4;i++)B("환기구 날개",cx,2.766f,dz+.052f*i,.705f,.023f,.029f,bone);
            }
        }
        if(kind==-1)return;
        foreach(float side in new[]{-1,1}){
            if(kind==1&&side<0)continue;
            float dx=side*7.902f;
            var panel=B("벽 하부 보호판",dx,.553f,0,.025f,.849f,14.805f,paint);
            if(lounge||kind==5||site.SiteIndex==6)Oak(panel,2.44f);
            B("벽 마감 상단",dx-side*.019f,.984f,0,.047f,.038f,14.813f,lounge?brass:metal);
            B("천장 몰딩",dx-side*.018f,suspended?2.66f:2.765f,0,.068f,.09f,14.81f,bone);
            if(!site.Market&&kind!=1&&!exhibitOrClass&&site.SiteIndex!=7)
                for(int k=-1;k<=1;k++){
                    var exit=RearAccess.routes?[site.SiteIndex];
                    if(exit!=null&&exit.normal.x==side&&Mathf.Abs(exit.inner.z-k*4.15f)<2.42f)continue;
                    Window(side,k*4.15f,lounge);
                }
        }
        if(kind>=6)BackBar();
    }
    void Window(float side,float z,bool lounge){
        float dx=7.875f*side;
        B("고정창 바깥틀",dx,1.843f,z,.082f,1.51f,2.932f,ink);
        var pane=B("불투명 채광유리",dx-side*.048f,1.843f,z,.019f,1.414f,2.84f,milk);
        pane.GetComponent<Renderer>().sharedMaterial=Lit(false);
        B("창 가운데 틀",dx-side*.072f,1.841f,z,.048f,1.435f,.053f,ink);
        B("창턱 끝단",dx-side*.031f,1.069f,z,.178f,.061f,3.007f,lounge?brass:metal);
        B("블라인드 헤드",dx-side*.107f,2.561f,z,.096f,.081f,2.87f,bone);
        for(int i=0;i<13;i++){
            var slat=B("블라인드 날개",dx-side*.107f,2.483f-i*.099f,z,.068f,.073f,2.829f,lounge?new Color(.582f,.475f,.341f):bone);
            slat.localRotation=Quaternion.Euler(0,0,21*side);
        }
        foreach(float e in new[]{-1,1})B("블라인드 줄",dx-side*.156f,1.852f,z+e*1.203f,.008f,1.361f,.012f,metal);
    }
    void BackBar(){
        var back=B("직원 작업대 뒷벽",-.156f,1.406f,7.377f,15.48f,2.802f,.041f,bone);
        StreetFinish.Wrap(back,kind==6?"red_bricks_02":kind==7?"oak_veneer_02":"beige_wall_001",2.44f);
        for(int j=-4;j<=0;j++){
            float dx=.66f+j*1.598f;
            B("작업대 하부 수납",dx,.46f,7.119f,1.588f,.895f,.451f,accent);
            B("작업대 방수 상판",dx,.928f,7.072f,1.596f,.059f,.564f,bone);
            foreach(int side in new[]{-1,1}){
                B("수납 문짝",dx+side*.393f,.48f,6.88f,.766f,.794f,.029f,accent);
                B("서랍 당김쇠",dx+side*.393f,.781f,6.849f,.28f,.023f,.055f,kind==8?metal:brass);
            }
        }
        for(int row=0;row<2;row++){
            float top=1.323f+row*.426f;
            B("후면 벽 선반",-3.29f,top,7.182f,6.475f,.041f,.332f,kind==8?metal:ink);
            for(int j=0;j<17;j++){
                if((j+row*2)%7==3)continue;
                float a=-6.21f+j*.367f;
                if(kind==8){
                    B("약 상자",a,top+.146f,7.165f,.316f,.25f,.212f,milk);
                    B("약품 분류 띠",a,top+.087f,7.054f,.315f,.063f,.009f,j%3==0?mint:metal);
                }else{
                    float h=.182f+.033f*((j*7+row)%4);
                    Jar("원재료 용기",a,top+.021f+h*.5f,7.149f,.164f,h,j%4<2?bone:accent);
                    Jar("밀폐 뚜껑",a,top+.035f+h,7.149f,.175f,.028f,brass);
                }
            }
        }
    }
}
}