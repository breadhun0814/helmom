using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal enum SchoolFixtureKind { Door, Lock, Tap, Flush, Light, Alarm, Supply, Cooler, Read }
internal sealed class SchoolFixture {
 internal SchoolFixtureKind Kind;internal string Label,Note;internal Vector3 At,Closed,Opened;internal Transform Target;internal SchoolFixture Door;internal AudioSource Audio;internal bool On,Locked,Used,Sliding;internal float Time;internal int Sign=1;
}
internal sealed partial class FollowupWorld {
 Material schoolTrim;
 Material SchoolTrim=>schoolTrim??(schoolTrim=TexturedMaterial(null,new Color(.093f,.107f,.114f)));
 internal readonly List<SchoolFixture> Fixtures=new List<SchoolFixture>();
 internal readonly List<List<Vector3>> StairFlights=new List<List<Vector3>>();
 internal int BathroomCount;
 readonly List<(int node,Vector3 anchor)> bathroomLinks=new List<(int,Vector3)>();
 void ConnectBathroomPaths(){foreach(var link in bathroomLinks){int nearest=-1;float best=float.PositiveInfinity;for(int i=0;i<Nodes.Count;i++){if(i==link.node)continue;float distance=(Nodes[i]-link.anchor).sqrMagnitude;if(distance<best){best=distance;nearest=i;}}if(nearest>=0)Link(link.node,nearest);}}
 SchoolFixture Fixture(string name,SchoolFixtureKind kind,Vector3 at,Transform target=null,string note=""){var a=new SchoolFixture{Kind=kind,Label=name,At=at,Target=target,Note=note};Fixtures.Add(a);return a;}
 internal SchoolFixture NearestFixture(Vector3 p){SchoolFixture best=null;float distance=1.9f;foreach(var a in Fixtures){if(a.Used&&a.Kind==SchoolFixtureKind.Supply||Mathf.Abs(p.y-a.At.y)>1)continue;float d=Vector3.Distance(p,a.At);if(d>=distance)continue;if(Physics.Linecast(p+Vector3.up*1.1f,a.At+Vector3.up*1.1f,out var hit,1<<8)&&a.Target!=null&&!hit.transform.IsChildOf(a.Target))continue;distance=d;best=a;}return best;}
 internal bool SetDoor(SchoolFixture a,bool open){if(a.Locked&&open)return false;if(!open&&Physics.CheckBox(a.Closed+Vector3.up*1.1f,new Vector3(.95f*SchoolScale,1.1f,.15f),Quaternion.identity,(1<<0)|(1<<2),QueryTriggerInteraction.Ignore))return false;a.On=open;return true;}
 internal bool OpenBlockingDoor(Vector3 from,Vector3 to){Vector3 d=to-from;if(d.sqrMagnitude<.001f)return false;if(!Physics.CapsuleCast(from+Vector3.up*.32f,from+Vector3.up*1.3f,.27f,d.normalized,out var hit,Mathf.Min(d.magnitude,.7f),1<<8))return false;foreach(var a in Fixtures)if(a.Kind==SchoolFixtureKind.Door&&a.Target!=null&&hit.transform.IsChildOf(a.Target)&&!a.Locked)return SetDoor(a,true);return false;}
 void ClassDoor(float x,int floor,float z,string name,int slide=-1,float width=2){
    var pivot=new GameObject(name+" 미닫이문").transform;
    pivot.SetParent(School.transform,true);pivot.position=P(x,floor,z-.17f);
    void Part(string n,float dx,float y,float dz,float w,float h,float d,int material,bool solid=false){
        var part=B(n,pivot.position+new Vector3(dx*SchoolScale,y,dz),new Vector3(w,h,d),material,solid?8:0);
        part.SetParent(pivot,true);
        if(n=="반투명 안전 유리")part.GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
        if(material==1)StreetFinish.Wrap(part,"oak_veneer_02",1.85f);
        if(n=="고무 가스켓"||n=="손잡이 안쪽")part.GetComponent<Renderer>().sharedMaterial=SchoolTrim;
    }
    Part("미닫이문 하부",0,.54f,0,width,1.08f,.075f,1,true);
    Part("미닫이문 상부",0,2.12f,0,width,.28f,.075f,1,true);
    Part("반투명 안전 유리",0,1.53f,0,width-.32f,.9f,.032f,3,true);
    foreach(int side in new[]{-1,1}){
        Part("목재 세로틀",side*(width/2-.08f),1.53f,0,.16f,.9f,.075f,1,true);
        Part("매립 손잡이",-slide*(width/2-.09f),1.01f,side*.051f,.058f,.25f,.008f,3);
        Part("유리 고정틀",side*(width/2-.18f),1.53f,0,.04f,.9f,.065f,3);
        Part("상하 창틀",0,1.53f+side*.434f,0,width-.313f,.039f,.068f,3);
        Part("고무 가스켓",0,1.53f+side*.405f,0,width-.313f,.014f,.036f,3);
        Part("손잡이 안쪽",-slide*(width/2-.09f),1.01f,side*.06f,.038f,.204f,.009f,3);
        Part("금속 발판",0,.083f,side*.05f,width-.021f,.126f,.011f,3);
        Part("강화유리 안전선",0,1.296f+side*.014f,0,width-.375f,.013f,.036f,0);
    }
    Part("창살",0,1.53f,0,.035f,.90f,.052f,1);
    B("상부 슬라이드 레일",pivot.position+new Vector3(slide*width*.5f*SchoolScale,2.29f,0),new Vector3(width*2,.064f,.1f),3,0);
    var a=Fixture(name+"문",SchoolFixtureKind.Door,pivot.position,pivot);
    a.Closed=pivot.position;a.Opened=pivot.position+Vector3.right*(slide*width*SchoolScale);
    a.On=false;a.Sliding=true;
 }
 internal void TickFixtures(float dt){bool moved=false;foreach(var a in Fixtures){if(a.Kind==SchoolFixtureKind.Cooler)a.Time=Mathf.Max(0,a.Time-dt);if(a.Kind==SchoolFixtureKind.Door&&a.Target!=null){if(a.Sliding){var next=Vector3.MoveTowards(a.Target.position,a.On?a.Opened:a.Closed,dt*5);if(next!=a.Target.position){a.Target.position=next;moved=true;}}else{var next=Quaternion.RotateTowards(a.Target.localRotation,Quaternion.Euler(0,a.On?-85*a.Sign:0,0),dt*240);if(next!=a.Target.localRotation){a.Target.localRotation=next;moved=true;}}}if(a.Kind==SchoolFixtureKind.Tap&&a.On){a.Time-=dt;if(a.Time<=0){a.On=false;if(a.Target!=null)a.Target.gameObject.SetActive(false);a.Audio?.Stop();}}}if(moved)Physics.SyncTransforms();}
 internal void UpdateFixtureLight(SchoolFixture a){if(a.Target==null)return;var light=a.Target.GetComponent<Light>();if(light!=null){foreach(var lamp in a.Target.GetComponentsInChildren<Light>(true))lamp.enabled=a.On;return;}var renderer=a.Target.GetComponent<Renderer>();if(renderer!=null){var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);block.SetColor("_Color",a.On?new Color(.3f,.65f,.52f):new Color(.08f,.12f,.13f));renderer.SetPropertyBlock(block);}}
 // Preserve the three existing flags. Higher bits store the cooler delay in tenths of a second.
 internal int[] FixtureStates(){
    var states=new int[Fixtures.Count];
    for(int i=0;i<states.Length;i++){
        var a=Fixtures[i];
        states[i]=(a.On?1:0)|(a.Locked?2:0)|(a.Used?4:0);
        if(a.Kind==SchoolFixtureKind.Cooler)states[i]|=Mathf.CeilToInt(Mathf.Clamp(a.Time,0,30)*10)<<3;
    }
    return states;
 }
 internal void RestoreFixtureStates(int[] states){if(states==null||states.Length!=Fixtures.Count)return;for(int i=0;i<states.Length;i++){var a=Fixtures[i];if(a.Kind==SchoolFixtureKind.Cooler)a.Time=Mathf.Clamp(states[i]>>3,0,300)*.1f;a.On=(states[i]&1)!=0;a.Locked=(states[i]&2)!=0;a.Used=(states[i]&4)!=0;if(a.Kind==SchoolFixtureKind.Door&&a.Target!=null){if(a.Sliding)a.Target.position=a.On?a.Opened:a.Closed;else a.Target.localRotation=Quaternion.Euler(0,a.On?-85*a.Sign:0,0);}if(a.Kind==SchoolFixtureKind.Tap){a.On=false;a.Target?.gameObject.SetActive(false);a.Audio?.Stop();}if(a.Kind==SchoolFixtureKind.Light&&a.Target!=null)UpdateFixtureLight(a);}}
 internal void ResetFixtures(){foreach(var a in Fixtures){if(a.Kind==SchoolFixtureKind.Cooler)a.Time=0;a.Locked=false;a.Used=false;if(a.Kind==SchoolFixtureKind.Door){a.On=false;if(a.Sliding)a.Target.position=a.Closed;else a.Target.localRotation=Quaternion.identity;}if(a.Kind==SchoolFixtureKind.Tap){a.On=false;a.Target?.gameObject.SetActive(false);a.Audio?.Stop();}if(a.Kind==SchoolFixtureKind.Light){a.On=true;UpdateFixtureLight(a);}}}
 void BuildCentralStairs(int[,] halls){var near=new int[4];var far=new int[4];for(int f=0;f<4;f++){B("중앙 계단 출입 연결 바닥",P(0,f,-16)+Vector3.down*.12f,new Vector3(3,.24f,6),2,9);near[f]=N(P(0,f,-18));far[f]=N(P(0,f,-40));Link(halls[f,5],near[f]);Link(near[f],far[f]);B("중앙 계단 중앙 연결 복도",P(0,f,-29)+Vector3.down*.12f,new Vector3(1.65f,.24f,25),2,9);foreach(int end in new[]{-18,-40})B("중앙 계단 층별 계단참",P(0,f,end)+Vector3.down*.12f,new Vector3(12,.24f,3),2,9);var lamp=new GameObject("중앙 계단 실내광").AddComponent<Light>();lamp.transform.SetParent(School.transform,true);lamp.transform.position=P(0,f,-29)+Vector3.up*2.8f;lamp.type=LightType.Point;lamp.range=23;lamp.intensity=1;lamp.color=new Color(1,.95f,.82f);Words((f+1)+"층 · 중앙 계단",P(0,f,-17)+Vector3.up*2.4f,.065f);Frame(P(0,f,-14),3.4f);}
 for(int f=0;f<3;f++){float x=f%2==0?-3.2f:3.2f,z0=f%2==0?-18:-40,z1=f%2==0?-40:-18;int previous=f%2==0?near[f]:far[f],finish=f%2==0?far[f+1]:near[f+1];var flight=new List<Vector3>{Nodes[previous]};Vector3 handStart=Vector3.zero,handEnd=Vector3.zero;for(int i=0;i<=36;i++){float t=i/36f;Vector3 p=P(x,f,Mathf.Lerp(z0,z1,t))+Vector3.up*(t*FloorHeight);if(i>0&&i<36)B("중앙 계단 디딤판",p+Vector3.down*.06f,new Vector3(3,.12f,.67f),2,9);if(i%3==0){int node=N(p);Link(previous,node);previous=node;flight.Add(p);}if(i==4)handStart=p;if(i==32)handEnd=p;for(int edge=-1;edge<=1;edge+=2)if(i%4==0&&i>2&&i<34)B("중앙 계단 난간",p+new Vector3(edge*1.42f*SchoolScale,.55f,0),new Vector3(.05f,1.1f,.05f),3);}for(int edge=-1;edge<=1;edge+=2)DetailModels.Tube("중앙 계단 연속 손잡이",handStart+new Vector3(edge*1.42f*SchoolScale,1.1f,0),handEnd+new Vector3(edge*1.42f*SchoolScale,1.1f,0),.035f,new Color(.38f,.42f,.41f));Link(previous,finish);flight.Add(Nodes[finish]);StairFlights.Add(flight);}
 foreach(int side in new[]{-1,1})B("중앙 계단실 외벽",P(side*6.3f,0,-29)+Vector3.up*7.05f,new Vector3(.18f,14.2f,28));B("중앙 계단실 지붕",P(0,0,-29)+Vector3.up*14.1f,new Vector3(12.8f,.18f,28));foreach(int side in new[]{-1,1})B("중앙 계단 남쪽 외벽",P(side*4,0,-43)+Vector3.up*1.55f,new Vector3(4.5f,3.1f,.18f));Frame(P(0,0,-43),3.5f);
 }
 void BuildFourthFloorBathroom(int[,] halls){float x=30,z=-8;Bathroom(3,x,z,12);B("4층 화장실 서쪽 벽",P(x-6,3,-8)+Vector3.up*1.55f,new Vector3(.16f,3.1f,10));B("4층 화장실 동쪽 벽",P(x+6,3,-8)+Vector3.up*1.55f,new Vector3(.16f,3.1f,10));foreach(int side in new[]{-1,1})B("4층 화장실 입구벽",P(x+side*3.5f,3,-3)+Vector3.up*1.55f,new Vector3(5,3.1f,.16f));Frame(P(x,3,-3),1.8f);Words("4층 화장실",P(x,3,-2.86f)+Vector3.up*2.6f,.05f);int door=N(P(x,3,-4)),inside=N(P(x,3,-7));Link(halls[3,9],door);Link(door,inside);}
 Material tile,porcelain,chrome;Material Tile=>tile??(tile=Resources.Load<Shader>("SchoolTile") is Shader tiling?new Material(tiling):SchoolMaterials.Get(4));Material Porcelain=>porcelain??(porcelain=TexturedMaterial(null,new Color(.9f,.92f,.87f)));Material Chrome=>chrome??(chrome=TexturedMaterial(null,new Color(.48f,.54f,.55f)));
 Transform Ceramic(string name,Vector3 p,Vector3 size){var t=B(name,p,size,2,0);t.GetComponent<Renderer>().sharedMaterial=Porcelain;return t;}
 Transform Bowl(string name,Vector3 p,float radius,float depth,float zScale){const int sides=32;var radii=new[]{0f,.30f,.72f,1f,1.06f};var heights=new[]{-depth,-depth*.85f,-depth*.4f,0,.025f};var vertices=new List<Vector3>();var triangles=new List<int>();for(int r=0;r<radii.Length;r++)for(int j=0;j<sides;j++){float a=j*Mathf.PI*2/sides;vertices.Add(new Vector3(Mathf.Cos(a)*radius*radii[r],heights[r],Mathf.Sin(a)*radius*zScale*radii[r]));}for(int r=0;r<radii.Length-1;r++)for(int j=0;j<sides;j++){int a=r*sides+j,b=r*sides+(j+1)%sides;triangles.AddRange(new[]{a,b,b+sides,a,b+sides,a+sides});}var mesh=new Mesh();mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));g.transform.SetParent(School.transform,true);g.transform.position=p;g.GetComponent<MeshFilter>().sharedMesh=mesh;g.GetComponent<Renderer>().sharedMaterial=Porcelain;return g.transform;}
 void Bathroom(int floor,float x,float center,float width){BathroomCount++;int sign=center>0?1:-1;Vector3 A(float dx,float dz)=>P(x+dx,floor,center+sign*dz);int aisle=N(A(0,-1.2f));bathroomLinks.Add((aisle,A(0,0)));var floorTile=B("화장실 미끄럼 방지 타일",A(0,1)+Vector3.up*.006f,new Vector3(width-.19f,.025f,9.76f),2,9);floorTile.GetComponent<Renderer>().sharedMaterial=FloorFinish.Ceramic(width*SchoolScale,12.19f);var back=B("화장실 타일 벽",A(0,4.6f)+Vector3.up*1.4f,new Vector3(width-.3f,2.8f,.045f),2,0);back.GetComponent<Renderer>().sharedMaterial=Tile;
 for(int j=0;j<4;j++)B("개별 칸막이",A(-width*.34f+j*2.25f,2.4f)+Vector3.up*1.12f,new Vector3(.11f,2.24f,3.7f),3);for(int j=0;j<3;j++){float dx=-width*.34f+1.125f+j*2.25f;Vector3 bowl=A(dx,3.0f);Ceramic("변기 하부",bowl+Vector3.up*.20f,new Vector3(.35f,.4f,.50f));Bowl("도기 변기",bowl+Vector3.up*.48f,.30f,.17f,1.30f);Ceramic("양변기 물탱크",bowl+new Vector3(0,.62f,sign*.37f),new Vector3(.58f,.55f,.21f));var button=B("물 내림 버튼",bowl+new Vector3(.20f,.68f,sign*.24f),new Vector3(.08f,.04f,.05f),3,0);Fixture("변기 물 내리기",SchoolFixtureKind.Flush,A(dx,2.35f),button);Ceramic("휴지걸이",A(dx-.82f,2.5f)+Vector3.up*.72f,new Vector3(.08f,.16f,.19f));
 Vector3 closed=A(dx, .45f);var pivot=new GameObject("화장실 칸 문").transform;pivot.SetParent(School.transform,true);pivot.position=closed+Vector3.left*(1.02f*SchoolScale);var leaf=B("화장실 칸 문짝",closed+Vector3.up*1.12f,new Vector3(2.02f,2.16f,.08f),1);leaf.SetParent(pivot,true);var handle=B("화장실 문 잠금 손잡이",closed+new Vector3(.70f,.92f,-sign*.09f),new Vector3(.15f,.04f,.04f),3,0);handle.SetParent(pivot,true);var door=Fixture("화장실 칸 문",SchoolFixtureKind.Door,A(dx,-.2f),pivot);door.Closed=closed;door.Opened=pivot.position;door.Sliding=false;door.Sign=sign;var locked=Fixture("칸 안에서 문 잠그고 숨기 / 잠금 해제",SchoolFixtureKind.Lock,A(dx,1.35f),pivot);locked.Door=door;locked.Sign=sign;int approach=N(A(dx,-1.2f)),outside=N(A(dx,-.5f)),inside=N(locked.At);Link(aisle,approach);Link(approach,outside);Link(outside,inside);}
 for(int j=0;j<3;j++){float dx=width*.5f-.65f;Vector3 sink=A(dx,-2.5f+j*1.65f);Bowl("도기 세면대",sink+Vector3.up*.82f,.37f,.17f,.8f);Ceramic("세면대 지지대",sink+Vector3.up*.38f,new Vector3(.16f,.7f,.15f));var faucet=B("금속 수전",sink+new Vector3(.43f,.995f,0),new Vector3(.045f,.35f,.045f),3,0);faucet.GetComponent<Renderer>().sharedMaterial=Chrome;var spout=B("수전 토출구",sink+new Vector3(.23f,1.14f,0),new Vector3(.35f,.045f,.045f),3,0);spout.GetComponent<Renderer>().sharedMaterial=Chrome;
 var water=Shape("실제 세면대 물줄기",PrimitiveType.Cylinder,sink+new Vector3(.015f,.895f,0),new Vector3(.018f,.225f,.018f),new Color(.57f,.75f,.8f));water.gameObject.SetActive(false);var tap=Fixture("수도 틀기 / 잠그기",SchoolFixtureKind.Tap,A(dx-.6f,-2.5f+j*1.65f),water);tap.Audio=water.gameObject.AddComponent<AudioSource>();tap.Audio.spatialBlend=1;tap.Audio.loop=true;tap.Audio.maxDistance=18;foreach(int edge in new[]{-1,1}){Ceramic("세면대 받침 상판 옆",sink+new Vector3(edge*.43f,.80f,0),new Vector3(.12f,.04f,.90f));Ceramic("세면대 받침 상판 앞뒤",sink+new Vector3(0,.80f,edge*.38f),new Vector3(.74f,.04f,.14f));}Ceramic("비누 디스펜서",sink+new Vector3(.22f,.945f,.38f),new Vector3(.13f,.25f,.13f));var mirror=B("세면대 거울",sink+new Vector3(.68f,1.5f,0),new Vector3(.04f,.9f,.9f),3,0);var mirrorMat=new Material(Chrome);mirrorMat.SetFloat("_Metallic",0f);mirrorMat.color=new Color(.52f,.63f,.64f);mirrorMat.SetFloat("_Glossiness",.9f);mirror.GetComponent<Renderer>().sharedMaterial=mirrorMat;}
 B("종이타월 보관함",A(width*.5f-.16f,-3.2f)+Vector3.up*1.3f,new Vector3(.14f,.5f,.4f),3,0);B("화장실 환기구",A(0,4.58f)+Vector3.up*2.55f,new Vector3(.55f,.3f,.03f),3,0);for(int j=0;j<8;j++)B("배수구 격자",A(1.7f+j*.025f,-1.6f)+Vector3.up*.035f,new Vector3(.012f,.015f,.3f),3,0);
 var light=new GameObject("화장실 천장 조명").AddComponent<Light>();light.transform.SetParent(School.transform,true);light.transform.position=A(1,0)+Vector3.up*2.8f;light.type=LightType.Point;light.range=12;light.intensity=1.15f;light.color=new Color(.88f,.95f,1);var switchPlate=B("화장실 스위치",A(width*.5f-.11f,-3)+Vector3.up*1.1f,new Vector3(.04f,.15f,.12f),3,0);var lightSwitch=Fixture("화장실 조명 스위치",SchoolFixtureKind.Light,A(width*.5f-.7f,-3),light.transform);lightSwitch.On=true;WashroomFinishes(floor,x,center,width,light);Words("손 씻기 · 물 절약",A(width*.5f-.09f,-3.4f)+Vector3.up*2.2f,.035f);School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,90,0);}
 void RoomUtilities(int f,float x,float width,string name){if(name=="과학실"){var tap=B("실험실 수도",P(x+width*.34f,f,12)+Vector3.up*.9f,new Vector3(.08f,.3f,.08f),3,0);Fixture("실험실 수전 소리 유인",SchoolFixtureKind.Alarm,P(x+width*.34f,f,11),tap,"실험대의 수도가 울린다.");}
 if(name=="도서실"){Fixture("학교 안내도 읽기",SchoolFixtureKind.Read,P(x-width*.3f,f,6),null,"학교 중앙과 양끝 계단은 네 층을 연결한다. 화장실 칸에서는 안쪽 잠금장치로 숨을 수 있다.");}
 if(name=="컴퓨터실"){var screen=B("작동하는 학교 PC",P(x+width*.34f,f,11)+Vector3.up*1.1f,new Vector3(.6f,.4f,.08f),3,0);Fixture("PC 전원 켜기 / 끄기",SchoolFixtureKind.Light,P(x+width*.34f,f,10),screen);}
 if(name=="급식실"){var cooler=B("급식실 음수대",P(x+width*.37f,f,11)+Vector3.up*.6f,new Vector3(.7f,1.2f,.6f),3);Fixture("물 마시기 · 잠깐 숨 고르기",SchoolFixtureKind.Cooler,P(x+width*.37f,f,10),cooler);}
 if(name=="보건실"){var box=B("보건실 응급 보급함",P(x+width*.3f,f,6)+Vector3.up*.9f,new Vector3(.38f,.3f,.25f),2,0);Fixture("응급 보급함 챙기기",SchoolFixtureKind.Supply,P(x+width*.3f,f,5.6f),box);}
 if(name=="교무실"){var phone=B("교내 안내 방송기",P(x+width*.32f,f,11)+Vector3.up*.82f,new Vector3(.3f,.12f,.25f),3,0);Fixture("안내 방송 소리로 유인",SchoolFixtureKind.Alarm,P(x+width*.32f,f,10),phone,"교무실 안내 방송이 학교에 울린다.");}}
}
}

