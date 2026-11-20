using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
using static Sightline.Chapter2;

namespace Sightline
{
    internal sealed class StorySet
    {
        internal static readonly Vector3 SchoolSeat=new Vector3(1200.1f,0,-1.52f);
        internal static readonly Vector3 HomeStart=new Vector3(1250,0,-2);
        internal static readonly Vector3 CarSeat=new Vector3(1300,0,0);

        internal static readonly Vector3 DeskContact=new Vector3(113.75f,.03f,-.9f);
        internal readonly Actor Teacher,Clerk;
        readonly Dictionary<string,GameObject> sets=new Dictionary<string,GameObject>();
        readonly List<Transform> students=new List<Transform>();
        readonly Actor uncle;
        readonly Transform classroomChalk,gift;
        float chalkStart=-100;
        readonly Color wood=new Color(.48f,.37f,.26f), wall=new Color(.84f,.83f,.77f), green=new Color(.25f,.36f,.31f);

        internal StorySet()
        {
            StartSet("school");
            SchoolInterior.Build();
            Box("학교 칠판",new Vector3(1200,1.65f,5.86f),new Vector3(4.8f,1.28f,.07f),new Color(.09f,.19f,.15f));
            Text("진로 활동\n내가 해 보고 싶은 일\n월요일까지",new Vector3(1200,1.75f,5.80f),.043f,Quaternion.identity);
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
                if(row==0&&(col==2||col==3))continue;
                Table(x,z,.73f,.8f,.54f);
                Chair(x,z-.52f);
                students.Add(SeatedStudent(new Vector3(x,0,z-.52f),row*4+col));
            }
            Table(1200.1f,-1f,.73f,.8f,.54f);
            Chair(1200.1f,-1.52f);
            Table(1201.75f,-1f,.73f,.8f,.54f);
            Chair(1201.75f,-1.52f);
            Paper("진로 활동지",new Vector3(1200.1f,.77f,-1f),"내가 해 보고 싶은 일\n\n____________________");
            EndSet();

            StartSet("home");
            Room(1250,11,10);
            Table(1248f,1.4f,.76f,2.2f,1.1f);
            Chair(1248, .55f);
            Paper("진학 상담 안내문",new Vector3(1247.6f,.80f,1.4f),"중3 의대 준비반\n학생 이도윤\n상담 예약 완료");
            StoryMaterials.Apply(Box("도윤의 책상",new Vector3(1252.6f,.76f,-.1f),new Vector3(1.7f,.08f,.76f),wood),1);
            DetailModels.ChairLegs(1252.6f,-.1f,0,.72f,.7f,.29f);
            Chair(1252.6f,-.8f);
            gift=Box("포장할 선물",new Vector3(1252.6f,.85f,-.12f),new Vector3(.38f,.045f,.28f),new Color(.64f,.47f,.32f));
            Paper("네 컷과 샤프",new Vector3(1252.1f,.82f,-.13f),"민재에게\n빌려준 거 부러뜨려서 미안.");
            Finish(Box("냉장고",new Vector3(1246.1f,1.02f,3.8f),new Vector3(1.1f,2.04f,.72f),wall),
                PhotoArt.Surface.Shutter,1,1,wall);
            RefrigeratorSchedule();
            Table(1252f,3.8f,.8f,1.2f,.6f);
            DetailModels.Tube("망원경 경통",new Vector3(1252f,1.25f,3.63f),new Vector3(1252f,1.4f,4.2f),.095f,new Color(.25f,.29f,.28f));
            for(int side=-1;side<=1;side++)
                DetailModels.Tube("망원경 삼각대",new Vector3(1252f,1.28f,3.75f),new Vector3(1252f+side*.23f,.82f,3.5f),.022f,wood);
            Table(1248,-3.2f,.48f,1.4f,.65f);
            Box("충전 중인 휴대폰",new Vector3(1248,.54f,-3.2f),new Vector3(.082f,.014f,.16f),new Color(.05f,.07f,.07f));
            StoryMaterials.Apply(Box("침대",new Vector3(1253,.29f,-3.4f),new Vector3(1.4f,.55f,2.2f),wood),1);
            Box("이불",new Vector3(1253,.6f,-3.35f),new Vector3(1.35f,.12f,1.65f),new Color(.37f,.49f,.48f));
            StoryMaterials.Apply(Box("주방 하부장",new Vector3(1248.1f,.43f,4.42f),
                new Vector3(2.6f,.86f,.64f),wall),0);
            Box("주방 상판",new Vector3(1248.1f,.9f,4.42f),new Vector3(2.65f,.06f,.68f),new Color(.64f,.66f,.64f));
            Box("싱크볼",new Vector3(1248.6f,.94f,4.4f),new Vector3(.52f,.025f,.42f),green);
            DetailModels.Tube("싱크 수전",new Vector3(1248.6f,.95f,4.65f),new Vector3(1248.6f,1.15f,4.65f),.025f,green);
            for(int shelf=0;shelf<3;shelf++)
            {
                StoryMaterials.Apply(Box("도윤의 책장",new Vector3(1254.7f,.4f+shelf*.5f,.2f),
                    new Vector3(.38f,.045f,1.3f),wood),1);
                for(int book=0;book<6;book++)
                    Box("문제집",new Vector3(1254.7f,.57f+shelf*.5f,-.3f+book*.16f),
                        new Vector3(.28f,.29f,.11f),book%2==0?green:wall);
            }
            Box("침실 가벽",new Vector3(1251.4f,1.5f,-3.3f),new Vector3(.12f,3f,2.65f),wall);

