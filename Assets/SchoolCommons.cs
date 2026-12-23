using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void DrinkingBay(int f,int side,Color tone){
        var p=P(side*10.36f,f,-8.72f);
        var fit=new SchoolMillwork(p);
        var light=new Color(.829f,.812f,.749f);
        float w=4.22f;
        var core=ColorPart("급수대 설비 가림벽",p+Vector3.up*1.494f,new Vector3(w,2.988f,.109f),light,true);
        core.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(2);
        for(int edge=-1;edge<=1;edge+=2){
            fit.Piece(p,edge*2.103f,1.578f,0,.078f,2.928f,.196f,honey,.006f);
            fit.Piece(p,edge*2.103f,.063f,0,.086f,.126f,.21f,steelBlue,.004f);
        }
        fit.Piece(p,0,3.02f,0,w,.092f,.192f,steelBlue,.007f);
        fit.Piece(p,0,1.279f,.066f,4.124f,2.42f,.02f,tone);
        for(int i=-15;i<=15;i++)
            fit.Piece(p,i*.131f,1.294f,.088f,.023f,2.396f,.027f,i%4==0?satin:stoneCap,.003f);
        fit.Piece(p,0,2.397f,.109f,4.137f,.307f,.068f,navy,.008f);
        FacingSign(p+new Vector3(0,2.397f,.153f), (f+1)+"F     물 마시는 곳     ·     음료 자판기",.029f,180);
        fit.Piece(p,0,.084f,-.072f,4.14f,.144f,.055f,steelBlue);
        fit.Piece(p,0,1.543f,-.079f,3.738f,1.366f,.056f,honey,.008f);
        fit.Piece(p,0,1.541f,-.112f,3.657f,1.282f,.022f,tone);
        string[] titles=side<0?new[]{"오늘의 급식","도서실 소식","진로 체험","고입 상담"}:
             new[]{"보건 소식","과학 동아리","학생 작품전","학급 일정"};
        FacingSign(p+new Vector3(0,2.009f,-.137f),titles[f],.032f);
        for(int i=0;i<5;i++){
            var note=p+new Vector3((i-2)*.66f,1.417f+(i%2)*.039f,-.137f);
            fit.Piece(note,0,0,0,.517f,.732f,.008f,i==2?paperIvory:chalkWhite);
            fit.Piece(note,0,.265f,-.008f,.441f,.059f,.009f,i%2==0?steelBlue:sea);
            for(int j=0;j<6;j++){
                float len=.31f+.016f*((3*j+f+i)%7);
                fit.Piece(note,-.203f+len*.5f,.141f-j*.054f,-.008f,len,.009f,.008f,grout);
            }
            fit.Piece(note,0,-.247f,-.007f,.421f,.072f,.008f,Binding(f+i));
            fit.Rod(note+Vector3.up*.338f,note+new Vector3(0,.338f,-.016f),.017f,berry);
        }
        fit.Done("학년별 음수대와 게시판",School.transform);
    }
}
}