using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sightline
{
    public sealed partial class Chapter2 : MonoBehaviour
    {
        enum Mode { Watching, Chase, Search, Ending }
        const float CaptureDuration=1.78f,CaptureSilence=.45f;
        float captureReveal;
        bool captureVoiceStarted;
        AudioClip captureImpact;
        Quaternion captureView;
        enum Result { Talked, Caught, Escaped }

        internal static readonly Vector3 AcademyDoor = Point(-9,-5);
        internal static readonly Vector3 Car = Point(-7.48f,-8.8f);
        internal static readonly Vector3 Shop = Point(0,3);
        internal static readonly Vector3 Gate = Point(.05f,119.05f,-1.4f);
        static readonly Vector3 WatchPost = Point(-3.77f,2.7f);

        static readonly string[] Talk = {
            "민재  그 문자, 진짜 네가 보낸 거야?",
            "도윤  아니. 열한 시 사십칠 분이면 내 폰은 엄마 방에 있었어.",
            "민재  그럼 토요일에 직접 와서 얘기할 수 있어?",
            "도윤  응. 그때는 내가 직접 말할게."
        };

        float currentLineDuration;

        Mode mode;
        DemoHud hud;
        DialogueVoice voice;
        Camera eyes;
        CharacterController player;
        PlayerBody playerBody;
        Vector3 measuredVelocity;
        District.Actor mother;
        District.Actor minjae;
        PursuitRoutes routes;
        District.Cover cover;
        AudioSource playerSteps;
        AudioSource motherSteps;
        AudioLowPassFilter distantSteps;
        AudioClip step;
        AudioClip buzz;
        Vector3 lastSeen;
        Vector3 motherStep;
        Vector3 walkingVelocity;
        float pathTime;
        float currentTime;
        float searchTime;
        float unseenTime;
        float chaseTime;
        float graceTime;
        float exposure;
        float motherStepTime;
        float noticeTime;
        float stride;
        float gaitSpeed;
        float eyeY;
        float eyeYVelocity;
        float yaw = 72f;
        float pitch;
        float aimYaw = 72f;
        float aimPitch;
        float dialogueTime;
        int line = -1;
        bool talked;
        bool pursued;
        bool motherLeftCar;
        string notice;

        enum Zone { Classroom, AcademyHall, Street, SnackShop, EstateLobby, CityInterior }
        Zone zone;
        ChalkLesson lesson;
        AudioClip chalk;
        AudioClip carDoor;
        float exitCutscene;
        bool rearEscaped;
        bool firstExit;
        bool lessonSeated = true;
        Vector3 outsideLast;

        [System.Serializable]
        sealed class SavePoint
        {
            public bool HasWind,Winded;
            public int SmokePlusOne,SmokeKeys;
            public float Wind,Rest;
            public Zone Zone;
            public int Building=-1;
            public Vector3 Location, Mother, LastSeen;
            public float Yaw, Pitch;
            public bool Seated, Rear, First, Pursued, LeftCar, Talked;
            public int StoryVersion, StoryStage, StoryBeat;
            public bool Injured, Escorted, Gift, Phone;
            public int[] KeySpawns;
            public int KeyMask,AmbushStage,KeyLayout;
            public string[] MemoryCovers;
            public int[] MemoryUses,RouteUses;
            public bool LureState,FinalReturn;
            public bool QuickRetry;
            public int Cans,GuardRoute,ChosenRoute;
            public int[] LureUses;
            public int[] Supplies;
            public int SupplyPicked;
            public float[] Buffs;
            public float TrackingClock;
            public int[] CampusLoot;public int CampusTaken;
            public int SchoolLayout,SchoolHideFixture=-1;public int[] SchoolFixtures;public bool SchoolHidden;
            public int Followup,FollowBeat,SchoolMask;public bool NewPhone;public int[] SchoolSites;public float QuietBuff,RevealBuff;
        }

        const string StorySlot="Sightline.Checkpoint.2";
        static readonly bool schoolLaunch=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-resume-school")>=0;
        static readonly string SaveKey=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-school-chase-start")>=0?StorySlot+".FreshChase":System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gallery-preview")>=0?StorySlot+".TryGallery":System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-snack-preview")>=0?StorySlot+".TryChoice":System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-locker-preview")>=0?StorySlot+".TryLocker":System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-cleaner-preview")>=0?StorySlot+".Closet":schoolLaunch?StorySlot+".School":StorySlot;
        PauseMenu pause;
        int currentBuilding=-1;
        float fallSpeed;
        Vector3 hiddenExit;

        void SetPause(bool active)
        {
            pause.SetOpen(active);
            if(titleOpen&&!active){mainMenu.Interactable(true);mainMenu.Visible(true);TitleState(true);return;}
            SyncPointer();
        }

        bool SaveGame()
        {
            if(rehearsal||mode==Mode.Ending||runAudit) return false;
            var snapshot=new SavePoint {
                Zone=zone,Building=currentBuilding,Location=cover==null?player.transform.position:hiddenExit,
                Mother=followingExit?emerge:motherInside?FrontAt(PursuitSite):mother.Root.position,LastSeen=lastSeen,Yaw=yaw,Pitch=pitch,
                Seated=lessonSeated,Rear=rearEscaped,First=firstExit,
                Pursued=pursued,LeftCar=motherLeftCar,Talked=talked,
                StoryVersion=1,StoryStage=(int)storyStage,StoryBeat=storyBeat,
                Injured=storyInjured,Escorted=storyEscorted,Gift=storyGift,Phone=storyPhone,
                KeySpawns=keyRun?.Spawns,KeyMask=keyRun?.Mask??0,AmbushStage=ambushStage,KeyLayout=3
            };
            if(InRun && watchZone==(SchoolRun?2:1) && watchAttempt==(SchoolRun?schoolAttempt:keyAttempt)){
                snapshot.SmokePlusOne=smoke+1;snapshot.SmokeKeys=watchKeys;
            }
            StoreWind(snapshot);
            SaveMotherMemory(snapshot);
            SaveReturnRun(snapshot);
            snapshot.QuickRetry=quickRetry;
            SaveSupplies(snapshot);
            SaveFollowup(snapshot);
            PlayerPrefs.SetString(SaveKey,JsonUtility.ToJson(snapshot));
            PlayerPrefs.Save();
            return true;
        }

        bool LoadGame()
        {
            if(rehearsal||!PlayerPrefs.HasKey(SaveKey)) return false;
            var snapshot=JsonUtility.FromJson<SavePoint>(PlayerPrefs.GetString(SaveKey));
            if(snapshot==null || snapshot.StoryVersion>1 || snapshot.StoryStage<0 || snapshot.StoryStage>(int)StoryStage.Finished || snapshot.Zone==Zone.CityInterior &&
                (snapshot.Building<0 || snapshot.Building>=CityDistrict.Buildings.Length)) return false;
            if(snapshot.Zone==Zone.CityInterior) snapshot.Location.y=.04f;
            if(mode==Mode.Ending) hud.ResetEnding();
            captureReveal=0f;
            if(cover!=null) ExitCover();
            lesson=new ChalkLesson();
            lessonSeated=snapshot.Seated;
            rearEscaped=snapshot.Rear; firstExit=snapshot.First;
            pursued=snapshot.Pursued; motherLeftCar=snapshot.LeftCar; talked=snapshot.Talked;
            currentBuilding=snapshot.Building;
            mode=pursued?Mode.Search:Mode.Watching;
            searchTime=0f;
            pathTime=0f;
            graceTime=1.2f;
            exitCutscene=0f;
            line=-1;
            noticeTime=0f;
            lastSeen=snapshot.LastSeen;
            mother.Pose(snapshot.Mother,Vector3.forward,0f);
            mother.Show(firstExit);
            if(snapshot.Zone==Zone.CityInterior&&CityDistrict.Buildings[currentBuilding].FromHall)
            {
                var room=CityDistrict.Buildings[currentBuilding];
                Go(Zone.AcademyHall,room.Entrance+Vector3.right*(currentBuilding==11?2f:-2f),snapshot.Yaw);
            }
            else Go(snapshot.Zone,snapshot.Location,snapshot.Yaw);
            if(snapshot.StoryVersion==1)
            {
                storyInjured=snapshot.Injured; storyEscorted=snapshot.Escorted;
                storyGift=snapshot.Gift; storyPhone=snapshot.Phone;
                RestoreKeyHunt(snapshot);
                RestoreMotherMemory(snapshot);
                RestoreReturnRun(snapshot);
                RestoreSupplies(snapshot);
                quickRetry=snapshot.QuickRetry;
                ChangeStory((StoryStage)snapshot.StoryStage);
                if(storyStage==StoryStage.EscapeLesson) lessonSeated=snapshot.Seated;
                storyBeat=Mathf.Max(0,snapshot.StoryBeat);
                storySpoken="";storyLineStarted=false;
                player.enabled=false;player.transform.position=snapshot.Location;player.enabled=true;
                yaw=aimYaw=snapshot.Yaw;
                ResumeMeeting();
                // Restore the search state after placing a story scene.
                if(storyStage==StoryStage.Pursuit)
                {
                    storyPhone=true;
                    mode=snapshot.Pursued?Mode.Search:Mode.Watching;
                    pursued=snapshot.Pursued;motherLeftCar=snapshot.LeftCar;
                    mother.Pose(snapshot.Mother,Vector3.forward,0);mother.Show(true);
                    lastSeen=snapshot.LastSeen;searchTime=0;graceTime=1.2f;
                }
                RefreshStoryItems();
            }
            else ChangeStory(StoryStage.School);
            RestoreFollowup(snapshot);
            RestoreWind(snapshot);
            watchZone=0;resumeStock=InRun?snapshot.SmokePlusOne:0;resumeKeys=snapshot.SmokeKeys;
            aimPitch=pitch=snapshot.Pitch;
            return true;
        }

        int NearbyBuilding(Vector3 location)
        {
            for(int i=0;i<CityDistrict.Buildings.Length;i++)
                if(Near(location,CityDistrict.Buildings[i].Entrance,1.35f)) return i;
            return -1;
        }

        void CityFrame(float dt,Vector3 location,bool interact)
        {
            if(interact&&storyStage==StoryStage.Pursuit&&PickupSupply(location))return;
            var entry=CityDistrict.Buildings[currentBuilding];
            bool exit=Near(location,Point(entry.Inside.x,-7.01f,.03f),1.22f);
            bool talk=entry.Staff!=null && Near(location,entry.Staff.Root.position,1.71f);
            if(interact && exit)
            {
                Go(entry.FromHall?Zone.AcademyHall:Zone.Street,entry.Entrance,entry.FromHall?0:180f);
                return;
            }
            if(entry.Staff!=null)
            {
                entry.Staff.Speech(voice.Expression(entry.Staff.Root));
                entry.Staff.Pose(entry.Staff.Root.position, talk?location-entry.Staff.Root.position:Vector3.back,.13f);
                entry.Staff.Animate();
            }
            if(interact && talk)
                TalkBuilding();
            int floor=Mathf.Clamp(1+Mathf.FloorToInt((location.y+.27f)/2.95f),1,3);
            hud.Indoor(entry.Name+" 1층",entry.Market?"식품 진열대 · 계산대":"1층 내부 둘러보기",
                exit?"E  밖으로 나가기":talk?"E  직원에게 말 걸기":"",
                "",noticeTime>0?notice:"",pitch,gaitSpeed,stride,dt);
        }


        void IndoorFrame(float dt,Vector3 location,bool interact)
        {
            Interiors.VoiceFrames(voice,location);
            hud.ClearLandmarks();
            hud.Hiding(null,false,100f,dt);
            switch (zone)
            {
                case Zone.Classroom: ClassroomFrame(dt,location,interact); break;
                case Zone.CityInterior: CityFrame(dt,location,interact); break;
                case Zone.AcademyHall:
                    if (interact && Near(location,Interiors.HallExit,1.10f))
                    {
                        Go(Zone.Street,AcademyDoor + Point(.21f,-.31f,.02f),170f);
                        if(quickRetry){hud.AdvanceTransition(1);graceTime=Mathf.Max(graceTime,3);}
                        if (!firstExit)
                        {
                            firstExit = true;
                            exitCutscene = .82f;
                            District.DriverDoor(0);
                            AudioSource.PlayClipAtPoint(carDoor,Car,.88f*PauseMenu.EffectsVolume);
                            notice = "차 문이 열렸다. 엄마가 내린다.";
                            noticeTime = 2.4f;
                        }
                        return;
                    }
                    if (interact && Near(location,Interiors.HallClassDoor,1.10f))
                    {
                        Go(Zone.Classroom,Interiors.RearDoor,0f);
                        return;
                    }
                    string roomName=location.x>116.45f?"2강의실":location.x<109.95f?"자습실":"학원 복도";
                    hud.Indoor(roomName,"2강의실 · 3강의실 · 자습실",
                        Near(location,Interiors.HallExit,1.1f) ? "E  학원 출입구" :
                        Near(location,Interiors.HallClassDoor,1.1f) ? "E  3강의실 들어가기" : "",
                        "",noticeTime>0 ? notice : "",pitch,gaitSpeed,stride,dt);
                    hud.IndoorHint(eyes,"학원 출입구",Interiors.HallExit+Vector3.up*1.4f);
                    break;
                case Zone.SnackShop:
                    if (interact && Near(location,Interiors.SnackExit,1.15f))
                    {
                        Go(Zone.Street,Interiors.SnackEntrance + Point(0,-.44f,.02f),180f);
                        return;
                    }
                    Interiors.AnimateSnackOwner(location,noticeTime > 0f && notice.StartsWith("사장님"));
                    if (interact && Near(location,Interiors.SnackCounter,1.10f))
                    {
                        Announce(mode == Mode.Chase || mode == Mode.Search
                            ? "사장님  “왜 그렇게 급해? 여기서 잠깐 숨 돌리고 가.”"
                            : talked ? "사장님  “친구 만났니? 떡볶이 조금 더 해 놨어.”"
                            : "사장님  “어서 와. 떡볶이는 3,500원이야. 메뉴판은 선반 위에 있어.”",4.0f);
                    }
                    hud.Indoor("은하 분식","분식집 안에서는 엄마의 시야가 닿지 않는다",
                        Near(location,Interiors.SnackExit,1.15f) ? "E  밖으로 나가기" :
                        Near(location,Interiors.SnackCounter,1.10f) ? "E  사장님에게 말 걸기" : "",
                        "",noticeTime>0 ? notice : "",pitch,gaitSpeed,stride,dt);
                    break;
                case Zone.EstateLobby:
                    if (interact && Near(location,Interiors.LobbyExit,1.14f))
                    {
                        Go(Zone.Street,EstateExterior.LobbyDoor + Point(-.41f,0,.025f),-90f);
                        return;
                    }
                    if (interact && Near(location,Interiors.Mailboxes,1.10f))
                    {
                        notice = "101동 안내  중앙 놀이터는 현관을 나와 왼쪽으로 가세요.";
                        noticeTime = 4f;
                    }
                    hud.Indoor("101동 공동현관","우편함과 단지 안내도를 살펴볼 수 있다",
                        Near(location,Interiors.LobbyExit,1.14f) ? "E  단지로 나가기" :
                        Near(location,Interiors.Mailboxes,1.1f) ? "E  단지 안내 읽기" : "",
                        "",noticeTime>0 ? notice : "",pitch,gaitSpeed,stride,dt);
                    break;
            }
            RenderView(dt);
        }

        void ClassroomFrame(float dt,Vector3 location,bool interact)
        {
            bool standing = !lessonSeated;
            bool cue = false;
            bool caught = !rearEscaped && lesson.Tick(dt,standing,out cue);
            if (!rearEscaped && cue)
                AudioSource.PlayClipAtPoint(chalk,Point(100.65f,5.23f,1.02f),PauseMenu.EffectsVolume);
            if (caught)
            {
                Announce("선생님  “도윤아, 자리로 돌아가.”",3.1f);
                lessonSeated = true;
                Go(Zone.Classroom,Interiors.Desk,0f);
                return;
            }

            bool atExit = Near(location,Interiors.RearDoor,1.06f);
            if (interact && atExit && (rearEscaped || (standing && lesson.Current == ChalkLesson.Stage.Writing)))
            {
                rearEscaped = true;
                Go(Zone.AcademyHall,Interiors.HallClassDoor,170f);
                if(storyReady && storyStage==StoryStage.EscapeLesson)
                    ChangeStory(StoryStage.PhoneLeave);
                return;
            }
            if (interact && atExit && standing && lesson.Current == ChalkLesson.Stage.Looking)
            {
                Announce("선생님  “도윤아, 자리로 돌아가.”",3.1f);
                lessonSeated = true;
                lesson = new ChalkLesson();
                Go(Zone.Classroom,Interiors.Desk,0f);
                return;
            }

            var stage = lesson.Current;
            Interiors.DisplayTeacher(rearEscaped ? ChalkLesson.Stage.Writing : stage,lesson.Written,eyes.transform.position);
            string cueText = rearEscaped ? "" : stage == ChalkLesson.Stage.Writing ? (standing ? "판서 중 · 서서 이동할 수 있음" : "판서 중 · Ctrl  일어서기") :
                stage == ChalkLesson.Stage.ChalkDown ? "딱! 분필을 내려놓았다 · Ctrl  앉기" :
                (standing ? "선생님이 보고 있다" : "선생님이 보고 있다 · 앉은 상태");
            bool contact = Interiors.ClassContact(location,stage == ChalkLesson.Stage.Looking,rearEscaped,
                out string person,out string reply);
            if(interact && !atExit && contact) Announce(reply,3.45f);
            hud.Indoor("3강의실 · 중3 수학",rearEscaped ? "강의실 뒷문으로 복도 나가기" : "선생님이 칠판을 쓸 때 뒷문으로",
                atExit && ((standing && stage == ChalkLesson.Stage.Writing) || rearEscaped) ? "E  강의실 뒷문 열기" :
                contact ? "E  "+person+"에게 말 걸기   ·   Ctrl  앉기 / 일어서기" :
                !rearEscaped ? (standing ? "Ctrl  몸 낮춰 앉기" : "Ctrl  일어서기") : "",
                cueText,noticeTime>0 ? notice : "",pitch,gaitSpeed,stride,dt);
            hud.IndoorHint(eyes,"강의실 뒷문",Interiors.RearDoor + Vector3.up*1.60f);
        }

        static bool Near(Vector3 a,Vector3 b,float distance) =>
            Mathf.Abs(a.y-b.y) < .70f && FlatDistance(a,b) < distance;

        void Go(Zone next,Vector3 position,float heading)
        {
            OnDoorChange(next,position);
            bool leaveBuilding=zone==Zone.CityInterior&&next==Zone.Street;
            if (zone != next && voice != null) voice.Stop();
            CityDistrict.Activate(next==Zone.CityInterior?currentBuilding:-1);
            zone = next;
            player.enabled = false;
            player.transform.position = position;
            player.enabled = true;
            walkingVelocity = Vector3.zero;
            fallSpeed = -1f;
            gaitSpeed = 0f;
            yaw = aimYaw = heading;
            pitch = aimPitch = 0f;
            eyeY = position.y + (zone == Zone.Classroom && lessonSeated ? 1.12f : 1.52f);
            eyeYVelocity = 0f;
            hud.Transition();
            RenderView(0);
            if(leaveBuilding||next==Zone.Street&&firstExit&&storyStage==StoryStage.Pursuit)graceTime=Mathf.Max(graceTime,2.5f);
        }


        void Start()
        {
            WatchPrefs.Load();Application.targetFrameRate = 60;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-helimom")>=0){
                enabled=false;gameObject.AddComponent<FlightStudio>();return;
            }
            District.Build();
            EstateExterior.Build();
            DetailModels.WalkwayDetails();
            Interiors.Build();
            CityDistrict.Build();
            StreetRefinement.Build();
            AcademyStreetscape.Build();
            StreetFinish.Apply();
            BlueHour.Reflect();
            Physics.SyncTransforms();
            PlaceNeighbors();
            Physics.SyncTransforms();
            RearAccess.Build();
            StreetBatch.Bake();
            routes = new PursuitRoutes();
            eyes = new GameObject("도윤의 시야").AddComponent<Camera>();
            eyes.tag="MainCamera";
            eyes.clearFlags = CameraClearFlags.Skybox;
            eyes.backgroundColor = new Color(.62f,.69f,.71f);
            eyes.fieldOfView = 68f;
            eyes.nearClipPlane = .055f;
            // Linear street fog ends by 61 m. Keep the full campus and sky dome in view.
            eyes.farClipPlane = 164f;
            player = new GameObject("이도윤 이동").AddComponent<CharacterController>();
            player.radius = .27f;
            player.height = 1.63f;
            player.center = Vector3.up * .815f;
            player.stepOffset = .34f;
            player.minMoveDistance = 0;
            player.transform.position = Interiors.Desk;
            lesson = new ChalkLesson();
            yaw = aimYaw = 0f;
            playerBody=new PlayerBody(player.transform);
            playerSteps = player.gameObject.AddComponent<AudioSource>();
            player.gameObject.AddComponent<AudioListener>();

            mother = District.Mother(Car);
            mother.Pose(Car,AcademyDoor-Car,0);
            mother.Show(false);
            motherSteps = mother.Root.gameObject.AddComponent<AudioSource>();
            distantSteps = mother.Root.gameObject.AddComponent<AudioLowPassFilter>();
            distantSteps.cutoffFrequency = 22000f;
            motherSteps.spatialBlend = 1f;
            motherSteps.pitch=.86f;
            captureImpact=CaptureImpact();
            motherSteps.rolloffMode = AudioRolloffMode.Linear;
            motherSteps.minDistance = 2.3f;
            motherSteps.maxDistance = 19f;
            minjae = District.Person("윤민재",Shop + Point(1.1f,0),new Color(.35f,.29f,.23f));
            minjae.Pose(minjae.Root.position,Vector3.left,0);
            step = Sound("발소리",.115f,false);
            buzz = Sound("휴대폰 진동",.20f,true);
            chalk = ChalkClick();
            carDoor = Sound("차문",.19f,false);
            hud = new DemoHud();
            voice = new DialogueVoice(player.transform);
            pause=new PauseMenu(()=>SetPause(false),()=>{SetPause(false); beginAfterReload=true; SceneManager.LoadScene("Chapter2");},SaveGame,LoadGame);
            StartStory();
            eyeY = player.transform.position.y + 1.12f;