            Box("거실 창틀 위",new Vector3(1252f,2.67f,4.82f),new Vector3(2.2f,.06f,.07f),wall);
            Box("거실 창틀 아래",new Vector3(1252f,1.13f,4.82f),new Vector3(2.2f,.06f,.07f),wall);
            BackgroundRefinement.Home();
            EndSet();

            StartSet("car");
            CarCabin.Build();
            Finish(Box("학교 담장",new Vector3(1300,1f,7f),new Vector3(15f,2f,.4f),wall),
                PhotoArt.Surface.Brick,4,1,Color.white);
            Sign("은하중학교",new Vector3(1300,2.25f,6.72f),.32f,Color.white,green,4);
            Paper("조수석 위 안내문",new Vector3(1300,.99f,1.2f),"학생 이도윤\n진학 상담 예약");
            EndSet();

            Clerk=Person("건물 직원",DeskContact+Vector3.forward*1.1f,green,10);
            Clerk.Pose(Clerk.Root.position,Vector3.back,0);
            Table(DeskContact.x,DeskContact.z+.6f,.88f,1.4f,.55f);
            Box("학원 유선 전화기",DeskContact+new Vector3(.25f,.94f,.55f),
                new Vector3(.22f,.08f,.17f),new Color(.16f,.19f,.18f));
            Paper("데스크 메모",DeskContact+new Vector3(-.24f,.92f,.53f),"이도윤\n수업 후 보호자 동행\n민재와 통화 원하지 않음");
            SetDesk(false);
            uncle=Person("시설 직원",new Vector3(145,0,-1),green,17);
            uncle.Show(false);
        }

