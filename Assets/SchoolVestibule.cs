using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void MainVestibule(){
        void Fill(float a,float b,float c,float d,bool roof=false){
            var p=P((a+b)/2,0,-(c+d)/2);
            var plate=B(roof?"중앙 현관 흡음 천장":"중앙 홀 테라조 연결석",
                p+Vector3.up*(roof?3.205f:-.075f),new Vector3(b-a,roof?.13f:.15f,d-c),2,roof?8:9);
            if(roof)plate.GetComponent<Renderer>().sharedMaterial=SchoolMaterials.Get(6);
            else StreetFinish.Wrap(plate,"terrazzo_tiles",2.43f);
        }
        Fill(-6.2f,-1.5f,15,16.5f);
        Fill(1.5f,6.2f,15,16.5f);
        Fill(-6.2f,-5.53f,16.5f,19.1f);
        Fill(1.71f,6.2f,16.5f,19.1f);
        Fill(-6.2f,-1.6f,19.104f,20);
        Fill(1.6f,6.2f,19.1f,20);
        Fill(-6.205f,6.205f,24.25f,43,true);
        Fill(1.709f,6.205f,15.05f,24.25f,true);
        Fill(-6.205f,-5.51f,15.05f,24.25f,true);
        Fill(-1.70f,1.709f,19.09f,24.25f,true);
        var g=new SchoolMillwork(P(0,0,-33));
        var brass=new Color(.788f,.579f,.276f);
        var dark=new Color(.122f,.157f,.164f);
        var white=new Color(.86f,.853f,.796f);
        for(int row=0;row<5;row++){
            float z=-25.77f-row*3.8f;
            foreach(int s in new[]{-1,1}){
                var at=P(s*2.68f,0,z);
                LightingStrip(at+Vector3.up*3.081f,1.23f);
                g.Piece(at,0,3.122f,.39f,3.35f,.029f,.026f,satin);
                g.Piece(at,0,3.122f,-.39f,3.35f,.029f,.026f,satin);
                if(row%2==0){
                    var wash=new GameObject("신발장 상부 간접등").AddComponent<Light>();
                    wash.transform.SetParent(School.transform,true);
                    wash.transform.position=P(s*4.18f,0,z)+Vector3.up*2.56f;
                    wash.range=5.17f;wash.intensity=1.13f;wash.color=new Color(.975f,.979f,1f);
                }
                var cap=P(s*6.103f,0,z);
                g.Piece(cap,0,1.579f,0,.112f,3.095f,.283f,white,.009f);
                g.Piece(cap,-s*.012f,.575f,0,.119f,1.12f,.311f,steelBlue,.008f);
            }
            var lamp=new GameObject("중앙 홀 매입등").AddComponent<Light>();
            lamp.transform.SetParent(School.transform,true);
            lamp.transform.position=P(0,0,z)+Vector3.up*2.37f;
            LightingStrip(P(0,0,z)+Vector3.up*3.081f,1.56f);
            lamp.range=7.65f;lamp.color=new Color(1,.948f,.868f);lamp.intensity=row==4?1.42f:1.11f;
            lamp.renderMode=LightRenderMode.Auto;
        }
        foreach(int s in new[]{-1,1}){
            for(int j=0;j<3;j++){
                var p=P(s*5.974f,0,-27.67f-j*3.8f);
                ColorPart("현관 신발장 몸통",p+Vector3.up*.963f,new Vector3(.35f,1.85f,3.413f),dark,true);
                for(int col=0;col<10;col++)for(int k=0;k<5;k++){
                    float z=(col-4.5f)*.336f;
                    float h=.255f+.356f*k;
                    var paint=k==4?(j==1?sea:steelBlue):((col+j)%3==0?chalkWhite:white);
                    g.Piece(p,-s*.191f,h,z,.029f,.35f,.33f,paint,.005f);
                    g.Piece(p,-s*.214f,h-.073f,z+s*.108f,.024f,.048f,.02f,grout,.005f);
                    g.Piece(p,-s*.211f,h+.089f,z,.012f,.044f,.155f,k==4?chalkWhite:satin);
                    for(int l=0;l<3;l++)g.Piece(p,-s*.207f,h-.04f*l,z-s*.05f,.006f,.009f,.122f,trimMetal);
                }
                g.Piece(p,-s*.018f,1.911f,0,.409f,.048f,3.442f,honey,.008f);
                var tag=p+new Vector3(-s*.213f,2.209f,0);
                g.Piece(tag,s*.118f,0,0,.344f,.265f,1.53f,navy,.011f);
                for(int pin=-1;pin<=1;pin+=2)
                    g.Piece(tag,s*.343f,0,pin*.578f,.212f,.064f,.058f,trimMetal,.004f);
                FacingSign(tag-Vector3.right*s*.065f,(j+1)+"학년   "+(s<0?"1 ~ 5반":"6 ~ 10반"),.022f,s>0?90:-90);
            }
            var bench=P(s*5.28f,0,-39.04f);
            var seat=ColorPart("현관 실내화 교체 의자",bench+Vector3.up*.416f,new Vector3(.452f,.059f,2.81f),dark,true);
            for(int i=-1;i<=1;i++){
                g.Piece(bench,i*.151f,.463f,0,.142f,.039f,2.86f,honey,.009f);
                g.Piece(bench,0,.21f,i*1.2f,.389f,.42f,.081f,steelBlue,.008f);
            }
            var pq=P(s*5.79f,0,-41.56f);
            g.Cup(pq,.211f,.309f,.465f,grout,24);
            g.Cup(pq+Vector3.up*.46f,.325f,.325f,.036f,stoneCap,24);
            SceneProps.Put("potted-pilea-plant",pq+Vector3.up*.484f,.78f);
        }
        var band=P(0,0,-25.87f);
        for(int s=-1;s<=1;s+=2){
            g.Piece(band,s*1.86f,.004f,-6.42f,.048f,.006f,13.42f,brass);
            g.Piece(band,s*1.921f,.004f,-6.42f,.038f,.006f,13.42f,steelBlue);
        }
        g.Done("중앙 현관 신발장과 복도 마감",School.transform);
    }
}
}