using System;
using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 readonly Dictionary<Renderer,bool> followupOutsideLabels=new Dictionary<Renderer,bool>();
 void FollowupLabelVisibility(bool active){if(!active){foreach(var pair in followupOutsideLabels)if(pair.Key!=null)pair.Key.enabled=pair.Value;followupOutsideLabels.Clear();return;}foreach(var text in FindObjectsByType<TextMesh>(FindObjectsInactive.Include,FindObjectsSortMode.None)){if(text.transform.IsChildOf(followWorld.School.transform)||text.transform.IsChildOf(followWorld.House.transform)||Vector3.Distance(text.transform.position,player.transform.position)<200)continue;var renderer=text.GetComponent<Renderer>();if(renderer!=null){if(!followupOutsideLabels.ContainsKey(renderer))followupOutsideLabels.Add(renderer,renderer.enabled);renderer.enabled=false;}}}
 FollowupWorld followWorld;int followup,followBeat,schoolMask;int[] schoolSites;bool newPhone,schoolHidden;float followDelay,schoolGrace,schoolSoundTime;string followSpoken="";Vector3 schoolSound;readonly List<GameObject> schoolKeys=new List<GameObject>();int schoolAttempt;
 static readonly string[][] FollowLines={null,
 new[]{"삼촌  들어와. 오늘은 여기서 푹 자자. 네 엄마한테는 네가 안전하게 잘 있다고 연락해 뒀어.",
    "도윤  엄마가 여기까지 찾아오면 어떡해? 아까 골목에서도 어디로 뛰든 계속 따라왔단 말이야.",
    "삼촌  주소는 아시지만 네가 원하지 않으면 현관문 안 열어 줄 거야. 일단 앉아서 숨부터 돌리자.",
    "도윤  나 오늘 학원 수업 몰래 빠져나왔어. 민재한테 내가 하지도 않은 말이 내 말처럼 전해져서, 꼭 내 입으로 설명하고 싶었어.",
    "삼촌  수업을 무단으로 나온 건 내일 선생님께 솔직히 말씀드리고 사과하자. 하지만 그렇다고 해서 다른 사람이 네 생각이나 말을 대신 결정해도 된다는 뜻은 아니야.",
    "도윤  주머니에서 휴대폰이 계속 울려. 엄마가 지금도 위치 보고 있을 거야.",
    "삼촌  그 전화기는 오늘 밤 잠시 꺼 두자. 대신 삼촌이 개통해 둔 공기계 하나 줄게. 엄마 보호자 계정이랑 연결 안 된 거니까 안심해도 돼. 앞으로 엄마가 또 쫓아오거나 무섭게 하면 혼자 해결하려고 하지 말고 바로 삼촌한테 전화해.",
    "도윤  진짜 전화해도 돼? 수업 중이어도?",
    "삼촌  응. 조금이라도 위험하다 싶으면 선생님께도 바로 도움 청하고. 내일 아침엔 삼촌이 학교에 먼저 전화해서 상황을 설명해 둘게.",
    "도윤  알았어. 고마워, 삼촌."},
 null,
 null,
 new[]{"담임  도윤아, 아침에 삼촌하고 통화했어. 앞으로 집에 불편하거나 무서운 일이 있으면 혼자 밖으로 나가지 말고 꼭 가까운 선생님께 먼저 알려 줘.",
    "도윤  네. 오늘은 제가 직접 쓴 진로 활동지를 내고 싶어요.",
    "담임  그래, 좋아. 아직 직업 이름을 정하지 못했어도 괜찮아. 네가 직접 쓴 이야기부터 선생님이 읽어 볼게.",
    "민재  야, 너 어제 연락해서 진짜 다행이었어. 샤프도 완전 잘 써져. 오늘 쉬는 시간에 아까 그 만화 뒷내용 더 보여 줘.",
    "도윤  응, 어제 자면서 뒷이야기 생각났어.",
    "담임  자, 수업 시작하자. 휴대폰은 평소처럼 걷어서 교무실 보관함에 둘게요. 급하게 연락할 일 있으면 선생님한테 말하면 돼요.",
    "방송  3학년 1반 이도윤 학생 보호자께서는 교무실에서 잠시 대기해 주시기 바랍니다.",
    "도윤  엄마 목소리야. 교무실에 계시라고 했는데 왜 여기까지…",
    "서진  도윤아! 문 열어, 엄마 피하지 마. 지금 엄마랑 같이 나가자.",
    "담임  어머님, 지금 정규 수업 중입니다! 학생에게 다가가지 마시고 교무실로 내려가서 말씀하세요."},
 null,
 new[]{"삼촌  여보세요, 도윤아? 지금 어디야?",
    "도윤  삼촌, 나 1층 교무실이야. 엄마가 교실까지 들어와서 계속 따라와. 선생님이 기다리라고 했는데도 안 멈춰.",
    "삼촌  교무실 문 잠글 수 있으면 잠그고 선생님 옆에 꼭 붙어 있어. 내가 지금 112에 신고하고 바로 학교로 갈게.",
    "도윤  응. 삼촌, 올 때까지 전화 끊지 마.",
    "담임  도윤아, 괜찮아. 여기 있어. 혼자 밖으로 나가지 않아도 돼. 선생님이 끝까지 같이 있을게."},
 new[]{"경찰관  신고받고 출동했습니다. 어머님, 일단 학생에게서 떨어져 주세요. 자세한 상황은 밖에서 확인하겠습니다.",
    "서진  제 아들이에요! 제가 제 애 데리고 집에 가겠다는 게 뭐가 잘못됐어요?",
    "담임  수업 중에 무단으로 교실에 들어오셨고, 교사가 제지했는데도 학생을 계속 추격하셨습니다. 학생이 직접 두려움을 호소하며 도움을 요청했습니다.",
    "삼촌  도윤아, 여기 있어. 이제 네가 원하지 않으면 아무 데도 안 가도 돼. 네가 직접 설명할 수 있게 우리가 옆에 있을게.",
    "도윤  저는 지금 엄마 차에 타고 싶지 않아요.",
    "경찰관  알겠습니다. 학생은 선생님과 교무실에 계세요. 어머님은 저희와 함께 밖으로 나가서 경위 말씀해 주시죠."},
 new[]{"아이 1  야, 저기 쟤 엄마 아니야? 맨날 교문 앞에서 기다리던 아줌마.",
    "아이 2  어, 맞아. 우리 엄마가 그러는데 저렇게 애 머리 위에서 맴돌면서 일거수일투족 감시하는 부모를 ‘헬리콥터 맘’이라고 부른대.",
    "아이 1  줄여서 헬맘이네. 좀 무섭다.",
    "아이 2  너희 엄마도 그래?",
    "아이 1  아니거든.",
    "그날 오후, 도윤은 담임 선생님과 삼촌 옆에 앉아 어제부터 오늘까지 있었던 일을 자신의 목소리로 끝까지 진술했다. 누군가 대신 골라 준 모범 답안이 아닌, 처음으로 제 입으로 꺼낸 말이었다."},
 };
 void SaveFollowup(SavePoint s){if(cabinetView){s.Yaw=entryYaw;}s.CampusLoot=campusLoot;s.CampusTaken=campusTaken;s.SchoolLayout=4;s.SchoolFixtures=followWorld?.FixtureStates();s.SchoolHidden=schoolHidden;s.SchoolHideFixture=schoolHideFixture;s.Followup=followup;s.FollowBeat=followBeat;s.NewPhone=newPhone;s.SchoolMask=schoolMask;s.SchoolSites=schoolSites==null?null:(int[])schoolSites.Clone();}
 void RestoreFollowup(SavePoint s){newPhone=s.NewPhone;if(s.Followup<=0){followup=0;followWorld?.Show(false,false);FollowupLabelVisibility(false);return;}schoolSites=s.SchoolSites;schoolMask=s.SchoolMask;BeginFollowup(Mathf.Clamp(s.Followup,1,8),true);followBeat=s.FollowBeat;var position=s.Location;if(s.SchoolLayout<2&&s.Followup>=4){position.x=FollowupWorld.SchoolX+(position.x-FollowupWorld.SchoolX)*FollowupWorld.SchoolScale;position.z*=FollowupWorld.SchoolScale;if(s.Followup>=6)position=s.Followup==6?followWorld.Locker+Vector3.back*1.4f:followWorld.Yard+Vector3.back*5;}
 bool compatible=s.SchoolLayout==4&&s.SchoolFixtures!=null&&s.SchoolFixtures.Length==followWorld.Fixtures.Count;
 if(compatible){
     PlaceFollowPlayer(position,s.Yaw);
     followWorld.RestoreFixtureStates(s.SchoolFixtures);
     if(followup==5&&s.SchoolHidden&&s.SchoolHideFixture<=-2){int index=followWorld.ShelterNear(position);if(index>=0)SetCampusCover(index);}
     if(s.SchoolHidden&&s.SchoolHideFixture>=0&&s.SchoolHideFixture<followWorld.Fixtures.Count){
         schoolHidden=true;schoolHideFixture=s.SchoolHideFixture;LoseCampusTrail();
     }
 }else{
     followWorld.ResetFixtures();
     schoolHidden=false;schoolHideFixture=-1;
     if(followup==5)schoolGrace=6;
 }
 if(followup==5){
    BuildSchoolKeys(false);RestoreCampusLoot(s);followWorld.GateOffice(SchoolCount==5);
    if(followWorld.InsideStaff(player.transform.position,3.65f)){
        schoolHidden=false;schoolHideFixture=-1;
        if(SchoolCount==5){followWorld.SetDoor(followWorld.StaffDoor,true);EnterStaffRoom(player.transform.position);}
        else PlaceFollowPlayer(FollowupWorld.P(-16,0,2.6f),0);
    }
 }}
 void StopFollowMotion(){
    walkingVelocity=measuredVelocity=Vector3.zero;
    fallSpeed=eyeYVelocity=gaitSpeed=stride=0;
    if(playerSteps)playerSteps.Stop();
 }
 void PlaceFollowPlayer(Vector3 p,float heading){player.enabled=false;player.transform.SetPositionAndRotation(p,Quaternion.Euler(0,heading,0));player.enabled=true;yaw=aimYaw=heading;pitch=aimPitch=0;StopFollowMotion();eyeY=p.y+1.52f;Physics.SyncTransforms();}
 void BeginFollowup(int stage,bool restoring=false){currentShadow=null;ClearCampusPursuit();mother.Consultation(false);if(otherOfficer!=null)otherOfficer.Show(false);hud.ClearMessage();followup=stage;StopFollowMotion();followBeat=0;followSpoken="";followDelay=.5f;hud.ClearLandmarks();voice.Stop();journalOpen=false;hud.StoryDocument(null);hud.Sketch(false,player.transform.position,routeUses);ResetEchoes();keyRun?.Active(false);hud.Keys(0,false,0);hud.ReturnPlan(false,-1,-1,false,cans,0);ResetPressure();if(followWorld==null)followWorld=new FollowupWorld();storySet.Show("");Daylight.Set(stage<=3?new Color(.28f,.31f,.37f):new Color(.38f,.42f,.48f));CityDistrict.Activate(-1);if(cover!=null)ExitCover();mother.Mutation(0);mother.Show(false);minjae.Show(false);zone=Zone.AcademyHall;mode=Mode.Watching;firstExit=false;currentBuilding=-1;schoolHidden=false;schoolHideFixture=-1;lessonSeated=false;rearEscaped=true;
 if(stage<=3){followWorld.Uncle.Root.SetParent(followWorld.House.transform,true);followWorld.Uncle.Pose(new Vector3(FollowupWorld.HouseX+.42f,0,2.68f),new Vector3(.48f,0,-1),0);followWorld.Uncle.Show(true);}followWorld.Show(stage<=3,stage>=4);followWorld.PhoneModel.gameObject.SetActive(stage<=2);if(stage==1)PlaceFollowPlayer(new Vector3(FollowupWorld.HouseX,0,0),20);if(stage==2){storyPhone=false;PlaceFollowPlayer(new Vector3(FollowupWorld.HouseX,0,1),0);}if(stage==3&&restoring)PlaceFollowPlayer(new Vector3(FollowupWorld.HouseX,0,1),-30);if(stage==4){mother.Nightmare(0);newPhone=true;storyPhone=false;RefreshStoryItems();PlaceFollowPlayer(followWorld.StudySeat,-90);pitch=aimPitch=16;eyeY=followWorld.StudySeat.y+1.12f;}
 if(stage==5){schoolSoundTime=0;if(!restoring){StarterKit(true);signalBlock=0;airJumpUsed=false;followWorld.ResetFixtures();speedBoost=jumpBoost=quietBuff=revealBuff=0;}storyPhone=false;RefreshStoryItems();if(!restoring){schoolMask=0;BuildSchoolKeys(true);}schoolGrace=5;schoolSearch=0;detourCooldown=0;schoolSeen=followWorld.Seat;schoolPath.Clear();schoolPathTime=0;schoolPathIndex=0;mother.Pose(FollowupWorld.P(-10,3,0),Vector3.left,0);mother.Show(true);if(!restoring)cans=3;PlaceFollowPlayer(followWorld.Seat,-140);SyncShadows();StartObserver();}
 if(stage==6){speedBoost=jumpBoost=quietBuff=revealBuff=0;noticeTime=0;followWorld.GateOffice(false);storyPhone=true;PlaceFollowPlayer(followWorld.Locker+Vector3.back*1.4f,0);mother.Show(false);foreach(var key in schoolKeys)key.SetActive(false);}
 if(followWorld.PoliceCar!=null)followWorld.PoliceCar.gameObject.SetActive(stage>=7);if(stage==7){followWorld.Teacher.Pose(followWorld.Yard+Vector3.left*2,Vector3.right,0);followWorld.Uncle.Root.SetParent(followWorld.School.transform,true);followWorld.Uncle.Pose(followWorld.Yard+Vector3.right*2,Vector3.left,0);followWorld.Uncle.Show(true);followWorld.Officer.Show(true);mother.Pose(followWorld.Yard+Vector3.forward*2,Vector3.back,0);mother.Show(true);PlaceFollowPlayer(followWorld.Yard+Vector3.back*5,0);}
 if(stage==8){PlaceFollowPlayer(followWorld.Yard+new Vector3(3,0,-4),0);}
 FollowupLabelVisibility(true);RefreshStoryItems();if(!restoring)SaveGame();hud.Transition(); }
 bool FollowupFrame(float dt){if(followup<=0)return false;if(Input.GetKeyDown(KeyCode.R)&&followup==5){RetrySchool();return true;}followDelay=Mathf.Max(0,followDelay-dt);schoolGrace=Mathf.Max(0,schoolGrace-dt);UpdateLook(dt);voice.Tick();followWorld.TickFixtures(dt);bool interact=WatchPrefs.Down(0)&&followDelay<=0;
 if(journalOpen){hud.StoryDocument("도윤의 수첩\n\n"+(followup>=4?"수요일 · 학교\n중앙과 양쪽 끝 계단은 네 층을 연결한다.\n학교 열쇠 5개 → 1층 교무실 문 열기 → 휴대폰 회수 → 삼촌에게 전화\n운동장 상공의 감시자가 15초마다 추격자에게 내 위치를 보낸다. 숨으면 전송을 피할 수 있다. 복도 사물함과 청소도구함, 체육관과 운동장 비품함은 E로 숨고 나온다.\n"+SchoolNotes():"화요일 밤 · 삼촌 집\n새 휴대폰을 받고 쉬자.\n위험하면 삼촌과 선생님께 먼저 도움을 요청하자.")+"\n\nJ 닫기");hud.Indoor(followup>=4?"은하중학교":"삼촌 집","도윤의 수첩","J 닫기","", "",pitch,0,0,dt);RenderView(dt);return true;}hud.StoryDocument(null);
 if(followup==2||followup==3){MovePlayer(dt,false);var target=followup==2?followWorld.PhonePoint:followWorld.Bed;bool near=Vector3.Distance(player.transform.position,target)<2;hud.ClearLandmarks();hud.IndoorHint(eyes,followup==2?"새 휴대폰":"침대",target+Vector3.up);hud.Indoor("화요일 밤 · 삼촌 집",followup==2?"식탁에서 새 휴대폰 받기":"삼촌 집에서 잠들기",near?"E "+(followup==2?"새 휴대폰 받기":"잠들기"):"가까이 다가가기","J 수첩", "",pitch,gaitSpeed,stride,dt);if(interact&&near){if(followup==2){TakeNewPhone();}else BeginFollowup(4);} }
 else if(followup==5){SchoolHuntFrame(dt,interact);}
 else {var lines=FollowLines[followup];followBeat=Mathf.Clamp(followBeat,0,lines.Length-1);string caption=lines[followBeat];if(caption!=followSpoken){followSpoken=caption;FollowShot();voice.Stop();Transform at=caption.StartsWith("삼촌")&&followup!=6?followWorld.Uncle.Root:caption.StartsWith("경찰관")?followWorld.Officer.Root:caption.StartsWith("서진")?mother.Root:caption.StartsWith("담임")?followWorld.Teacher.Root:caption.StartsWith("민재")?followWorld.Friend.Root:caption.StartsWith("아이 1")?followWorld.People[followWorld.People.Count-2].Root:caption.StartsWith("아이 2")?followWorld.People[followWorld.People.Count-1].Root:null;voice.Play(caption,at,.4f);}hud.Indoor(followup<=3?"화요일 밤 · 삼촌 집":followup==4?"수요일 아침 · 4층 교실":followup==6?"교무실 · 삼촌에게 전화":followup==7?"학교 현관 · 도움 요청":followBeat==5?"수요일 오후 · 교무실":"운동장 · 마지막 목격자",followup==4?"수업 듣기":followup==6?"삼촌에게 상황 설명하기":"이야기 계속하기","E 다음 대화","J 수첩",caption,pitch,0,0,dt);if(followup==8&&followBeat<5)Escort(dt);if(interact)AdvanceFollowupDialogue();}

 followWorld.Teacher.Speech(voice.Expression(followWorld.Teacher.Root));followWorld.Teacher.Animate();followWorld.Friend.Speech(voice.Expression(followWorld.Friend.Root));followWorld.Friend.Animate();followWorld.Uncle.Speech(voice.Expression(followWorld.Uncle.Root));followWorld.Uncle.Animate();followWorld.Officer.Speech(voice.Expression(followWorld.Officer.Root));followWorld.Officer.Animate();mother.Speech(voice.Expression(mother.Root));mother.Animate();foreach(var a in followWorld.People){if(!a.Root.gameObject.activeInHierarchy)continue;a.Speech(voice.Expression(a.Root));a.Animate();}RenderView(dt);return true; }
 void AdvanceFollowupDialogue(){if(followup<=0||followup>=FollowLines.Length||FollowLines[followup]==null)return;followBeat++;followSpoken="";followDelay=.32f;if(followBeat<FollowLines[followup].Length)return;if(followup==1)BeginFollowup(2);else if(followup==4)BeginFollowup(5);else if(followup==6)BeginFollowup(7);else if(followup==7)BeginFollowup(8);else{WatchPrefs.Earn(32);followup=0;storyStage=StoryStage.Finished;mode=Mode.Ending;voice.Stop();LockMouse(false);hud.End("헬맘","도윤은 선생님과 삼촌 옆에서 자신의 말을 끝까지 했다.\n누군가 대신 고른 대답이 아니었다.\n\n이야기 끝 · R 처음부터\n\n제작  breadhun0814    /    Unity · Sound · Poly Haven · Mint");}}
 void CollectSchoolKeys(Vector3 p){for(int i=0;i<schoolKeys.Count;i++){if((schoolMask&(1<<i))!=0)continue;var key=schoolKeys[i];if(Vector3.Distance(p+Vector3.up*.7f,key.transform.position)<.9f&&!Physics.Linecast(p+Vector3.up,key.transform.position,1<<8)){schoolMask|=1<<i;key.SetActive(false);schoolGrace=Mathf.Max(schoolGrace,2);SchoolEvent(SchoolCount);SyncShadows();SaveGame();}}}

 void TakeNewPhone(){newPhone=storyPhone=true;trackingTime=0;Announce("새 휴대폰을 받았다. 가족 위치 공유와 연결되지 않았다.",4);BeginFollowup(3);}
 string SchoolNotes(){if(schoolSites==null||followWorld==null)return "";string result="\n열쇠를 찾을 장소\n";for(int i=0;i<5;i++){int site=schoolSites[i];if(site<0||site>=followWorld.RoomNames.Count)continue;result+=((schoolMask&(1<<i))!=0?"✓ ":"□ ")+(followWorld.RoomNames[site].Contains("층 ")?"":(Mathf.RoundToInt(followWorld.KeyCandidates[site].y/FollowupWorld.FloorHeight)+1)+"층 ")+followWorld.RoomNames[site]+"\n";}return result;}
 void BuildSchoolKeys(bool reroll){bool valid=schoolSites!=null&&schoolSites.Length==5&&Array.TrueForAll(schoolSites,index=>index>=0&&index<followWorld.KeyCandidates.Count&&!followWorld.StaffSite(index))&&new HashSet<int>(schoolSites).Count==5;
 if(reroll||!valid){var old=valid?schoolSites:null;schoolSites=new int[5];for(int f=0;f<4;f++){var candidates=new List<int>();for(int i=0;i<followWorld.KeyCandidates.Count;i++)if(Mathf.RoundToInt(followWorld.KeyCandidates[i].y/FollowupWorld.FloorHeight)==f&&!followWorld.StaffSite(i)&&Vector3.Distance(followWorld.KeyCandidates[i],followWorld.Seat)>4&&(old==null||Array.IndexOf(old,i)<0))candidates.Add(i);schoolSites[f]=candidates[UnityEngine.Random.Range(0,candidates.Count)];}var extras=new List<int>();for(int i=0;i<followWorld.KeyCandidates.Count;i++)if(Array.IndexOf(schoolSites,i,0,4)<0&&!followWorld.StaffSite(i)&&Vector3.Distance(followWorld.KeyCandidates[i],followWorld.Seat)>4&&(old==null||Array.IndexOf(old,i)<0))extras.Add(i);schoolSites[4]=extras[UnityEngine.Random.Range(0,extras.Count)];}
 if(reroll)ScatterLoot();
 if(schoolKeys.Count==5&&schoolKeys.TrueForAll(k=>k!=null)){
    for(int i=0;i<5;i++){schoolKeys[i].transform.position=followWorld.KeyCandidates[schoolSites[i]]+Vector3.up*.7f;schoolKeys[i].SetActive((schoolMask&(1<<i))==0);}
    return;
 }
 foreach(var oldKey in schoolKeys)if(oldKey)Destroy(oldKey);schoolKeys.Clear();
 for(int i=0;i<5;i++){var key=new GameObject("학교 열쇠 "+(i+1));key.transform.SetParent(followWorld.School.transform,true);key.transform.position=followWorld.KeyCandidates[schoolSites[i]]+Vector3.up*.7f;var previous=District.BuildParent;District.BuildParent=key.transform;Color gold=new Color(.98f,.68f,.13f);try{
   for(int ring=0;ring<16;ring++){float a=ring*Mathf.PI*2/16,b=(ring+1)*Mathf.PI*2/16;DetailModels.Tube("열쇠 고리",key.transform.position+new Vector3(Mathf.Cos(a)*.09f,.12f+Mathf.Sin(a)*.09f,0),key.transform.position+new Vector3(Mathf.Cos(b)*.09f,.12f+Mathf.Sin(b)*.09f,0),.022f,gold,false);}
   DetailModels.Tube("열쇠 몸통",key.transform.position+Vector3.up*.03f,key.transform.position+Vector3.down*.16f,.028f,gold,false);
   District.Box("열쇠 이빨",key.transform.position+new Vector3(.035f,-.13f,0),new Vector3(.07f,.025f,.025f),gold);District.Box("열쇠 이빨",key.transform.position+new Vector3(.025f,-.075f,0),new Vector3(.05f,.025f,.025f),gold);
}finally{District.BuildParent=previous;}foreach(var col in key.GetComponentsInChildren<Collider>())Destroy(col);var glow=key.AddComponent<Light>();glow.type=LightType.Point;glow.range=1.8f;glow.intensity=.45f;glow.color=new Color(1,.7f,.25f);var label=new GameObject("학교 열쇠 표식",typeof(TextMesh));label.transform.SetParent(key.transform,false);label.transform.localPosition=Vector3.up*.4f;var text=label.GetComponent<TextMesh>();text.text="열쇠";text.font=District.KoreanFont;text.fontSize=40;text.characterSize=.015f;text.anchor=TextAnchor.MiddleCenter;text.color=new Color(1,.8f,.43f);label.GetComponent<Renderer>().sharedMaterial=District.WorldText;key.SetActive((schoolMask&(1<<i))==0);schoolKeys.Add(key);} }
 int SchoolCount {get{int n=0;for(int i=0;i<5;i++)if((schoolMask&(1<<i))!=0)n++;return n;}}
 void RetrySchool(){schoolMask=0;schoolAttempt++;BeginFollowup(5);Announce("학교 추격 재시작 · 열쇠 위치가 바뀌었다. 대화 없이 바로 움직일 수 있다.",4);}
 void SchoolHuntFrame(float dt,bool interact){hud.ClearLandmarks();PackInput();quietBuff=Mathf.Max(0,quietBuff-dt);revealBuff=Mathf.Max(0,revealBuff-dt);playerSteps.volume=PauseMenu.EffectsVolume*(quietBuff>0?.12f:1);speedBoost=Mathf.Max(0,speedBoost-dt);jumpBoost=Mathf.Max(0,jumpBoost-dt);noticeTime=Mathf.Max(0,noticeTime-dt);if(!schoolHidden)MovePlayer(dt,SprintKey);else WindStep(dt,false,0);Vector3 p=player.transform.position;int floor=Mathf.Clamp(Mathf.RoundToInt(p.y/FollowupWorld.FloorHeight)+1,1,4);if(p.y< -3){RetrySchool();return;}foreach(var key in schoolKeys)if(key.activeSelf){key.transform.Rotate(0,dt*45,0);var label=key.GetComponentInChildren<TextMesh>(true);if(label!=null){label.gameObject.SetActive(Vector3.Distance(player.transform.position,key.transform.position)<8);label.transform.rotation=Quaternion.LookRotation(label.transform.position-eyes.transform.position);}}if(EnterStaffRoom(p))return;CollectSchoolKeys(p);if(!schoolHidden)PickupCampus(p);

 int shelter=followWorld.ShelterNear(p);
 var fixture=followWorld.NearestFixture(p);
 string prompt=CabinetIndex>=0?"E "+followWorld.CoverName(CabinetIndex)+"에서 나가기":schoolHidden?(schoolHideFixture>=0?"E 칸 잠금 해제":"E 숨기 해제"):fixture==followWorld.StaffDoor&&SchoolCount<5?"교무실 잠김 · 열쇠 "+SchoolCount+" / 5":fixture!=null?"E "+fixture.Label+(fixture.Kind==SchoolFixtureKind.Door?(fixture.On?" 닫기":" 열기"):""):shelter>=0?"E "+followWorld.CoverName(shelter)+" 숨기":"J 학교 수첩 · 7 선택 · F 캔 던지기";
 if(interact){if(schoolHidden){if(schoolHideFixture>=0&&schoolHideFixture<followWorld.Fixtures.Count)UseSchoolFixture(followWorld.Fixtures[schoolHideFixture],p);else SetCampusCover(-1);}else if(fixture!=null){UseSchoolFixture(fixture,p);}else if(shelter>=0)SetCampusCover(shelter);}
 if(TossKey&&cans>0&&!schoolHidden){Vector3 target=p+Quaternion.Euler(0,yaw,0)*Vector3.forward*7;if(Physics.Raycast(target+Vector3.up*1.5f,Vector3.down,out var hit,3,1<<9)&&Mathf.Abs(hit.point.y-p.y)<.5f){cans--;usedFlash=.4f;schoolSound=hit.point;schoolSoundTime=7;schoolSearch=0;schoolPathTime=0;schoolPath.Clear();AudioSource.PlayClipAtPoint(CanSound(),hit.point,PauseMenu.EffectsVolume);}}
 SchoolScan(p);RunCampusPursuit(dt,p);if(followup!=5)return;hud.Keys(SchoolCount,true,0);hud.Pursuers(1+visibleShadows);hud.KeyNotes(null);hud.Indoor("은하중학교 "+floor+"층",SchoolCount<5?"학교 열쇠 "+SchoolCount+" / 5 · 네 층의 교실과 특별실 탐색":"1층 교무실 문을 E로 열고 안으로 들어가자",prompt,schoolHidden?"은신 중 · 위치 전송 차단":"상공 감시 · 위치 전송 "+Mathf.CeilToInt(reportTimer)+"초 · 캔 "+cans,noticeTime>0?notice:schoolGrace>1?"15초마다 위치가 전송된다. 전송 전에 숨자.":"",pitch,gaitSpeed,stride,dt);hud.Hiding(schoolHidden?(schoolHideFixture>=0?"잠긴 화장실 칸":followWorld.CoverName(-schoolHideFixture-2)):null,true,Vector3.Distance(mother.Root.position,p),dt,true);if(SchoolCount==5){hud.ClearLandmarks();hud.IndoorHint(eyes,"1층 교무실 입구",followWorld.StaffDoor.At+Vector3.up*1.7f);} }
 void SchoolEvent(int n){string[] events={"복도 방송이 끊기더니 엄마 목소리가 들린다. ‘도윤아, 어디야?’","위층에서 의자가 끌리는 소리가 난다. 계단 양쪽을 확인하자.","멀리 문이 세 번 두드려진다. 회전날개 소리가 가까워진다.","형광등이 잠깐 꺼졌다 켜진다. 엄마가 복도에서 이름을 부른다.","다 모았다. 이제 1층 교무실 문을 열 수 있어."};Announce(events[n-1],4);AudioSource.PlayClipAtPoint(n%2==0?chalk:carDoor,player.transform.position+Vector3.forward*4,.7f*PauseMenu.EffectsVolume);if(n==4)StartCoroutine(FlickerWarning());}
 void NavigateSchool(float dt,Vector3 target,bool sees,float ceiling){var hunter=currentShadow?.actor??mother;Vector3 old=hunter.Root.position;hunter.SchoolStride(0,dt);
 if(sees){schoolSeen=target;schoolSearch=0;schoolSoundTime=0;}else schoolSearch+=dt;if(currentShadow==null)schoolSoundTime=Mathf.Max(0,schoolSoundTime-dt);RelayView(sees,target);Vector3 goal=schoolSoundTime>0&&!sees?schoolSound:schoolSeen;
 if(currentShadow==null)sprintNoise-=dt;
 if(!sees&&!schoolHidden&&quietBuff<=0&&schoolSoundTime<=0&&gaitSpeed>5&&sprintNoise<=0&&Mathf.Abs(old.y-target.y)<2&&Vector3.Distance(old,target)<13){
   sprintNoise=3;schoolSeen=target;schoolSearch=0;schoolPathTime=0;schoolPath.Clear();goal=target;Tip("엄마가 달리는 발소리를 들었다",1.8f);
 }
 if(!sees&&schoolSoundTime<=0&&schoolSearch>8&&Vector3.Distance(old,schoolSeen)<2){schoolSeen=goal=followWorld.Nodes[UnityEngine.Random.Range(0,followWorld.Nodes.Count)];schoolSearch=0;}
 detourCooldown-=dt;schoolPathTime-=dt;
 goal=FollowupWorld.PursuitGround(goal);
 // Avoid driving the player's capsule into furniture during the pickup grace period.
 Vector3 spread=target;
 bool takePosition=sees&&FieldApproach(old,target,out spread);
 if(sees&&!takePosition&&schoolGrace>0&&(old-target).sqrMagnitude<.795f*.795f){
    schoolPathTime=0;schoolPath.Clear();Brain.heading=Vector3.zero;
    return;
 }
 if(!takePosition&&IndoorGlide(hunter,goal,dt,sees,ceiling))return;
 if(takePosition){
    schoolPath.Clear();schoolPath.Add(spread);schoolPathGoal=spread;schoolPathIndex=0;schoolPathTime=0;
 }else if(schoolPathTime<=0&&(schoolPath.Count==0||schoolPathIndex>=schoolPath.Count||Vector3.Distance(goal,schoolPathGoal)>.85f)){schoolPathGoal=goal;schoolPath=followWorld.Path(old,goal);schoolPathIndex=0;schoolPathTime=.24f;while(schoolPathIndex<schoolPath.Count&&Vector3.Distance(old,schoolPath[schoolPathIndex])<.4f)schoolPathIndex++;}
 if(schoolPathIndex<schoolPath.Count){Vector3 at=schoolPath[schoolPathIndex];
 // Graph stair nodes are 0.3 m apart vertically. Reject a stale goal on a different storey.
 if(Mathf.Abs(at.y-old.y)>.81f){
#if HELMOM_QA
    if(schoolPathTime>0)Debug.Log("STALE STEP "+old+" toward "+at+" goal "+goal+" index "+schoolPathIndex+" count "+schoolPath.Count);
#endif
    schoolPath.Clear();schoolPathTime=0;schoolSeen=followWorld.Nodes[followWorld.Nearest(goal)];return;
 }
 float advance=dt*(sees?(4.55f+.19f*SchoolCount)*PursuitMultiplier:schoolSoundTime>0?4.25f:3.86f);
 if(sees&&!takePosition&&schoolGrace>0)advance=Mathf.Min(advance,Vector3.Distance(old,target)-.74f);
 Vector3 next=Vector3.MoveTowards(old,at,advance);Vector3 d=next-old;if(d.sqrMagnitude>0&&QueueForPassage(old,d,dt)){}else if(d.sqrMagnitude>0&&!Physics.CapsuleCast(old+Vector3.up*.32f,old+Vector3.up*1.3f,.27f,d.normalized,out _,d.magnitude,1<<8)){hunter.Pose(next,new Vector3(d.x,0,d.z),1);hunter.SchoolStride(d.magnitude,dt);if(Vector3.Distance(next,at)<.18f)schoolPathIndex++;}else{if(!followWorld.OpenBlockingDoor(old,at)&&!schoolHidden){
    bool direct=Mathf.Abs(old.y-goal.y)<.2f&&Vector3.Distance(old,goal)<12;
    if(!TryDetour(old,direct?goal:at,direct)&&detourCooldown<=0){schoolPath.Clear();schoolPathTime=0;}
 }}}
 }
}
}
