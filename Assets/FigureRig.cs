using UnityEngine;

namespace Sightline
{
    internal sealed class FigureRig
    {
        static Texture2D clothGrain,plaid;
        readonly Transform head;
        readonly ClassicFigure classic;
        readonly Sleeve leftArm,rightArm;
        readonly WalkLeg leftLeg,rightLeg;
        readonly ClothLimb torso;
        readonly bool winter;
        readonly float habit;
        readonly Transform upperBody,garment;
        Quaternion visualYaw;
        float walkBlend,lessonBlend,previousCycle;
        float menace;
        internal void SetSeated(bool value) => classic?.SetSeated(value);
        internal void Mutation(int stage)=>classic?.Mutation(stage);
        internal bool UnderPursuit { private get; set; }
        internal Vector3 FaceFocus => classic!=null?classic.FaceFocus:head.position+Vector3.up*.005f;
        readonly float shoulder,hip;
        readonly HumanHead face;
        readonly string role;
        readonly bool seated;
        internal readonly Transform Root;

        internal FigureRig(Transform root,string role,Color fabric,bool seated,int variant=0)
        {
            Root=root; this.role=role; this.seated=seated;
            classic=ClassicFigure.Create(root,role,variant);
            if(classic!=null) return;
            winter=role=="한서진";
            bool girl=role=="수업 중인 학생"&&variant%2==1;
            habit=Mathf.Repeat(root.GetInstanceID()*.347f,6.283f);

            var wear=PhotoArt.Wear;
            var cloth=wear[role=="한서진" || role=="분식집 사장님"?4:1];
            var wool=new Material(Resources.Load<Shader>("CharacterCloth"))
                {mainTexture=cloth!=null?cloth:Cloth(),color=Color.Lerp(fabric,Color.white,.36f)};
            var pants=girl?Material(null,new Color(.16f,.17f,.19f)):
                Material(wear[0]!=null?wear[0]:Cloth(),new Color(.49f,.50f,.51f));
            bool sneakers=role=="윤민재"||role=="수업 중인 학생";
            var shoe=Material(sneakers?wear[2]:wear[5],sneakers?new Color(.81f,.82f,.77f):new Color(.56f,.55f,.53f));
            var sole=Material(wear[5],new Color(.72f,.70f,.67f));
            garment=new GameObject("입체 몸체").transform;
            visualYaw=root.rotation;
            garment.SetParent(root,false);
            upperBody=Joint(garment,"상체",Vector3.zero);
            Material sleeveFabric=wool;
            if(winter)
            {
                garment.localScale=new Vector3(1.24f,1f,1.21f);
                var shader=Resources.Load<Shader>("QuiltedCoat");
                wool=new Material(shader);
                sleeveFabric=new Material(wool);
                sleeveFabric.SetFloat("_Zipper",0f);
                sleeveFabric.SetFloat("_Bands",4f);
            }

            if(girl) wool=new Material(Resources.Load<Shader>("SchoolBlazer")){mainTexture=wear[1]};
            hip=seated?.49f:.905f;
            shoulder=seated?(girl?.94f:.97f):1.36f;
            Part(garment,"골반",new Vector3(0,hip,0),new Vector3(.278f,.24f,.215f),pants);
            torso=winter
                ?new ClothLimb(upperBody,"한서진의 무릎 기장 누빔 패딩",wool,
                    new[]{.079f,.208f,.226f,.241f,.255f,.261f,.244f},
                    new[]{.091f,.153f,.175f,.188f,.211f,.213f,.190f},7)
                :new ClothLimb(upperBody,"3D 의복 실루엣",wool,
                    girl?new[]{.055f,.147f,.167f,.145f,.139f,.155f}:new[]{.060f,.166f,.190f,.169f,.151f,.173f},
                    new[]{.074f,.111f,.139f,.128f,.117f,.130f});
            if(girl)
            {
                var skirtFabric=Material(Plaid(),Color.white);
                skirtFabric.mainTextureScale=new Vector2(2.4f,1.7f);
                var skirt=new ClothLimb(garment,"교복 치마",skirtFabric,
                    new[]{.136f,.171f,.180f,.190f},new[]{.085f,.075f,.062f,.043f});
                skirt.Pose(new Vector3(0,hip+.046f,-.036f),new Vector3(0,hip+.018f,.15f),
                    new Vector3(0,hip-.014f,.384f));
            }
            if(winter) WinterCollar(upperBody);
            if(girl) SchoolRibbon(upperBody);
            if(role=="분식집 사장님")
            {
                var apron=new Material(wool){color=new Color(.23f,.24f,.23f)};
                Apron(upperBody,apron,hip);
            }
            if(!girl&&(role=="수학 선생님"||role=="수업 중인 학생"||role=="윤민재"))
            {
                var collar=Material(null,new Color(.82f,.83f,.79f));
                foreach(int side in new[]{-1,1})
                {
                    var lapel=Part(upperBody,"셔츠 깃",new Vector3(side*.034f,shoulder+.025f,.071f),
                        new Vector3(.050f,.084f,.022f),collar);
                    lapel.localRotation=Quaternion.Euler(-23,side*13,side*27);
                }
            }

            head=new GameObject("독립 머리").transform;
            head.SetParent(upperBody,false);
            head.localPosition=new Vector3(0,shoulder+.182f,.007f);
            if(winter) head.localScale=new Vector3(.87f,1f,.87f);
            face=new HumanHead(head,role,variant);

            leftArm=new Sleeve(upperBody,-1,sleeveFabric,face.Skin,winter);
            rightArm=new Sleeve(upperBody,1,sleeveFabric,face.Skin,winter);
            leftLeg=new WalkLeg(garment,-1,pants,shoe,sole);
            rightLeg=new WalkLeg(garment,1,pants,shoe,sole);
            Pose(0f,0f,0f,default);
        }

