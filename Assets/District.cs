using System.Collections.Generic;
using UnityEngine;
using static Sightline.Chapter2;

namespace Sightline
{
    internal static class District
    {
        internal const int ObstacleLayer = 8;
        internal static Transform BuildParent;
        const int GroundLayer = 9;
        static readonly Color asphalt = new Color(.23f,.28f,.29f);
        static readonly Color concrete = new Color(.49f,.53f,.50f);
        static readonly Color cream = new Color(.77f,.72f,.59f);
        static readonly Color teal = new Color(.14f,.35f,.34f);
        static readonly Color rust = new Color(.63f,.30f,.21f);
        static readonly Color dark = new Color(.10f,.16f,.17f);
        static readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
        static Font font;
        static Material worldText;
        static Material surface;

        internal static Font KoreanFont
        {
            get
            {
                if (font == null)
                    font = Font.CreateDynamicFontFromOSFont(
                        new[] { "Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Arial" }, 32);
                return font;
            }
        }

        internal static Material WorldText
        {
            get
            {
                if(worldText != null) return worldText;
                var shader=Resources.Load<Shader>("WallText");
                if(shader==null) return KoreanFont.material;
                worldText=new Material(shader) { mainTexture=KoreanFont.material.mainTexture };
                Font.textureRebuilt += RefreshWorldText;
                return worldText;
            }
        }

        static void RefreshWorldText(Font textureFont)
        {
            if(textureFont==font && worldText!=null) worldText.mainTexture=textureFont.material.mainTexture;
        }

        internal static void Build()
        {
            materials.Clear();
            seatedRigs.Clear();
            surface = Resources.Load<Material>("DistrictSurface");
            var sun = new GameObject("늦은 오후 빛").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1,.927f,.833f);
            sun.intensity = 1.11f;
            sun.shadowBias=.032f;
            sun.shadowNormalBias=.28f;
            if(QualitySettings.shadows!=ShadowQuality.Disable)QualitySettings.shadowDistance=58;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .76f;
            sun.transform.rotation = Quaternion.Euler(48,-34,0);
            var sky = Resources.Load<Shader>("NeighborhoodSky");
            if (sky != null) RenderSettings.skybox = new Material(sky);
            Debug.Log("Helmom pipeline "+(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline==null?"Built-in":"SRP"));
            Daylight.Set(new Color(.65f,.69f,.71f));
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.57f,.62f,.64f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 17;
            RenderSettings.fogEndDistance = 61;
            BlueHour.Start(sun);

            Ground("남쪽 도로",0,-4,28,18,0,asphalt);
            Ground("낮은 지대",0,12.3f,28,14.6f,-1.4f,concrete);
            Ground("놀이터 바닥",6.5f,13.6f,6.6f,7.5f,-1.37f,new Color(.39f,.48f,.37f));
            Ground("문방구 보도",.4f,2.4f,8.6f,3.2f,.03f,concrete);

            PlaygroundStairs();

            var ramp=Box("골목 아스팔트 경사로",Point(-5.7125f,7.31f,-.82f),Point(5.125f,4.83f,.23f),asphalt,9);
            ramp.rotation=Quaternion.Euler(16.9f,0,0);
            Finish(ramp,PhotoArt.Surface.Asphalt,2.2f,2f,Color.white);
            for (int i = 0; i < 6; i++)
                Box("횡단보도",Point(-4.8f+i*.68f,-6.7f,.015f),Point(.34f,1.5f,.025f),cream);
            for (int i = 0; i < 8; i++)
                Box("차선",Point(-11+i*2.6f,-10.85f,.016f),Point(1.3f,.08f,.02f),cream);

            Building("수학 학원",-10.7f,-3.0f,6,3.5f,3.2f,0,new Color(.63f,.67f,.63f));
            Sign("수학 학원",Point(-10.5f,-4.78f,2.70f),.31f,cream,teal,4);

            Building("문방구",-0.05f,.28f,5.8f,3.1f,2.8f,0,cream);
            Box("문방구 유리창",Point(.45f,1.852f,1.36f),Point(3.42f,.04f,1.26f),new Color(.27f,.50f,.51f));
            ShopWindow();
            for (int i = 0; i < 4; i++)
                Box("유리창 프레임",Point(-1.27f+i*1.14f,1.882f,1.36f),Point(.045f,.04f,1.28f),cream);
            DetailModels.FinishDetail(Box("문방구 차양",Point(0,2.19f,2.17f),Point(5.9f,1.0f,.16f),rust),3,new Color(.56f,.26f,.19f));
            Sign("은하 문방구",Point(0,1.87f,2.57f),.31f,cream,rust,4.7f,true);
            DetailModels.FinishDetail(Box("문방구 바깥 진열대",Point(1.96f,2.19f,.45f),Point(.75f,.52f,.88f),teal,ObstacleLayer),5,new Color(.67f,.55f,.41f));
            for (int i = 0; i < 3; i++)
                Box("진열 상품",Point(1.74f+i*.21f,2.19f,.97f),Point(.15f,.31f,.13f),i==1 ? cream : rust);

