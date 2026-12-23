using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
using static Sightline.Chapter2;

namespace Sightline
{
    internal sealed partial class StorySet
    {
        internal static readonly Vector3 SchoolSeat=new Vector3(1200.1f,0,-1.52f);
        internal static readonly Vector3 HomeStart=new Vector3(1250,0,-2);
        internal static readonly Vector3 CarSeat=new Vector3(1300,0,0);

        internal static readonly Vector3 DeskContact=new Vector3(113.75f,.03f,-.9f);
        internal readonly Actor Teacher,Clerk;
        readonly Dictionary<string,GameObject> sets=new Dictionary<string,GameObject>();
        readonly List<Transform> students=new List<Transform>();
        readonly Actor uncle;
        internal Transform UncleRoot=>uncle.Root;
        readonly Transform classroomChalk,gift,bow;
        float chalkStart=-100;
        readonly Color wood=new Color(.48f,.37f,.26f), wall=new Color(.84f,.83f,.77f), green=new Color(.25f,.36f,.31f);

        internal StorySet()
        {
            StartSet("school");
            SchoolInterior.Build();
            Box("학교 칠판",new Vector3(1200,1.65f,5.86f),new Vector3(4.8f,1.28f,.07f),new Color(.09f,.19f,.15f));
            Text("진로 활동\n내가 해 보고 싶은 일\n목요일까지",new Vector3(1200,1.75f,5.80f),.043f,Quaternion.identity);
            Teacher=Person("박은주",new Vector3(1199.6f,0,4.95f),green);
            Teacher.Pose(Teacher.Root.position,Vector3.back,0);
            classroomChalk=Box("떨어지는 분필",new Vector3(1199.75f,1.1f,4.7f),
                new Vector3(.012f,.06f,.012f),Color.white);
            var handout=Box("담임이 나눠 주는 활동지",Teacher.Root.position+new Vector3(.18f,1.02f,-.12f),
                new Vector3(.23f,.30f,.008f),wall);
            handout.SetParent(Teacher.Root,true);
            for(int row=0;row<3;row++)
            for(int col=0;col<4;col++)
            {
                float x=1196.8f+col*1.65f,z=-1+row*1.8f;
                // Leave the player's desk and the friend's place open.
                if(row==0&&(col==2||col==3)||row==1&&col==3)continue;
                Table(x,z,.73f,.8f,.54f);
                Chair(x,z-.52f);
                students.Add(SeatedStudent(new Vector3(x,0,z-.52f),row*4+col));
                if((row+col)%2==1)ClassFurniture.PencilCase(new Vector3(x+.306f,.753f,z-.047f),row*4+col);
                if(row==2&&col==1||row==1&&col==3)ClassFurniture.Drink(new Vector3(x-.283f,.753f,z+.18f),row+col);
                if((row+col)%3==0)SceneProps.Put("school-backpack",new Vector3(x-.506f,.004f,z-.196f),.448f,124+col*19);
            }
            Table(1200.1f,-1f,.73f,.8f,.54f);
            Chair(1200.1f,-1.52f);
            Table(1201.75f,-1f,.73f,.8f,.54f);
            Chair(1201.75f,-1.52f);
            ClassFurniture.PencilCase(new Vector3(1202.048f,.753f,-1.023f),6);
            Table(1201.75f,.8f,.73f,.8f,.54f);
            Chair(1201.75f,.28f);
            SchoolPieces();
            Paper("진로 활동지",new Vector3(1200.1f,.757f,-1f),"내가 해 보고 싶은 일\n\n____________________");
            EndSet();

            StartSet("home");
            Room(1250,11,10);
            BackgroundRefinement.Home();
            Paper("진학 상담 안내문",new Vector3(1247.72f,.778f,1.51f),"중3 의대 준비반\n학생 이도윤\n상담 예약 완료");
            gift=Box("포장할 선물",new Vector3(1252.6f,.832f,-.12f),new Vector3(.38f,.045f,.28f),new Color(.64f,.47f,.32f));
            bow=ParcelFinish.Tie(gift.position);
            Paper("네 컷과 샤프",new Vector3(1252.1f,.811f,-.13f),"민재에게\n생일 축하해!   도윤이가");
            RefrigeratorSchedule();
            EndSet();

            StartSet("car");
            CarCabin.Build();CarPieces();
            EndSet();

            Clerk=Person("건물 직원",DeskContact+Vector3.forward*1.1f,green,10);
            Clerk.Pose(Clerk.Root.position,Vector3.back,0);
            Table(DeskContact.x,DeskContact.z+.6f,.88f,1.4f,.55f);
            ReceptionPhone();SnackPieces();
            Paper("데스크 메모",DeskContact+new Vector3(-.24f,.92f,.53f),"이도윤\n수업 후 보호자 동행\n민재와 통화 원하지 않음");
            SetDesk(false);
            uncle=Person("외삼촌",new Vector3(145,0,-1),green,17);
            uncle.Show(false);
        }

