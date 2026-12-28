using System;
using UnityEngine;
using UnityEngine.EventSystems;
namespace Sightline {
internal sealed partial class MainMenu {
 readonly GameObject root,confirmation;
 readonly UnityEngine.UI.Text message;
 readonly UnityEngine.UI.Button continueButton,newButton;
 readonly Action newGame;
 internal MainMenu(Action start,Action resume,Action settings,bool hasSave){
  newGame=start;
  root=new GameObject("메인 화면",typeof(RectTransform),typeof(Canvas),typeof(UnityEngine.UI.CanvasScaler),typeof(UnityEngine.UI.GraphicRaycaster));
  var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=70;
  var scaler=root.GetComponent<UnityEngine.UI.CanvasScaler>();scaler.uiScaleMode=UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
  var art=Rect(root.transform,"메인 배경 그림",Vector2.zero,new Vector2(1280,720));Stretch(art);
  var image=art.gameObject.AddComponent<UnityEngine.UI.RawImage>();image.texture=PhotoArt.Load("MainMenuArtwork");image.raycastTarget=false;
  var fit=art.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();fit.aspectMode=UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=(float)image.texture.width/image.texture.height;
  var shade=Rect(root.transform,"가독성 그라데이션",Vector2.zero,Vector2.zero);Stretch(shade);
  var gradient=new Texture2D(64,1);for(int x=0;x<64;x++)gradient.SetPixel(x,0,new Color(.012f,.026f,.028f,Mathf.Lerp(.78f,0,Mathf.SmoothStep(0,1,x/42f))));gradient.Apply();var raw=shade.gameObject.AddComponent<UnityEngine.UI.RawImage>();raw.texture=gradient;raw.raycastTarget=false;
  var content=Rect(root.transform,"메뉴",new Vector2(96,0),new Vector2(440,720));content.anchorMin=content.anchorMax=new Vector2(0,.5f);content.pivot=new Vector2(0,.5f);
  Label(content,"2.0     /     감시     ·     WATCH",new Vector2(0,229),new Vector2(440,28),17,new Color(.7f,.78f,.73f));
  Label(content,"헬맘",new Vector2(0,160),new Vector2(440,100),76,new Color(.95f,.94f,.87f));
  Label(content,"내가 고른 길에도, 내 이름이 있을까.",new Vector2(3,87),new Vector2(440,36),18,new Color(.77f,.8f,.75f));
  newButton=Button(content,"새로하기",new Vector2(0,-15),()=>{if(hasSave){confirmation.SetActive(true);if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(confirmation.GetComponentsInChildren<UnityEngine.UI.Button>()[0].gameObject);}else newGame();});
  continueButton=Button(content,"이어하기",new Vector2(0,-91),resume);continueButton.interactable=hasSave;
  if(!hasSave)continueButton.GetComponentInChildren<UnityEngine.UI.Text>().color=new Color(.43f,.49f,.46f);
  Button(content,"설정",new Vector2(0,-167),settings);
  message=Label(content,hasSave?"저장한 지점에서 이야기를 이어갈 수 있습니다.":"저장된 이야기가 없습니다. 새로 시작해 주세요.",new Vector2(2,-230),new Vector2(440,42),15,new Color(.7f,.75f,.72f));
  Label(content,"WASD 이동  ·  E 상호작용  ·  Esc 설정",new Vector2(2,-303),new Vector2(440,28),13,new Color(.59f,.66f,.62f));
  confirmation=Rect(root.transform,"새 이야기 확인",Vector2.zero,Vector2.zero).gameObject;Stretch((RectTransform)confirmation.transform);confirmation.AddComponent<UnityEngine.UI.Image>().color=new Color(0,0,0,.83f);
  var box=Rect(confirmation.transform,"확인 창",Vector2.zero,new Vector2(620,300));box.gameObject.AddComponent<UnityEngine.UI.Image>().color=new Color(.055f,.09f,.087f,.99f);
  Label(box,"새 이야기를 시작할까요?",new Vector2(-246,87),new Vector2(500,42),28,Color.white);
  Label(box,"기존 저장 지점이 지워집니다.\n설정은 유지됩니다.",new Vector2(-246,20),new Vector2(500,68),18,new Color(.77f,.8f,.75f));
  Button(box,"시작하기",new Vector2(-246,-93),newGame,228);
  Button(box,"취소",new Vector2(18,-93),()=>{confirmation.SetActive(false);Focus();},228);
  confirmation.SetActive(false);Focus();
 }
 internal void Visible(bool value){root.SetActive(value);if(value)Focus();}
 internal void Interactable(bool value){var group=root.GetComponent<CanvasGroup>();if(group==null)group=root.AddComponent<CanvasGroup>();group.interactable=value;group.blocksRaycasts=value;}
 internal void Error(string value){message.text=value;}
 void Focus(){if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(newButton.gameObject);}
 static RectTransform Rect(Transform parent,string name,Vector2 position,Vector2 size){var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();t.SetParent(parent,false);if(parent.name=="메뉴")t.anchorMin=t.anchorMax=new Vector2(0,.5f);t.anchoredPosition=position;t.sizeDelta=size;return t;}
 static void Stretch(RectTransform t){t.anchorMin=Vector2.zero;t.anchorMax=Vector2.one;t.offsetMin=t.offsetMax=Vector2.zero;}
 static UnityEngine.UI.Text Label(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize,Color color){var t=Rect(parent,value,pos,size);t.pivot=new Vector2(0,.5f);var label=t.gameObject.AddComponent<UnityEngine.UI.Text>();label.font=District.KoreanFont;label.fontSize=fontSize;label.text=value;label.color=color;label.alignment=TextAnchor.MiddleLeft;label.raycastTarget=false;return label;}
 static UnityEngine.UI.Button Button(Transform parent,string value,Vector2 pos,Action action,float width=350){var rect=Rect(parent,value,pos,new Vector2(width,58));rect.pivot=new Vector2(0,.5f);var image=rect.gameObject.AddComponent<UnityEngine.UI.Image>();image.color=Color.white;var button=rect.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=image;var colors=button.colors;colors.normalColor=new Color(.09f,.15f,.145f,.92f);colors.highlightedColor=new Color(.21f,.32f,.28f,.98f);colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.32f,.44f,.36f);colors.disabledColor=new Color(.08f,.1f,.1f,.4f);button.colors=colors;button.onClick.AddListener(()=>action());var label=Label(rect,value,new Vector2(-width*.5f+25,0),new Vector2(width-45,54),23,new Color(.94f,.94f,.87f));return button;}
}
}