#if HELMOM_QA
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-district-review")>=0){
                runAudit=true;Application.runInBackground=true;StartCoroutine(DistrictReview());return;
            }
#endif
            if(!Application.isBatchMode)LockMouse(true);
            RenderView(0f);
            if(!viewerConsumed&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-sedan-preview")>=0){
                InitViewer();return;
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-character-preview")>=0)
            {
                BeginCastPreview();
                return;
            }
#if HELMOM_QA
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-city-routes")>=0){
                runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(CityRouteAudit());return;
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-circuit")>=0){runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(CampusEndurance());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-campus-sweep")>=0){runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(CampusSweep());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-door-check")>=0){runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(DoorLab());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-lens-check")>=0){runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(SchoolLensAudit());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-campus-soak")>=0){SoakStart(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-long")>=0?12:2);return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-school-keys")>=0){TrialStart();return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-school-routes")>=0){
                runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(SchoolRouteAudit());return;
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-hunt-audit")>=0){
                runAudit=true;Application.runInBackground=true;LockMouse(false);StartCoroutine(HuntAudit());return;
            }
#endif
#if HELMOM_QA
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-jump-watch")>=0){StartCoroutine(JumpWatch());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-pointer-check")>=0){
                StartCoroutine(CheckPointer());return;
            }
