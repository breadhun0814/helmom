using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
// The new chapter uses real floor heights and a connected stair graph, separate from the flat city grid.
internal sealed partial class FollowupWorld {
 internal const float SchoolX=1800,HouseX=1500,FloorHeight=3.6f,SchoolScale=1.08f;
 internal readonly GameObject House,School;internal Transform PoliceCar;
 internal readonly District.Actor Uncle,Officer,Teacher,Friend;
 internal readonly List<Vector3> Nodes=new List<Vector3>(),KeyCandidates=new List<Vector3>(),HidePoints=new List<Vector3>();
 internal readonly List<List<int>> Edges=new List<List<int>>();
 internal readonly List<District.Actor> People=new List<District.Actor>();
 internal readonly List<string> RoomNames=new List<string>();
 internal Vector3 Bed=>new Vector3(HouseX-3,0,4);
 internal Vector3 PhonePoint=>new Vector3(HouseX+2,.8f,3);
 internal Vector3 Locker=>P(-20.4f,0,8);
 internal Vector3 StudySeat=>P(-34.7f,3,10.15f)+Vector3.right*.60f;
 internal Vector3 Seat=>P(-34.4f,3,9);
 internal Vector3 Yard=>P(0,0,-55);
 internal static Vector3 P(float x,int f,float z)=>new Vector3(SchoolX+x*SchoolScale,f*FloorHeight,z*SchoolScale);
 readonly Color wall=new Color(.83f,.84f,.79f),wood=new Color(.43f,.32f,.23f),metal=new Color(.25f,.31f,.30f);
 internal FollowupWorld(){House=new GameObject("삼촌 집 · 다음 날까지 머무는 공간");BuildParent=House.transform;BuildHouse();Uncle=Person("외삼촌",new Vector3(HouseX+1,0,2),new Color(.24f,.31f,.37f));Uncle.Root.SetParent(House.transform,true);BuildParent=null;House.SetActive(false);
 School=new GameObject("은하중학교 · 4층 후속 추격");BuildParent=School.transform;BuildSchool();FinishSchoolArchitecture();CampusDetails();ConnectBathroomPaths();Physics.SyncTransforms();FloorFinish.Shade(School.transform);ContactEdges();Officer=Person("경찰관",Yard+new Vector3(-2,0,3),new Color(.12f,.19f,.3f));Officer.Root.SetParent(School.transform,true);Officer.Show(false);Teacher=Person("박은주",P(-39.52f,3,11.72f),new Color(.25f,.36f,.31f));Teacher.Root.SetParent(School.transform,true);Teacher.Pose(Teacher.Root.position,Vector3.right,0);Friend=Person("수업 중인 학생",P(-34.7f,3,7.85f)+Vector3.right*.6f,new Color(.25f,.29f,.34f));Friend.Root.name="윤민재";Friend.Root.SetParent(School.transform,true);Friend.Pose(Friend.Root.position,Vector3.left,0);Friend.Sit(true);WashroomGlass.PrepareSchool(School.transform);BatchSchool();IndexSchoolRooms();BuildParent=null;School.SetActive(false);School.AddComponent<CampusShadows>();}
 Transform B(string n,Vector3 p,Vector3 size,int surface=0,int layer=8){if(School!=null&&BuildParent==School.transform){size.x*=SchoolScale;size.z*=SchoolScale;}var t=Box(n,p,size,wall,layer);if(School!=null&&BuildParent==School.transform)SchoolMaterials.Apply(t,surface==0?2:surface==1?1:surface==2?4:5);else StoryMaterials.Apply(t,surface);
 if(n=="중앙 계단 층별 계단참"||n=="중앙 계단 중앙 연결 복도"||n.EndsWith("계단 디딤판")||n=="계단실 지상 기초 바닥"||n=="학교 복도와 교실 바닥"||n=="계단실 연결 복도"||n=="중앙 계단 출입 연결 바닥")StreetFinish.Wrap(t,"terrazzo_tiles",2.86f);
 return t;}
 void Words(string text,Vector3 p,float scale=.055f,bool chalk=false,bool reverse=false){var g=new GameObject(text,typeof(TextMesh));g.transform.SetParent(BuildParent,true);g.transform.position=p;if(reverse)g.transform.rotation=Quaternion.Euler(0,180,0);var m=g.GetComponent<TextMesh>();m.text=text;m.font=KoreanFont;m.fontSize=44;m.characterSize=scale;m.anchor=TextAnchor.MiddleCenter;m.color=chalk?new Color(.9f,.92f,.84f):new Color(.09f,.17f,.15f);g.GetComponent<Renderer>().sharedMaterial=WorldText;}
 void Frame(Vector3 p,float width=1.8f){bool school=School!=null&&BuildParent==School.transform;float opening=school&&Mathf.Abs(width-1.8f)<.01f?2:width,scale=school?SchoolScale:1;B("출입문 문틀",p+new Vector3(-opening*scale/2,1.16f,0),new Vector3(.10f,2.28f,.204f),1);B("출입문 문틀",p+new Vector3(opening*scale/2,1.16f,0),new Vector3(.10f,2.28f,.204f),1);B("상부 문틀",p+Vector3.up*2.31f,new Vector3(opening+.2f,.10f,.21f),1);if(school)B("출입문 위 막음벽",p+Vector3.up*2.78f,new Vector3(opening+.14f,.85f,.19f));}

