using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class Interiors
    {
        internal static readonly Vector3 Desk = Point(98.32f,-2.04f,.03f);
        internal static readonly Vector3 RearDoor = Point(103.12f,-4.72f,.03f);
        internal static readonly Vector3 HallClassDoor = Point(112.00f,4.21f,.03f);
        internal static readonly Vector3 HallExit = Point(114.18f,-4.17f,.03f);
        internal static readonly Vector3 SnackEntrance = Point(7.2f,-7.7f);
        internal static readonly Vector3 SnackExit = Point(143.40f,-3.25f);
        internal static readonly Vector3 SnackCounter = Point(145.05f,2.34f);
        internal static readonly Vector3 LobbyExit = Point(168.40f,-2.98f,.02f);
        internal static readonly Vector3 Mailboxes = Point(168.75f,2.67f,.02f);
        static readonly Color plaster = new Color(.81f,.81f,.72f);
        static readonly Color timber = new Color(.51f,.37f,.24f);
        static readonly Color dark = new Color(.14f,.20f,.19f);
        static readonly Color steel = new Color(.36f,.42f,.41f);
        static Actor teacher;
        static Actor snackOwner;
        static readonly System.Collections.Generic.List<Transform> studentsInSeats = new System.Collections.Generic.List<Transform>();
        static TextMesh work;

        static readonly int[] ClassLooks={1,3,0,5,2,4,7,6};
        static readonly string[] ClassNames={"지우","민서","서호","수아","현우","시윤","유나","지훈"};
        static readonly System.Collections.Generic.List<Vector3> classContactPositions = new System.Collections.Generic.List<Vector3>();
        const string Calculation = "y = x² − 4x + 3\n   = (x − 2)² − 1";

        internal static void Build()
        {
            var previous=BuildParent;
            var wing=new GameObject("학원 실내").transform;
            wing.SetParent(previous,true);BuildParent=wing;
            try{CreateAcademy();Physics.SyncTransforms();FloorFinish.Shade(wing);}
            finally{BuildParent=previous;}
            AcademyFront();
            CreateSnackShop();
            Lobby();
        }

        internal static void DisplayTeacher(ChalkLesson.Stage stage,float progress,Vector3 viewer)
        {
            Vector3 heading = stage == ChalkLesson.Stage.Looking ? Vector3.back : Vector3.forward;
            teacher.Pose(teacher.Root.position,heading,stage == ChalkLesson.Stage.Writing ? 1f : 0f);
            teacher.Animate();
            int length = Mathf.Clamp(10 + Mathf.CeilToInt(progress*(Calculation.Length-10)),10,Calculation.Length);
            if (work.text.Length != length) work.text = Calculation.Substring(0,length);
        }

        internal static Transform Speaker(string name)
        {
            if(name=="선생님") return teacher.Root;
            if(name=="사장님") return snackOwner.Root;
            int seat=System.Array.IndexOf(ClassNames,name);
            return seat>=0 && seat<studentsInSeats.Count ? studentsInSeats[seat] : null;
        }

        internal static void VoiceFrames(DialogueVoice voice,Vector3 viewer)
        {
            teacher.Speech(voice.Expression(teacher.Root));
            snackOwner.Speech(voice.Expression(snackOwner.Root));
            for(int i=0; i<studentsInSeats.Count; i++)
            {
                Transform student=studentsInSeats[i];
                var face=voice.Expression(student);
                SeatedSpeech(student,face);
                float ambient=1.7f*Mathf.Sin(Time.time*.72f+i*.63f);
                Vector3 at=viewer-student.position;
                float attention=at.sqrMagnitude>.01f ?
                    Mathf.Clamp(Vector3.SignedAngle(Vector3.forward,at,Vector3.up),-48f,48f) : 0f;
                float speaking=face.Speaking ? 1f : 0f;
                float yaw=Mathf.Lerp(ambient,attention,speaking*.085f);
                student.localRotation=Quaternion.RotateTowards(student.localRotation,
                    Quaternion.Euler(Mathf.Sin(Time.time*3.3f)*face.Emphasis*.4f,yaw,0),170f*Time.deltaTime);
            }
        }


        internal static bool ClassContact(Vector3 location, bool scanning, bool escaped,
            out string label,out string line)
        {
            if(Chapter2.FlatDistance(teacher.Root.position,location)<1.58f)
            {
                label="수학 선생님";
                line=escaped ? "선생님  “돌아왔니? 여기까지 했어. 다음 시간에 계속하자.”" :
                    scanning ? "선생님  “질문 있어? 앉아서 손 들어도 돼.”" :
                    "선생님  “이 식을 다 적고 나면 질문 받을게.”";
                return true;
            }

            int nearest=-1;
            float distance=1.43f;
            for(int i=0; i<classContactPositions.Count; i++)
            {
                float test=Chapter2.FlatDistance(location,classContactPositions[i]);
                if(test >= distance) continue;
                distance=test;
                nearest=i;
            }
            if(nearest < 0)
            {
                label=line="";
                return false;
            }

            string[] whispers={
                "선생님 분필 내려놓으면 금방 돌아봐.","뒷문 손잡이 조용히 눌러야 돼.",
                "이 문제 답은 뒤에 나와. 나도 지금 적는 중이야.","왜? 화장실 가려고?",
                "교탁 쪽 말고 옆 통로로 가 봐.","지금은 판서 중이야. 조금 있다 얘기하자.",
                "네 문제집 책상 위에 두고 갔어.","앞에 그림까지 다 그리면 선생님이 돌아봐."
            };
            label=ClassNames[nearest];
            line=label+"  “"+(scanning ? "쉿, 선생님이 듣겠어." : escaped ? "잠깐 나간 줄 알았어." : whispers[nearest])+"”";
            return true;
        }


        static void CreateAcademy()
        {
            Room("3강의실",100f,8.8f,11.1f,PhotoArt.Surface.Ceramic);
            Room("학원 복도",113.2f,6.5f,10.1f,PhotoArt.Surface.Ceramic,-1.31f,1.62f);
            Room("2강의실",120.55f,8.2f,9.0f,PhotoArt.Surface.Plaster,1.62f);
            Room("자습실",107.30f,5.3f,9.0f,PhotoArt.Surface.Plaster,rightOpening:-1.31f);
            EntranceDetails.Frame("2강의실",Point(116.45f,1.62f),1.18f,false,true);
            EntranceDetails.Frame("자습실",Point(109.95f,-1.31f),1.18f,false,true);
            AcademyFinish.SideDoor("2강의실",1,1.62f);
            AcademyFinish.SideDoor("자습실",-1,-1.31f);
            AcademyExtraRooms();
            var board = Box("칠판",Point(100.05f,5.43f,1.69f),Point(5.75f,.16f,1.65f),
                new Color(.10f,.205f,.165f));
            if (PhotoArt.Academy[4] != null)
                board.GetComponent<MeshRenderer>().sharedMaterial = TexturedMaterial(PhotoArt.Academy[4],Color.white);
            Box("분필 받침",Point(100.05f,5.30f,.893f),Point(5.82f,.28f,.075f),steel);
            Box("분필",Point(100.81f,5.21f,.948f),Point(.10f,.025f,.025f),Color.white);
            Box("칠판 지우개",Point(98.29f,5.225f,.963f),Point(.26f,.10f,.064f),dark);
            SignOnBoard("이차함수와 그래프",Point(99.98f,5.331f,2.03f),.30f);
            work = SignOnBoard(Calculation,Point(99.40f,5.331f,1.51f),.25f);
            SignOnBoard("꼭짓점 (2, −1)",Point(101.84f,5.329f,1.47f),.20f);

            Box("교탁 상판",Point(97.42f,4.1f,1.01f),Point(1.05f,.53f,.11f),timber,ObstacleLayer);
            Box("교탁",Point(97.42f,4.1f,.50f),Point(.88f,.48f,1f),dark,ObstacleLayer);
            SceneProps.Put("open-laptop-computer",new Vector3(97.309f,1.069f,4.1f),.309f,-7);
            SceneProps.Put("stack-of-books",new Vector3(97.734f,1.069f,4.15f),.167f,-5);
            SceneProps.Put("wall-air-conditioner",new Vector3(103.346f,2.277f,5.223f),.388f,180);
            BorderDoor("강의실 뒷문",Point(103.10f,-5.45f,1.02f),true);
            Sign("강의실 뒷문",Point(103.10f,-5.38f,2.28f),.18f,Color.white,dark,1.56f,true);
            BorderDoor("3강의실",Point(112,4.99f,1.02f),false);
            BorderDoor("학원 출입구",Point(114.20f,-4.94f,1.02f),true);
            Sign("중3 수학 · 3강의실",Point(112,4.813f,2.373f),.19f,Color.white,dark,2.43f);
            Sign("학원 출입구",Point(114.20f,-4.759f,2.533f),.21f,Color.white,dark,1.57f,true);

            studentsInSeats.Clear();
            classContactPositions.Clear();
            for (int row=0; row<3; row++)
            for (int col=0; col<3; col++)
            {
                float x = 98.32f + col*1.93f;
                float z = -1.4f + row*1.90f;
                bool playerSeat = col == 0 && row == 0;
                DeskSet(x,z,playerSeat);
                if (playerSeat) continue;
                classContactPositions.Add(Point(x,z-.64f,.02f));
                studentsInSeats.Add(SeatedStudent(Point(x,z-.64f,0f),ClassLooks[studentsInSeats.Count]));
            }
            teacher = AcademyTeacher(Point(100.6f,4.88f));
            TutorFinish.Classroom();
            AcademyFinish.Lobby();
            if (PhotoArt.Academy[3] != null) PhotoPlane("학원 수업 시간표",Point(111.1f,4.943f,1.66f),PhotoArt.Academy[3],.74f,false,.84f);
        }

        static void DeskSet(float x,float z,bool playerSeat)
        {
            var deskTop=Box("학생 책상 상판",Point(x,z,.741f),Point(1.14f,.59f,.038f),timber,ObstacleLayer);InteriorFinish.Round(deskTop,.018f);StreetFinish.Veneer(deskTop,"white_maple_veneer",1.672f);
            var book=Box("문제집",Point(x+.21f,z+.07f,.781f),Point(.29f,.25f,.024f),plaster);
            book.rotation=Quaternion.Euler(0,177f+7f*Mathf.Sin(9*x+z),0);
            DetailModels.FinishDetail(book,1,Color.white);
            var note=Box("노트",Point(x-.23f,z-.05f,.779f),Point(.28f,.23f,.022f),plaster);
            note.rotation=Quaternion.Euler(0,182f+6f*Mathf.Cos(x+z*5),0);
            DetailModels.FinishDetail(note,0,Color.white);
            Box("샤프",Point(x+.05f,z-.13f,.787f),Point(.14f,.015f,.015f),dark).rotation =
                Quaternion.Euler(0,22,0);
            foreach (int side in new[]{ -1, 1 })
            foreach (int end in new[]{ -1, 1 })
                DetailModels.Tube("책상 다리",Point(x+side*.48f,z+end*.23f,.015f),
                    Point(x+side*.48f,z+end*.23f,.72f),.039f,steel);
            ClassFurniture.Academy(x,z,playerSeat);
        }

        static void AcademyFront()
        {
            EntranceDetails.Sliding("학원 주출입구",Point(-9,-5.025f),1.57f);
            Box("학원 차양",Point(-10.75f,-4.91f,2.75f),Point(5.56f,.83f,.16f),steel);
            var upper=Box("수학 학원 위층 외벽",Point(-10.72f,-3.0f,4.48f),Point(6f,3.5f,2.56f),
                plaster,ObstacleLayer);
            Finish(upper,PhotoArt.Surface.Brick,2f,1.35f,new Color(.86f,.80f,.72f));
            for(int i=0;i<2;i++)
            {
                float wx=-12.13f+i*2.75f;
                float y=4.46f;
                Box("창호 안쪽 음영판",Point(wx,-4.775f,y),Point(2.33f,.075f,1.84f),dark);
                EntranceDetails.GlassPanel("위층 유리창",Point(wx,-4.831f,y),Point(2.28f,.018f,1.79f));
                foreach(int side in new[]{-1,0,1})
                    Box("위층 알루미늄 창호 세로살",Point(wx+side*1.156f,-4.853f,y),
                        Point(.051f,.052f,1.865f),steel);
                foreach(int side in new[]{-1,1})
                    Box("위층 알루미늄 창호 가로살",Point(wx,-4.855f,y+side*.91f),
                        Point(2.38f,.091f,.064f),steel);
            }
            foreach(float x in new[]{-12.64f,-10.89f})
            {
                WindowLight.Fit(Box("학원 1층 창 안쪽 판",Point(x,-4.923f,1.235f),Point(1.55f,.072f,2.03f),dark),true);
                EntranceDetails.GlassPanel("학원 1층 진입 홀 유리",Point(x,-4.975f,1.235f),Point(1.50f,.017f,1.99f));
                foreach(int side in new[]{-1,1})
                    Box("학원 1층 창호",Point(x+side*.76f,-4.99f,1.235f),Point(.060f,.060f,2.08f),steel);
            }
            Box("학원 위층 지붕",Point(-10.72f,-3.0f,5.77f),Point(6.26f,3.74f,.14f),steel);
        }


        static void CreateSnackShop()
        {
            Building("분식집",7.2f,-5.75f,5.15f,3.38f,3f,0f,plaster);
            Box("은하분식 돌출 간판 본체",Point(7.2f,-7.51f,2.53f),
                Point(4.62f,.27f,.56f),new Color(.48f,.17f,.125f));
            Sign("은하 분식  ·  떡볶이  김밥  어묵",Point(7.2f,-7.658f,2.53f),
                .20f,Color.white,new Color(.48f,.17f,.125f),4.59f);
            if(PhotoArt.Venue[0]!=null)
            {
                Box("은하분식 양면 돌출 간판",Point(4.81f,-7.91f,2.27f),
                    Point(.13f,.81f,.82f),steel);
                PhotoPlane("은하분식 돌출 간판 인쇄면",Point(4.738f,-7.91f,2.27f),
                    PhotoArt.Venue[0],.80f,false,.80f,90);
                PhotoPlane("은하분식 돌출 간판 인쇄면",Point(4.888f,-7.91f,2.27f),
                    PhotoArt.Venue[0],.80f,false,.80f,-90);
            }            DetailModels.Tube("돌출 간판 고정대",Point(5.13f,-7.44f,2.47f),Point(5.13f,-7.72f,2.47f),.041f,steel);
            DetailModels.Tube("돌출 간판 고정대",Point(9.26f,-7.44f,2.47f),Point(9.26f,-7.72f,2.47f),.041f,steel);
            Sign("영업 중",Point(6.21f,-7.591f,1.514f),.115f,Color.white,new Color(.42f,.16f,.14f),.44f);
            Box("분식집 적갈색 차양",Point(7.2f,-7.77f,2.18f),Point(5.03f,.776f,.109f),
                new Color(.49f,.18f,.14f));
            BorderDoor("분식집 출입문",Point(7.18f,-7.47f,1.02f),false);
            var front = PhotoArt.Snack[3];
            if(front != null) PhotoPlane("분식집 창",Point(8.87f,-7.473f,1.37f),front,1.18f,false,1.39f);

            Room("은하 분식 홀",144.05f,7.7f,8.3f,PhotoArt.Surface.Ceramic);
            FinishSnack(Box("분식집 바닥",Point(144.05f,0,.003f),Point(7.58f,8.17f,.018f),plaster),
                2,4,5,Color.white);
            BorderDoor("분식집 출입문",Point(143.40f,-4.1f,1.02f),true);
            DepthWindow(147.77f,-1.32f,2.5f,PhotoArt.Snack[3]);
            Color orange = new Color(.72f,.32f,.19f);
            for (int i=0; i<3; i++)
            {
                float x = i%2 == 0 ? 142.35f : 145.25f;
                float z = -1.65f+i*1.54f;
                FinishSnack(Box("분식집 탁자",Point(x,z,.768f),Point(1.13f,.70f,.068f),timber,ObstacleLayer),
                    1,1,1,Color.white);
                DetailModels.Tube("테이블 기둥",Point(x,z,.02f),Point(x,z,.748f),.081f,steel);
                Box("테이블 바닥 받침",Point(x,z,.039f),Point(.62f,.46f,.066f),steel);
                Box("수저통",Point(x-.35f,z+.16f,.88f),Point(.13f,.13f,.18f),steel);
                Shape("물컵",PrimitiveType.Cylinder,Point(x+.29f,z+.08f,.839f),new Vector3(.073f,.041f,.073f),steel);
                Shape("물컵 윗면",PrimitiveType.Cylinder,Point(x+.29f,z+.08f,.881f),new Vector3(.064f,.005f,.064f),dark);
                foreach (int side in new[]{ -1, 1 })
                {
                    Box("분식집 의자",Point(x+side*.88f,z,.43f),Point(.42f,.42f,.07f),orange,ObstacleLayer);
                    Box("분식집 의자 등받이",Point(x+side*1.05f,z,.63f),Point(.07f,.42f,.33f),orange);
                    DetailModels.ChairLegs(x+side*.88f,z,0,.41f,.162f,.16f);
                }
            }
            Box("분식집 카운터",Point(145.43f,3.13f,.49f),Point(3.28f,.67f,.98f),steel,ObstacleLayer);
            snackOwner = SnackOwner(Point(146.24f,3.62f,.015f));
            snackOwner.Pose(snackOwner.Root.position,Vector3.back,0f);
            KitchenDetails();
            Sign("떡볶이   어묵   김밥",Point(144.58f,4.075f,2.13f),.26f,plaster,new Color(.43f,.18f,.13f),4.2f);
            if(PhotoArt.Snack[5]!=null) PhotoPlane("분식 가격표",Point(145.82f,4.02f,1.48f),PhotoArt.Snack[5],
                .66f,false,1.2f);
        }

        internal static void AnimateSnackOwner(Vector3 viewer,bool speaking)
        {
            if(snackOwner == null) return;
            Vector3 toward = viewer-snackOwner.Root.position;
            toward.y = 0f;
            bool cooking = !speaking && Mathf.Sin(Time.time*.79f)>.20f;
            snackOwner.Pose(snackOwner.Root.position,cooking ? new Vector3(-.29f,0,-1f) : toward,
                cooking ? 1.03f : .18f);
            snackOwner.Animate();
        }

        static void KitchenDetails()
        {
            var hood=Box("스테인리스 환기 후드",Point(145.56f,3.51f,2.46f),
                Point(3.15f,.79f,.29f),steel);
            FinishVenue(hood,4,1.2f,1f);
            Box("후드 필터",Point(145.61f,3.47f,2.296f),Point(2.54f,.62f,.051f),dark);
            for(int i=0;i<10;i++)
                Box("환기 그릴",Point(144.52f+i*.236f,3.48f,2.267f),Point(.066f,.55f,.015f),steel);

            var backsplash=Box("조리대 뒤 물받이 철판",Point(145.49f,4.04f,1.20f),
                Point(3.36f,.066f,.76f),steel);
            FinishVenue(backsplash,4,1.5f,1f);
            DishShelf();
            var counter=Box("조리대 스테인리스 상판",Point(145.36f,3.06f,1.006f),
                Point(3.3f,.76f,.059f),steel);
            FinishVenue(counter,4,1.5f,1f);
            Tray(144.45f,2.94f,new Color(.54f,.19f,.09f));
            Tray(145.18f,2.95f,new Color(.44f,.31f,.13f));
            for(int i=0;i<20;i++)
            {
                float x=144.25f+(i%5)*.094f;
                float z=2.79f+(i/5)*.078f;
                var riceCake=Shape("떡볶이 떡",PrimitiveType.Capsule,Point(x,z,1.08f),Point(.046f,.051f,.042f),
                    Color.Lerp(new Color(.57f,.16f,.067f),new Color(.82f,.32f,.124f),(i%4)/3f));
                riceCake.rotation=Quaternion.Euler(89f,17f*i,0);
            }
            for(int i=0; i<7; i++)
            {
                float x=145.02f+i*.042f;
                DetailModels.Tube("어묵 꼬치",Point(x,2.99f,1.063f),Point(x-.037f,3.15f,1.29f),
                    .013f,timber,false);
                for(int fold=0;fold<3;fold++)
                {
                    var eomuk=Shape("접힌 꼬치 어묵",PrimitiveType.Sphere,
                        Point(x+(fold%2==0 ? -.013f : .010f),3.025f+fold*.028f,1.10f+fold*.034f),
                        Point(.062f,.049f,.026f),new Color(.71f,.49f,.235f));
                    eomuk.rotation=Quaternion.Euler(-21f,0,(fold%2==0 ? -25f : 25f));
                }
            }
            TubeFaucet(146.82f,3.40f);
        }

        static void DishShelf()
        {
            Color porcelain=new Color(.83f,.81f,.73f);
            float x=143.17f,z=3.916f;
            Box("그릇 선반 벽판",Point(x,4.074f,1.64f),Point(1.57f,.045f,.72f),timber);
            foreach(int side in new[]{-1,1})
                Box("그릇 선반 옆판",Point(x+side*.774f,z,1.64f),Point(.045f,.34f,.72f),steel);
            for(int row=0;row<3;row++)
                Box("그릇 선반 칸",Point(x,z,1.29f+row*.347f),Point(1.57f,.34f,.045f),steel);
            for(int group=0;group<3;group++)
            for(int plate=0;plate<5;plate++)
                Shape("포개어 놓은 접시",PrimitiveType.Cylinder,
                    Point(x-.56f+group*.336f,z-.017f,1.324f+plate*.020f),
                    new Vector3(.205f,.010f,.205f),porcelain);
            for(int cup=0;cup<5;cup++)
            {
                float cx=x-.58f+cup*.125f;
                Shape("스테인리스 물컵",PrimitiveType.Cylinder,Point(cx,z-.026f,1.729f),
                    new Vector3(.086f,.066f,.086f),steel);
                Shape("물컵 안쪽",PrimitiveType.Cylinder,Point(cx,z-.026f,1.796f),
                    new Vector3(.070f,.002f,.070f),dark);
            }
            for(int bottle=0;bottle<3;bottle++)
            {
                float bx=x+.20f+bottle*.152f;
                Shape("양념통 몸통",PrimitiveType.Cylinder,Point(bx,z-.035f,1.754f),
                    new Vector3(.092f,.089f,.092f),new Color(.58f,.19f,.13f));
                Shape("양념통 뚜껑",PrimitiveType.Cylinder,Point(bx,z-.035f,1.854f),
                    new Vector3(.054f,.025f,.054f),porcelain);
            }
        }

        static void Tray(float x,float z,Color sauce)
        {
            Box("분식 트레이 바닥",Point(x,z,1.039f),Point(.60f,.44f,.045f),steel);
            Box("트레이 속 음식",Point(x,z,1.068f),Point(.548f,.392f,.026f),sauce);
            foreach (int side in new[]{-1,1})
            {
                Box("트레이 테두리",Point(x+side*.286f,z,1.088f),Point(.026f,.442f,.058f),steel);
                Box("트레이 테두리",Point(x,z+side*.205f,1.089f),Point(.58f,.026f,.059f),steel);
            }
        }

        static void TubeFaucet(float x,float z)
        {
            DetailModels.Tube("수전 기둥",Point(x,z,1.035f),Point(x,z,1.34f),.05f,steel);
            DetailModels.Tube("수전 목",Point(x,z,1.34f),Point(x,z-.19f,1.34f),.044f,steel);
            DetailModels.Tube("수전 물 나오는 끝",Point(x,z-.19f,1.34f),Point(x,z-.19f,1.27f),.045f,steel);
        }

        static void FinishVenue(Transform item,int tile,float x,float y)
        {
            var texture=PhotoArt.Venue[tile];
            if(texture==null) return;
            var material=TexturedMaterial(texture,Color.white);
            material.mainTextureScale=new Vector2(x,y);
            item.GetComponent<MeshRenderer>().sharedMaterial=material;
        }


        static void DepthWindow(float x,float z,float width,Texture2D photo)
        {
            float frameHeight=1.25f;
            float frameCenter=1.87f;
            var aluminum = new Color(.47f,.50f,.49f);
            Box("창틀 깊이",Point(x,z,frameCenter),Point(.22f,width+.17f,frameHeight+.16f),aluminum);
            if(photo!=null)
            {
                var panel=GameObject.CreatePrimitive(PrimitiveType.Quad);
                panel.name="교실 유리와 블라인드";
                panel.GetComponent<Collider>().enabled=false;
                panel.transform.SetPositionAndRotation(Point(x-.114f,z,frameCenter),Quaternion.Euler(0,90,0));
                panel.transform.localScale=new Vector3(width,frameHeight,1);
                var glass=TexturedMaterial(photo,Color.white);
                glass.SetFloat("_Glossiness",.48f);
                panel.GetComponent<MeshRenderer>().sharedMaterial=glass;
            }
            Box("두꺼운 창턱",Point(x-.11f,z,frameCenter-frameHeight*.5f-.055f),
                Point(.29f,width+.18f,.09f),timber);
            foreach(int side in new[]{-1,1})
                Box("창틀 측면",Point(x-.139f,z+side*width*.48f,frameCenter),
                    Point(.094f,.055f,frameHeight),aluminum);
            Box("창틀 중간 살",Point(x-.145f,z,frameCenter),
                Point(.087f,.042f,frameHeight),aluminum);
        }


        static void Lobby()
        {
            Room("101동 공동현관",169.55f,6.3f,7.4f,PhotoArt.Surface.Ceramic);
            BorderDoor("101동 공동출입문",Point(168.40f,-3.655f,1.03f),true);
            BorderDoor("엘리베이터",Point(170.70f,3.65f,1.03f),false);
            Box("층 표시기",Point(170.68f,3.55f,2.23f),Point(.35f,.04f,.13f),dark);
            Box("공동현관 발매트",Point(168.40f,-2.98f,.02f),Point(1.55f,1.09f,.023f),dark);
            for(int col=0; col<4;col++)
            for(int row=0; row<4;row++)
            {
                float x=168.09f+col*.48f;
                float y=.76f+row*.27f;
                Box("아파트 우편함",Point(x,3.53f,y),Point(.44f,.19f,.234f),steel);
                Box("우편함 손잡이",Point(x,3.41f,y+.013f),Point(.17f,.035f,.027f),dark);
            }
            Sign("은하아파트 101동",Point(168.89f,3.54f,2.28f),.22f,Color.white,dark,2.64f);
            Box("공동현관 게시판",Point(172.59f,.74f,1.53f),Point(.08f,1.47f,.82f),timber);
            SignOnBoard("분리수거\n화 · 목 · 토",Point(172.51f,.74f,1.55f),.17f,90);
        }


        static void AcademyExtraRooms()
        {
            var board=Box("2강의실 화이트보드",Point(120.57f,4.381f,1.73f),Point(4.86f,.10f,1.20f),Color.white);
            Box("화이트보드 아래 펜 선반",Point(120.57f,4.31f,1.13f),Point(4.96f,.17f,.043f),steel);
            Box("2강의실 교탁",Point(118.66f,3.44f,.48f),Point(1.12f,.56f,.96f),timber,ObstacleLayer);
            for(int row=0;row<3;row++)
            for(int col=0;col<3;col++)
                DeskSet(118.26f+col*2.26f,-2.67f+row*1.89f,false);
            for(int row=0;row<3;row++)
            for(int col=0;col<2;col++)
            {
                float x=106.21f+col*1.81f,z=-2.7f+row*2.35f;
                DeskSet(x,z,false);
                Box("자습 칸막이",Point(x-.55f,z,.955f),Point(.043f,.55f,.40f),timber);
                Box("자습 칸막이 뒤판",Point(x,z+.27f,.96f),Point(1.12f,.042f,.40f),timber);
            }
            Box("교실 시간표 게시판",Point(114.184f,4.90f,1.55f),Point(1.145f,.055f,.607f),dark);
            SignOnBoard("2강의실  수학\n자습실  조용히",Point(114.184f,4.862f,1.55f),.116f);
        }

        static void Room(string name,float x,float width,float depth,PhotoArt.Surface surface,
            float leftOpening=float.NaN,float rightOpening=float.NaN)
        {
            float wall = .15f;
            var roomFloor=Box(name+" 바닥",Point(x,0,-.14f),Point(width,depth,.28f),plaster,9);InteriorFinish.Apply(roomFloor,name.Contains("분식")?1:0);
            InteriorFinish.Lighting(x,0,0,width,depth,false);
            bool academyRoom = name == "3강의실" || name == "학원 복도" || name == "2강의실" || name == "자습실";
            if (academyRoom) surface = PhotoArt.Surface.Plaster;
            bool snackRoom = name == "은하 분식 홀";
            float Portal(int side)=>side<0?name switch{
                "3강의실"=>103.1f,"학원 복도"=>114.2f,"은하 분식 홀"=>143.4f,"101동 공동현관"=>168.4f,_=>float.NaN
            }:name=="학원 복도"?112:float.NaN;
            foreach (int side in new[]{ -1, 1 })
            {
                void WallFinish(Transform piece,float length)
                {
                    if(academyRoom) InteriorFinish.Apply(piece,3);
                    else if(snackRoom) FinishVenue(piece,1,length/2f,1.34f);
                    else Finish(piece,surface,length/2f,1.34f,new Color(.92f,.95f,.91f));
                }
                float opening=side<0?leftOpening:rightOpening;
                float wx=x+side*width*.5f;
                if(float.IsNaN(opening))
                    WallFinish(Box(name+" 벽",Point(wx,0,1.48f),Point(wall,depth,2.96f),plaster,ObstacleLayer),depth);
                else
                {
                    const float half=.62f;
                    float a=-depth*.5f,b=opening-half,c=opening+half,d=depth*.5f;
                    WallFinish(Box(name+" 출입구 옆 벽",Point(wx,(a+b)*.5f,1.48f),
                        Point(wall,b-a,2.96f),plaster,ObstacleLayer),b-a);
                    WallFinish(Box(name+" 출입구 옆 벽",Point(wx,(c+d)*.5f,1.48f),
                        Point(wall,d-c,2.96f),plaster,ObstacleLayer),d-c);
                    WallFinish(Box(name+" 출입구 상인방",Point(wx,opening,2.52f),
                        Point(wall,half*2,.88f),plaster,ObstacleLayer),half*2);
                }
                float entry=Portal(side);
                if(!float.IsNaN(entry)){
                    bool wooden=entry==103.1f||entry==112f;
                    float w=wooden?1.19f:1.36f,top=wooden?2.065f:2.224f;
                    float line=side*depth*.5f;
                    foreach(int dir in new[]{-1,1}){
                        float edge=x+dir*width*.5f, jamb=entry+dir*w*.5f;
                        float span=Mathf.Abs(edge-jamb);
                        WallFinish(Box(name+" 출입구 벽",Point((edge+jamb)*.5f,line,1.48f),Point(span,wall,2.96f),plaster,ObstacleLayer),span);
                        Box("걸레받이",Point((edge+jamb)*.5f,line-side*.1f,.063f),Point(span,.052f,.111f),dark);
                    }
                    WallFinish(Box(name+" 인방",Point(entry,line,(top+2.96f)*.5f),Point(w,wall,2.96f-top),plaster,ObstacleLayer),w);
                    EntranceDetails.ReturnHall(Point(entry,line),side,w,wooden);
                    continue;
                }
                WallFinish(Box(name+" 벽",Point(x,side*depth*.5f,1.48f),
                    Point(width,wall,2.96f),plaster,ObstacleLayer),width);
            }
            if (academyRoom)
            {
                foreach (int side in new[]{ -1,1 })
                {
                    if(!float.IsNaN(side<0?leftOpening:rightOpening)) continue;
                    Box("강의실 벽 허리판",Point(x+side*(width*.5f-.088f),0,.39f),
                        Point(.027f,depth,.76f),new Color(.59f,.66f,.62f));
                    Box("바닥 걸레받이",Point(x+side*(width*.5f-.105f),0,.055f),
                        Point(.045f,depth,.105f),dark);
                    Box("강의실 벽 몰딩",Point(x+side*(width*.5f-.10f),0,.79f),
                        Point(.046f,depth,.061f),steel);
                }
            }
            foreach (int edge in new[]{ -1,1 })
            {
                Box("천장 모서리 몰딩",Point(x+edge*(width*.5f-.14f),0,2.856f),
                    Point(.18f,depth,.097f),plaster);
                if(float.IsNaN(Portal(edge)))Box("바닥 모서리 몰딩",Point(x,edge*(depth*.5f-.1f),.063f),
                    Point(width,.052f,.111f),dark);
            }
            Box(name+" 천장",Point(x,0,2.98f),Point(width,depth,.14f),plaster,ObstacleLayer);
            for (int i=0; i<3; i++)
            {
                float z = -depth*.32f+i*depth*.32f;
                var fixture=Box("형광등 하우징",Point(x,z,2.871f),Point(2.24f,.277f,.073f),steel);
                InteriorFinish.Round(fixture,.012f);
                var led=Box("확산 커버",Point(x,z,2.828f),Point(2.193f,.238f,.034f),Color.white);
                var mat=TexturedMaterial(null,Color.white);
                mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.901f,.907f,.858f));
                led.GetComponent<Renderer>().sharedMaterial=mat;
                var light = new GameObject("실내 조명").AddComponent<Light>();
                light.transform.SetParent(BuildParent,true);
                light.type = LightType.Point;
                if(name=="3강의실"&&i==1){
                    light.shadows=LightShadows.Soft;light.shadowBias=.017f;light.shadowNormalBias=.05f;
                    light.shadowStrength=.63f;light.renderMode=LightRenderMode.ForcePixel;
                }
                light.transform.position = Point(x,z,2.67f);
                light.color = new Color(1f,.97f,.88f);
                light.intensity = 1.1f;
                light.range = 7f;
            }
        }

        static void BorderDoor(string name,Vector3 center,bool faceNorth)
        {
            Vector3 floor=center-Vector3.up*1.02f+Vector3.forward*(faceNorth?.09f:-.09f);
            if(name.Contains("출입")||name.Contains("현관")) EntranceDetails.Sliding(name,floor,1.36f);
            else EntranceDetails.Wooden(name,floor);
        }

        static void Poster(float x,float z,float y,string text,float rotation)
        {
            var paper = Box("안내 게시판",Point(x,z,y),Point(.82f,.08f,.66f),dark);
            paper.rotation = Quaternion.Euler(0,rotation,0);
            SignOnBoard(text,Point(x+(-.055f*Mathf.Sign(rotation)),z,y),.14f,rotation);
        }

        static TextMesh SignOnBoard(string words,Vector3 point,float size,float rotation=0f)
        {
            var label = new GameObject(words).AddComponent<TextMesh>();
            label.transform.SetPositionAndRotation(point,Quaternion.Euler(0,rotation,0));
            label.font = KoreanFont;
            label.GetComponent<MeshRenderer>().sharedMaterial = WorldText;
            label.text = words;
            label.fontSize = 64;
            label.characterSize = size/6.4f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = new Color(.93f,.94f,.85f);
            return label;
        }

        static void FinishSnack(Transform item,int tile,float scaleX,float scaleY,Color tint)
        {
            var texture = PhotoArt.Snack[tile];
            if(texture == null) return;
            var material = TexturedMaterial(texture,tint);
            material.mainTextureScale = new Vector2(scaleX,scaleY);
            item.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        static void PhotoPlane(string label,Vector3 position,Texture2D texture,float height,bool cutout,float width=0,float rotation=0)
        {
            var plane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plane.name = label;
            plane.GetComponent<Collider>().enabled = false;
            plane.transform.SetPositionAndRotation(position,Quaternion.Euler(0,rotation,0));
            plane.transform.localScale = new Vector3(width > 0 ? width : height * texture.width/texture.height,height,1);
            var shader = cutout ? Resources.Load<Shader>("CharacterCutout") : null;
            plane.GetComponent<MeshRenderer>().sharedMaterial = shader != null
                ? new Material(shader) { mainTexture = texture } : TexturedMaterial(texture,Color.white);
        }
    }
}
