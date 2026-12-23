using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void SlidingTrim(Transform panel,float width,int slide){
        var p=panel.position;
        var g=new SchoolMillwork(p);
        float x=-slide*(width*.5f-.09f)*SchoolScale;
        for(int s=-1;s<=1;s+=2){
            float dz=s*.048f;
            g.Piece(p,x,1.01f,dz,.087f,.317f,.014f,satin,.006f);
            g.Piece(p,x,1.01f,dz*1.146f,.058f,.254f,.008f,navy,.003f);
            g.Piece(p,x-slide*.021f,1.01f,dz*1.247f,.009f,.238f,.007f,trimMetal,.003f);
            for(int t=-1;t<=1;t+=2){
                g.Piece(p,x,1.01f+t*.139f,dz*1.19f,.009f,.009f,.007f,grout,.002f);
                g.Piece(p,0,1.53f+t*.409f,s*.036f,(width-.388f)*SchoolScale,.011f,.004f,grout);
                g.Piece(p,t*(width*.5f-.209f)*SchoolScale,1.53f,s*.036f,.013f,.812f,.004f,trimMetal);
            }
            int rivets=width>1.5f?6:4;
            for(int i=0;i<=rivets;i++){
                float u=(width-.125f)*SchoolScale*(i/(float)rivets-.5f);
                g.Piece(p,u,.099f,s*.057f,.009f,.009f,.003f,satin);
            }
            g.Piece(p,slide*(width*.5f-.031f)*SchoolScale,1.109f,s*.042f,.019f,2.113f,.004f,trimMetal);
        }
        g.Done("매립 손잡이 테두리와 창호 부속",panel);
        var rail=new SchoolMillwork(p);
        float span=width*SchoolScale;
        rail.Piece(p,slide*span*.5f,2.322f,0,2*span+.07f,.039f,.175f,satin,.005f);
        rail.Piece(p,slide*span*.5f,2.29f,-.057f,2*span,.026f,.009f,grout);
        for(int t=-1;t<=1;t+=2){
            rail.Piece(p,t*span*.5f,1.127f,.106f,.064f,2.25f,.043f,steelBlue,.004f);
            rail.Piece(p,t*span*.5f,1.127f,.095f,.04f,2.25f,.084f,trimMetal,.004f);
        }
        rail.Piece(p,0,.012f,.081f,span,.013f,.245f,satin,.005f);
        rail.Piece(p,0,.019f,.041f,span,.005f,.018f,grout);
        rail.Piece(p,0,.019f,.125f,span,.005f,.014f,trimMetal);
        rail.Done("교실 바닥 홈과 문설주",School.transform);
    }
    void DepartmentPlaque(string title,Vector3 at,int floor){
        var trim=new SchoolMillwork(at);
        float width=title.Length>4?1.56f:1.26f;
        trim.Piece(at,0,0,0,width,.362f,.069f,trimMetal,.008f);
        trim.Piece(at,0,0,-.04f,width-.035f,.336f,.017f,navy,.007f);
        trim.Piece(at,-width*.5f+.049f,0,-.051f,.041f,.329f,.008f,floor==0?sea:floor==1?honey:berry);
        FacingSign(at+new Vector3(.027f,0,-.054f),title,.041f);
        trim.Done(title+" 실명판",School.transform);
    }
}
}