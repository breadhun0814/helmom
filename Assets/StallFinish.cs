using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StallFinish(SchoolFixture door,Vector3 bowl){
        int sign=door.Sign;
        var p=door.Closed;
        var g=new SchoolMillwork(p);
        // Hardware follows the hinge on both sides of the door.
        for(int side=-1;side<=1;side+=2){
            float z=side*.055f;
            g.Piece(p,0,2.179f,z,2.19f,.031f,.017f,trimMetal,.004f);
            g.Piece(p,0,.068f,z,2.19f,.066f,.014f,trimMetal,.004f);
            g.Piece(p,.85f,1.12f,z,.124f,.207f,.026f,satin,.008f);
            g.Piece(p,.85f,1.157f,side*.072f,.086f,.045f,.013f,navy,.005f);
            g.Piece(p,.754f,.926f,z,.052f,.046f,.071f,trimMetal,.007f);
            g.Piece(p,.683f,.928f,side*.094f,.166f,.029f,.031f,satin,.009f);
            for(int k=0;k<3;k++){
                float y=.24f+k*.876f;
                g.Piece(p,-1.043f,y,z,.086f,.144f,.009f,satin,.004f);
                g.Cup(p+new Vector3(-1.084f,y-.081f,z),.015f,.015f,.162f,grout);
                for(int j=-1;j<=1;j+=2)g.Piece(p,-1.021f,y+.042f*j,side*.061f,.009f,.009f,.004f,navy);
            }
        }
        g.Piece(p,.899f,1.719f,.077f*sign,.049f,.119f,.047f,grout,.007f);
        g.Piece(p,.899f,1.686f,.125f*sign,.037f,.033f,.079f,satin,.008f);
        g.Piece(p,.899f,1.711f,.159f*sign,.035f,.064f,.025f,satin,.008f);
        g.Done("화장실 경첩 · 걸쇠 · 옷걸이",door.Target);
        var slot=p+new Vector3(.85f,1.157f,0);
        door.Free=ColorPart("사용 가능",slot,new Vector3(.072f,.028f,.161f),new Color(.059f,.618f,.386f)).gameObject;
        door.Busy=ColorPart("잠금 표시",slot,new Vector3(.072f,.028f,.161f),new Color(.812f,.125f,.08f)).gameObject;
        door.Free.transform.SetParent(door.Target,true);door.Busy.transform.SetParent(door.Target,true);door.Busy.SetActive(false);
        door.Tab=ColorPart("안쪽 돌림쇠",p+new Vector3(.85f,1.072f,.089f*sign),new Vector3(.071f,.017f,.034f),navy);
        door.Tab.SetParent(door.Target,true);
        var fit=new SchoolMillwork(bowl);
        for(int s=-1;s<=1;s+=2){
            // Rebate sits just outside the door swing.
            fit.Piece(p,s*1.131f,1.118f,-.061f*sign,.084f,2.197f,.024f,trimMetal,.004f);
            fit.Piece(p,s*1.148f,1.118f,0,.046f,2.219f,.138f,satin,.005f);
        }
        var q=bowl+Vector3.forward*sign*.37f;
        fit.Piece(q,0,.902f,0,.64f,.032f,.236f,chalkWhite,.012f);
        fit.Piece(q,0,.318f,.435f*sign,.084f,.224f,.853f,chalkWhite,.016f);
        fit.Cup(q+Vector3.up*.921f,.036f,.032f,.01f,grout,20);
        fit.Cup(q+Vector3.up*.931f,.026f,.027f,.005f,satin,18);
        // Oval rim and brackets follow the china.
        for(int j=0;j<36;j++){
            float a=j*Mathf.PI/18;
            var rim=bowl+new Vector3(.279f*Mathf.Cos(a),.505f,.331f*Mathf.Sin(a));
            fit.Piece(rim,0,0,0,.069f,.031f,.051f,warmWhite,.009f,90-a*Mathf.Rad2Deg);
        }
        var reel=bowl+new Vector3(-.995f,.734f,-.55f*sign);
        fit.Rod(reel-Vector3.forward*.076f,reel+Vector3.forward*.076f,.093f,warmWhite,24);
        fit.Rod(reel-Vector3.forward*.084f,reel+Vector3.forward*.084f,.025f,grout);
        fit.Piece(reel,.087f,-.087f,0,.006f,.174f,.141f,chalkWhite);
        fit.Piece(reel,-.019f,.112f,0,.201f,.019f,.198f,satin,.006f);
        var grab=bowl+Vector3.right*1.029f+Vector3.up*.737f;
        fit.Rod(grab+Vector3.back*.515f,grab+Vector3.forward*.41f,.021f,satin,12);
        foreach(float d in new[]{-.502f,.41f}){
            var pt=grab+Vector3.forward*d;
            fit.Rod(pt,pt+Vector3.right*.128f,.022f,satin,12);
            fit.Rod(pt+Vector3.right*.104f,pt+Vector3.right*.126f,.051f,grout,18);
        }
        fit.Done("칸 내부 안전 손잡이와 위생용품",School.transform);
    }
    void LavatoryAccessories(int f,float x,float center,float width){
        var q=P(x,f,center);
        var g=new SchoolMillwork(q);
        int sign=center<0?-1:1;
        var wall=P(x+width*.5f-.205f,f,center+sign*2.018f);
        g.Piece(wall,-.044f,1.33f,0,.221f,.517f,.379f,chalkWhite,.035f);
        g.Piece(wall,-.162f,1.33f,0,.025f,.148f,.039f,steelBlue,.006f);
        g.Piece(wall,-.053f,1.069f,0,.092f,.015f,.295f,navy,.004f);
        g.Piece(wall,-.056f,1.015f,0,.006f,.111f,.217f,warmWhite);
        var vent=P(x,f,center+sign*4.526f);
        g.Piece(vent,0,2.556f,0,.607f,.372f,.092f,satin,.016f);
        for(int i=-5;i<=5;i++)g.Piece(vent,0,2.555f+i*.028f,-sign*.049f,.53f,.016f,.026f,grout,.002f);
        var drain=P(x+1.792f,f,center-1.6f*sign);
        g.Piece(drain,0,.027f,0,.23f,.007f,.318f,grout);
        for(int i=-1;i<=1;i++)g.Piece(drain,0,.039f,.132f*i,.227f,.007f,.014f,satin);
        g.Done("세면실 환기구와 배수 트랩",School.transform);
    }
}
}