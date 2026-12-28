using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
internal sealed partial class DemoHud {
    Text phoneClock,phoneTitle,phoneStatus,monogram;
    RectTransform messagePage,callPage,chatCard;
    static Sprite roundFrame;
    static Sprite Frame(){
        if(roundFrame!=null)return roundFrame;
        const int n=128;
        var mask=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        for(int i=0;i<n;i++)for(int j=0;j<n;j++){
            float x=Mathf.Abs(i-63.5f),y=Mathf.Abs(j-63.5f);
            mask.SetPixel(i,j,new Color(1,1,1,Mathf.Clamp01(64-Mathf.Sqrt(x*x+y*y))));
        }
        mask.Apply(false,true);
        roundFrame=Sprite.Create(mask,new Rect(0,0,n,n),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(63,63,63,63));
        return roundFrame;
    }
    void BuildPhone(){
        var mid=new Vector2(.5f,.5f);
        Color C(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);
        var edge=C(0x9BA8B4);var shell=C(0x171B20);var light=C(0xF1F5F9);
        RectTransform Tile(Transform parent,string name,float x,float y,float w,float h,float radius,Color tint){
            var t=Plate(parent,name,mid,new Vector2(x,y),new Vector2(w,h),tint);
            if(radius>0){
                var a=t.GetComponent<Image>();a.sprite=Frame();a.type=Image.Type.Sliced;a.pixelsPerUnitMultiplier=63/radius;
            }
            return t;
        }
        Text Print(Transform parent,string name,string s,float x,float y,float w,float h,int size,Color tint,bool bold=false){
            var t=Label(parent,name,s,mid,new Vector2(x,y),new Vector2(w,h),size,tint,TextAnchor.MiddleCenter,bold);
            t.GetComponent<Outline>().enabled=false;return t;
        }
        phone=Rect(root,"도윤의 휴대폰",new Vector2(1,0),new Vector2(-110,297),new Vector2(192,388));
        phoneGroup=phone.gameObject.AddComponent<CanvasGroup>();phoneGroup.alpha=0;phoneGroup.blocksRaycasts=false;
        Tile(phone,"기기 그림자",1,-5,200,397,32,new Color(0,0,0,.35f));
        Tile(phone,"전원",96,44,4,43,2,edge);
        Tile(phone,"음량",-96,64,4,62,2,edge);
        Tile(phone,"측면 알루미늄",0,0,193,389,28,edge);
        Tile(phone,"프레임",0,0,191,387,27,C(0x515E68));
        Tile(phone,"전면 유리",0,0,188,384,26,C(0x080B11));
        var panel=Tile(phone,"디스플레이",0,0,178,374,22,C(0x162B38));
        Tile(phone,"수화부",0,189,40,1,0,C(0x434953));
        Tile(panel,"카메라",0,172,39,13,6.5f,C(0x06090C));
        Tile(panel,"렌즈",12,172,7,7,3.5f,C(0x1D3143));
        Tile(panel,"코팅 반사",13,173,2,2,1,C(0x68829C));
        phoneClock=Print(panel,"시각","16:10",-52,172,49,16,11,light,true);
        for(int i=0;i<4;i++)Tile(panel,"수신 강도",36+i*3,168.5f+i,2,3+i*2,0,light);
        Tile(panel,"배터리",60,172,17,8,2,light);
        Tile(panel,"배터리 안쪽",60,172,15,6,1,shell);
        Tile(panel,"배터리 잔량",58,172,10,4,1,C(0x78E6BE));
        Tile(panel,"배터리 단자",69,172,2,3,0,light);
        Tile(panel,"홈 인디케이터",0,-179,58,3,1.5f,light);
        phoneTitle=Print(panel,"종류","메시지",0,141,145,20,13,C(0xA1CED7));
        Tile(panel,"프로필",0,100,47,47,23.5f,C(0x396372));
        monogram=Print(panel,"프로필 글자","엄",0,100,43,38,21,light,true);
        sender=Print(panel,"연락처","엄마",0,55,170,26,17,light,true);
        messagePage=Rect(panel,"문자 수신",mid,Vector2.zero,panel.sizeDelta);
        chatCard=Tile(messagePage,"수신 말풍선",0,-22,157,102,15,C(0xE4EFF1));
        message=Print(chatCard,"문자 내용","받은 메시지가 없습니다.",0,0,135,93,14,C(0x152933));
        message.alignment=TextAnchor.MiddleLeft;message.resizeTextForBestFit=true;message.resizeTextMinSize=11;message.resizeTextMaxSize=14;
        Tile(messagePage,"입력창",0,-142,157,31,15,C(0x304754));
        Print(messagePage,"입력 안내","메시지 입력",-18,-142,107,24,12,C(0xC0D0D7));
        Print(messagePage,"더보기","+",58,-141,23,23,18,light);
        callPage=Rect(panel,"전화 수신",mid,Vector2.zero,panel.sizeDelta);
        phoneStatus=Print(callPage,"통화 상태","수신 전화",0,17,150,30,15,C(0xC2DCE0));
        foreach(int side in new[]{-1,1}){
            var t=Tile(callPage,"통화 표시",side*43,-102,45,45,22.5f,side<0?C(0xC53E49):C(0x279E6B));
            Tile(t,"수화기",0,0,21,5,2,light);
            for(int i=-1;i<=1;i+=2)Tile(t,"수화기 끝",i*9,-2,6,9,2,light);
            t.localRotation=Quaternion.Euler(0,0,side<0?0:134);
        }
        callPage.gameObject.SetActive(false);
    }
    void PresentPhone(string from,string text){
        bool call=text=="수신 전화"||text=="통화 중";
        phoneTitle.text=call?"휴대전화":from=="보호자 설정"||from=="위치 공유"?"시스템 알림":"메시지";
        monogram.text=from.Length>0?from.Substring(0,1):"";
        phoneStatus.text=text;
        phoneClock.text=text=="수신 전화"||from=="위치 공유"?"17:18":area.text.Contains("4:43")?"16:43":area.text.Contains("4:50")?"16:50":area.text.Contains("5:18")?"17:18":area.text.Contains("4:10")?"16:10":(area.text.Contains("저녁")||area.text.Contains("evening")||area.text.Contains("夕方")||area.text.Contains("傍晚"))?"19:04":"17:22";
        messagePage.gameObject.SetActive(!call);callPage.gameObject.SetActive(call);
        sender.text=from;message.text=text;
        float h=Mathf.Clamp(31+Mathf.Ceil(text.Length/9f)*18,55,119);
        chatCard.sizeDelta=new Vector2(157,h);chatCard.anchoredPosition=new Vector2(0,24-h*.5f);
        message.rectTransform.sizeDelta=new Vector2(135,h-12);
    }
}
internal static class HandsetModel {
    internal static void Detail(Transform device,Transform screen,string time){
        var p=screen.position+Vector3.up*.0023f;
        void Dot(string name,float x,float z,float w,float d,Color tone){
            var t=District.Box(name,p+new Vector3(x,.00012f,z),new Vector3(w,.00025f,d),tone);
            t.SetParent(device,true);
        }
        screen.SetParent(device.parent,true);
        InteriorFinish.Round(device,.006f);InteriorFinish.Round(screen,.0018f);
        screen.SetParent(device,true);
        var silver=new Color(.612f,.664f,.705f);
        Dot("전면 카메라",0,.065f,.015f,.004f,Color.black);
        Dot("홈 표시",0,-.065f,.028f,.001f,Color.white);
        Dot("알림",0,-.016f,.061f,.019f,new Color(.176f,.349f,.425f));
        Dot("알림 글줄",0,-.013f,.047f,.0009f,Color.white);
        Dot("미리보기",-.005f,-.019f,.037f,.0009f,silver);
        var label=new GameObject("잠금 시각").AddComponent<TextMesh>();
        label.transform.SetParent(device,true);label.transform.SetPositionAndRotation(p+Vector3.forward*.035f,Quaternion.Euler(90,0,0));
        label.font=District.KoreanFont;label.fontSize=80;label.characterSize=.0022f;label.anchor=TextAnchor.MiddleCenter;label.text=time;
        label.GetComponent<MeshRenderer>().sharedMaterial=District.WorldText;
        foreach(int i in new[]{-1,1}){
            var key=District.Box("측면 버튼",device.position+new Vector3(i*.042f,0,.029f),new Vector3(.004f,.006f,.021f),silver);
            key.SetParent(device,true);
        }
    }
}
}