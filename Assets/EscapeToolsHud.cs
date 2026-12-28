using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
internal sealed partial class DemoHud {
    RectTransform bag,quick,status,tracking;
    Text shortcut,signal,alert;
    readonly Text[] supplyRows=new Text[6];
    readonly Image[] highlights=new Image[6];
    void BuildBag(){
        var ink=new Color(.023f,.047f,.054f,.95f);
        var center=new Vector2(.5f,.5f);
        // Keep the subtitle strip (77..209) clear at all supported resolutions.
        bag=Plate(root,"도주 가방",Vector2.zero,new Vector2(150,383),new Vector2(274,264),ink);
        Label(bag,"가방 제목","도주 가방     [ "+WatchPrefs.Key(4)+" ] 닫기",center,new Vector2(0,111),new Vector2(244,26),16,amber,TextAnchor.MiddleLeft,true);
        for(int i=0;i<6;i++){
            var row=Plate(bag,"보급품 "+(i+1),center,new Vector2(0,80-28*i),new Vector2(256,26),Color.clear);
            highlights[i]=row.GetComponent<Image>();
            supplyRows[i]=Label(row,"수량","",center,Vector2.zero,new Vector2(242,26),15,paper,TextAnchor.MiddleLeft);
        }
        Label(bag,"사용 안내","1~9 / 휠  선택      "+WatchPrefs.Key(2)+"  사용",center,new Vector2(0,-113),new Vector2(262,25),13,pale);
        quick=Plate(root,"빠른 사용",Vector2.zero,new Vector2(150,36),new Vector2(268,60),ink);
        shortcut=Label(quick,"선택한 도구","",center,Vector2.zero,new Vector2(252,54),14,paper,TextAnchor.MiddleLeft);
        tracking=Plate(root,"전송 시간",new Vector2(.5f,1),new Vector2(0,-82),new Vector2(350,28),ink);
        signal=Label(tracking,"신호","",center,Vector2.zero,new Vector2(344,26),14,amber);
        status=Plate(root,"추격 소리",new Vector2(.5f,1),new Vector2(0,-116),new Vector2(368,30),ink);
        alert=Label(status,"방향","",center,Vector2.zero,new Vector2(362,28),15,red);
    }
    internal void PackVisible(bool active,bool open,bool story){
        if(active&&bag==null)BuildBag();
        foreach(var tile in itemTiles)if(tile.gameObject.activeSelf!=story)tile.gameObject.SetActive(story);
        if(bag==null)return;
        LayoutBelt(active);quick.gameObject.SetActive(active);
        bag.gameObject.SetActive(active&&open);
        if(!active){tracking.gameObject.SetActive(false);status.gameObject.SetActive(false);}
    }
    internal void DrawPack(bool open,bool school,string[] names,int[] counts,int selected,int ammo,string canInfo,
        float clock,float block,float[] timers,string danger,bool urgent,int held,bool lit){
        UpdateBelt(names,counts,selected,ammo,canInfo,timers,lit);
        if(open)for(int i=0;i<6;i++){
            bool sel=i==selected;
            highlights[i].color=sel?new Color(.12f,.36f,.32f,.94f):Color.clear;
            supplyRows[i].color=sel?Color.white:counts[i]>0?paper:pale;
            supplyRows[i].text=(i+1)+"     "+names[i]+"   × "+counts[i]+(timers[i]>0?"    "+Mathf.CeilToInt(timers[i])+"초":"");
        }
        shortcut.text=WatchPrefs.Key(4)+" 가방   1~9 / 휠 선택   "+(held>0?"정지 "+held:"")+"\n"+(selected<0?"보급품 없음":WatchPrefs.Key(2)+"  "+(selected==8?"연막 × "+smokeCount:selected==7?(lit?"손전등 끄기":"손전등 켜기"):selected==6?"캔 던지기 × "+ammo:names[selected]+" × "+counts[selected]));
        tracking.gameObject.SetActive(!school);
        signal.text=school?"":
            block>0?"위치 전송 차단   "+Mathf.CeilToInt(block)+"초":"위치 전송   "+Mathf.CeilToInt(clock)+"초"+(clock<=3&&counts[2]>0?"    [3]  지금 차단":"");
        signal.color=block>0?green:clock<=3?red:amber;
        status.gameObject.SetActive(!string.IsNullOrEmpty(danger));
        alert.text=danger;alert.color=urgent?red:green;
    }
}
}