        void SchoolRibbon(Transform parent)
        {
            var ribbon=Material(null,new Color(.085f,.103f,.153f));
            Part(parent,"교복 리본 매듭",new Vector3(0,shoulder-.034f,.143f),
                new Vector3(.018f,.017f,.011f),ribbon);
            foreach(int side in new[]{-1,1})
            {
                var bow=Part(parent,"교복 리본 나비매듭",new Vector3(side*.015f,shoulder-.032f,.141f),
                    new Vector3(.029f,.016f,.009f),ribbon);
                bow.localRotation=Quaternion.Euler(0,0,side*15);
                var tail=Part(parent,"교복 리본 끈",new Vector3(side*.012f,shoulder-.075f,.152f),
                    new Vector3(.008f,.077f,.007f),ribbon);
                tail.localRotation=Quaternion.Euler(-8,0,side*17);
            }
        }

        static Texture2D Plaid()
        {
            if(plaid!=null) return plaid;
            const int size=128;
            plaid=new Texture2D(size,size,TextureFormat.RGBA32,true){name="남색과 버건디 체크 교복 원단"};
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                bool thread=(x%64<14)^(y%64<14);
                Color baseColor=thread?new Color(.26f,.185f,.207f):new Color(.16f,.17f,.206f);
                if(x%64==17||y%64==17) baseColor+=new Color(.065f,.04f,.039f);
                pixels[y*size+x]=baseColor*(.89f+.11f*Mathf.PerlinNoise(x*.42f,y*.43f));
            }
            plaid.SetPixels32(pixels);
            plaid.Apply(true,true);
            return plaid;
        }

        void WinterCollar(Transform garment)
        {
            var knit=Material(Cloth(),new Color(.88f,.86f,.80f));
            var lining=Material(Cloth(),new Color(.66f,.51f,.36f));
            Part(garment,"아이보리 목폴라",new Vector3(0,shoulder+.051f,.010f),
                new Vector3(.124f,.079f,.111f),knit);
            foreach(int side in new[]{-1,1})
            {
                var edge=Part(garment,"패딩 후드 안감",new Vector3(side*.101f,shoulder+.039f,-.026f),
                    new Vector3(.084f,.110f,.158f),lining);
                edge.localRotation=Quaternion.Euler(23,side*16,-side*31);
            }
            Part(garment,"접힌 후드 뒷부분",new Vector3(0,shoulder+.025f,-.096f),
                new Vector3(.269f,.131f,.144f),lining);
        }

