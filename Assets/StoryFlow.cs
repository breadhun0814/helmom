using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sightline
{
    public sealed partial class Chapter2
    {
        enum StoryStage
        {
            School, CarRide, Home, Walk, WalkTalk, AcademyApproach,
            Briefing, DeskWalk, DeskTalk, FirstBreak, EscapeLesson,
            PhoneLeave, HallExit, Confront, Pursuit, CaughtChoice,
            Reunion, Decision, ReturnEnding, UncleEnding, TalkEnding,
            AfterClass, Pencil, Finished
        }

        sealed class StoryLine
        {
            internal string Action, Caption;
            internal StoryLine(string action,string caption) { Action=action; Caption=caption; }
        }

        readonly Dictionary<string,List<StoryLine>> storyLines=new Dictionary<string,List<StoryLine>>();
        StoryStage storyStage;
        int storyBeat;
        float storyInputDelay;
        bool storyReady, storyInjured, storyEscorted, storyGift, storyPhone=true;
        bool journalOpen,journalDismissed;
        string storySpoken="";
        StorySet storySet;
        string storySection=>storyStage switch
        {
            StoryStage.CarRide=>"Car", StoryStage.WalkTalk=>"WalkTalk",
            StoryStage.DeskTalk=>"Desk", _=>storyStage.ToString()
        };
        bool ScriptedStory=>storyLines.ContainsKey(storySection);
        bool StorySitting=>followup==4||schoolHidden||storyStage==StoryStage.School||storyStage==StoryStage.CarRide||
            storyStage==StoryStage.Briefing||storyStage==StoryStage.FirstBreak||
            (storyStage==StoryStage.AfterClass&&storyBeat<2)||storyStage==StoryStage.ReturnEnding||
            storyStage==StoryStage.Reunion||storyStage==StoryStage.Decision||storyStage==StoryStage.TalkEnding;
        static readonly string[] StoryPlaces={
            "월요일 · 은하중학교 3학년 1반","월요일 오후 4:10 · 조수석","월요일 저녁 · 도윤의 집",
            "화요일 오후 4:43 · 등원길","화요일 오후 4:43 · 놀이터 앞",
            "화요일 오후 4:49 · 학원 앞","화요일 오후 4:50 · 3강의실",
            "화요일 오후 5:00 · 학원 복도","화요일 오후 5:00 · 데스크",
            "화요일 오후 5:14 · 3강의실","화요일 오후 5:14 · 첫 일탈",
            "화요일 오후 5:18 · 복도","화요일 오후 5:19 · 학원 출입구",
            "화요일 오후 5:20 · 백미러","화요일 오후 5:22 · 골목과 놀이터",
            "화요일 오후 5:24 · 열린 조수석 문","화요일 오후 5:35 · 은하분식",
            "화요일 오후 5:45 · 유리문 앞","화요일 오후 5:45 · 조수석",
            "화요일 저녁 · 다른 번호","화요일 저녁 · 유리문 앞",
            "목요일 · 다시 교실","목요일 저녁 · 식탁 앞","이야기 끝"
        };

        void StartStory()
        {
            foreach(string raw in ScenarioMedia.Script().Split('\n'))
            {
                string row=raw.Trim().Trim('\uFEFF');
                if(row.StartsWith("[")&&row.EndsWith("]"))
                {
                    storyLoadSection=row.Substring(1,row.Length-2);
                    storyLines[storyLoadSection]=new List<StoryLine>();
                    continue;
                }
                int divider=row.IndexOf('|');
                if(divider>0 && storyLoadSection!=null)
                    storyLines[storyLoadSection].Add(new StoryLine(row.Substring(0,divider),row.Substring(divider+1)));
            }
            storySet=new StorySet();
            storyReady=true;
            ChangeStory(StoryStage.School);
        }
        string storyLoadSection;

        void ChangeStory(StoryStage next)
        {
            if(next==StoryStage.Pursuit)PrepareKeyHunt();
            else {keyRun?.Active(false);if(ambushCar!=null)ambushCar.SetActive(false);}
            hud.Keys(keyRun?.Count??0,next==StoryStage.Pursuit,0);
            voice.Stop();
            if(next!=StoryStage.Pursuit)ClearBuildingHunt();
            storyStage=next;
            hud.ClearMessage();mother.Dining(next==StoryStage.TalkEnding);
            storySet.SnackBeat(next.ToString(),0);
            mother.Consultation(next==StoryStage.Confront);
            arrivalClock=-1;
            storyBeat=0;
            storySpoken="";
            storyLineStarted=false;
            storyInputDelay=.35f;
            noticeTime=0;
            line=-1;
            walkingVelocity=Vector3.zero;
            gaitSpeed=0;
            if(cover!=null) ExitCover();
            hud.StoryDocument(null);
            journalOpen=false;journalDismissed=false;
            PlaceStory(next);
            hud.Transition();
            RefreshStoryItems();
        }

        void PlaceStory(StoryStage stage)
        {
            storySet.Show(stage==StoryStage.School||stage==StoryStage.AfterClass ? "school":
                stage==StoryStage.Home||stage==StoryStage.Pencil?"home":
                stage==StoryStage.CarRide||stage==StoryStage.ReturnEnding?"car":
                "");
            storySet.SetStudentActivity(voice);
            mother.Pursuit(false);
            minjae.Sit(false);mother.Sit(false);
            mother.Consultation(stage==StoryStage.Confront);
            switch(stage)
            {
                case StoryStage.School: case StoryStage.AfterClass:
                    Go(Zone.Classroom,StorySet.SchoolSeat,0);
                    minjae.Pose(StorySet.FriendSeat,Vector3.forward,0);
                    minjae.Sit(true);minjae.Show(true);mother.Show(false);break;
                case StoryStage.CarRide: case StoryStage.ReturnEnding:
                    Go(Zone.Classroom,StorySet.CarSeat,-65);
                    mother.Pose(StorySet.CarSeat+new Vector3(-1.02f,0,-.121f),Vector3.forward,0);mother.Sit(true);
                    mother.Show(true);minjae.Show(false);break;
                case StoryStage.Home:
                    Go(Zone.AcademyHall,StorySet.HomeStart,0);
                    mother.Pose(StorySet.HomeStart+new Vector3(-.89f,0,3.12f),Vector3.right,0);
                    mother.Show(true);minjae.Show(false);break;
                case StoryStage.Walk:
                    PlaceFriend(true);break;
                case StoryStage.WalkTalk:
                    PlaceFriend(false);friendLook=.82f;break;
                case StoryStage.AcademyApproach:
                    PlaceFriend(false);break;
                case StoryStage.Briefing: case StoryStage.FirstBreak:
                    lessonSeated=true;rearEscaped=false;firstExit=false;
                    Go(Zone.Classroom,Interiors.Desk,0);
                    mother.Show(false);minjae.Show(false);break;
                case StoryStage.DeskWalk:
                    rearEscaped=false;
                    Go(Zone.AcademyHall,Interiors.HallClassDoor+Vector3.back*.8f,180);
                    storySet.SetDesk(true);break;
                case StoryStage.DeskTalk:
                    Go(Zone.AcademyHall,StorySet.DeskContact,0);
                    storySet.SetDesk(true);break;
                case StoryStage.EscapeLesson:
                    lesson=new ChalkLesson();lessonSeated=true;rearEscaped=false;
                    Go(Zone.Classroom,Interiors.Desk,0);break;
                case StoryStage.PhoneLeave:
                    storySet.SetDesk(false);
                    Go(Zone.AcademyHall,Interiors.HallClassDoor,170);break;
                case StoryStage.HallExit:
                    storyPhone=true;break;
                case StoryStage.Confront:
                    firstExit=true;motherLeftCar=true;
                    Go(Zone.Street,AcademyDoor+Point(.59f,-.59f,.02f),173);
                    mother.Pose(ArrivalEnd,player.transform.position-ArrivalEnd,0);
                    pitch=aimPitch=9;
                    mother.Show(true);District.DriverDoor(58);break;
                case StoryStage.Pursuit:
                    if(!quickRetry)BeginChase(player.transform.position,"엄마가 봉투를 받으려 다가온다. 처음으로 도윤이 뛴다.");
                    else {mode=Mode.Search;pursued=motherLeftCar=true;voice.Stop();}
                    graceTime=2.2f;currentTime=8;break;
                case StoryStage.CaughtChoice:
                    mode=Mode.Watching;pursued=false;
                    Go(Zone.Street,Car+Vector3.right*1.9f,270);
                    mother.Pose(Car+Vector3.forward*.3f,Vector3.right,0);
                    mother.Show(true);break;
                case StoryStage.Reunion: case StoryStage.Decision: case StoryStage.TalkEnding:
                    mode=Mode.Watching;pursued=false;firstExit=false;
                    Go(Zone.SnackShop,Point(141.47f,1.43f,.03f),90);
                    minjae.Pose(Point(143.23f,1.43f,.03f),Vector3.left,0);
                    minjae.Sit(true);
                    minjae.Show(true);
                    mother.Pose(Point(142.35f,-.05f,.03f),Vector3.forward,0);
                    mother.Show(stage!=StoryStage.Reunion);
                    break;
                case StoryStage.UncleEnding:
                    mode=Mode.Watching;pursued=false;
                    Go(Zone.SnackShop,Interiors.SnackCounter+Vector3.back*.4f,0);
                    storySet.SetUncle(false,player.transform.position+Vector3.right*1.3f);
                    mother.Show(false);break;
                case StoryStage.Pencil:
                    Go(Zone.AcademyHall,StorySet.HomeStart+new Vector3(-1.32f,0,2.08f),-35);
                    mother.Pose(new Vector3(1246.88f,0,1.04f),player.transform.position-new Vector3(1246.88f,0,1.04f),0);
                    mother.Show(true);minjae.Show(false);storyPhone=true;break;
            }
        }

        void RefreshStoryItems()
        {

            hud.StoryInventory(storyPhone,storyStage>=StoryStage.School,storyStage>=StoryStage.CarRide||storyStage==StoryStage.School&&storyBeat>=8,storyGift);
        }

        bool StoryFrame(float dt)
        {
            if(!storyReady||storyStage==StoryStage.Finished) return false;
            if(storyStage==StoryStage.Pursuit) return false;
            voice.Tick();
            storyInputDelay=Mathf.Max(0,storyInputDelay-dt);
            UpdateLook(dt);
            
            bool interact=WatchPrefs.Down(0)&&storyInputDelay<=0;
            if(journalOpen)
            {
                hud.StoryDocument(StoryJournal());
                hud.Indoor(StoryPlaces[(int)storyStage],"J  수첩 닫기","J  닫기","","",pitch,0,0,dt);
                RenderView(dt);
                return true;
            }
            ArrivalStep(dt);
            bool walk=storyStage==StoryStage.Home||storyStage==StoryStage.Walk||
                storyStage==StoryStage.AcademyApproach||storyStage==StoryStage.DeskWalk||
                storyStage==StoryStage.HallExit||storyStage==StoryStage.Pencil;
            bool chosenWalkBeat=storyStage==StoryStage.Home;
            if(walk)
                MovePlayer(dt,false);
            OrientFriend(dt);
            Vector3 location=player.transform.position;
            if(storyStage==StoryStage.EscapeLesson)
            {
                EscapeLessonFrame(dt,Input.GetKeyDown(KeyCode.LeftControl)||Input.GetKeyDown(KeyCode.RightControl),interact);
                return true;
            }
            if(storyStage==StoryStage.Walk||storyStage==StoryStage.AcademyApproach||
                storyStage==StoryStage.DeskWalk||storyStage==StoryStage.HallExit)
            {
                Vector3 target=storyStage==StoryStage.Walk?minjae.Root.position:
                    storyStage==StoryStage.AcademyApproach?AcademyDoor:
                    storyStage==StoryStage.DeskWalk?StorySet.DeskContact:Interiors.HallExit;
                string task=storyStage==StoryStage.Walk?"놀이터 입구에서 민재 만나기":
                    storyStage==StoryStage.AcademyApproach?"수학 학원에 도착해 문자 보내기":
                    storyStage==StoryStage.DeskWalk?"데스크에서 전화 빌리기":"학원 옆문으로 나가기";
                bool near=Near(location,target,1.6f);
                hud.Indoor(StoryPlaces[(int)storyStage],task,near?"E  "+task:"", "J  활동지와 약속 확인",
                    noticeTime>0?notice:"",pitch,gaitSpeed,stride,dt);
                hud.ClearLandmarks();
                if(storyStage!=StoryStage.Walk||!near)hud.IndoorHint(eyes,task,target+Vector3.up*(storyStage==StoryStage.Walk?1.93f:1.3f));
                if(interact&&near) ReachStoryTarget();
            }
            else if(storyStage==StoryStage.CaughtChoice||storyStage==StoryStage.Decision)
            {
                hud.Indoor(StoryPlaces[(int)storyStage],storyStage==StoryStage.CaughtChoice?
                    "조수석 문 앞에서":"도윤이 먼저 대답할 차례",
                    storyStage==StoryStage.CaughtChoice?
                    "1  차에 탄다     2  엄마도 분식집에 같이 와 줘":
                    "1  차에 탄다     2  삼촌에게 전화한다",
                    "선택할 숫자 키 누르기",storyStage==StoryStage.CaughtChoice?
                    "서진  타. 집에 가서 얘기해.":"사장님  전화하고 싶으면 써. 내가 여기 있을게.",
                    pitch,0,0,dt);
                if(storyInputDelay<=0)
                {
                    if(Input.GetKeyDown(KeyCode.Alpha1)) ChooseStory(1);
                    else if(Input.GetKeyDown(KeyCode.Alpha2)) ChooseStory(2);

                }
            }
            else if(ScriptedStory)
            {
                var rows=storyLines[storySection];
                storyBeat=Mathf.Clamp(storyBeat,0,rows.Count-1);
                var row=rows[storyBeat];
                string caption=storyStage==StoryStage.Reunion&&storyBeat==0&&storyEscorted?
                    "엄마와 함께 걸어왔다. 민재가 빈 의자에 둔 가방을 치운다. 상처는 없다. 나는 내가 왜 왔는지부터 말한다.":
                    storyStage==StoryStage.Reunion&&storyBeat==7&&!storyInjured?
                    "사장님이 물과 가게 전화를 카운터에 놓는다. 도윤의 대답을 기다린다.":row.Caption;
                Vector3 target=chosenWalkBeat?storySet.ActionPoint(storyStage==StoryStage.Home?"home":"shop",storyBeat):location;
                bool near=!chosenWalkBeat||Near(location,target,1.38f);
                if(storySpoken!=caption)
                {
                    storySpoken=caption;
                    StoryShot();
                    storySet.Beat(storyStage.ToString(),storyBeat);
                    RefreshStoryItems();
                    voice.Stop();
                    storySet.SnackBeat(storyStage.ToString(),storyBeat);
                }
                if(near&&!storyLineStarted){
                    if(chosenWalkBeat){HomeFocus();if(storyBeat==1){storyGift=true;RefreshStoryItems();}}
                    PlayStoryVoice(caption);
                }
                string paper=StoryPaper();
                hud.StoryDocument(journalDismissed?null:paper);
                hud.ClearLandmarks();
                if(chosenWalkBeat) hud.IndoorHint(eyes,row.Action,target+Vector3.up*.95f);
                hud.Indoor(ShotTime(),StoryObjective(),
                    near?"E  "+row.Action:"가까이 다가가 살펴보기",
                    "J  활동지 · 초대장 · 이야기 수첩",
                    near?caption:"",pitch,gaitSpeed,stride,dt);
                if(storyStage==StoryStage.Home&&storyBeat==2&&near)
                {
                    hud.StoryDocument("망원경\n\n학원 간판 → 횡단보도 → 놀이터 계단\n담장 아래 통로는 나무에 가려 중간부터 보이지 않는다.\n\n기억해 두자. 담장 아래로 돌아갈 수 있을까?");
                    eyes.transform.SetPositionAndRotation(new Vector3(5.3f,7.0f,3.7f),
                        Quaternion.LookRotation(new Vector3(1.8f,-7.8f,8.5f)));
                    eyes.fieldOfView=32;
                }
                else RenderView(dt);
                if(interact&&near){AdvanceStory();return true;}
                storySet.Act(storyStage.ToString(),storyBeat,minjae,chalk);
                storySet.Animate(voice,eyes.transform.position);
                return true;
            }
            if(!journalOpen&&!ScriptedStory)hud.StoryDocument(null);
            if(storyStage==StoryStage.Pencil&&!ScriptedStory) return true;
            RenderView(dt);
            return true;
        }
        void EscapeLessonFrame(float dt,bool toggle,bool interact){
            noticeTime=Mathf.Max(0,noticeTime-dt);
            if(toggle){lessonSeated=!lessonSeated;walkingVelocity=Vector3.zero;gaitSpeed=0;}
            if(!lessonSeated)MovePlayer(dt,false);
            ClassroomFrame(dt,player.transform.position,interact);
            hud.StoryArea(StoryPlaces[(int)storyStage]);
            RenderView(dt);
        }
        void StoryShot()
        {
            RevisedShot();
            bool school=storyStage==StoryStage.ReturnEnding&&storyBeat==2||
                false;
            bool car=storyStage==StoryStage.ReturnEnding&&storyBeat>=3;
            if(school)
            {
                storySet.Show("school");mother.Show(false);minjae.Show(false);
                Go(Zone.Classroom,StorySet.SchoolSeat,0);
            }
            else if(car)
            {
                storySet.Show("car");
                Go(Zone.Classroom,StorySet.CarSeat,-65);
                mother.Pose(StorySet.CarSeat+new Vector3(-1.02f,0,-.121f),Vector3.forward,0);mother.Sit(true);
                mother.Show(true);
            }
        }

        void ReachStoryTarget()
        {
            if(storyStage==StoryStage.Walk) ChangeStory(StoryStage.WalkTalk);
            else if(storyStage==StoryStage.AcademyApproach)
            {
                ChangeStory(StoryStage.Briefing);
                Phone("도윤","도착했어.  ·  읽음");
            }
            else if(storyStage==StoryStage.DeskWalk) ChangeStory(StoryStage.DeskTalk);
            else if(storyStage==StoryStage.HallExit) ArrivalStart();
        }
        bool storyLineStarted;

        void PlayStoryVoice(string text)
        {
            storyLineStarted=true;
            if(!DialogueVoice.Split(text,out string who,out _)) return;
            Transform at=who=="담임"?storySet.Teacher.Root:
                who=="직원"?storySet.Clerk.Root:who=="삼촌"&&storyBeat>=6?storySet.UncleRoot:
                who=="서진"?mother.Root:who=="민재"?minjae.Root:
                who=="선생님"?Interiors.Speaker("선생님"):
                who=="사장님"?Interiors.Speaker("사장님"):null;
            voice.Play(text,at,who=="서진"?.87f:who=="민재"?.42f:.2f);
        }

        void AdvanceStory()
        {
            var rows=storyLines[storySection];
            if(storyBeat+1<rows.Count)
            {
                storyBeat++;
                RefreshStoryItems();
                storySpoken="";
                storyLineStarted=false;
                storyInputDelay=.45f;
                return;
            }
            switch(storyStage)
            {
                case StoryStage.School: storyGift=false;ChangeStory(StoryStage.CarRide);break;
                case StoryStage.CarRide: ChangeStory(StoryStage.Home);break;
                case StoryStage.Home: ChangeStory(StoryStage.Walk);break;
                case StoryStage.WalkTalk: ChangeStory(StoryStage.AcademyApproach);break;
                case StoryStage.Briefing: ChangeStory(StoryStage.DeskWalk);break;
                case StoryStage.DeskTalk: ChangeStory(StoryStage.FirstBreak);break;
                case StoryStage.FirstBreak: ChangeStory(StoryStage.EscapeLesson);break;
                case StoryStage.PhoneLeave: ChangeStory(StoryStage.HallExit);break;
                case StoryStage.Confront: StarterKit(false);ChangeStory(StoryStage.Pursuit);break;
                case StoryStage.Reunion: ChangeStory(StoryStage.Decision);break;
                case StoryStage.ReturnEnding: FinishStory(1);break;
                case StoryStage.UncleEnding: BeginFollowup(1);break;
                case StoryStage.TalkEnding: ChangeStory(StoryStage.AfterClass);break;
                case StoryStage.AfterClass: ChangeStory(StoryStage.Pencil);break;
                case StoryStage.Pencil: FinishStory(3);break;
            }
        }

        void ChooseStory(int option)
        {
            if(storyStage==StoryStage.CaughtChoice)
            {
                if(option==1) ChangeStory(StoryStage.ReturnEnding);
                else if(keyRun!=null&&keyRun.Complete){storyEscorted=true;ChangeStory(StoryStage.Reunion);}
                else {ChangeStory(StoryStage.Pursuit);graceTime=4;Announce("엄마 손을 뿌리쳤다. 열쇠 5개를 모아 다른 길로 빠져나가자.",4);}
                return;
            }
            if(storyStage!=StoryStage.Decision||(option!=1&&option!=2)) return;
            storyGift=false;
            ChangeStory(option==1?StoryStage.ReturnEnding:StoryStage.UncleEnding);
        }

        void FinishStory(int result)
        {
            storyStage=StoryStage.Finished;
            mode=Mode.Ending;voice.Stop();hud.StoryDocument(null);LockMouse(false);
            badEnding=result==1;if(badEnding)WatchPrefs.Earn(16);
            string title=result==1?"지워진 꿈":result==2?"마지막 갱신":"유리문 앞에서";
            string text=result==1?"목요일 오후 4시 10분. 엄마 차는 또 교문 앞에 있었다.\n활동지엔 엄마가 불러 준 대로 ‘의사’라고 썼다.\n뒷면엔 지운 그림의 자국만 남았다.\n서진  오늘 학교에서 별일 없었어?\n도윤  응, 아무 일 없었어.":
                result==2?"목요일. 직업 이름은 아직 비워 뒀다.\n‘다음 칸이 궁금해지는 그림을 그리고 싶습니다.’\n\n담임  쉬는 시간에 이야기해 줄래?\n도윤  두 번째 쉬는 시간에 올게요.":
                "상담 안내문은 아직 엄마 앞에 있다.\n\n서진  무슨 이야기인데?\n도윤은 첫 번째 칸부터 마지막 칸까지 설명한다.\n엄마는 이번에는 끝까지 기다린다.";
            hud.End(title,text,badEnding);
        }

        string StoryObjective()=>storyStage switch
        {
            StoryStage.School=>"내가 해 보고 싶은 일",
            StoryStage.Home=>"선물 포장 · 약속 확인 · 창가 살피기",
            StoryStage.DeskTalk=>"내가 하지 않은 말을 바로잡기",
            StoryStage.Reunion=>"민재에게 직접 설명하기",
            _=>"E  장면 속 행동으로 이야기 진행"
        };

        string StoryJournal()
        {
            string result="도윤의 수첩\n\n진로 활동지\n내가 해 보고 싶은 일 — 아직 빈칸\n뒷면 — 분필이 떨어져도 민재만 자는 네 컷\n\n";
            if(storyStage>StoryStage.CarRide||storyStage==StoryStage.CarRide&&storyBeat>=8)
                result+="초대장 뒷면\n화요일 5:30 은하분식 · 엄마가 못 가게 했다\n못 간다는 말은 내가 직접 하기\n\n";
            if(storyStage>=StoryStage.Briefing)
                result+="읽음 — ‘도착했어’\n엄마가 대신 전한 말 — 민재랑 말하기 싫어함\n\n";
            if(storyStage>=StoryStage.FirstBreak)
                result+="데스크 메모 — 민재와 통화하기 싫어함\n내가 직접 한 말 — ‘저 그런 말 한 적 없어요.’\n\n";
            result+="J  닫기";
            return result;
        }

        string StoryPaper()
        {
            if(storyStage==StoryStage.School&&storyBeat>=8&&storyBeat<11)return "민재의 생일 초대장\n\n화요일 오후 5시 30분\n은하분식\n\n학원 끝나고 바로 와.\n네 자리 비워 둘게.";
            if(storyStage==StoryStage.Pencil&&storyBeat>=5)return "활동지 뒷면";
            if(storyStage==StoryStage.School&&(storyBeat==1||storyBeat==3||storyBeat==4))
                return storyBeat<2?"진로 활동지\n\n내가 해 보고 싶은 일\n\n________________________\n\n이유\n________________________":
                    "활동지 뒷면\n\n① 선생님 손의 분필\n② 바닥에 닿는 분필\n③ 일제히 돌아보는 아이들\n④ 민재만 계속 잔다\n\n실제로는 민재가 깨서 공책을 거꾸로 폈다.";
            if(storyStage==StoryStage.ReturnEnding&&storyBeat==2)
                return "진로 활동지\n\n희망 직업 — 의사\n\n뒷면의 그림은 지웠다.\n빛을 비추면 눌린 선만 남는다.";
            if(storyStage==StoryStage.AfterClass&&storyBeat<2)
                return "진로 활동지\n\n내가 해 보고 싶은 일\n\n그림으로 이야기 만드는 일이 궁금합니다.";
            if(storyStage==StoryStage.CarRide&&storyBeat==0)return "진학 상담 예약 안내\n\n중3 의대 준비반\n\n이도윤 학생\n다음 주 화요일\n보호자 동반 상담";
            if(storyStage==StoryStage.CarRide&&storyBeat==9||storyStage==StoryStage.Briefing&&storyBeat==6)
                return "초대장 뒷면\n\n화요일 오후 5시 30분\n은하분식  ×\n\n못 가더라도 민재한테는\n내가 말하기";
            if(storyStage==StoryStage.DeskTalk&&storyBeat==7)
                return "내가 한 약속\n\n도착 문자 — 보냈음 · 읽음\n생일 파티 — 엄마가 금지\n\n‘통화하기 싫다’고 말한 적은 없다.";
            return null;
        }
    }
}