            // These walls keep the lanes separate after the fork.
            Building("상가 뒤편",-.15f,9.55f,5.8f,8.75f,3.45f,-1.4f,new Color(.47f,.47f,.43f));
            PlaygroundFinish.UpperWalk();
            var wall=Box("놀이터 담장",Point(7.7f,6.9f,-.188f),Point(4.15f,.24f,1.878f),dark,ObstacleLayer);
            Finish(wall,PhotoArt.Surface.Brick,2f,1.36f,Color.white);
            var footing=Box("놀이터 담장 기초",Point(7.7f,6.9f,-1.28f),Point(4.25f,.327f,.34f),cream,ObstacleLayer);
            StreetFinish.Wrap(footing,"concrete_tiles_02",1.5f);
            var cap=Box("놀이터 담장 두겁석",Point(7.7f,6.9f,.785f),Point(4.25f,.321f,.071f),cream);
            StreetFinish.Wrap(cap,"concrete_tiles_02",1.25f);
            var alleyWall = Box("골목 담장",Point(-8.3f,10.6f,-.1f),Point(.30f,10.6f,2.6f),cream,ObstacleLayer);
            var concretePhoto = PhotoArt.Venue[3];
            if(concretePhoto!=null)
            {
                var concretePanel=TexturedMaterial(concretePhoto,Color.white);
                concretePanel.mainTextureScale = new Vector2(4f,1.3f);
                alleyWall.GetComponent<MeshRenderer>().sharedMaterial=concretePanel;
            }
            Box("골목 담장 상부 덮개",Point(-8.3f,10.6f,1.20f),Point(.40f,10.65f,.12f),concrete);
            foreach(var z in new[]{ 6.95f,10.9f,14.7f })
                Box("담장 콘크리트 이음새",Point(-8.135f,z,-.03f),Point(.041f,.022f,2.45f),dark);
            Finish(Box("상가 실외기 본체",Point(-3.54f,8.5f,.03f),Point(.83f,.82f,1.64f),dark,ObstacleLayer), PhotoArt.Surface.Shutter, 1f, 1f, new Color(.65f,.68f,.66f));
            Box("실외기 덮개",Point(-3.95f,8.5f,.23f),Point(.04f,.53f,.63f),concrete);
            Vehicle(-6.7f,11.8f,-1.4f,new Color(.44f,.49f,.50f));
            var familyCar = Vehicle(-9,-9,0,new Color(.25f,.29f,.32f));
            Vehicle(-11.7f,8.5f,-1.4f,new Color(.38f,.32f,.29f));


            Playground();
            HidingPlacesBuild();
            StreetDetails();
            for (int i = 0; i < 5; i++)
            {
                float x = i < 3 ? 9.0f : -10f;
                float z = 8 + i*2.5f;
                Tree(x,z,-1.40f,4.0f + (i % 3)*.36f);
            }

            Lamp(4.8f,3.5f,0);
            Lamp(-7.9f,15.5f,-1.4f);
        }

        internal sealed class Cover
        {
            internal readonly string Name;
            internal readonly Vector3 Entry;
            internal readonly Vector3 Inside;
            internal readonly float Radius;
            internal readonly bool Bin;

            internal Cover(string name,Vector3 entry,Vector3 inside,float radius=1.15f,bool bin=false)
            {
                Name = name;
                Entry = entry;
                Inside = inside;
                Radius = radius;Bin=bin;
            }
        }

        static readonly List<Cover> covers = new List<Cover>();

        internal static IEnumerable<Cover> HidingPlaces => covers;
        internal static void RegisterCover(string name, Vector3 entry, Vector3 inside,float radius=1.15f,bool bin=false) =>
            covers.Add(new Cover(name,entry,inside,radius,bin));

        internal static Cover NearCover(Vector3 position)
        {
            foreach (var spot in covers)
            {
                if (Mathf.Abs(position.y - spot.Entry.y) > .45f) continue;
                if(spot.Radius>1.2f)
                {
                    if(FlatDistance(position,spot.Inside)<=spot.Radius) return spot;
                    continue;
                }
                if (
                    FlatDistance(position,spot.Entry) > 1.15f) continue;
                if (!Physics.Linecast(position + Vector3.up*.82f,spot.Entry + Vector3.up*.82f,
                    1<<ObstacleLayer,QueryTriggerInteraction.Ignore))
                    return spot;
            }
            return null;
        }