        static void Apron(Transform garment,Material material,float hip)
        {
            var heights=new[]{hip+.337f,hip+.245f,hip+.10f,hip-.065f,hip-.275f};
            var halfWidths=new[]{.103f,.128f,.171f,.185f,.171f};
            var depth=new[]{.151f,.163f,.161f,.143f,.125f};
            const int cols=7;
            var vertices=new Vector3[heights.Length*cols];
            var uv=new Vector2[vertices.Length];
            var triangles=new int[(heights.Length-1)*(cols-1)*6];
            int cursor=0;
            for(int row=0;row<heights.Length;row++)
            for(int col=0;col<cols;col++)
            {
                float fraction=(float)col/(cols-1);
                float across=fraction*2f-1f;
                int index=row*cols+col;
                vertices[index]=new Vector3(halfWidths[row]*across,heights[row]+.012f*across*across,
                    depth[row]-.037f*across*across);
                uv[index]=new Vector2(fraction,1f-(float)row/(heights.Length-1));
                if(row==0||col==0) continue;
                triangles[cursor++]=index-cols-1;triangles[cursor++]=index-1;triangles[cursor++]=index-cols;
                triangles[cursor++]=index-cols;triangles[cursor++]=index-1;triangles[cursor++]=index;
            }
            var mesh=new Mesh{ name="재단된 천 앞치마",vertices=vertices,uv=uv,triangles=triangles };
            mesh.RecalculateNormals();
            var cloth=Joint(garment,"앞치마",Vector3.zero).gameObject;
            cloth.AddComponent<MeshFilter>().sharedMesh=mesh;
            cloth.AddComponent<MeshRenderer>().sharedMaterial=material;
        }

        static Texture2D Cloth()
        {
            if(clothGrain!=null) return clothGrain;
            const int n=128;
            clothGrain=new Texture2D(n,n,TextureFormat.RGBA32,true) { name="옷감 직조" };
            var pixels=new Color32[n*n];
            for(int y=0;y<n;y++)
            for(int x=0;x<n;x++)
            {
                float thread=(x%3==0?.075f:0)+(y%4==0?.07f:0);
                byte shade=(byte)(255*(.80f+Mathf.PerlinNoise(x*.29f,y*.35f)*.13f-thread));
                pixels[y*n+x]=new Color32(shade,shade,shade,255);
            }
            clothGrain.SetPixels32(pixels);clothGrain.Apply(true,true);
            return clothGrain;
        }

        static Material Material(Texture2D texture,Color color)
        {
            var material=District.TexturedMaterial(texture,color);
            material.SetFloat("_Glossiness",.18f);
            if(texture==clothGrain && texture!=null) material.mainTextureScale=new Vector2(3,3);
            return material;
        }

        static Transform Part(Transform parent,string name,Vector3 local,Vector3 scale,Material material)
        {
            var part=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            part.name=name;
            part.transform.SetParent(parent,false);
            part.transform.localPosition=local;
            part.transform.localScale=scale;
            part.GetComponent<Collider>().enabled=false;
            part.GetComponent<MeshRenderer>().sharedMaterial=material;
            return part.transform;
        }

        static Transform Joint(Transform parent,string name,Vector3 position)
        {
            var joint=new GameObject(name).transform;
            joint.SetParent(parent,false);joint.localPosition=position;
            return joint;
        }

        sealed class Sleeve
        {
            readonly ClothLimb skin;
            readonly Transform palm;
            readonly int side;
            readonly bool padded;

            internal Sleeve(Transform root,int side,Material cloth,Material hands,bool padded)
            {
                this.side=side; this.padded=padded;
                skin=new ClothLimb(root,"입체 교복 소매",cloth,
                    padded?new[]{.095f,.098f,.080f,.066f,.055f}:new[]{.077f,.072f,.058f,.051f,.047f},
                    padded?new[]{.098f,.091f,.077f,.063f,.053f}:new[]{.077f,.068f,.060f,.051f,.044f},
                    padded?4f:0f);
                palm=Joint(root,"손과 손가락",Vector3.zero);
                HumanHead.Hands(palm,side,hands);
            }

