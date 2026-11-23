using System.Collections.Generic;
using UnityEngine;

namespace Sightline
{
    internal sealed class ClassicFigure
    {
        static readonly Dictionary<string,Texture2D[][]> views=new Dictionary<string,Texture2D[][]>();
        static readonly float[] staffHeights={1.75f,1.58f,1.73f,1.68f,1.64f,1.76f,1.61f,1.72f,
            1.55f,1.77f,1.64f,1.71f,1.64f,1.75f,1.60f,1.70f};
        readonly MeshRenderer renderer;
        readonly MaterialPropertyBlock motion=new MaterialPropertyBlock();
        readonly Transform visualRoot;
        readonly float height;
        Quaternion heading;
        float speaking;
        bool seated;
        readonly bool bakedSeated;
        float dread;
        internal void Mutation(int stage){dread=Mathf.Clamp01(stage/5f);visualRoot.localScale=stage>=4?Vector3.one*3:new Vector3(1+dread*.3f,1+dread*.2f,1+dread*.3f);}

        internal Vector3 FaceFocus => visualRoot.position+Vector3.up*(height*visualRoot.localScale.y*.90f-(seated&&!bakedSeated?height*.52f-.46f:0f));

        internal static ClassicFigure Create(Transform root,string role,int variant)
        {
            var (sheet,row,meters)=role is "건물 직원" or "시설 직원" ? StaffFigure(variant) : role switch
            {
                "외삼촌"=>("UncleTurnaround",0,1.76f),
                "경찰관"=>("PoliceTurnaround",0,1.75f),
                "목격한 아이"=>("WitnessKids",variant%2,variant%2==0?1.38f:1.32f),
                "한서진"=>("SeojinWatcher",0,1.66f),
                "박은주"=>("StaffTurnaround3",0,1.64f),
                "수학 선생님"=>("MathTeacher",1,1.66f),
                "분식집 사장님"=>("SnackOwner",0,1.66f),
                "단지 관리인"=>("EstateCaretaker",0,1.66f),
                "윤민재"=>("Students",1,1.66f),
                "이도윤"=>("Students",0,1.66f),
                "수업 중인 학생"=>(variant%2==0?"StudentSeatedBoys":"StudentSeatedGirls",(variant/2)%2,1.22f),
                _=>("",0,0f)
            };
            if(sheet.Length==0) return null;
            int rows=sheet=="PoliceTurnaround"||sheet=="UncleTurnaround"||sheet=="MarketEmployee"?1:sheet.StartsWith("StaffTurnaround")?4:2;
            var maps=Views(sheet,rows);
            if(maps==null) return null;
            var rest=FigureVolume.From(maps[row],meters);
            if(rest==null||rest.Mesh.vertexCount==0) return null;
            return new ClassicFigure(root,rest,meters,role=="수업 중인 학생");
        }

        ClassicFigure(Transform root,FigureVolume.Pose rest,float height,bool bakedSeated)
        {
            this.height=height;this.bakedSeated=bakedSeated;
            var item=new GameObject("초기 디자인 입체 몸체",typeof(MeshRenderer),typeof(MeshFilter));
            visualRoot=item.transform;
            visualRoot.SetParent(root,false);
            heading=root.rotation;
            var mesh=item.GetComponent<MeshFilter>();
            renderer=item.GetComponent<MeshRenderer>();
            mesh.sharedMesh=rest.Mesh;
            renderer.sharedMaterial=rest.Surface;
            var expanded=rest.Mesh.bounds;expanded.Expand(new Vector3(0,0,.8f));renderer.localBounds=expanded;
        }

        internal void SetSeated(bool value) => seated=value;

        internal void Animate(Quaternion target,float walk,float cycle,DialogueVoice.Face speech)
        {
            heading=Quaternion.RotateTowards(heading,target,Mathf.Max(1f,Time.deltaTime*680f));
            speaking=Mathf.Lerp(speaking,speech.Open,1f-Mathf.Exp(-28f*Time.deltaTime));
            var gesture=speech.Gesture;
            visualRoot.rotation=heading*Quaternion.Euler(gesture.Nod*.43f,0,
                gesture.Tilt*.38f+Mathf.Sin(cycle)*walk*1.25f+dread*5);
            visualRoot.localPosition=Vector3.up*(Mathf.Sin(cycle*2)*walk*.012f);
            motion.SetFloat("_Walking",walk);
            motion.SetFloat("_Seated",seated&&!bakedSeated?1:0);
            motion.SetFloat("_StepCycle",cycle);
            motion.SetVector("_Mouth",new Vector4(speaking,speech.Round,speech.Closed,0));
            motion.SetFloat("_Dread",dread);
            renderer.SetPropertyBlock(motion);
        }

