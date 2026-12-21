using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class CarCabin {
 static void Instruments(){
    var white=new Color(.825f,.889f,.902f);
    var aqua=new Color(.043f,.78f,.859f);
    var red=new Color(.849f,.103f,.062f);
    var ink=new Color(.016f,.027f,.042f);
    Transform Stroke(string tag,float x,float y,float z,float w,float h,Color c,float angle=0){
        var t=Box(tag,P(x,y,z),new Vector3(w,h,.0018f),c);
        t.rotation=Quaternion.Euler(0,0,angle);
        return t;
    }
    void Dial(float x,float y,float z,float radius,Color tint){
        var dial=Shape("원형 표시부",PrimitiveType.Cylinder,P(x,y,z),new Vector3(2*radius,.0019f,2*radius),tint);
        dial.rotation=Quaternion.Euler(90,0,0);
    }
    Part("계기판 후드",P(-1.02f,1.112f,1.004f),new Vector3(.443f,.029f,.189f));
    Part("계기판 경사면",P(-1.02f,1.021f,1.056f),new Vector3(.431f,.171f,.035f));
    foreach(float x in new[]{-1.142f,-.903f}){
        Dial(x,1.028f,1.036f,.069f,chrome);Dial(x,1.028f,1.031f,.065f,ink);
        for(int k=0;k<=24;k++){
            float a=(222-k*11)*Mathf.Deg2Rad;
            Stroke("속도 눈금",x+Mathf.Cos(a)*.056f,1.028f+Mathf.Sin(a)*.056f,1.026f,k%3==0?.011f:.005f,.0021f,k>21?red:white,a*Mathf.Rad2Deg);
        }
        Stroke("지침",x-.021f,1.014f,1.021f,.052f,.0032f,red,34);
        Dial(x,1.028f,1.017f,.007f,metal);
    }
    Inscription("P",P(-1.02f,1.061f,1.024f),0,.0048f,aqua);
    Inscription("0",P(-1.02f,1.027f,1.024f),0,.006f,white);
    Inscription("km/h",P(-1.02f,1.002f,1.024f),0,.002f,white);
    DetailModels.Tube("스티어링 칼럼",P(-1.02f,.953f,.363f),P(-1.02f,.812f,1.107f),.093f,dark,false);
    DetailModels.Tube("램프 조절 레버",P(-1.02f,.914f,.512f),P(-1.224f,.97f,.502f),.022f,dark,false);
    Part("운전대 패드",P(-1.02f,.947f,.328f),new Vector3(.139f,.097f,.052f));
    Stroke("혼 엠블럼",-1.02f,.952f,.299f,.053f,.008f,chrome);
    for(int s=-1;s<=1;s+=2)for(int r=0;r<3;r++)
        Stroke("음량 스위치",-1.02f+s*.10f,.949f+r*.009f,.326f,.032f,.006f,stitch);
    Stroke("내비게이션 지도",-.51f,.94f,1.013f,.279f,.177f,ink);
    var road=new Color(.246f,.307f,.331f);
    for(int k=0;k<4;k++){
        Stroke("지도 도로",-.556f,.874f+k*.037f,1.01f,.168f,.003f,road,8);
        Stroke("지도 도로",-.627f+k*.038f,.931f,1.009f,.126f,.003f,road,98);
    }
    Stroke("경로",-.548f,.912f,1.006f,.099f,.006f,aqua,98);
    Stroke("경로",-.525f,.963f,1.005f,.06f,.006f,aqua,8);
    Dial(-.548f,.907f,1.001f,.009f,white);
    Stroke("상단 안내",-.51f,1.008f,1.004f,.273f,.032f,new Color(.061f,.174f,.193f));
    Inscription("은하중학교",P(-.585f,1.01f,.998f),0,.0024f,white);
    Inscription("16:10",P(-.418f,1.01f,.998f),0,.0026f,white);
    Inscription("FM",P(-.416f,.949f,.997f),0,.0021f,aqua);
    Inscription("91.9",P(-.416f,.92f,.997f),0,.0038f,white);
    Inscription("22.0",P(-.51f,.714f,.989f),0,.0039f,white);
    foreach(float x in new[]{-.62f,-.4f}){
        Dial(x,.71f,.975f,.024f,dark);
        Stroke("다이얼 표시선",x,.725f,.971f,.003f,.01f,white);
    }
    for(int i=0;i<6;i++)Stroke("공조 스위치",-.624f+i*.045f,.661f,.99f,.038f,.021f,stitch);
    Part("오토 기어 부츠",P(-.51f,.631f,.65f),new Vector3(.115f,.065f,.154f));
    Part("콘솔 팔걸이",P(-.51f,.576f,-.151f),new Vector3(.303f,.144f,.278f),1);
    foreach(float x in new[]{-.51f,-1.02f,0}){
        float len=x==-.51f?.18f:.25f;
        Part("대시보드 디프로스터",P(x,1.024f,1.295f),new Vector3(len,.009f,.06f));
    }
 }
}
}