using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class EstateExterior
    {
        internal static readonly Vector3 LobbyDoor = Point(8.55f,27.15f,-1.4f);
        static readonly Color stone = new Color(.55f,.57f,.54f);
        static readonly Color gray = new Color(.38f,.43f,.41f);
        static readonly Color leaf = new Color(.22f,.36f,.19f);
        static readonly Color rubber = new Color(.53f,.31f,.24f);

        internal static void Build()
        {
            Ground("아파트 단지 차도",0,33.6f,52f,28f,-1.40f,new Color(.23f,.28f,.29f));
            Ground("중앙 보행로 남쪽",0,23.9f,6.5f,3.8f,-1.37f,stone);
            Ground("중앙 보행로 북쪽",0,45.7f,6.5f,1.4f,-1.37f,stone);
            Ground("북쪽 보행로",0,42.7f,32f,4.5f,-1.38f,stone);
            foreach(int way in new[]{-1,1})Ground("동 사이 보행로",way*10.875f,23.6f,15.25f,2.45f,-1.37f,stone);

            Block("101동",14.05f,27.4f,9.65f,9.4f,14.5f,0);
            Block("102동",-14.45f,27.0f,10.15f,9.0f,16.4f,1);
            Block("103동",15.2f,39.25f,10f,8.6f,17f,2);
            Block("104동",-15.0f,39.8f,10.1f,8.95f,16.9f,0);
            SceneProps.Put("city-commuter-bicycle",Point(8.37f,29.996f,-1.372f),1.16f,8,true);
            CentralPlayground();
            PlaygroundExpansion();
            caretaker = EstateCaretaker(Point(7.13f,23.38f,-1.37f));
            Parking();
            Border();

            MakeBins("학원 옆 분리수거함", 10.9f,-1.9f,0f,-1);
            MakeBins("단지 분리수거장", 5.65f,38.30f,-1.38f,-1);
            ShrubHide("놀이터 수풀", -5.35f,34.3f,-1.4f,1);
            ShrubHide("104동 화단 수풀", -7.15f,43.65f,-1.39f,1);

            foreach (var row in new[] { 22.4f, 28.7f, 35.1f, 43.0f })
            {
                Tree(-7.55f,row,-1.4f,4.3f);
                Tree(7.3f,row+.36f,-1.4f,4.5f);
            }
            Lamp(-4.4f,22.3f,-1.4f);
            Lamp(4.6f,29.5f,-1.4f);
            Lamp(-7.35f,39.8f,-1.4f);
            Lamp(5.45f,44.0f,-1.4f);
            EstateFinish.Refine();
        }

        static void Block(string name,float x,float z,float width,float depth,float height,int tile)
        {
            float ground = -1.4f;
            var core = Box(name,Point(x,z,ground+height*.5f),Point(width,depth,height),
                stone,ObstacleLayer);
            EstateFinish.Apply(core,3);
            EstateFinish.Windows(x,z,width,depth,height);
            Box(name+" 지붕 파라펫",Point(x,z,ground+height),Point(width+.35f,depth+.35f,.34f),gray);
            var footing=Box(name+" 외벽 기단",Point(x,z,ground+.26f),Point(width+.06f,depth+.06f,.51f),gray);
            float center=name=="101동"?27.15f:z;
            EntranceDetails.SideCut(core,center,ground,1.821f,x>0?-1:1,true);
            EntranceDetails.SideCut(footing,center,ground,1.883f,x>0?-1:1,true);
            bool east = x>0;
            float faceX = x + (east ? -1 : 1)*(width*.5f+.035f);
            float side = east ? -1f : 1f;
            for (int i=1; i<=4; i++)
            {
                float y = ground+i*2.92f;
                Box("발코니 돌출 슬래브",Point(faceX + side*.13f,z,y),
                    Point(.34f,depth*.86f,.12f),GrayAt(i));
                Box("전면 층간 슬래브",Point(x,z-depth*.5f-.09f,y),
                    Point(width*.92f,.22f,.105f),GrayAt(i));
            }
            Sign(name,Point(x,z-depth*.5f-.09f,ground+2.5f),.32f,Color.white,gray,2.0f);
            FacadeDepth(faceX,side,z,depth,ground);
            Box("외벽 배수관",Point(faceX + side*.065f,z+depth*.41f,ground+height*.5f),
                Point(.076f,.075f,height-.3f),gray);
        }

        static void FacadeDepth(float face,float direction,float z,float depth,float floor)
        {
            float toward = face+direction*.53f;
            Color frame = new Color(.57f,.60f,.58f);
            for(int level=1;level<5;level++)
            {
                float y=floor+.12f+level*2.92f;
                foreach(int side in new[]{-1,1})
                {
                    float center=z+depth*.235f*side;
                    float length=depth*.315f;
                    Box("발코니 바닥 단차",Point(face+direction*.27f,center,y),
                        Point(.61f,length,.127f),frame);
                    Box("발코니 레일",Point(toward,center,y+.91f),Point(.059f,length,.059f),frame);
                    Box("발코니 하단 레일",Point(toward,center,y+.18f),Point(.055f,length,.057f),frame);
                    for(int bar=0;bar<9;bar++)
                    {
                        float zz=center-length*.48f+bar*length*.12f;
                        Box("발코니 난간 살",Point(toward,zz,y+.56f),Point(.032f,.031f,.73f),frame);
                    }
                    foreach(int end in new[]{-1,1})
                    {
                        float endZ=center+end*length*.49f;
                        Box("발코니 측면 난간",Point(face+direction*.267f,endZ,y+.86f),
                            Point(.58f,.051f,.059f),frame);
                    }
                }
            }
        }

        static void Bike(float x,float z,float floor,Color paint)
        {
            const float radius=.309f;
            Vector3 rear=Point(x,z-.55f,floor+.314f);
            Vector3 front=Point(x,z+.56f,floor+.314f);
            BikeWheel(rear,radius);
            BikeWheel(front,radius);
            var bottom=Point(x,z-.033f,floor+.365f);
            var neck=Point(x,z+.367f,floor+.778f);
            var saddle=Point(x,z-.201f,floor+.849f);
            foreach(var link in new[]{ (rear,bottom),(bottom,neck),(neck,saddle),(saddle,rear),(bottom,saddle) })
                DetailModels.Tube("자전거 프레임",link.Item1,link.Item2,.038f,paint,false);
            DetailModels.Tube("앞바퀴 포크",front,neck,.045f,DetailModels.Steel);
            DetailModels.Tube("핸들 스템",neck,Point(x,z+.35f,floor+.94f),.032f,DetailModels.Steel);
            DetailModels.Tube("자전거 핸들",Point(x-.22f,z+.35f,floor+.95f),
                Point(x+.22f,z+.35f,floor+.95f),.032f,DetailModels.Steel);
            Shape("자전거 안장",PrimitiveType.Sphere,saddle+Vector3.up*.022f,
                new Vector3(.16f,.05f,.20f),new Color(.10f,.12f,.12f));
        }

        static void BikeWheel(Vector3 center,float radius)
        {
            var rubber = new Color(.061f,.069f,.068f);
            Vector3 Last(float angle) => center + Point(0,Mathf.Sin(angle)*radius,Mathf.Cos(angle)*radius);
            for(int i=0;i<18;i++)
            {
                float angle=i*Mathf.PI*2/18;
                DetailModels.Tube("자전거 타이어",Last(angle),Last(angle+Mathf.PI*2/18),.034f,rubber,false);
                if(i%2==0)
                    DetailModels.Tube("자전거 바큇살",center,Last(angle),.009f,DetailModels.Steel,false);
            }
        }


        static Color GrayAt(int floor) => Color.Lerp(gray,stone,.60f+floor*.06f);

        static void Entry()
        {
            float x=LobbyDoor.x;
            float z=LobbyDoor.z;
            var dark = new Color(.15f,.23f,.23f);
            var glass = Box("101동 공동현관 유리",Point(x+.31f,z,-.29f),
                Point(.07f,1.52f,2.11f),dark);
            glass.GetComponent<MeshRenderer>().material.SetFloat("_Glossiness",.82f);
            Box("공동현관 차양",Point(x+.07f,z,1.02f),Point(1.7f,2.4f,.12f),gray);
            Box("공동현관 틀",Point(x+.22f,z+.78f,-.34f),Point(.13f,.10f,2.06f),gray);
            Box("공동현관 틀",Point(x+.22f,z-.78f,-.34f),Point(.13f,.10f,2.06f),gray);
            Box("공동현관 중앙 프레임",Point(x+.25f,z,-.32f),Point(.11f,.067f,2.09f),gray);
            Box("호출기",Point(x+.20f,z+.82f,-.03f),Point(.10f,.18f,.27f),stone);
            Box("호출기 화면",Point(x+.144f,z+.82f,.034f),Point(.025f,.12f,.067f),dark);
            for(int i=0;i<4;i++) Box("호출기 버튼",Point(x+.143f,z+.82f+(i-1.5f)*.031f,-.075f),
                Point(.022f,.018f,.019f),dark);
            Box("현관 발매트",Point(x-.38f,z,-1.36f),Point(.64f,1.23f,.022f),dark);
        }

        static void CentralPlayground()
        {
            var floor = Box("중앙 놀이터 탄성 포장",Point(-.12f,35.40f,-1.38f),
                Point(17.2f,19.1f,.041f),rubber,9);
            FinishEstate(floor,5,8,7,Color.white);
            Color paint = new Color(.37f,.51f,.50f);
            SceneProps.Put("wooden-swing-set",Point(-4.23f,30.5f,-1.35f),2.31f,0,true);
            SceneProps.Put("playground-slide",Point(2.82f,35.64f,-1.345f),2.75f,180,true);
            PlaygroundEquipment.Rider(-3.0f,39.42f,-1.39f);
            SceneProps.Put("slatted-park-bench",Point(-7.6f,31.0f,-1.36f),.856f,-7.6f>0?-90:90,true);
            SceneProps.Put("slatted-park-bench",Point(7.55f,37.0f,-1.36f),.856f,7.55f>0?-90:90,true);
            SceneProps.Put("slatted-park-bench",Point(7.55f,41.5f,-1.36f),.856f,7.55f>0?-90:90,true);
        }
        static Actor caretaker;

        internal static Vector3 CaretakerPosition => caretaker.Root.position;
        internal static Transform CaretakerSpeaker => caretaker.Root;
        internal static void CaretakerVoice(DialogueVoice voice) => caretaker.Speech(voice.Expression(caretaker.Root));

        internal static void AnimateCaretaker(Vector3 viewer,bool speaking)
        {
            if(caretaker==null) return;
            var heading=viewer-caretaker.Root.position;
            heading.y=0;
            if(Chapter2.FlatDistance(viewer,caretaker.Root.position)>6f) heading=Vector3.left;
            caretaker.Pose(caretaker.Root.position,heading,speaking ? 1.04f : .12f);
            caretaker.Animate();
        }

        static void PlaygroundExpansion()
        {
            float floor=-1.4f;
            Color frame=new Color(.31f,.44f,.39f);
            Color stain=new Color(.53f,.36f,.22f);

            var roof=Box("놀이터 놀이집 지붕",Point(5.96f,31.71f,floor+1.73f),
                Point(3.23f,2.57f,.14f),frame);
            roof.rotation=Quaternion.Euler(0,0,0);
            foreach(int side in new[]{-1,1})
            {
                var sideWall=Box("놀이집 깊은 측벽",Point(5.96f+side*1.40f,31.73f,floor+.80f),
                    Point(.20f,2.30f,1.59f),stain,ObstacleLayer);
                DetailModels.FinishDetail(sideWall,5,new Color(.82f,.74f,.65f));
                DetailModels.Tube("놀이집 출입구 기둥",Point(5.96f+side*1.37f,30.58f,floor),
                    Point(5.96f+side*1.37f,30.58f,floor+1.75f),.10f,frame,false);
                Box("놀이집 작은 받침",Point(5.96f+side*1.16f,30.56f,floor+.23f),
                    Point(.48f,.19f,.46f),stain,ObstacleLayer);
            }
            var rear=Box("놀이집 뒤 벽",Point(5.96f,32.84f,floor+.79f),
                Point(2.89f,.20f,1.60f),stain,ObstacleLayer);
            DetailModels.FinishDetail(rear,5,Color.white);
            Box("놀이집 출입구 낮은 보",Point(5.96f,30.64f,floor+1.39f),
                Point(2.80f,.19f,.27f),frame);
            Sign("놀이집",Point(5.96f,30.535f,floor+1.64f),.18f,Color.white,frame,1.34f);
            RegisterCover("놀이터 놀이집",Point(5.96f,30.10f,floor+.034f),
                Point(5.96f,31.72f,floor+.03f));

            foreach(int end in new[]{-1,1})
            {
                var panel=Box("미끄럼틀 아래 가림판",Point(2.50f,36.04f+end*.56f,floor+.46f),
                    Point(1.25f,.11f,.88f),frame,ObstacleLayer);
                DetailModels.FinishDetail(panel,5,new Color(.79f,.83f,.73f));
            }
            RegisterCover("미끄럼틀 아래",Point(1.38f,36.04f,floor+.04f),Point(2.42f,36.04f,floor+.027f));

            Box("모래 놀이 구역",Point(-5.0f,37.75f,floor+.025f),Point(3.4f,2.63f,.044f),
                new Color(.59f,.50f,.36f));
            foreach(int side in new[]{-1,1})
            {
                Box("모래밭 나무 경계",Point(-5f+side*1.72f,37.75f,floor+.066f),
                    Point(.13f,2.88f,.13f),stain);
                Box("모래밭 나무 경계",Point(-5f,37.75f+side*1.375f,floor+.066f),
                    Point(3.5f,.13f,.13f),stain);
            }
            Box("벤치 쉼터 차양",Point(-3.51f,41.6f,floor+2.36f),Point(4.11f,2.62f,.13f),frame);
            for(int i=0; i<4; i++)
            {
                float x=-5.33f+(i%2)*3.65f;
                float z=40.5f+(i/2)*2.17f;
                DetailModels.Tube("벤치 쉼터 기둥",Point(x,z,floor),Point(x,z,floor+2.40f),.10f,frame,false);
            }
            var seat=Box("쉼터 나무 벤치",Point(-3.51f,42.27f,floor+.46f),
                Point(2.58f,.47f,.08f),stain,ObstacleLayer);
            DetailModels.FinishDetail(seat,5,Color.white);
            DetailModels.ChairLegs(-3.51f,42.27f,floor,.43f,1.05f,.15f);
        }


        static void Parking()
        {
            for(int i=0;i<9;i++)
            {
                float z=22.5f+i*2.25f;
                Box("주차 구획선",Point(-22.05f,z,-1.385f),Point(3.15f,.087f,.017f),Color.white);
                Box("주차 구획선",Point(22.03f,z,-1.385f),Point(3.08f,.087f,.017f),Color.white);
            }
            SceneProps.Put("white-suv",Point(-22.1f,26.1f,-1.389f),1.642f,90,true);
            Vehicle(22.1f,30.65f,-1.4f,new Color(.43f,.45f,.44f)).Rotate(0,-90,0);
            SceneProps.Put("white-city-car",Point(22.1f,38.25f,-1.389f),1.518f,-90,true);
            for(int i=0;i<5;i++)
                Box("단지 횡단보도",Point(-1.53f+i*.74f,21.45f,-1.374f),Point(.39f,1.28f,.016f),
                    new Color(.82f,.82f,.73f));
        }

        static void Border()
        {
            foreach(float x in new[]{ -25.0f,25.0f })
            {
                // The market and gallery each need a usable pedestrian gate through the estate wall.
                foreach(var span in new[]{new Vector2(20.1f,26.9f),new Vector2(31.1f,47.1f)}){
                    float length=span.y-span.x;
                    var wall=Box("단지 경계 담장",Point(x,(span.x+span.y)*.5f,-.67f),
                        Point(.24f,length,1.42f),stone,ObstacleLayer);
                    Finish(wall,PhotoArt.Surface.Brick,length/2,1,Color.white);
                    Box("화강석 두겁",Point(x,(span.x+span.y)*.5f,.072f),Point(.302f,length,.083f),gray);
                    float z=span.x>30?span.x:span.y;
                    var pier=Box("보행자 출입구 기둥",Point(x,z,-.398f),Point(.46f,.46f,2.014f),gray,ObstacleLayer);
                    StreetFinish.Wrap(pier,"concrete_tiles_02",1.192f);
                    Box("문주등",Point(x,z,.699f),Point(.324f,.324f,.196f),new Color(.95f,.867f,.709f));
                    Box("문주등 지붕",Point(x,z,.81f),Point(.409f,.409f,.04f),gray);
                }
            }
            foreach(float x in new[]{ -13.2f,13.2f })
            {
                var wall = Box("단지 출구 옆 담장",Point(x,47.4f,-.65f),
                    Point(22.5f,.25f,1.50f),stone,ObstacleLayer);
                Finish(wall,PhotoArt.Surface.Brick,11,1,Color.white);
            }
            foreach(int dir in new[]{-1,1}){
                foreach(bool rear in new[]{false,true}){
                    float height=rear?2.765f:3.32f;
                    float x=dir*(rear?2.21f:2.489f),z=rear?47.367f:22.169f;
                    var support=Box("단지 출입구 석재 기둥",Point(x,z,-1.4f+height*.5f),Point(.286f,.331f,height),stone,ObstacleLayer);
                    StreetFinish.Wrap(support,"concrete_tiles_02",1.55f);
                    Box("기둥 하단 보호대",Point(x,z,-1.122f),Point(.399f,.433f,.556f),gray,ObstacleLayer);
                    Box("대문 조명",Point(x,z-.197f,.588f),Point(.122f,.092f,.674f),new Color(.932f,.883f,.764f));
                }
            }
            Box("단지 주출입구 상부보",Point(0,22.182f,1.925f),Point(5.46f,.352f,.526f),stone);
            var panelPier=Box("북문 안내판 측주",Point(6.59f,47.367f,.727f),Point(.28f,.331f,1.274f),stone,ObstacleLayer);
            StreetFinish.Wrap(panelPier,"concrete_tiles_02",1.192f);
            Wayfinding.Gate("은하아파트   단지 후문","EUNHA   RESIDENCE     /     NORTH   GATE",Point(4.4f,47.37f,1.369f),4.784f,.51f,false);
            Box("북문 서측 기둥 마감",Point(-2.21f,47.367f,1.389f),Point(.347f,.413f,.061f),gray);
            Sign("은하아파트",Point(0,21.952f,1.9f),.33f,Color.white,gray,5.35f);

        }

        static void MakeBins(string name,float x,float z,float floor,int open)
        {
            var wall = Box("분리수거 칸막이",Point(x-open*.52f,z,floor+.70f),
                Point(.24f,2.35f,1.47f),gray,ObstacleLayer);
            Finish(wall,PhotoArt.Surface.Shutter,1.4f,1,Color.white);
            foreach(int side in new[]{ -1,1 })
            {
                var bin=Box("대형 쓰레기통",Point(x,z+side*.79f,floor+.54f),Point(.68f,.61f,1.06f),
                    leaf,ObstacleLayer);
                FinishEstate(bin,4,1,1,Color.white);
                Box("쓰레기통 덮개",Point(x,z+side*.79f,floor+1.09f),Point(.77f,.70f,.11f),leaf);
                SolidProps.BinHardware(x,z+side*.79f,floor);
                Box("쓰레기통 손잡이",Point(x+open*.37f,z+side*.79f,floor+.91f),
                    Point(.076f,.33f,.063f),gray);
            }
            RegisterCover(name,Point(x+open*.82f,z,floor+.035f),Point(x,z,floor+.025f),1.84f,true);
        }

        static void ShrubHide(string name,float x,float z,float floor,int open)
        {
            foreach(int side in new[]{ -1,1 })
            {
                var shrubs=Box("수풀",Point(x,z+side*.80f,floor+.55f),Point(1.36f,.54f,1.16f),leaf,ObstacleLayer);
                FinishEstate(shrubs,3,1.5f,1f,Color.white);
            }
            var back=Box("수풀 안쪽",Point(x-open*.77f,z,floor+.57f),Point(.39f,2.15f,1.18f),leaf,ObstacleLayer);
            FinishEstate(back,3,1.7f,1f,Color.white);
            RegisterCover(name,Point(x+open*.91f,z,floor+.035f),Point(x,z,floor+.02f));
        }

        static void FinishEstate(Transform item,int tile,float x,float y,Color tint)
        {
            var texture=PhotoArt.Estate[tile];
            if(texture == null) return;
            var surface=TexturedMaterial(texture,tint);
            surface.mainTextureScale=new Vector2(x,y);
            item.GetComponent<MeshRenderer>().sharedMaterial=surface;
        }
    }
}
