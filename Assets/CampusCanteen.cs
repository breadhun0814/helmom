using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    static readonly Color satin=new Color(.61f,.645f,.645f),trayEdge=new Color(.79f,.806f,.778f),grout=new Color(.28f,.324f,.33f);
    void LunchLine(int f,float x){
        var at=P(x,f,12.4f);
        var work=new SchoolMillwork(at);
        var dishes=new[]{new Color(.83f,.8f,.69f),new Color(.96f,.91f,.79f),new Color(.52f,.283f,.124f),
            new Color(.61f,.228f,.122f),new Color(.229f,.39f,.127f),new Color(.81f,.28f,.135f),new Color(.96f,.681f,.18f)};
        var garnish=new System.Random(332);
        float Scatter()=> (float)garnish.NextDouble();
        for(int i=0;i<7;i++){
            var p=P(x+(i-3)*1.86f,f,12.4f);
            var unit=ColorPart("배식대 보온장",p+Vector3.up*.49f,new Vector3(1.991f,.91f,.91f),satin,true);
            unit.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(5);
            work.Piece(p,0,.957f,0,2.003f,.077f,1.05f,trayEdge,.017f);
            work.Piece(p,0,.14f,-.459f,1.88f,.085f,.017f,grout);
            for(int side=-1;side<=1;side+=2){
                work.Piece(p,.49f*side,.543f,-.469f,.946f,.678f,.028f,satin,.007f);
                work.Piece(p,.49f*side,.793f,-.496f,.21f,.03f,.041f,grout,.006f);
            }
            work.Piece(p,0,.816f,-.631f,2.005f,.049f,.405f,satin,.008f);
            for(int k=0;k<3;k++)work.Piece(p,0,.845f,-.754f+k*.121f,2.005f,.015f,.016f,trayEdge);
            if(i==0){
                for(int a=-1;a<=1;a++)for(int j=0;j<12-a*3;j++){
                    var t=p+new Vector3(a*.54f,1.008f+j*.017f,0);
                    work.Piece(t,0,0,0,.451f,.017f,.342f,j%2==0?satin:trayEdge,.006f);
                    if(j==11-a*3)Tray(work,t+Vector3.up*.009f,false);
                }
            }else{
                for(int j=-1;j<=1;j++){
                    var pan=p+new Vector3(.57f*j,1.01f,.02f);
                    work.Piece(pan,0,0,0,.546f,.064f,.681f,grout,.024f);
                    work.Piece(pan,0,.034f,0,.519f,.016f,.657f,trayEdge,.006f);
                    work.Piece(pan,0,.043f,0,.48f,.009f,.61f,dishes[i]);
                    for(int r=0;r<6;r++)for(int a=0;a<5;a++){
                        float angle=Scatter()*360;
                        var q=pan+new Vector3((a-2)*.089f+.027f*Mathf.Cos(angle),.046f,(r-2.5f)*.096f+.024f*Mathf.Sin(angle));
                        var tint=Color.Lerp(dishes[i],(a+r)%3==0?chalkWhite:navy,.08f*((a+i+r)%4));
                        float raised=Mathf.Max(0,.029f-.026f*(q-pan).magnitude*3f);
                        float h=.015f+.024f*Scatter()+raised;
                        if(i==6)work.Cup(q,.029f,.036f,.043f+Scatter()*.019f,tint,7);
                        else if(i==4||i==5){
                            work.Piece(q,0,h*.30f,0,.084f,.017f,.041f,tint,.004f,angle);
                            work.Piece(q,.006f,h*.5f,0,.069f,.011f,.034f,Color.Lerp(tint,honey,.17f),.004f,angle+41);
                        }else{
                            float radius=.039f+.018f*Scatter();
                            work.Cup(q,radius,.014f+Scatter()*.014f,h,tint,7);
                            if(i==2&&a%2==1)work.Piece(q,0,h,0,.026f,.006f,.008f,sea,.002f,angle);
                        }
                    }
                    if(j==1)work.Piece(pan,.141f,.093f,-.256f,.038f,.017f,.44f,satin,.007f,-14);
                }
                work.Piece(p,0,1.659f,-.23f,2.014f,.068f,.57f,satin,.013f);
                work.Piece(p,0,1.615f,-.25f,1.64f,.028f,.18f,warmWhite,.006f);
                work.Piece(p,-.985f,1.315f,-.412f,.04f,.66f,.04f,grout,.006f);
                if(i==6)work.Piece(p,.985f,1.315f,-.412f,.04f,.66f,.04f,grout,.006f);
                ColorPart("배식대 위생 유리",p+new Vector3(0,1.41f,-.413f),new Vector3(1.946f,.401f,.012f),satin).GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
            }
            var title=new[]{"식판","흰밥","미역국","닭갈비","나물","깍두기","귤"}[i];
            Notice(title,p+new Vector3(0,1.965f,.282f),1.12f);
            work.Piece(p,0,2.004f,.651f,.118f,.097f,.782f,steelBlue);
        }
        work.Done("급식실 배식 설비와 식재료",School.transform);
    }
    void Tray(SchoolMillwork work,Vector3 p,bool food){
        work.Piece(p,0,.005f,0,.443f,.022f,.326f,satin,.01f);
        for(int i=-1;i<=1;i++)work.Piece(p,i*.135f,.017f,.09f,.116f,.009f,.106f,food?(i<0?berry:i==0?sea:honey):grout,.004f);
        foreach(int s in new[]{-1,1})work.Piece(p,s*.104f,.017f,-.057f,.188f,.009f,.153f,food?(s<0?warmWhite:new Color(.448f,.291f,.136f)):grout,.004f);
        if(!food)return;
        for(int i=0;i<2;i++)work.Piece(p,.235f+i*.011f,-.002f,0,.006f,.006f,.236f,grout);
        work.Cup(p+new Vector3(-.34f,-.005f,0),.034f,.04f,.092f,satin);
        work.Cup(p+new Vector3(-.34f,.087f,0),.035f,.035f,.002f,grout);
    }
}
}