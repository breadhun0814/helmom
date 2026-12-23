using System.Collections.Generic;
using UnityEngine;

namespace Sightline
{
    internal sealed partial class ClassicFigure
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
        readonly float idlePhase;
        static Mesh motherHead;

        internal void AttachHead(Transform pivot)
        {
            var filter=visualRoot.GetComponent<MeshFilter>();
            if(motherHead==null)
            {
                motherHead=Object.Instantiate(filter.sharedMesh);
                var v=motherHead.vertices;
                var indices=motherHead.triangles;
                var kept=new List<int>();
                for(int i=0;i<indices.Length;i+=3)
                    if(v[indices[i]].y>1.405f && v[indices[i+1]].y>1.405f && v[indices[i+2]].y>1.405f)
                        kept.AddRange(new[]{indices[i],indices[i+1],indices[i+2]});
                motherHead.triangles=kept.ToArray();
            }
            filter.sharedMesh=motherHead;
            visualRoot.SetParent(pivot,false);
            visualRoot.localPosition=Vector3.down*1.54f;
        }

        internal void Speak(DialogueVoice.Face speech,float fear)
        {
            speaking=Mathf.Lerp(speaking,speech.Open,1f-Mathf.Exp(-28f*Time.deltaTime));
            motion.SetVector("_Mouth",new Vector4(speaking,speech.Round,speech.Closed,0));
            motion.SetFloat("_Dread",fear);
            renderer.SetPropertyBlock(motion);
        }
        float dread;
        internal void Mutation(int stage){dread=Mathf.Clamp01(stage/5f);visualRoot.localScale=stage>=4?Vector3.one*3:new Vector3(1+dread*.3f,1+dread*.2f,1+dread*.3f);}

        internal Vector3 FaceFocus => visualRoot.position+Vector3.up*(height*visualRoot.localScale.y*.90f-(seated&&!bakedSeated&&seatedLegs==null?height*.52f-.46f:0f));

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
            var rest=FigureVolume.From(maps[row],meters,sheet+row);
            if(rest==null||rest.Mesh.vertexCount==0) return null;
#if HELMOM_QA
            if(sheet.StartsWith("StudentSeated") && loggedSeats.Add(sheet+row)){
                var verts=rest.Mesh.vertices;
                string desc="CONTACT "+sheet+row;
                foreach(float y in new[]{.36f,.405f,.425f,.44f,.455f,.47f,.49f,.52f,.58f,.66f,.75f,.85f}){
                    float lo=2,hi=-2;
                    foreach(var pt in verts)if(Mathf.Abs(pt.y-y)<.01f){lo=Mathf.Min(lo,pt.z);hi=Mathf.Max(hi,pt.z);}
                    desc+=" "+y+"["+lo.ToString("F3")+","+hi.ToString("F3")+"]";
                }
                Debug.Log(desc);
            }
#endif
            var figure=new ClassicFigure(root,rest,meters,role=="수업 중인 학생");
            if(role=="윤민재")figure.FitUniform();
            if(role=="수업 중인 학생")figure.DressStudent(variant,rest);
            return figure;
        }

#if HELMOM_QA
        static readonly System.Collections.Generic.HashSet<string> loggedSeats=new System.Collections.Generic.HashSet<string>();
