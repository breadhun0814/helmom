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
            internal Rect Footprint;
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
                try { Interior(site);InteriorDetails.Trim(site.Inside.x);LocalInteriors.Suspend(BuildParent);Physics.SyncTransforms();FloorFinish.Shade(BuildParent); }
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
            foreach(int edge in new[]{-1,1})
                Ground("단지 외곽 연결 도로",edge*40.75f,33.54f,29.52f,27.94f,-1.411f,stone);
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
                Exterior("은하마트",-37,52.55f,18,11.1f,4,0),
                Exterior("새빛 사무실",37,51.125f,18,12.25f,5,1),
                Exterior("동네 도서관",-38,80,17,15,6,2),
                Exterior("은하 보건의원",38,77.075f,17,12.15f,7,2),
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
                Exterior("달빛미술관",38f,34.4f,25f,9.8f,18,5),
                Exterior("은하 제과점",-37f,65.275f,13f,4.15f,19,6),
                Exterior("모퉁이 카페",37f,64.275f,13f,3.55f,20,7),
                Exterior("늘봄약국",37f,90.75f,12f,4.6f,21,8)
            };

            Ground("남쪽 상가 앞 인도",0,-14.42f,27,3.48f,-.025f,stone);
            for(int i=11;i<=17;i++)
            {
                var room=Buildings[i];
                if(room.FromHall) continue;
                if(i==15||i==16){
                    int side=i==15?1:-1;
                    var jamb=room.Entrance+Vector3.left*(.21f*side);
                    EntranceDetails.ApartmentDoor(room.Name,jamb,side);
                    Box("측면 출입구 차양",jamb+Vector3.up*2.363f,new Vector3(.871f,.181f,2.21f),trim);
                    continue;
                }
                if(i==17){EntranceDetails.Sliding("은하빌딩 현관",Point(.0f,-15.69f,0),1.61f,true);continue;}
                EntranceDetails.Sliding(room.Name+" 출입문",room.Entrance+Point(0,.22f,0),1.43f);
                Sign(room.Name,room.Entrance+Point(0,.13f,2.39f),.198f,Color.white,trim,2.28f);
            }

            for(int i=0;i<11;i++)
            {
                float z=49f+i*6.35f;
                if(z<78)Lamp(-15.27f,z+1.57f,-1.36f);else Lamp(-15.36f,z+.9f,-1.399f);
                Lamp(15.36f,z+.8f,-1.4f);
                if(i%2==0)
                {
                    Tree(-12.5f,z,-1.4f,5.2f); if(i!=2&&i!=4) Tree(12.7f,z+2f,-1.4f,4.9f);
                    else if(i==2)Tree(4.62f,61.3f,-1.37f,4.7f);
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
            MarketApproach.Build();
            MarketWalk.Build();
            Vehicle(25.5f,65f,-1.4f,new Color(.46f,.45f,.42f));
            Vehicle(-26f,100f,-1.4f,new Color(.26f,.31f,.32f));
            UrbanEdge.North();StreetRepair.Build();
            Sign("은하 생활로 후문",Point(0,118.65f,1.362f),.32f,Color.white,trim,4.28f);
        }

        static BuildingInfo Apartment(string label,Vector3 door,int index)
        {
            int side=door.x<0?1:-1;
            var at=door+new Vector3(-side*.21f,0,0);
            EntranceDetails.ApartmentDoor(label,at,side);
            Box(label+" 현관 처마",door+Point(-side*.23f,0,2.39f),Point(1.38f,2.64f,.13f),trim);
            return Make(label,door,index,-1);
        }

        static BuildingInfo Exterior(string label,float x,float z,float w,float d,int index,int kind)
        {
            var displays=new WindowDisplay();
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
                    if(kind==5&&side<0&&floor>0)continue;
                    float facade=z+side*d*.50f;
                    if(floor==0&&side<0){
                        foreach(float flank in new[]{-1,1})Box("현관 좌우 기단",Point(x+flank*(w*.25f+.61f),facade,y+.13f),Point(w*.5f-1.11f,.20f,.18f),stone);
                    }else Box("콘크리트 층 경계",Point(x,facade,y+.13f),Point(w+.16f,.20f,.18f),stone);
                    for(int bay=-2;bay<=2;bay++)
                    {
                        if(floor==0&&bay==0&&(side<0||index==8||index==18)) continue;
                        float px=x+bay*w*.181f;
                        if(floor==0&&side<0){
                            float clear=w*.14f;
                            if(Mathf.Abs(px-x)-clear*.5f<1.66f)
                                px=x+Mathf.Sign(px-x)*(1.66f+clear*.5f);
                            displays.Pane(px,y,facade,clear,index,bay);
                            continue;
                        }
                        var glass=Box("금속창과 깊은 유리",Point(px,facade,y+1.63f),
                            Point(w*.14f,.16f,floor==0?1.87f:1.50f),new Color(.24f,.35f,.37f));
                        WindowLight.Fit(glass);
                        Box("창틀 아래 빗물 턱",Point(px,facade+side*.08f,y+.79f),Point(w*.146f,.25f,.071f),trim);
                        Box("유리창 가운데 세로살",Point(px,facade+side*.088f,y+1.64f),Point(.055f,.037f,1.52f),stone);
                    }
                }
            }
            Box("옥상 파라펫",Point(x,z,-1.4f+storeys),Point(w+.23f,d+.12f,.32f),trim);
            displays.Finish();
            float front=start-.055f;
            var portal=Point(x,front-.47f,-1.4f);
            Box(label+" 석재 현관 차양",Point(x,front-.52f,1.00f),Point(4.89f,1.6f,.14f),trim);
            var pad=Box(label+" 현관 바닥",Point(x,front-.683f,-1.383f),Point(4.37f,1.264f,.045f),stone);
            StreetFinish.Wrap(pad,"concrete_tiles_02",1.859f);
            var mat=Box("논슬립 바닥",Point(x,front-.606f,-1.349f),Point(2.25f,.906f,.015f),trim);
            InteriorFinish.Apply(mat,2);
            EntranceDetails.Recess(shell,x,2.22f,2.35f,2.02f);
            // The shell stops 48 cm behind the display glass. Keep a clear portal
            // between the two collision strips, including space for the sliding leaves.
            float sideWidth=w*.5f-1.18f;
            foreach(int flank in new[]{-1,1}){
                var sill=new GameObject(label+" 진열창 충돌 경계"){layer=ObstacleLayer};
                sill.transform.position=new Vector3(x+flank*(1.18f+sideWidth*.5f),-.09f,start+.15f);
                sill.AddComponent<BoxCollider>().size=new Vector3(sideWidth,2.66f,.66f);
            }
            EntranceDetails.Foyer(label,Point(x,front,-1.37f),2.22f);
            EntranceDetails.Sliding(label+" 입구",Point(x,front,-1.37f),2.22f);
            var shopColor=index switch{
                19=>new Color(.382f,.207f,.129f),20=>new Color(.148f,.224f,.189f),
                21 or 7=>new Color(.033f,.341f,.257f),4=>new Color(.577f,.124f,.064f),
                6 or 18=>new Color(.171f,.265f,.337f),8=>new Color(.174f,.321f,.411f),_=>trim};
            float canopy=index==5?2.369f:index==4?1.703f:1.382f;
            StreetRepair.Fascia(index,label,Point(x,front-canopy,1.049f),shopColor);
            foreach(int side in new[]{-1,1}){
                Box("현관 간판 테두리",Point(x,front-canopy-.054f,1.049f+.212f*side),Point(4.728f,.009f,.013f),stone);
                Box("간판 끝 마개",Point(x+side*2.362f,front-canopy+.068f,1.049f),Point(.031f,.234f,.445f),shopColor);
                if(index==5)Box("사무실 안내판 브래킷",Point(x+side*1.842f,front-canopy+.099f,1.289f),Point(.064f,.216f,.515f),trim);
            }
            CityArchitecture.Front(x,front,w,kind,index);
            AlleyPaving.Run(x,front,w,index);
            UrbanEdge.Flanks(x,z,w,d,floors,kind,index);
            var info=Make(label,portal,index,kind);
            info.Footprint=new Rect(x-w*.5f,start,w,d);
            return info;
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
                    // InteriorDetails.Trim finishes both side walls.
                }
                for(int i=0;i<3;i++)
                {
                    float z=4.4f-i*4.4f;
                    Box("등기구",Point(x-1.7f,z,y+(info.Kind==1||info.Market?2.68f:2.79f)),Point(2.2f,.30f,.1f),Color.white);
                    var light=new GameObject(info.Name+" 실내 조명").AddComponent<Light>();
                    light.transform.SetParent(BuildParent,true);
                    light.type=LightType.Point;
                    light.transform.position=Point(x-1.9f,z,y+2.31f);
                    light.range=8.1f; light.intensity=.68f; light.color=new Color(1,.96f,.88f);
                }
                if(info.Kind<4&&info.Kind!=1&&info.SiteIndex!=7)Sign((floor+1)+"층  ·  "+info.Name,Point(x-2.8f,7.33f,y+2.13f),.24f,Color.white,trim,4.9f);
                InteriorFitout(info,x,y,floor);
                NeighborhoodFit.Dress(info);
                if(info.Kind==1||info.Market)InteriorFinish.Ceiling(x,y);
                ShopDesign.FinishRoom(info);
                RearDoorModel.Inside(RearAccess.routes?[info.SiteIndex]);
            }
            Slab(x,0,w,d,levels*2.95f+.01f,ObstacleLayer);
            EntranceDetails.Sliding(info.Name+" 안쪽 출입문",Point(x,-7.47f),2.40f,true);
            Slab(x,-8.205f,2.54f,1.41f,0,porcelain:info.Market);
            var bulkhead=Box("현관 바람막이 외벽",Point(x,-8.87f,1.12f),Point(2.53f,.14f,2.23f),trim,ObstacleLayer);
            bulkhead.GetComponent<Renderer>().enabled=false;
            Box("전실 천장",Point(x,-8.16f,2.273f),Point(2.61f,1.54f,.141f),paper);
            Vector3 outward=info.SiteIndex switch {
                0 or 2 or 16 => Vector3.left, 1 or 3 or 15 => Vector3.right, 17 => Vector3.forward, _ => Vector3.back
            };
            StreetView.Exit(Point(x,-8.78f),info.Entrance+.17f*outward,outward,2.483f,2.24f);
            foreach(int side in new[]{-1,1})
                Box("현관 바람막이 측벽",Point(x+side*1.27f,-8.19f,1.12f),
                    Point(.12f,1.36f,2.23f),paper,ObstacleLayer);
            Sign("나가는 곳",Point(x,-7.36f,2.49f),.22f,Color.white,trim,1.81f,true);
            LobbyFinish.Add(info);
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
            else if(layer==9)ShopDesign.Floor(floor,furnishingKind);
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
            if(info.Kind==5){MoonGallery.Interior(x,y);return;}
            if(info.Kind==1){NeighborhoodBlocks.OfficeFloor(x,y,floor);return;}
            if(info.Kind>=6){NeighborhoodBlocks.SmallShop(x,y,floor,info.Kind);return;}
            if(info.Kind==-1){ Residential.SuiteWing(x,info.SiteIndex);return; }
            if(info.Kind==4){LocalInteriors.Academy(x);return;}
            if(info.SiteIndex==7){LocalInteriors.Clinic(x);return;}
            Specials(info,x,y);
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


        static void Specials(BuildingInfo info,float x,float y)
        {
            if(info.Name.Contains("세탁"))
            {
                for(int k=0;k<3;k++)
                {
                    float pos=x-6.9f+k*1.31f;
                    var washer=Box("세탁기 본체",Point(pos,5.5f,y+.545f),Point(1.12f,.86f,1.08f),stone,ObstacleLayer);
                    DetailModels.FinishDetail(washer,3,Color.white);
                    LaundryFinish.Front(pos,y,5.07f,false,k);
                }
            }
            else if(info.Name.Contains("도서관"))
            {
                for(int i=0;i<2;i++)
                {
                    NeighborhoodBlocks.Bookcase(x-6.23f,1.48f+i*3.15f,y);
                }
            }
        }


        static void Park()
        {
            Ground("북쪽 공원 산책 바닥",0,95.3f,39,34,-1.36f,stone);
            void Patch(string title,float x,float z,float w,float d,float height,string surface,float meters){
                var slab=Box(title,Point(x,z,height-.037f),Point(w,d,.074f),stone,9);
                StreetFinish.Wrap(slab,surface,meters);
            }
            void Gate(string label,float x,float z,float w){
                Wayfinding.Gate(label,label.Contains("근린")?"EUNHA   NEIGHBORHOOD   PARK":"NORTH   PLAYGROUND",Point(x,z,1.387f),w+.147f,.373f,true);
                for(int s=-1;s<=1;s+=2){
                    float px=x+s*(w*.5f-.127f);
                    var column=Box("공원 원목 문설주",Point(px,z+.088f,.006f),Point(.17f,.18f,2.727f),walnut,ObstacleLayer);
                    StoryMaterials.Apply(column,1);
                    Box("기둥 받침",Point(px,z+.088f,-1.19f),Point(.272f,.268f,.333f),stone,ObstacleLayer);
                }

            }
            Gate("은하 근린공원",-4.7f,79,4.257f);Gate("북쪽 어린이 놀이터",8.6f,96.4f,4.26f);
            Patch("산책로 석재",0,95.3f,3.727f,33.96f,-1.337f,"concrete_tiles_02",2.22f);
            foreach(int side in new[]{-1,1}){
                float tx=side<0?-10.1f:11.6f;
                for(int j=0;j<9;j++){
                    float z=82.1f+j*3.3f+(side>0?.73f:0);
                    Tree(tx,z,-1.358f,4.34f+.382f*(j%4));
                    if(j%3==0){
                        SceneProps.Put("slatted-park-bench",Point(tx+side*1.85f,z,-1.332f),.891f,side*90,true);
                        StreetTree.Hedge(new Vector3(tx,-1.049f,z+1.27f),new Vector3(1.14f,.565f,1.34f));
                    }
                }
                Patch("가로수 녹지",tx,94.398f,2.24f,29.599f,-1.339f,"grass_path_2",2.47f);
                Patch("잔디 쉼터",side*5.182f,87.691f,6.022f,12.88f,-1.337f,"grass_path_2",3.31f);
                Patch("바깥 순환로",tx+side*2.7f,94.4f,3.059f,30.5f,-1.337f,"herringbone_pavement_02",2.867f);
                for(int i=0;i<2;i++){
                    float x=side*(4.238f+1.98f*i),z=84.285f+i*6.347f;
                    SceneProps.Put("wooden-picnic-table",Point(x,z,-1.324f),.795f,side*(i==0?0:36),true);
                    SceneProps.Put("instant-noodle-cup",Point(x,z,-.524f),.122f,19*i);
                }
            }
            var trail=Box("공원 운동장 탄성포장",Point(4.4f,102f,-1.331f),Point(11.8f,9.9f,.034f),new Color(.51f,.32f,.23f),9);
            var tile=PhotoArt.Estate[5];
            if(tile!=null){
                var mat=TexturedMaterial(tile,Color.white);mat.mainTextureScale=new Vector2(5.2f,4.1f);
                trail.GetComponent<MeshRenderer>().sharedMaterial=mat;
            }
            Patch("놀이마당 서쪽 잔디",-5.315f,102f,6.012f,11.21f,-1.33f,"grass_path_2",3.228f);
            SceneProps.Put("playground-climbing-dome",Point(6.15f,102.78f,-1.31f),2.311f,24,true);
            SceneProps.Put("playground-monkey-bars",Point(-4.5f,100.45f,-1.324f),2.15f,-15,true);
            SceneProps.Put("playground-slide",Point(-5.7f,105.17f,-1.324f),2.316f,90,true);
            SceneProps.Put("slatted-park-bench",Point(8.84f,99.27f,-1.309f),.871f,-90,true);
            PlaygroundEquipment.Rider(3.05f,104.1f,-1.31f);
            HideSet("북쪽 놀이터 장난감 보관실",10.8f,107.3f,-1);
            HideSet("운동장 옆 수거함",-10.6f,104.8f,1);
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
            RegisterCover(name,Point(x+open*.88f,z,y+.035f),Point(x,z,y+.027f),1.85f,true);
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