        static void HidingPlacesBuild()
        {
            covers.Clear();
            Alcove("설비함 뒤", -6.65f,-2.3f,0f,1,PhotoArt.Surface.Shutter);
            Alcove("골목 창고", -7.57f,7.15f,-.80f,1,PhotoArt.Surface.Brick);
            Alcove("놀이터 관리함", 8.5f,15.45f,-1.36f,-1,PhotoArt.Surface.Shutter);
        }

        static void Alcove(string name,float x,float z,float floor,int opening,PhotoArt.Surface finish)
        {
            float wall = x-opening*.68f;
            var entry = Point(x+opening*.75f,z,floor+.04f);
            covers.Add(new Cover(name,entry,Point(x,z,floor+.025f)));
            var paint = new Color(.73f,.76f,.73f);
            Finish(Box(name+" 뒷벽",Point(wall,z,floor+.99f),Point(.16f,1.63f,1.98f),teal,ObstacleLayer),
                finish,1f,1f,paint);
            float roofCenter = x-opening*.02f;
            foreach (int side in new[] { -1,1 })
                Finish(Box(name+" 옆벽",Point(roofCenter,z+side*.76f,floor+.95f),Point(1.37f,.13f,1.90f),teal,ObstacleLayer),
                    finish,1f,1f,paint);
            Finish(Box(name+" 지붕",Point(roofCenter,z,floor+1.97f),Point(1.6f,1.78f,.10f),dark),
                PhotoArt.Surface.Shutter,1f,1f,new Color(.57f,.66f,.65f));
        }

        internal static Actor EstateCaretaker(Vector3 location)
        {
            var npc = Person("단지 관리인",location,new Color(.28f,.35f,.25f));
            npc.Pose(location,Vector3.left,0f);
            return npc;
        }

        internal static Actor SnackOwner(Vector3 location)
        {
            return Person("분식집 사장님",location,new Color(.33f,.18f,.23f));
        }

        static readonly Dictionary<Transform,FigureRig> seatedRigs=new Dictionary<Transform,FigureRig>();

        internal static bool SeatedSpeech(Transform student,DialogueVoice.Face face)
        {
            if(!seatedRigs.TryGetValue(student,out var rig)) return false;
            rig.Pose(0,0,0,face);
            return true;
        }

        internal static Transform SeatedStudent(Vector3 location,int variant)
        {
            var student=new GameObject("수업 중인 학생").transform;
            student.position=location;
            if(BuildParent!=null)student.SetParent(BuildParent,true);
            var seatBody=student.gameObject.AddComponent<CapsuleCollider>(); seatBody.radius=.26f; seatBody.height=1.22f; seatBody.center=Vector3.up*.61f;
            seatedRigs[student]=new FigureRig(student,"수업 중인 학생",
                variant%2==0?new Color(.22f,.28f,.34f):new Color(.38f,.40f,.42f),true,variant);
            seatedRigs[student].Pose(0,0,0,default);
            return student;
        }
        internal static Actor AcademyTeacher(Vector3 location)
        {
            return Person("수학 선생님",location,new Color(.25f,.30f,.32f));
        }

        internal static Actor Mother(Vector3 location)
        {
            return Person("한서진",location,new Color(.33f,.19f,.22f));
        }


        internal static void Tree(float x,float z,float y,float height)
        {
            StreetTree.Build(x,z,y,height);
        }

