using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    internal readonly System.Collections.Generic.Dictionary<int,string> Cabinets=new System.Collections.Generic.Dictionary<int,string>();
    internal string CoverName(int index)=>Cabinets.TryGetValue(index,out string label)?label:"준비물장 뒤";
    void Cabinet(Vector3 center,string label,Color paint){
        var p=center+Vector3.forward*.405f;
        var steel=new Color(.57f,.61f,.61f);
        var ivory=new Color(.845f,.863f,.837f);
        var casing=B(label,center+Vector3.up*.915f,new Vector3(1.41f/SchoolScale,1.83f,.78f/SchoolScale),3,8);
        casing.GetComponent<Renderer>().sharedMaterial=TexturedMaterial(null,steelBlue);
        if(label=="청소도구함"||label=="개인 사물함"){
            casing.GetComponent<Renderer>().enabled=false;
            CabinetShell(center,paint,label=="개인 사물함");
        }else{
        var trim=new SchoolMillwork(center);
        foreach(int s in new[]{-1,1}){
            var leaf=p+Vector3.right*s*.345f;
            trim.Piece(leaf,0,.935f,0,.682f,1.715f,.048f,paint,.011f);
            foreach(float y in new[]{.18f,1.39f})for(int k=0;k<5;k++){
                trim.Piece(leaf,0,y+k*.036f,.026f,.43f,.012f,.012f,grout);
                trim.Piece(leaf,0,y+k*.036f+.01f,.035f,.44f,.013f,.024f,steel);
            }
            trim.Piece(leaf,-s*.258f,.952f,.033f,.089f,.237f,.022f,grout,.008f);
            trim.Piece(leaf,-s*.258f,.95f,.059f,.026f,.179f,.045f,steel,.007f);
            foreach(float y in new[]{.34f,1.29f})trim.Piece(leaf,.322f*s,y,.032f,.032f,.121f,.029f,steel);
            trim.Piece(leaf,0,1.676f,.03f,.189f,.071f,.016f,ivory);
        }
        trim.Done(label+" 문짝과 환기구",School.transform);
        }
        Plaque(p+Vector3.up*(label=="청소도구함"?1.148f:1.226f)+Vector3.forward*.059f,label,1.08f,true);
        Cabinets[HidePoints.Count]=label;
        HidePoints.Add(p+Vector3.forward*.48f);
    }
    internal int ShelterNear(Vector3 p){
        int index=-1;float nearest=1.57f;
        for(int i=0;i<HidePoints.Count;i++){
            var delta=p-HidePoints[i];
            if(Mathf.Abs(delta.y)>.7f||delta.sqrMagnitude>=nearest*nearest)continue;
            if(Cabinets.ContainsKey(i)&&delta.z<-.26f)continue;
            if(Physics.Linecast(p+Vector3.up*1.12f,HidePoints[i]+Vector3.up*1.12f,1<<8,QueryTriggerInteraction.Ignore))continue;
            nearest=delta.magnitude;index=i;
        }
        return index;
    }
}
public sealed partial class Chapter2 {
    void SetCampusCover(int index){
        schoolHidden=index>=0;schoolHideFixture=schoolHidden?-2-index:-1;
        walkingVelocity=Vector3.zero;
        if(schoolHidden){
            LoseCampusTrail();
            Announce(followWorld.CoverName(index)+" · 위치 전송 차단",1.6f);
        }else schoolGrace=Mathf.Max(schoolGrace,.85f);
    }
    void LoseCampusTrail(){
        lastReportTime=schoolSoundTime=gateTime=0;
        surveillanceSite=followWorld.Yard;
        void BreakOff(CampusBrain b,District.Actor who){
            var at=who.Root.position;
            int floor=Mathf.Clamp(Mathf.RoundToInt(at.y/FollowupWorld.FloorHeight),0,3);
            float dir=at.x<FollowupWorld.SchoolX?1:-1;
            b.seen=FollowupWorld.P(dir*24,floor,0);
            b.path.Clear();b.index=0;b.refresh=b.search=b.detour=0;
        }
        BreakOff(lead,mother);
        for(int i=0;i<visibleShadows;i++)BreakOff(shadows[i],shadows[i].actor);
    }
}
}