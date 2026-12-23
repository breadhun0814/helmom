using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class NeighborhoodBlocks
    {
        static readonly Color charcoal=new Color(.22f,.26f,.27f),stone=new Color(.68f,.69f,.65f);
        static readonly Color wood=new Color(.55f,.43f,.32f),white=new Color(.89f,.90f,.86f);
        static readonly Color ochre=new Color(.82f,.63f,.21f),green=new Color(.23f,.38f,.30f);

        internal static void Build()
        {
            MoonGallery.Plaza();
            float[] crossings={48.8f,66.5f,77f,94f,110f};
            for(int side=-1;side<=1;side+=2)
            {
                for(int index=0;index<26;index++)
                {
                    float z=45.1f+index*2.67f;
                    bool pedestrianCut=false;
                    foreach(float crossing in crossings)
                        pedestrianCut|=Mathf.Abs(crossing-z)<2.22f;
                    if(!pedestrianCut) Box("상가 보차도 경계석",Point(side*23.93f,z,-1.343f),Point(.17f,2.64f,.079f),stone);
                    if(index%2==0)
                        Box("생활도로 중앙 차선",Point(side*19.7f,z,-1.394f),Point(.078f,1.53f,.006f),ochre);
                }
                foreach(float shop in crossings)
                {
                    for(int i=0;i<7;i++)
                        Box("생활도로 횡단보도",Point(side*(16.18f+i*1.05f),shop,-1.393f),
                            Point(.52f,2.07f,.006f),white);
                    for(int j=0;j<3;j++)
                    {
                        float z=shop+(j-1)*.43f;
                        Box("보행자 점형블록",Point(side*24.10f,z,-1.354f),Point(.42f,.41f,.023f),ochre);
                        for(int n=0;n<6;n++)
                            Shape("타일 돌기",PrimitiveType.Cylinder,
                                Point(side*24.10f+(n%2-.5f)*.13f,z+(n/2-1)*.105f,-1.338f),
                                new Vector3(.049f,.004f,.049f),ochre);
                    }
                }
                foreach(float z in new[]{62.7f,71.6f,88.1f,99.3f,114.4f})
                {
                    float x=side*31.55f;
                    Ground("상가 출입 연계 보행부",x,z,6.8f,2.45f,-1.36f,stone);
                    Box("빗물받이 주철 그레이팅",Point(side*24.65f,z,-1.346f),Point(.50f,.395f,.031f),charcoal);
                    for(int rib=0;rib<6;rib++)
                        Box("빗물받이 주철 살",Point(side*24.65f,z+(rib-2.5f)*.062f,-1.326f),
                            Point(.43f,.017f,.015f),new Color(.39f,.40f,.39f));
                    if(z!=71.6f)
                    {
                        Box("가로 화분 콘크리트 턱",Point(x,z+.88f,-1.22f),Point(2.15f,.64f,.35f),stone,ObstacleLayer);
                        for(int shrub=0;shrub<4;shrub++)
                            Shape("가로 화분 관목",PrimitiveType.Sphere,Point(x+(shrub-1.5f)*.48f,z+.88f,-.99f),
                                new Vector3(.58f,.46f,.57f),green);
                    }
                }
            }
            Wayfinding.Route(51.8f,"마트 · 제과점","사무실 · 카페");
            Wayfinding.Route(72.3f,"도서관 · 세탁소","의원 · 약국");
        }

        static readonly Color steel=new Color(.48f,.51f,.52f);

        internal static void OfficeFloor(float x,float y,int floor)
        {
            Sign(floor==0?"새빛  ·  리셉션 / 업무 공간":floor==1?"업무 공간 / 프로젝트 회의실":"회의실 / 탕비실",
                Point(x-3.71f,6.99f,y+2.36f),.22f,white,charcoal,4.2f);
            if(floor==0)
            {
                Box("사무실 리셉션 카운터",Point(x-4.7f,-4.89f,y+.55f),Point(2.75f,.68f,1.09f),wood,ObstacleLayer);
                Box("리셉션 상판",Point(x-4.7f,-4.89f,y+1.115f),Point(2.82f,.77f,.055f),white);
            }
            foreach(float z in new[]{-2.42f,-.52f,1.42f})
            for(int col=0;col<3;col++)
                Workstation(x-6.28f+col*1.89f,z,y);
            foreach(int side in new[]{-1,1})
            {
                float at=x-3.75f+side*2.76f;
                Box("회의실 유리 칸막이 프레임",Point(at,3.41f,y+2.58f),Point(3.91f,.071f,.110f),charcoal);
                EntranceDetails.GlassPanel("회의실 유리 칸막이",Point(at,3.42f,y+1.27f),Point(3.80f,.021f,2.51f));
            }
            EntranceDetails.Frame("회의실",Point(x-3.75f,3.42f,y),1.31f,false);
            Box("회의 테이블",Point(x-3.75f,5.08f,y+.754f),Point(3.56f,1.07f,.072f),wood,ObstacleLayer);
            foreach(int side in new[]{-1,1})
                DetailModels.ChairLegs(x-3.75f+side*1.15f,5.08f,y,.70f,.15f,.39f);
            Box("회의실 벽 디스플레이",Point(x-3.75f,7.34f,y+1.64f),Point(1.49f,.071f,.84f),charcoal);
            Box("탕비장 상판",Point(x+2.51f,6.36f,y+.95f),Point(1.93f,.57f,.049f),white);
            Box("탕비장 하부장",Point(x+2.51f,6.36f,y+.46f),Point(1.87f,.54f,.92f),wood,ObstacleLayer);
        }
        internal static void OfficeWindows(float x,float y){
            InteriorFinish.Furniture("사무실 창가 하단 벽",Point(x-8,0,y+.4f),Point(.17f,15,.8f),3);
            InteriorFinish.Furniture("사무실 창가 상단 벽",Point(x-8,0,y+2.73f),Point(.17f,15,.32f),3);
            foreach(float z in new[]{-7.4f,-2.5f,2.5f,7.4f})InteriorFinish.Furniture("사무실 창 사이 기둥",Point(x-8,z,y+1.67f),Point(.19f,.19f,1.79f),3);
            foreach(float z in new[]{-4.95f,0f,4.95f}){
                EntranceDetails.GlassPanel("사무실 외부 창유리",Point(x-8,z,y+1.68f),Point(.025f,4.7f,1.72f));
                foreach(float height in new[]{.82f,2.56f})Box("사무실 창틀",Point(x-7.94f,z,y+height),Point(.11f,4.8f,.04f),steel);
                Box("사무실 블라인드 상자",Point(x-7.85f,z,y+2.5f),Point(.14f,4.7f,.09f),white);
                for(int slat=0;slat<10;slat++)Box("사무실 블라인드 날개",Point(x-7.83f,z,y+2.42f-slat*.095f),Point(.085f,4.66f,.035f),new Color(.77f,.77f,.7f));
            }
            InteriorFinish.Furniture("창밖 이웃 건물 외벽",Point(x-13,0,y+1.5f),Point(.2f,18,3f),3);
            for(int i=0;i<6;i++)Box("이웃 건물 창",Point(x-12.87f,-6+i*2.4f,y+1.6f),Point(.025f,1.5f,1.45f),new Color(.28f,.39f,.42f));
        }

        static void Workstation(float x,float z,float y)
        {
            var top=Box("사무실 업무용 책상",Point(x,z,y+.735f),Point(1.60f,.76f,.042f),white,ObstacleLayer);InteriorFinish.Round(top,.018f);
            DetailModels.ChairLegs(x,z,y,.704f,.61f,.27f);
            Box("업무석 모니터",Point(x,z+.19f,y+1.005f),Point(.48f,.071f,.277f),charcoal);
            var screen=Box("업무석 화면",Point(x,z+.15f,y+1.005f),Point(.446f,.008f,.242f),new Color(.17f,.24f,.28f));
            Box("업무 프로그램 문서",Point(x,z+.144f,y+1.005f),Point(.29f,.003f,.21f),white);
            for(int line=0;line<6;line++)Box("업무 문서 인쇄 줄",Point(x,z+.141f,y+.94f+line*.023f),Point(.23f,.002f,.004f),steel);
            Box("업무석 모니터 받침",Point(x,z+.19f,y+.805f),Point(.16f,.12f,.065f),steel);
            Box("업무석 키보드",Point(x,z-.12f,y+.777f),Point(.37f,.126f,.018f),charcoal);
            for(int row=0;row<4;row++)for(int key=0;key<12;key++)Box("키보드 개별 키",Point(x-.16f+key*.028f,z-.16f+row*.025f,y+.789f),Point(.023f,.02f,.008f),new Color(.22f,.24f,.24f));
            Shape("업무용 마우스",PrimitiveType.Sphere,Point(x+.32f,z-.13f,y+.796f),new Vector3(.06f,.026f,.1f),charcoal);
            InteriorFinish.Furniture("업무석 패브릭 파티션",Point(x,z+.37f,y+.95f),Point(1.63f,.084f,.40f),0);
            Shape("사무 의자 좌판",PrimitiveType.Sphere,Point(x,z-.66f,y+.462f),new Vector3(.44f,.097f,.39f),charcoal);
            Shape("사무 의자 등받이",PrimitiveType.Sphere,Point(x,z-.85f,y+.704f),new Vector3(.45f,.42f,.079f),charcoal);
            DetailModels.Tube("사무 의자 중앙 기둥",Point(x,z-.65f,y+.06f),Point(x,z-.65f,y+.435f),.044f,steel);
            foreach(int side in new[]{-1,1}){
                DetailModels.Tube("사무 의자 팔걸이 지지대",Point(x+side*.24f,z-.67f,y+.43f),Point(x+side*.24f,z-.67f,y+.64f),.02f,steel);
                var arm=Box("사무 의자 팔걸이",Point(x+side*.24f,z-.64f,y+.65f),Point(.055f,.29f,.035f),charcoal);InteriorFinish.Round(arm,.015f);
            }
            for(int spoke=0;spoke<5;spoke++){
                float angle=spoke*Mathf.PI*2/5;Vector3 wheel=Point(x+Mathf.Sin(angle)*.29f,z-.65f+Mathf.Cos(angle)*.29f,y+.04f);
                DetailModels.Tube("사무 의자 오발",Point(x,z-.65f,y+.12f),wheel,.027f,steel);Shape("사무 의자 바퀴",PrimitiveType.Sphere,wheel,new Vector3(.06f,.06f,.045f),charcoal);
            }
            InteriorFinish.Furniture("이동식 서랍장",Point(x+.53f,z+.05f,y+.32f),Point(.38f,.48f,.62f),3);
            for(int drawer=0;drawer<3;drawer++)Box("서랍 손잡이",Point(x+.53f,z-.2f,y+.14f+drawer*.18f),Point(.17f,.025f,.018f),steel);
            Shape("개인 머그잔",PrimitiveType.Cylinder,Point(x-.58f,z+.1f,y+.81f),new Vector3(.08f,.055f,.08f),white);
            Box("업무 메모지",Point(x+.6f,z-.19f,y+.76f),Point(.13f,.12f,.009f),new Color(.84f,.79f,.5f));
        }

        internal static void Bookcase(float x,float z,float floor)
        {
            Box("도서관 서가 뒤판",Point(x,z+.172f,floor+1.07f),Point(2.40f,.042f,2.14f),wood,ObstacleLayer);
            foreach(int side in new[]{-1,1})
                Box("도서관 서가 옆판",Point(x+side*1.179f,z,floor+1.07f),Point(.048f,.40f,2.14f),wood);
            for(int row=0;row<5;row++)
            {
                float y=floor+.10f+row*.492f;
                Box("서가 책 받침",Point(x,z,y),Point(2.41f,.41f,.055f),wood);
                if(row==4) continue;
                for(int i=0;i<19;i++)
                {
                    if((i+row*2)%9==0) continue;
                    float h=.22f+.17f*Mathf.PerlinNoise(i*.62f,row*.49f);
                    Color cover=(i+row)%4==0?green:(i+row)%4==1?ochre:(i+row)%4==2?charcoal:stone;
                    Box("서가 낱권 책등",Point(x+(i-9)*.117f,z-.04f,y+.027f+h*.5f),
                        Point(.079f+(i%3)*.01f,.253f,h),cover);
                    Box("책등 청구기호 스티커",Point(x+(i-9)*.117f,z-.17f,y+.076f),
                        Point(.055f,.007f,.028f),white);
                }
            }
        }

        internal static void SmallShop(float x,float y,int floor,int kind)
        {
            string shop=kind==6?"제과점":kind==7?"카페":"약국";
            Sign(kind==8?"약국 · 처방 접수 / 복약 상담":shop+"  ·  주문 / 계산",Point(x-3.4f,7.28f,y+2.426f),.218f,white,green,4.26f);
            if(kind==7)
                for(int n=0;n<6;n++)
                {
                    float tx=x-5.65f+(n%2)*3.1f,z=-4.3f+(n/2)*3.2f;
                    ShopDesign.CafeTable(tx,z,n);
                }
            else if(kind==8)
                for(int row=0;row<3;row++)PharmacyShelf(x-4.9f,-2.8f+row*2.29f,y);
            else
                for(int row=0;row<3;row++)
                    NeighborhoodFit.BreadCase(x-4.9f,-2.8f+row*2.29f,row);
            Box(shop+" 주문 카운터",Point(x,4.51f,y+.53f),Point(4.9f,.83f,1.04f),wood,ObstacleLayer);
            Box(shop+" 카운터 상판",Point(x,4.51f,y+1.068f),Point(5.02f,.91f,.059f),white);
            ShopDesign.Checkout(x,kind);
        }
        internal static void PharmacyShelf(float x,float z,float y){
            Box("약품 진열장 뒤판",Point(x,z,y+1.12f),Point(2.4f,.5f,2.2f),white,ObstacleLayer);
            for(int shelf=0;shelf<4;shelf++){
                float h=y+.45f+shelf*.46f;Box("약품 선반",Point(x,z-.32f,h),Point(2.42f,.43f,.045f),white);
                for(int i=0;i<8;i++){
                    float px=x-1.02f+i*.29f;Color tint=(i+shelf)%3==0?green:(i+shelf)%3==1?new Color(.32f,.52f,.71f):new Color(.72f,.44f,.41f);
                    var p=Point(px,z-.4f,h+.14f);Box("약품 상자",p,Point(.2f,.14f,.25f),white);Box("약품 포장 구분 띠",p+Vector3.forward*(-.075f),Point(.2f,.008f,.06f),tint);
                    if(i%3==0){var b=Point(px,z-.56f,h+.09f);Shape("소독약 병",PrimitiveType.Cylinder,b,new Vector3(.075f,.09f,.075f),new Color(.48f,.30f,.15f));Shape("약병 뚜껑",PrimitiveType.Cylinder,b+Vector3.up*.1f,new Vector3(.06f,.015f,.06f),white);}
                }
            }
            Sign("의약품 · 구급용품",Point(x,z-.61f,y+2.38f),.13f,green,white,2.3f);
        }
    }
}
