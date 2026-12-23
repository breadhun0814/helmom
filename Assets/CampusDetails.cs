using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    static readonly Color enamel=new Color(.04f,.23f,.21f),steelBlue=new Color(.24f,.31f,.34f),
        warmWhite=new Color(.94f,.93f,.86f),maple=new Color(.53f,.34f,.21f);
    void Plaque(Vector3 p,string title,float width,bool reverse=false){
        ColorPart("학교 안내판",p,new Vector3(width,.38f,.062f),enamel);
        Words(title,p+Vector3.forward*(reverse?.042f:-.042f),.038f,true);
        if(reverse)School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
    }
    void SideEntrances(){
        foreach(int s in new[]{-1,1}){
            foreach(var span in new[]{(9.5f,13f),(33.5f,19f)})
                B("현관 옆 창 하부",P(s*span.Item1,0,-14)+Vector3.up*.55f,new Vector3(span.Item2,1.1f,.18f));
            float x=s*20;
            foreach(int d in new[]{-1,1}){
                B("현관 양옆 벽체",P(x+d*2.77f,0,-14)+Vector3.up*1.47f,new Vector3(2.46f,2.94f,.21f));
                var jamb=P(x+d*1.55f,0,-14)+Vector3.up*1.22f;
                ColorPart("현관 스테인리스 문설주",jamb,new Vector3(.126f,2.45f,.28f),steelBlue,true);
                var glass=P(x+d*1.51f,0,-14.78f)+Vector3.up*1.17f;
                var t=ColorPart("열어 둔 현관 강화유리",glass,new Vector3(.05f,2.32f,1.51f),warmWhite,true);
                t.GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
                foreach(float y in new[]{.11f,1f,2.27f})
                    ColorPart("현관문 가로틀",glass+Vector3.up*(y-1.17f),new Vector3(.09f,.076f,1.55f),steelBlue);
                ColorPart("현관 손잡이",glass+new Vector3(-d*.109f,0,-.54f),new Vector3(.039f,.61f,.043f),steelBlue);
            }
            B("현관 상부 인방",P(x,0,-14)+Vector3.up*2.68f,new Vector3(3.1f,.54f,.26f));
            Plaque(P(x,0,-13.82f)+Vector3.up*2.66f,"운동장   ↓   EXIT",2.4f,true);
            Plaque(P(x,0,-14.19f)+Vector3.up*2.66f,s<0?"서관   출입구":"동관   출입구",2.4f);

            ColorPart("현관 발매트",P(x,0,-12.99f)+Vector3.up*.012f,new Vector3(3.25f,.022f,1.36f),steelBlue);
            ColorPart("비 가림 지붕",P(x,0,-15.48f)+Vector3.up*3.09f,new Vector3(6.44f,.15f,3.55f),steelBlue);
            SceneProps.Put("potted-pilea-plant",P(x+2.53f,0,-13.16f),.92f);
        }
    }
    void ConnectYard(int[,] halls,int yard){
        foreach(int s in new[]{-1,1}){
            int hall=N(P(s*20,0,0));Link(hall,halls[0,5+s*2]);Link(hall,halls[0,5+s*3]);
            foreach(int z in new[]{-11,-16,-22,-37,-51}){
                int next=N(P(s*20,0,z));Link(hall,next);hall=next;
            }
            Link(hall,yard);
        }
        int gym=N(P(58,0,-30)),front=N(P(58,0,-20)),edge=N(P(43,0,-21));
        Link(gym,front);Link(front,edge);Link(edge,yard);
        B("체육관 진입 보도",P(57.25f,0,-19.5f)+Vector3.down*.09f,new Vector3(6.5f,.18f,1),2,9);
        B("체육관 연결 보도",P(55.25f,0,-20.5f)+Vector3.down*.09f,new Vector3(10.5f,.18f,1),2,9);
    }
    void WashroomDetails(int f,float x,float z,float width){
        int sign=z>0?1:-1;
        Vector3 A(float dx,float h,float dz)=>P(x+dx,f,z+sign*dz)+Vector3.up*h;
        var fit=new SchoolMillwork(P(x,f,z));
        for(int j=0;j<3;j++){
            var shelf=A(width*.5f-.195f,1.49f,-2.5f+j*1.65f);
            fit.Piece(shelf,-.09f,-.294f,0,.18f,.033f,1.16f,steelBlue,.006f);
            fit.Piece(shelf,-.177f,-.277f,0,.012f,.022f,1.16f,satin,.003f);
            for(int edge=-1;edge<=1;edge+=2)
                fit.Piece(shelf,-.036f,-.338f,.377f*edge,.082f,.08f,.029f,satin,.006f);
        }
        var rear=A(0,0,4.55f);
        fit.Piece(rear,0,.093f,0,width*SchoolScale-.351f,.149f,.051f,steelBlue);
        fit.Piece(rear,0,1.986f,0,width*SchoolScale-.355f,.087f,.031f,sea);
        for(int n=0;n<2;n++){
            var vent=A((n==0?-1:1)*width*.302f,3.052f,2.171f);
            fit.Piece(vent,0,0,0,.629f,.043f,.639f,satin,.007f);
            fit.Piece(vent,0,-.024f,0,.566f,.022f,.576f,grout);
            for(int k=-6;k<=6;k++)fit.Piece(vent,0,-.04f,k*.042f,.552f,.023f,.019f,chalkWhite);
        }
        fit.Done("세면대 선반과 환풍구",School.transform);
        SceneProps.Put("wheeled-trash-bin",A(width*.34f,0,3.52f),.87f);
    }
    void CampusDetails(){
        SchoolCorridorTrim();
        var landing=B("중앙 계단 현관 석재 바닥",P(0,0,-31.5f)+Vector3.down*.075f,new Vector3(12.45f,.15f,23f),2,9);
        StreetFinish.Wrap(landing,"terrazzo_tiles",2.43f);
        foreach(int s in new[]{-1,1}){
            B("현관 옆 보도",P(s*3.9f,0,-14.5f)+Vector3.down*.085f,new Vector3(4.8f,.17f,1),2,9);
            var path=B("교사 앞 보도",P(s*30.15f,0,-17)+Vector3.down*.085f,new Vector3(47.7f,.17f,6),2,9);
            StreetFinish.Wrap(path,"concrete_tiles_02",1.84f);
            for(int f=0;f<4;f++){
                var tile=B("계단실 벽 타일",P(s*6.18f,f,-29)+Vector3.up*.58f,new Vector3(.065f,1.16f,27.8f),2,0);
                StreetFinish.Wrap(tile,"concrete_tiles_02",1.4f);
                ColorPart("계단실 띠",P(s*6.15f,f,-29)+Vector3.up*1.17f,new Vector3(.058f,.073f,27.8f),enamel);
            }
        }
        for(int f=0;f<4;f++){
            Plaque(P(0,f,-12.949f)+Vector3.up*2.559f,f==0?"중앙 계단   ·   운동장":"중앙 계단   /   "+(f+1)+"층",3.11f,true);
            foreach(int s in new[]{-1,1}){
                var at=P(s*3.64f,f,-13.78f);
                ColorPart("층별 안내판",at+Vector3.up*1.61f,new Vector3(1.88f,1.32f,.079f),enamel);
                Words((f+1)+" F    은하중학교\n\n"+new[]{"교무실   ·   보건실","과학실   ·   도서실","미술실   ·   연구실","1반   ~   10반"}[f]+"\n\n화장실     동쪽 →",at+new Vector3(0,1.59f,.052f),.028f,true);
                School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
                SceneProps.Put("fire-extinguisher",at+Vector3.forward*.4f,.57f);
                foreach(int j in new[]{0,1,2}){
                    float x=s*(4.82f+13*j);
                    if(f==3&&x>22)continue;
                    var p=P(x,f,-5.91f);
                    var top=ColorPart("복도 열람대",p+Vector3.up*.76f,new Vector3(2.82f,.062f,.81f),maple,true);
                    StreetFinish.Wrap(top,"concrete_tiles_02",1.7f);
                    foreach(int end in new[]{-1,1})ColorPart("열람대 측판",p+new Vector3(end*1.24f,.37f,0),new Vector3(.078f,.74f,.72f),steelBlue,true);
                    SceneProps.Put("stack-of-books",p+new Vector3(.77f,.798f,0),.194f);
                    if(j==0)SceneProps.Put("school-backpack",p+new Vector3(-.85f,.797f,0),.41f);
                    else SceneProps.Put("potted-pilea-plant",p+new Vector3(-.85f,.797f,0),.35f);
                    SchoolBench(p+Vector3.back*1.18f);
                }
            }
        }
        MainVestibule();
        foreach(int s in new[]{-1,1}){
            ColorPart("중앙 출구 알루미늄 문설주",P(s*1.71f,0,-43)+Vector3.up*1.15f,new Vector3(.09f,2.31f,.36f),steelBlue);
            var start=P(s*1.69f,0,-43.84f)+Vector3.up*1.12f;
            ColorPart("중앙 출구 강화유리",start,new Vector3(.036f,2.21f,1.81f),steelBlue,true).GetComponent<Renderer>().sharedMaterial=EntranceDetails.Glass;
            foreach(float h in new[]{.12f,.89f,2.2f})ColorPart("중앙 출구 금속틀",start+Vector3.up*(h-1.12f),new Vector3(.087f,.08f,1.84f),steelBlue);
        }
    }
}
}
