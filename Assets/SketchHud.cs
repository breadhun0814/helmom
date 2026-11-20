using UnityEngine;
namespace Sightline {
internal sealed partial class DemoHud {
 RectTransform sketchPanel,sketchDot;UnityEngine.UI.Text sketchHint;
 RectTransform keyNotePanel;UnityEngine.UI.Text keyNoteText;string keyNoteContent;
 internal void KeyNotes(string text){keyNoteContent=text;}
 RectTransform returnPanel;UnityEngine.UI.Text canHint,guardMark;int sketchGuard=-1,sketchChoice=-1;bool sketchDistracted;
 internal void ReturnPlan(bool active,int guard,int choice,bool distracted,int ammo,float cooldown){
  sketchGuard=guard;sketchChoice=choice;sketchDistracted=distracted;
  if(returnPanel==null&&active){returnPanel=Plate(root,"소리 유인 도구",new Vector2(1,0),new Vector2(-165,103),new Vector2(282,60),panel);canHint=Label(returnPanel,"빈 캔 수량","",new Vector2(.5f,.5f),Vector2.zero,new Vector2(264,54),15,paper);}
  if(returnPanel!=null){returnPanel.gameObject.SetActive(active);canHint.text="Q  빈 캔 던지기 · "+ammo+" / 3\n"+(cooldown>0?"다음 투척까지 "+Mathf.CeilToInt(cooldown)+"초":distracted?"엄마가 소리를 조사 중":guard>=0?"마지막 귀환 · J 스케치 확인":"엄마의 시야 밖에서 사용");}
 }
 internal void Sketch(bool show,Vector3 position,int[] uses){
  if(keyNotePanel==null&&show&&!string.IsNullOrEmpty(keyNoteContent)){keyNotePanel=Plate(root,"흩어진 열쇠 수첩",new Vector2(0,.5f),new Vector2(248,-5),new Vector2(444,360),new Color(.91f,.89f,.81f,.98f));keyNoteText=Label(keyNotePanel,"장소 메모","",new Vector2(.5f,.5f),Vector2.zero,new Vector2(404,324),18,new Color(.16f,.22f,.21f),TextAnchor.UpperLeft);keyNoteText.GetComponent<UnityEngine.UI.Outline>().effectColor=Color.clear;}
  if(keyNotePanel!=null){keyNotePanel.gameObject.SetActive(show&&!string.IsNullOrEmpty(keyNoteContent));keyNoteText.text=keyNoteContent;}
  if(sketchPanel==null&&!show)return;
  if(sketchPanel==null){
   Color ink=new Color(.16f,.22f,.21f),blue=new Color(.18f,.36f,.45f),sheet=new Color(.91f,.89f,.81f,.98f);
   sketchPanel=Plate(root,"도윤의 동네 스케치",new Vector2(1,.5f),new Vector2(-264,-5),new Vector2(478,432),sheet);
   Label(sketchPanel,"수첩 제목","도윤의 동네 스케치  ·  J 닫기",new Vector2(.5f,1),new Vector2(0,-28),new Vector2(438,32),21,ink,TextAnchor.MiddleLeft);
   Label(sketchPanel,"기억 메모","큰길이 막히면 내가 그려 둔 옆길로.",new Vector2(.5f,1),new Vector2(0,-60),new Vector2(438,25),15,ink,TextAnchor.MiddleLeft);
   void Line(Vector2 a,Vector2 b,Color color,float thickness=2){var line=Plate(sketchPanel,"연필 선",new Vector2(.5f,.5f),(a+b)*.5f,new Vector2(Vector2.Distance(a,b),thickness),color);line.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg);}
   void Word(string text,float x,float y){Label(sketchPanel,text,text,new Vector2(.5f,.5f),new Vector2(x,y),new Vector2(150,23),15,ink);}
   // North is up. Paths correspond to the real alley, stairs and estate corridors.
   Line(new Vector2(-160,-115),new Vector2(160,-115),ink);
   foreach(float x in new[]{-112f,0f,112f})Line(new Vector2(x,-15),new Vector2(x,91),x==0?ink:blue,x==0?2:3);
   Line(new Vector2(-61,-106),new Vector2(-61,-15),blue,3);Line(new Vector2(51,-106),new Vector2(51,-15),blue,3);
   Line(new Vector2(-112,-15),new Vector2(112,-15),blue);
   Word("학원",-148,-133);Word("은하분식 · 출구",91,-133);
   Word("골목 경사로",-146,-91);Word("놀이터 계단",141,-91);Word("아파트 놀이터",0,110);
   Word("①",-112,45);Word("②",112,45);
   Line(new Vector2(-121,65),new Vector2(-112,77),blue);Line(new Vector2(-112,77),new Vector2(-102,65),blue);
   Line(new Vector2(102,65),new Vector2(112,77),blue);Line(new Vector2(112,77),new Vector2(122,65),blue);
   sketchDot=Plate(sketchPanel,"내 위치",new Vector2(.5f,.5f),Vector2.zero,new Vector2(10,10),new Color(.69f,.2f,.15f));
   sketchHint=Label(sketchPanel,"우회 안내","",new Vector2(.5f,0),new Vector2(0,34),new Vector2(438,48),15,ink,TextAnchor.UpperLeft);
   guardMark=Label(sketchPanel,"엄마의 경계 경로","",new Vector2(.5f,.5f),Vector2.zero,new Vector2(102,28),16,new Color(.67f,.16f,.12f));
   foreach(var outline in sketchPanel.GetComponentsInChildren<UnityEngine.UI.Outline>())outline.effectColor=Color.clear;
  }
  sketchPanel.gameObject.SetActive(show);if(!show)return;
  sketchDot.anchoredPosition=new Vector2(Mathf.Clamp(position.x/8.85f,-1.5f,1.5f)*112,Mathf.Lerp(-115,91,Mathf.InverseLerp(-5.18f,45,position.z)));
  bool left=uses!=null&&uses.Length>1&&uses[0]>uses[1];
  sketchHint.text="붉은 점: 나 · 파란 선: 우회로\n"+(left?"① 골목을 반복했다. ② 계단 쪽으로 바꿔 보자.":"② 계단 대신 ① 골목 경사로로 돌아갈 수 있다.");
  guardMark.gameObject.SetActive(sketchGuard>=0);
  if(sketchGuard>=0){guardMark.rectTransform.anchoredPosition=new Vector2(sketchGuard==0?-61:51,-52);guardMark.text=sketchDistracted?"소리 조사 중":"엄마 경계";sketchHint.text=(sketchGuard==0?"① 골목 경계 예정 · ② 계단으로 우회":"② 계단 경계 예정 · ① 골목으로 우회")+"\n"+(sketchChoice<0?"직접 걸어서 귀환 경로 선택 · Q 소리 유인":"선택한 길: "+(sketchChoice==0?"① 골목":"② 계단")+" · 은하분식으로 귀환");}
 }
}
}