#endif
            InitializeTitle();
        }

        void ToggleJournal(){journalOpen=!journalOpen;journalDismissed=!journalOpen;hud.StoryDocument(null);hud.Sketch(followup==0&&storyStage==StoryStage.Pursuit&&journalOpen,MapPosition(),routeUses);}

        void Update()
        {
#if HELMOM_QA
            if(keyboardTrial){if(soak)SoakFrame();else TrialFrame();return;}
#endif
            SyncPointer();
            if(viewingCar){ViewerFrame();return;}
            if(castPreview){TickCastPreview();return;}
            if(badEnding){
                int answer=hud.EndingAnswer();
                if(answer!=0)AnswerBadEnding(answer==1);
                return;
            }
            if(titleOpen){if(!pause.Open&&mainMenu!=null&&mainMenu.BookFrame())return;if(Input.GetKeyDown(KeyCode.Escape)&&pause.Open)SetPause(false);return;}
            if(Input.GetKeyDown(KeyCode.Escape)) { SetPause(!pause.Open); return; }
            if(pause.Open && rehearsal && Input.GetKeyDown(KeyCode.Home)){
                SetPause(false);beginAfterReload=false;returnToTitle=true;SceneManager.LoadScene("Chapter2");return;
            }
            if(pause.Open) return;
            if(WatchPrefs.Down(3)) ToggleJournal();
            BeamControls();
            if(FollowupFrame(Time.deltaTime))return;
            TickKeyHunt(Time.deltaTime);
            if (Input.GetKeyDown(KeyCode.R))
            {
                returnToTitle=rehearsal;beginAfterReload=!rehearsal; SceneManager.LoadScene("Chapter2");
                return;
            }
            if (mode == Mode.Ending)
            {
                var endingSpeech=voice.Expression(mother.Root);
                if(endingSpeech.Speaking)
                {
                    voice.Tick();
                    mother.Speech(endingSpeech);
                    mother.Animate();
                }
                RevealCapture(Time.deltaTime);
                return;
            }

            float dt = Time.deltaTime;
            if(StoryFrame(dt)) return;
            voice.Tick();
            playerSteps.volume=PauseMenu.EffectsVolume*(quietBuff>0?.12f:1);motherSteps.volume=PauseMenu.EffectsVolume;
            currentTime += dt;
            graceTime -= dt;
            noticeTime -= dt;
            UpdateLook(dt);
            bool run = SprintKey;
            if (zone == Zone.Classroom && !rearEscaped && (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl)))
            {
                lessonSeated = !lessonSeated;
                walkingVelocity = Vector3.zero;
                gaitSpeed = 0;
            }
            if (cover == null && (zone != Zone.Classroom || rearEscaped || !lessonSeated))
                MovePlayer(dt,run);
            else if(InRun)WindStep(dt,false,0);
            Vector3 location = player.transform.position;
            bool interact = WatchPrefs.Down(0);
            if (zone != Zone.Street)
            {
                int priorAttempt=keyAttempt;
                if(firstExit)InsidePursuit(dt,location);
                if(keyAttempt!=priorAttempt||mode==Mode.Ending||captureReveal>0)return;
                if(RearStep(dt,location,interact))return;
                IndoorFrame(dt,location,interact);
                RearGuide(location);
                return;
            }

            outsideLast = location;
            hud.ShowOutdoor();
            if(storyReady) hud.StoryArea("화요일 오후 5:22 · 골목과 놀이터");
            UpdateCarExit(dt,location);
            District.Cover nearby = cover ?? District.NearCover(location);
            bool closeToMinjae = FlatDistance(location,minjae.Root.position) < 2f &&
                CanSee(location,minjae.Root.position,2.2f);

            if(storyReady && storyStage==StoryStage.Pursuit)
            {
                
                hud.StoryDocument(null);

            }
            if (interact)
            {
                if (cover != null) ExitCover();
                else if (nearby != null) Hide(nearby);

                else if (TryEnterBuilding(location)) return;
                else if (!storyReady && closeToMinjae && !talked && line < 0 && mode == Mode.Watching)
                {
                    if (SeesPlayer(location))
                        BeginChase(location,"민재와 만나는 모습을 엄마가 봤다.");
                    else
                        StartConversationLine(0);
                }
                else if (!storyReady && pursued && FlatDistance(location,Gate) < 1.55f && !NearCatch(location))
                {
                    End(Result.Escaped);
                    return;
                }
                else if (!storyReady && talked && mode == Mode.Watching && FlatDistance(location,Car) < 1.85f)
                {
                    End(Result.Talked);
                    return;
                }
                else TalkOutside(location,closeToMinjae);
            }

            location = player.transform.position;
            if (exitCutscene <= 0f&&!WaitAtDoor(dt)) MoveMother(location,dt);
            bool visible = SeesPlayer(location);
            if (exitCutscene <= 0f) CheckSuspicious(location,run && !winded && gaitSpeed > 4.35f,dt);

            if (mode == Mode.Chase && chaseTime > 1.0f && graceTime <= 0f && NearCatch(location))
            {
                End(Result.Caught);
                return;
            }

            if (line >= 0 && mode == Mode.Watching)
            {
                if (!closeToMinjae)
                {
                    line = -1;
                    voice.Stop();
                    dialogueTime = 0;
                }
                else
                {
                    dialogueTime += dt;
                    if (dialogueTime >= currentLineDuration)
                    {
                        dialogueTime = 0;
                        line++;
                        if (line >= Talk.Length)
                        {
                            talked = true;
                            line = -1;
                            Phone("엄마", "차에 있어. 끝나면 이쪽으로 와.");
                        }
                        else StartConversationLine(line);
                    }
                }
            }

            RenderView(dt);
            string prompt = Prompt(location,nearby,closeToMinjae);
            string goal = storyReady ? (keyRun!=null&&!keyRun.Complete?"열쇠 5개 수집 · J 동네 스케치로 우회로 찾기":"은하분식에서 민재에게 직접 설명하기") : mode == Mode.Chase || mode == Mode.Search ? "골목이나 놀이터로 빠져나가기" :
                talked ? "차로 돌아가기" : pursued ? "철문으로 빠져나가거나 민재 만나기" : "문방구에서 민재 만나기";
            var threat = cover != null ? DemoHud.Threat.Hidden :
                mode == Mode.Chase ? DemoHud.Threat.Chased :
                mode == Mode.Search ? DemoHud.Threat.Searching :
                visible ? DemoHud.Threat.Seen : DemoHud.Threat.Quiet;
            hud.UpdateHud(goal,prompt,threat,line >= 0 ? Talk[line] : noticeTime > 0 ? notice : "",
                pitch,gaitSpeed,stride,dt);
            hud.Landmarks(eyes,talked,pursued,nearby);
            if(storyReady) hud.StoryChaseTarget(eyes,keyRun!=null&&keyRun.Complete);
            hud.Hiding(cover?.Name,mode == Mode.Search,
                FlatDistance(mother.Root.position,location),dt);
        }

        bool TryEnterBuilding(Vector3 location)
        {
            if(storyReady && storyStage==StoryStage.Pursuit &&
                Near(location,Interiors.SnackEntrance,1.55f))
            {
                if(keyRun==null||!keyRun.Complete){Announce("통로가 잠겨 있다. 열쇠 5개가 필요하다. 현재 "+(keyRun?.Count??0)+" / 5",3);return true;}
                storyInjured=true;
                ChangeStory(StoryStage.Reunion);
                return true;
            }
            if (Near(location,AcademyDoor,1.06f))
                Go(Zone.AcademyHall,Interiors.HallExit,0f);
            else if (Near(location,Interiors.SnackEntrance,1.18f))
                Go(Zone.SnackShop,Interiors.SnackExit,0f);
            else
            {
                int building=NearbyBuilding(location);
                if(building<0 || CityDistrict.Buildings[building].FromHall) return false;
                currentBuilding=building;
                Go(Zone.CityInterior,CityDistrict.Buildings[building].Inside,0f);
            }
            return true;
        }

        void UpdateCarExit(float dt,Vector3 location)
        {
            if (exitCutscene <= 0f) return;
            exitCutscene -= dt;
            District.DriverDoor(58f*Mathf.Clamp01((.82f-exitCutscene)/.50f));
            if (exitCutscene <= .43f) mother.Show(true);
            if (exitCutscene <= 0f) BeginChase(location,"엄마가 학원에서 나온 나를 봤다.");
        }


        void CheckSuspicious(Vector3 location,bool sprinting,float dt)
        {
            if (mode != Mode.Watching || graceTime > 0f) return;
            bool behindShop = location.z > 4.8f && FlatDistance(location,Shop) < 8.8f;
            exposure = SeesPlayer(location) && (sprinting || behindShop)
                ? exposure + dt : Mathf.Max(0,exposure - dt*2.5f);
            if (exposure >= .48f)
                BeginChase(location,sprinting
                    ? "달리는 모습을 엄마가 봤다."
                    : "뒷길로 빠지는 모습을 엄마가 봤다.");
        }


        string Prompt(Vector3 location, District.Cover nearby, bool close)
        {
            if (cover != null) return "E  숨은 곳에서 나오기";
            if (nearby != null) return "E  " + nearby.Name + "에 숨기";
            if (Near(location,AcademyDoor,1.06f)) return "E  학원 들어가기";
            if (Near(location,Interiors.SnackEntrance,1.18f)) return "E  분식집 들어가기";
            int building=NearbyBuilding(location);
            if(building>=0 && !CityDistrict.Buildings[building].FromHall) return "E  "+CityDistrict.Buildings[building].Name+" 들어가기";
            if (!storyReady && pursued && FlatDistance(location,Gate) < 1.55f) return "E  철문 옆 출구로 빠져나가기";
            if (close && line < 0) return "E  민재에게 말 걸기";
            if (Near(location,EstateExterior.CaretakerPosition,1.7f)) return "E  관리인에게 말 걸기";
            if (talked && mode == Mode.Watching && FlatDistance(location,Car) < 1.85f)
                return "E  차에 타기";
            if (mode == Mode.Watching && Near(location,mother.Root.position,1.6f)) return "E  엄마에게 말 걸기";
            if (!Application.isFocused && !Application.isBatchMode) return "게임 창으로 돌아오면 시점 조작이 재개됩니다";
            return "";
        }

        void Announce(string text,float seconds)
        {
            notice=text;
            noticeTime=Mathf.Max(seconds,PlayVoice(text)+.25f);
        }

        float PlayVoice(string caption)
        {
            if(!DialogueVoice.Split(caption,out string who,out _)) return 0f;
            Transform at;
            float style;
            switch(who)
            {
                case "도윤": at=null; style=.20f; break;
                case "민재": at=minjae.Root; style=.42f; break;
                case "서진": at=mother.Root; style=.87f; break;
                case "관리인": at=EstateExterior.CaretakerSpeaker; style=-.43f; break;
                case "선생님": at=Interiors.Speaker(who); style=-.72f; break;
                case "사장님": at=Interiors.Speaker(who); style=.37f; break;
                case "직원": at=currentBuilding>=0?CityDistrict.Buildings[currentBuilding].Staff?.Root:null; style=.24f; break;
                default: at=Interiors.Speaker(who); style=.24f; break;
            }
            return voice.Play(caption,at,style);
        }

        void StartConversationLine(int index)
        {
            line=index;
            dialogueTime=0f;
            currentLineDuration=Mathf.Max(2.5f,PlayVoice(Talk[index])+.21f);
        }

        void TalkOutside(Vector3 location,bool nearMinjae)
        {
            if(nearMinjae && line<0)
            {
                Announce(mode == Mode.Chase || mode == Mode.Search ?
                    "민재  “일단 가. 아파트 놀이터로 돌아갈 수 있어.”" :
                    "민재  “토요일에 만나면 그때 다시 얘기하자.”",3.6f);
                return;
            }
            if(Near(location,EstateExterior.CaretakerPosition,1.7f))
            {
                Announce(mode == Mode.Chase || mode == Mode.Search ?
                    "관리인  “뛰면 미끄러워. 놀이터 건너편 울타리 따라가면 후문이야.”" :
                    "관리인  “놀이터는 가운데야. 놀이집 옆길로 단지를 돌아볼 수 있어.”",4.0f);
                return;
            }
            if(mode == Mode.Watching && Near(location,mother.Root.position,1.6f))
                Announce(pursued ? "서진  “도윤아, 괜찮니? 하고 싶은 말 있으면 들어볼게.”" :
                    "서진  “학원 끝났어? 차는 저쪽에 세워 놨어.”",3.8f);
        }

        void Hide(District.Cover spot)
        {
            if(IsBin(spot)){
                System.Array.Clear(patrolTimes,0,patrolTimes.Length);
                trackingTime=lureTime=pathTime=0;memoryInvestigating=false;
                foreach(var e in echoes)if(e!=null)e.path=e.lure=0;
            }else RememberCover(spot);
            cover = spot;
            hiddenExit = player.transform.position;
            player.enabled = false;
            player.transform.position = spot.Inside;
            walkingVelocity = Vector3.zero;
            fallSpeed = -1f;
            gaitSpeed = 0f;
            exposure = 0;
            distantSteps.cutoffFrequency = 1150f;
            if (mode == Mode.Chase)
            {
                mode = Mode.Search;
                searchTime = 0f;
                pathTime = 0f;
            }
        }

        void ExitCover()
        {
            player.transform.position = hiddenExit;
            cover = null;
            distantSteps.cutoffFrequency = 22000f;
            player.enabled = true;
            graceTime = .85f;
        }

        void BeginChase(Vector3 location,string reason)
        {
            mode = Mode.Chase;
            pursued = true;
            motherLeftCar = true;
            lastSeen = location;
            chaseTime = unseenTime = exposure = pathTime = 0f;
            line = -1;
            dialogueTime = 0f;
            Announce(reason + "\n서진  “도윤아, 잠깐 서 봐.”",3.3f);
        }

        void MoveMother(Vector3 location,float dt)
        {
            if(VaultMotion(mother))return;
            bool sees = SeesPlayer(location);
            if(IsBin(cover)){
                mode=Mode.Search;searchTime=0;
                var from=mother.Root.position;
                lastSeen=SearchElsewhere(from,0,dt);
                routes.Guide(from,lastSeen,ref motherStep,ref pathTime,dt);
                mother.MoveToward(motherStep,3.75f,dt);
                return;
            }
            if(ReturnMother(location,dt,sees))return;
            if(MemorySearch(location,dt,sees))return;
            if (mode == Mode.Chase)
            {
                chaseTime += dt;
                unseenTime = sees ? 0 : unseenTime + dt;
                if (sees) lastSeen = location;
                if (unseenTime >= 3.2f)
                {
                    mode = Mode.Search;
                    searchTime = pathTime = 0f;
                }
            }
            else if (mode == Mode.Search)
            {
                searchTime += dt;
                if (sees && graceTime <= 0f)
                {
                    mode = Mode.Chase;
                    lastSeen = location;
                    chaseTime = unseenTime = pathTime = 0f;
                    Announce("서진  “도윤아, 거기 있었어?”",2.3f);
                }
                else if (searchTime >= 20f)
                {
                    mode = Mode.Watching;
                    graceTime = 1.15f;
                    pathTime = 0f;
                    Phone("엄마", "어디야? 보면 답장해.");
                }
            }

            if (mode == Mode.Watching && currentTime > 7.2f && FlatDistance(location,AcademyDoor) > 6f)
                motherLeftCar = true;
            Vector3 destination = mode == Mode.Watching ? (motherLeftCar ? WatchPost : Car) : lastSeen;
            if(mode==Mode.Search)destination=PersistentSearchPoint();
            float speed = mode == Mode.Chase ? CityChasePace(keyRun?.Count??0) : mode == Mode.Search ? 3.75f : 2.85f;
            Vector3 old = mother.Root.position;
            if (FlatDistance(old,destination) < .28f&&jumper!=mother)
            {
                mother.Pose(old,sees ? location - old : mother.Root.forward,0f);
                return;
            }

            mother.TrackProgress(dt);
            if((mode==Mode.Chase||trackingTime>0)&&StartEscape(mother,destination))return;
            routes.Guide(old,destination,ref motherStep,ref pathTime,dt);
            mother.MoveToward(SpringTarget(mother,motherStep),SpringPace(mother,speed),dt);
            if (FlatDistance(old,mother.Root.position) > .012f)
            {
                motherStepTime -= dt;
                if (motherStepTime <= 0f)
                {
                    motherSteps.PlayOneShot(step,mode == Mode.Chase ? .90f : .58f);
                    motherStepTime = mode == Mode.Chase ? .27f : .46f;
                }
            }
        }

        const float SearchSight=24f,PursuitSight=32f;
        bool SeesPlayer(Vector3 position) =>
            fogTime<=0 && zone == Zone.Street && cover == null && exitCutscene <= 0f && CanSee(mother.Root.position,position,mode == Mode.Chase ? PursuitSight : quietBuff>0?6f:SearchSight);

        bool NearCatch(Vector3 position) =>
            zone == Zone.Street && cover == null && CanReachDuringJump(mother) && CanSee(mother.Root.position,position,1.28f);

        static bool CanSee(Vector3 a,Vector3 b,float range) =>
            FlatDistance(a,b) <= range && !Physics.Linecast(a + Vector3.up*1.39f,b + Vector3.up*1.34f,
                1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore);

        void MovePlayer(float dt,bool run)
        {
            bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            bool forward = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            bool back = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
            Vector3 input = Point((right ? 1 : 0) - (left ? 1 : 0),(forward ? 1 : 0) - (back ? 1 : 0));
            input = Quaternion.Euler(0,yaw,0) * Vector3.ClampMagnitude(input,1f);
#if HELMOM_QA
            if(jumpWatchAuto){DrivePlayer(dt,true,Vector3.forward,WatchPrefs.Down(1));return;}
            if(keyboardTrial){DrivePlayer(dt,true,trialHeld?new Vector3(delta.x,0,delta.y):Vector3.zero,false);return;}
            if(shootPace){DrivePlayer(dt,paceSprint,paceInput,false);return;}
#endif
            DrivePlayer(dt,run,input,WatchPrefs.Down(1));
        }

        void DrivePlayer(float dt,bool run,Vector3 input,bool jump)
        {
            bool slow=zone==Zone.Classroom&&!rearEscaped;
            bool sprint=run&&!slow&&!winded&&input.sqrMagnitude>.001f;
            float speed=slow?1.58f:sprint?ActiveRunPace:WalkPace;
            if(speedBoost>0&&zone!=Zone.Classroom)speed*=1.25f;
            walkingVelocity = Vector3.MoveTowards(walkingVelocity,input*speed,21f*dt);
            Vector3 old = player.transform.position;
            Vector3 trial = old + walkingVelocity*dt;
            if (zone == Zone.Street)
            {
                trial.z=Mathf.Clamp(trial.z,-15.65f,123.0f);
                // Resolve the L-shaped corner before clipping X. Never pull a player sideways across town.
                if(trial.z<19.8f&&Mathf.Abs(old.x)>13f)
                    trial.z=Mathf.Max(trial.z,Mathf.Min(old.z,19.8f));
                float xLimit=trial.z<19.8f?13f:54f;
                trial.x=Mathf.Clamp(trial.x,Mathf.Min(-xLimit,old.x),Mathf.Max(xLimit,old.x));
            }
            StepMovement(trial-old,dt,jump && (zone!=Zone.Classroom || rearEscaped));
            Vector3 delta=player.transform.position-old;
            measuredVelocity=dt>.0001f?new Vector3(delta.x,0,delta.z)/dt:Vector3.zero;
            float actual = dt > .0001f ? FlatDistance(old,player.transform.position)/dt : 0;
            gaitSpeed = Mathf.MoveTowards(gaitSpeed,actual,26f*dt);
            if(InRun)WindStep(dt,sprint,actual);

        }

        void StepMovement(Vector3 horizontal,float dt,bool jump)
        {
            bool grounded=player.isGrounded;
            if(grounded)airJumpUsed=false;
            if(grounded && fallSpeed<0f) fallSpeed=-1.6f;
            if(grounded && jump) fallSpeed=5.15f;
            if(!grounded&&jump&&jumpBoost>0&&!airJumpUsed){fallSpeed=5.5f;airJumpUsed=true;}
            fallSpeed=Mathf.Max(-14f,fallSpeed-16.2f*dt);
            if(AtMeeting&&zone==Zone.Street){
                var offset=player.transform.position-minjae.Root.position;offset.y=0;
                var next=offset+horizontal;
                if(next.sqrMagnitude<.94f*.94f&&next.sqrMagnitude<offset.sqrMagnitude)
                    horizontal=next.normalized*Mathf.Min(.94f,offset.magnitude)-offset;
            }
            var hit=player.Move(horizontal+Vector3.up*(fallSpeed*dt));
            if((hit&CollisionFlags.Above)!=0 && fallSpeed>0f) fallSpeed=0f;
        }

        void UpdateLook(float dt)
        {

            if (!Application.isBatchMode && (!Application.isFocused || Cursor.lockState != CursorLockMode.Locked
                || Time.frameCount <= ignoreLookThrough)) return;

            aimYaw += Input.GetAxisRaw("Mouse X")*pause.Sensitivity;
            aimPitch = Mathf.Clamp(aimPitch-Input.GetAxisRaw("Mouse Y")*pause.Sensitivity,-72f,85f);
            float response = 1f-Mathf.Exp(-37f*dt);
            yaw = Mathf.Lerp(yaw,aimYaw,response);
            pitch = Mathf.Lerp(pitch,aimPitch,response);
        }

        void RenderView(float dt)
        {
            SyncCabinet();
            if(cabinetView){
                aimYaw=Mathf.Clamp(aimYaw,-112,112);yaw=Mathf.Clamp(yaw,-112,112);
                aimPitch=Mathf.Clamp(aimPitch,-28,74);pitch=Mathf.Clamp(pitch,-28,74);
            }
            bool crouched=cover!=null||SchoolRun&&schoolHidden;
            if(crouched){
                measuredVelocity=walkingVelocity=Vector3.zero;
                gaitSpeed=0;
            }
            player.transform.rotation=Quaternion.Euler(0,yaw,0);
            bool footfall=playerBody.UpdatePose(gaitSpeed,measuredVelocity,dt,
                (zone==Zone.Classroom&&lessonSeated)||storyReady&&StorySitting,
                player.enabled&&!player.isGrounded&&Mathf.Abs(fallSpeed)>2.5f,crouched,zone==Zone.Classroom && (lessonSeated||storyReady&&StorySitting));
            stride=playerBody.Cycle*2*Mathf.PI;
            if(footfall&&player.isGrounded) playerSteps.PlayOneShot(step,gaitSpeed>4f?.29f:.17f);
            float pace = Mathf.InverseLerp(0f,ActiveRunPace,gaitSpeed);
            float rush = Mathf.InverseLerp(WalkPace,ActiveRunPace,gaitSpeed);
            eyes.fieldOfView = Mathf.Lerp(eyes.fieldOfView,68+2*rush,1f-Mathf.Exp(-10f*dt));
            Vector3 at = player.transform.position;
            eyeY = Mathf.SmoothDamp(eyeY,at.y+(crouched ? .87f : (zone == Zone.Classroom && lessonSeated)||storyReady&&StorySitting ? 1.12f : 1.52f),
                ref eyeYVelocity,!crouched ? .075f : .12f);
            at += player.transform.forward*(.13f*Mathf.InverseLerp(38f,83f,pitch));
            at.y = eyeY + Mathf.Sin(stride*2)*.016f*pace;
            if(cabinetView){
                float breath=Mathf.Sin(Time.time*2.08f);
                at=followWorld.CabinetCenter(CabinetIndex)+CabinetEye(yaw,pitch,breath);
            }
            eyes.transform.SetPositionAndRotation(at,Quaternion.Euler(pitch,yaw,Mathf.Sin(stride)*.33f*pace));
            if(followup>=4)followWorld?.ViewCampus(at);
            mother.Speech(voice.Expression(mother.Root));
            mother.Pursuit(mode==Mode.Chase||mode==Mode.Search);
            minjae.Speech(voice.Expression(minjae.Root));
            mother.Animate();
            minjae.Animate();
            if(zone==Zone.Street) EstateExterior.CaretakerVoice(voice);
            if(zone == Zone.Street) EstateExterior.AnimateCaretaker(at,
                noticeTime > 0f && notice.StartsWith("관리인",System.StringComparison.Ordinal));
        }

        void Phone(string sender,string message)
        {
            hud.Phone(sender,message);
            playerSteps.PlayOneShot(buzz,.37f);
        }

        void RevealCapture(float dt)
        {
            if(captureReveal<=0f) return;
            captureReveal=Mathf.Max(0f,captureReveal-dt);
            float elapsed=CaptureDuration-captureReveal;
            if(!captureVoiceStarted&&elapsed>=CaptureSilence)
            {
                captureVoiceStarted=true;
                PlayVoice("서진  “왜 도망갔어?”");
            }
            hud.AdvanceTransition(dt);
            Vector3 faceDirection=mother.FaceFocus-eyes.transform.position;
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.02f,.32f,elapsed));
            hud.CapturePressure(blend);
            if(faceDirection.sqrMagnitude>.025f)
                eyes.transform.rotation=Quaternion.Slerp(captureView,
                    Quaternion.LookRotation(faceDirection,Vector3.up)*Quaternion.Euler(0,0,-6f),blend);
            eyes.fieldOfView=Mathf.Lerp(68f,51f,blend);
            if(captureReveal<=0f)
                hud.End("붙잡힘","엄마 손이 교복 소매를 붙잡는다.\n\n서진  “왜 도망갔어?”\n도윤  “내가 직접 말하려던 거였어.”");
        }

        void End(Result result)
        {
            ResetStreetJump();
            if(result==Result.Caught&&storyStage==StoryStage.Pursuit)RecordCapture();
            if(storyReady)
            {
                if(result==Result.Caught&&storyStage==StoryStage.Pursuit)RestartAfterClassroomCapture();
                else if(result==Result.Caught) ChangeStory(StoryStage.CaughtChoice);
                else if(result==Result.Escaped) ChangeStory(StoryStage.UncleEnding);
                else ChangeStory(StoryStage.TalkEnding);
                return;
            }
            mode = Mode.Ending;
            voice.Stop();
            LockMouse(false);
            switch (result)
            {
                case Result.Talked:
                    hud.End("내가 직접 말할게","민재에게 문자를 보낸 사람이 누구인지 직접 설명했다.\n\n차 문을 열자 엄마가 어디 갔었냐고 묻는다.\n도윤  “나 먼저 얘기할게.”");
                    break;
                case Result.Caught:
                    captureView=eyes.transform.rotation;
                    captureReveal=CaptureDuration;
                    captureVoiceStarted=false;
                    playerSteps.PlayOneShot(captureImpact,.32f);
                    var toward=eyes.transform.position-mother.Root.position;
                    toward.y=0;
                    mother.Pose(mother.Root.position,toward,.18f);
                    mother.Pursuit(true);
                    break;
                case Result.Escaped:
                    hud.End("헬맘","철문 옆으로 나서자 골목의 발소리가 멀어진다.\n\n도윤  ‘차에 갈게. 민재한테 전화하지 마.’");
                    break;
            }
        }

