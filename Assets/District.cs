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
        static Material treeMaterial;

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
            sun.color = new Color(1,.89f,.77f);
            sun.intensity = .96f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .76f;
            sun.transform.rotation = Quaternion.Euler(48,-34,0);
            var sky = Resources.Load<Shader>("NeighborhoodSky");
            if (sky != null) RenderSettings.skybox = new Material(sky);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.65f,.69f,.71f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.57f,.62f,.64f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 17;
            RenderSettings.fogEndDistance = 61;

            Ground("남쪽 도로",0,-4,28,18,0,asphalt);
            Ground("낮은 지대",0,12.3f,28,14.6f,-1.4f,concrete);
            Ground("놀이터 바닥",6.5f,13.6f,6.6f,7.5f,-1.37f,new Color(.39f,.48f,.37f));
            Ground("문방구 보도",.4f,2.4f,8.6f,3.2f,.03f,concrete);

            PlaygroundStairs();

            var ramp=Box("골목 아스팔트 경사로",Point(-5.8f,7.31f,-.82f),Point(5.30f,4.83f,.23f),asphalt,9);
            ramp.rotation=Quaternion.Euler(16.9f,0,0);
            Finish(ramp,PhotoArt.Surface.Asphalt,2.2f,2f,Color.white);
            for (int i = 0; i < 6; i++)
                Box("횡단보도",Point(-4.8f+i*.68f,-6.7f,.015f),Point(.34f,1.5f,.025f),cream);
            for (int i = 0; i < 8; i++)
                Box("차선",Point(-11+i*2.6f,-10.85f,.016f),Point(1.3f,.08f,.02f),cream);

            Building("수학 학원",-10.7f,-3.0f,6,3.5f,3.2f,0,new Color(.63f,.67f,.63f));
            Sign("수학 학원",Point(-10.5f,-4.78f,2.70f),.31f,cream,teal,4);
            Box("학원 옆문",Point(-9,-4.79f,1.03f),Point(1.10f,.10f,2.05f),dark);
            Finish(Box("문틀",Point(-9,-4.84f,1.0f),Point(1.04f,.065f,2.02f),dark), PhotoArt.Surface.Shutter, 1, 1, Color.white);
            Box("옆문 유리",Point(-9,-4.85f,1.43f),Point(.76f,.03f,.68f),teal);
            Box("출입등",Point(-9,-4.88f,2.15f),Point(.25f,.17f,.10f),new Color(.68f,.78f,.43f));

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
            Finish(Box("놀이터 담장",Point(7.7f,6.9f,.1f),Point(4.15f,.24f,1.4f),dark,ObstacleLayer), PhotoArt.Surface.Brick, 2f, 1f, Color.white);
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
            BuildDriverDoor(familyCar);
            Vehicle(-11.7f,8.5f,-1.4f,new Color(.38f,.32f,.29f));
            Finish(Box("철문",Point(.4f,120.53f,-.38f),Point(3.7f,.23f,2.05f),teal,ObstacleLayer), PhotoArt.Surface.Shutter, 2f, 1f, Color.white);
            for (int i = 0; i < 10; i++)
                Box("철문 바",Point(-1.3f+i*.38f,120.39f,-.4f),Point(.065f,.06f,1.97f),concrete);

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

            internal Cover(string name,Vector3 entry,Vector3 inside,float radius=1.15f)
            {
                Name = name;
                Entry = entry;
                Inside = inside;
                Radius = radius;
            }
        }

        static readonly List<Cover> covers = new List<Cover>();

        internal static IEnumerable<Cover> HidingPlaces => covers;
        internal static void RegisterCover(string name, Vector3 entry, Vector3 inside,float radius=1.15f) =>
            covers.Add(new Cover(name,entry,inside,radius));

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
            var seatBody=student.gameObject.AddComponent<CapsuleCollider>(); seatBody.radius=.26f; seatBody.height=1.22f; seatBody.center=Vector3.up*.61f;
            seatedRigs[student]=new FigureRig(student,"수업 중인 학생",
                variant%2==0?new Color(.22f,.28f,.34f):new Color(.38f,.40f,.42f),true,variant);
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
                    Box("옆 건물 창",Point(-13.231f,z,h),Point(.047f,1.64f,1.10f),teal);
                    Box("맞은편 점포 창",Point(12.233f,z+4.6f,h),Point(.047f,1.85f,1.07f),dark);
                }
                float x = -12f + i*5.9f;
                for (int level = 0; level < 3; level++)
                    Box("대로 상가 창",Point(x,-15.98f,.57f + level*1.6f),
                        Point(3.1f,.048f,.85f),teal);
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
                float top=-(i+1)*rise, z=start+(i+.5f)*depth;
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
            Sign("놀이터",Point(5.62f,4.72f,1.38f),.17f,Color.white,new Color(.23f,.34f,.31f),.64f);
            DetailModels.Tube("놀이터 표지 기둥",Point(5.62f,4.72f,0),Point(5.62f,4.72f,1.37f),.045f,metal);
        }

        static void Playground()
        {
            PlaygroundEquipment.Swing(7.1f,11.88f,-1.37f,1,rust);
            DetailModels.FinishDetail(Box("놀이터 벤치",Point(7.4f,14.5f,-.93f),Point(2.4f,.46f,.16f),
                cream,ObstacleLayer),5,Color.white);
            DetailModels.ChairLegs(7.4f,14.5f,-1.4f,.39f,.98f,.15f);
            Box("벤치 등받이",Point(7.4f,14.71f,-.67f),Point(2.4f,.1f,.48f),rust);
        }

        internal static void Lamp(float x,float z,float y)
        {
            DetailModels.Tube("가로등 기둥",Point(x,z,y),Point(x,z,y+3.1f),.095f,dark);
            Shape("가로등 하우징",PrimitiveType.Sphere,Point(x,z,y+3.14f),Point(.54f,.31f,.105f),dark);
            Shape("가로등 확산 유리",PrimitiveType.Sphere,Point(x,z,y+3.111f),Point(.44f,.245f,.063f),cream);
        }



        static Transform driverDoor;

        static void BuildDriverDoor(Transform car)
        {
            driverDoor = new GameObject("운전석 문 경첩").transform;
            driverDoor.SetParent(car,false);
            driverDoor.localPosition = Point(.889f,.59f,.52f);
            CarPart(driverDoor,"운전석 문 패널",PrimitiveType.Cube,Point(.021f,-.42f,.076f),
                Point(.055f,.83f,.46f),new Color(.25f,.29f,.32f));
            var window=CarPart(driverDoor,"운전석 유리",PrimitiveType.Cube,Point(-.176f,-.42f,.56f),
                Point(.039f,.75f,.40f),new Color(.12f,.17f,.19f));
            window.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(PhotoArt.Vehicle[1],new Color(.60f,.69f,.71f));
            CarPart(driverDoor,"운전석 손잡이",PrimitiveType.Cube,Point(.059f,-.67f,.255f),
                Point(.041f,.17f,.038f),new Color(.53f,.54f,.52f));
        }

        internal static void DriverDoor(float angle)
        {
            if (driverDoor != null) driverDoor.localRotation = Quaternion.Euler(0,-angle,0);
        }

        internal static Transform Vehicle(float x, float z, float y, Color color)
        {
            var car = new GameObject("주차된 소형 세단").transform;
            car.position = Point(x,z,y);
            var carMaps=PhotoArt.Vehicle;
            var paint = TexturedMaterial(carMaps[0],Color.Lerp(color,Color.white,.56f));
            paint.SetFloat("_Glossiness", .64f);
            paint.SetFloat("_Metallic", .24f);
            var glass = TexturedMaterial(carMaps[1],new Color(.60f,.69f,.71f));
            glass.SetFloat("_Glossiness", .72f);
            glass.SetFloat("_Metallic", .32f);
            MeshShell(car, "둥근 차체", paint, new[] {
                new Vector4(-1.89f,.66f,.35f,.61f), new Vector4(-1.73f,.88f,.29f,.76f),
                new Vector4(-.93f,.93f,.27f,.84f), new Vector4(.83f,.92f,.27f,.80f),
                new Vector4(1.69f,.87f,.29f,.68f), new Vector4(1.88f,.68f,.36f,.55f)
            });
            MeshShell(car, "앞뒤 유리와 측면 창", glass, new[] {
                new Vector4(-1.21f,.70f,.74f,.84f), new Vector4(-.62f,.71f,.75f,1.37f),
                new Vector4(.35f,.71f,.75f,1.42f), new Vector4(1.12f,.69f,.73f,.80f)
            }, paint);
            var obstacle = new GameObject("차량 충돌");
            obstacle.transform.SetParent(car,false);
            obstacle.layer = ObstacleLayer;
            var box = obstacle.AddComponent<BoxCollider>();
            box.center = Vector3.up * .45f;
            box.size = new Vector3(1.83f,.74f,3.64f);


            CarPart(car,"전면 공기흡입구",PrimitiveType.Cube,Point(0,1.86f,.47f),Point(1.07f,.055f,.14f),dark);
            CarPart(car,"후면 번호판",PrimitiveType.Cube,Point(0,-1.884f,.47f),Point(.43f,.035f,.11f),cream);
            CarPart(car,"전면 번호판",PrimitiveType.Cube,Point(0,1.89f,.36f),Point(.41f,.025f,.095f),cream);
            var rubber = new Color(.037f,.037f,.041f);
            var alloy = new Color(.48f,.49f,.50f);
            foreach (int side in new[] { -1, 1 })
            {
                var lamp=CarPart(car,"전조등",PrimitiveType.Sphere,Point(side*.59f,1.78f,.625f),Point(.50f,.195f,.14f),cream);
                lamp.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(carMaps[3],Color.white);
                CarPart(car,"바퀴 위 펜더",PrimitiveType.Sphere,Point(side*.82f,1.175f,.54f),Point(.245f,.79f,.33f),color);
                CarPart(car,"후미등",PrimitiveType.Sphere,Point(side*.59f,-1.80f,.62f),Point(.45f,.15f,.16f),new Color(.51f,.077f,.051f));
                CarPart(car,"사이드미러",PrimitiveType.Sphere,Point(side*.92f,.66f,.94f),Point(.31f,.20f,.15f),color);
                CarPart(car,"유리창 기둥",PrimitiveType.Cube,Point(side*.71f,-.15f,1.12f),Point(.052f,.07f,.52f),dark);
                foreach (float end in new[] { -1.19f, 1.13f })
                {
                    var wheel = CarPart(car,"고무 타이어",PrimitiveType.Cylinder,Point(side*.82f,end,.315f),
                        new Vector3(.635f,.113f,.635f),rubber);
                    wheel.localRotation = Quaternion.Euler(0,0,90);
                    wheel.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(carMaps[2],new Color(.41f,.43f,.45f));
                    var rim = CarPart(car,"알루미늄 휠",PrimitiveType.Cylinder,Point(side*.943f,end,.315f),
                        new Vector3(.39f,.011f,.39f),alloy);
                    rim.localRotation = Quaternion.Euler(0,0,90);
                    for (int spoke = 0; spoke < 5; spoke++)
                    {
                        var spokeAngle = spoke * 72f;
                        var insert = CarPart(car,"휠 스포크",PrimitiveType.Cube,Point(side*.955f,end,.315f),
                            Point(.012f,.35f,.023f),rubber);
                        insert.localRotation = Quaternion.Euler(spokeAngle,0,0);
                    }
                }
                CarPart(car,"앞문 손잡이",PrimitiveType.Cube,Point(side*.919f,.12f,.76f),Point(.025f,.17f,.032f),alloy);
                CarPart(car,"뒷문 손잡이",PrimitiveType.Cube,Point(side*.918f,-.74f,.77f),Point(.025f,.16f,.029f),alloy);
            }
            return car;
        }

        static Transform CarPart(Transform parent,string name,PrimitiveType primitive,Vector3 local,Vector3 size,Color color)
        {
            var part = Shape(name,primitive,local,size,color);
            part.SetParent(parent,false);
            return part;
        }

        // Each ring describes the width and shoulder heights across the sedan.
        static void MeshShell(Transform parent,string name,Material shellMaterial,Vector4[] rings,Material roofPaint = null)
        {
            const int sides = 8;
            var vertices = new Vector3[rings.Length*sides];
            var uv = new Vector2[vertices.Length];
            var faces = new List<int>();
            var roof = new List<int>();
            for (int i = 0; i < rings.Length; i++)
            {
                Vector4 r = rings[i];
                float width = r.y, low = r.z, high = r.w, z = r.x;
                var corners = new[] {
                    Point(-width*.76f,z,low), Point(width*.76f,z,low),
                    Point(width,z,Mathf.Lerp(low,high,.2f)), Point(width*.985f,z,Mathf.Lerp(low,high,.7f)),
                    Point(width*.79f,z,high), Point(-width*.79f,z,high),
                    Point(-width*.985f,z,Mathf.Lerp(low,high,.7f)), Point(-width,z,Mathf.Lerp(low,high,.2f))
                };
                for (int j = 0; j < sides; j++)
                {
                    int a = i*sides+j, b = i*sides+(j+1)%sides;
                    vertices[a] = corners[j];
                    uv[a]=new Vector2((float)i/(rings.Length-1), corners[j].y*1.23f);
                    if (i == 0) continue;
                    var partFaces = roofPaint != null && i == 2 && j == 4 ? roof : faces;
                    partFaces.AddRange(new[] { a,b-sides,b, a,a-sides,b-sides });
                }
            }
            int last = (rings.Length-1)*sides;
            for (int j = 1; j < sides-1; j++)
                faces.AddRange(new[] { 0,j+1,j, last,last+j,last+j+1 });
            var mesh = new Mesh { name=name, vertices=vertices, uv=uv, subMeshCount = roofPaint == null ? 1 : 2 };
            mesh.SetTriangles(faces,0);
            if (roofPaint != null) mesh.SetTriangles(roof,1);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var item = new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            item.transform.SetParent(parent,false);
            item.GetComponent<MeshFilter>().sharedMesh = mesh;
            item.GetComponent<MeshRenderer>().sharedMaterials = roofPaint == null
                ? new[] { shellMaterial } : new[] { shellMaterial, roofPaint };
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
            Finish(Box("석재 건물 기단",Point(x,z,ground+.22f),Point(width+.035f,depth+.035f,.42f),dark),PhotoArt.Surface.Concrete,width/1.6f,1f,new Color(.58f,.60f,.58f));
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
            float walkingCycle, walkingIntensity, motion;
            DialogueVoice.Face speech;
            int appliedMutation;
            internal void Mutation(int stage){stage=Mathf.Clamp(stage,0,5);if(stage==appliedMutation)return;float radius=stage>=4?.81f:.27f*(1+stage/5f*.3f),height=stage>=4?4.86f:1.62f*(1+stage/5f*.2f);if(stage>appliedMutation&&Physics.CheckCapsule(Root.position+Vector3.up*(radius+.02f),Root.position+Vector3.up*(height-radius),radius,1<<ObstacleLayer,QueryTriggerInteraction.Ignore))return;appliedMutation=stage;rig.Mutation(stage);var body=Root.GetComponent<CapsuleCollider>();if(body!=null){body.radius=radius;body.height=height;body.center=Vector3.up*height*.5f;}}
            internal Actor(Transform root,FigureRig rig)
            {
                Root=root;
                crowd.RemoveAll(a=>a.Root==null);crowd.Add(this);
                this.rig=rig;
                renderers=root.GetComponentsInChildren<Renderer>();
            }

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
                if (heading.sqrMagnitude > .001f) Root.rotation = Quaternion.LookRotation(heading);
                this.motion = motion;
                walkingIntensity = 0f;

            }

            bool CrowdClear(Vector3 p,float radius){foreach(var a in crowd){if(a==this||a.Root==null||!a.Root.gameObject.activeInHierarchy)continue;var c=a.Root.GetComponent<CapsuleCollider>();if(c==null||!c.enabled||Mathf.Abs(p.y-a.Root.position.y)>1.2f)continue;if(FlatDistance(p,a.Root.position)<radius+c.radius+.04f)return false;}return true;}
            internal bool MoveToward(Vector3 target,float speed,float dt)
            {
                Vector3 old = Point(Root.position.x,Root.position.z);
                target.y=old.y;
                Vector3 next = Vector3.MoveTowards(old,target,speed*dt);
                Vector3 heading = next-old;
                if (Physics.Raycast(next + Vector3.up*3,Vector3.down,out var floor,6,1<<GroundLayer))
                    next.y = floor.point.y;
                var ownBody=Root.GetComponent<CapsuleCollider>();float ownRadius=ownBody!=null?ownBody.radius:.27f;
                if(!CrowdClear(next,ownRadius)){Vector3 horizontal=next-Root.position;horizontal.y=0;Vector3 side=Vector3.Cross(Vector3.up,horizontal.normalized);bool detour=false;foreach(int sign in new[]{1,-1}){var p=Root.position+side*(sign*speed*dt);if(CrowdClear(p,ownRadius)&&WalkGrid.Floor(p,out var safe,ownRadius,ownBody!=null?ownBody.height:1.62f)&&WalkGrid.Link(Root.position,safe,ownRadius,ownBody!=null?ownBody.height:1.62f)){next=safe;detour=true;break;}}if(!detour){Pose(Root.position,heading,0);return false;}}
                Vector3 travel=next-Root.position;
                var capsule=Root.GetComponent<CapsuleCollider>();float radius=capsule!=null?capsule.radius:.27f,top=capsule!=null?capsule.height-radius:1.35f;
                if(travel.sqrMagnitude>.000001f&&Physics.CapsuleCast(Root.position+Vector3.up*(radius+.02f),Root.position+Vector3.up*top,radius,travel.normalized,out _,travel.magnitude,1<<ObstacleLayer,QueryTriggerInteraction.Ignore)){
                    Pose(Root.position,heading,0);return false;
                }
                Pose(next,heading, heading.sqrMagnitude > .00001f ? speed/4.4f : 0);
                walkingCycle += heading.magnitude * (2*Mathf.PI/(1.23f+.275f*speed));
                walkingIntensity = dt > .0001f ? Mathf.Clamp01(heading.magnitude/(dt*4.75f)) : 0f;
                return FlatDistance(next,target) < .04f;
            }
        }
    }
}
