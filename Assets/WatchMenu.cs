using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
internal static class WatchPrefs {
    const string Prefix="Helmom.Watch.";
    internal static int level;
    internal static bool gentle;
    internal static readonly KeyCode[] defaults={KeyCode.E,KeyCode.Space,KeyCode.F,KeyCode.J,KeyCode.I,KeyCode.V,KeyCode.LeftShift};
    internal static KeyCode[] keys=(KeyCode[])defaults.Clone();
    internal static int score,caught,calls;
    internal static float seconds;
    internal static void Load(){
        level=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"level",1),0,2);
        gentle=PlayerPrefs.GetInt(Prefix+"gentle")==1;
        score=PlayerPrefs.GetInt(Prefix+"score");caught=PlayerPrefs.GetInt(Prefix+"caught");
        calls=PlayerPrefs.GetInt(Prefix+"calls");seconds=PlayerPrefs.GetFloat(Prefix+"time");
        for(int i=0;i<keys.Length;i++)keys[i]=(KeyCode)PlayerPrefs.GetInt(Prefix+i,(int)defaults[i]);
    }
    internal static void Write(){
        PlayerPrefs.SetInt(Prefix+"level",level);PlayerPrefs.SetInt(Prefix+"gentle",gentle?1:0);
        PlayerPrefs.SetInt(Prefix+"score",score);PlayerPrefs.SetInt(Prefix+"caught",caught);
        PlayerPrefs.SetInt(Prefix+"calls",calls);PlayerPrefs.SetFloat(Prefix+"time",seconds);
        for(int i=0;i<keys.Length;i++)PlayerPrefs.SetInt(Prefix+i,(int)keys[i]);
        PlayerPrefs.Save();
    }
    internal static void Earn(int bit){if((score&bit)==0){score|=bit;Write();}}
    internal static bool Down(int action)=>Input.GetKeyDown(keys[action]);
    internal static string Key(int action)=>keys[action]==KeyCode.LeftShift?"Shift":keys[action].ToString();
    internal static string Hint(string line){
        if(string.IsNullOrEmpty(line)||keys[0]==KeyCode.E&&keys[1]==KeyCode.Space&&keys[2]==KeyCode.F&&keys[3]==KeyCode.J&&keys[6]==KeyCode.LeftShift)return line;
        return line.Replace("E ","{0} ").Replace("J ","{3} ").Replace("F ","{2} ").Replace("Space ","{1} ").Replace("Shift ","{6} ")
          .Replace("{0}",Key(0)).Replace("{1}",Key(1)).Replace("{2}",Key(2)).Replace("{3}",Key(3)).Replace("{6}",Key(6));
    }
    internal static string Clock=>((int)seconds/60)+"분 "+((int)seconds%60)+"초";
}
internal sealed partial class MainMenu {
    GameObject drawer;
    Text summary,tip;
    int listening=-1;
    readonly Text[] bindings=new Text[7];
    Text levelName,comfort;
    internal void AddWatch(System.Action<int> start){
        var entry=Rect(root.transform,"기록 열기",new Vector2(-163,63),new Vector2(276,60));
        entry.anchorMin=entry.anchorMax=new Vector2(1,0);
        Button(entry,"챕터 · 조작 · 기록   ›",new Vector2(-138,0),OpenBook,276);
        drawer=Rect(root.transform,"감시 기록",Vector2.zero,Vector2.zero).gameObject;
        Stretch((RectTransform)drawer.transform);
        drawer.AddComponent<Image>().color=new Color(.012f,.031f,.035f,.98f);
        var card=Rect(drawer.transform,"기록",Vector2.zero,new Vector2(960,600));
        var mint=new Color(.54f,.88f,.76f);
        Label(card,"헬맘   /   감시 기록",new Vector2(-455,267),new Vector2(490,48),31,Color.white);
        Label(card,"훈련 중 Esc → Home으로 복귀 · 본편 저장 유지",new Vector2(-455,210),new Vector2(470,36),16,mint);
        Button(card,"01    학원 앞",new Vector2(-455,151),()=>start(1),208);
        Button(card,"02    학교",new Vector2(-231,151),()=>start(2),208);
        Text Caption(Button b)=>b.GetComponentInChildren<Text>();
        levelName=Caption(Button(card,"난이도",new Vector2(-455,78),()=>{WatchPrefs.level=(WatchPrefs.level+1)%3;RefreshWatch();},208));
        comfort=Caption(Button(card,"연출",new Vector2(-231,78),()=>{WatchPrefs.gentle=!WatchPrefs.gentle;RefreshWatch();},208));
        summary=Label(card,"",new Vector2(-455,-101),new Vector2(480,260),18,Color.white);
        Label(card,"키를 선택한 다음 원하는 키를 누르세요.",new Vector2(53,264),new Vector2(410,42),18,mint);
        for(int i=0;i<bindings.Length;i++){
            int slot=i;
            bindings[i]=Caption(Button(card,"키",new Vector2(53,203-i*63),()=>{listening=slot;RefreshWatch();},386));
            bindings[i].fontSize=19;
        }
        tip=Label(card,"",new Vector2(53,-216),new Vector2(425,38),15,mint);
        Button(card,"기본 키",new Vector2(53,-267),()=>{listening=-1;WatchPrefs.keys=(KeyCode[])WatchPrefs.defaults.Clone();RefreshWatch();},178);
        Button(card,"저장 · 닫기",new Vector2(240,-267),CloseBook,199);
        Label(card,"제작  breadhun0814     /     Unity · Sound · Poly Haven · Mint",new Vector2(-455,-264),new Vector2(500,40),14,mint);
        drawer.SetActive(false);
    }
    internal void OpenBook(){drawer.SetActive(true);RefreshWatch();}
    internal void CloseBook(){listening=-1;drawer.SetActive(false);WatchPrefs.Write();Focus();}
    internal bool BookFrame(){
        if(drawer==null||!drawer.activeSelf)return false;
        if(Input.GetKeyDown(KeyCode.Escape)){if(listening>=0){listening=-1;RefreshWatch();}else CloseBook();return true;}
        if(listening<0||!Input.anyKeyDown)return true;
        foreach(KeyCode key in System.Enum.GetValues(typeof(KeyCode))){
            if(!(key>=KeyCode.A&&key<=KeyCode.Z||key==KeyCode.Space||key==KeyCode.LeftShift)||!Input.GetKeyDown(key))continue;
            if(key==KeyCode.R||key==KeyCode.W||key==KeyCode.A||key==KeyCode.S||key==KeyCode.D||key==KeyCode.Y||key==KeyCode.N){tip.text="이 키는 이동 또는 이야기 진행에 필요합니다.";break;}
            int other=System.Array.IndexOf(WatchPrefs.keys,key);
            if(other>=0)WatchPrefs.keys[other]=WatchPrefs.keys[listening];
            WatchPrefs.keys[listening]=key;listening=-1;RefreshWatch();break;
        }
        return true;
    }
    void RefreshWatch(){
        string[] actions={"상호작용","점프","선택한 도구 사용","지도 · 수첩","가방","전화 무음 · 사진 닫기","달리기"};
        for(int i=0;i<actions.Length;i++)bindings[i].text=actions[i]+"     /     "+(i==listening?"입력 대기":WatchPrefs.Key(i));
        tip.text=listening<0?"같은 키를 지정하면 두 동작의 키가 바뀝니다.":"영문 키 · Space · 왼쪽 Shift    /    Esc 취소";
        levelName.text="난이도   "+new[]{"쉬움","보통","어려움"}[WatchPrefs.level];
        comfort.text=WatchPrefs.gentle?"연출   약하게":"연출   기본";
        string Mark(int b,string s)=>(WatchPrefs.score&b)!=0?"+  "+s:"·  "+s;
        summary.text="추격 시간   "+WatchPrefs.Clock+"     붙잡힘   "+WatchPrefs.caught+"회\n부재중 전화   "+WatchPrefs.calls+"통\n\n"+
          Mark(1,"전화가 울리기 전에 무음 전환")+"\n"+Mark(2,"도시 열쇠 다섯 개")+"    "+Mark(4,"학교 열쇠 다섯 개")+"\n"+Mark(8,"간발의 차로 탈출")+"\n\n결말 기록     "+Mark(16,(WatchPrefs.score&16)>0?"지워진 꿈":"미발견")+"     "+Mark(32,(WatchPrefs.score&32)>0?"내 목소리":"미발견");
    }
}
public sealed partial class Chapter2 {
    bool rehearsal;
    void SilenceCall(){
        if(callLeft>0){WatchPrefs.Earn(1);Tip("무음으로 전환했다.",2);}
        callLeft=photoLeft=0;
    }
    void Practice(int stage){
        rehearsal=true;mainMenu.Visible(false);titleOpen=false;pause.TitleContext(false);TitleState(false);
        ChangeStory(StoryStage.Confront);
        if(stage==1){StarterKit(false);ChangeStory(StoryStage.Pursuit);graceTime=6;}
        else {newPhone=true;BeginFollowup(5);schoolGrace=6;}
        hud.AdvanceTransition(1);RenderView(0);
    }
    void RecordCapture(){WatchPrefs.caught++;WatchPrefs.Write();}
}
}