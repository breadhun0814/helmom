using UnityEngine;
using UnityEngine.UI;
using System.IO;
namespace Sightline {
internal sealed partial class DemoHud {
    RectTransform belt;
    readonly RawImage[] kitIcon=new RawImage[8];
    readonly Text[] kitCount=new Text[8],kitName=new Text[8],kitNumber=new Text[8];
    readonly Image[] kitEdge=new Image[8];
    void CreateBelt(){
        var mid=new Vector2(.5f,.5f);
        belt=Plate(root,"휴대 장비",new Vector2(.5f,0),new Vector2(0,35),new Vector2(599,62),Color.clear);
        for(int i=0;i<8;i++){
            var slot=Plate(belt,"장비 "+(i+1),mid,new Vector2((i-3.5f)*75,0),new Vector2(72,62),new Color(.016f,.032f,.039f,.86f));
            var art=new GameObject("실물",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            art.transform.SetParent(slot,false);
            art.rectTransform.sizeDelta=new Vector2(42,42);
            art.rectTransform.anchoredPosition=new Vector2(0,8);art.raycastTarget=false;
            var path=Path.Combine(Application.streamingAssetsPath,"Kit","Tool"+(i<5?i:i+1)+".png");
            if(File.Exists(path)){
                var tex=new Texture2D(2,2,TextureFormat.RGBA32,true);
                if(tex.LoadImage(File.ReadAllBytes(path),true)){
                    tex.filterMode=FilterMode.Trilinear;tex.wrapMode=TextureWrapMode.Clamp;art.texture=tex;
                }else Object.Destroy(tex);
            }
            art.enabled=art.texture!=null;kitIcon[i]=art;
            kitNumber[i]=Label(slot,"번호",(i+1).ToString(),mid,new Vector2(-27,20),new Vector2(16,20),14,paper,TextAnchor.MiddleCenter,true);
            kitCount[i]=Label(slot,"잔량","",mid,new Vector2(16,18),new Vector2(34,19),12,paper,TextAnchor.MiddleRight,true);
            kitName[i]=Label(slot,"이름","",mid,new Vector2(0,-19),new Vector2(72,19),12,paper);
            kitEdge[i]=Plate(slot,"선택선",mid,new Vector2(0,-30),new Vector2(72,4),Color.clear).GetComponent<Image>();
        }
    }
    void LayoutBelt(bool active){
        if(belt==null)CreateBelt();
        if(belt.gameObject.activeSelf!=active)belt.gameObject.SetActive(active);
        controls.gameObject.SetActive(!active);
        prompt.rectTransform.anchoredPosition=new Vector2(0,active?86:58);
        ((RectTransform)subtitleGroup.transform).anchoredPosition=new Vector2(0,(active?107:77)+((RectTransform)subtitleGroup.transform).sizeDelta.y*.5f);
    }
    void UpdateBelt(string[] names,int[] counts,int selected,int ammo,string canInfo,float[] timers,bool lit){
        for(int i=0;i<8;i++){
            int num=i<6?counts[i]:i==6?ammo:0;
            bool running=i<6?timers[i]>0:i==6?canInfo.Length>0:lit;
            var tint=selected==i?green:running?amber:Color.clear;
            bool ready=i==7||running||num>0;
            kitIcon[i].color=ready?Color.white:new Color(.65f,.7f,.73f,.48f);
            kitNumber[i].color=selected==i?green:ready?paper:pale;
            kitEdge[i].color=tint;
            kitName[i].text=i==7?(lit?"조명 켜짐":"손전등"):i==6?(running?canInfo:"빈 캔"):i==5?"스캐너":names[i];
            kitName[i].color=ready?paper:pale;
            kitCount[i].text=i==7?"무제한":running&&i<6?Mathf.CeilToInt(timers[i])+"초":"×"+num;
            kitCount[i].color=running?amber:ready?paper:pale;
        }
    }
}
}