        static void StreetDetails()
        {
            // Distant flats and retaining walls keep the camera inside a continuous neighborhood.
            Ground("주변 지대",0,0,130,120,-1.72f,asphalt);
            Building("서쪽 저층 주택",-17f,2f,7.5f,21,6,-1.4f,cream);
            Building("동쪽 상가",16.6f,8f,8.7f,21,5.1f,-1.4f,cream);
            Building("큰길 맞은편 상가",0,-19,31,6,6.3f,-.8f,concrete);
            for (int i = 0; i < 5; i++)
            {
                float z = -5f + 3.7f*i;
                foreach (int level in new[] { 0, 1 })
                {
                    float h = .8f + level * 2.15f;
                    // The west facade has full recessed windows in Shopfront.Build().
                    if(level>0||(Mathf.Abs(z+4.6f-1.27f)>1.99f&&Mathf.Abs(z+4.6f-15.55f)>1.85f))Box("맞은편 점포 창",Point(12.233f,z+4.6f,h),Point(.047f,1.85f,1.07f),dark);
                }
                if(i==0)Shopfront.Build();
            }
            for (int i = 0; i < 10; i++)
            {
                float x = -13f + i*2.8f;
                Box("차도 경계석",Point(x,-12.3f,.065f),Point(2.74f,.22f,.13f),concrete);
            }
            for (int i=0; i<4; i++)
            {
                float z = 10.0f + i*1.62f;
                Box("놀이터 안전 펜스",Point(9.75f,z,-.89f),Point(.077f,.08f,1.06f),teal);
            }
            var rail=new GameObject("놀이터 난간 충돌면"){layer=ObstacleLayer};
            rail.transform.position=Point(9.75f,12.43f,-.865f);
            rail.AddComponent<BoxCollider>().size=new Vector3(.115f,1.055f,5.35f);
            foreach(float level in new[]{-.72f,-1.09f})
                Box("놀이터 난간 가로대",Point(9.75f,12.43f,level),Point(.041f,4.88f,.036f),teal);
            Box("놀이터 펜스 손잡이",Point(9.75f,12.43f,-.38f),Point(.12f,5.35f,.08f),teal);
            for (int i=0; i<9; i++)
                Box("실외기 환기구",Point(-3.98f,7.87f+i*.144f,.10f),Point(.026f,.064f,.32f),concrete);
            DetailModels.FinishDetail(Box("우편함",Point(-11.5f,-4.94f,1.12f),Point(.68f,.17f,.27f),rust),3,new Color(.50f,.37f,.31f));
            Box("우편함 투입구",Point(-11.5f,-5.032f,1.17f),Point(.49f,.035f,.035f),dark);
            Box("문방구 차양 앞단",Point(0,2.69f,2.09f),Point(5.89f,.053f,.15f),rust);
            Box("진열대 받침",Point(1.96f,2.19f,.57f),Point(.77f,.535f,.035f),cream);
        }


        static void PlaygroundStairs()
        {
            const float center=4f, start=5f, depth=.66f, rise=.20f;
            var stoneMap=Resources.Load<Texture2D>("StairConcrete") ?? PhotoArt.GetSurface(PhotoArt.Surface.Concrete);
            var stone=TexturedMaterial(stoneMap,new Color(.90f,.91f,.89f));
            stone.mainTextureScale=new Vector2(3.6f,1f);
            var path=TexturedMaterial(PhotoArt.GetSurface(PhotoArt.Surface.Ceramic),new Color(.72f,.72f,.67f));
            path.mainTextureScale=new Vector2(4f,2f);
            var metal=new Color(.34f,.39f,.38f);
            var traction=new Color(.28f,.30f,.29f);
            Box("계단 상부 보도",Point(center,4.54f,.001f),Point(2.76f,.90f,.012f),cream)
                .GetComponent<MeshRenderer>().sharedMaterial=path;

            for(int i=0;i<7;i++)
            {
                // The last tread sits 8 mm above the lower concrete pad.
                float top=-(i+1)*rise+(i==6?.008f:0), z=start+(i+.5f)*depth;
                var tread=Box("노출 골재 계단 디딤판",Point(center,z,top-.14f),
                    Point(2.8f,depth,.28f),cream,GroundLayer);
                tread.GetComponent<MeshRenderer>().sharedMaterial=stone;
                for(int groove=0;groove<2;groove++)
                    Box("미끄럼 방지 홈",Point(center,start+(i+1)*depth-.066f+groove*.021f,top+.0015f),
                        Point(2.57f,.008f,.003f),traction);
                foreach(float side in new[]{-1f,1f})
                {
                    float x=center+side*1.48f, curbHeight=top+1.44f;
                    Box("계단 측면 콘크리트 연석",Point(x,z,-1.40f+curbHeight*.5f),
                        Point(.18f,depth,curbHeight),cream,ObstacleLayer)
                        .GetComponent<MeshRenderer>().sharedMaterial=stone;
                }
            }
            foreach(float side in new[]{-1f,1f})
            {
                float x=center+(side<0 ? -1.12f : 1.48f);
                Vector3 Rail(float at,float height)=>Point(x,start+at*depth,height-at*rise);
                if(side<0)
                {
                    foreach(float at in new[]{.7f,2.5f,4.3f,6.1f})
                        DetailModels.Tube("벽면 난간 고정대",Rail(at,.76f)+Vector3.left*.14f,Rail(at,.76f),.038f,metal);
                    DetailModels.Tube("벽면 스테인리스 손잡이",Rail(.5f,.78f),Rail(7,.78f),.053f,metal);
                    continue;
                }
                foreach(float at in new[]{0f,2f,4f,6f,7f})
                {
                    DetailModels.Tube("난간 기둥",Rail(at,-.10f),Rail(at,.78f),.052f,metal);
                    Box("난간 앵커 플레이트",Rail(at,-.085f),Point(.104f,.104f,.022f),metal);
                }
                DetailModels.Tube("스테인리스 손잡이",Rail(0,.78f),Rail(7,.78f),.058f,metal);
                DetailModels.Tube("스테인리스 중간대",Rail(0,.42f),Rail(7,.42f),.035f,metal);
            }
            Wayfinding.Alley();
            DetailModels.Tube("놀이터 표지 기둥",Point(5.62f,4.72f,0),Point(5.62f,4.72f,1.566f),.062f,metal);
        }

