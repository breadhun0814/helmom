using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    bool badEnding;
    void AnswerBadEnding(bool retry){
        if(!badEnding||mode!=Mode.Ending)return;
        badEnding=false;
        hud.ResetEnding();
        if(retry){
            ChangeStory(StoryStage.Decision);
            SyncPointer();
        }else{
            beginAfterReload=false;
            returnToTitle=true;
            UnityEngine.SceneManagement.SceneManager.LoadScene("Chapter2");
        }
    }
}
internal sealed partial class DemoHud {
    RectTransform retryChoice,menuChoice;
    internal int EndingAnswer(){
        if(Input.GetKeyDown(KeyCode.Alpha1)||Input.GetKeyDown(KeyCode.Keypad1)||Input.GetKeyDown(KeyCode.Y))return 1;
        if(Input.GetKeyDown(KeyCode.Alpha2)||Input.GetKeyDown(KeyCode.Keypad2)||Input.GetKeyDown(KeyCode.N))return 2;
        if(!Input.GetMouseButtonDown(0))return 0;
        if(RectTransformUtility.RectangleContainsScreenPoint(retryChoice,Input.mousePosition))return 1;
        return RectTransformUtility.RectangleContainsScreenPoint(menuChoice,Input.mousePosition)?2:0;
    }
    void BadEndingPrompt(RectTransform coat){
        var center=new Vector2(.5f,.5f);
        Label(coat,"재선택 질문","다시 선택하시겠습니까?",center,new Vector2(0,-158),new Vector2(550,40),23,paper,TextAnchor.MiddleLeft,true);
        RectTransform Choice(float x,string caption,Color fill){
            var button=Plate(coat,caption,center,new Vector2(x,-218),new Vector2(266,52),fill);
            Label(button,"응답",caption,center,Vector2.zero,new Vector2(260,48),18,paper,TextAnchor.MiddleCenter,true);
            return button;
        }
        retryChoice=Choice(-142,"1   예  ·  분식집으로",new Color(.51f,.18f,.15f));
        menuChoice=Choice(142,"2   아니요  ·  메인 메뉴로",new Color(.22f,.18f,.18f));
    }
}
}