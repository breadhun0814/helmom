using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class CityDistrict
    {
        internal sealed class BuildingInfo
        {
            internal string Name;
            internal Vector3 Entrance;
            internal Vector3 Inside;
            internal Actor Staff;
            internal int Kind, SiteIndex;
            internal bool FromHall;
            internal bool Market => Name=="은하마트";
            internal GameObject InteriorRoot;
        }

        internal static BuildingInfo[] Buildings;
        static int active=-1;
        internal static int ActiveIndex=>active;
        static int furnishingKind;
        internal static void Activate(int index)
        {
            if(index==active) return;
            if(active>=0) Buildings[active].InteriorRoot.SetActive(false);
            active=index;
            if(active<0) return;
            var site=Buildings[active];
            if(site.InteriorRoot==null)
            {
                site.InteriorRoot=new GameObject(site.Name+" 실내");
                BuildParent=site.InteriorRoot.transform;
                try { Interior(site);InteriorDetails.Trim(site.Inside.x); }
                finally { BuildParent=null; }
            }
            site.InteriorRoot.SetActive(true);
        }
        static readonly Color trim=new Color(.29f,.35f,.34f);
        static readonly Color stone=new Color(.69f,.70f,.64f);
        static readonly Color walnut=new Color(.43f,.32f,.23f);
        static readonly Color paper=new Color(.85f,.82f,.72f);

        internal static void Build()
        {
            Ground("북쪽 생활권 차도",0,86.5f,111,78,-1.405f,new Color(.23f,.28f,.29f));
            Ground("상가 중앙 보행로",0,83.25f,12,72.5f,-1.37f,stone);
            foreach(float x in new[]{-27f,27f})
                Ground("상가 순환 인도",x,74f,5.6f,96,-1.366f,stone);

            active=-1;
            Buildings=new[] {
                Apartment("101동",Point(8.55f,27.15f,-1.4f),0),
                Apartment("102동",Point(-8.66f,27f,-1.4f),1),
                Apartment("103동",Point(9.56f,39.25f,-1.4f),2),
                Apartment("104동",Point(-9.28f,39.8f,-1.4f),3),
                Exterior("은하마트",-37,54,18,14,4,0),
                Exterior("새빛 사무실",37,52,18,14,5,1),
                Exterior("동네 도서관",-38,80,17,15,6,2),
                Exterior("은하 보건의원",38,78,17,14,7,2),
                Exterior("동네 세탁소",-38,105,17,14,8,3),
                Exterior("가람 문구창고",37,105,18,14,9,0),
                Exterior("수학 학원 별관",13,70,12,12,10,4),
                                Make("2강의실",Point(115.8f,1.62f,.035f),11,4,true),
                Make("자습실",Point(110.58f,-1.31f,.035f),12,4,true),
                Make("은하 문방구",Point(.11f,-1.68f,0),13,0),
                Make("배송 사무실",Point(.17f,4.67f,0),14,1),
                Make("서쪽 주택",Point(-12.78f,.63f,0),15,-1),
                Make("동쪽 상가",Point(11.8f,1.27f,0),16,0),
                Make("건너편 상가",Point(.22f,-15.44f,0),17,1),
                Exterior("은하중학교",38f,34.4f,25f,9.8f,18,5),
                Exterior("은하 제과점",-37f,66.4f,13f,6.4f,19,6),
                Exterior("모퉁이 카페",37f,65.7f,13f,6.4f,20,7),
                Exterior("늘봄약국",37f,91.95f,12f,7f,21,8)
            };

            Ground("남쪽 상가 앞 인도",0,-14.42f,27,3.48f,-.025f,stone);
            for(int i=11;i<=17;i++)
            {
                var room=Buildings[i];
                if(room.FromHall) continue;
                EntranceDetails.Sliding(room.Name+" 출입문",room.Entrance+Point(0,.22f,0),1.43f);
                Sign(room.Name,room.Entrance+Point(0,.13f,2.39f),.198f,Color.white,trim,2.28f);
            }

            for(int i=0;i<11;i++)
            {
                float z=49f+i*6.35f;
                Lamp(-18.8f,z,-1.4f); Lamp(18.8f,z+.8f,-1.4f);
                if(i%2==0)
                {
                    Tree(-12.5f,z,-1.4f,5.2f); Tree(12.7f,z+2f,-1.4f,4.9f);
                    UtilityPole(-23.2f,z);
                }
            }

            NeighborhoodBlocks.Build();
            Park();
            HideSet("마트 옆 폐지 보관함",-24.5f,57f,1);
            HideSet("사무실 자전거 보관소",24.8f,56.5f,-1);
            HideSet("도서관 뒤 분리수거함",-36.6f,89f,1);
            HideSet("세탁소 옆 세탁물 수거함",-24.3f,106f,-1);
            HideSet("보건의원 환기실 옆",27.9f,83.7f,-1);
            HideSet("북쪽 공원 나무 뒤",-14.9f,96.5f,1);
            Vehicle(-28.1f,44f,-1.4f,new Color(.32f,.36f,.38f));
            Vehicle(25.5f,65f,-1.4f,new Color(.46f,.45f,.42f));
            Vehicle(-26f,100f,-1.4f,new Color(.26f,.31f,.32f));
            Sign("은하 생활로 후문",Point(0,118.65f,.54f),.32f,Color.white,trim,4.28f);
            Box("후문 철제 울타리",Point(-8.3f,120.5f,-.45f),Point(14,.22f,1.9f),trim,ObstacleLayer);
            Box("후문 철제 울타리",Point(8.3f,120.5f,-.45f),Point(14,.22f,1.9f),trim,ObstacleLayer);
        }

        static BuildingInfo Apartment(string label,Vector3 door,int index)
        {
            int side=door.x<0?1:-1;
            var panel=Box(label+" 현관 틀",door+Point(-side*.21f,0,1.03f),Point(.12f,1.55f,2.06f),trim);
            Surf(panel,5,1,1);
            Box(label+" 현관 처마",door+Point(-side*.23f,0,2.14f),Point(1.02f,2.35f,.13f),trim);
            return Make(label,door,index,-1);
        }

        static BuildingInfo Exterior(string label,float x,float z,float w,float d,int index,int kind)
        {
            int floors=kind>=6?1:3;
            float storeys=floors*3.15f;
            float start=z-d*.5f;
            var shell=Box(label+" 외벽",Point(x,z+.24f,-1.4f+storeys*.5f),Point(w,d-.48f,storeys),stone,ObstacleLayer);
            Finish(shell,kind==5||kind==6?PhotoArt.Surface.Brick:PhotoArt.Surface.Plaster,
                w/3.6f,storeys/2.5f,kind==5?new Color(.87f,.72f,.65f):new Color(.89f,.88f,.83f));
            for(int floor=0;floor<floors;floor++)
            {
                float y=-1.4f+floor*3.15f;
                foreach(int side in new[]{-1,1})
                {
                    float facade=z+side*d*.50f;
                    Box("콘크리트 층 경계",Point(x,facade,y+.13f),Point(w+.16f,.20f,.18f),stone);
                    for(int bay=-2;bay<=2;bay++)
                    {
                        if(floor==0&&bay==0&&side<0) continue;
                        float px=x+bay*w*.181f;
                        var glass=Box("금속창과 깊은 유리",Point(px,facade,y+1.63f),
                            Point(w*.14f,.16f,floor==0?1.87f:1.50f),new Color(.24f,.35f,.37f));
                        Box("창틀 아래 빗물 턱",Point(px,facade+side*.08f,y+.79f),Point(w*.146f,.25f,.071f),trim);
                        Box("유리창 가운데 세로살",Point(px,facade+side*.088f,y+1.64f),Point(.055f,.037f,1.52f),stone);
                    }
                }
            }
            Box("옥상 파라펫",Point(x,z,-1.4f+storeys),Point(w+.23f,d+.12f,.32f),trim);
            float front=start-.055f;
            var portal=Point(x,front-.47f,-1.4f);
            Box(label+" 석재 현관 차양",Point(x,front-.52f,1.00f),Point(4.89f,1.6f,.14f),trim);
            Box(label+" 현관 바닥",Point(x,front-.57f,-1.383f),Point(4.37f,1.49f,.045f),stone);
            EntranceDetails.Sliding(label+" 입구",Point(x,front,-1.37f),2.22f);
            Sign(label,Point(x,front-.37f,1.27f),.31f,Color.white,trim,4.7f);
            return Make(label,portal,index,kind);
        }

        static BuildingInfo Make(string label,Vector3 entrance,int index,int kind,bool fromHall=false) =>
            new BuildingInfo { Name=label, Entrance=entrance, Inside=Point(222+index*29,-5.5f,.04f),Kind=kind,SiteIndex=index,FromHall=fromHall };

        static void Interior(BuildingInfo info)
        {
            furnishingKind=info.Kind;
            float x=info.Inside.x;
            const float w=16, d=15;
            int levels=1;
            for(int floor=0;floor<levels;floor++)
            {
                float y=floor*2.95f;
                InteriorFinish.Lighting(x,0,y,16,15,false);
                Slab(x,0,w,d,y,porcelain:info.Market);

                foreach(int side in new[]{-1,1})
                {
                    if(info.Kind==1&&side<0)NeighborhoodBlocks.OfficeWindows(x,y);
                    else CleanWall(Box("실내 벽",Point(x+side*8,0,y+1.44f),Point(.17f,d,2.89f),paper,ObstacleLayer));
                    if(floor==0&&side<0)
                    {
                        foreach(int flank in new[]{-1,1})
                            CleanWall(Box("출입구 옆 실내 벽",Point(x+flank*4.62f,-7.5f,1.44f),
                                Point(6.76f,.17f,2.89f),paper,ObstacleLayer));
                        CleanWall(Box("현관 상부 벽",Point(x,-7.5f,2.53f),Point(2.50f,.17f,.72f),paper,ObstacleLayer));
                    }
                    else CleanWall(Box("실내 벽",Point(x,side*7.5f,y+1.44f),Point(w,.17f,2.89f),paper,ObstacleLayer));
                    Box("걸레받이",Point(x+side*7.9f,0,y+.065f),Point(.049f,d,.13f),walnut);
                }
                for(int i=0;i<3;i++)
                {
                    float z=4.4f-i*4.4f;
                    Box("등기구",Point(x-1.7f,z,y+(info.Kind==1||info.Market?2.68f:2.79f)),Point(2.2f,.30f,.1f),Color.white);
                    var light=new GameObject(info.Name+" 실내 조명").AddComponent<Light>();
                    light.transform.SetParent(BuildParent,true);
                    light.type=LightType.Point;
                    light.transform.position=Point(x-1.9f,z,y+2.61f);
                    light.range=8.1f; light.intensity=.95f; light.color=new Color(1,.96f,.88f);
                }
                Sign((floor+1)+"층  ·  "+info.Name,Point(x-2.8f,7.33f,y+2.13f),.24f,Color.white,trim,4.9f);
                InteriorFitout(info,x,y,floor);
                if(info.Kind==1||info.Market)InteriorFinish.Ceiling(x,y);
            }
            Slab(x,0,w,d,levels*2.95f+.01f,ObstacleLayer);
            EntranceDetails.Sliding(info.Name+" 안쪽 출입문",Point(x,-7.47f),2.40f,true);
            Slab(x,-8.12f,2.54f,1.58f,0,porcelain:info.Market);
            Box("현관 바람막이 외벽",Point(x,-8.87f,1.12f),Point(2.53f,.14f,2.23f),trim,ObstacleLayer);
            foreach(int side in new[]{-1,1})
                Box("현관 바람막이 측벽",Point(x+side*1.27f,-8.19f,1.12f),
                    Point(.12f,1.36f,2.23f),paper,ObstacleLayer);
            Sign("나가는 곳",Point(x,-7.36f,2.49f),.22f,Color.white,trim,1.81f,true);
            if(info.Kind>=0)
                info.Staff=Person(info.Kind%2==0?"건물 직원":"시설 직원",Point(x-3.15f,4.42f),
                    info.Kind%2==0?new Color(.26f,.32f,.39f):new Color(.31f,.31f,.28f),info.SiteIndex);
        }

        static void Slab(float x,float z,float width,float depth,float y,int layer=9,bool porcelain=false)
        {
            var floor=Box("층 바닥",Point(x,z,y-.105f),Point(width,depth,.21f),paper,layer);
            if(layer==9&&(porcelain||furnishingKind==1))InteriorFinish.Floor(floor,furnishingKind==1);
            else if(porcelain)
            {
                var material=TexturedMaterial(MarketFloor.Porcelain,Color.white);
                material.mainTextureScale=new Vector2(width/.62f,depth/.62f);
                material.SetFloat("_Glossiness",.24f);
                floor.GetComponent<MeshRenderer>().sharedMaterial=material;
            }
            else StoryMaterials.Apply(floor,2);
        }

        static void Stairs(float x,float y)
        {
            float end=-3.5f;
            // Inclined collision makes the actual stair motion continuous. Treads remain visible.
            var ramp=Box("계단 경사 충돌",Point(x+6.15f,-.64f,y+1.39f),Point(2.8f,6.43f,.17f),trim,9);
            ramp.rotation=Quaternion.Euler(-27.1f,0,0);
            ramp.GetComponent<MeshRenderer>().enabled=false;
            for(int n=0;n<16;n++)
            {
                var stair=Box("계단 디딤판",Point(x+6.15f,end+.356f*n,y+.184f*n+.055f),
                    Point(2.80f,.36f,.13f),stone);
                Finish(stair,PhotoArt.Surface.Concrete,1.4f,1,Color.white);
            }
            Slab(x+6.15f,3.9f,3.7f,3.0f,y+2.95f);
            Slab(x+6.15f,5.46f,3.7f,.38f,y+2.95f);
            DetailModels.Tube("계단 손잡이",Point(x+4.6f,-3.50f,y+.83f),Point(x+4.6f,2.28f,y+3.76f),.064f,trim);
            foreach(int n in new[]{0,5,10,15})
                DetailModels.Tube("계단 난간 기둥",Point(x+4.60f,end+n*.356f,y+n*.184f),
                    Point(x+4.60f,end+n*.356f,y+n*.184f+.84f),.049f,trim);
        }

        static void InteriorFitout(BuildingInfo info,float x,float y,int floor)
        {
            if(info.Market){MarketFloor.Fit(x,y,floor);return;}
            if(info.Kind==5){NeighborhoodBlocks.SchoolFloor(x,y,floor);return;}
            if(info.Kind==1){NeighborhoodBlocks.OfficeFloor(x,y,floor);return;}
            if(info.Kind>=6){NeighborhoodBlocks.SmallShop(x,y,floor,info.Kind);return;}
            if(info.Kind==-1) ApartmentUnits(x,y);
            else Specials(info,x,y);
            for(int i=0;i<3;i++)
            {
                float z=-3.45f+i*3.38f;
                if(info.Kind==-1) continue;
                else if(info.Kind==0 || info.Kind==3)
                {
                    if(info.Kind==3)InteriorDetails.LaundryRack(x-5.1f,y,z);else InteriorDetails.StationeryShelf(x-5.1f,y,z);
                }
                else RoomBits(x-4.6f,y,z,info.Kind==4);
            }
            var service=Box(info.Kind==-1?"공동현관 우편함":"안내 카운터",Point(x-.45f,4.12f,y+.49f),
                Point(2.05f,.71f,.96f),walnut,ObstacleLayer);
            StoryMaterials.Apply(service,1);
        }

        static void RoomBits(float x,float y,float z,bool classroom)
        {
            var table=Box(classroom?"강의실 책상":"회의·안내 테이블",Point(x,z,y+.76f),
                Point(2.12f,.96f,.075f),walnut,ObstacleLayer);
            StoryMaterials.Apply(table,1);
            foreach(int s in new[]{-1,1})
            {
                DetailModels.Tube("책상 받침",Point(x+s*.87f,z,y),Point(x+s*.87f,z,y+.73f),.073f,trim);
                Box("의자 좌판",Point(x+s*.67f,z-.84f,y+.44f),Point(.43f,.43f,.07f),trim);
                DetailModels.ChairLegs(x+s*.67f,z-.84f,y,.41f,.15f,.15f);
            }
            DetailModels.FinishDetail(Box("서류",Point(x,z-.14f,y+.809f),Point(.36f,.29f,.022f),paper),0,Color.white);
            if(!classroom)
                Box("모니터",Point(x,z+.29f,y+1.05f),Point(.55f,.096f,.35f),trim);
        }

        static void ApartmentUnits(float x,float y)
        {
            foreach(float z in new[]{-5.85f,-1.8f,2.25f,6.25f})
            {
                Surf(Box("세대와 복도 사이 벽",Point(x-4.23f,z,y+1.43f),Point(.18f,2.68f,2.86f),paper,ObstacleLayer),3,2,1);
                Box("세대 사이 칸막이",Point(x-6.07f,z+1.34f,y+1.45f),Point(3.67f,.13f,2.90f),paper,ObstacleLayer);
            }
            for(int i=0;i<3;i++)
            {
                float z=-3.8f+i*4.05f;
                var leaf=Box("열린 세대문",Point(x-4.69f,z-.57f,y+1.01f),Point(.86f,.09f,2.01f),walnut);
                Surf(leaf,5,1,1);
                Box("세대문 손잡이",Point(x-4.98f,z-.65f,y+1.01f),Point(.12f,.061f,.062f),trim);
                Box("침대 기단",Point(x-6.72f,z+.78f,y+.24f),Point(1.31f,1.78f,.47f),walnut,ObstacleLayer);
                Box("침대 매트리스",Point(x-6.72f,z+.77f,y+.50f),Point(1.27f,1.76f,.15f),paper);
                Box("이불",Point(x-6.72f,z+.49f,y+.60f),Point(1.23f,1.14f,.065f),new Color(.39f,.52f,.48f));
                Shape("베개",PrimitiveType.Sphere,Point(x-6.72f,z+1.39f,y+.615f),new Vector3(.54f,.113f,.35f),Color.white);
                Box("낮은 신발장",Point(x-5.42f,z-1.04f,y+.37f),Point(.37f,.72f,.74f),walnut);
            }
        }

        static void Specials(BuildingInfo info,float x,float y)
        {
            if(info.Name.Contains("의원"))
            {
                Box("진료대",Point(x-6.13f,3.9f,y+.75f),Point(.78f,1.86f,.15f),new Color(.52f,.68f,.66f));
                DetailModels.ChairLegs(x-6.13f,3.9f,y,.69f,.30f,.67f);
                Box("진료실 가림막",Point(x-7.15f,1.7f,y+1.02f),Point(.055f,1.5f,2f),paper);
                Sign("접수 · 대기",Point(x-2.43f,6.94f,y+2.23f),.21f,Color.white,trim,2.22f);
                for(int chair=0;chair<3;chair++)
                {
                    float px=x-2.79f+chair*.64f;
                    Box("의원 대기실 의자",Point(px,5.73f,y+.43f),Point(.57f,.46f,.080f),trim);
                    Box("의원 대기실 의자 등받이",Point(px,5.92f,y+.70f),Point(.54f,.065f,.45f),trim);
                    DetailModels.ChairLegs(px,5.73f,y,.39f,.20f,.15f);
                }
            }
            else if(info.Name.Contains("세탁"))
            {
                for(int k=0;k<3;k++)
                {
                    float pos=x-6.9f+k*1.31f;
                    var washer=Box("세탁기 본체",Point(pos,5.5f,y+.545f),Point(1.12f,.86f,1.08f),stone);
                    DetailModels.FinishDetail(washer,3,Color.white);
                    var ring=Shape("세탁기 원형 도어",PrimitiveType.Cylinder,Point(pos,5.02f,y+.52f),
                        new Vector3(.66f,.055f,.66f),trim);
                    ring.rotation=Quaternion.Euler(90,0,0);
                    var porthole=Shape("세탁기 도어 유리",PrimitiveType.Sphere,Point(pos,4.965f,y+.52f),
                        new Vector3(.51f,.51f,.10f),new Color(.27f,.35f,.36f));
                }
            }
            else if(info.Name.Contains("도서관"))
            {
                for(int i=0;i<2;i++)
                {
                    NeighborhoodBlocks.Bookcase(x-6.23f,1.48f+i*3.15f,y);
                }
            }
            else if(info.Kind==4)
            {
                var board=Box("별관 칠판",Point(x-4f,7.25f,y+1.67f),Point(5.0f,.11f,1.48f),
                    new Color(.17f,.30f,.24f));
                if(PhotoArt.Academy[4]!=null)
                    board.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(PhotoArt.Academy[4],Color.white);
            }
        }


        static void Park()
        {
            Ground("북쪽 공원 산책 바닥",0,95.3f,39,34,-1.36f,stone);
            for(int i=0;i<9;i++)
            {
                float z=82.1f+i*3.3f;
                Tree(-10.1f,z,-1.36f,4.7f); Tree(11.6f,z+.73f,-1.36f,5.0f);
            }
            Sign("은하 근린공원",Point(0,79f,.70f),.27f,Color.white,trim,4.14f);
            for(int i=0;i<4;i++)
            {
                float x=-7+i*4.7f;
                Box("공원 평상",Point(x,95.9f,-.91f),Point(2.70f,1.43f,.113f),walnut,ObstacleLayer);
                DetailModels.ChairLegs(x,95.9f,-1.36f,.39f,1.03f,.52f);
            }
            var trail=Box("공원 운동장 탄성포장",Point(4.4f,102f,-1.331f),Point(11.8f,9.9f,.034f),
                new Color(.51f,.32f,.23f),9);
            var tile=PhotoArt.Estate[5];
            if(tile!=null)
            {
                var mat=TexturedMaterial(tile,Color.white);
                mat.mainTextureScale=new Vector2(5.2f,4.1f);
                trail.GetComponent<MeshRenderer>().sharedMaterial=mat;
            }
            Sign("북쪽 어린이 놀이터",Point(4.4f,96.4f,.69f),.24f,Color.white,trim,4.2f);
            ClimbingArea(6.15f,103.5f);
            ClimbingArea(-4.5f,100.45f);
            PlaygroundEquipment.Rider(3.05f,104.1f,-1.31f);
            HideSet("북쪽 놀이터 장난감 보관실",10.8f,107.3f,-1);
            HideSet("운동장 옆 수거함",-10.6f,104.8f,1);
        }

        static void ClimbingArea(float x,float z)
        {
            float y=-1.34f;
            var metal=new Color(.27f,.40f,.37f);
            for(int i=0;i<4;i++)
            {
                float px=x+(i%2)*2.35f, pz=z+(i/2)*2.0f;
                DetailModels.Tube("정글짐 기초 기둥",Point(px,pz,y),Point(px,pz,y+2.21f),.089f,metal,false);
                Shape("정글짐 바닥 앵커",PrimitiveType.Cylinder,Point(px,pz,y+.024f),
                    new Vector3(.24f,.021f,.24f),stone);
                Shape("정글짐 기둥 둥근 마개",PrimitiveType.Sphere,Point(px,pz,y+2.211f),
                    new Vector3(.092f,.044f,.092f),metal);
            }
            foreach(int i in new[]{0,1,2,3,4})
            {
                float row=z+i*.5f;
                DetailModels.Tube("정글짐 매달리기 봉",Point(x,row,y+2.19f),Point(x+2.35f,row,y+2.19f),
                    .048f,metal,false);
                float step=y+.36f+i*.34f;
                DetailModels.Tube("정글짐 올라가는 봉",Point(x,z,step),Point(x+2.35f,z,step),.048f,metal,false);
            }
            DetailModels.Tube("정글짐 상단 좌측 레일",Point(x,z,y+2.20f),Point(x,z+2f,y+2.20f),.066f,metal,false);
            DetailModels.Tube("정글짐 상단 우측 레일",Point(x+2.35f,z,y+2.20f),Point(x+2.35f,z+2f,y+2.20f),.066f,metal,false);
        }

        static void HideSet(string name,float x,float z,int open)
        {
            float y=-1.4f;
            Box("은신 공간 가림벽",Point(x-open*.74f,z,y+.69f),Point(.2f,2.38f,1.38f),
                trim,ObstacleLayer);
            foreach(int side in new[]{-1,1})
            {
                var bin=Box("대형 재활용 수거함",Point(x,z+side*.90f,y+.56f),
                    Point(.91f,.73f,1.1f),trim,ObstacleLayer);
                var tile=PhotoArt.Estate[4];
                if(tile!=null) bin.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(tile,Color.white);
                Box("수거함 덮개",Point(x,z+side*.90f,y+1.13f),Point(.97f,.77f,.096f),trim);
                SolidProps.BinHardware(x,z+side*.90f,y);
            }
            RegisterCover(name,Point(x+open*.88f,z,y+.035f),Point(x,z,y+.027f),1.85f);
        }

        static void UtilityPole(float x,float z)
        {
            DetailModels.Tube("콘크리트 전봇대",Point(x,z,-1.4f),Point(x,z,5.35f),.24f,stone,false);
            DetailModels.Tube("전봇대 완철",Point(x-.69f,z,4.72f),Point(x+.69f,z,4.72f),.08f,trim);
            for(int i=0;i<3;i++)
            {
                float side=-.54f+i*.54f;
                Shape("애자",PrimitiveType.Cylinder,Point(x+side,z,4.86f),new Vector3(.13f,.085f,.13f),paper);
                if(z>50) DetailModels.Tube("전선",Point(x+side,z,4.96f),Point(x+side,z-12.7f,4.59f),.017f,trim,false);
            }
        }

        static void CleanWall(Transform wall)
        {
            StoryMaterials.Apply(wall,0);
        }

        static void Surf(Transform target,int tile,float x,float z)
        {
            var texture=PhotoArt.City[tile];
            if(texture==null) return;
            var surface=TexturedMaterial(texture,Color.white);
            surface.mainTextureScale=new Vector2(x,z);
            target.GetComponent<MeshRenderer>().sharedMaterial=surface;
        }
    }
}
