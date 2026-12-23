using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class Wayfinding {
 static readonly Color metal=new Color(.16f,.194f,.205f),ivory=new Color(.964f,.949f,.861f),
    bronze=new Color(.828f,.612f,.347f),sage=new Color(.533f,.736f,.553f);
 internal static void Gate(string name,string caption,Vector3 center,float width,float thickness,bool park){
    var paint=park?new Color(.076f,.237f,.185f):new Color(.108f,.175f,.237f);
    var trim=park?sage:bronze;
    var box=Box("문주 기반 패널",center,new Vector3(width,.587f,thickness),metal,ObstacleLayer);
    StreetFinish.Wrap(box,park?"oak_veneer_02":"concrete_tiles_02",1.89f);
    var m=new SchoolMillwork(center);
    m.Piece(center,0,.312f,0,width+.114f,.046f,thickness+.157f,metal,.007f);
    foreach(int face in new[]{-1,1}){
        Vector3 o=center+Vector3.forward*face*(thickness*.5f+.026f);
        Vector3 P(float dx,float dy,float depth)=>o+new Vector3(-face*dx,dy,face*depth);
        m.Piece(o,0,0,0,width-.142f,.528f,.061f,paint,.008f);
        foreach(int k in new[]{-1,1}){
            m.Piece(P(0,k*.235f,.034f),0,0,0,width-.236f,.009f,.009f,trim);
            for(int j=-1;j<=1;j+=2)
                m.Rod(P(k*(width*.5f-.162f),j*.173f,.032f),P(k*(width*.5f-.162f),j*.173f,.052f),.016f,metal,10);
        }
        float badge=-(width*.5f-.527f);
        if(park){
            for(int i=-2;i<=2;i++){
                float bx=badge+i*.058f;
                m.Piece(P(bx,.069f-.022f*Mathf.Abs(i),.051f),0,0,0,.054f,.177f-.04f*Mathf.Abs(i),.023f,i%2==0?sage:ivory,.007f);
            }
            m.Rod(P(badge,-.156f,.066f),P(badge,.063f,.066f),.016f,bronze);
            m.Rod(P(badge-.155f,-.152f,.071f),P(badge+.155f,-.152f,.071f),.012f,ivory);
        }else for(int i=-1;i<=1;i++){
            float h=i==0?.318f:i<0?.22f:.264f;
            m.Piece(P(badge+i*.106f,-.159f+.5f*h,.052f),0,0,0,.084f,h,.038f,i==0?ivory:bronze,.005f);
        }
        m.Piece(P(badge+.353f,0,.042f),0,0,0,.012f,.321f,.016f,trim);
        StreetRepair.Letter(name,P(.171f,.057f,.062f),width-1.61f,.238f,ivory,face>0);
        StreetRepair.Letter(caption,P(.171f,-.138f,.062f),width-1.64f,.086f,trim,face>0);
    }
    m.Done(name+" · 금속 테두리와 체결부",BuildParent);
 }
 internal static void Alley(){
    var o=new Vector3(5.62f,1.414f,4.72f);
    var m=new SchoolMillwork(o);
    m.Piece(o,0,0,0,.934f,.463f,.099f,metal,.012f);
    foreach(int s in new[]{-1,1}){
        var p=o+Vector3.forward*s*.058f;
        m.Piece(p,0,0,0,.893f,.422f,.028f,new Color(.057f,.266f,.224f),.008f);
        StreetRepair.Letter(s<0?"놀이터  ↘":"생활로  ↑",p+new Vector3(0,.044f,s*.019f),.695f,.148f,ivory,s>0);
        StreetRepair.Letter(s<0?"PLAYGROUND":"EUNHA  ROAD",p+new Vector3(0,-.094f,s*.019f),.594f,.056f,sage,s>0);
    }
    m.Piece(o,0,-1.365f,0,.146f,.097f,.146f,metal,.008f);
    m.Done("계단 안내판",BuildParent);
 }
 internal static void Route(float z,string left,string right){
    Vector3 o=new Vector3(0,1.527f,z);
    var center=o;
    var m=new SchoolMillwork(o);
    var blue=new Color(.071f,.229f,.31f);
    foreach(int s in new[]{-1,1}){
        o=center+Vector3.right*(s*2.492f);
        var p=center+new Vector3(s*2.47f,0,0);
        var crossbar=new GameObject("생활로 표지판 상부"){layer=ObstacleLayer};
        crossbar.transform.position=o+Vector3.right*(s*1.191f);
        crossbar.AddComponent<BoxCollider>().size=new Vector3(2.378f,.493f,.134f);
        m.Rod(p+Vector3.down*2.884f,p+Vector3.up*.253f,.067f,metal,14);
        Box("생활로 지주 받침",p+Vector3.down*2.716f,new Vector3(.255f,.36f,.255f),metal,8);
        m.Piece(o,s*1.191f,0,0,2.354f,.492f,.092f,blue,.013f);
        for(int f=-1;f<=1;f+=2){
            float d=f*.062f;
            for(int k=-1;k<=1;k+=2){
                m.Piece(o,s*1.191f,k*.21f,d,2.281f,.013f,.013f,ivory);
                m.Rod(o+new Vector3(s*2.16f,0,d),o+new Vector3(s*2.04f,k*.106f,d),.021f,ivory);
            }
            m.Rod(o+new Vector3(s*2.155f,0,d),o+new Vector3(s*1.866f,0,d),.021f,ivory);
            StreetRepair.Letter(s<0?left:right,o+new Vector3(s*.985f,0,d),1.48f,.206f,ivory,f>0);
        }
        m.Piece(o,s*.029f,0,.001f,.23f,.316f,.077f,metal);
    }
    m.Done("은하로 양방향 이정표",BuildParent);
 }
}
}