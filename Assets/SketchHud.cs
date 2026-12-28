using UnityEngine;
using UnityEngine.UI;
namespace Sightline {
internal sealed partial class DemoHud {
    readonly System.Collections.Generic.HashSet<int> visited=new System.Collections.Generic.HashSet<int>();
    readonly System.Collections.Generic.Dictionary<int,Image> stamps=new System.Collections.Generic.Dictionary<int,Image>();
    internal void Visit(int i){
        if(visited.Add(i)&&stamps.TryGetValue(i,out var mark))mark.color=new Color(.96f,.52f,.12f);
    }
    RectTransform sketchPanel,sketchDot,closeDot,guardMark;
    Text sketchHint,keyNoteText,here;
    string keyNoteContent;
    int sketchGuard=-1,sketchChoice=-1;bool sketchDistracted;
    internal void KeyNotes(string text){keyNoteContent=text;}
    internal void ReturnPlan(bool active,int guard,int choice,bool distracted,int ammo,float cooldown){
        sketchGuard=active?guard:-1;sketchChoice=choice;sketchDistracted=distracted;
    }
    static Vector2 MapAt(Vector3 p)=>new Vector2(-330+p.x*4.2f,(p.z-53)*4.2f-8);
    static Vector2 CloseAt(Vector3 p)=>new Vector2(104+p.x*10.4f,43+p.z*10.4f);
    readonly RectTransform[] targets=new RectTransform[5];
    internal void MapKeys(int[] ids,int mask){
        for(int i=0;i<5;i++){
            Vector3 p=KeySites.Anchor(ids[i]);
            var a=targets[i];a.gameObject.SetActive((mask&(1<<i))==0);
            a.anchoredPosition=p.z<18?CloseAt(p)+new Vector2(14,p.z>15?-25:1):MapAt(p)+new Vector2(16,-8);
        }
    }
    void DrawCity(){
        var mid=new Vector2(.5f,.5f);
        Color ink=new Color(.075f,.18f,.20f),paper=new Color(.964f,.953f,.89f),land=new Color(.828f,.855f,.792f),
            route=new Color(.13f,.45f,.55f),front=new Color(.98f,.69f,.16f),rear=new Color(.24f,.74f,.69f),
            redInk=new Color(.81f,.18f,.10f),block=new Color(.22f,.32f,.36f);
        sketchPanel=Plate(root,"은하동 지도",mid,Vector2.zero,new Vector2(1204,680),paper);
        RectTransform Box(Vector2 p,float w,float h,Color c)=>Plate(sketchPanel,"지도",mid,p,new Vector2(w,h),c);
        Text Note(string s,float x,float y,float w,int size,Color c,float h=24){
            var t=Label(sketchPanel,"지도 표기",s,mid,new Vector2(x,y),new Vector2(w,h),size,c);
            t.GetComponent<Outline>().effectColor=Color.clear;return t;
        }
        Box(new Vector2(0,315),1204,50,ink);
        Note("은하동    /    전체 지도      ↑ 북쪽",-330,315,476,20,paper);
        Note("학원 앞    /    확대",104,315,320,19,paper);
        Note("도윤의 수첩               J   닫기",426,315,310,18,paper);
        Box(new Vector2(-330,-9),486,592,land);
        Box(new Vector2(104,51),314,386,land);
        Vector3 At(float x,float z)=>new Vector3(x,0,z);
        void Road(float x,float z,float w,float d)=>Box(MapAt(At(x,z)),4.2f*w,4.2f*d,paper);
        foreach(float x in new[]{-26f,0,26})Road(x,70,5,98);
        foreach(float z in new[]{22f,45f,60f,69f,96f,116f})Road(0,z,104,2.5f);
        Road(-38,34,26,18);
        Note("마트 주차장",-488,-87,102,13,ink);
        Note("생활로 후문",-330,260,140,15,ink);
        Note("근린공원",-330,180,84,14,ink);
        Note("꽃집 · 정류장",-373,9,86,12,ink);
        Box(MapAt(At(0,33)),51,62,new Color(.56f,.77f,.55f));
        Note("놀이터",-330,-92,54,13,ink);
        var sites=CityDistrict.Buildings;
        foreach(var b in sites){
            if(b.FromHall||b.SiteIndex>=13&&b.SiteIndex<=17)continue;
            var r=b.Footprint;
            bool apt=b.SiteIndex<4;
            var center=apt?MapAt(b.Entrance)+new Vector2(Mathf.Sign(b.Entrance.x)*23,8):MapAt(At(r.center.x,r.center.y));
            float w=apt?43:Mathf.Max(70,r.width*4.2f);
            Box(center,w,apt?27:Mathf.Max(16,r.height*4.2f),block);
            Note(b.Name.Replace("가람 문구창고","문구창고").Replace("동네 ","").Replace("은하 ","").Replace("수학 학원 별관","학원 별관"),center.x,center.y,w,12,paper,18);
        }
        void Door(Vector3 p,RearAccess.Route exit=null){
            void Mark(Vector2 a){
                Box(a,9,9,ink);Box(a,6,6,exit!=null?rear:front);
                if(exit==null)return;
                if(a.x<0)stamps[exit.id]=Box(a,5,5,visited.Contains(exit.id)?amber:rear).GetComponent<Image>();
                Vector2 dir=new Vector2(exit.outward.x,exit.outward.z);
                Vector2 across=new Vector2(-dir.y,dir.x);
                for(int step=0;step<3;step++){
                    var at=a+dir*(7+step);
                    Box(at,2+Mathf.Abs(across.x)*(4-2*step),2+Mathf.Abs(across.y)*(4-2*step),ink);
                }
            }
            Mark(MapAt(p));
            if(p.z<18&&Mathf.Abs(p.x)<15)Mark(CloseAt(p));
        }
        Box(MapAt(At(0,0)),124,148,new Color(.61f,.73f,.68f));
        Note("학원 일대  →",-330,-188,120,14,ink);
        Box(CloseAt(At(0,-10)),300,38,paper);
        foreach(int side in new[]{-1,1}){
            var lane=CloseAt(At(side*4.5f,6));
            Box(lane,16,176,route);
            Note(side<0?"골목":"계단",lane.x,219,60,14,ink);
        }
        void South(string s,float x,float z,float w){
            var a=CloseAt(At(x,z));Box(a,w,23,block);Note(s,a.x,a.y,w,12,paper);
        }
        South("수학학원",-9,-3.2f,66);South("은하분식",7.2f,-5.8f,66);
        South("문방구",0,0,56);South("배송 사무실",0,8,72);
        South("서쪽 주택",-10.8f,3,72);South("동쪽 상가",10,4,70);
        South("건너편 상가",0,-17,86);
        foreach(var b in sites)if(!b.FromHall)Door(b.Entrance);
        Door(Chapter2.AcademyDoor);Door(Interiors.SnackEntrance);
        foreach(var r in RearAccess.routes)if(r!=null&&r.ready)Door(r.landing,r);
        foreach(var spot in District.HidingPlaces){
            Box(MapAt(spot.Entry),5,5,route);
            if(spot.Entry.z<18)Box(CloseAt(spot.Entry),7,7,route);
        }
        for(int k=0;k<4;k++){
            Box(new Vector2(-20+77*k,-175),12,12,new[]{redInk,front,rear,route}[k]);
            Note(new[]{"나","정문","후문","은신처"}[k],12+77*k,-175,60,14,ink);
        }
        Box(new Vector2(426,40),300,460,new Color(.918f,.918f,.858f));
        keyNoteText=Note("",426,40,268,16,ink,425);keyNoteText.alignment=TextAnchor.MiddleLeft;
        here=Note("",104,266,320,16,ink);
        sketchHint=Note("",270,-257,612,17,ink,102);
        guardMark=Note("경계",0,0,65,16,redInk).rectTransform;
        RectTransform Dot(){
            var a=Box(Vector2.zero,15,15,paper);
            Plate(a,"현재 위치",mid,Vector2.zero,new Vector2(11,11),redInk);return a;
        }
        for(int i=0;i<5;i++){
            targets[i]=Box(Vector2.zero,18,18,new Color(.97f,.7f,.18f));
            Label(targets[i],"열쇠 후보",(i+1).ToString(),mid,Vector2.zero,new Vector2(18,18),13,ink).GetComponent<Outline>().effectColor=Color.clear;
        }
        sketchDot=Dot();closeDot=Dot();
    }
    internal void Sketch(bool show,Vector3 position,int[] uses){
        if(!show){if(sketchPanel!=null&&sketchPanel.gameObject.activeSelf)sketchPanel.gameObject.SetActive(false);return;}
        if(sketchPanel==null)DrawCity();
        sketchPanel.gameObject.SetActive(true);sketchPanel.SetAsLastSibling();
        sketchDot.anchoredPosition=MapAt(position);
        bool south=position.z>=-17&&position.z<18&&Mathf.Abs(position.x)<15;
        closeDot.gameObject.SetActive(south);if(south)closeDot.anchoredPosition=CloseAt(position);
        keyNoteText.text=keyNoteContent??"";
        string nearest="수학학원";float dist=WalkGrid.Flat(position,Chapter2.AcademyDoor);
        void Consider(string name,Vector3 p){float gap=WalkGrid.Flat(position,p);if(gap<dist){dist=gap;nearest=name;}}
        Consider("은하분식",Interiors.SnackEntrance);Consider("생활로 후문",Chapter2.Gate);
        foreach(var b in CityDistrict.Buildings)if(!b.FromHall)Consider(b.Name,b.Entrance);
        here.text="방문 "+visited.Count+"곳    ·   "+nearest+"   "+Mathf.RoundToInt(dist)+"m";
        guardMark.gameObject.SetActive(sketchGuard>=0);
        sketchHint.text="방문한 건물의 후문은 주황색으로 표시된다. 실내에서는 정문 위치를 표시한다.\n"+
            (uses!=null&&uses.Length>1&&uses[0]>uses[1]?"골목을 자주 지났다. 동쪽 계단으로 돌아가자.":"서쪽 골목과 동쪽 계단이 학원 앞으로 이어진다.");
        if(sketchGuard>=0){
            guardMark.anchoredPosition=CloseAt(new Vector3(sketchGuard==0?-4.8f:4,0,12));
            guardMark.GetComponent<Text>().text=sketchDistracted?"유인 중":"경계";
            sketchHint.text=(sketchGuard==0?"엄마가 서쪽 골목을 지킨다. 동쪽 계단으로 돌아가자.":"엄마가 동쪽 계단을 지킨다. 서쪽 골목으로 돌아가자.")+
                "\n"+(sketchChoice<0?"7 선택 후 F로 캔을 던져 유인할 수 있다.":(sketchChoice==0?"골목":"계단")+"을 따라 은하분식으로 돌아가자.");
        }
    }
}
}