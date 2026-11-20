using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Sightline
{
    internal sealed class HumanHead
    {
        static readonly Dictionary<string,Model> models=new Dictionary<string,Model>();
        static readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();
        readonly SkinnedMeshRenderer face;
        readonly Transform eyeLeft,eyeRight,browLine;
        float jaw, roundedLips, sealedLips, speechStress, engagement;
        float warmthExpression, unease, resolve, curiosity, gazeYaw, gazePitch;
        static Material glassesMetal, glassesBronze;
        static readonly string[] Expressions={"턱 열기","눈 깜빡임","입꼬리","입술 오므리기","눈꺼풀 힘주기","눈썹 들어올리기","입술 닫기","입꼬리 내리기","눈꺼풀 들어올리기"};
        readonly Material handSkin;
        static Mesh leftHand,rightHand;
        internal Material Skin => handSkin;
        readonly float timing, warmth;
        readonly bool mother;
        readonly Renderer leftEyeRenderer,rightEyeRenderer;
        readonly MaterialPropertyBlock eyeSurface=new MaterialPropertyBlock();

        sealed class Model
        {
            internal readonly Mesh Face,Hair,Brows;
            internal readonly Eye Left,Right;
            internal Model(string role)
            {
                var source=Resources.Load<TextAsset>("People/"+role);
                using var reader=new BinaryReader(new MemoryStream(source.bytes,false));
                Face=ReadMesh(reader,"피부와 얼굴",true);
                var eyes=ReadMesh(reader,"눈",false);
                Left=new Eye(eyes,1);
                Right=new Eye(eyes,-1);
                Object.Destroy(eyes);
                Hair=ReadMesh(reader,"머리카락",false);
                Brows=ReadMesh(reader,"눈썹",false);
            }
        }

        sealed class Eye
        {
            internal readonly Mesh Mesh;
            internal readonly Vector3 Center;

            internal Eye(Mesh eyes,int side)
            {
                var points=eyes.vertices;
                var triangles=eyes.triangles;
                var used=new List<int>();
                var bounds=new Bounds();
                bool first=true;
                for(int i=0;i<triangles.Length;i+=3)
                {
                    int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                    if(points[a].x*side<=0f||points[b].x*side<=0f||points[c].x*side<=0f) continue;
                    used.Add(a);used.Add(b);used.Add(c);
                    if(first) { bounds.center=points[a];first=false; }
                    bounds.Encapsulate(points[a]);bounds.Encapsulate(points[b]);bounds.Encapsulate(points[c]);
                }
                Center=bounds.center;
                for(int i=0;i<points.Length;i++) points[i]-=Center;
                Mesh=new Mesh{name=side>0?"왼쪽 안구":"오른쪽 안구",
                    vertices=points,normals=eyes.normals,uv=eyes.uv,triangles=used.ToArray()};
                Mesh.bounds=new Bounds(Vector3.zero,bounds.size);
            }
        }

        internal HumanHead(Transform joint,string role,int variant)
        {
            mother=role=="한서진";
            var (model,skin,hair,brows)=role switch
            {
                "한서진"=>("Mother","skinMother","afro01","eyebrow001"),
                "분식집 사장님"=>("Owner","skinOwner","short03","eyebrow005"),
                "수학 선생님"=>("Teacher","skinTeacher","short02","eyebrow003"),
                "시설 직원"=>("StaffMale","skinTeacher","short04","eyebrow001"),
                "단지 관리인"=>("Caretaker","skinOlder","short01","eyebrow005"),
                "윤민재"=>("Friend","skinStudent","short02","eyebrow008"),
                "수업 중인 학생" when variant==1=>("GirlBob","skinGirl","long01","eyebrow011"),
                "수업 중인 학생" when variant==3=>("GirlLong","skinGirl","long01","eyebrow001"),
                "수업 중인 학생" when variant==2=>("BoyTall","skinStudent","short04","eyebrow005"),
                "수업 중인 학생" when variant==4=>("BoySquare","skinStudent","short02","eyebrow008"),
                "수업 중인 학생" when variant==5=>("GirlSoft","skinGirl","ponytail01","eyebrow004"),
                "수업 중인 학생" when variant==6=>("BoyNarrow","skinStudent","short04","eyebrow004"),
                "수업 중인 학생" when variant==7=>("GirlOval","skinGirl","long01","eyebrow011"),
                "수업 중인 학생" when variant==0=>("Student","skinStudent","short01","eyebrow003"),
                "수업 중인 학생"=>("Friend","skinStudent","short02","eyebrow008"),
                _=>("Staff","skinMother","short03","eyebrow001")
            };
            if(!models.TryGetValue(model,out var asset))
                models.Add(model,asset=new Model(model));

            timing=Mathf.Repeat(joint.GetInstanceID()*.372f,5f);
            warmth=role=="한서진"?23f:role=="분식집 사장님"?14f:model=="GirlBob"?11f:model=="GirlLong"?16f:7f;
            var head=Part(joint,"3D 얼굴 피부");
            face=head.AddComponent<SkinnedMeshRenderer>();
            face.sharedMesh=asset.Face;
            var tone=model switch
            {
                "Mother"=>new Color(.94f,.96f,.95f),
                "GirlBob"=>new Color(1.00f,.98f,.94f),
                "GirlLong"=>new Color(.965f,.987f,1f),
                "GirlSoft"=>new Color(.92f,.88f,.84f),
                "GirlOval"=>new Color(1f,.96f,.94f),
                "Student"=>new Color(.98f,.94f,.91f),
                "BoyTall"=>new Color(.89f,.86f,.82f),
                "BoySquare"=>new Color(.97f,.91f,.86f),
                "BoyNarrow"=>new Color(.96f,.98f,1f),
                _=>Color.white
            };
            handSkin=new Material(Surface(skin,false)){color=tone};
            var portrait=new Material(Resources.Load<Shader>("PortraitSkin"))
                {mainTexture=handSkin.mainTexture,color=tone};
            portrait.SetFloat("_Flush",model.StartsWith("Girl")?.57f:model=="Mother"?.35f:.27f);
            portrait.SetFloat("_LipTone",model.StartsWith("Girl")?.26f:.12f);
            if(mother) portrait.SetFloat("_EyeShadow",.37f);
            face.sharedMaterial=portrait;
            face.localBounds=asset.Face.bounds;
            var eyeMaterial=Surface("brown_eye",false);
            eyeLeft=AddPart(joint,"왼쪽 홍채와 안구",asset.Left.Mesh,eyeMaterial);
            eyeLeft.localPosition=asset.Left.Center;
            eyeRight=AddPart(joint,"오른쪽 홍채와 안구",asset.Right.Mesh,eyeMaterial);
            eyeRight.localPosition=asset.Right.Center;
            leftEyeRenderer=eyeLeft.GetComponent<Renderer>();
            rightEyeRenderer=eyeRight.GetComponent<Renderer>();
            AddPart(joint,"머리카락 층",asset.Hair,Surface(hair,true));
            if(model=="GirlLong"||model=="BoyTall") Fringe(joint,model=="BoyTall");
            browLine=AddPart(joint,"눈썹",asset.Brows,Surface(brows,true));
            if(model=="BoySquare"||model=="GirlOval")
                Glasses(joint,asset.Left.Center,asset.Right.Center,model=="GirlOval");
        }

        static void Fringe(Transform joint,bool swept)
        {
            const int layers=16,segments=10;
            var points=new List<Vector3>();
            var tex=new List<Vector2>();
            var colors=new List<Color>();
            var tris=new List<int>();
            for(int lockIndex=0;lockIndex<layers;lockIndex++)
            {
                float spread=(lockIndex-(layers-1)*.5f)/((layers-1)*.5f);
                float offset=Mathf.Sin(lockIndex*8.21f)*.0023f;
                float end=.027f+Mathf.Abs(spread)*.016f+offset+(swept?spread*.015f:0);
                Color shade=Color.Lerp(new Color(.105f,.076f,.061f),new Color(.145f,.108f,.084f),
                    Mathf.PerlinNoise(lockIndex*.64f,.21f));
                for(int row=0;row<=segments;row++)
                {
                    float t=(float)row/segments;
                    float x=spread*Mathf.Lerp(.034f,.057f,t)+
                        Mathf.Sin(t*Mathf.PI*.75f)*(swept?.016f:offset);
                    float y=Mathf.Lerp(.098f-Mathf.Abs(spread)*.016f,end,t);
                    float z=Mathf.Lerp(swept?.072f:.064f,swept?.103f:.085f,Mathf.Sin(t*Mathf.PI*.5f))
                        -x*x*6.4f+Mathf.Sin(t*Mathf.PI)*.006f;
                    float width=Mathf.Lerp(.0048f,.00105f,Mathf.Pow(t,2.7f));
                    int at=points.Count;
                    points.Add(new Vector3(x-width,y,z-.0015f));
                    points.Add(new Vector3(x+width,y,z));
                    tex.Add(new Vector2(0,t));tex.Add(new Vector2(1,t));
                    colors.Add(shade);colors.Add(shade);
                    if(row==0)continue;
                    tris.Add(at-2);tris.Add(at);tris.Add(at-1);
                    tris.Add(at-1);tris.Add(at);tris.Add(at+1);
                }
            }
            var mesh=new Mesh{name="이마에 흐르는 머리카락"};
            mesh.SetVertices(points);mesh.SetUVs(0,tex);mesh.SetColors(colors);
            mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
            AddPart(joint,"앞머리 가닥",mesh,new Material(Resources.Load<Shader>("PortraitFringe")));
        }

        static void Glasses(Transform joint,Vector3 left,Vector3 right,bool bronze)
        {
            if(glassesMetal==null)
            {
                glassesMetal=District.TexturedMaterial(null,new Color(.115f,.123f,.137f));
                glassesBronze=District.TexturedMaterial(null,new Color(.37f,.225f,.14f));
            }
            var material=bronze?glassesBronze:glassesMetal;
            Vector3 Center(Vector3 eye)=>eye+new Vector3(0,-.0015f,.030f);
            Vector3 l=Center(left),r=Center(right);
            float width=bronze?.024f:.025f,height=bronze?.0175f:.0155f;
            foreach(var center in new[]{l,r})
            {
                var points=new Vector3[25];
                for(int i=0;i<points.Length;i++)
                {
                    float angle=i*(2f*Mathf.PI/(points.Length-1));
                    float c=Mathf.Cos(angle),sn=Mathf.Sin(angle);
                    if(!bronze){c=Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.62f);sn=Mathf.Sign(sn)*Mathf.Pow(Mathf.Abs(sn),.62f);}
                    points[i]=center+new Vector3(width*c,height*sn,-.003f*c*c);
                }
                Frame("안경테",points);
                float side=Mathf.Sign(center.x);
                Frame("안경 다리",new[]{center+new Vector3(side*width,.004f,-.004f),
                    new Vector3(side*.078f,center.y+.006f,center.z-.014f),
                    new Vector3(side*.081f,center.y-.003f,center.z-.066f)});
            }
            Frame("안경 콧대",new[]{l+new Vector3(-width*.94f,.004f,-.002f),
                (l+r)*.5f+new Vector3(0,.008f,.003f),r+new Vector3(width*.94f,.004f,-.002f)});

            void Frame(string label,Vector3[] points)
            {
                var line=Part(joint,label).AddComponent<LineRenderer>();
                line.useWorldSpace=false;
                line.positionCount=points.Length;
                line.SetPositions(points);
                line.widthMultiplier=bronze?.0019f:.0028f;
                line.numCornerVertices=2;
                line.numCapVertices=2;
                line.sharedMaterial=material;
                line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        internal void Express(DialogueVoice.Face expression,float pace,float menace)
        {
            float dt=Time.deltaTime;
            jaw=Follow(jaw,expression.Open,43f,31f,dt);
            roundedLips=Follow(roundedLips,expression.Round,38f,29f,dt);
            sealedLips=Follow(sealedLips,expression.Closed,61f,39f,dt);
            speechStress=Follow(speechStress,expression.Emphasis,23f,12f,dt);
            engagement=Follow(engagement,expression.Speaking?1f:0f,8f,4f,dt);
            warmthExpression=Follow(warmthExpression,expression.Emotion==DialogueVoice.Feeling.Warm?1f:0f,5f,3.7f,dt);
            unease=Follow(unease,expression.Emotion==DialogueVoice.Feeling.Concerned?1f:0f,6f,3.7f,dt);
            resolve=Follow(resolve,expression.Emotion==DialogueVoice.Feeling.Firm?1f:0f,8f,4.2f,dt);
            curiosity=Follow(curiosity,expression.Emotion==DialogueVoice.Feeling.Question?1f:0f,5.5f,4f,dt);

            float blinkTime=Mathf.Repeat(Time.time+timing,(mother?6.1f:4.1f)+timing*.23f);
            float blink=1f-Mathf.Clamp01(Mathf.Abs(blinkTime-.105f)/.105f);
            blink=Mathf.SmoothStep(0f,1f,blink);
            float eyesVisible=1f-blink;
            float jawOpen=jaw*(1f-sealedLips*.89f);
            float corners=(warmth*Mathf.Lerp(1f,.12f,pace)*(1f-resolve*.78f-unease*.46f)
                +warmthExpression*24f+speechStress*6f+menace*16.5f)*(1f-jawOpen*.56f)*(1f-sealedLips*.48f);
            float strictEyes=(resolve*27f+speechStress*(6f+resolve*6f)+warmthExpression*9f)*eyesVisible;
            float seekingEyes=(unease*21f+curiosity*17f+speechStress*(unease+curiosity)*6f+menace*68f)*eyesVisible;
            float brows=(unease*23f+curiosity*26f+speechStress*10f)*eyesVisible;

            face.SetBlendShapeWeight(0,jawOpen*(47f-roundedLips*11f));
            face.SetBlendShapeWeight(1,blink*95f);
            face.SetBlendShapeWeight(2,corners);
            face.SetBlendShapeWeight(3,roundedLips*35f*(1f-sealedLips));
            face.SetBlendShapeWeight(4,strictEyes*(1f-menace*.73f));
            face.SetBlendShapeWeight(5,brows);
            face.SetBlendShapeWeight(6,sealedLips*64f+resolve*6f*(1f-jawOpen));
            face.SetBlendShapeWeight(7,(unease*16f+resolve*9f)*(1f-jawOpen));
            face.SetBlendShapeWeight(8,seekingEyes);
            browLine.localPosition=new Vector3(0,(brows*.000060f-resolve*.00050f),0);

            float scan=Time.time*.8f+timing;
            Vector3 target=expression.Speaking?
                face.transform.parent.InverseTransformPoint(expression.GazeTarget)-eyeLeft.localPosition:Vector3.zero;
            float atPlayer=target.z>.09f?engagement*.86f:0f;
            float yaw=Mathf.Lerp(Mathf.Sin(scan)*2.9f*(1f-menace*.91f),Mathf.Clamp(Mathf.Atan2(target.x,target.z)*Mathf.Rad2Deg,-14f,14f),atPlayer);
            float pitch=Mathf.Lerp(Mathf.Sin(scan*.46f)*1.7f,
                Mathf.Clamp(-Mathf.Atan2(target.y,new Vector2(target.x,target.z).magnitude)*Mathf.Rad2Deg,-10f,10f),atPlayer);
            gazeYaw=Follow(gazeYaw,yaw,15f,15f,dt);
            gazePitch=Follow(gazePitch,pitch+unease*1.2f-resolve*1.1f-menace*3.4f,13f,13f,dt);
            eyeLeft.localRotation=Quaternion.Euler(gazePitch,gazeYaw-.65f*engagement,0);
            eyeRight.localRotation=Quaternion.Euler(gazePitch,gazeYaw+.65f*engagement,0);
            if(mother)
            {
                eyeSurface.SetFloat("_IrisShade",menace*.94f+.06f);
                leftEyeRenderer.SetPropertyBlock(eyeSurface);
                rightEyeRenderer.SetPropertyBlock(eyeSurface);
            }
        }

        static float Follow(float current,float target,float attack,float release,float dt) =>
            Mathf.Lerp(current,target,1f-Mathf.Exp(-(target>current?attack:release)*dt));

        static Material Surface(string texture,bool cutout)
        {
            if(materials.TryGetValue(texture,out var known)) return known;
            var map=Resources.Load<Texture2D>("People/"+texture);
            Material material;
            if(texture=="brown_eye")
                material=new Material(Resources.Load<Shader>("PortraitEyes")){mainTexture=map};
            else if(texture.StartsWith("eyebrow"))
                material=new Material(Resources.Load<Shader>("PortraitBrows")){mainTexture=map};
            else if(cutout)
            {
                material=new Material(Resources.Load<Shader>("CharacterCutout")){mainTexture=map};
                material.SetFloat("_Cutoff",.32f);
                material.SetColor("_Tint",texture=="short03"?new Color(.43f,.39f,.34f):new Color(.36f,.32f,.29f));
            }
            else
            {
                material=District.TexturedMaterial(map,Color.white);
                material.SetFloat("_Glossiness",.19f);
            }
            materials.Add(texture,material);
            return material;
        }

        static GameObject Part(Transform root,string label)
        {
            var part=new GameObject(label);
            part.transform.SetParent(root,false);
            return part;
        }

        static Transform AddPart(Transform root,string label,Mesh mesh,Material material)
        {
            var part=Part(root,label);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial=material;
            return part.transform;
        }

        internal static void Hands(Transform joint,int side,Material skin)
        {
            if(leftHand==null)
            {
                var source=Resources.Load<TextAsset>("People/Hands");
                using var reader=new BinaryReader(new MemoryStream(source.bytes,false));
                rightHand=ReadMesh(reader,"오른손",false);
                leftHand=ReadMesh(reader,"왼손",false);
            }
            AddPart(joint,"손목과 손가락 메시",side<0?rightHand:leftHand,skin);
        }

        static Mesh ReadMesh(BinaryReader reader,string label,bool blend)
        {
            int count=reader.ReadInt32(),indices=reader.ReadInt32();
            var p=new Vector3[count];
            var n=new Vector3[count];
            var uv=new Vector2[count];
            int countExpressions=blend?Expressions.Length:0;
            var motion=new Vector3[countExpressions][];
            var shading=new Vector3[countExpressions][];
            var triangles=new int[indices];
            for(int channel=0;channel<countExpressions;channel++)
            {
                motion[channel]=new Vector3[count];
                shading[channel]=new Vector3[count];
            }
            for(int i=0;i<count;i++)
            {
                p[i]=ReadVector(reader);
                n[i]=ReadVector(reader);
                uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());
                for(int channel=0;channel<countExpressions;channel++)
                {
                    motion[channel][i]=ReadVector(reader);
                    shading[channel][i]=ReadVector(reader);
                }
            }
            for(int i=0;i<indices;i++) triangles[i]=reader.ReadInt32();
            var mesh=new Mesh{ name=label,vertices=p,normals=n,uv=uv,triangles=triangles };
            mesh.RecalculateBounds();
            for(int channel=0;channel<countExpressions;channel++)
                mesh.AddBlendShapeFrame(Expressions[channel],100f,motion[channel],shading[channel],null);
            return mesh;
        }

        static Vector3 ReadVector(BinaryReader reader)=>
            new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
    }
}
