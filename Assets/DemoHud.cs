using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sightline
{
    internal sealed partial class DemoHud
    {
        internal enum Threat { Quiet, Seen, Chased, Searching, Hidden }

        static readonly Color paper = new Color(.94f,.93f,.85f);
        static readonly Color panel = new Color(.052f,.075f,.074f,.90f);
        static readonly Color pale = new Color(.72f,.80f,.75f);
        static readonly Color amber = new Color(1f,.73f,.42f);
        static readonly Color red = new Color(1f,.44f,.36f);
        static readonly Color green = new Color(.63f,.91f,.75f);
        readonly RectTransform root;
        internal void Visible(bool value)=>root.gameObject.SetActive(value);
        readonly RawImage edge;
        readonly RawImage transition;
        float transitionAlpha;
        readonly Text area;
        readonly Image[] itemTiles=new Image[4];
        GameObject endingPanel;
        readonly RectTransform storyPaper;
        readonly Text storyPaperText;
        readonly RawImage storyCartoon;
        readonly Text academy;
        readonly Text snack;
        readonly Text estate;
        readonly Text lobby;
        readonly Text indoorMarker;
        readonly Text goal;
        readonly Text prompt;
        readonly Text controls;
        readonly Text state;
        readonly Text subtitle;
        readonly Text speakerName;
        readonly RectTransform keyPanel;
        readonly Text keyCount;
        readonly Text keyHelp;
        readonly Image keyScare;
        readonly CanvasGroup subtitleGroup;
        CanvasGroup phoneGroup;
        readonly CanvasGroup hideCard;
        readonly Text hideLocation;
        readonly Text hideAudio;
        RectTransform phone;
        Text sender;
        Text message;
        readonly Text shop;
        readonly Text gate;
        readonly Text alley;
        readonly Text stairs;
        readonly Text car;
        readonly Dictionary<District.Cover,Text> hides = new Dictionary<District.Cover,Text>();
        float phoneRemaining;
        float phoneMotion;
        Color edgeColor = Color.clear;

        internal DemoHud()
        {
            var screen = new GameObject("도윤의 화면",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
            root = screen.GetComponent<RectTransform>();
            screen.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = screen.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;
            edge = FullImage("시야 가장자리",EdgeTexture());
            edge.color = Color.clear;

            var left = new Vector2(0,1);
            var middle = new Vector2(.5f,1);
            var bottom = new Vector2(.5f,0);
            area = Label(root,"장소와 시각","3강의실  ·  오후 4:24",left,new Vector2(223,-34),
                new Vector2(399,23),15,pale,TextAnchor.MiddleLeft);
            Label(root,"제목","헬맘",left,new Vector2(127,-63),
                new Vector2(207,34),29,paper,TextAnchor.MiddleLeft,true);
            goal = Label(root,"목표","문방구에서 민재 만나기",left,new Vector2(223,-103),
                new Vector2(399,26),17,paper,TextAnchor.MiddleLeft);

            var attentionBand = Plate(root,"감시 상태",middle,new Vector2(0,-42),new Vector2(350,42),panel);
            keyPanel=Plate(root,"탈출 열쇠",new Vector2(1,1),new Vector2(-153,-51),new Vector2(260,72),panel);
            keyCount=Label(keyPanel,"열쇠 수집 개수","열쇠 0 / 5",new Vector2(.5f,.5f),new Vector2(0,12),new Vector2(236,32),24,amber,TextAnchor.MiddleCenter,true);
            keyHelp=Label(keyPanel,"열쇠 안내","모두 모으면 탈출 통로 개방",new Vector2(.5f,.5f),new Vector2(0,-17),new Vector2(236,23),14,pale);
            keyPanel.gameObject.SetActive(false);
            var scareRect=Plate(root,"열쇠 공포 화면",new Vector2(.5f,.5f),Vector2.zero,new Vector2(1280,720),Color.clear);scareRect.anchorMin=Vector2.zero;scareRect.anchorMax=Vector2.one;scareRect.sizeDelta=Vector2.zero;keyScare=scareRect.GetComponent<Image>();keyScare.raycastTarget=false;
            state = Label(attentionBand,"감시 상태 문구","",new Vector2(.5f,.5f),Vector2.zero,
                new Vector2(327,38),18,pale,TextAnchor.MiddleCenter,true);

            var dialog = Plate(root,"자막 바탕",bottom,new Vector2(0,143),new Vector2(846,132),
                new Color(.031f,.045f,.045f,.88f));
            subtitleGroup = dialog.gameObject.AddComponent<CanvasGroup>();
            subtitleGroup.alpha = 0;
            speakerName=Label(dialog,"대화 화자","",new Vector2(.5f,1),new Vector2(0,-19),new Vector2(796,26),18,amber,TextAnchor.MiddleLeft,true);
            subtitle = Label(dialog,"자막","",new Vector2(.5f,.5f),new Vector2(0,-17),new Vector2(796,82),20,paper,TextAnchor.MiddleLeft);
            prompt = Label(root,"현재 행동","",bottom,new Vector2(0,58),new Vector2(729,35),19,paper,
                TextAnchor.MiddleCenter,true);
            controls = Label(root,"조작","WASD 이동    마우스 시점    Shift 달리기    Space 점프    Esc 설정",bottom,
                new Vector2(0,25),new Vector2(749,23),14,pale);

            var hidePlate=Plate(root,"은신 중 상태",new Vector2(0,0),new Vector2(113,139),
                new Vector2(194,108),new Color(.035f,.087f,.071f,.91f));
            hideCard=hidePlate.gameObject.AddComponent<CanvasGroup>();
            hideCard.alpha=0;
            Plate(hidePlate,"은신 상태 표시선",new Vector2(0,.5f),new Vector2(3,0),
                new Vector2(3,77),green);
            hideLocation=Label(hidePlate,"은신처 이름","",new Vector2(.5f,.5f),new Vector2(0,16),
                new Vector2(180,31),17,green,TextAnchor.MiddleLeft,true);
            hideAudio=Label(hidePlate,"은신 중 소리","",new Vector2(.5f,.5f),new Vector2(0,-15),
                new Vector2(180,53),14,pale,TextAnchor.MiddleLeft);

            BuildPhone();
            shop = Marker("문방구",paper);
            gate = Marker("철문 출구",amber);
            alley = Marker("골목길",pale);
            stairs = Marker("놀이터 계단",pale);
            car = Marker("엄마 차",paper);
            academy = Marker("수학 학원",pale);
            snack = Marker("은하 분식",pale);
            estate = Marker("은하아파트",paper);
            lobby = Marker("101동 공동현관",pale);
            indoorMarker = Marker("강의실 뒷문",amber);
            foreach (var cover in District.HidingPlaces)
                hides.Add(cover,Marker(cover.Name,green));
            var slotTitles=new[]{"1  휴대폰","2  학원증","3   —","4   —"};
            for(int i=0;i<4;i++)
            {
                var tile=Plate(root,slotTitles[i],new Vector2(1,0),new Vector2(-205+i*52,31),new Vector2(47,47),panel);
                itemTiles[i]=tile.GetComponent<Image>();
                Label(tile,"소지품",slotTitles[i],new Vector2(.5f,.5f),Vector2.zero,new Vector2(45,39),11,paper);
            }
            Items(2);
            storyPaper=Plate(root,"살펴보는 종이",new Vector2(1,.5f),new Vector2(-209,0),
                new Vector2(362,368),new Color(.89f,.87f,.78f,.97f));
            storyPaperText=Label(storyPaper,"종이 내용","",new Vector2(.5f,.5f),Vector2.zero,
                new Vector2(318,324),19,new Color(.11f,.15f,.14f),TextAnchor.UpperLeft);
            var illustration=Rect(storyPaper,"도윤의 네 컷",new Vector2(.5f,.5f),new Vector2(0,-18),
                new Vector2(324,162));
            storyCartoon=illustration.gameObject.AddComponent<RawImage>();
            storyCartoon.texture=StoryDrawing.Cartoon;
            storyCartoon.gameObject.SetActive(false);
            storyPaperText.GetComponent<Outline>().enabled=false;
            storyPaper.gameObject.SetActive(false);
            transition = FullImage("출입구 전환",Texture2D.whiteTexture);
            transition.color = Color.clear;
        }

        internal void ClearMessage()=>phoneRemaining=0;
        internal void Phone(string from,string text)
        {
            PresentPhone(from,text);
            phoneRemaining = 6.2f;
        }

        internal void UpdateHud(string objective,string action,Threat current,string line,float pitch,float speed,float stride,float dt)
        {
            AdvanceTransition(dt);
            goal.text = WatchPrefs.Hint(objective);
            prompt.text = WatchPrefs.Hint(action);
            Color accent;
            switch (current)
            {
                case Threat.Seen: state.text = "엄마가 보고 있다"; accent = amber; break;
                case Threat.Chased: state.text = "엄마가 따라온다"; accent = red; break;
                case Threat.Searching: state.text = "시야에서 벗어남"; accent = amber; break;
                case Threat.Hidden: state.text = "숨는 중 · 발각되지 않음"; accent = green; break;
                default: state.text = "현재 보이지 않음"; accent = pale; break;
            }
            state.color = accent;
            float pulse = .5f+.5f*Mathf.Sin(Time.unscaledTime*8f);
            float intensity = current == Threat.Chased ? .34f+.14f*pulse :
                current == Threat.Hidden ? .68f : current == Threat.Seen ? .20f : current == Threat.Searching ? .12f : 0f;
            Color edgeTarget = current == Threat.Hidden ? new Color(.055f,.16f,.115f,intensity) :
                new Color(accent.r*.60f,accent.g*.33f,accent.b*.28f,intensity);
            edgeColor = Color.Lerp(edgeColor,edgeTarget,1-Mathf.Exp(-7*dt));
            edge.color = edgeColor;

            bool raised = Input.GetKey(KeyCode.Tab) || current!=Threat.Hidden && phoneRemaining>0;
            phoneRemaining=Mathf.Max(0,phoneRemaining-dt);
            phoneMotion = Mathf.MoveTowards(phoneMotion,raised ? 1f : 0f,dt*4.5f);
            float outAmount = Mathf.SmoothStep(0,1,phoneMotion);
            phoneGroup.alpha = outAmount;
            phone.anchoredPosition = new Vector2((storyPaper.gameObject.activeSelf?-515:-110) + Mathf.Sin(stride)*speed*.45f,
                Mathf.Lerp(211,309,outAmount)+Mathf.Cos(stride*2)*speed*.46f);
            phone.localRotation = Quaternion.Euler(0,0,Mathf.Sin(stride)*speed*.14f*outAmount);

            if (line.Length > 0) SetSubtitle(line);
            subtitleGroup.alpha = Mathf.MoveTowards(subtitleGroup.alpha,line.Length > 0 ? 1f : 0f,dt*6f);
        }
        void SetSubtitle(string line){
            if(DialogueVoice.Split(line,out string who,out string words)){
                speakerName.text=who switch {"서진"=>"엄마 · 한서진","도윤"=>"도윤 · 나","담임"=>"담임 선생님 · 박은주","선생님"=>"학원 선생님","민재"=>"친구 · 민재","사장님"=>"분식집 사장님","삼촌"=>"외삼촌",_=>who};
                speakerName.color=who=="서진"?amber:who=="도윤"||who=="민재"?green:pale;
                int last=line.LastIndexOf('\n');subtitle.text=(last>=0?line.Substring(0,last+1):"")+words;
            }else{speakerName.text="상황 설명";speakerName.color=pale;subtitle.text=line;}
            subtitle.fontSize=subtitle.text.Length>110?17:subtitle.text.Length>85?18:20;
            float content=Mathf.Clamp(Mathf.Ceil(subtitle.preferredHeight),29,94);
            float height=content+49;
            var plate=(RectTransform)subtitleGroup.transform;
            plate.sizeDelta=new Vector2(846,height);
            plate.anchoredPosition=new Vector2(0,(belt!=null&&belt.gameObject.activeSelf?107:77)+height*.5f);
            subtitle.rectTransform.sizeDelta=new Vector2(796,content+3);
            subtitle.rectTransform.anchoredPosition=new Vector2(0,-13);

        }

        internal void Hiding(string place, bool searching, float distance, float dt, bool campus=false)
        {
            bool active = place!=null;
            hideCard.alpha = Mathf.MoveTowards(hideCard.alpha,active ? 1f : 0f,dt*6.5f);
            if(!active) return;
            hideLocation.text = place;
            if(campus&&(place=="청소도구함"||place=="개인 사물함")){
                edge.color=new Color(.003f,.009f,.009f,.83f);
                hideLocation.text=place+" 안";
                hideAudio.text="위치 차단 중   ·   E 나가기";
                controls.text="마우스로 틈새 살피기     E 나가기";
                return;
            }
            if(campus){hideAudio.text="감시 차단 중   ·   E 나가기";return;}
            hideAudio.text = distance<6.6f && searching ? "밖에서 발소리가 가까워진다" :
                searching ? "엄마가 마지막으로 본 곳을 수색 중" : "밖을 살핀 뒤 나갈 수 있다";
        }


        internal void CapturePressure(float amount)
        {
            edge.color=new Color(.22f,.027f,.025f,amount*.78f);
            prompt.text="";
            goal.text="";
            ClearLandmarks();
        }

        internal void AdvanceTransition(float dt)
        {
            transitionAlpha=Mathf.MoveTowards(transitionAlpha,0,dt*4.8f);
            transition.color=new Color(0,0,0,transitionAlpha);
        }

        internal void Transition()
        {
            transitionAlpha = .88f;
            transition.color = new Color(0,0,0,transitionAlpha);
        }

        internal void Indoor(string room,string objective,string action,string watch,string line,
            float pitch,float speed,float stride,float dt)
        {
            area.text = room;
            controls.text = WatchPrefs.Hint(room.StartsWith("은하중학교")?"WASD 이동    Shift 달리기    Space 점프    E 조작    J 수첩    Esc 설정":room.StartsWith("3강의실") ? "WASD 이동    마우스 시점    Ctrl 앉기 / 일어서기    E 문 열기" :
                "WASD 이동    마우스 시점    E 상호작용    Tab 휴대폰    R 다시 시작");
            UpdateHud(objective,action,Threat.Quiet,line,pitch,speed,stride,dt);
            state.text = watch.Length > 0 ? WatchPrefs.Hint(watch) : room;
            state.color = watch.Contains("분필") ? amber : watch.Contains("보고 있다") ? red : pale;
        }

        internal void ShowOutdoor()
        {
            area.text = "목요일  ·  오후 4:24";
            controls.text = "WASD 이동    마우스 시점    Shift 달리기    Space 점프    Esc 설정";
            indoorMarker.gameObject.SetActive(false);
        }

        internal void ClearLandmarks()
        {
            foreach(var marker in new[]{shop,gate,alley,stairs,car,academy,snack,estate,lobby})
                marker.gameObject.SetActive(false);
            foreach(var mark in hides.Values)
                mark.gameObject.SetActive(false);
            indoorMarker.gameObject.SetActive(false);
        }

        internal void IndoorHint(Camera camera,string label,Vector3 world)
        {
            indoorMarker.gameObject.name = label;
            Place(indoorMarker,camera,world,true);
        }


        internal void Landmarks(Camera camera,bool talked,bool pursued,District.Cover nearby)
        {
            drawn.Clear();
            Place(shop,camera,Chapter2.Shop+Vector3.up*2.05f,!talked);
            Place(car,camera,Chapter2.Car+Vector3.up*1.88f,talked);
            Place(academy,camera,Chapter2.AcademyDoor+Vector3.up*2.15f,Chapter2.FlatDistance(camera.transform.position,Chapter2.AcademyDoor)<8.5f);
            Place(snack,camera,Interiors.SnackEntrance+Vector3.up*2.10f,Chapter2.FlatDistance(camera.transform.position,Interiors.SnackEntrance)<12);
            Place(estate,camera,Chapter2.Point(0,22f,1.85f),camera.transform.position.z>12f && camera.transform.position.z<23f);
            Place(lobby,camera,EstateExterior.LobbyDoor+Vector3.up*2.31f,Chapter2.FlatDistance(camera.transform.position,EstateExterior.LobbyDoor)<7f);
            Place(gate,camera,Chapter2.Gate+Vector3.up*.65f,pursued);
            Place(alley,camera,Chapter2.Point(-5.55f,5.45f,1.16f),pursued && camera.transform.position.z<16f && Vector3.Dot(camera.transform.forward,Vector3.forward)>.1f);
            Place(stairs,camera,Chapter2.Point(4.0f,5.2f,1.16f),pursued && camera.transform.position.z<16f && Vector3.Dot(camera.transform.forward,Vector3.forward)>.1f);
            foreach (var pair in hides)
            {
                float distance = Chapter2.FlatDistance(camera.transform.position,pair.Key.Entry);
                Place(pair.Value,camera,pair.Key.Entry + Vector3.up*1.35f,
                    distance < (pursued ? 9.5f : 5.5f) && pair.Key != nearby && Vector3.Dot(camera.transform.forward,pair.Key.Entry-camera.transform.position)>0);
            }
        }

        internal void Items(int slot)
        {
            if(slot<=0) return;
            for(int i=0;i<itemTiles.Length;i++)
                itemTiles[i].color=i==slot-1?new Color(.23f,.48f,.38f,.9f):panel;
            if(slot==1) phoneRemaining=5.0f;
        }

        internal void StoryChaseTarget(Camera camera,bool keysReady)
        {
            shop.gameObject.SetActive(false);
            car.gameObject.SetActive(false);
            gate.gameObject.SetActive(false);
            Place(snack,camera,Interiors.SnackEntrance+Vector3.up*2.10f,keysReady);
        }

        internal void StoryArea(string text) => area.text=text;
        internal void Keys(int count,bool active,float pulse){keyPanel.gameObject.SetActive(active);keyCount.text="열쇠 "+count+" / 5";keyCount.color=count==5?green:amber;keyScare.color=active?new Color(.12f,.02f,.02f,Mathf.Clamp01(pulse)*.18f):Color.clear;}
        internal void Pursuers(int count){keyHelp.text="엄마 "+count+"명 · 실내·야외 수색";}

        internal void StoryDocument(string text)
        {
            storyPaper.gameObject.SetActive(!string.IsNullOrEmpty(text));
            if(text!=null) storyPaperText.text=text;
            bool cartoon=text!=null&&text.StartsWith("활동지 뒷면");
            storyCartoon.gameObject.SetActive(cartoon);
            storyPaper.sizeDelta=cartoon?new Vector2(454,483):new Vector2(362,368);
            storyPaper.anchoredPosition=cartoon?new Vector2(-251,27):new Vector2(-209,0);
            storyPaperText.rectTransform.sizeDelta=cartoon?new Vector2(420,458):new Vector2(318,324);
            if(!cartoon && text!=null && text.Length>125){
                storyPaper.sizeDelta=new Vector2(494,484);
                storyPaper.anchoredPosition=new Vector2(-267,0);
                storyPaperText.rectTransform.sizeDelta=new Vector2(450,440);
            }
            if(cartoon){
                storyPaperText.text="활동지 뒷면    /    마지막 칸에서만 자는 아이";
                var frame=storyCartoon.rectTransform;
                frame.sizeDelta=new Vector2(420,420);frame.anchoredPosition=new Vector2(0,-15);
            }
        }

        internal void StoryInventory(bool hasPhone,bool hasPaper,bool hasInvite,bool hasGift)
        {
            string[] names={hasPhone?"휴대폰":"사물함",hasPaper?"활동지":"—",
                hasInvite?"초대장":"—",hasGift?"선물":"—"};
            for(int i=0;i<4;i++) itemTiles[i].GetComponentInChildren<Text>().text=names[i];
        }

        internal void ResetEnding()
        {
            if(endingPanel!=null) UnityEngine.Object.Destroy(endingPanel);
        }

        internal void End(string title,string text,bool bad=false)
        {
            var coat = Rect(root,"엔딩 배경",Vector2.zero,Vector2.zero,Vector2.zero);
            endingPanel=coat.gameObject;
            coat.anchorMax = Vector2.one;
            coat.gameObject.AddComponent<Image>().color = new Color(.035f,.064f,.059f,.97f);
            var center = new Vector2(.5f,.5f);
            var accent=bad?new Color(1f,.49f,.39f):green;
            if(bad)coat.GetComponent<Image>().color=new Color(.073f,.038f,.041f,.985f);
            Plate(coat,"구분선",center,new Vector2(-226,180),new Vector2(98,2),accent);
            Label(coat,"2장",bad?"헬맘  /  배드 엔딩":"헬맘  /  내가 한 말",center,new Vector2(0,137),new Vector2(550,38),17,accent,
                TextAnchor.MiddleLeft);
            Label(coat,"결말",title,center,new Vector2(0,79),new Vector2(550,58),41,paper,TextAnchor.MiddleLeft,true);
            Label(coat,"마지막 대사",text,center,new Vector2(0,-43),new Vector2(550,161),bad?19:21,paper,TextAnchor.MiddleLeft);
            if(bad){BadEndingPrompt(coat);return;}
            Label(coat,"재시작","R  다시 플레이",center,new Vector2(0,-162),new Vector2(550,30),17,green,
                TextAnchor.MiddleLeft);
        }

        RawImage FullImage(string name,Texture texture)
        {
            var frame = Rect(root,name,Vector2.zero,Vector2.zero,Vector2.zero);
            frame.anchorMax = Vector2.one;
            var image = frame.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        static Texture2D EdgeTexture()
        {
            const int size = 128;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels = new Color[size*size];
            for (int y=0; y<size; y++)
            for (int x=0; x<size; x++)
            {
                float u = (float)x/(size-1)*2-1;
                float v = (float)y/(size-1)*2-1;
                float border = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.38f,1.18f,Mathf.Sqrt(u*u+v*v)));
                pixels[y*size+x] = new Color(1,1,1,border);
            }
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels(pixels);
            texture.Apply(false,true);
            return texture;
        }

        Text Marker(string name,Color color)
        {
            return Label(root,name,name,new Vector2(.5f,.5f),Vector2.zero,new Vector2(158,28),16,
                color,TextAnchor.MiddleCenter,true);
        }

        readonly List<Vector2> drawn=new List<Vector2>(18);
        void Place(Text label,Camera camera,Vector3 world,bool show)
        {
            label.gameObject.SetActive(show);
            if (!show) return;
            Vector3 screen = camera.WorldToScreenPoint(world);
            if (screen.z <= 0f)
            {
                float side = Vector3.Dot(camera.transform.right,world-camera.transform.position);
                screen.x = side < 0 ? 0 : Screen.width;
                screen.y = Screen.height*.50f;
            }
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,screen,null,out Vector2 point);
            Vector2 bounds = root.rect.size*.5f;
            label.text = point.x < -bounds.x+84 ? "‹  "+label.name :
                point.x > bounds.x-84 ? label.name+"  ›" : label.name;
            var spot = new Vector2(
                Mathf.Clamp(point.x,-bounds.x+(bag!=null&&bag.gameObject.activeInHierarchy?388:103),bounds.x-103),
                Mathf.Clamp(point.y,-bounds.y+(subtitleGroup.alpha>.05f?241:142),bounds.y-144));
            bool extra=label!=indoorMarker&&label!=snack;
            if(extra&&Mathf.Abs(spot.x)<134&&Mathf.Abs(spot.y)<122)
                spot.y=133;
            if(extra){
                for(int n=0;n<8;n++){
                    bool conflict=false;
                    foreach(var old in drawn)if(Mathf.Abs(spot.y-old.y)<29&&Mathf.Abs(spot.x-old.x)<162){conflict=true;break;}
                    if(!conflict)break;
                    spot.y+=31;
                    if(spot.y>bounds.y-132){label.gameObject.SetActive(false);return;}
                }
                drawn.Add(spot);
            }
            label.rectTransform.anchoredPosition=spot;
        }

        static RectTransform Plate(Transform parent,string name,Vector2 anchor,Vector2 pos,Vector2 size,Color color)
        {
            var rect = Rect(parent,name,anchor,pos,size);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        static Text Label(Transform parent,string name,string value,Vector2 anchor,Vector2 pos,Vector2 size,
            int fontSize,Color color,TextAnchor align=TextAnchor.MiddleCenter,bool bold=false)
        {
            var rect = Rect(parent,name,anchor,pos,size);
            var label = rect.gameObject.AddComponent<LocalLabel>();
            label.font = Words.Face;
            label.fontSize = fontSize;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.color = color;
            label.text = value;
            label.alignment = align;
            label.raycastTarget = false;
            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(.025f,.04f,.04f,.94f);
            outline.effectDistance = new Vector2(.85f,-.85f);
            return label;
        }

        static RectTransform Rect(Transform parent,string name,Vector2 anchor,Vector2 pos,Vector2 size)
        {
            var rect = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            return rect;
        }
    }
}