            internal void Pose(float shoulder,float swing,float talk,float phase,bool sitting,float writing,float cooking,SpeechGesture pose)
            {
                var start=new Vector3(side*(padded?.168f:.102f),shoulder-.063f,.015f);
                var elbow=start+new Vector3(side*(padded?.105f:.075f),-.248f,swing*.215f);
                var hand=elbow+new Vector3(side*(padded?.013f:-.026f),-.225f,.044f+swing*.141f);
                if(sitting)
                {
                    elbow=start+new Vector3(side*.051f,-.19f,.081f);
                    hand=elbow+new Vector3(-side*.055f,-.103f,.213f);
                }
                else if(side==1 && (writing>0f||cooking>0f))
                {
                    float special=Mathf.Max(writing,cooking);
                    var raisedElbow=start+new Vector3(.112f,-.096f,.153f);
                    var raisedHand=raisedElbow+new Vector3(-.013f,Mathf.Lerp(-.057f,.181f,writing),.174f);
                    raisedHand.x+=Mathf.Sin(Time.time*Mathf.Lerp(3f,6f,writing))*.025f;
                    elbow=Vector3.Lerp(elbow,raisedElbow,special);
                    hand=Vector3.Lerp(hand,raisedHand,special);
                }
                bool gesturing=pose.Reach!=0f||pose.Lift!=0f;
                float lead=side==1?1f:.17f;
                elbow+=new Vector3(side*pose.Reach*.13f,pose.Lift*.22f,pose.Reach*.36f)*lead;
                hand+=new Vector3(side*pose.Reach*.19f,pose.Lift,pose.Reach)*lead;
                if(gesturing)
                    hand=elbow+Vector3.ClampMagnitude(hand-elbow,.272f);
                hand.y+=talk*Mathf.Sin(phase+side)*.028f;
                hand.z+=talk*.034f*Mathf.Abs(Mathf.Sin(phase));
                skin.Pose(start,elbow,hand);
                palm.localPosition=hand;
                palm.localRotation=Quaternion.FromToRotation(Vector3.down,(hand-elbow).normalized)
                    *Quaternion.Euler(0,side*(sitting?4f:17f)+talk*side*9f+pose.Palm*lead,pose.Palm*.26f*lead);
            }
        }



        internal void Pose(float action,float walk,float cycle,DialogueVoice.Face speech)
        {
            if(classic!=null)
            {
                classic.Animate(Root.rotation,walk,cycle,speech);
                return;
            }
            float dt=Time.deltaTime;
            visualYaw=Quaternion.RotateTowards(visualYaw,Root.rotation,(role=="수학 선생님"?680f:480f)*dt);
            garment.rotation=visualYaw;
            float settle=1f-Mathf.Exp(-14f*dt);
            walkBlend=Mathf.Lerp(walkBlend,walk,settle);
            previousCycle=Mathf.Lerp(previousCycle,cycle,settle);
            walk=walkBlend;
            cycle=previousCycle;
            float stride=Mathf.Sin(cycle)*walk;
            float talk=speech.Emphasis;
            var pose=speech.Gesture;
            bool leadActor=winter||role=="수학 선생님";
            float speechSwing=leadActor?.22f:1f;
            float gesture=Mathf.Sin(Time.time*5.4f+habit)*talk*speechSwing;
            bool ominous=winter&&(UnderPursuit||speech.Emotion==DialogueVoice.Feeling.Firm);
            menace=Mathf.Lerp(menace,ominous?1f:0f,1f-Mathf.Exp(-6f*dt));
            lessonBlend=Mathf.Lerp(lessonBlend,action>.95f?1f:0f,1f-Mathf.Exp(-10f*dt));
            float writing=role=="수학 선생님"?lessonBlend:0f;
            float cooking=role=="분식집 사장님"?lessonBlend:0f;
            float lean=Mathf.InverseLerp(.32f,1f,walk)*.072f;
            float breath=Mathf.Sin(Time.time*1.88f+habit);
            upperBody.localPosition=new Vector3(.008f*Mathf.Sin(cycle)*walk,.004f*breath,0);
            upperBody.localRotation=Quaternion.Euler(lean*58f,.8f*Mathf.Sin(cycle)*walk,breath*.48f+stride*1.6f);
            torso.Pose(new Vector3(0,shoulder+.071f,.015f),
                new Vector3(0,(shoulder+hip)*.52f,.012f+breath*.004f),
                new Vector3(0,hip-(winter?Mathf.Lerp(.38f,.28f,walk):.084f),winter?.052f+stride*.026f:-.014f));
            leftArm.Pose(shoulder,-stride,talk*speechSwing,Time.time*5.8f,seated,writing,cooking,pose);
            rightArm.Pose(shoulder,stride,talk*speechSwing,Time.time*5.8f,seated,writing,cooking,pose);
            float speed=walk*4.85f;
            leftLeg.Pose(cycle/(2*Mathf.PI),speed,hip,Vector3.forward,seated,false);
            rightLeg.Pose(cycle/(2*Mathf.PI),speed,hip,Vector3.forward,seated,false);
            head.localRotation=Quaternion.Euler(gesture*3f+(seated?3f:0f)+breath+pose.Nod+menace*6.5f,
                talk*speech.Character*3f+Mathf.Sin(Time.time*.73f+habit)*2.4f*(1f-menace*.82f),
                gesture*speech.Character*2f+breath*.5f+pose.Tilt+menace*5.3f);
            face.Express(speech,walk,menace);
        }
    }
}
