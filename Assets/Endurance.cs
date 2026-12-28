using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
public sealed partial class Chapter2 {
    internal const float WalkPace=3.35f, RunPace=6f, SchoolRunPace=6.5f;
    float ActiveRunPace => followup==5 ? SchoolRunPace : RunPace;
    // Direct pursuit only. Searching, lures, tracking pulses and the observer keep their own timings.
    static float PursuitMultiplier=>WatchPrefs.level==0?.91f:WatchPrefs.level==2?1.17f:1.08f;
    static float CityChasePace(int keys)=>(4.69f+.09f*Mathf.Clamp(keys,0,5))*PursuitMultiplier;
    const float WindLimit=20f, RestDelay=.45f;
    const float WalkRecovery=5f-RestDelay;
    internal const int ResumePercent=25;
    internal const float ResumeWind=ResumePercent/100f;
    float wind=1, rest;
    bool winded;
    static bool SprintKey=>Input.GetKey(WatchPrefs.keys[6])||(WatchPrefs.keys[6]==KeyCode.LeftShift&&Input.GetKey(KeyCode.RightShift));
    void CatchBreath(float amount){
        wind=Mathf.Clamp01(wind+amount);
        if(wind>.99999f)wind=1f;
        rest=0;
        if(wind>=ResumeWind)winded=false;
    }
    void WindStep(float dt,bool sprinting,float actual){
        if(dt<=0)return;
        if(sprinting&&actual>.35f){
            wind=Mathf.Max(0,wind-dt/WindLimit);
            rest=RestDelay;
            if(wind<.0001f){wind=0;winded=true;}
            return;
        }
        float recover=Mathf.Max(0,dt-rest);
        rest=Mathf.Max(0,rest-dt);
        if(recover>0&&wind<1)CatchBreath(recover/(actual>.35f?WalkRecovery:3.6f));
    }
    void StoreWind(SavePoint data){
        data.HasWind=true;data.Wind=wind;data.Winded=winded;data.Rest=rest;
    }
    void RestoreWind(SavePoint data){
        wind=data.HasWind?Mathf.Clamp01(data.Wind):1;
        winded=wind<=0||wind<ResumeWind&&data.Winded;
        rest=data.HasWind?Mathf.Clamp(data.Rest,0,RestDelay):0;
    }
}
internal sealed partial class DemoHud {
    RectTransform windPanel;
    Text windName,windCount;
    Image windBar;
    int lastWind=-1;
    string lastWindHint;
    internal void ShowWind(bool visible,float amount,bool tired,bool recovering){
        if(!visible){
            if(windPanel!=null&&windPanel.gameObject.activeSelf)windPanel.gameObject.SetActive(false);
            return;
        }
        if(windPanel==null){
            var mid=new Vector2(.5f,.5f);
            windPanel=Plate(root,"도윤의 체력",Vector2.right,new Vector2(-136,36),new Vector2(230,54),new Color(.023f,.047f,.054f,.89f));
            windName=Label(windPanel,"호흡","",mid,new Vector2(-23,7),new Vector2(154,24),14,paper,TextAnchor.MiddleLeft,true);
            windCount=Label(windPanel,"잔량","",mid,new Vector2(74,7),new Vector2(52,24),14,paper,TextAnchor.MiddleRight,true);
            var track=Plate(windPanel,"잔량 눈금",mid,new Vector2(0,-11),new Vector2(200,6),new Color(.22f,.27f,.27f));
            var bar=Plate(track,"숨",new Vector2(0,.5f),Vector2.zero,new Vector2(200,6),green);
            bar.pivot=new Vector2(0,.5f);bar.anchoredPosition=Vector2.zero;
            windBar=bar.GetComponent<Image>();
            Plate(track,"다시 달리기 기준",new Vector2(Chapter2.ResumeWind,.5f),Vector2.zero,new Vector2(2,10),new Color(.95f,.98f,.91f,.85f));
        }
        if(!windPanel.gameObject.activeSelf)windPanel.gameObject.SetActive(true);
        int pct=Mathf.CeilToInt(amount*100);
        if(tired)pct=Mathf.Min(Chapter2.ResumePercent-1,pct);
        if(lastWind!=pct){lastWind=pct;windCount.text=pct+"%";}
        string hint=tired?"지침  ·  "+Chapter2.ResumePercent+"%부터 질주":recovering?"스태미나 회복 중":"스태미나";
        if(lastWindHint!=hint){windName.text=hint;lastWindHint=hint;}
        var tint=tired?red:amount<Chapter2.ResumeWind?amber:green;
        windCount.color=windBar.color=tint;
        windBar.rectTransform.localScale=new Vector3(amount,1,1);
    }
}
}