        static void Playground()
        {
            PlaygroundFinish.BackWall();
            PlaygroundEquipment.Swing(7.1f,11.88f,-1.37f,1,rust);
            SceneProps.Put("slatted-park-bench",Point(5.42f,15.84f,-1.349f),.865f,180,true);
        }

        internal static void Lamp(float x,float z,float y)
        {
            var shaft=new GameObject("가로등 기둥 충돌면"){layer=ObstacleLayer};
            shaft.transform.position=Point(x,z,y+1.55f);
            var body=shaft.AddComponent<CapsuleCollider>();
            body.height=3.1f;body.radius=.106f;
            Box("가로등 앵커 플레이트",Point(x,z,y+.032f),Point(.284f,.284f,.076f),dark);
            DetailModels.Tube("가로등 기둥",Point(x,z,y),Point(x,z,y+3.1f),.095f,dark);
            Shape("가로등 하우징",PrimitiveType.Sphere,Point(x,z,y+3.14f),Point(.54f,.31f,.105f),dark);
            Shape("가로등 확산 유리",PrimitiveType.Sphere,Point(x,z,y+3.111f),Point(.44f,.245f,.063f),cream);
            BlueHour.Register(Point(x,z,y+3.11f));
        }



        static Transform driverDoor;
        internal static Transform MainSedan=>driverDoor.parent;

        internal static void DriverDoor(float angle)
        {
            if(driverDoor!=null)driverDoor.localRotation=Quaternion.Euler(0,-angle,0);
        }

        internal static Transform Vehicle(float x,float z,float y,Color color)
        {
            var car=FamilySedan.Make(Point(x,z,y),color,out var hinge);
            if(x==-9 && z==-9){driverDoor=hinge;RunningLights.Fit(car);}
            return car;
        }

        internal static void Ground(string name, float x, float z, float width, float depth, float y, Color color)
        {
            var floor = Box(name, Point(x,z,y-.14f), Point(width,depth,.28f), color, GroundLayer);
            bool road=color==asphalt||name.Contains("차도")||name.Contains("도로");
            var surfaceType=road?PhotoArt.Surface.Asphalt:PhotoArt.Surface.Concrete;
            Color tint=name=="놀이터 바닥"?new Color(.67f,.79f,.61f):
                name.Contains("마사토")?new Color(.91f,.79f,.63f):
                name.Contains("차도")?new Color(.77f,.79f,.81f):Color.white;
            Finish(floor, surfaceType, width / 2.5f, depth / 2.5f, tint);
        }

        internal static Material TexturedMaterial(Texture2D map, Color tint)
        {
            var material = surface != null ? new Material(surface) : new Material(Shader.Find("Standard"));
            material.mainTexture = map;
            material.color = tint;
            material.SetFloat("_Glossiness", .18f);
            return material;
        }

