using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void Department(int f,float x,string room){
        var wall=P(x,f,13.76f);
        var d=new SchoolMillwork(wall);
        void Piece(Vector3 p,float u,float v,float w,float sx,float sy,float sz,Color color,float r=0,float turn=0){
            d.Piece(p,u,v,w,sx,sy,sz,color,r,turn);
        }
        void Word(string title,Vector3 p,float size=.021f)=>Words(title,p,size,true);
        void Frame(Vector3 p,float width,float height,Color face){
            Piece(p,0,0,0,width,height,.088f,steelBlue,.013f);
            Piece(p,0,0,-.047f,width-.069f,height-.069f,.019f,face);
        }
        void Cabinet(Vector3 p,float width,Color color){
            var carcass=ColorPart("수납장 본체",p+Vector3.up*.429f,new Vector3(width,.828f,.625f),color,true);
            Piece(p,0,.855f,0,width+.057f,.062f,.682f,stoneCap,.011f);
            Piece(p,0,.077f,-.307f,width-.121f,.096f,.033f,grout);
            int count=Mathf.RoundToInt(width/.52f);
            for(int i=0;i<count;i++){
                float mid=width*((i+.5f)/count-.5f);
                Piece(p,mid,.462f,-.324f,width/count-.014f,.698f,.033f,color,.007f);
                Piece(p,mid,.719f,-.358f,.143f,.019f,.027f,steelBlue,.006f);
                Piece(p,mid,.597f,-.345f,.157f,.041f,.009f,warmWhite);
            }
        }
        void Filing(Vector3 p,int count,int seed){
            for(int j=0;j<count;j++){
                float height=.299f+(j*7%5)*.011f;
                var q=p+Vector3.right*(.079f*j);
                Piece(q,0,height*.5f,0,.077f,height,.257f,Binding(j/3+seed),.006f);
                Piece(q,0,.198f,-.131f,.049f,.166f,.011f,paperIvory);
                Piece(q,0,.086f,-.131f,.043f,.01f,.011f,trayEdge);
                Piece(q,0,.048f,-.132f,.023f,.025f,.013f,navy,.005f);
            }
        }
        if(room=="교무실"||room.Contains("연구")){
            var cabinet=wall+Vector3.back*.528f;
            Cabinet(cabinet,3.23f,new Color(.598f,.617f,.585f));
            Filing(cabinet+new Vector3(-1.487f,.89f,0),9,2);
            Filing(cabinet+new Vector3(.735f,.89f,0),10,1);
            SceneProps.Put("stack-of-books",cabinet+new Vector3(.32f,.891f,0),.211f);
            var q=wall+new Vector3(0,1.846f,-.118f);
            Frame(q,3.31f,1.147f,new Color(.781f,.821f,.813f));
            Word(room=="교무실"?"은하중학교   /   이달의 교육 일정":"학년 협의회    /    진로 활동 계획",q+new Vector3(0,.388f,-.077f),.028f);
            var strip=q+new Vector3(0,-.096f,-.068f);
            for(int i=0;i<=7;i++)Piece(strip,(i-3.5f)*.426f,0,0,.007f,.729f,.01f,grout);
            for(int i=0;i<=5;i++)Piece(strip,0,(i-2.5f)*.146f,0,2.99f,.006f,.011f,grout);
            for(int k=0;k<5;k++){
                var card=strip+new Vector3((k-2)*.426f,(2-(k*3+f)%5)*.146f,-.012f);
                Piece(card,0,0,0,.393f,.131f,.009f,k%2==0?steelBlue:enamel);
                Word(new[]{"학년 회의","동아리","진로 체험","수행 평가","상담 주간"}[k],card+Vector3.back*.009f,.012f);
            }
            SceneProps.Put("wall-air-conditioner",wall+Vector3.up*2.753f,.375f,180);
            if(f==0){
                foreach(int sign in new[]{-1,1})Piece(Locker,.639f*sign,1.94f,0,.028f,.286f,.033f,satin);
                Piece(Locker,0,2.027f,-.127f,1.346f,.04f,.261f,satin);
                Piece(Locker,0,.104f,.302f,1.417f,.143f,.016f,steelBlue);
                Piece(Locker,0,1.511f,.305f,.749f,.275f,.023f,new Color(.51f,.584f,.585f),.009f);
                for(int i=0;i<11;i++)Piece(Locker,0,.905f+.027f*i,.304f,.768f,.009f,.009f,satin);
                Word("휴대폰 보관함",Locker+new Vector3(0,1.511f,.324f));
                School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
            }
        }
        if(room=="교장실"){
            var q=wall+new Vector3(0,1.88f,-.069f);
            Frame(q,2.692f,.848f,new Color(.259f,.183f,.137f));
            Word("함께 배우고   스스로 자라는 학교",q+Vector3.back*.072f,.031f);
            var cabinet=wall+Vector3.back*.69f;
            Cabinet(cabinet,3.569f,maple);
            for(int j=-2;j<=2;j++){
                var t=cabinet+Vector3.up*.891f+Vector3.right*.572f*j;
                Piece(t,0,.043f,0,.216f,.086f,.157f,navy,.008f);
                d.Cup(t+Vector3.up*.086f,.072f,.026f,.123f,honey);
                d.Cup(t+Vector3.up*.208f,.042f,.127f,.175f+.027f*(j%2),butter);
                d.Cup(t+Vector3.up*(.383f+.027f*(j%2)),.111f,.111f,.004f,stoneCap);
            }
            var q2=P(x-4.6f,f,6.2f);
            SceneProps.Put("modern-gray-sofa",q2,.816f,0,true);
            SchoolDesk(q2+Vector3.forward*1.381f,1.41f,.63f);
        }
        if(room=="보건실"){
            var a=wall+Vector3.back*.164f;
            Frame(a+Vector3.up*2.197f,2.726f,.401f,enamel);
            Word("보건실    |    안정이 필요하면 말씀해 주세요",a+new Vector3(0,2.195f,-.071f),.022f);
            var p=wall+Vector3.back*.69f;
            Cabinet(p,2.796f,chalkWhite);
            for(int j=-1;j<=1;j++){
                var q=p+new Vector3(j*.847f,.901f,0);
                Piece(q,0,.269f,0,.823f,.552f,.411f,satin,.011f);
                Piece(q,0,.268f,-.213f,.756f,.493f,.014f,new Color(.51f,.64f,.656f));
                for(int i=-2;i<=2;i++){
                    var bottle=q+new Vector3(.129f*i,.032f,-.275f);
                    float h=.118f+(i+2)*.015f;
                    d.Cup(bottle,.047f,.047f,h,warmWhite);
                    d.Cup(bottle+Vector3.up*h,.037f,.037f,.03f,j!=0?sea:bookRed);
                    Piece(bottle,0,.073f,-.046f,.052f,.036f,.004f,i%2==0?enamel:steelBlue);
                }
                Piece(q,0,.019f,-.237f,.795f,.032f,.22f,trayEdge);
            }
            var cart=P(x+2.399f,f,10.8f);
            ColorPart("보건실 구급 카트",cart+Vector3.up*.491f,new Vector3(.71f,.672f,.522f),warmWhite,true);
            for(int j=0;j<4;j++){
                Piece(cart,0,.237f+.158f*j,-.269f,.682f,.146f,.033f,satin,.009f);
                Piece(cart,0,.247f+.158f*j,-.302f,.196f,.021f,.017f,steelBlue);
            }
            Piece(cart,0,.836f,0,.752f,.037f,.553f,trayEdge,.014f);
            Piece(cart,0,.983f,0,.394f,.258f,.211f,sea,.017f);
            Piece(cart,0,.99f,-.11f,.131f,.033f,.012f,warmWhite);
            Piece(cart,0,.99f,-.11f,.033f,.131f,.012f,warmWhite);
            foreach(int u in new[]{-1,1})foreach(int v in new[]{-1,1})Piece(cart,u*.283f,.093f,v*.209f,.06f,.149f,.109f,grout,.024f);
            foreach(int i in new[]{0,1,2}){
                var at=P(x-6+i*2.25f-1.09f,f,10.76f);
                foreach(int sg in new[]{-1,1})Piece(at,0,2.975f,sg*1.642f,.032f,.251f,.037f,trayEdge);
                for(int j=0;j<7;j++)Piece(at,0,2.819f,-.62f+j*.298f,.032f,.136f,.038f,satin);
            }
        }
        if(room=="도서실"){
            var p=P(x,f,11.114f);
            Cabinet(p,3.496f,maple);
            Piece(p,0,.943f,0,3.66f,.118f,.893f,honey,.012f);
            Piece(p,0,.558f,-.383f,2.14f,.369f,.044f,enamel,.011f);
            Word("대출    ·    반납",p+new Vector3(0,.561f,-.417f),.034f);
            SceneProps.Put("desktop-computer-monitor",p+new Vector3(.886f,1.007f,0),.493f,180);
            SceneProps.Put("stack-of-books",p+new Vector3(-1.131f,1.007f,.09f),.223f);
            SceneProps.Put("office-desk-chair",p+Vector3.forward*.94f,1,180,true);
            SceneProps.Put("desk-lamp",p+new Vector3(-.474f,1.004f,0),.45f,64);
            var q=wall+new Vector3(0,1.939f,-.09f);
            Frame(q,2.836f,.639f,enamel);Word("은하도서관    |    이달의 책",q+Vector3.back*.064f,.032f);
            foreach(int sign in new[]{-1,1}){
                var desk=P(x+sign*1.824f,f,6.928f);
                SchoolDesk(desk,1.44f,.782f);
                SchoolChair(desk+Vector3.back*.673f);
                SceneProps.Put("stack-of-books",desk+new Vector3(.488f,.77f,.163f),.192f);
                SceneProps.Put("desk-lamp",desk+new Vector3(-.486f,.77f,.13f),.401f,35);
            }
        }
        d.Done(room+" 실내 설비",School.transform);
    }
}
}