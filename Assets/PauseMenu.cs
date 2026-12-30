using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sightline
{
    internal sealed class PauseMenu
    {
        const string Preferences="Sightline.Settings.1";
        readonly Canvas canvas;
        readonly Func<bool> save;
        readonly Func<bool> load;
        readonly Text status;
        bool open;
        readonly System.Collections.Generic.List<GameObject> gameplayButtons=new System.Collections.Generic.List<GameObject>();
        Text heading,resumeLabel;
        internal void TitleContext(bool value){foreach(var button in gameplayButtons)button.SetActive(!value);heading.text=value?"설정":"일시 정지";resumeLabel.text=value?"메인 화면으로":"계속하기";}
        internal bool Open => open;

        [Serializable]
        sealed class Settings
        {
            public float sensitivity=2.8f;
            public float volume=.85f;
            public float voice=1f, effects=1f;
            public int quality=-1;
            public int width, height;
            public bool fullscreen;
            public bool vsync;
            public int fps=60;
        }

        readonly Settings settings;
        internal float Sensitivity => settings.sensitivity;
        internal static float VoiceVolume {get;private set;}=1f;
        internal static float EffectsVolume {get;private set;}=1f;
        int width, height;
        bool fullscreen;
        readonly Resolution[] resolutions;

        internal PauseMenu(Action resume,Action restart,Func<bool> save,Func<bool> load)
        {
            this.save=save; this.load=load;
            settings=JsonUtility.FromJson<Settings>(PlayerPrefs.GetString(Preferences,"{}")) ?? new Settings();
            settings.sensitivity=Mathf.Clamp(settings.sensitivity, .5f, 9f);
            if(settings.fps<=0) settings.fps=60;
            if(settings.width<=0 || settings.height<=0)
            {
                settings.width=Screen.width; settings.height=Screen.height;
                settings.fullscreen=Screen.fullScreen;
            }
            width=settings.width; height=settings.height; fullscreen=settings.fullscreen;

            if(UnityEngine.Object.FindAnyObjectByType<EventSystem>()==null)
                new GameObject("메뉴 입력",typeof(EventSystem),typeof(StandaloneInputModule));
            var root=new GameObject("일시 정지",typeof(RectTransform),typeof(Canvas),
                typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvas=root.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=100;
            var scaler=root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280,720);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Shrink;

            var shade=Panel(root.transform,"배경",Vector2.zero,Vector2.zero,new Color(.016f,.027f,.024f,.91f));
            shade.anchorMin=Vector2.zero;
            shade.anchorMax=Vector2.one;
            var body=Panel(shade,"설정 창",Vector2.zero,new Vector2(936,660),new Color(.08f,.13f,.119f,.99f));
            heading=Label(body,"일시 정지",new Vector2(-305,221),new Vector2(219,54),32);
            Label(body,"화면 · 조작 · 소리",new Vector2(172,221),new Vector2(470,49),28);
            Button(body,"계속하기",new Vector2(-333,142),new Vector2(213,47),resume);
            resumeLabel=body.Find("계속하기/글자").GetComponent<Text>();
            Button(body,"다시 시작",new Vector2(-333,86),new Vector2(213,47),restart);
            Button(body,"저장하기",new Vector2(-333,30),new Vector2(213,47),
                ()=>SetStatus(this.save()?"저장했습니다.":"여기서는 저장할 수 없습니다."));
            Button(body,"불러오기",new Vector2(-333,-26),new Vector2(213,47),
                ()=>SetStatus(this.load()?"저장한 게임을 불러왔습니다.":"저장된 게임이 없습니다."));
            foreach(string name in new[]{"다시 시작","저장하기","불러오기"})gameplayButtons.Add(body.Find(name).gameObject);

            var languages=new[]{"한국어","English","日本語","简体中文"};
            var note=Label(body,"",new Vector2(-325,-234),new Vector2(257,50),14);
            void LanguageRow(bool audio,int y){
                Label(body,audio?"음성 언어 / Voice":"자막 언어 / Text",new Vector2(-325,y),new Vector2(248,28),16);
                var chosen=Label(body,"",new Vector2(-325,y-32),new Vector2(142,35),18);
                chosen.color=new Color(.57f,.94f,.8f);
                void Refresh(){
                    int n=audio?DubLanguage.Current:Words.Current;
                    chosen.text=languages[n];
                    note.text=DubLanguage.Current==0?"":"미더빙 대사는 한국어로 재생됩니다.";
                }
                void Adjust(int delta){
                    int n=((audio?DubLanguage.Current:Words.Current)+delta+4)%4;
                    if(audio)DubLanguage.Set(n);else Words.Set(n);
                    Refresh();
                }
                Button(body,audio?"‹":"<",new Vector2(-421,y-32),new Vector2(42,36),()=>Adjust(-1));
                Button(body,audio?"›":">",new Vector2(-229,y-32),new Vector2(42,36),()=>Adjust(1));
                Refresh();
            }
            LanguageRow(false,-74);LanguageRow(true,-151);
            resolutions=new[] { Size(960,540),Size(1280,720),Size(1600,900),
                Size(1920,1080),Size(2560,1440),Size(Screen.currentResolution.width,Screen.currentResolution.height) };
            int resolutionIndex=Array.FindIndex(resolutions,r=>r.width==width && r.height==height);
            if(resolutionIndex<0) resolutionIndex=1;
            Selector(body,"해상도",151,Array.ConvertAll(resolutions,r=>$"{r.width} × {r.height}"),resolutionIndex,
                i=>{ width=resolutions[i].width; height=resolutions[i].height; });
            Selector(body,"화면 모드",99,new[]{"창 모드","전체 화면"},fullscreen?1:0,i=>fullscreen=i==1);
            var names=QualitySettings.names;
            Selector(body,"그래픽 품질",47,names.Length>0?names:new[]{"기본"},
                settings.quality>=0?settings.quality:QualitySettings.GetQualityLevel(),
                i=>{ settings.quality=i; ApplyLive(); });
            Selector(body,"화면 동기화",-5,new[]{"끄기","켜기"},settings.vsync?1:0,
                i=>{ settings.vsync=i==1; ApplyLive(); });
            int[] fps={30,60,120};
            Selector(body,"프레임 제한",-57,new[]{"30 FPS","60 FPS","120 FPS"},Mathf.Max(0,Array.IndexOf(fps,settings.fps)),
                i=>{ settings.fps=fps[i]; ApplyLive(); });
            ValueSlider(body,"마우스 감도",-109,.5f,9f,settings.sensitivity,
                v=>{ settings.sensitivity=v; ApplyLive(); });
            ValueSlider(body,"전체 음량",-161,0f,1f,settings.volume,
                v=>{ settings.volume=v; ApplyLive(); });
            ValueSlider(body,"대사 음량",-207,0f,1f,settings.voice,
                v=>{ settings.voice=v; ApplyLive(); });
            ValueSlider(body,"효과음 음량",-250,0f,1f,settings.effects,
                v=>{ settings.effects=v; ApplyLive(); });
            Button(body,"화면 설정 적용",new Vector2(146,-300),new Vector2(230,45),ApplyVideo);
            status=Label(body,"",new Vector2(-325,-285),new Vector2(262,48),16);
            ApplyLive();
            if(PlayerPrefs.HasKey(Preferences)) Screen.SetResolution(settings.width,settings.height,
                settings.fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
            SetOpen(false);
        }

        internal void SetOpen(bool value)
        {
            open=value;
            canvas.gameObject.SetActive(value);
            if(value&&EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(resumeLabel.GetComponentInParent<Button>().gameObject);
            Time.timeScale=value?0f:1f;
            AudioListener.pause=value;

        }

        void SetStatus(string text) => status.text=text;

        void ApplyLive()
        {
            if(settings.quality>=0 && settings.quality<QualitySettings.names.Length)
                QualitySettings.SetQualityLevel(settings.quality,true);
            QualitySettings.vSyncCount=settings.vsync?1:0;
            Application.targetFrameRate=settings.fps;
            AudioListener.volume=settings.volume;
            VoiceVolume=settings.voice; EffectsVolume=settings.effects;
            PlayerPrefs.SetString(Preferences,JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
        }

        void ApplyVideo()
        {
            settings.width=width; settings.height=height; settings.fullscreen=fullscreen;
            Screen.SetResolution(width,height,fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
            ApplyLive();
            SetStatus("화면 설정을 적용했습니다.");
        }

        static Resolution Size(int width,int height) => new Resolution { width=width,height=height };

        static void Selector(Transform parent,string label,float y,string[] choices,int value,Action<int> changed)
        {
            int index=Mathf.Clamp(value,0,choices.Length-1);
            Label(parent,label,new Vector2(-58,y),new Vector2(164,39),18);
            var display=Label(parent,choices[index],new Vector2(204,y),new Vector2(196,39),17);
            void Step(int amount)
            {
                index=(index+amount+choices.Length)%choices.Length;
                display.text=choices[index];
                changed(index);
            }
            Button(parent,"‹",new Vector2(85,y),new Vector2(36,38),()=>Step(-1));
            Button(parent,"›",new Vector2(323,y),new Vector2(36,38),()=>Step(1));
        }

        static void ValueSlider(Transform parent,string label,float y,float min,float max,float value,Action<float> changed)
        {
            Label(parent,label,new Vector2(-58,y),new Vector2(164,39),18);
            var track=Panel(parent,"슬라이더",new Vector2(187,y),new Vector2(212,22),new Color(.17f,.27f,.24f));
            var handle=Panel(track,"조절 손잡이",Vector2.zero,new Vector2(18,30),new Color(.53f,.78f,.66f));
            var slider=track.gameObject.AddComponent<Slider>();
            slider.targetGraphic=handle.GetComponent<Image>();
            slider.handleRect=handle;
            slider.minValue=min; slider.maxValue=max; slider.value=value;
            var display=Label(parent,value.ToString("0.00"),new Vector2(327,y),new Vector2(62,34),17);
            slider.onValueChanged.AddListener(next=>{ display.text=next.ToString("0.00"); changed(next); });
        }

        static void Button(Transform parent,string text,Vector2 pos,Vector2 size,Action click)
        {
            var box=Panel(parent,text,pos,size,new Color(.18f,.30f,.26f));
            box.gameObject.AddComponent<Button>().onClick.AddListener(()=>click());
            Label(box,text,Vector2.zero,size,18);
        }

        static Text Label(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize)
        {
            var rect=Rect(parent,"글자",pos,size);
            var label=rect.gameObject.AddComponent<LocalLabel>();
            label.font=Words.Face; label.fontSize=fontSize;
            label.alignment=TextAnchor.MiddleCenter;
            label.color=new Color(.92f,.94f,.87f); label.text=value;
            label.raycastTarget=false;
            return label;
        }

        static RectTransform Panel(Transform parent,string name,Vector2 pos,Vector2 size,Color color)
        {
            var rect=Rect(parent,name,pos,size);
            rect.gameObject.AddComponent<Image>().color=color;
            return rect;
        }

        static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.anchoredPosition=pos;
            rect.sizeDelta=size;
            return rect;
        }
    }
}