 void Table(Vector3 p,float width=1.2f,float depth=.65f){if(School!=null&&BuildParent==School.transform){SchoolDesk(p,width,depth);return;}B("책상 상판",p+Vector3.up*.74f,new Vector3(width,.07f,depth),1);for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)B("책상 금속 다리",p+new Vector3(x*(width/2-.06f),.36f,z*(depth/2-.06f)),new Vector3(.045f,.72f,.045f),3);}
 void Chair(Vector3 p){if(School!=null&&BuildParent==School.transform){SchoolChair(p);return;}B("의자 좌판",p+Vector3.up*.43f,new Vector3(.42f,.055f,.42f),1);B("의자 등받이",p+new Vector3(0,.72f,-.20f),new Vector3(.42f,.42f,.055f),1);for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)B("의자 다리",p+new Vector3(x*.17f,.21f,z*.17f),new Vector3(.035f,.42f,.035f),3);}
 void Shelf(Vector3 p,string name){B(name+" 옆판",p+new Vector3(-.75f,.9f,0),new Vector3(.07f,1.8f,.36f),1);B(name+" 옆판",p+new Vector3(.75f,.9f,0),new Vector3(.07f,1.8f,.36f),1);for(int y=0;y<5;y++){B(name+" 선반",p+new Vector3(0,.08f+y*.4f,0),new Vector3(1.5f,.06f,.38f),1);for(int i=0;i<7;i++)B(name+" 보관물",p+new Vector3(-.6f+i*.19f,.23f+y*.4f,0),new Vector3(.11f,.23f,.23f),2);}}
 void BuildHouse(){var c=new Vector3(HouseX,0,0);B("집 마루",c+Vector3.down*.12f,new Vector3(14,.24f,12),1,9);B("집 천장",c+Vector3.up*2.9f,new Vector3(14,.16f,12));B("뒷벽",c+new Vector3(0,1.4f,6),new Vector3(14,2.8f,.18f));B("앞벽",c+new Vector3(0,1.4f,-6),new Vector3(14,2.8f,.18f));B("서쪽 벽",c+new Vector3(-7,1.4f,0),new Vector3(.18f,2.8f,12));B("동쪽 벽",c+new Vector3(7,1.4f,0),new Vector3(.18f,2.8f,12));
    HousePlan(c);
 }
 void ClassroomDetails(int f,float x,float width){
 var skirt=B("창가 연녹색 보호도장",P(x,f,13.82f)+Vector3.up*.48f,new Vector3(width-.2f,.94f,.035f),3);skirt.GetComponent<Renderer>().sharedMaterial=District.TexturedMaterial(null,new Color(.59f,.67f,.57f));B("교실 걸레받이",P(x,f,13.77f)+Vector3.up*.06f,new Vector3(width-.2f,.12f,.04f),3);
 for(int z=0;z<2;z++){B("천장 형광등 하우징",P(x,f,7+z*4)+Vector3.up*3.04f,new Vector3(1.3f,.12f,.36f),3);var cover=B("형광등 확산 커버",P(x,f,7+z*4)+Vector3.up*2.97f,new Vector3(1.2f,.035f,.3f),3);cover.GetComponent<Renderer>().sharedMaterial=District.TexturedMaterial(null,new Color(.95f,.94f,.85f));}
 B("분필 받침대",P(x,f,13.59f)+Vector3.up*.97f,new Vector3(Mathf.Min(4,width-1),.04f,.18f),3);B("칠판 지우개",P(x+1,f,13.57f)+Vector3.up*1.03f,new Vector3(.16f,.07f,.08f),1);
 for(int j=0;j<4;j++){var poster=B("학급 안내 게시물",P(x+width*.28f-.45f+j*.3f,f,3.76f)+Vector3.up*1.5f,new Vector3(.23f,.42f,.008f),2);poster.GetComponent<Renderer>().sharedMaterial=District.TexturedMaterial(null,j%2==0?new Color(.88f,.87f,.74f):new Color(.72f,.8f,.7f));}
 var clock=Shape("교실 벽시계",PrimitiveType.Cylinder,P(x+width*.21f,f,13.71f)+Vector3.up*2.65f,new Vector3(.36f,.025f,.36f),Color.white);clock.rotation=Quaternion.Euler(90,0,0);for(int j=0;j<12;j++){float a=j*Mathf.PI/6;var tick=B("시계 눈금",P(x+width*.21f+Mathf.Sin(a)*.14f,f,13.67f)+Vector3.up*(2.65f+Mathf.Cos(a)*.14f),new Vector3(.012f,.025f,.01f),3);tick.rotation=Quaternion.Euler(0,0,-j*30);}
 }
 int N(Vector3 p){Nodes.Add(p);Edges.Add(new List<int>());return Nodes.Count-1;}void Link(int a,int b){Edges[a].Add(b);Edges[b].Add(a);}
 void BuildSchool(){var halls=new int[4,11];var side=new int[4,2];
 for(int f=0;f<4;f++){B("학교 복도와 교실 바닥",P(0,f,0)+Vector3.down*.12f,new Vector3(86,.24f,28),2,9);B("층별 천장",P(0,f,0)+Vector3.up*3.24f,new Vector3(86,.16f,28));BuildRearFacade(f);if(f==0)SideEntrances();else{B("현관 왼쪽 하단",P(-23,f,-14)+Vector3.up*.55f,new Vector3(40,1.1f,.18f));B("현관 오른쪽 하단",P(23,f,-14)+Vector3.up*.55f,new Vector3(40,1.1f,.18f));}B("복도 창가 상단",P(0,f,-14)+Vector3.up*3.03f,new Vector3(86,.34f,.18f));for(int w=0;w<11;w++){if(w!=5)B("창 사이 기둥",P(-40+w*8,f,-14)+Vector3.up*2,new Vector3(.2f,2,.2f));if(w<10&&w!=4&&w!=5&&(f>0||w!=2&&w!=7)){var pane=B("복도 실제 유리",P(-36+w*8,f,-14)+Vector3.up*2,new Vector3(7.8f,1.75f,.05f));var glass=new Material(Resources.Load<Shader>("SchoolGlass"));glass.color=new Color(.65f,.78f,.82f,.16f);pane.GetComponent<Renderer>().sharedMaterial=glass;}}
 for(int j=0;j<=10;j++){halls[f,j]=N(P(-40+j*8,f,0));if(j>0)Link(halls[f,j-1],halls[f,j]);}
 for(int s=0;s<2;s++){
    float x=s==0?-45:45;
    int mid=N(P(x,f,0));LevelLink(mid,halls[f,s==0?0:10]);
    side[f,s]=mid;
    if(f>0)B("계단실 연결 복도",P(x,f,-.45f)+Vector3.down*.12f,new Vector3(4,.24f,3.1f),2,9);
 }
 int rooms=f==3?10:5;float width=80f/rooms;for(int r=0;r<rooms;r++){float x=-40+width*(r+.5f);string name=f==3?"4층 "+(r+1)+"반":f==0?new[]{"급식실","교무실","보건실","교장실","화장실"}[r]:f==1?new[]{"과학실","도서실","컴퓨터실","음악실","화장실"}[r]:new[]{"3학년 1반","3학년 2반","미술실","교사 연구실","화장실"}[r];RoomNames.Add(name);Room(f,x,width,name,r);int hall=N(P(x,f,0));Link(hall,halls[f,Mathf.Clamp(Mathf.RoundToInt((x+40)/8),0,10)]);if(name.EndsWith("반")){TwinDoors(x,f,width,name,hall);continue;}int door=N(P(x,f,4.5f));Link(hall,door);int inner=N(P(x,f,8));Link(door,inner);KeyCandidates.Add(P(x,f,name=="화장실"?6.7f:8));HidePoints.Add(P(x-width*.32f,f,11));
 B("화장실 및 교실 뒤 출입 벽",P(x-width/2,f,9)+Vector3.up*1.55f,new Vector3(.16f,3.1f,10));B("교실 복도 벽",P(x-width/4-.5f,f,4)+Vector3.up*1.55f,new Vector3(width/2-1,3.1f,.16f));B("교실 복도 벽",P(x+width/4+.5f,f,4)+Vector3.up*1.55f,new Vector3(width/2-1,3.1f,.16f));B("출입문 옆 학급 게시판",P(x+width*.28f,f,3.8f)+Vector3.up*1.5f,new Vector3(1.4f,.9f,.035f),1);Frame(P(x,f,4));ClassDoor(x,f,4,name);DepartmentPlaque(name,P(x,f,3.845f)+Vector3.up*2.623f,f);
 }
 B("동쪽 교실 끝벽",P(40,f,9)+Vector3.up*1.55f,new Vector3(.16f,3.1f,10));
 for(int j=0;j<10;j++){if(j==4||j==5||f==0&&(j==2||j==7))continue;B("복도 창문 하부",P(-36+j*8,f,-13.84f)+Vector3.up*.6f,new Vector3(6.5f,1.2f,.10f));B("복도 창틀",P(-36+j*8,f,-13.8f)+Vector3.up*2,new Vector3(6.5f,.08f,.15f),3);B("복도 창틀 세로",P(-39+j*8,f,-13.8f)+Vector3.up*2,new Vector3(.07f,1.8f,.15f),3);}
 for(int j=0;j<5;j++){LightingStrip(P(-32+j*16,f,-2)+Vector3.up*3.041f,1.51f);}for(int l=0;l<3;l++){var light=new GameObject("복도 실내광").AddComponent<Light>();light.transform.SetParent(School.transform,true);light.transform.position=P(-28+l*28,f,0)+Vector3.up*2.65f;light.type=LightType.Point;light.color=new Color(1,.95f,.83f);light.range=17;light.intensity=.65f;light.shadows=LightShadows.None;}Wayfinding(f);
 }
 for(int f=0;f<3;f++)for(int s=0;s<2;s++)StoneStairs(s==0?-45:45,f,1.1f,side[f,s],side[f+1,s]);BuildCentralStairs(halls);BuildFourthFloorBathroom(halls);StairDetails();
 CampusHall();
 // Ground-level south exit opens into a separate full-size yard and gym.
  // Cut an actual central opening in the front facade.
 // The long south facade is decorative below the windows except for this opening.
 var front=School.transform.Find("학교 앞 외벽");if(front!=null){Object.Destroy(front.gameObject);B("1층 현관 왼쪽 벽",P(-23,0,-14)+Vector3.up*1.6f,new Vector3(40,3.2f,.18f));B("1층 현관 오른쪽 벽",P(23,0,-14)+Vector3.up*1.6f,new Vector3(40,3.2f,.18f));}
 B("운동장 흙바닥",P(0,0,-56.5f)+Vector3.down*.14f,new Vector3(100,.28f,23),2,9);
 B("운동장 흙바닥",P(0,0,-44)+Vector3.down*.14f,new Vector3(92,.28f,2),2,9);
 B("운동장 흙바닥",P(-28.1125f,0,-31.5f)+Vector3.down*.14f,new Vector3(43.775f,.28f,23),2,9);
 B("운동장 흙바닥",P(26.1125f,0,-31.5f)+Vector3.down*.14f,new Vector3(39.775f,.28f,23),2,9);
 B("운동장 흙바닥",P(48,0,-20.5f)+Vector3.down*.14f,new Vector3(4,.28f,1),2,9);
 B("운동장 흙바닥",P(-48,0,-44)+Vector3.down*.14f,new Vector3(4,.28f,2),2,9);
 for(int z=0;z<4;z++)foreach(int trackSide in new[]{-1,1})B("운동장 달리기 선",P(trackSide*25,0,-28-z*7)+Vector3.up*.006f,new Vector3(36,.014f,.08f),3,0);B("구령대",P(-34,0,-24)+Vector3.up*.4f,new Vector3(6,.8f,3),2);B("체육관 바닥",P(58,0,-33)+Vector3.down*.12f,new Vector3(24,.24f,24),1,9);for(int s=-1;s<=1;s+=2)B("체육관 측벽",P(58+s*12,0,-33)+Vector3.up*3.5f,new Vector3(.2f,7,24));B("체육관 후벽",P(58,0,-45)+Vector3.up*3.5f,new Vector3(24,7,.2f));B("체육관 지붕",P(58,0,-33)+Vector3.up*7,new Vector3(24,.18f,24));GymFitout();int exit=N(P(0,0,-12));Link(exit,halls[0,5]);int yard=N(Yard);Link(exit,yard);int porch=N(P(0,0,-44));Link(porch,yard);Link(porch,exit);Link(porch,Nearest(P(0,0,-40)));Link(exit,Nearest(P(0,0,-18)));ConnectYard(halls,yard);for(int r=0;r<2;r++){var a=Person("목격한 아이",Yard+new Vector3(4+r*1.4f,0,-1),new Color(.2f,.25f,.33f),r);a.Root.SetParent(School.transform,true);People.Add(a);}PoliceCar=District.Vehicle(SchoolX-8,-64*SchoolScale,0,Color.white);PoliceCar.SetParent(School.transform,true);PoliceCar.name="경찰 도착 차량";var blue=Box("청색 경광등",PoliceCar.position+new Vector3(-.268f,1.484f,0),new Vector3(.5f,.17f,.3f),new Color(.1f,.25f,.8f));blue.SetParent(PoliceCar,true);var red=Box("적색 경광등",PoliceCar.position+new Vector3(.268f,1.484f,0),new Vector3(.5f,.17f,.3f),new Color(.8f,.12f,.1f));red.SetParent(PoliceCar,true);PoliceCar.gameObject.SetActive(false);SchoolGrounds(); }
 void Room(int floor,float x,float width,string name,int variant){
 SchoolRoomFinish(floor,x,width,name);InteriorBay(floor,x,width,name,variant);if(name.EndsWith("반")){Homeroom(floor,x,width,variant);return;}if(name.Contains("화장실")){Bathroom(floor,x,8,width);return;}RoomUtilities(floor,x,width,name);Department(floor,x,name);
 if(name=="교무실"||name=="교장실"||name.Contains("연구")){Faculty(floor,x,name);return;}
 if(name=="급식실"||name=="도서실"){Commons(floor,x,name);return;}
 ClassroomKit(floor,x,name);
 if(name=="보건실"){Ward(floor,x);return;}
 bool lab=name=="과학실";int columns=4;int rows=width<10?4:3;for(int row=0;row<rows;row++)for(int c=0;c<columns;c++){float dx=(c-(columns-1)*.5f)*(width<10?1.65f:2.8f); // Keep a wide central route open.
 if(Mathf.Abs(dx)<.7f)continue;Vector3 p=P(x+dx,floor,width<10?5.8f+row*1.7f:6+row*2.15f);SchoolDesk(p,lab?1.8f:.85f,lab?.8f:.55f,false);if(!lab&&name!="컴퓨터실")StudentWork(p,variant*19+row*4+c,false);Chair(p+Vector3.back*.6f);if(name=="컴퓨터실")Monitor(p+Vector3.forward*.176f,c+row);if(lab){SceneProps.Put("laboratory-microscope",p+new Vector3(.347f,.775f,.016f),.432f,163);Shape("과학실 비커",PrimitiveType.Cylinder,p+new Vector3(-.45f,.89f,0),new Vector3(.12f,.12f,.12f),new Color(.5f,.7f,.7f));}else if(c==0||c==3&&row!=1){var person=Person("수업 중인 학생",p+Vector3.back*.6f,new Color(.22f,.26f,.32f),(variant+c+row*2)%4);person.Sit(true);person.Animate();person.Root.SetParent(School.transform,true);People.Add(person);}}
 var board=B("교실 칠판",P(x,floor,13.72f)+Vector3.up*1.6f,new Vector3(Mathf.Min(4,width-1),1.2f,.06f),3);board.GetComponent<Renderer>().sharedMaterial=District.TexturedMaterial(null,new Color(.055f,.16f,.12f));LessonProps(floor,x,name);if(name!="음악실")Shelf(P(x-width*.35f,floor,12.5f),"교실 준비물");ClassroomDetails(floor,x,width); }
 internal void Show(bool house,bool school){House.SetActive(house);School.SetActive(school);}
 // Landings need samples of their own. Otherwise the nearest node can be
 // on the opposite side of a handrail, halfway up a different flight.
 void LevelLink(int a,int b){
    var from=Nodes[a];var to=Nodes[b];
    int steps=Mathf.CeilToInt(Vector3.Distance(from,to)/1.72f);
    for(int i=1;i<steps;i++){int next=N(Vector3.Lerp(from,to,(float)i/steps));Link(a,next);a=next;}
    Link(a,b);
 }
 static bool InFlight(Vector3 p){
    float sx=Mathf.Abs(p.x-SchoolX)/SchoolScale,sz=p.z/SchoolScale;
    return (sx>43.1f&&sx<46.9f&&sz>.95f&&sz<6.2f)||(p.x<SchoolX&&sx>1.7f&&sx<5.44f&&sz< -18.95f&&sz> -24.2f);
 }
 internal int Nearest(Vector3 p){
    int best=-1;float d=float.PositiveInfinity;
    float y=Mathf.Clamp(Mathf.Round(p.y/FloorHeight),0,3)*FloorHeight;
    bool ramp=InFlight(p)&&Mathf.Abs(p.y-y)>.13f;
    for(int i=0;i<Nodes.Count;i++){
        var node=Nodes[i];
        var diff=node-p;
        if(!ramp&&Mathf.Abs(node.y-y)>.18f)continue;
        if(ramp&&Mathf.Abs(diff.y)>.76f)continue;
        float rank=diff.sqrMagnitude+2*diff.y*diff.y;
        if(rank<d){d=rank;best=i;}
    }
    if(best<0){
        for(int i=0;i<Nodes.Count;i++){
            var node=Nodes[i];float rank=(node-p).sqrMagnitude;
            if(Mathf.Abs(node.y-y)<.15f&&rank<d){d=rank;best=i;}
        }
    }
    return best;
 }
 internal static Vector3 PursuitGround(Vector3 p){
    if(!InFlight(p))p.y=Mathf.Clamp(Mathf.Round(p.y/FloorHeight),0,3)*FloorHeight;
    return p;
 }
 internal List<Vector3> Path(Vector3 from,Vector3 to){int a=Nearest(from),b=Nearest(to),n=Nodes.Count;var distance=new float[n];var parent=new int[n];var used=new bool[n];for(int i=0;i<n;i++){distance[i]=float.PositiveInfinity;parent[i]=-1;}distance[a]=0;for(int step=0;step<n;step++){int k=-1;for(int i=0;i<n;i++)if(!used[i]&&(k<0||distance[i]<distance[k]))k=i;if(k<0||float.IsInfinity(distance[k]))break;if(k==b)break;used[k]=true;foreach(int j in Edges[k]){float d=distance[k]+Vector3.Distance(Nodes[k],Nodes[j]);if(d<distance[j]){distance[j]=d;parent[j]=k;}}}var path=new List<Vector3>();
 if(float.IsInfinity(distance[b]))return path;
 for(int k=b;k>=0;k=parent[k]){path.Add(Nodes[k]);if(k==a)break;}path.Reverse();path.Add(to);return path;}
}
}
