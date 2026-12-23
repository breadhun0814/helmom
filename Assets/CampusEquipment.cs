using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void LabSink(int f,float x){
        var p=P(x,f,12);
        var detail=new SchoolMillwork(p);
        var basePanel=ColorPart("실험실 싱크대 하부장",p+new Vector3(0,.443f,-.231f),new Vector3(1.52f,.842f,.779f),sea,true);
        detail.Piece(p,0,.874f,-.231f,1.605f,.073f,.871f,navy,.018f);
        detail.Piece(p,0,.912f,-.244f,.839f,.024f,.455f,satin,.01f);
        detail.Piece(p,0,.926f,-.243f,.776f,.006f,.415f,grout);
        detail.Piece(p,0,1.169f,-.106f,.058f,.059f,.253f,satin,.018f);
        detail.Cup(p+new Vector3(0,1.11f,-.203f),.027f,.027f,.059f,satin);
        foreach(int side in new[]{-1,1}){
            detail.Piece(p,side*.369f,.461f,-.636f,.726f,.768f,.034f,chalkWhite,.013f);
            detail.Piece(p,side*.089f,.673f,-.67f,.027f,.166f,.044f,steelBlue,.006f);
            detail.Cup(p+new Vector3(.179f*side,.906f,0),.037f,.036f,.076f,satin);
            detail.Piece(p,side*.179f,.991f,0,.094f,.023f,.044f,side<0?berry:sea,.009f);
        }
        for(int k=0;k<3;k++){
            var at=p+new Vector3(.55f,.914f,-.442f+k*.155f);
            detail.Cup(at,.053f,.057f,.176f,k%2==1?satin:warmWhite);
            detail.Cup(at+Vector3.up*.176f,.035f,.029f,.042f,k>0?enamel:berry);
        }
        detail.Done("실험 세척대 수전과 세척병",School.transform);
    }
    void ComputerStand(int f,float x){
        var p=P(x,f,11);
        SchoolDesk(p,1.17f,.736f);
        var stand=new SchoolMillwork(p);
        stand.Piece(p,0,.783f,0,.246f,.027f,.232f,navy,.009f);
        stand.Piece(p,0,.912f,0,.058f,.235f,.046f,steelBlue,.009f);
        stand.Piece(p,0,1.101f,.02f,.697f,.469f,.054f,navy,.009f);
        stand.Piece(p,0,.791f,-.236f,.398f,.033f,.138f,grout,.007f);
        stand.Piece(p,.296f,.798f,-.218f,.06f,.041f,.096f,navy,.013f);
        stand.Piece(p,.435f,1.011f,.051f,.201f,.475f,.467f,grout,.017f);
        for(int j=0;j<8;j++)stand.Piece(p,.435f,.842f+j*.023f,-.186f,.153f,.011f,.012f,navy);
        stand.Piece(p,.44f,1.167f,-.182f,.107f,.039f,.016f,sea,.005f);
        stand.Done("컴퓨터실 교사용 워크스테이션",School.transform);
    }
}
}