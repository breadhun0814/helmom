using UnityEngine;
namespace Sightline {
internal sealed partial class DemoHud {
 RectTransform escapePanel,trackerPanel;UnityEngine.UI.Text escapeText,trackerText;
 internal void EscapeTools(bool active,int[] items,float speed,float jump,float block,float clock,float quiet=0,float reveal=0){
  if(escapePanel==null&&!active)return;
  if(escapePanel==null){escapePanel=Plate(root,"도주 보조 아이템",new Vector2(0,0),new Vector2(246,100),new Vector2(448,110),panel);escapeText=Label(escapePanel,"사용 단축키","",new Vector2(.5f,.5f),Vector2.zero,new Vector2(424,104),13,paper,TextAnchor.MiddleLeft);trackerPanel=Plate(root,"휴대폰 위치추적",new Vector2(.5f,1),new Vector2(0,-83),new Vector2(350,27),panel);trackerText=Label(trackerPanel,"추적 전송 시간","",new Vector2(.5f,.5f),Vector2.zero,new Vector2(334,25),14,amber);}
  escapePanel.gameObject.SetActive(active);trackerPanel.gameObject.SetActive(active);if(!active)return;
  escapeText.text="F1 질주 음료 ×"+items[0]+"     F2 점프 캡슐 ×"+items[1]+"\nF3 신호 방해기 ×"+items[2]+"     F4 캔 꾸러미 ×"+items[3]+"\nF5 녹음 미끼 ×"+(items.Length>4?items[4]:0)+"   F6 완충 패드 ×"+(items.Length>5?items[5]:0)+"   F7 스캐너 ×"+(items.Length>6?items[6]:0)+"\n"+(quiet>0?"발소리 완충 "+Mathf.CeilToInt(quiet)+"초  ":"")+(reveal>0?"경로 탐지 "+Mathf.CeilToInt(reveal)+"초  ":"")+(speed>0?"질주 "+Mathf.CeilToInt(speed)+"초  ":"")+(jump>0?"더블 점프 "+Mathf.CeilToInt(jump)+"초":speed<=0?"건물 안에서 E로 보급품 획득":"");
  trackerText.text=block>0?"위치 전송 차단 · "+Mathf.CeilToInt(block)+"초":"엄마의 위치추적까지 "+Mathf.CeilToInt(Mathf.Max(0,clock))+"초";
  trackerText.color=block>0?green:clock<=3?red:amber;
 }
}
}