        void StartSet(string name)
        {
            var item=new GameObject("이야기 공간 "+name);
            sets.Add(name,item);
            BuildParent=item.transform;
        }
        void EndSet(){BuildParent=null;}
        void Room(float x,float width,float depth)
        {
            bool home=x==1250;
            StoryMaterials.Apply(Box("실내 바닥",new Vector3(x,-.14f,0),
                new Vector3(width,.28f,depth),wall,9),home?1:2);
            foreach(int side in new[]{-1,1})
            {
                StoryMaterials.Apply(Box("실내 측벽",new Vector3(x+side*width*.5f,1.6f,0),
                    new Vector3(.15f,3.2f,depth),wall,ObstacleLayer),home?3:0);
                if(home&&side==1){
                    foreach(var section in new[]{new Vector4(1247.7f,1.6f,6.4f,3.2f),new Vector4(1254.3f,1.6f,2.4f,3.2f),new Vector4(1252, .54f,2.2f,1.08f),new Vector4(1252,2.96f,2.2f,.48f)})
                        StoryMaterials.Apply(Box("거실 창 주변 벽",new Vector3(section.x,section.y,5),new Vector3(section.z,section.w,.15f),wall,ObstacleLayer),3);
                    var glazing=Box("거실 투명 창유리",new Vector3(1252,1.9f,4.9f),new Vector3(2.1f,1.5f,.02f),wall);glazing.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("SchoolGlass"));
                    StoryMaterials.Apply(Box("창밖 맞은편 아파트",new Vector3(1254,4,15),new Vector3(8,8,3),wall),0);
                    for(int row=0;row<3;row++)for(int col=0;col<4;col++)Box("맞은편 아파트 창",new Vector3(1251+col*1.8f,1.5f+row*2.2f,13.46f),new Vector3(1.1f,1.2f,.03f),green);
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
            light.type=LightType.Point;light.range=10;light.intensity=1.7f;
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
            Text(words,p+Vector3.up*.009f,.008f,Quaternion.Euler(90,0,0));
        }
        void RefrigeratorSchedule(){
            var sheet=Box("냉장고에 자석으로 붙인 주간 일정표",new Vector3(1246.02f,.95f,3.426f),new Vector3(.48f,.68f,.003f),new Color(.93f,.92f,.86f));
            foreach(float x in new[]{1245.84f,1246.20f})Shape("일정표 고정 자석",PrimitiveType.Sphere,new Vector3(x,1.245f,3.414f),new Vector3(.026f,.026f,.012f),green);
            var print=new GameObject("주간 일정표 인쇄 글씨").AddComponent<TextMesh>();print.transform.SetParent(sheet,true);print.transform.position=new Vector3(1246.02f,.95f,3.418f);
            print.font=KoreanFont;print.fontSize=64;print.characterSize=.01f;print.anchor=TextAnchor.MiddleCenter;print.alignment=TextAlignment.Left;print.lineSpacing=1.15f;print.color=new Color(.12f,.17f,.16f);
            print.text="주간 일정표\n\n월  수학 · 영어\n화  수학 · 영어\n수  영어\n목  수학 · 영어\n금  수학\n토  수학 / 민재 생일";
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
            RenderSettings.ambientLight=which=="school"?new Color(.46f,.49f,.52f):new Color(.65f,.69f,.71f);
            if(which=="school") chalkStart=Time.time;
        }
        internal void SetDesk(bool active)=>Clerk.Show(active);
        internal void SetUncle(bool active,Vector3 p)
        {
            uncle.Pose(p,Vector3.left,0);uncle.Show(active);
        }
        internal Vector3 ActionPoint(string room,int beat)
        {
            if(room=="shop")return new Vector3(1350,0,.35f);
            if(beat==0)return new Vector3(1246.15f,0,2.85f);
            if(beat==1)return new Vector3(1252.6f,0,-.8f);
            if(beat==2||beat==3)return new Vector3(1252f,0,3.05f);
            return new Vector3(1248,0,-2.3f);
        }
        internal void SetStudentActivity(DialogueVoice voice)
        {
            foreach(var pupil in students)SeatedSpeech(pupil,voice.Expression(pupil));
        }
        internal void Beat(string stage,int step)
        {
            if(stage=="Home"&&step>=1)
            {
                gift.localScale=new Vector3(.38f,.055f,.28f);
                gift.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(
                    PhotoArt.GetSurface(PhotoArt.Surface.Concrete),new Color(.69f,.51f,.34f));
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
