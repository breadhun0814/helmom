using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class NeighborhoodFit {
    static readonly Color ink=new Color(.105f,.138f,.148f), wood=new Color(.6f,.426f,.275f),
        cream=new Color(.955f,.91f,.819f),moss=new Color(.133f,.322f,.259f),chrome=new Color(.58f,.63f,.636f),
        tile=new Color(.796f,.822f,.809f),tan=new Color(.8f,.605f,.34f);
    static Transform Part(string n,float x,float z,float y,float w,float d,float h,Color tint,bool solid=false){
        var t=Box(n,new Vector3(x,y,z),new Vector3(w,h,d),tint,solid?8:0);
        if(tint==wood)t.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(1);
        if(tint==chrome)t.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(5);
        return t;
    }
    static void Plant(float x,float z,float y,float height)=>SceneProps.Put("potted-pilea-plant",new Vector3(x,y,z),height,x%54);
    static void LightAt(float x,float z,bool warm){
        var t=new GameObject("매장 확산 조명").AddComponent<Light>();t.transform.SetParent(BuildParent,true);
        t.transform.position=new Vector3(x,2.29f,z);t.range=7;t.intensity=.79f;t.color=warm?new Color(1,.83f,.62f):new Color(.92f,.97f,1);
        Part("조명 프레임",x,z,2.706f,1.81f,.43f,.092f,chrome);
        var cover=Part("확산 램프",x,z,2.65f,1.74f,.37f,.031f,cream);
        var mat=TexturedMaterial(null,Color.white);mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",t.color*.62f);cover.GetComponent<Renderer>().sharedMaterial=mat;
    }
    static void Bench(float x,float z,float length,Color fabric){
        var baseFrame=Part("벤치 하부",x,z,.311f,length-.17f,.62f,.188f,wood,true);
        StreetFinish.Wrap(baseFrame,"oak_veneer_02",1.65f);
        foreach(int sx in new[]{-1,1})foreach(int sz in new[]{-1,1})
            Part("벤치 강재 다리",x+sx*(length*.5f-.21f),z+sz*.225f,.109f,.054f,.055f,.218f,ink);
        InteriorFinish.Round(Part("쿠션 좌판",x,z,.47f,length,.66f,.136f,fabric),.05f);
        InteriorFinish.Round(Part("쿠션 등받이",x,z+.27f,.77f,length,.15f,.65f,fabric),.06f);
        for(int i=-1;i<=1;i+=2)Part("원목 팔걸이",x+i*length*.48f,z,.51f,.082f,.61f,.39f,wood);
    }
    static void Counter(float x,float z,float w,string title,Color accent){
        Part("하부장",x,z,.495f,w,.72f,.99f,accent,true);
        Part("석재 상판",x,z,1.003f,w+.083f,.79f,.06f,cream);
        for(float i=-w*.5f+.18f;i<w*.5f;i+=.45f)Part("수납장 세로줄",x+i,z-.366f,.491f,.014f,.017f,.90f,chrome);
        Sign(title,new Vector3(x,2.17f,z+.27f),.194f,cream,accent,w);
    }
    internal static void BreadCase(float x,float z,int type){
        Part("제과대 목재장",x,z,.379f,2.91f,.848f,.758f,wood,true);
        Part("대리석 진열 상판",x,z,.8f,3,.925f,.087f,cream);
        for(int j=0;j<3;j++){
            float cx=x+(j-1)*.94f;
            Part("빵 트레이",cx,z,.865f,.87f,.73f,.04f,ink);
            Part("트레이 유산지",cx,z,.889f,.829f,.71f,.011f,cream);
            if((j+type)%3==0){
                SceneProps.Put("crusty-bread-loaf",new Vector3(cx-.183f,.9f,z-.079f),.168f,32);
                SceneProps.Put("crusty-bread-loaf",new Vector3(cx+.162f,.9f,z+.107f),.174f,-18);
            }else for(int a=0;a<3;a++)for(int b=0;b<2;b++){
                var pos=new Vector3(cx-.263f+a*.266f,.972f,z-.17f+b*.318f);
                Shape("갓 구운 빵",PrimitiveType.Sphere,pos,new Vector3(.232f,.148f,.245f),(j+type)%3==1?tan:wood);
                for(int k=-1;k<=1;k++)Shape("칼집",PrimitiveType.Sphere,pos+new Vector3(.046f*k,.066f,0),new Vector3(.015f,.014f,.11f),cream).localRotation=Quaternion.Euler(0,24,0);
            }
            var price=new GameObject("빵 이름표").AddComponent<TextMesh>();
            price.transform.SetParent(BuildParent,true);
            price.transform.position=new Vector3(cx,.724f,z-.502f);
            price.font=KoreanFont;price.fontSize=54;price.characterSize=.012f;
            price.anchor=TextAnchor.MiddleCenter;price.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
            price.text=new[]{"천연발효빵  4,200","우유빵  2,500","모카번  2,800"}[(j+type)%3];
        }
    }
    static void Desk(float x,float z,int seats){
        float width=seats*1.26f;
        Part("원목 테이블",x,z,.731f,width,1.04f,.074f,wood,true);
        foreach(int side in new[]{-1,1}){
            Part("책상 측판",x+side*(width*.5f-.15f),z,.356f,.09f,.91f,.713f,ink,true);
            for(int i=0;i<seats;i++){
                float px=x+(i-(seats-1)*.5f)*1.26f;
                SceneProps.Put("office-desk-chair",new Vector3(px,0,z+side*.94f),1.043f,(side>0?180:0)+i*4,true);
                Part("서류철",px,z+side*.255f,.785f,.281f,.329f,.032f,i%2==1?moss:ink);
                Part("회의 자료",px,z+side*.246f,.804f,.236f,.304f,.006f,cream);
            }
        }
        Plant(x,z,.776f,.289f);
    }
    static void Apartment(float x,int site){
        for(int i=0;i<2;i++){
            float px=x+2.72f+i*2.57f;
            Part("승강기 문틀",px,7.238f,1.225f,2.23f,.236f,2.45f,ink,true);
            foreach(int s in new[]{-1,1}){
                Part("승강기 스테인리스 문",px+s*.474f,7.069f,1.115f,.939f,.102f,2.23f,chrome);
                Part("승강기 반사띠",px+s*.474f,7.011f,.91f,.939f,.021f,.034f,ink);
            }
            Sign(i==0?"▲  07":"▼  12",new Vector3(px,2.446f,7.05f),.149f,cream,ink,.98f);
        }
        Sign(site<4?(site+101)+"동    무인 택배함":"우리집    우편함",new Vector3(x+4.79f,2.191f,1.39f),.235f,cream,moss,4);
        Part("택배함 프레임",x+4.79f,1.59f,.972f,4,.652f,1.944f,ink,true);
        for(int j=0;j<7;j++)for(int k=0;k<4;k++){
            var px=x+3.1f+j*.56f;
            Part("택배함 도어",px,1.247f,.265f+k*.465f,.543f,.055f,.444f,j==3?moss:tile);
            Part("잠금 버튼",px+.19f,1.206f,.286f+k*.465f,.061f,.019f,.04f,ink);
        }
        Bench(x+4.44f,-2.9f,3.39f,site%2==0?moss:wood);Plant(x+6.92f,-2.79f,.01f,1.09f);
    }
    internal static void Dress(CityDistrict.BuildingInfo site){
        float x=site.Inside.x;
        bool warm=site.Kind==6||site.Kind==7||site.Kind==-1;
        LightAt(x+4.44f,-2.64f,warm);LightAt(x+4.44f,3.46f,warm);
        if(site.Market){
            for(int row=0;row<2;row++)for(int col=0;col<2;col++)
                SolidProps.GroceryShelf(x+2.06f+col*3.89f,1.16f+row*2.67f,0);
            Sign("라면 · 즉석식품",new Vector3(x+2.06f,2.37f,.807f),.204f,cream,moss,2.83f);
            Sign("과자 · 간식",new Vector3(x+5.95f,2.37f,.807f),.204f,cream,moss,2.83f);
            for(int j=0;j<3;j++)SceneProps.Put("shopping-cart",new Vector3(x+5.27f+j*.896f,0,-4.22f),1.034f,175,true);
            return;
        }
        switch(site.Kind){
        case -1:Apartment(x,site.SiteIndex);break;
        case 0:
            if(site.SiteIndex==9){
                for(int j=0;j<3;j++)for(int i=0;i<=j;i++){
                    float px=x+2.45f+1.43f*j;
                    Part("입고 상자",px,.57f,.326f+i*.652f,1.24f,1.11f,.649f,tan,true);
                    Part("박스 상단 봉인",px,.57f,.651f+i*.652f,.13f,1.11f,.002f,wood);
                    Part("검수 라벨",px+.316f,.012f,.389f+i*.652f,.285f,.009f,.167f,cream);
                    for(int bar=0;bar<13;bar++)
                        Part("입고 바코드",px+.216f+bar*.016f,.004f,.381f+i*.652f,.004f+bar%3*.003f,.009f,.081f,ink);
                    Part("박스 테이프",px,.006f,.326f+i*.652f,.13f,.021f,.646f,wood);
                }
            }else for(int j=0;j<3;j++)InteriorDetails.StationeryShelf(x+4.7f,0,-2.8f+j*2.79f);
            Counter(x+4.47f,6.64f,3.77f,"포장   ·   주문 수령",moss);break;
        case 1:
            if(site.SiteIndex==14){
                Counter(x+4.43f,3.3f,3.77f,"운송장 작성   ·   택배 접수",ink);
                for(int i=0;i<4;i++)Part("배송 대기 상자",x+3.38f+i*.79f,3.29f,1.227f,.713f,.59f,.397f,tan);
            }else Desk(x+4.27f,2.27f,3);
            if(site.SiteIndex==14){
                for(int i=-1;i<=1;i++){
                    float px=x+4.54f+i*.823f;
                    InteriorFinish.Round(Part("택배 대기석 좌판",px,-3.59f,.465f,.756f,.561f,.111f,moss,true),.043f);
                    InteriorFinish.Round(Part("택배 대기석 등받이",px,-3.903f,.801f,.756f,.114f,.537f,moss),.049f);
                    Part("대기석 등판 지지대",px,-3.934f,.464f,.067f,.064f,.414f,chrome);
                }
                Part("대기석 강재 프레임",x+4.54f,-3.61f,.372f,2.35f,.417f,.083f,ink);
                for(int s=-1;s<=1;s+=2){
                    float px=x+4.54f+s*.963f;
                    Part("대기석 지주",px,-3.61f,.18f,.079f,.093f,.36f,chrome);
                    Part("대기석 받침",px,-3.61f,.026f,.103f,.61f,.051f,ink);
                }
            }else Bench(x+4.44f,-3.3f,3.2f,ink);
            Plant(x+6.89f,-3.27f,.01f,1.1f);
            break;
        case 2:
            if(site.Name.Contains("도서관")){
                NeighborhoodBlocks.Bookcase(x+4.22f,5.7f,0);
                NeighborhoodBlocks.Bookcase(x+4.22f,3.62f,0);
                Desk(x+4.33f,-1.89f,3);
            }else{
                for(int k=0;k<3;k++)Bench(x+4.63f,1.96f*k-2.67f,3.95f,moss);
                Counter(x+4.28f,6.65f,4.01f,"내과   ·   검사 대기",moss);
            }
            break;
        case 3:
            for(int i=0;i<4;i++){
                float px=x+2.17f+i*1.355f;
                Part("대형 건조기",px,5.79f,1.08f,1.32f,1.37f,2.16f,tile,true);
                LaundryFinish.Front(px,0,5.105f,true,i);
            }
            InteriorDetails.LaundryRack(x+4.6f,0,-2.67f);Bench(x+4.63f,1.38f,3.7f,wood);break;
        case 4:
            Desk(x+4.46f,-2.61f,3);
            Desk(x+4.46f,1.93f,3);
            NeighborhoodBlocks.Bookcase(x+4.4f,5.89f,0);break;
        case 6:
            BreadCase(x+4.45f,-1.54f,2);BreadCase(x+4.45f,1.67f,1);
            Counter(x+4.91f,6.54f,4.72f,"예약 케이크   ·   픽업",wood);break;
        case 7:
            for(int j=0;j<3;j++){
                float z=j*3.24f-3.26f;
                Bench(x+4.72f,z+.68f,3.42f,moss);
                Part("카페 원목 탁자",x+4.72f,z,.69f,2.66f,.711f,.077f,wood,true);
                foreach(int d in new[]{-1,1})Part("식탁 다리",x+4.72f+d*1.05f,z,.331f,.09f,.56f,.662f,ink,true);
                Plant(x+4.72f,z,.739f,.289f);
            }
            Sign("아메리카노   3,500      카페라떼   4,000",new Vector3(x+2.32f,2.13f,7.25f),.154f,cream,ink,4.85f);break;
        case 8:
            NeighborhoodBlocks.PharmacyShelf(x+4.96f,2.98f,0);
            NeighborhoodBlocks.PharmacyShelf(x+4.96f,.52f,0);
            Bench(x+4.65f,-2.58f,3.21f,moss);Plant(x+6.93f,-2.64f,.01f,.81f);
            Counter(x+4.68f,6.56f,4.84f,"조제실    ·    관계자 외 출입금지",moss);break;
        }
        if(site.Kind>=6){
            Part("단말기 받침",x-1.91f,4.51f,1.21f,.096f,.148f,.25f,ink);
            Part("고객용 결제 화면",x-1.91f,4.51f,1.44f,.59f,.063f,.345f,ink);
            Part("결제 안내",x-1.91f,4.47f,1.44f,.531f,.01f,.293f,moss);
            Plant(x+2.05f,4.5f,1.101f,.467f);
        }
    }
}
}