        void StartSet(string name)
        {
            var item=new GameObject("이야기 공간 "+name);
            sets.Add(name,item);
            BuildParent=item.transform;
        }
        void EndSet(){
            Physics.SyncTransforms();
            FloorFinish.Shade(BuildParent);
            BuildParent=null;
        }
        void Room(float x,float width,float depth)
        {
            bool home=x==1250;
            StoryMaterials.Apply(Box("실내 바닥",new Vector3(x,-.14f,0),
                new Vector3(width,.28f,depth),wall,9),home?1:2);
            if(home)StreetFinish.Wrap(BuildParent.Find("실내 바닥"),"laminate_floor_03",3.34f);
            foreach(int side in new[]{-1,1})
            {
                StoryMaterials.Apply(Box("실내 측벽",new Vector3(x+side*width*.5f,1.6f,0),
                    new Vector3(.15f,3.2f,depth),wall,ObstacleLayer),home?3:0);
                if(home&&side==1){
                    foreach(var section in new[]{new Vector4(1247.7f,1.6f,6.4f,3.2f),new Vector4(1254.3f,1.6f,2.4f,3.2f),new Vector4(1252, .54f,2.2f,1.08f),new Vector4(1252,2.96f,2.2f,.48f)})
                        StoryMaterials.Apply(Box("거실 창 주변 벽",new Vector3(section.x,section.y,5),new Vector3(section.z,section.w,.15f),wall,ObstacleLayer),3);
                    var glazing=Box("거실 투명 창유리",new Vector3(1252,1.9f,4.9f),new Vector3(2.1f,1.5f,.02f),wall);glazing.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("SchoolGlass"));
                    SceneProps.Put("apartment-tower-block",new Vector3(1244.5f,-8.9f,25),27.8f,166);
                    SceneProps.Put("modern-apartment-building",new Vector3(1262.3f,-8.9f,24),21.56f,196);
                    SceneProps.Put("apartment-tower-block",new Vector3(1252.46f,-8.9f,40.3f),32.4f,189);
                    var terrace=Box("발코니 외부 난간",new Vector3(1252,1.292f,5.629f),new Vector3(3.596f,.042f,.065f),green);
                    for(int i=0;i<20;i++)Box("난간 세로대",new Vector3(1250.37f+i*.171f,.762f,5.629f),new Vector3(.018f,1.033f,.02f),green);
                    StreetTree.Build(1248.75f,11.47f,-8.9f,11.588f);
                    StreetTree.Build(1256.19f,13.613f,-8.9f,12.67f);
                }else StoryMaterials.Apply(Box("실내 앞뒤 벽",new Vector3(x,1.6f,side*depth*.5f),new Vector3(width,3.2f,.15f),wall,ObstacleLayer),home?3:0);
                Box("벽 하단 걸레받이",new Vector3(x+side*(width*.5f-.10f),.055f,0),
                    new Vector3(.04f,.11f,depth),home?wood:green);
                Box("벽 하단 가로 걸레받이",new Vector3(x,.055f,side*(depth*.5f-.10f)),
                    new Vector3(width,.11f,.04f),home?wood:green);
                if(!home)
                {
                    StoryMaterials.Apply(Box("교실 하단 보호판",new Vector3(x+side*(width*.5f-.09f),.52f,0),
                        new Vector3(.025f,1.04f,depth),wall),0);
                    Box("교실 허리 몰딩",new Vector3(x+side*(width*.5f-.11f),1.06f,0),
                        new Vector3(.04f,.04f,depth),green);
                }
            }
            StoryMaterials.Apply(Box("실내 천장",new Vector3(x,3.25f,0),new Vector3(width,.15f,depth),wall),0);
            if(home)return;
            for(int i=-1;i<=1;i++)
            {
                var panel=Box("형광등",new Vector3(x+i*2.4f,3.13f,.8f),new Vector3(1.35f,.04f,.22f),Color.white);
                var glow=TexturedMaterial(null,Color.white);
                glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",Color.white*.65f);
                panel.GetComponent<MeshRenderer>().sharedMaterial=glow;
            }
            var light=new GameObject("실내 간접 조명").AddComponent<Light>();
            light.transform.SetParent(BuildParent,false);
            light.transform.position=new Vector3(x,2.6f,0);
            light.type=LightType.Point;light.range=10;light.intensity=home?.285f:1.7f;
            light.color=home?new Color(1,.94f,.84f):new Color(.96f,.98f,1);
        }
        void Table(float x,float z,float height,float width,float depth)
        {
            if(x>1190&&x<1210){SchoolInterior.Desk(x,z,height,width,depth);return;}
            StoryMaterials.Apply(Box("이야기 책상 상판",new Vector3(x,height,z),new Vector3(width,.065f,depth),wood),1);
            DetailModels.ChairLegs(x,z,0,height-.035f,width*.42f,depth*.36f);
        }
        void Chair(float x,float z)
        {
            if(x>1190&&x<1210){SchoolInterior.Chair(x,z);return;}
            Box("의자 좌판",new Vector3(x,.44f,z),new Vector3(.46f,.06f,.43f),green);
            Box("의자 등받이",new Vector3(x,.76f,z-.36f),new Vector3(.42f,.38f,.055f),green);
            DetailModels.ChairLegs(x,z,0,.41f,.17f,.17f);
        }
        void Paper(string name,Vector3 p,string words)
        {
            Box(name,p,new Vector3(.27f,.008f,.34f),new Color(.92f,.90f,.81f));
            Text(words,p+Vector3.up*.005f,.0035f,Quaternion.Euler(90,0,0));
        }
        void RefrigeratorSchedule(){
            var sheet=Box("냉장고에 자석으로 붙인 주간 일정표",new Vector3(1246.02f,.95f,3.489f),new Vector3(.48f,.68f,.003f),new Color(.93f,.92f,.86f));
            foreach(float x in new[]{1245.84f,1246.20f})Shape("일정표 고정 자석",PrimitiveType.Sphere,new Vector3(x,1.245f,3.481f),new Vector3(.026f,.026f,.012f),green);
            var print=new GameObject("주간 일정표 인쇄 글씨").AddComponent<TextMesh>();print.transform.SetParent(sheet,true);print.transform.position=new Vector3(1246.02f,.95f,3.485f);
            print.font=KoreanFont;print.fontSize=64;print.characterSize=.007f;print.anchor=TextAnchor.MiddleCenter;print.alignment=TextAlignment.Left;print.lineSpacing=1.15f;print.color=new Color(.12f,.17f,.16f);
            print.text="주간 일정표\n\n월  수학 · 영어\n화  17:30 민재 생일\n수  영어\n목  수학 · 영어\n금  수학\n토  수학\n다음 화  진학 상담";
            var renderer=print.GetComponent<MeshRenderer>();renderer.sharedMaterial=WorldText;
            var bounds=renderer.bounds;float scale=Mathf.Min(1,.405f/Mathf.Max(.001f,bounds.size.x),.56f/Mathf.Max(.001f,bounds.size.y));print.transform.localScale*=scale;
        }
        void Text(string words,Vector3 p,float size,Quaternion turn)
        {
            var text=new GameObject(words.Split('\n')[0]).AddComponent<TextMesh>();
            if(BuildParent!=null)text.transform.SetParent(BuildParent,true);
            text.transform.SetPositionAndRotation(p,turn);
            text.font=KoreanFont;text.fontSize=64;text.characterSize=size;
            text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.text=words;
            text.color=size<.02f?new Color(.12f,.15f,.14f):new Color(.77f,.82f,.76f);
            text.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
        }
        internal void Show(string which)
        {
            foreach(var pair in sets)pair.Value.SetActive(pair.Key==which);
            SetDesk(false);uncle.Show(false);
            Daylight.Set(which=="home"?new Color(.394f,.415f,.44f):which=="school"?new Color(.46f,.49f,.52f):new Color(.65f,.69f,.71f));
            chalkStart=-1;invitation.gameObject.SetActive(false);phoneGrip.localPosition=new Vector3(-.071f,.068f,0);phoneGrip.localRotation=Quaternion.identity;
        }
        internal void SetDesk(bool active)=>Clerk.Show(active);
        internal void SetUncle(bool active,Vector3 p)
        {
            uncle.Pose(p,Vector3.right,0);uncle.Show(active);
        }
        internal Vector3 ActionPoint(string room,int beat)
        {
            if(room=="shop")return new Vector3(1350,0,.35f);
            if(beat==0)return new Vector3(1246.15f,0,2.33f);
            if(beat==1)return new Vector3(1252.6f,0,-1.44f);
            if(beat==2||beat==3)return new Vector3(1252f,0,3.05f);
            return new Vector3(1248,0,-2.3f);
        }
        internal void SetStudentActivity(DialogueVoice voice)
        {
            foreach(var pupil in students)SeatedSpeech(pupil,voice.Expression(pupil));
        }
        internal void Beat(string stage,int step)
        {
            beatTime=Time.time;
            carPapers.gameObject.SetActive(stage=="CarRide");
            if(stage=="Home"){
                bool wrapped=step>=1;
                bow.gameObject.SetActive(wrapped);
                gift.localScale=new Vector3(.38f,wrapped?.055f:.045f,.28f);
            }
        }

        internal void Animate(DialogueVoice voice,Vector3 viewer)
        {
            SetStudentActivity(voice);
            foreach(var actor in new[]{Teacher,Clerk,uncle})
            {
                actor.Speech(voice.Expression(actor.Root));actor.Animate();
            }
        }
    }
}