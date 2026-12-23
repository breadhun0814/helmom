using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void FacingSign(Vector3 p,string caption,float size,float yaw=0,bool light=true){
        Words(caption,p,size,light);
        School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,yaw,0);
    }
    void CentralSign(int floor){
        var sign=P(0,floor,-17)+Vector3.up*2.55f;
        var g=new SchoolMillwork(sign);
        float mount=floor==3?.74f:.91f;
        foreach(int s in new[]{-1,1}){
            g.Piece(sign,s*.846f,mount*.55f,0,.019f,mount*.89f,.023f,grout);
            g.Piece(sign,s*.846f,mount,0,.085f,.023f,.058f,navy);
        }
        g.Piece(sign,0,0,0,2.112f,.436f,.061f,satin,.011f);
        g.Piece(sign,0,0,0,2.051f,.397f,.074f,navy,.006f);
        FacingSign(sign+Vector3.back*.045f,(floor+1)+"층   |   본관 교실",.041f);
        FacingSign(sign+Vector3.forward*.045f,(floor+1)+"층   |   중앙 계단",.041f,180);
        if(floor==0){
            var exit=P(0,0,-43);
            var mat=new Color(.151f,.182f,.189f);
            g.Piece(exit,0,.013f,1.389f,3.46f,.016f,1.781f,mat);
            for(int j=0;j<32;j++)g.Piece(exit,0,.024f,.556f+.053f*j,3.433f,.009f,.014f,grout);
            g.Piece(exit,0,2.841f,.17f,3.868f,.331f,.315f,steelBlue,.014f);
            g.Piece(exit,0,2.823f,.336f,.988f,.283f,.024f,new Color(.106f,.416f,.29f));
            FacingSign(exit+new Vector3(0,2.823f,.36f),"운동장  ↑",.036f,180);
            for(int i=0;i<8;i++){
                var tile=exit+new Vector3(0,.013f,2.54f+i*.318f);
                g.Piece(tile,0,0,0,.316f,.016f,.314f,honey);
                for(int k=-1;k<=1;k++)g.Piece(tile,k*.083f,.013f,0,.033f,.011f,.248f,new Color(.85f,.633f,.234f),.005f);
            }
            foreach(int s in new[]{-1,1}){
                var post=exit+new Vector3(s*1.96f,0,.145f);
                g.Piece(post,0,1.414f,0,.119f,2.828f,.231f,grout,.009f);
                g.Piece(post,0,.078f,0,.139f,.139f,.257f,satin,.009f);
                g.Piece(post,s*2.346f,.512f,0,4.59f,.95f,.044f,steelBlue);
                g.Piece(post,s*2.346f,1.01f,0,4.59f,.046f,.077f,satin);
                for(int j=0;j<14;j++)g.Piece(post,s*(.145f+.334f*j),.522f,.026f,.009f,.926f,.009f,grout);
                var panel=post+new Vector3(s*1.655f,1.924f,.04f);
                g.Piece(panel,0,0,0,2.358f,1.232f,.089f,trimMetal,.009f);
                g.Piece(panel,0,0,.051f,2.292f,1.184f,.028f,chalkWhite);
                FacingSign(panel+new Vector3(0,.432f,.075f),s<0?"건물 안내":"시설 이용 안내",.036f,180,false);
                string[] list=s<0?new[]{"4F     1반부터 10반","3F     미술실 · 교사 연구실","2F     도서실 · 과학실","1F     교무실 · 보건실"}:new[]{"실외에서는 운동화 착용","체육관은 운동장 동쪽","보행로를 이용하세요","방문객은 교무실로"};
                for(int j=0;j<4;j++){
                    float y=.199f-j*.188f;
                    g.Piece(panel,0,y+.096f,.067f,2.069f,.006f,.005f,sea);
                    FacingSign(panel+new Vector3(0,y,.075f),list[j],.024f,180,false);
                }
            }
        }
        g.Done("중앙 계단 안내대와 현관",School.transform);
    }
    static readonly Color trimMetal=new Color(.318f,.349f,.344f);
    void GymFitout(){
        var court=P(58,0,-33);
        var g=new SchoolMillwork(court);
        var entrance=P(58,0,-21);
        g.Piece(entrance,0,3.486f,.176f,4.806f,.926f,.293f,navy,.028f);
        g.Piece(entrance,0,3.082f,.321f,4.713f,.044f,.027f,honey,.005f);
        FacingSign(entrance+new Vector3(0,3.516f,.346f),"은 하 중 학 교    체 육 관",.092f,180);
        g.Piece(entrance,0,4.236f,.823f,5.225f,.153f,1.716f,trimMetal,.018f);
        g.Piece(entrance,0,2.753f,0,4.378f,.118f,.364f,satin,.01f);
        foreach(int side in new[]{-1,1}){
            g.Piece(entrance,side*2.193f,1.352f,0,.158f,2.705f,.31f,trimMetal,.016f);
            var p=entrance+Vector3.right*side*7.6f;
            var brick=ColorPart("체육관 벽돌",p+new Vector3(0,1.576f,.136f),new Vector3(10.612f,3.149f,.092f),honey);
            StreetFinish.Wrap(brick,"red_bricks_02",2.42f);
            g.Piece(p,0,3.18f,.177f,10.625f,.098f,.145f,satin);
            for(int j=-2;j<=2;j++){
                var pane=p+new Vector3(j*2.097f,4.761f,.116f);
                g.Piece(pane,0,0,0,2.076f,1.983f,.117f,grout,.012f);
                for(int a=-1;a<=1;a++)g.Piece(pane,a*.654f,0,.062f,.601f,1.812f,.027f,steelBlue);
                g.Piece(pane,0,.305f,.078f,2.045f,.052f,.036f,grout);
            }
        }
        for(int i=-2;i<=2;i++){
            var beam=court+new Vector3(0,6.04f,i*4.35f);
            g.Piece(beam,0,0,0,25.623f,.08f,.121f,steelBlue,.008f);
            for(int j=-16;j<16;j++){
                var v=beam+Vector3.right*j*.794f;
                g.Rod(v,v+new Vector3(.397f,.501f,0),.037f,steelBlue);
                g.Rod(v+new Vector3(.397f,.501f,0),v+new Vector3(.794f,0,0),.037f,steelBlue);
            }
        }
        var clock=court+new Vector3(12.61f,4.95f,-4.57f);
        g.Piece(clock,0,0,0,.446f,1.793f,4.86f,trimMetal,.056f);
        g.Piece(clock,-.23f,0,0,.044f,1.694f,4.739f,navy,.009f);
        FacingSign(clock+new Vector3(-.264f,.519f,0),"은하중학교",.068f,90);
        FacingSign(clock+new Vector3(-.264f,-.17f,0),"10 : 00",.098f,90);
        foreach(int s in new[]{-1,1}){
            var score=clock+Vector3.forward*s*1.453f;
            g.Piece(score,-.254f,-.293f,0,.019f,.761f,1.239f,new Color(.042f,.063f,.082f));
            FacingSign(score+new Vector3(-.27f,.29f,0),s>0?"청 팀":"백 팀",.056f,90);
            FacingSign(score+new Vector3(-.27f,-.292f,0),"00",.111f,90);
        }
        g.Done("체육관 철골 트러스와 전광판",School.transform);
    }
}
}