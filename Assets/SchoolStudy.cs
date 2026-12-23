using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    static readonly Color paperIvory=new Color(.904f,.89f,.813f),leadInk=new Color(.26f,.275f,.264f),
        bookRed=new Color(.497f,.201f,.16f),moss=new Color(.346f,.436f,.34f),butter=new Color(.899f,.703f,.263f),
        blueBlack=new Color(.067f,.119f,.179f),rubber=new Color(.075f,.073f,.067f);
    static Color Binding(int n){
        switch(Mathf.Abs(n)%6){
            case 0:return moss;case 1:return bookRed;case 2:return blueBlack;
            case 3:return steelBlue;case 4:return honey;default:return new Color(.55f,.385f,.235f);
        }
    }
    void StudentWork(Vector3 p,int seat,bool doyun){
        var d=new SchoolMillwork(p);
        var binding=Binding(seat);
        void Book(float x,float y,float z,float w,float depth,Color ink){
            d.Piece(p,x,y+.011f,z,w,.021f,depth,paperIvory,.002f);
            d.Piece(p,x,y+.024f,z,w+.008f,.005f,depth+.008f,ink,.001f);
            d.Piece(p,x-w*.5f,y+.013f,z,.008f,.027f,depth+.008f,ink,.002f);
            d.Piece(p,x,y+.027f,z+depth*.26f,w*.72f,.002f,.041f,chalkWhite);
            d.Piece(p,x-.01f,y+.029f,z+depth*.27f,w*.47f,.001f,.006f,ink);
        }
        if(seat%4==0&&!doyun){
            Book(-.039f,.769f,.025f,.19f,.258f,binding);
            Book(-.003f,.796f,.035f,.147f,.196f,Binding(seat+1));
        }else{
            var offset=new Vector3(-.038f+(seat%3-1)*.016f,0,.015f);
            var pad=p+offset;
            d.Piece(pad,0,.772f,0,.369f,.008f,.257f,binding,.003f);
            foreach(int sign in new[]{-1,1}){
                var q=pad+Vector3.right*(sign*.09f);
                d.Piece(q,0,.78f,0,.177f,.008f,.248f,paperIvory,.002f);
                d.Piece(q,0,.7844f,.091f,.147f,.0007f,.001f,bookRed);
                for(int i=0;i<12;i++){
                    d.Piece(q,0,.7845f,.074f-.014f*i,.151f,.0007f,.00084f,new Color(.63f,.68f,.714f));
                    if(i>6||(i>1&&sign>0))continue;
                    int count=3+(i+seat)%3;
                    for(int k=0;k<count;k++){
                        float len=.013f+.004f*((seat+i+k)%3);
                        d.Piece(q,-.061f+.027f*k,.785f,.079f-.014f*i,len,.0008f,.0024f,leadInk,0,(i+k)%2*6-3);
                    }
                }
            }
            for(int i=0;i<14;i++)d.Piece(pad,0,.784f,.111f-i*.017f,.013f,.004f,.002f,grout);
            if(doyun){
                // The four frames echo the exercise sheet from the opening.
                for(int i=0;i<4;i++){
                    var m=pad+new Vector3(.052f+(i%2)*.075f,.7855f,.016f-(i/2)*.074f);
                    foreach(int s in new[]{-1,1}){
                        d.Piece(m,s*.033f,0,0,.0016f,.0008f,.064f,leadInk);
                        d.Piece(m,0,0,s*.032f,.066f,.0008f,.0016f,leadInk);
                    }
                    d.Piece(m,0,0,-.022f,.055f,.001f,.001f,leadInk);
                    d.Piece(m,-.016f+.008f*i,0,.017f-i*.009f,.02f,.001f,.004f,leadInk,0,-12+i*24);
                    for(int k=0;k<3;k++)d.Piece(m,.012f+k*.004f,0,-.008f,.006f,.001f,.001f,leadInk,0,33+k*15);
                }
            }
        }
        if(seat%2==0||doyun){
            d.Piece(p,.263f,.791f,.13f,.208f,.045f,.078f,binding,.015f,-6);
            d.Piece(p,.262f,.814f,.13f,.182f,.004f,.009f,satin,.001f,-6);
            d.Piece(p,.339f,.818f,.139f,.024f,.005f,.014f,navy,.002f,-6);
        }
        var pen=p+new Vector3(.233f,.775f,-.057f);
        float a=seat%3==0?72:21;
        Vector3 u=Quaternion.Euler(0,a,0)*Vector3.right;
        d.Piece(pen,0,0,0,.153f,.009f,.009f,seat%3==0?blueBlack:butter,.002f,a);
        d.Piece(pen+u*.082f,0,0,0,.012f,.008f,.008f,satin,.001f,a);
        d.Piece(pen-u*.083f,0,0,0,.016f,.005f,.005f,leadInk,.002f,a);
        if(seat%3==1)d.Piece(p,-.273f,.78f,.011f,.045f,.021f,.024f,warmWhite,.005f,24);
        if(seat%3!=2)Book(.09f,.644f,.112f,.192f,.21f,Binding(seat+3));
        foreach(int side in new[]{-1,1}){
            d.Piece(p,.306f*side,.654f,.114f,.016f,.108f,.191f,satin,.005f);
            d.Piece(p,.31f*side,.34f,0,.023f,.026f,.429f,steelBlue,.005f);
        }
        d.Done("학용품과 필기 노트",School.transform);
    }
    void ChairFrame(Vector3 p){
        var d=new SchoolMillwork(p);
        foreach(int s in new[]{-1,1}){
            d.Piece(p,.19f*s,.373f,-.071f,.03f,.026f,.501f,steelBlue,.006f);
            d.Piece(p,.19f*s,.246f,-.236f,.028f,.028f,.145f,steelBlue,.005f);
            d.Piece(p,.19f*s,.898f,-.298f,.033f,.025f,.033f,rubber,.006f);
            d.Piece(p,.179f*s,.746f,-.303f,.019f,.105f,.016f,steelBlue,.004f);
            foreach(int z in new[]{-1,1})d.Piece(p,.172f*s,.75f+.103f*z,-.304f+.012f*z,.018f,.018f,.014f,trayEdge,.005f);
        }
        d.Piece(p,0,.363f,-.172f,.409f,.031f,.032f,steelBlue,.006f);
        d.Piece(p,0,.393f,.094f,.409f,.031f,.032f,steelBlue,.006f);
        d.Done("의자 연결대와 리벳",School.transform);
    }
}
}