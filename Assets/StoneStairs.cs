using System.Collections.Generic;
using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StoneStairs(float x,int floor,float front,int prev,int next){
        const float tread=.30f;
        float sign=front<0?-1:1;
        float turn=-sign*1.94f;
        var a=P(x,floor,front)-Vector3.right*turn*.5f;
        var dir=Vector3.forward*sign;
        float run=12*tread;
        float width=1.9f/SchoolScale;
        var flight=new List<Vector3>{Nodes[prev]};
        var g=new SchoolMillwork(a);
        Vector3 Point(float distance,float height)=>a+dir*distance+Vector3.up*height;
        void Way(float s,float h){
            var p=Point(s,h);int node=N(p);Link(prev,node);prev=node;flight.Add(p);
        }
        void Rail(float u,float v,float y0,float y1){
            foreach(float side in new[]{-1f,1f}){
                var offset=Vector3.right*side*.909f;
                Vector3 p=Point(u,y0)+offset,q=Point(v,y1)+offset;
                var axis=q-p;
                if(side==dir.z){
                    var inside=Vector3.right*side*.014f;
                    g.Rod(p+Vector3.up*.94f-inside,q+Vector3.up*.94f-inside,.026f,satin,16);
                    for(int k=0;k<4;k++){
                        var anchor=Vector3.Lerp(p,q,.09f+k*.27f);
                        g.Rod(anchor+Vector3.up*.94f-inside,anchor+Vector3.up*.84f+inside*8,.016f,grout,10);
                    }
                    continue;
                }
                var bar=ColorPart("난간 충돌대",(p+q)*.5f+Vector3.up*.661f,new Vector3(.046f,.865f,axis.magnitude),navy,true);
                bar.rotation=Quaternion.LookRotation(axis);
                bar.GetComponent<Renderer>().enabled=false;
                for(int j=0;j<4;j++){
                    var lift=Vector3.up*(j==3?1.058f:.163f+j*.31f);
                    g.Rod(p+lift,q+lift,j==3?.026f:.014f,j==3?grout:satin,10);
                }
                var cap=ColorPart("원목 난간",(p+q)*.5f+Vector3.up*1.105f,new Vector3(.084f,.064f,axis.magnitude+.014f),maple);
                cap.rotation=Quaternion.LookRotation(axis);StreetFinish.Wrap(cap,"oak_veneer_02",1.27f);
                int bars=Mathf.CeilToInt((v-u)/.24f);
                for(int k=0;k<=bars;k++){
                    var at=Vector3.Lerp(p,q,k/(float)bars);

                    if(k%5==0||k==bars){
                        g.Piece(at,0,.514f,0,.055f,1.126f,.055f,steelBlue,.006f);
                        g.Piece(at,0,.081f,0,.107f,.094f,.109f,satin,.008f);
                    }else g.Rod(at+Vector3.up*.158f,at+Vector3.up*1.057f,.011f,steelBlue,6);
                }
            }
        }
        Way(-1.188f,0);
        for(int bay=0;bay<2;bay++){
            float u=0,y=1.8f*bay;
            Way(u,y);
            for(int i=0;i<12;i++){
                float top=y+(i+1)*.15f;
                var p=Point(u+(i+.5f)*tread,top);
                var slab=B("석재 계단 디딤판",p-Vector3.up*.114f,new Vector3(width,.228f,tread/SchoolScale),2,9);
                slab.GetComponent<Collider>().enabled=false;
                g.Piece(p,0,-.012f,-dir.z*(tread*.5f+.006f),1.894f,.024f,.019f,grout,.005f);
                g.Piece(p,0,.003f,-dir.z*.105f,1.731f,.006f,.057f,i==0||i==11?honey:trimMetal);
                for(int j=0;j<3;j++)g.Piece(p,0,.007f,-dir.z*(.088f+j*.016f),1.728f,.004f,.006f,navy);
                g.Piece(p,dir.z*.945f,.092f,0,.036f,.184f,tread-.001f,grout);
                if(x< -40){
                    var art=Color.Lerp(new Color(.87f,.42f,.53f),new Color(.98f,.86f,.87f),i/11f);
                    g.Piece(p,0,-.082f,-dir.z*.152f,1.86f,.119f,.004f,art);
                    g.Piece(p,0,-.082f,-dir.z*.155f,.154f,.119f,.003f,honey);
                }
                if(i%2==1)Way(u+(i+1)*tread,top);
            }
            float stop=u+tread*12;
            Rail(u,stop,y,y+1.8f);
            var span=Point(stop,y+1.8f)-Point(u,y);
            var slope=Quaternion.LookRotation(span);
            var walk=B("계단 보행 경사면",(Point(stop,y+1.8f)+Point(u,y))*.5f-slope*Vector3.up*.056f,new Vector3(width,.112f,(span.magnitude+.018f)/SchoolScale),2,9);
            walk.rotation=slope;walk.GetComponent<Renderer>().enabled=false;
            var soffit=B("계단 하부 미장",(Point(stop,y+1.8f)+Point(u,y))*.5f-Vector3.up*.251f,new Vector3(width-.005f,.162f,span.magnitude/SchoolScale),0,8);
            soffit.rotation=Quaternion.LookRotation(span);
            StreetFinish.Wrap(soffit,"white_plaster_02",2.4f);
            if(bay<1){
                Vector3 edge=Point(stop,y+1.8f);
                Vector3 center=edge+dir*.9f+Vector3.right*(turn*.5f);
                B("석재 계단 디딤판",center-Vector3.up*.127f,new Vector3(3.98f/SchoolScale,.254f,1.8f/SchoolScale),2,9);
                Way(stop+.9f,y+1.8f);
                a=edge+Vector3.right*turn-Vector3.up*1.8f;
                Way(.9f,y+1.8f);
                dir=-dir;
            }
        }
        Way(run+1.188f,FloorHeight);Link(prev,next);flight.Add(Nodes[next]);StairFlights.Add(flight);
        g.Done("계단 논슬립과 스테인리스 난간",School.transform);
    }
}
}
