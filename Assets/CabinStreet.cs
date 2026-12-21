using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class CarCabin {
 static void Surroundings(){
    Ground("정차 구역 도로",1300,0,36,42,-.145f,new Color(.27f,.29f,.29f));
    var cream=new Color(.82f,.809f,.753f);
    var moss=new Color(.079f,.209f,.196f);
    var edge=new Color(.59f,.61f,.597f);
    // Road runs from the school gate to the academy across the junction.
    for(int i=-4;i<=4;i++){
        Box("차선",P(-3.05f,-.14f,i*4),new Vector3(.14f,.008f,2.4f),cream);
        Box("황색 주정차 금지선",P(1.32f,-.139f,i*4),new Vector3(.12f,.008f,3.99f),new Color(.86f,.591f,.11f));
    }
    for(int i=0;i<10;i++)Box("학교 앞 횡단보도",P(-6.3f+i*.79f,-.136f,4.6f),new Vector3(.41f,.009f,2.8f),cream);
    foreach(int s in new[]{-1,1}){
        float curb=s<0?-6.96f:1.66f;
        var walk=Box("보행로",P(curb+s*2,-.112f,0),new Vector3(4,.216f,37),cream);
        StreetFinish.Wrap(walk,"concrete_tiles_02",2.7f);
        for(int k=-8;k<=8;k++)
           Box("연석",P(curb,.002f,k*2),new Vector3(.18f,.087f,1.993f),edge);
        for(int i=-1;i<=1;i++){
           float z=i*11.54f;
           float face=curb+s*3.85f;
           var block=Box("차창 맞은편 상가",P(face+s*2.5f,6,z),new Vector3(5,12,11.51f),cream);
           StreetFinish.Wrap(block,i==0?"red_bricks_02":"white_plaster_02",2.53f);
           for(int floor=0;floor<3;floor++){
              float h=1.435f+3.28f*floor;
              for(int col=0;col<4;col++){
                 float cz=z-4.239f+col*2.801f;
                 var tint=new Color(.153f+.032f*col,.247f+.014f*col,.249f+.025f*col);
                 Box("창틀",P(face-.075f*s,h,cz),new Vector3(.152f,2.24f,2.52f),edge);
                 Box("상가 유리",P(face-.16f*s,h,cz),new Vector3(.031f,2.08f,2.39f),tint);
                 Box("창호 세로대",P(face-.188f*s,h,cz),new Vector3(.041f,2.08f,.055f),edge);
                 Box("환기창 가로대",P(face-.192f*s,h+.631f,cz),new Vector3(.041f,.053f,2.4f),edge);
              }
           }
           Box("채널 간판",P(face-.24f*s,3.126f,z),new Vector3(.32f,.81f,10.68f),i==0?moss:dark);
           string title=(s<0?new[]{"하 늘 약 국","은 하 수 학 학 원","온 누 리 서 점"}:new[]{"늘 봄 문 구","나 무   베 이 커 리","이 든 치 과"})[1+i];
           Inscription(title,P(face-.412f*s,3.131f,z),s*90,.069f,cream);
           StreetTree.Build(1300+curb+.76f*s,z+(i==0?-3.87f:0),.018f,6.59f+.295f*i);
        }
    }
    SceneProps.Put("metal-bus-stop-shelter",P(-9.56f,.005f,.8f),2.7f,90);
    SceneProps.Put("pedestrian-crossing-signal",P(2.11f,.01f,3.32f),3.83f,185);
    SceneProps.Put("white-city-car",P(-5.32f,-.136f,-2.66f),1.48f,181);
    SceneProps.Put("white-suv",P(-4.59f,-.139f,9.44f),1.747f,180);
    SceneProps.Put("white-city-car",P(-.63f,-.14f,-6.27f),1.47f,0);
    Ground("학교 마당",1298,27,36,26,-.149f,new Color(.66f,.561f,.437f));
    Ground("학교 반대편 거리",1298,-29,38,25,-.147f,new Color(.297f,.32f,.318f));
    var school=Box("건너편 학교",P(-2,6,34.5f),new Vector3(35,12,5),cream);
    StreetFinish.Wrap(school,"red_bricks_02",2.4f);
    for(int row=0;row<3;row++)for(int col=-6;col<=6;col++){
        if(row==0&&Mathf.Abs(col)<2)continue;
        float x=-2f+col*2.55f, y=2.01f+row*3.68f;
        Box("교실 외창",P(x,y,31.91f),new Vector3(2.11f,2.061f,.19f),edge);
        Box("교실 창문",P(x,y,31.78f),new Vector3(1.998f,1.94f,.088f),new Color(.184f,.251f+.014f*((row+col+6)%3),.27f));
        Box("교실 창틀",P(x,y,31.72f),new Vector3(.051f,2.052f,.07f),edge);
        Box("교실 환기창",P(x,y+.522f,31.72f),new Vector3(2.072f,.049f,.07f),edge);
    }
    Box("중앙동 캐노피",P(-2,3.31f,30.36f),new Vector3(8.34f,.38f,3.51f),cream);
    Box("본관 현관",P(-2,1.484f,31.85f),new Vector3(6.64f,3.1f,.369f),moss);
    Sign("은 하 중 학 교",P(-2,3.429f,28.561f),.311f,cream,moss,3.65f);
    for(int j=-3;j<=3;j++)
        Box("현관 문틀",P(-2+1.1f*j,1.484f,31.63f),new Vector3(.08f,3.1f,.11f),edge);
    foreach(int s in new[]{-1,1}){
        Box("현관 기둥",P(-2+3.51f*s,1.53f,29.08f),new Vector3(.443f,3.278f,.469f),cream);
        Box("교문 측벽",P(-2+9.12f*s,.231f,12.42f),new Vector3(6.89f,.681f,.451f),edge);
        for(int k=0;k<21;k++)Box("학교 울타리",P(-2+s*(5.84f+k*.328f),.981f,12.4f),new Vector3(.064f,1.035f,.064f),moss);
        Box("울타리 손스침",P(-2+9.12f*s,1.488f,12.4f),new Vector3(6.91f,.088f,.086f),moss);
        for(int n=0;n<2;n++)StreetTree.Build(1298+s*(7.27f+n),17.41f+n*7.33f,-.144f,8.68f+n);
        StreetTree.Build(1298+s*5.732f,-21.341f,-.144f,8.355f);
        var end=Box("맞은편 상가동",P(-2+7.92f*s,5.99f,-31.4f),new Vector3(15.7f,12.46f,7.31f),cream);
        StreetFinish.Wrap(end,"white_plaster_02",2.9f);
        for(int n=0;n<4;n++)for(int m=0;m<3;m++)
            Box("맞은편 창",P(-2+s*(2.012f+3.94f*n),1.385f+m*3.779f,-27.661f),new Vector3(3.3f,2.139f,.155f),moss);
    }
    var approach=Box("본관으로 가는 길",P(-2,-.169f,22.79f),new Vector3(4.58f,.076f,18.217f),cream);
    StreetFinish.Wrap(approach,"concrete_tiles_02",2.801f);
    for(int k=1;k<6;k++){
        var stop=Box("교문 안전 볼라드",P(-7.48f+1.804f*k,.332f,12.416f),new Vector3(.181f,.946f,.182f),dark);
        InteriorFinish.Round(stop,.051f);
        Box("야광 반사 띠",stop.position+Vector3.up*.255f,new Vector3(.185f,.089f,.185f),new Color(.968f,.656f,.165f));
    }
    foreach(float x in new[]{-7.52f,3.44f}){
        var pier=Box("정문 석재 기둥",P(x,1.307f,12.4f),new Vector3(1.05f,2.83f,1),cream);
        StreetFinish.Wrap(pier,"concrete_tiles_02",1.64f);
    }
    Sign("은하중학교",P(3.36f,1.82f,11.859f),.174f,cream,moss,1.225f);
 }
 static TextMesh Inscription(string value,Vector3 at,float yaw,float scale,Color color){
    var caption=new GameObject("표기 "+value).AddComponent<TextMesh>();
    caption.transform.SetParent(BuildParent,true);
    caption.transform.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));
    caption.anchor=TextAnchor.MiddleCenter;caption.font=KoreanFont;caption.fontSize=72;
    caption.characterSize=scale;caption.text=value;caption.color=color;
    caption.GetComponent<Renderer>().sharedMaterial=WorldText;
    return caption;
 }
}
}