#endif
        ClassicFigure(Transform root,FigureVolume.Pose rest,float height,bool bakedSeated)
        {
            this.height=height;this.bakedSeated=bakedSeated;
            idlePhase=Mathf.Repeat(root.GetInstanceID()*.347f,6.283f);
            var item=new GameObject(rest.Mesh.name,typeof(MeshRenderer),typeof(MeshFilter));
            visualRoot=item.transform;
            visualRoot.SetParent(root,false);
            heading=root.rotation;
            var mesh=item.GetComponent<MeshFilter>();
            renderer=item.GetComponent<MeshRenderer>();
            mesh.sharedMesh=rest.Mesh;
            renderer.sharedMaterial=rest.Surface;
            var expanded=rest.Mesh.bounds;expanded.Expand(new Vector3(0,0,.8f));renderer.localBounds=expanded;
        }

        Transform seatedLegs;
        Mesh standingMesh,upperMesh;
        void FitUniform(){
            var filter=visualRoot.GetComponent<MeshFilter>();
            standingMesh=filter.sharedMesh;
            upperMesh=Object.Instantiate(standingMesh);
            upperMesh.name="민재 착석 교복 상의";
            var v=upperMesh.vertices;
            var tris=upperMesh.triangles;
            var keep=new List<int>();
            float seam=height*.475f;
            for(int k=0;k<tris.Length;k+=3){
                int a=tris[k],b=tris[k+1],c=tris[k+2];
                bool cuff=Mathf.Abs(v[a].x)>.169f&&v[a].y>seam-.071f;
                if(!cuff&&Mathf.Max(v[a].y,Mathf.Max(v[b].y,v[c].y))<seam)continue;
                keep.Add(a);keep.Add(b);keep.Add(c);
            }
            // Bring the forearms forward, with a gradual transition from the upper sleeve.
            float joint=height*.598f;
            for(int i=0;i<v.Length;i++){
                Vector3 p=v[i];
                float lateral=Mathf.InverseLerp(.152f,.208f,Mathf.Abs(p.x));
                float elbow=Mathf.InverseLerp(joint+.076f,joint-.047f,p.y);
                float hand=Mathf.InverseLerp(joint,joint-.224f,p.y);
                if(lateral<=0 || elbow<=0)continue;
                var pivot=new Vector3(p.x,joint,-.028f);
                Vector3 bent=pivot+Quaternion.Euler(-66f*elbow,0,0)*(p-pivot);
                bent.x-=Mathf.Sign(p.x)*hand*.078f;
                bent.z+=.032f*elbow;
                bent.y-=.018f*hand;
                v[i]=Vector3.Lerp(p,bent,Mathf.SmoothStep(0,1,lateral));
            }
            upperMesh.vertices=v;
            upperMesh.triangles=keep.ToArray();
            upperMesh.RecalculateBounds();upperMesh.RecalculateNormals();
            seatedLegs=new GameObject("민재의 착석 하체").transform;
            seatedLegs.SetParent(visualRoot.parent,false);
            var wear=PhotoArt.Wear;
            var pants=PlayerBody.Fabric(wear[0],new Color(.41f,.45f,.5f));
            var shoe=PlayerBody.Fabric(wear[2],new Color(.34f,.36f,.37f));
            var sole=PlayerBody.Fabric(wear[5],new Color(.65f,.68f,.69f));
            foreach(int side in new[]{-1,1}){
                var hand=new GameObject("민재의 손목").transform;hand.SetParent(seatedLegs,false);
                hand.localPosition=new Vector3(side*.124f,.64f,.132f);
                hand.localRotation=Quaternion.FromToRotation(Vector3.down,new Vector3(-side*.279f,-.252f,1).normalized)*Quaternion.Euler(0,side*7f,0);
                hand.localScale=Vector3.one*.88f;
                HumanHead.Hands(hand,side,PlayerBody.Fabric(null,new Color(.759f,.579f,.477f)));
                var cuff=GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
                cuff.SetParent(seatedLegs,false);
                cuff.GetComponent<Collider>().enabled=false;Object.Destroy(cuff.GetComponent<Collider>());
                cuff.GetComponent<Renderer>().sharedMaterial=PlayerBody.Fabric(null,new Color(.331f,.335f,.363f));
                cuff.localPosition=new Vector3(side*.146f,.669f,.071f);
                cuff.localRotation=Quaternion.Euler(17,-side*21,0);
                cuff.localScale=new Vector3(.088f,.081f,.161f);
                var leg=new WalkLeg(seatedLegs,side,pants,shoe,sole);
                leg.Pose(0,0,.55f,Vector3.forward,true,false);
            }
            var waist=GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            waist.SetParent(seatedLegs,false);
            waist.GetComponent<Collider>().enabled=false;Object.Destroy(waist.GetComponent<Collider>());
            waist.GetComponent<Renderer>().sharedMaterial=pants;
            waist.localPosition=new Vector3(0,.548f,-.059f);waist.localScale=new Vector3(.35f,.19f,.281f);
            seatedLegs.gameObject.SetActive(false);
        }
        internal float SchoolPitch,SchoolTurn;
        internal void SetSeated(bool value){
            SchoolPitch=SchoolTurn=0;
            seated=value;
            if(seatedLegs==null)return;
            seatedLegs.gameObject.SetActive(value);
            visualRoot.GetComponent<MeshFilter>().sharedMesh=value?upperMesh:standingMesh;
        }

        internal void Animate(Quaternion target,float walk,float cycle,DialogueVoice.Face speech)
        {
            heading=Quaternion.RotateTowards(heading,target,Mathf.Max(1f,Time.deltaTime*680f));
            speaking=Mathf.Lerp(speaking,speech.Open,1f-Mathf.Exp(-28f*Time.deltaTime));
            var gesture=speech.Gesture;
            visualRoot.rotation=heading*Quaternion.Euler(gesture.Nod*.43f,0,
                gesture.Tilt*.38f+Mathf.Sin(cycle)*walk*1.25f+dread*5);
            visualRoot.localPosition=Vector3.up*(Mathf.Sin(cycle*2)*walk*.012f);
            if(bakedSeated)
            {
                // The side views are centered on the full outline including the toes.
                // Put the pelvis over the seat, not the center of the photograph.
                float breath=Mathf.Sin(Time.time*1.72f+idlePhase);
                float lean=deskLean+Mathf.Sin(Time.time*.437f+idlePhase)*.43f;
                lean+=Mathf.Clamp(gesture.Nod,-3,3)*.23f;
                var swivel=Quaternion.Euler(lean,.79f*Mathf.Sin(Time.time*.57f+idlePhase),gesture.Tilt*.105f);
                var pelvis=new Vector3(0,.497f,-.121f);
                visualRoot.localPosition=new Vector3(0,0,.12f)+pelvis-swivel*pelvis;
                visualRoot.localRotation=swivel;
                visualRoot.localScale=new Vector3(frameWidth,1f+.0018f*breath,1);
            }
            if(seated&&seatedLegs!=null){
                visualRoot.localPosition=new Vector3(0,.546f-height*.475f,-.065f);
                var lean=Quaternion.Euler(gesture.Nod*.22f+SchoolPitch,SchoolTurn,gesture.Tilt*.22f);
                visualRoot.rotation=target*lean;
                Vector3 pivot=Vector3.up*(height*.475f);
                visualRoot.localPosition+=pivot-lean*pivot;
            }
            motion.SetFloat("_Walking",walk);
            motion.SetFloat("_Seated",seated&&!bakedSeated&&seatedLegs==null?1:0);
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
            if(atlas==null){
                string file=System.IO.Path.Combine(Application.streamingAssetsPath,"Cast",name+".atlas");
                if(System.IO.File.Exists(file)){
                    atlas=new Texture2D(2,2);
                    if(!ImageConversion.LoadImage(atlas,System.IO.File.ReadAllBytes(file)))return null;
                }
            }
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
                if(name=="StudentSeatedBoys" || name=="StudentSeatedGirls")
                {
                    // Reparameterize the four projections together before hull construction.
                    // Keep soles, head and overall scale fixed, gather the skirt above the seat.
                    float contact=name=="StudentSeatedBoys" ? (row==0?.382f:.386f) : (row==0?.29f:.27f);
                    var fitted=new Color[cropped.Length];
                    for(int y=0;y<croppedHeight;y++)
                    {
                        float h=1.22f*y/(croppedHeight-1);
                        float src=h<.465f ? h*contact/.465f :
                            h<.82f ? Mathf.Lerp(contact,.82f,(h-.465f)/.355f) : h;
                        float sample=Mathf.Clamp(src/1.22f*(croppedHeight-1),0,croppedHeight-1);
                        int lo=(int)sample,hi=Mathf.Min(lo+1,croppedHeight-1);
                        for(int x=0;x<croppedWidth;x++)
                            fitted[y*croppedWidth+x]=Color.Lerp(cropped[lo*croppedWidth+x],cropped[hi*croppedWidth+x],sample-lo);
                    }
                    cropped=fitted;
                }
                if((col==0||col==2)&&!name.StartsWith("StudentSeated")&&name!="SeojinWatcher")
                {
                    // Extend fabric into transparent gaps so the side map cannot place hands between trouser legs.
                    for(int y=(int)(croppedHeight*.23f);y<croppedHeight*.51f;y++)
                    for(int x=(int)(croppedWidth*.44f);x<croppedWidth*.56f;x++)
                    {
                        int at=y*croppedWidth+x;
                        if(cropped[at].a<.8f)
                            cropped[at]=cropped[y*croppedWidth+(int)(croppedWidth*(x<croppedWidth*.5f?.38f:.62f))];
                    }
                }
                if(name=="SnackOwner"&&col==3&&row==0){
                    var old=(Color[])cropped.Clone();
                    for(int y=0;y<croppedHeight;y++){
                        float h=(float)y/croppedHeight;
                        float fade=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.42f,h))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,.54f,h));
                        for(int x=0;x<croppedWidth;x++){
                            float u=(float)x/croppedWidth;
                            float mask=Mathf.Min(Mathf.InverseLerp(.20f,.43f,u),Mathf.InverseLerp(.94f,.63f,u));
                            int src=Mathf.Min(croppedWidth-1,x+Mathf.RoundToInt(croppedWidth*.141f*fade*mask));
                            cropped[y*croppedWidth+x]=old[y*croppedWidth+src];
                        }
                    }
                }
                tile.SetPixels(cropped);
                tile.Apply(true,false);
                int view=(name=="UncleTurnaround"||name=="PoliceTurnaround"||name=="WitnessKids")&&(col==1||col==3)?4-col:col;
                maps[row][view]=tile;
            }
            Object.Destroy(atlas);
            views.Add(name,maps);
            return maps;
        }
    }
}

