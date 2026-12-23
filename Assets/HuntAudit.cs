#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.IO;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator HuntAudit(){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-teaser")>=0){yield return Teaser();Application.Quit();yield break;}
        string dir=Path.Combine(Application.dataPath,"..","Preview");
        Directory.CreateDirectory(dir);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-decision-audit")>=0){
            if(returnToTitle){
                InitializeTitle();yield return null;
                Debug.Log("DECISION menu="+titleOpen);Application.Quit();yield break;
            }
            ChangeStory(StoryStage.Decision);ChooseStory(3);
            Debug.Log("DECISION ignored="+storyStage);
            ChooseStory(1);
            for(int i=0;i<20&&storyStage==StoryStage.ReturnEnding;i++)AdvanceStory();
            hud.AdvanceTransition(1);yield return Shot("BadChoice");
            Debug.Log("DECISION bad="+badEnding);
            AnswerBadEnding(true);hud.AdvanceTransition(1);yield return Shot("SnackRetry");
            Debug.Log("DECISION yes="+storyStage+" zone="+zone+" mode="+mode);
            ChooseStory(2);Debug.Log("DECISION phone="+storyStage);
            ChangeStory(StoryStage.Decision);ChooseStory(1);
            for(int i=0;i<20&&storyStage==StoryStage.ReturnEnding;i++)AdvanceStory();
            AnswerBadEnding(false);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-revised")>=0){
            QualitySettings.vSyncCount=0;Application.targetFrameRate=30;
            int heard=0;
            foreach(var row in ScenarioMedia.Lines()){
                var parts=row.Split('\t');
                if(voice.Play(parts[1]+"  "+parts[2],null,.3f)>0)heard++;
                else Debug.LogError("VOICE FAIL "+parts[0]);
                voice.Stop();
            }
            Debug.Log("VOICE READY "+heard);
            foreach(int choice in new[]{1,2}){
                ChangeStory(StoryStage.Decision);ChooseStory(choice);
                Debug.Log("BRANCH "+choice+" "+storyStage);
            }
            foreach(var pair in new (StoryStage stage,int[] beats)[]{
                (StoryStage.School,new[]{0,1,2,3,8}),(StoryStage.CarRide,new[]{0,1,8,9,10}),
                (StoryStage.Home,new[]{0,1,2,4}),(StoryStage.WalkTalk,new[]{1}),
                (StoryStage.Briefing,new[]{2}),(StoryStage.DeskTalk,new[]{3,9,11}),
                (StoryStage.PhoneLeave,new[]{0,1}),(StoryStage.Confront,new[]{1}),
                (StoryStage.Reunion,new[]{0,8}),(StoryStage.Decision,new[]{0}),
                (StoryStage.ReturnEnding,new[]{2,3}),(StoryStage.UncleEnding,new[]{0,6}),

            }){
                if(pair.stage==StoryStage.WalkTalk)ChangeStory(StoryStage.Walk);
                ChangeStory(pair.stage);storyInjured=true;hud.AdvanceTransition(1);
                foreach(int n in pair.beats){
                    storyBeat=n;storyLineStarted=false;storySpoken="";
                    if(pair.stage==StoryStage.Home)Go(Zone.AcademyHall,storySet.ActionPoint("home",n),n==0?-4:n==1?0:n==2?0:180);
                    yield return Shot("Edit"+pair.stage+n);
                    Debug.Log("EDIT "+pair.stage+" "+n+" "+eyes.transform.position);
                }
            }
            foreach(int i in new[]{1,4,6,7,8}){
                BeginFollowup(i);hud.AdvanceTransition(1);yield return Shot("EditFollow"+i);
                if(i==4||i==6||i==8){
                    followBeat=i==4?8:i==6?4:5;yield return Shot("EditFinal"+i);
                }
            }
            AdvanceFollowupDialogue();Debug.Log("EDIT COMPLETE "+mode);Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-runfilm")>=0){
            yield return RunFilm();Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-pace")>=0){
            yield return PaceAudit(Shot);Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-friend")>=0){
            ChangeStory(StoryStage.School);yield return Shot("SeatMate");
            ChangeStory(StoryStage.Walk);
            yield return Shot("WalkStart");
            yield return Shot("WalkWide",new Vector3(3.63f,.36f,16.45f),158,11);
            yield return Shot("WalkExit",new Vector3(3.96f,.334f,10.54f),20,9);
            var mark=minjae.Root.position;
            Go(Zone.Street,mark+new Vector3(-.529f,.051f,1.274f),157);
            yield return Shot("WalkMeet");
            Debug.Log("WAITING "+mark+" size "+minjae.Root.GetComponent<CapsuleCollider>().height+" facing "+minjae.Root.forward);
            ReachStoryTarget();
            yield return Shot("WalkLine");
            yield return Shot("WalkLook",mark+new Vector3(-.313f,1.399f,1.206f),165,7);
            yield return Shot("WalkSide",mark+new Vector3(-1.96f,1.237f,.21f),96,14);
            Debug.Log("TALKING "+minjae.Root.position+" head "+minjae.FaceFocus+" size "+minjae.Root.GetComponent<CapsuleCollider>().height+" facing "+minjae.Root.forward);
            ChangeStory(StoryStage.AcademyApproach);
            yield return Shot("WalkAfter");
            Debug.Log("FRIEND COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-facades")>=0){
            ChangeStory(StoryStage.Confront);enabled=false;
            foreach(int id in new[]{19,20,21,4,5,6,7,8,9,18}){
                var entry=CityDistrict.Buildings[id].Entrance;
                var viewPoint=entry+new Vector3(0,1.58f,-3.348f);
                Go(Zone.Street,entry-Vector3.forward*3.241f,0);
                yield return Shot("Facade"+id,viewPoint,0,1);
                yield return Shot("Exhibit"+id,viewPoint+new Vector3(-3.89f,-.09f,2.069f),18,6);
                yield return Shot("Outer"+id,viewPoint+new Vector3(4.24f,.052f,1.481f),-43,1);
            }
            Debug.Log("FACADE COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-panel")>=0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-paving")>=0){
            yield return DoorRun();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-contact")>=0){
            yield return SeatAudit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-interiorfilm")>=0){
            yield return InteriorFilm();yield break;
        }
        void Check(bool ok,string check){Debug.Log((ok?"PASS ":"FAIL ")+check);}
        IEnumerator Shot(string name,Vector3? at=null,float heading=0,float tilt=0){
            for(int i=0;i<15;i++)yield return null;
            if(!Application.isBatchMode)yield return new WaitForEndOfFrame();
            var body=player.transform.Find("도윤의 1인칭 입체 몸체");
            if(at.HasValue&&body!=null&&!name.StartsWith("Lap"))body.gameObject.SetActive(false);
            var prev=eyes.transform.position;var rotation=eyes.transform.rotation;
            if(at.HasValue)eyes.transform.SetPositionAndRotation(at.Value,Quaternion.Euler(tilt,heading,0));
            var canvases=FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var changed=new System.Collections.Generic.List<Canvas>();
            var rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
            var old=RenderTexture.active;
            eyes.targetTexture=rt;
            foreach(var c in canvases)if(c.isRootCanvas&&c.renderMode==RenderMode.ScreenSpaceOverlay){
                if(at.HasValue){c.enabled=false;changed.Add(c);continue;}
                c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=eyes;c.planeDistance=.08f;changed.Add(c);
            }
            Canvas.ForceUpdateCanvases();eyes.Render();RenderTexture.active=rt;
            var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            texture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);texture.Apply();
            File.WriteAllBytes(Path.Combine(dir,name+".png"),texture.EncodeToPNG());
            Destroy(texture);
            if(at.HasValue&&body!=null)body.gameObject.SetActive(true);
            eyes.transform.SetPositionAndRotation(prev,rotation);
            foreach(var c in changed){if(at.HasValue)c.enabled=true;else{c.renderMode=RenderMode.ScreenSpaceOverlay;c.worldCamera=null;}}
            eyes.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-thresholds")>=0){
            ChangeStory(StoryStage.Confront);enabled=false;
            foreach(int site in new[]{-1,-2,-3,0,1,4,5,7,10,13,15,16,17,18,19,20,21}){
                currentBuilding=site<0?0:site;
                var at=site==-1?Interiors.HallExit:site==-2?Interiors.SnackExit:site==-3?new Vector3(168.4f,.03f,-2.96f):CityDistrict.Buildings[site].Inside;
                Go(site==-1?Zone.AcademyHall:site==-2?Zone.SnackShop:site==-3?Zone.AcademyHall:Zone.CityInterior,at,180);
                for(int i=0;i<28;i++)yield return null;
                var eye=at+Vector3.up*1.487f;
                yield return Shot("StreetView"+site,eye,180,7);
                if(site==4||site==20)yield return Shot("Board"+site,eye+new Vector3(site==4?-2.648f:-2.267f,0,-.634f),180,0);
                if(site<0||site==4)yield return Shot("SideView"+site,eye+new Vector3(.542f,0,.191f),196,8);
            }
            Debug.Log("THRESHOLDS DONE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-talk")>=0){
            ChangeStory(StoryStage.CarRide);enabled=false;
            for(int k=0;k<3;k++){
                var face=new DialogueVoice.Face(new SpeechTiming.Mouth(k==0?0:k==1?1:.55f,k==2?1:0,k==0?1:0),.7f,0,DialogueVoice.Feeling.Firm,eyes.transform.position,default);
                for(int i=0;i<32;i++){
                    mother.Speech(face);mother.Animate();yield return null;
                }
                var skin=mother.Root.GetComponentInChildren<SkinnedMeshRenderer>();
                var skinMesh=new Mesh();skin.BakeMesh(skinMesh);
                var b=skinMesh.bounds;skinMesh.RecalculateBounds();b=skinMesh.bounds;
                Debug.Log("DRIVER bounds "+b+" jaw "+skin.GetBlendShapeWeight(0)+" round "+skin.GetBlendShapeWeight(1));
                if(k==0){
                    var pts=skinMesh.vertices;
                    for(int i=0;i<12;i++){
                        float u=i/11f,x=Mathf.Lerp(-.183f,.215f,u),y=Mathf.Lerp(1.066f,.583f,u),coatDepth=-1;
                        foreach(var pt in pts)if(Mathf.Abs(pt.x-x)<.024f&&Mathf.Abs(pt.y-y)<.021f&&pt.z<.214f)coatDepth=Mathf.Max(coatDepth,pt.z);
                        Debug.Log("CROSS "+x+" "+y+" "+coatDepth);
                    }
                    for(int i=0;i<2;i++){
                        Vector3 foot=Vector3.up*10;
                        foreach(var pt in pts)if((pt.x>0)==(i==1)&&pt.y<foot.y)foot=pt;
                        Debug.Log("SOLE "+foot.ToString("F3"));
                        Check(Mathf.Abs(foot.y-.129f)<=.007f,"foot mat "+i);
                    }
                    yield return Shot("BelowWheel",new Vector3(1299.44f,.272f,.589f),-104,7);
                    yield return Shot("Heel",new Vector3(1299.412f,.274f,.12f),-65,12);
                    yield return Shot("GripTop",new Vector3(1299.012f,1.422f,.291f),176,76);
                    yield return Shot("GripFront",new Vector3(1298.976f,1.203f,.785f),178,29);
                }
                Check(b.max.y<1.55f&&b.max.y>1.211f,"seated head height");
                foreach(int j in new[]{7,13}){
                    var wrist=skin.transform.InverseTransformPoint(skin.bones[j].position);
                    float reach=Vector3.Distance(wrist,new Vector3(j==7?-.177f:.177f,.963f,.465f));
                    Check(reach<.119f,"grip "+j+" distance "+reach);
                    float nearest=1;
                    foreach(var vtx in skinMesh.vertices){
                        float rad=new Vector2(vtx.x,vtx.y-.953f).magnitude;
                        if((vtx.x<0)==(j==7) && Mathf.Abs(vtx.y-.963f)<.094f)
                            nearest=Mathf.Min(nearest,new Vector2(rad-.18f,vtx.z-.465f).magnitude);
                    }
                    Check(nearest<.024f,"hand surface and rim centre "+j+" distance "+nearest);
                }
                Destroy(skinMesh);
                var focus=skin.bones[4].TransformPoint(0,.032f,.105f);
                Vector3 eye=focus+new Vector3(.302f,.013f,.193f);
                yield return Shot("Talk"+k,eye,-122,0);
                yield return Shot("TalkSeat"+k,new Vector3(1299.94f,1.16f,.123f),-91,11);
            }
            ChangeStory(StoryStage.Home);mother.Animate();
            var body=mother.Root.GetComponentInChildren<SkinnedMeshRenderer>();
            Check(body.bones[0].localPosition.y>.71f,"driver stands after scene");
            Check(body.sharedMesh.blendShapeCount==2,"driving hand shape cleared");
            yield return Shot("KitchenTalk",new Vector3(1249.97f,1.54f,-.071f),-31,8);
            yield return Shot("TVFront",new Vector3(1247.88f,1.19f,-3.498f),5,6);
            yield return Shot("TVBack",new Vector3(1248.66f,1.42f,.555f),211,17);
            Debug.Log("TALK DONE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-porch")>=0){
            ChangeStory(StoryStage.Confront);enabled=false;
            foreach(var site in new[]{0,1,2,3,13,14,15,16,17}){
                var door=CityDistrict.Buildings[site].Entrance;
                float y=site switch {0 or 2 or 16=>90,1 or 3 or 15=>270,17=>180,_=>0};
                var axis=Quaternion.Euler(0,y,0)*Vector3.forward;
                foreach(bool near in new[]{false,true}){
                    var pos=door-axis*(near?1.14f:3.225f);
                    Go(Zone.Street,pos+Vector3.up*.035f,y);
                    for(int k=0;k<55;k++)yield return null;
                    yield return Shot((near?"Lobby":"Block")+site,pos+Vector3.up*1.496f,y,9);
                }
            }
            Debug.Log("PORCH DONE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-doors")>=0){
            ChangeStory(StoryStage.EscapeLesson);
            IEnumerator Pair(string tag,Vector3 foot,int side){
                float y=side>0?0:180;
                Vector3 view=foot+Vector3.up*1.494f;
                Go(Zone.AcademyHall,foot-Vector3.forward*side*3.056f+Vector3.up*.015f,y);
                for(int j=0;j<94;j++)yield return null;
                yield return Shot(tag+"Shut",view-Vector3.forward*side*3.056f,y,7);
                Go(Zone.AcademyHall,foot-Vector3.forward*side*1.393f+Vector3.up*.015f,y);
                for(int j=0;j<45;j++)yield return null;
                yield return Shot(tag+"Open",view-Vector3.forward*side*1.53f,y,13);
            }
            enabled=false;
            yield return Pair("Tutor",new Vector3(103.1f,0,-5.36f),-1);
            yield return Pair("FromHall",new Vector3(112,0,4.89f),1);
            yield return Pair("Hall",new Vector3(114.2f,0,-4.85f),-1);
            yield return Pair("Snack",new Vector3(143.4f,0,-4.01f),-1);
            yield return Pair("AcademyFront",new Vector3(-9,0,-5.025f),1);
            yield return Pair("StoreFront",new Vector3(-37,-1.37f,46.945f),1);
            yield return Pair("FoodFront",new Vector3(7.18f,0,-7.56f),1);
            Debug.Log("DOORS DONE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-seats")>=0){
            ChangeStory(StoryStage.School);
            yield return Shot("FirstSeat");
            yield return Shot("LapSchool",eyes.transform.position+Vector3.forward*.08f,0,76);
            yield return Shot("LapSide",new Vector3(1199.25f,.66f,-1.24f),90,12);
            yield return Shot("PupilSide",new Vector3(1199.12f,.88f,.34f),90,7);
            yield return Shot("PupilBack",new Vector3(1199.33f,1.16f,-.63f),40,18);
            yield return Shot("Friend",new Vector3(1200.61f,1.035f,-1.01f),114,14);
            yield return Shot("FriendHands",new Vector3(1200.957f,.782f,-1.145f),96,5);
            yield return Shot("FriendLap",new Vector3(1201.291f,.653f,-.653f),129,7);
            yield return Shot("FriendFront",new Vector3(1201.563f,1.235f,-.125f),181,22);
            yield return Shot("FrontRow",new Vector3(1199.42f,1.32f,3.83f),178,14);
            ChangeStory(StoryStage.CarRide);
            yield return Shot("Passenger");
            yield return Shot("LapRide",eyes.transform.position+Vector3.forward*.08f,0,73);
            yield return Shot("WheelHands",new Vector3(1299.25f,1.31f,-.15f),-18,33);
            yield return Shot("Driver",new Vector3(1300,1.12f,.03f),-90,12);
            yield return Shot("DriverFeet",new Vector3(1300,1.14f,.01f),-71,40);
            yield return Shot("Dashboard",new Vector3(1300,1.12f,0),-21,9);
            yield return Shot("LookBehind",new Vector3(1299.53f,1.407f,.548f),-3,-4);
            yield return Shot("PassengerMirror",new Vector3(1300.289f,1.154f,.155f),37,11);
            yield return Shot("RearSeat",new Vector3(1300,1.12f,0),177,10);
            ChangeStory(StoryStage.Home);
            yield return Shot("DoyunHome",new Vector3(1250,1.52f,-2),-15,6);
            yield return Shot("BedroomNow",new Vector3(1253,1.58f,-1.15f),180,14);
            yield return Shot("HomeDesk",new Vector3(1251.9f,1.48f,-1.61f),21,20);
            yield return Shot("SketchBook",new Vector3(1252.647f,1.423f,-.469f),0,1);
            yield return Shot("DeskTools",new Vector3(1252.359f,1.333f,-.46f),0,54);
            storySet.Beat("Home",1);
            yield return Shot("Parcel",new Vector3(1252.562f,1.224f,-.487f),4,48);
            yield return Shot("HomeKitchen",new Vector3(1249,1.51f,2.24f),-24,9);
            yield return Shot("HomeDoor",new Vector3(1249,1.5f,1),182,5);
            yield return Shot("KitchenBasin",new Vector3(1248.41f,1.46f,3.73f),0,28);
            yield return Shot("Schedule",new Vector3(1246.15f,1.39f,2.671f),-7,21);
            yield return Shot("Lounge",new Vector3(1249.9f,1.54f,-1.449f),228,17);
            yield return Shot("StudyEntry",new Vector3(1250,1.56f,-1.567f),91,11);
            yield return Shot("KitchenWide",new Vector3(1250.52f,1.525f,.28f),-36,9);
            yield return Shot("Lookout",new Vector3(1251.15f,1.445f,2.372f),28,5);
            yield return Shot("ApartmentView",new Vector3(1251.531f,1.675f,4.115f),4,2);
            yield return Shot("LivingScreen",new Vector3(1247.66f,1.212f,-3.49f),12,3);
            yield return Shot("DeskSide",new Vector3(1253.446f,1.57f,-1.927f),12,10);
            void Walk(float x,float z,int beat=-1){
                var goal=new Vector3(1250f+x,0,z);
                for(int i=0;i<218;i++){
                    var delta=goal-player.transform.position;delta.y=0;
                    if(delta.magnitude<.051f)break;
                    StepMovement(Vector3.ClampMagnitude(delta,.056f),.016f,false);
                }
                var pos=player.transform.position;
                Check(FlatDistance(pos,goal)<.245f,"home waypoint "+goal+" at "+pos);
                if(beat>=0)Check(Near(pos,storySet.ActionPoint("home",beat),1.38f),"home action "+beat);
            }
            Physics.SyncTransforms();
            Walk(.166f,3.044f);Walk(-3.87f,3.035f,0);
            Walk(.166f,3.044f);Walk(.24f,-1.55f);Walk(2.548f,-1.55f,1);
            Walk(.2f,-1.55f);Walk(.2f,2.999f);Walk(2,3.05f,2);
            Walk(.2f,2.999f);Walk(.2f,-1.67f);Walk(-2,-2.123f,4);
            ChangeStory(StoryStage.CarRide);
            yield return Shot("RearView",new Vector3(1299.5f,1.13f,.14f),180,6);
            ChangeStory(StoryStage.EscapeLesson);
            yield return Shot("TutorSeat");
            yield return Shot("LapTutor",eyes.transform.position+Vector3.forward*.08f,0,76);
            yield return Shot("TutorSide",new Vector3(99.26f,1.02f,-2.03f),90,12);
            yield return Shot("TutorRoom",new Vector3(103.6f,1.56f,3.52f),-132,12);
            yield return Shot("TutorFront",new Vector3(100.212f,1.177f,4.159f),180,9);
            yield return Shot("TutorBoy",new Vector3(99.139f,1.166f,2.622f),223,11);
            yield return Shot("TutorGirl",new Vector3(101.547f,1.189f,2.538f),228,12);
            yield return Shot("TutorWindows",new Vector3(101.267f,1.519f,-.645f),60,1);
            yield return Shot("TutorStudy",new Vector3(97.984f,1.571f,1.078f),-90,-6);
            yield return Shot("TutorClock",new Vector3(97.136f,1.53f,3.474f),-14,-13);
            yield return Shot("TutorChair",new Vector3(99.383f,.842f,-2.743f),-53,13);
            yield return Shot("TutorBoard",new Vector3(98.475f,1.512f,2.974f),-18,7);
            yield return Shot("TutorTables",new Vector3(98.445f,1.344f,-3.333f),21,8);
            yield return Shot("TutorDoor",new Vector3(101.7f,1.48f,-3.44f),145,8);
            Debug.Log("SEATS DONE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-academyphoto")>=0){
            yield return AcademyPhoto();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-lightfilm")>=0){
            yield return LightFilm();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-movie")>=0){
            yield return VehicleFilm();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-orbit")>=0){
            enabled=false;InitViewer();
            yield return Shot("ViewerStart");
            foreach(int direction in new[]{0,1}){
                openCar=direction==1;doorDegrees=openCar?58:0;
                for(int angle=0;angle<360;angle+=30){
                    carAzimuth=angle;DrawOrbit();
                    yield return Shot((openCar?"Open":"Closed")+angle);
                    Check(Mathf.Abs(Vector3.Distance(eyes.transform.position,sedan.position+new Vector3(openCar?.164f:0,.747f,0))-3.61f)<.01f,"orbit "+angle+" open "+openCar);
                }
            }
            evening=true;BlueHour.Tick(eyes,true,5,10);
            carAzimuth=39;DrawOrbit();yield return Shot("NightView");
            openCar=false;doorDegrees=0;carAzimuth=211;DrawOrbit();yield return Shot("NightRear");
            ResetOrbit();BlueHour.Tick(eyes,true,0,10);DrawOrbit();yield return Shot("DayReturn");
            Debug.Log("ORBIT COMPLETE");Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-arrival")>=0){
            enabled=false;ArrivalStart();
            hud.AdvanceTransition(1);
            for(int t=0;t<=156;t++){
                StoryFrame(.02f);
                if(t==4||t==35||t==53||t==71||t==91||t==123||t==150)
                    yield return Shot("Arrival"+t);
                yield return null;
            }
            Check(FlatDistance(mother.Root.position,ArrivalEnd)<.081f&&arrivalClock<0,"mother approached car exit");
            Debug.Log("ARRIVAL COMPLETE");Application.Quit();yield break;
        }
        ChangeStory(StoryStage.Confront);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-rooms")>=0){
            enabled=false;
            yield return Shot("Desk",Interiors.Desk+Vector3.up*1.21f);
            yield return Shot("Hall",Interiors.HallExit+Vector3.up*1.59f,-11,4);
            yield return Shot("Counter",new Vector3(113.054f,1.524f,-2.14f),19,14);
            yield return Shot("StudyDoor",new Vector3(112.95f,1.56f,-2.25f),-73,5);
            yield return Shot("AcademyExit",new Vector3(112.4f,1.56f,3.85f),167,5);
            yield return Shot("SnackShop",Interiors.SnackExit+Vector3.up*1.61f,13,5);
            yield return Shot("Lobby",Interiors.LobbyExit+Vector3.up*1.56f,0,4);
            yield return Shot("Apartment",new Vector3(5.13f,.28f,27.37f),88);
            yield return Shot("CafeFront",new Vector3(35,.176f,59.51f),25,3);
            yield return Shot("BakeryFront",new Vector3(-39,.265f,61.65f),35,-4);
            yield return Shot("Rooftops",new Vector3(1,9,33),-2,24);
            yield return Shot("Plaza",new Vector3(-27,.215f,50.1f),6,0);
            yield return Shot("BackStreet",new Vector3(8,.236f,111),-94,1);
            yield return Shot("ParkEntrance",new Vector3(-1.915f,.279f,74.1f),13,3);
            yield return Shot("ParkTables",new Vector3(1.75f,.27f,80.44f),30,9);
            yield return Shot("ParkGym",new Vector3(1.981f,.269f,96.94f),26,6);
            yield return Shot("ParkSlide",new Vector3(-2.081f,.268f,95.6f),-24,6);
            yield return Shot("FrontArch",new Vector3(.111f,.27f,15.51f),2,1);
            yield return Shot("RearArch",new Vector3(.125f,.31f,41.63f),0,2);
            yield return Shot("NorthEnd",new Vector3(-1.987f,.271f,111.654f),12,1);
            yield return Shot("MarketSide",new Vector3(-24.874f,.278f,46.679f),-27,-5);
            yield return Shot("ClinicOutside",new Vector3(25.72f,.266f,69.15f),41,-7);
            yield return Shot("WestShops",new Vector3(-17.54f,.098f,60.19f),-48,1);
            yield return Shot("CitySignpost",new Vector3(.091f,.27f,46.1f),0,0);
            yield return Shot("PlaySouth",new Vector3(-3.4f,.268f,32.76f),-166,3);
            yield return Shot("ClassExit",Interiors.Desk+Vector3.up*1.59f,112,5);
            for(int b=0;b<CityDistrict.Buildings.Length;b++){
                if(b==11||b==12){
                    CityDistrict.Activate(-1);
                    var hallDoor=CityDistrict.Buildings[b].Entrance;
                    yield return Shot("Site"+b,hallDoor+Vector3.up*1.53f+Vector3.right*(b==11?1.16f:-1.16f),b==11?117:-65,6);
                    continue;
                }
                CityDistrict.Activate(b);
                var p=CityDistrict.Buildings[b].Inside;
                yield return Shot("Site"+b,p+Vector3.up*1.55f,0,5);
                if(b==0){
                    for(int j=0;j<3;j++){
                        yield return Shot("Unit"+j,new Vector3(p.x-3.39f,1.56f,-5+j*4.98f),-90,9);
                        yield return Shot("Inside"+j,new Vector3(p.x-5.765f,1.57f,-5+j*4.98f),-44,11);
                    }
                }
                yield return Shot("SiteBack"+b,p+new Vector3(b==4?-.421f:.91f,1.56f,b==4?4.118f:8.3f),b==4?177:187,5);
                yield return Shot("SiteCorner"+b,p+new Vector3(-6.85f,1.57f,.05f),47,1);
            }
            CityDistrict.Activate(-1);
            BeginFollowup(2);yield return Shot("House",new Vector3(FollowupWorld.HouseX,1.57f,-1),0,4);
            yield return Shot("Kitchen",new Vector3(FollowupWorld.HouseX+.51f,1.564f,-2.48f),57,7);
            yield return Shot("Bedroom",new Vector3(FollowupWorld.HouseX-2.23f,1.564f,1.895f),-31,10);
            yield return Shot("Sofa",new Vector3(FollowupWorld.HouseX-.97f,1.59f,-.33f),-129,12);
            BeginFollowup(7);yield return Shot("Yard",followWorld.Yard+new Vector3(-9,1.61f,-7),16,-1);
            yield return Shot("Gym",FollowupWorld.P(58,0,-25)+Vector3.up*1.65f,180,2);
            Debug.Log("ROOM AUDIT COMPLETE");Application.Quit();yield break;
        }
        StarterKit(false);ChangeStory(StoryStage.Pursuit);
        graceTime=60;trackingClock=12;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-belt")>=0){
            hud.AdvanceTransition(1);
            for(int k=0;k<6;k++)Give(k);
            beamLatch=true;
            Announce("도윤   ·   여기서 소리를 내면 엄마가 들을 거야.",12);
            yield return Shot("BeltFull");
            PackCommand(true,0,1,false);
            yield return Shot("BeltOpen");
            Check(jumpBoost==0&&selectedSupply==1,"number selects only");
            PackCommand(false,0,-1,true);Check(jumpBoost>0,"F uses capsule");
            PackCommand(false,0,7,false);Check(selectedSupply==7&&beamLatch,"lamp select");
            PackCommand(false,0,-1,true);Check(!beamLatch,"lamp F off");
            PackCommand(false,1,-1,false);Check(selectedSupply==6,"wheel selects can");
            yield return Shot("BeltUsed");
            ToggleJournal();yield return null;yield return Shot("Atlas");
            ToggleJournal();
            foreach(var bin in District.HidingPlaces){
                if(!IsBin(bin))continue;
                Go(Zone.Street,bin.Entry,0);
                mother.Pose(bin.Entry,Vector3.forward,0);Hide(bin);SendTracking();
                for(int j=0;j<300;j++)MoveMother(bin.Entry,.02f);
                float gap=FlatDistance(mother.Root.position,bin.Entry);
                Check(gap>5&&trackingTime==0&&!SeesPlayer(bin.Entry),"bin "+bin.Name+" gap "+gap);
                ExitCover();
            }
            Debug.Log("BELT COMPLETE");Application.Quit();yield break;
        }
        hud.AdvanceTransition(1);
        Announce("서진  도윤아, 잠깐만. 엄마랑 얘기하고 가.",30);
        PackCommand(true,0,-1,false);
        yield return Shot("HuntOpen");
        Check(bagOpen&&GameObject.Find("도주 가방")!=null,"inventory open");
        PackCommand(true,-1,-1,false);
        Check(!bagOpen&&selectedSupply==2,"closed wheel skips empty");
        trackingClock=2;PackCommand(false,0,-1,true);
        Check(quietBuff==8&&signalBlock==30&&supplies[2]==0,"quick perfect block");
        PackCommand(false,0,0,false);
        Check(speedBoost==0&&selectedSupply==0,"select only");PackCommand(false,0,-1,true);Check(speedBoost==20,"F use");
        Give(0);UseQuick(0);Check(supplies[0]==1,"no double spend");
        Give(3);UseQuick(3);var snapshot=new SavePoint();SaveReturnRun(snapshot);
        cans=0;RestoreReturnRun(snapshot);Check(cans==5,"five cans restored");
        yield return Shot("HuntClosed");
        Check(GameObject.Find("도주 가방")==null,"inventory closed");
        District.DriverDoor(0);
        var holdMotion=enabled;enabled=false;
        var oldKeys=keyRun;
        keyRun=new ChaseKeyRun(null,1);
        var oldEyes=eyes.transform.position;var oldFacing=eyes.transform.rotation;
        var startEcho=new Vector3(-4.1f,.07f,-10);
        eyes.transform.SetPositionAndRotation(new Vector3(-4.1f,1.57f,-6),Quaternion.Euler(4,180,0));
        var dummy=new Echo{actor=District.Mother(startEcho),routes=new PursuitRoutes(),seen=player.transform.position,active=true};
        echoes[0]=dummy;dummy.actor.Pose(startEcho,Vector3.forward,0);
        BlueHour.Tick(eyes,true,4,10);
        yield return Shot("EchoDark",eyes.transform.position,180,4);
        AimBeam(true,true);TickEchoes(.05f,true);
        Check(held==1&&Vector3.Distance(dummy.actor.Root.position,startEcho)<.002f,"beam held echo");
        yield return Shot("EchoBeam",eyes.transform.position,180,4);
        AimBeam(true,false);
        dummy.sound=startEcho+Vector3.forward*2;dummy.lure=1;
        for(int k=0;k<10;k++)TickEchoes(.05f,true);
        Check(Vector3.Distance(dummy.actor.Root.position,startEcho)>.1f,"echo moves after release");
        ResetEchoes();keyRun.Dispose();keyRun=oldKeys;
        yield return Shot("Twilight",new Vector3(-6.28f,1.65f,-12.615f),-32,3);
        yield return Shot("EveningPark",new Vector3(.07f,.195f,30.92f),32,5);
        BlueHour.Tick(eyes,false,0,1);
        eyes.transform.SetPositionAndRotation(oldEyes,oldFacing);
        var carPose=mother.Root.position;var carFacing=mother.Root.forward;
        mother.Pose(new Vector3(-7.284f,0,-8.496f),Vector3.left,0);
        yield return Shot("CarClosed",new Vector3(-5.32f,1.38f,-5.09f),-137,7);
        yield return Shot("CarRear",new Vector3(-10.98f,1.19f,-12.86f),27,7);
        yield return Shot("CarSide",new Vector3(-4.23f,1.16f,-9),-90,5);
        yield return Shot("CarFront",new Vector3(-10.79f,1.17f,-5.274f),154,6);
        District.DriverDoor(58);
        yield return Shot("Sedan",new Vector3(-6.7f,1.53f,-5.62f),-146,10);
        mother.Pose(carPose,carFacing,0);enabled=holdMotion;
        yield return Shot("Road",new Vector3(-5,1.68f,-6),196,0);
        yield return Shot("Academy",new Vector3(-6.28f,1.65f,-12.615f),-32,3);
        yield return Shot("Pavement",new Vector3(-11.16f,1.52f,-6.027f),106,12);
        yield return Shot("Alley",new Vector3(-5.51f,1.641f,-3.651f),0,5);
        yield return Shot("SchoolStreet",new Vector3(34,.205f,20),16,0);
        yield return Shot("Estate",new Vector3(0,.248f,20),8,0);
        yield return Shot("Slide",new Vector3(.07f,.195f,30.92f),32,5);
        yield return Shot("Swing",new Vector3(-.23f,.274f,26.47f),-39,5);
        yield return Shot("OfficeFront",new Vector3(34.15f,.29f,40.13f),31,-9);
        yield return Shot("CafeFront",new Vector3(34,.281f,59.51f),46,0);
        yield return Shot("Play",new Vector3(11,.267f,52),-20,0);
        yield return Shot("MarketFront",new Vector3(-33.7f,.256f,40),-22,0);
        yield return Shot("Snack",new Vector3(2.71f,1.561f,-11.6f),33,0);
        foreach(int index in new[]{4,5,21,19,20,6,0}){
            CityDistrict.Activate(index);
            yield return Shot("Room"+index,CityDistrict.Buildings[index].Inside+Vector3.up*1.55f,0,4);
        }
        for(int b=0;b<CityDistrict.Buildings.Length;b++){
            CityDistrict.Activate(b);Physics.SyncTransforms();
            var point=KeySites.RoomPoint(b);
            Check(WalkGrid.Floor(point,out var floorCheck,.4f),"reachable city site "+b);
        }
        CityDistrict.Activate(-1);
        BeginFollowup(5);
        schoolGrace=60;hud.AdvanceTransition(1);
        PackCommand(true,0,5,false);PackCommand(false,0,-1,true);Check(revealBuff==12,"school scanner");
        Announce("도윤  보관함부터 찾아야 해. 복도에서 소리가 나.",30);
        yield return Shot("HuntSchool");
        ToggleJournal();yield return null;yield return null;
        Check(GameObject.Find("도주 가방")==null,"journal hides inventory");
        ToggleJournal();yield return null;yield return null;
        Check(GameObject.Find("도주 가방")!=null,"journal returns inventory");
        Check(schoolMask==0,"no spawn key");
        PlaceFollowPlayer(followWorld.Seat,-90);yield return Shot("ClassBoard");
        int tested=0,valid=0;
        foreach(var door in followWorld.Fixtures){
            if(!door.Sliding||!door.Label.Contains("반"))continue;
            tested++;
            Vector3 a=door.Closed+Vector3.back,b=door.Closed+Vector3.forward;
            bool both=followWorld.NearestFixture(a)==door&&followWorld.NearestFixture(b)==door;
            if(tested==1){
                var origin=a+Vector3.up;var target=b+Vector3.up;
                Check(!Illuminated(origin,(b-a).normalized,target),"beam blocked by closed door");
            }
            bool closed=Physics.Linecast(a+Vector3.up,b+Vector3.up,1<<8);
            bool opened=followWorld.OpenBlockingDoor(a+Vector3.forward*.45f,b);
            followWorld.TickFixtures(1);Physics.SyncTransforms();
            if(tested==1){
                Check(Illuminated(a+Vector3.up,(b-a).normalized,b+Vector3.up),"beam through open door");
                Check(!Illuminated(a+Vector3.up,(a-b).normalized,b+Vector3.up),"beam ignores behind");
            }
            bool clear=!Physics.Linecast(a+Vector3.up,b+Vector3.up,1<<8);
            bool shut=followWorld.SetDoor(door,false);followWorld.TickFixtures(1);Physics.SyncTransforms();
            if(both&&closed&&opened&&clear&&shut&&Physics.Linecast(a+Vector3.up,b+Vector3.up,1<<8))valid++;
            else Debug.Log("Door "+door.Label+" "+both+" "+closed+" "+opened+" "+clear+" "+shut);
        }
        Check(tested==24&&valid==24,"school sliding doors "+valid+"/"+tested);
        PlaceFollowPlayer(FollowupWorld.P(-36,3,-1),0);yield return Shot("ClassDoors");
        var front=FollowupWorld.P(-36,3,-1)+Vector3.up*1.58f;
        yield return Shot("DoorFront",front);
        var ticking=enabled;enabled=false;AimBeam(true,true);Check(lit&&beam.enabled,"beam active");
        yield return Shot("BeamDoor",front);
        AimBeam(true,false);Check(!lit&&!beam.enabled,"beam off");
        AimBeam(true,true);Check(lit&&beam.enabled,"beam immediately available");
        AimBeam(true,false);enabled=ticking;
        yield return Shot("Board",followWorld.Seat+Vector3.up*1.58f,-90);
        yield return Shot("DoorSide",FollowupWorld.P(-30,3,.7f)+Vector3.up*1.58f,-62);
        for(int wing=0;wing<3;wing++){
            var steps=followWorld.StairFlights[wing==2?6:wing];
            var start=steps[1];float angle=steps[3].z>start.z?0:180;
            yield return Shot("Flight"+wing,Vector3.Lerp(start,steps[steps.Count-2],.164f)+Vector3.up*1.52f,angle,5);
            yield return Shot("Landing"+wing,Vector3.Lerp(start,steps[steps.Count-2],.886f)+Vector3.up*1.52f,angle,4);
        }
        foreach(var door in followWorld.Fixtures)if(door.Sliding&&door.Label.Contains("4층 1반"))followWorld.SetDoor(door,true);
        followWorld.TickFixtures(1);
        yield return Shot("DoorOpen",front);
        foreach(int i in new[]{0,1,2,3,4,5,6,7,8,10,12}){
            float x=-32+(i%5)*16;int f=i/5;
            yield return Shot("Campus"+i,FollowupWorld.P(x,f,5)+Vector3.up*1.63f,0,6);
        }
        yield return Shot("CampusWC",FollowupWorld.P(30,3,-4)+Vector3.up*1.63f,178,8);
        yield return Shot("Corridor",FollowupWorld.P(-38,3,1)+Vector3.up*1.63f,90);
        yield return Shot("WestGuide",FollowupWorld.P(-33,3,0)+Vector3.up*1.61f,-90,-6);
        yield return Shot("CenterGuide",FollowupWorld.P(0,2,2)+Vector3.up*1.61f,180,-6);
        yield return Shot("EastGuide",FollowupWorld.P(33,1,0)+Vector3.up*1.61f,90,-6);
        yield return Shot("South",FollowupWorld.P(-31,3,1)+Vector3.up*1.62f,188,5);
        yield return Shot("LockerWall",FollowupWorld.P(-18,0,5.38f)+Vector3.up*1.62f,-34,5);
        yield return Shot("Music",FollowupWorld.P(16,1,9.25f)+Vector3.up*1.62f,-43,4);
        yield return Shot("Sink",FollowupWorld.P(35,1,6.63f)+Vector3.up*1.62f,80,8);
        Debug.Log("HUNT AUDIT COMPLETE");Application.Quit();
    }
}
}
#endif