        internal static void Finish(Transform target, PhotoArt.Surface kind, float xTiles, float yTiles, Color tint)
        {
            var map = PhotoArt.GetSurface(kind);
            if (map == null) return;
            var material = TexturedMaterial(map, tint);
            material.mainTextureScale = new Vector2(Mathf.Max(.55f,xTiles), Mathf.Max(.55f,yTiles));
            target.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        internal static void Building(string name, float x, float z, float width, float depth, float height, float ground, Color color)
        {
            var wall = Box(name,Point(x,z,ground+height*.5f),Point(width,depth,height),color,ObstacleLayer);
            var kind = name == "문방구" ? PhotoArt.Surface.Ceramic :
                name == "상가 뒤편" ? PhotoArt.Surface.Brick : PhotoArt.Surface.Plaster;
            Finish(wall, kind, width / 2.8f, height / 2.35f, new Color(.92f,.92f,.89f));
            var roof = Box(name+" 지붕",Point(x,z,ground+height),Point(width+.12f,depth+.12f,.12f),dark);
            Finish(roof, PhotoArt.Surface.Asphalt, width / 2.5f, depth / 2.5f, new Color(.77f,.79f,.77f));
            var baseWall=Box("석재 건물 기단",Point(x,z,ground+.22f),Point(width+.035f,depth+.035f,.42f),dark);
            Finish(baseWall,PhotoArt.Surface.Concrete,width/1.6f,1f,new Color(.58f,.60f,.58f));
            void Lobby(float cx,float cz,float w,bool reverse=false){
                EntranceDetails.Recess(wall,cx,w,2.335f-ground,2.421f,reverse);
                EntranceDetails.Recess(baseWall,cx,w+.042f,1,2.44f,reverse);
                EntranceDetails.Foyer(name,new Vector3(cx,0,cz),w,reverse);
            }
            if(name=="수학 학원")Lobby(-9,-5.025f,1.57f);
            if(name=="분식집")Lobby(7.18f,-7.56f,1.36f);
            if(name=="문방구")Lobby(.11f,-1.46f,1.43f);
            if(name=="상가 뒤편")Lobby(.17f,4.89f,1.43f);
            if(name=="큰길 맞은편 상가")Lobby(0,-15.69f,1.61f,true);
            if(name=="서쪽 저층 주택"||name=="동쪽 상가"){
                int side=x<0?1:-1;
                float center=x<0?.63f:1.27f;
                EntranceDetails.SideCut(wall,center,0,1.821f,side,false);
            }
        }

        static void ShopWindow()
        {
            var photo = PhotoArt.ShopWindow;
            if (photo == null) return;

            var window = GameObject.CreatePrimitive(PrimitiveType.Quad);
            window.name = "문방구 진열창 사진";
            window.GetComponent<Collider>().enabled = false;
            window.transform.SetPositionAndRotation(Point(.45f,1.886f,1.36f),Quaternion.Euler(0,180,0));
            window.transform.localScale = new Vector3(3.42f,1.26f,1);
            window.GetComponent<MeshRenderer>().sharedMaterial = TexturedMaterial(photo,Color.white);
        }

        internal static void Sign(string label, Vector3 p, float size, Color ink, Color board, float width, bool north = false)
        {
            Box(label+" 간판",p,Point(width,.10f,.45f),board);
            var mesh = new GameObject(label).AddComponent<TextMesh>();
            if(BuildParent!=null) mesh.transform.SetParent(BuildParent,true);
            mesh.transform.position = p + Vector3.forward * (north ? .061f : -.061f);
            if (north) mesh.transform.rotation = Quaternion.Euler(0,180,0);
            mesh.font = KoreanFont;
            mesh.GetComponent<MeshRenderer>().sharedMaterial = WorldText;
            mesh.text = label;
            mesh.fontSize = 64;
            mesh.characterSize = size/6.4f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.color = ink;
        }

        internal static Transform Box(string name, Vector3 p, Vector3 size, Color color, int layer = 0) =>
            Shape(name,PrimitiveType.Cube,p,size,color,layer);

        internal static Transform Shape(string name, PrimitiveType primitive, Vector3 p, Vector3 size, Color color, int layer=0)
        {
            GameObject item = GameObject.CreatePrimitive(primitive);
            if(BuildParent!=null) item.transform.SetParent(BuildParent,true);
            item.name = name;
            item.layer = layer;
            item.transform.position = p;
            item.transform.localScale = size;
            Material material;
            if (!materials.TryGetValue(color,out material))
            {
                material = surface != null ? new Material(surface) : new Material(Shader.Find("Standard"));
                material.color = color;
                material.SetFloat("_Glossiness",.15f);
                materials.Add(color,material);
            }
            item.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (layer == 0) item.GetComponent<Collider>().enabled = false;
            return item.transform;
        }

        internal static Actor Person(string name,Vector3 location,Color clothes,int variant=0)
        {
            var root = new GameObject(name).transform;
            if(BuildParent!=null) root.SetParent(BuildParent,true);
            var space=root.gameObject.AddComponent<CapsuleCollider>();
            space.radius=.27f;
            space.height=1.62f;
            space.center=Vector3.up*.81f;
            var rig=new FigureRig(root,name,clothes,false,variant);
            var actor=new Actor(root,rig);
            actor.Pose(location,Vector3.forward,0f);
            return actor;
        }
        internal sealed class Actor
        {
            static readonly System.Collections.Generic.List<Actor> crowd=new System.Collections.Generic.List<Actor>();
            internal readonly Transform Root;
            readonly Renderer[] renderers;
            readonly FigureRig rig;
            internal void Nightmare(int level)=>rig.Nightmare(level);
            internal void Consultation(bool value)=>rig.Consultation(value);
            float walkingCycle, walkingIntensity, motion;
            DialogueVoice.Face speech;
            int appliedMutation;
            readonly Transform footShadow;
            internal float BeamHeight=>appliedMutation>=4?2.4f:1.15f;
            internal int ActualStage=>appliedMutation;
            internal void Spring(float weight,float bend,float up){
                float lift=up*Chapter2.SpringRise;
                rig.Spring(weight,bend,up,lift);
                var capsule=Root.GetComponent<CapsuleCollider>();
                if(capsule)capsule.center=Vector3.up*(capsule.height*.5f+lift);
            }
            bool growing;
            internal void Mutation(int stage){
                if(reservedLanding.HasValue)return;
                stage=Mathf.Clamp(stage,0,5);
                growing=stage>=4&&appliedMutation<4;
                if(stage==appliedMutation)return;
                float radius=stage>=4?.81f:.27f*(1+stage/5f*.3f);
                float height=stage>=4?4.86f:1.62f*(1+stage/5f*.2f);
                if(stage>appliedMutation&&appliedMutation<4){
                    if(growing&&!CrowdClear(Root.position,radius+.008f))return;
                    float margin=growing?.055f:0;
                    if(Physics.CheckCapsule(Root.position+Vector3.up*(radius+margin+.02f),
                        Root.position+Vector3.up*(height-radius-margin),radius+margin,1<<ObstacleLayer,QueryTriggerInteraction.Ignore))return;
                }
                growing=false;
                appliedMutation=stage;
                rig.Mutation(stage);
                var body=Root.GetComponent<CapsuleCollider>();
                if(body!=null){body.radius=radius;body.height=height;body.center=Vector3.up*height*.5f;}
            }

            internal Actor(Transform root,FigureRig rig)
            {
                Root=root;
                crowd.RemoveAll(a=>a.Root==null);crowd.Add(this);
                this.rig=rig;
                if(root.name=="한서진")footShadow=ContactPatch.Create(root);
                renderers=root.GetComponentsInChildren<Renderer>();
            }

            internal void Fly(float h,float spread,float clearance)=>rig.Fly(h,spread,clearance);
            internal void SchoolStride(float distance,float dt){
                float speed=distance/Mathf.Max(dt,.0001f);
                walkingCycle+=distance*(2*Mathf.PI/(1.23f+.275f*speed));
                walkingIntensity=Mathf.Clamp01(speed/4.75f);
            }

            internal void Dining(bool value)=>rig.Dining(value);
            internal void SchoolLean(float pitch,float turn)=>rig.SchoolLean(pitch,turn);
            internal void Sit(bool seated)
            {
                rig.SetSeated(seated);
                var body=Root.GetComponent<CapsuleCollider>();
                if(body!=null){body.height=seated?1.23f:appliedMutation>=4?4.86f:1.62f*(1+appliedMutation/5f*.2f);body.center=Vector3.up*body.height*.5f;}
            }
            internal void Speech(DialogueVoice.Face expression) => speech = expression;

            internal Vector3 FaceFocus => rig.FaceFocus;
            internal void Pursuit(bool active) => rig.UnderPursuit=active;
            internal void Animate() => rig.Pose(motion,walkingIntensity,walkingCycle,speech);
            internal void Show(bool visible)
            {
                foreach (var renderer in renderers) renderer.enabled = visible;
                var body=Root.GetComponent<CapsuleCollider>(); if(body!=null) body.enabled=visible;
            }

            internal void Pose(Vector3 position, Vector3 heading, float motion)
            {
                Root.position = position;
                heading.y = 0;
                if (heading.sqrMagnitude > .001f) Root.rotation = Quaternion.LookRotation(heading);
                ContactPatch.Align(footShadow,position,appliedMutation);
                this.motion = motion;
                walkingIntensity = 0f;

            }

            internal Vector3? reservedLanding;
            internal float escapeRetry,blockedFor;
            Vector3 lastProgress;
            internal void TrackProgress(float dt){
                if(FlatDistance(lastProgress,Root.position)>.42f){lastProgress=Root.position;blockedFor=0;}
                else blockedFor+=dt;
            }
            internal bool LandingClear(Vector3 p,float r)=>CrowdClear(p,r+.14f);
            bool CrowdClear(Vector3 p,float radius,bool escaping=false){
                foreach(var a in crowd){
                    if(a==this||!a.Root||!a.Root.gameObject.activeInHierarchy)continue;
                    Vector3 q=a.Root.position;
                    if(a.reservedLanding.HasValue){
                        Vector3 spot=a.reservedLanding.Value;
                        float limit=radius+a.Root.GetComponent<CapsuleCollider>().radius+.16f;
                        if(FlatDistance(p,spot)<limit&&FlatDistance(p,spot)<=FlatDistance(Root.position,spot))return false;
                    }
                    if(Mathf.Abs(p.y-q.y)>1.2f||Mathf.Abs(p.x-q.x)>3||Mathf.Abs(p.z-q.z)>3)continue;
                    var c=a.Root.GetComponent<CapsuleCollider>();
                    if(!c||!c.enabled)continue;
                    float gap=FlatDistance(p,q);
                    if(gap<radius+c.radius+(radius>.75f&&c.radius>.75f?.21f:.04f)&&(!escaping||gap<=FlatDistance(Root.position,q)+.00001f))return false;
                }
                return true;
            }
            // Separate first, then steer toward the waypoint. Test every candidate against
            // the same capsule as the actor and reject wall, stair and ledge shortcuts.
            Vector3 Disperse(){
                Vector3 push=Vector3.zero;
                foreach(var a in crowd){
                    if(a==this||!a.Root||!a.Root.gameObject.activeInHierarchy)continue;
                    Vector3 delta=Root.position-a.Root.position;
                    if(Mathf.Abs(delta.y)>1.2f||delta.sqrMagnitude>6.25f)continue;
                    var other=a.Root.GetComponent<CapsuleCollider>();
                    if(!other||!other.enabled)continue;
                    delta.y=0;
                    float range=delta.magnitude;
                    if(range<.0001f)delta=Root.GetInstanceID()>a.Root.GetInstanceID()?Vector3.right:Vector3.left;
                    float space=(growing||a.growing)?2.3f:1.89f;
                    push+=delta.normalized*Mathf.Clamp01((space-range)*1.75f);
                }
                return Vector3.ClampMagnitude(push,1);
            }
            static readonly float[] turns={0,34,-34,68,-68,92,-92,125,-125,180};
            bool Veer(Vector3 intended,float distance,CapsuleCollider body,out Vector3 result){
                result=Root.position;
                Vector3 dir=intended.normalized;
                if(growing||appliedMutation>=4)dir=(dir+Disperse()*(growing?1.72f:.58f)).normalized;
                if(dir.sqrMagnitude<.01f)return false;
                foreach(float angle in turns){
                    Vector3 p=Root.position+Quaternion.Euler(0,angle,0)*dir*distance;
                    if(!CrowdClear(p,body.radius,true))continue;
                    if(!WalkGrid.Floor(p,out var safe,body.radius,body.height)||Mathf.Abs(safe.y-Root.position.y)>.31f)continue;
                    if(!WalkGrid.Link(Root.position,safe,body.radius,body.height))continue;
                    result=safe;return true;
                }
                return false;
            }
            internal bool MoveToward(Vector3 target,float speed,float dt)
            {
                Vector3 old = Point(Root.position.x,Root.position.z);
                target.y=old.y;
                Vector3 next = Vector3.MoveTowards(old,target,speed*dt);
                Vector3 heading = next-old;
                if (Physics.Raycast(next + Vector3.up*3,Vector3.down,out var floor,6,1<<GroundLayer))
                    next.y = floor.point.y;
                var ownBody=Root.GetComponent<CapsuleCollider>();float ownRadius=ownBody!=null?ownBody.radius:.27f;
                if(ownBody&&(growing||!CrowdClear(next,ownRadius,true))){
                    if(!Veer(heading,speed*dt,ownBody,out next)){
                        Pose(Root.position,heading,0);return false;
                    }
                    heading=next-Root.position;heading.y=0;
                }
                Vector3 travel=next-Root.position;
                var capsule=Root.GetComponent<CapsuleCollider>();float radius=capsule!=null?capsule.radius:.27f,top=capsule!=null?capsule.height-radius:1.35f;
                if(travel.sqrMagnitude>.000001f&&Physics.CapsuleCast(Root.position+Vector3.up*(radius+.02f),Root.position+Vector3.up*top,radius,travel.normalized,out _,travel.magnitude,1<<ObstacleLayer,QueryTriggerInteraction.Ignore)){
                    Pose(Root.position,heading,0);return false;
                }
                if(heading.sqrMagnitude>.000001f)
                    heading=Quaternion.RotateTowards(Root.rotation,Quaternion.LookRotation(heading),dt*465f)*Vector3.forward;
                Pose(next,heading, heading.sqrMagnitude > .00001f ? speed/4.4f : 0);
                walkingCycle += heading.magnitude * (2*Mathf.PI/(1.23f+.275f*speed));
                walkingIntensity = dt > .0001f ? Mathf.Clamp01(heading.magnitude/(dt*4.75f)) : 0f;
                return FlatDistance(next,target) < .04f;
            }
        }
    }
}
