using UnityEngine;
namespace Sightline {
 internal sealed partial class SchoolMillwork {
    // Front lip, pan, lumbar curve and rounded shoulder of the moulded shell.
    static readonly Vector3[] profile={
        new Vector3(.181f,.385f,.222f),new Vector3(.213f,.431f,.208f),
        new Vector3(.224f,.432f,.144f),new Vector3(.225f,.408f,-.108f),
        new Vector3(.217f,.428f,-.164f),new Vector3(.211f,.494f,-.192f),
        new Vector3(.215f,.71f,-.227f),new Vector3(.204f,.783f,-.242f),
        new Vector3(.174f,.817f,-.248f)};
    internal void Shell(Vector3 p,Color color){
        var dye=Ink(color);var rim=Ink(color*.77f);
        Vector3 Point(int i,int j,int layer){
            var s=profile[i];float u=j/3f;
            float a=Mathf.Clamp01((i-3)/2f);
            return p+new Vector3(s.x*u,s.y+(.031f*u*u-.023f*layer)*(1-a)-(i==8?.018f*u*u:0),
                s.z+(.048f*u*u-.023f*layer)*a);
        }
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 dir,Vector2 tex){
            var norm=Vector3.Cross(b-a,c-a).normalized;
            Face(a,b,c,d,Vector3.Dot(norm,dir)<0?-norm:norm,tex);
        }
        for(int i=0;i<profile.Length-1;i++)for(int j=-3;j<3;j++){
            var a=Point(i,j,0);var b=Point(i,j+1,0);var c=Point(i+1,j+1,0);var d=Point(i+1,j,0);
            var e=Point(i,j,1);var f=Point(i,j+1,1);var g=Point(i+1,j+1,1);var h=Point(i+1,j,1);
            var dir=Vector3.up+Vector3.forward;
            Quad(a,b,c,d,dir,dye);Quad(e,f,g,h,-dir,rim);
            if(i==0)Quad(a,b,f,e,Vector3.down,rim);
            if(i==profile.Length-2)Quad(c,d,h,g,Vector3.up,dye);
            if(j==-3)Quad(a,d,h,e,Vector3.left,rim);
            if(j==2)Quad(b,c,g,f,Vector3.right,rim);
        }
    }
 }
 internal sealed partial class FollowupWorld {
    void Seating(Vector3 center,float yaw,bool gym){
        var m=new SchoolMillwork(Vector3.zero);
        var frame=new Color(.115f,.155f,.19f);var zinc=new Color(.63f,.69f,.7f);
        var deck=gym?new Color(.61f,.368f,.2f):new Color(.46f,.49f,.51f);
        var highlight=new Color(1,.68f,.13f);
        var main=gym?new Color(.02f,.55f,.56f):new Color(.045f,.33f,.81f);
        var alt=gym?new Color(.98f,.32f,.075f):new Color(.085f,.66f,.95f);
        for(int row=0;row<4;row++){
            var p=new Vector3(0,.155f+row*.33f,1.2f-row*.8f);
            m.Piece(p,0,-.048f,0,6.36f,.095f,.795f,deck,.009f);
            m.Piece(p,0,-.058f,.4f,6.36f,.102f,.017f,frame);
            m.Piece(p,0,.004f,.351f,6.32f,.007f,.041f,zinc);
            foreach(int s in new[]{-1,1})m.Piece(p,s*1.79f,.28f,0,2.51f,.088f,.106f,frame);
            for(int side=-1;side<=1;side+=2){
                for(int j=0;j<5;j++){
                    var seat=p+Vector3.right*(side*(.75f+j*.523f));
                    m.Shell(seat,j==0? (gym?alt:highlight):(row%2==0?main:(gym?main:alt)));
                    m.Piece(seat,0,.35f,0,.071f,.067f,.324f,zinc);
                    if(j%2==0){
                        m.Piece(seat,0,.12f,0,.067f,.24f,.087f,frame);
                        m.Piece(seat,0,.014f,0,.16f,.028f,.22f,zinc);
                        m.Piece(seat,0,-p.y*.5f-.046f,0,.075f,p.y-.095f,.075f,frame);
                    }
                }
                var rail=p+new Vector3(side*3.11f,0,.29f);
                m.Rod(rail,rail+Vector3.up*.94f,.027f,zinc);
                if(row<3)m.Rod(rail+Vector3.up*.94f,rail+new Vector3(0,1.27f,-.8f),.034f,zinc);
            }
            if(row>0)m.Piece(p,0,-.213f,.565f,.91f,.094f,.33f,deck);
            m.Piece(p,0,.009f,.345f,.91f,.007f,.063f,highlight);
        }
        for(int i=-5;i<=5;i++)m.Piece(Vector3.zero,i*.622f,1.61f,-1.554f,.04f,.94f,.042f,zinc);
        for(int i=0;i<3;i++)m.Piece(Vector3.zero,0,1.43f+i*.33f,-1.554f,6.28f,.04f,.051f,zinc);
        m.Done(gym?"체육관 청록 관람석":"운동장 청색 관람석",School.transform);
        var stand=School.transform.GetChild(School.transform.childCount-1);
        stand.position=center;stand.rotation=Quaternion.Euler(0,yaw,0);
        var block=ColorPart("관람석 구조물",center+Vector3.up*1.025f,new Vector3(6.36f,2.05f,3.2f),frame,true);
        block.rotation=stand.rotation;block.GetComponent<Renderer>().enabled=false;
    }
 }
}