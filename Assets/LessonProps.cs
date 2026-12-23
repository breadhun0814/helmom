using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StillLife(Vector3 p,int index){
        var d=new SchoolMillwork(p);
        // Each easel has a rear leg and a real projecting tray. Charcoal construction
        // lines remain behind the different studies of the same three solids.
        var frame=p+new Vector3(0,1.207f,-.099f);
        d.Rod(p+new Vector3(0,1.58f,.017f),p+new Vector3(0,.018f,.527f),.029f,maple);
        d.Piece(p,0,.709f,-.068f,.884f,.053f,.178f,honey,.009f);
        d.Piece(p,0,1.71f,-.064f,.187f,.051f,.153f,maple,.007f);
        d.Piece(p,0,.997f,.019f,.518f,.061f,.057f,honey);
        var ink=index==0?steelBlue:index==1?bookRed:moss;
        void Stroke(float x,float y,float endX,float endY,float r=.0019f){
            d.Rod(frame+new Vector3(x,y,0),frame+new Vector3(endX,endY,0),r,ink,5);
        }
        void Ellipse(float x,float y,float rx,float ry){
            for(int i=0;i<28;i++){
                float a=i*Mathf.PI/14,b=(i+1)*Mathf.PI/14;
                Stroke(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry,x+Mathf.Cos(b)*rx,y+Mathf.Sin(b)*ry);
            }
        }
        Stroke(-.334f,-.13f,.351f,-.13f,.0011f);
        float cx=index==1?.083f:-.074f;
        Ellipse(cx,.216f,.111f,.035f);
        Stroke(cx-.111f,.216f,cx-.111f,-.123f);Stroke(cx+.111f,.216f,cx+.111f,-.123f);
        Ellipse(cx,-.123f,.111f,.035f);
        for(int i=0;i<12;i++)Stroke(cx+.02f+i*.007f,.155f,cx+.022f+i*.007f,-.092f,.0011f);
        float bx=index==1?-.146f:.13f;
        Ellipse(bx,-.118f,.111f,.111f);
        for(int i=0;i<9;i++)Stroke(bx+.027f,-.131f-i*.008f,bx+.089f-i*.005f,-.089f-i*.009f,.0014f);
        for(int i=0;i<4;i++)Stroke(bx-.082f,-.228f+i*.005f,bx+.182f,-.208f+i*.004f,.001f);
        d.Done("이젤 받침과 소묘 연습",School.transform);
    }
    void LessonProps(int f,float x,string room){
        var board=P(x,f,13.655f);
        var g=new SchoolMillwork(board);
        void Chalk(string title,float dx,float y,float size=.023f)=>Words(title,board+new Vector3(dx,y,-.019f),size,true);
        foreach(int s in new[]{-1,1}){
            g.Piece(board,2.161f*s,1.602f,0,.056f,1.312f,.097f,satin,.006f);
            g.Piece(board,0,1.603f+.621f*s,0,4.369f,.048f,.089f,satin,.009f);
        }
        for(int i=0;i<3;i++)g.Rod(board+new Vector3(-1.653f+i*.156f,1.018f,-.07f),board+new Vector3(-1.552f+i*.156f,1.018f,-.058f),.008f,i==0?warmWhite:i==1?sea:butter);
        if(room=="음악실"){
            Chalk("음악    ·    가락과 리듬",0,1.965f,.034f);
            Chalk("4분의 4박자       |       한 마디에 네 박",0,1.664f);
            for(int j=0;j<7;j++)g.Piece(board,-1.235f+j*.335f,1.29f+j*.029f,-.081f,.01f,.212f,.01f,chalkWhite);
            foreach(int s in new[]{-1,1}){
                var p=P(x+s*2.41f,f,12.44f);
                for(int k=0;k<3;k++){
                    var a=Mathf.PI*2*k/3;
                    g.Rod(p+Vector3.up*.18f,p+new Vector3(.306f*Mathf.Cos(a),.034f,.306f*Mathf.Sin(a)),.018f,navy);
                }
                g.Rod(p+Vector3.up*.057f,p+Vector3.up*1.19f,.021f,navy);
                g.Piece(p,0,1.22f,-.032f,.633f,.407f,.038f,navy,.009f);
                g.Piece(p,0,1.03f,-.082f,.632f,.035f,.122f,navy,.004f);
                for(int j=-1;j<=1;j+=2){
                    var q=p+new Vector3(j*.134f,1.221f,-.054f);
                    g.Piece(q,0,0,0,.266f,.337f,.007f,paperIvory);
                    for(int k=0;k<5;k++)for(int u=0;u<5;u++)
                        g.Piece(q,0,.129f-.061f*k-.006f*u,-.005f,.217f,.001f,.002f,grout);
                }
                var ap=P(x+s*7.82f,f,9);
                for(int k=0;k<6;k++){
                    var tile=ap+Vector3.forward*(k-2.5f)*1.521f;
                    g.Piece(tile,0,1.717f,0,.11f,2.352f,1.474f,steelBlue,.016f);
                    for(int j=0;j<8;j++)g.Piece(tile,-s*.07f,1.712f,(j-3.5f)*.179f,.072f,2.329f,.092f,j%2==0?honey:maple,.003f);
                }
            }
        }else if(room=="미술실"){
            Chalk("연필 소묘     /     빛과 양감",0,1.954f,.033f);
            Chalk("윤곽선      →      명암      →      그림자",0,1.667f);
            for(int j=0;j<9;j++)g.Piece(board,(j-4)*.33f,1.321f,-.024f,.321f,.188f,.013f,Color.Lerp(paperIvory,grout,j/8f));
            var p=P(x-2.35f,f,12.02f);
            SchoolDesk(p,1.73f,.695f);
            g.Cup(p+new Vector3(.431f,.773f,0),.133f,.133f,.384f,warmWhite,22);
            Shape("석고 구",PrimitiveType.Sphere,p+new Vector3(-.314f,.955f,-.074f),Vector3.one*.372f,chalkWhite);
            g.Piece(p,-.041f,.911f,.127f,.282f,.282f,.282f,paperIvory,.004f,24);
            for(int i=0;i<3;i++)for(int side=-1;side<=1;side+=2){
                var desk=P(x+side*1.4f,f,6+i*2.15f)+new Vector3(.263f,.768f,.15f);
                g.Cup(desk,.046f,.052f,.125f,Binding(i+3));
                for(int k=0;k<6;k++){
                    var top=desk+new Vector3((k-2.5f)*.025f,.254f+(k%3)*.041f,.019f*(k%2));
                    g.Rod(desk+Vector3.up*.08f,top,.005f,honey);
                    g.Rod(top,top+Vector3.up*.039f,.009f,Binding(k+i));
                }
            }
        }else if(room=="과학실"){
            Chalk("지구와 달의 운동",0,1.981f,.036f);
            Chalk("자전    1일          공전    1년",0,1.697f,.028f);
            Chalk("관찰한 내용을 그림과 글로 기록하기",0,1.282f);
            var table=P(x,f,12.314f);
            SchoolDesk(table,2.339f,.829f);
            SceneProps.Put("desk-globe",table+new Vector3(-.612f,.774f,0),.57f,23);
            g.Cup(table+new Vector3(.504f,.779f,0),.248f,.247f,.063f,navy);
            g.Rod(table+new Vector3(.51f,.81f,0),table+new Vector3(.51f,1.151f,0),.017f,satin);
            Shape("관측용 지구 모형",PrimitiveType.Sphere,table+new Vector3(.51f,1.165f,0),Vector3.one*.232f,sea);
            g.Rod(table+new Vector3(.51f,1.08f,0),table+new Vector3(.854f,1.158f,0),.009f,satin);
            Shape("달 모형",PrimitiveType.Sphere,table+new Vector3(.854f,1.158f,0),Vector3.one*.097f,paperIvory);
            for(int i=0;i<3;i++)for(int j=0;j<4;j++){
                var lab=P(x+(j-1.5f)*2.8f,f,6+2.15f*i);
                g.Piece(lab,0,.773f,0,1.94f,.019f,.856f,grout,.007f);
                var rack=lab+new Vector3(-.128f,.783f,.196f);
                foreach(float h in new[]{.012f,.119f})g.Piece(rack,0,h,0,.343f,.018f,.089f,trayEdge,.003f);
                for(int t=-2;t<=2;t++){
                    var tube=rack+Vector3.right*(.061f*t);
                    g.Cup(tube+Vector3.up*.023f,.018f,.018f,.142f,sea,9);
                    g.Cup(tube+Vector3.up*.158f,.018f,.021f,.017f,t==0?bookRed:warmWhite,9);
                }
            }
        }else{
            Chalk("정보    /    자료와 정보의 표현",0,1.934f,.033f);
            Chalk("비트    0  또는  1           8 비트 = 1 바이트",0,1.642f);
            Chalk("  8      4      2      1             1      0      1      0     =    10",0,1.302f);
            for(int i=0;i<3;i++)for(int j=0;j<4;j++){
                var row=P(x+(j-1.5f)*2.8f,f,6+2.15f*i);
                g.Piece(row,.229f,.341f,.036f,.212f,.494f,.436f,navy,.011f);
                g.Piece(row,.229f,.341f,-.186f,.191f,.462f,.024f,leadInk,.007f);
                g.Piece(row,.229f,.103f,.043f,.241f,.053f,.469f,steelBlue,.009f);
                g.Piece(row,.229f,.532f,-.203f,.136f,.027f,.014f,sea);
                for(int k=0;k<7;k++)g.Piece(row,.229f,.174f+.032f*k,-.203f,.141f,.012f,.014f,navy);
                g.Rod(row+new Vector3(0,1.071f,.21f),row+new Vector3(.25f,.542f,.272f),.008f,rubber);
            }
        }
        g.Done(room+" 교과별 교구",School.transform);
    }
}
}