#if HELMOM_QA
        System.Collections.IEnumerator CheckPointer(){
            float end=Time.realtimeSinceStartup+4f;
            while(!Application.isFocused&&Time.realtimeSinceStartup<end)yield return null;
            if(!Application.isFocused){Debug.Log("POINTER no focus");Application.Quit();yield break;}
            void Probe(string label,bool want){
                Debug.Log("POINTER "+label+" "+Cursor.lockState+" visible="+Cursor.visible+
                    (Application.isFocused&&Cursor.lockState==(want?CursorLockMode.Locked:CursorLockMode.None)&&Cursor.visible!=want?" PASS":" FAIL"));
            }
            ChangeStory(StoryStage.Confront);BeginFollowup(5);
            yield return null;yield return null;Probe("school-play",true);
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            yield return null;yield return null;Probe("recovered",true);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            int fixedCount=0,drops=0;
            for(int i=0;i<30;i++){
                if(!PlayCursor.Drop()){yield return null;continue;}
                drops++;
                PlayPointerRefresh();
                if(PlayCursor.Confined())fixedCount++;
                yield return null;
            }
            Debug.Log(drops==0?"POINTER native SKIPPED no foreground":"POINTER native recovery "+fixedCount+"/"+drops);
#endif
            SetPause(true);yield return null;Probe("menu",false);
            SetPause(false);yield return null;Probe("resume",true);
            OnApplicationFocus(false);Probe("focus-off",false);
            OnApplicationFocus(true);yield return null;Probe("focus-on",true);
            Application.Quit();
        }