        static (string Sheet,int Row,float Height) StaffFigure(int site) =>
            site switch
            {
                4=>("MarketEmployee",0,1.62f),
                >=5 and <=14 => StaffRow(site-5),
                >=16 and <=21 => StaffRow(site-6),
                _=>("",0,0f)
            };

        static (string Sheet,int Row,float Height) StaffRow(int index) =>
            ("StaffTurnaround"+index/4,index%4,staffHeights[index]);

        static void ClearStudioBackground(Color[] pixels,int width,int height)
        {
            // Some generated cutouts retain a near-white background with high alpha.
            // Only remove neutral highlights that connect to the outside of the tile.
            bool White(Color c,bool head)=>Mathf.Min(c.r,Mathf.Min(c.g,c.b))>(head?.77f:.952f) &&
                Mathf.Max(c.r,Mathf.Max(c.g,c.b))-Mathf.Min(c.r,Mathf.Min(c.g,c.b))<(head?.06f:.023f);
            var pending=new Queue<int>();
            var visited=new bool[pixels.Length];
            void Enqueue(int at)
            {
                if(visited[at]) return;
                visited[at]=true;
                if(pixels[at].a<.45f||White(pixels[at],at/width>height*.847f)) pending.Enqueue(at);
            }
            for(int x=0;x<width;x++) { Enqueue(x); Enqueue((height-1)*width+x); }
            for(int y=1;y<height-1;y++) { Enqueue(y*width); Enqueue((y+1)*width-1); }
            while(pending.Count>0)
            {
                int at=pending.Dequeue(),x=at%width,y=at/width;
                pixels[at].a=0;
                if(x>0) Enqueue(at-1);
                if(x+1<width) Enqueue(at+1);
                if(y>0) Enqueue(at-width);
                if(y+1<height) Enqueue(at+width);
            }
        }

        static Texture2D[][] Views(string name,int rowCount)
        {
            if(views.TryGetValue(name,out var existing)) return existing;
            var atlas=PhotoArt.Load(name);
            if(atlas==null) return null;
            var maps=new Texture2D[rowCount][];
            int cellWidth=atlas.width/4,cellHeight=atlas.height/rowCount;
            for(int row=0;row<rowCount;row++)
                maps[row]=new Texture2D[4];
            for(int row=0;row<rowCount;row++)
            for(int col=0;col<4;col++)
            {
                int left=col*cellWidth+2,bottom=(rowCount-1-row)*cellHeight+2;
                int width=cellWidth-4,height=cellHeight-4;
                var pixels=atlas.GetPixels(left,bottom,width,height);
                if(name=="StaffTurnaround3") ClearStudioBackground(pixels,width,height);
                if(name=="StaffTurnaround1")
                    for(int i=0;i<pixels.Length;i++) pixels[i].a=Mathf.InverseLerp(.90f,.979f,pixels[i].a);
                int x0=width,y0=height,x1=-1,y1=-1;
                for(int x=0;x<width;x++)
                for(int y=0;y<height;y++)
                {
                    if(pixels[x+y*width].a<.46f) continue;
                    x0=Mathf.Min(x0,x);y0=Mathf.Min(y0,y);
                    x1=Mathf.Max(x1,x);y1=Mathf.Max(y1,y);
                }
                if(x1<x0||y1<y0) continue;
                int croppedWidth=x1-x0+1,croppedHeight=y1-y0+1;
                var cropped=new Color[croppedWidth*croppedHeight];
                for(int y=0;y<croppedHeight;y++)
                    System.Array.Copy(pixels,(y+y0)*width+x0,cropped,y*croppedWidth,croppedWidth);
                var tile=new Texture2D(croppedWidth,croppedHeight,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
                tile.SetPixels(cropped);
                tile.Apply(true,false);
                maps[row][col]=tile;
            }
            Object.Destroy(atlas);
            views.Add(name,maps);
            return maps;
        }
    }
}