#endif
        int ignoreLookThrough=-1;
        bool WantsPointerLock(bool focused) => focused && pause!=null && !pause.Open && !titleOpen &&
            !viewingCar && !castPreview && !runAudit && mode!=Mode.Ending;
        void SyncPointer()
        {
            if(Application.isBatchMode || runAudit || !Application.isFocused) return;
            LockMouse(WantsPointerLock(true));
        }
        void PlayPointerRefresh(){
            if(Application.isBatchMode||runAudit)return;
            if(!Application.isFocused){PlayCursor.Guard(false);return;}
            if(WantsPointerLock(true)&&Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked)
                ignoreLookThrough=Time.frameCount+1;
            SyncPointer();
        }
        void OnApplicationPause(bool suspended){
            if(suspended)LockMouse(false);
            else {ignoreLookThrough=Time.frameCount+1;SyncPointer();}
        }
        void OnApplicationFocus(bool focused)
        {
            if(!focused) LockMouse(false);
            else {
                ignoreLookThrough=Time.frameCount+1;
                SyncPointer();
            }
        }
        void LockMouse(bool locked)
        {
            if(Application.isBatchMode) return;
            locked &= Application.isFocused;
            var target=locked?CursorLockMode.Locked:CursorLockMode.None;
            if(Cursor.lockState!=target){
                Cursor.lockState=target;
                if(locked)ignoreLookThrough=Time.frameCount+1;
            }
            if(Cursor.visible==locked)Cursor.visible=!locked;
            if(locked && Input.imeCompositionMode!=IMECompositionMode.Off)Input.imeCompositionMode=IMECompositionMode.Off;
            if(!locked && Input.imeCompositionMode==IMECompositionMode.Off)Input.imeCompositionMode=IMECompositionMode.Auto;
            PlayCursor.Guard(locked);
        }

        void OnDestroy() { StopWatchEffects(); Time.timeScale=1; AudioListener.pause=false; LockMouse(false); }

        internal static Vector3 Point(float x,float z,float height=0) => new Vector3(x,height,z);
        internal static float FlatDistance(Vector3 a,Vector3 b) =>
            Vector2.Distance(new Vector2(a.x,a.z),new Vector2(b.x,b.z));

        static AudioClip CaptureImpact()
        {
            const int rate=22050;
            var samples=new float[(int)(rate*.30f)];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                float envelope=Mathf.SmoothStep(0,1,t/.019f)*Mathf.Exp(-t*17f);
                float phase=2f*Mathf.PI*(83f*t-89f*t*t);
                samples[i]=envelope*(Mathf.Sin(phase)+.19f*Mathf.Sin(phase*2f))*.59f;
            }
            var clip=AudioClip.Create("붙잡힘 낮은 충격음",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        static AudioClip ChalkClick()
        {
            const int rate = 22050;
            var samples = new float[rate/8];
            for (int i=0; i<samples.Length; i++)
            {
                float t = (float)i/rate;
                float tap = Mathf.Sin(t*8700f)*.65f + Mathf.Sin(t*15200f)*.35f;
                samples[i] = tap*Mathf.Exp(-t*79f)*.85f;
            }
            var clip = AudioClip.Create("분필이 받침에 닿는 소리",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

        static AudioClip Sound(string label,float seconds,bool phone)
        {
            const int rate = 22050;
            var samples = new float[(int)(rate*seconds)];
            var random = new System.Random(31);
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i/rate;
                float wave = phone ? Mathf.Sin(t*920f)*.41f :
                    ((float)random.NextDouble()*2-1)*.62f + Mathf.Sin(t*590f)*.38f;
                samples[i] = wave*Mathf.Min(1,t*113)*Mathf.Exp(-t/seconds*5f)*.52f;
            }
            var clip = AudioClip.Create(label,samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }
    }
}


