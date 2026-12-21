using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
 static readonly Color navy=new Color(.092f,.16f,.19f),chalkWhite=new Color(.88f,.89f,.84f),
     sea=new Color(.35f,.55f,.51f),honey=new Color(.72f,.56f,.325f),berry=new Color(.52f,.18f,.136f);
 Transform ColorPart(string name,Vector3 p,Vector3 size,Color tint,bool solid=false){
    return Box(name,p,size,tint,solid?8:0);
 }
 void Notice(string title,Vector3 p,float width=1.85f){
    ColorPart("학교 실내 안내",p,new Vector3(width,.38f,.045f),navy);
    Words(title,p+Vector3.back*.03f,.025f,true);
 }
 void Monitor(Vector3 p,int id){
    ColorPart("받침",p+Vector3.up*.786f,new Vector3(.27f,.025f,.19f),navy);
    ColorPart("모니터 스탠드",p+Vector3.up*.95f,new Vector3(.046f,.286f,.046f),navy);
    ColorPart("모니터",p+Vector3.up*1.123f,new Vector3(.56f,.355f,.044f),navy);
    var screen=ColorPart("화면",p+new Vector3(0,1.123f,-.025f),new Vector3(.528f,.315f,.007f),id%3==0?sea:new Color(.159f,.269f,.365f));
    if(id%2==0){
        ColorPart("프로그램 창",screen.position+new Vector3(-.031f,0,-.006f),new Vector3(.332f,.218f,.005f),chalkWhite);
        for(int i=0;i<4;i++)ColorPart("학사 기록",screen.position+new Vector3(-.06f,.062f-.038f*i,-.01f),new Vector3(.206f,.011f,.003f),sea);
    }
    ColorPart("키보드",p+new Vector3(-.024f,.792f,-.376f),new Vector3(.427f,.034f,.136f),navy);
    Shape("마우스",PrimitiveType.Sphere,p+new Vector3(.29f,.802f,-.366f),new Vector3(.062f,.044f,.088f),navy);
 }
 void WorkDesk(Vector3 p,int id){
    SchoolDesk(p,1.46f,.776f);
    Monitor(p+Vector3.forward*.161f,id);
    var bin=p+new Vector3(-.676f,.362f,0);
    ColorPart("개인 서랍장",bin,new Vector3(.386f,.669f,.64f),chalkWhite,true);
    for(int i=0;i<3;i++){
        var q=bin+new Vector3(0,.21f*(i-1),-.326f);
        ColorPart("서랍",q,new Vector3(.362f,.197f,.015f),new Color(.69f,.727f,.709f));
        ColorPart("서랍 당김 손잡이",q+new Vector3(0,.048f,-.015f),new Vector3(.146f,.021f,.027f),navy);
    }
    for(int n=0;n<4;n++)ColorPart("과목별 결재 서류",p+new Vector3(-.59f,.787f+n*.034f,-.121f),new Vector3(.239f,.033f,.32f),n==3?sea:chalkWhite).rotation=Quaternion.Euler(0,n*3,0);
    ColorPart("낮은 파티션",p+new Vector3(0,.826f,.464f),new Vector3(1.78f,.91f,.049f),id%2==0?sea:navy);
    SceneProps.Put("office-desk-chair",p+new Vector3(.102f,0,-.872f),1.063f,id*8-12,true);
 }
 void Faculty(int floor,float x,string name){
    bool principal=name=="교장실";
    if(!principal){
        for(int side=-1;side<=1;side+=2)for(int i=0;i<2;i++){
            WorkDesk(P(x+side*(2.05f+1.87f*i),floor,6.82f),i);
            WorkDesk(P(x+side*(2.05f+1.87f*i),floor,10.39f),i+2);
        }
        SceneProps.Put("office-photocopier",P(x-6.32f,floor,8.82f),1.213f,90,true);
        SceneProps.Put("office-water-cooler",P(x+6.82f,floor,12.53f),1.12f,180,true);
        foreach(int side in new[]{-1,1})NeighborhoodBlocks.Bookcase(P(x+side*4,floor,12.77f).x,12.77f*SchoolScale,floor*FloorHeight);
        if(floor==0){
            ColorPart("휴대폰 보관함",Locker+Vector3.up*.911f,new Vector3(1.41f,1.82f,.583f),navy,true);
            for(int a=0;a<4;a++)for(int i=0;i<8;i++){
                Vector3 p=Locker+new Vector3((a-1.5f)*.331f,.18f+i*.202f,-.301f);
                ColorPart("번호 잠금 칸",p,new Vector3(.317f,.186f,.031f),i==4&&a==1?sea:chalkWhite);
                ColorPart("보관함 잠금 장치",p+new Vector3(.112f,0,-.022f),new Vector3(.048f,.05f,.018f),navy);
                Words((i*4+a+1).ToString("00"),p+new Vector3(-.061f,0,-.023f),.013f);
            }
            Notice("학생 휴대폰 보관함",Locker+new Vector3(0,2.075f,-.27f),2.07f);
        }
    }else{
        WorkDesk(P(x-3.4f,floor,10.65f),1);
        NeighborhoodBlocks.Bookcase(P(x-3.4f,floor,12.81f).x,12.81f*SchoolScale,floor*FloorHeight);
        var conference=P(x+3.67f,floor,8.96f);
        SchoolDesk(conference,3,.91f);
        for(int i=-1;i<=1;i++)foreach(int side in new[]{-1,1})
            SceneProps.Put("office-desk-chair",conference+new Vector3(i*1.16f,0,side*.971f),1.07f,side>0?180:0,true);
        SceneProps.Put("potted-pilea-plant",conference+Vector3.up*.783f,.366f);
    }
    Notice("은하중학교   ·   "+name,P(x,floor,13.7f)+Vector3.up*2.023f,3.4f);
 }
 void Ward(int f,float x){
    for(int i=0;i<3;i++){
        float dx=x-6+i*2.25f;
        SceneProps.Put("adjustable-hospital-bed",P(dx,f,10.84f),1.156f,180,true);
        var rail=P(dx-1.09f,f,10.76f);
        ColorPart("코튼 커튼 레일",rail+Vector3.up*2.879f,new Vector3(.073f,.087f,3.54f),chalkWhite);
        for(int j=0;j<13;j++)ColorPart("보건실 칸막이 커튼",rail+new Vector3((j%2)*.05f,1.652f,-.62f+j*.149f),new Vector3(.056f,2.27f,.15f),j%2==0?sea:new Color(.49f,.66f,.65f),true);
    }
    WorkDesk(P(x+3.35f,f,7.1f),1);
    NeighborhoodBlocks.PharmacyShelf(P(x+4.62f,f,12.71f).x,12.71f*SchoolScale,f*FloorHeight);
    Notice("보건실    ·    안정실",P(x,f,13.77f)+Vector3.up*1.86f,3);
 }
 void ClassroomKit(int f,float x,string name){
    if(name=="음악실"){
        SceneProps.Put("upright-piano",P(x-4.13f,f,12.72f),1.326f,180,true);
        for(int i=0;i<5;i++)ColorPart("오선",P(x,f,13.61f)+Vector3.up*(1.18f+.058f*i),new Vector3(3.49f,.009f,.011f),chalkWhite);
        for(int k=0;k<7;k++)Shape("음표",PrimitiveType.Sphere,P(x-1.18f+.31f*k,f,13.60f)+Vector3.up*(1.18f+.029f*k),new Vector3(.078f,.054f,.016f),chalkWhite);
    }
    if(name=="미술실"){
        for(int j=0;j<3;j++){
            var p=P(x+4.32f+j*1.12f,f,12.77f);
            foreach(int side in new[]{-1,1})ColorPart("이젤",p+new Vector3(.19f*side,.891f,0),new Vector3(.046f,1.81f,.046f),honey,true).rotation=Quaternion.Euler(0,0,side*8);
            ColorPart("캔버스",p+new Vector3(0,1.21f,-.07f),new Vector3(.75f,.953f,.048f),chalkWhite);
            ColorPart("풍경화 지평선",p+new Vector3(0,1.044f,-.106f),new Vector3(.692f,.339f,.012f),sea);
            Shape("수채화 해",PrimitiveType.Sphere,p+new Vector3(-.166f+j*.11f,1.377f,-.108f),new Vector3(.159f,.159f,.014f),berry);
        }
    }
 }
 void Commons(int f,float x,string name){
    if(name=="도서실"){
        for(int side=-1;side<=1;side+=2)for(int j=0;j<3;j++)
            NeighborhoodBlocks.Bookcase(P(x+side*4.17f,f,7.06f+j*2.41f).x,(7.06f+j*2.41f)*SchoolScale,f*FloorHeight);
        Notice("도서 대출   ·   반납",P(x,f,13.74f)+Vector3.up*1.83f,2.89f);
    }
    if(name=="급식실"){
        for(int i=-3;i<=3;i++){
            Vector3 p=P(x+i*1.86f,f,12.4f);
            ColorPart("스테인리스 배식대",p+Vector3.up*.487f,new Vector3(2.261f,.95f,.944f),new Color(.57f,.615f,.61f),true);
            ColorPart("배식 용기 테두리",p+Vector3.up*.995f,new Vector3(1.489f,.059f,.71f),navy);
            ColorPart("반찬",p+Vector3.up*1.027f,new Vector3(1.39f,.043f,.632f),i%3==0?creamFood:i%2==0?berry:sea);
        }
        Notice("식판     밥     국     반찬     후식",P(x,f,13.72f)+Vector3.up*2.12f,5.077f);
        for(int z=0;z<3;z++)foreach(int side in new[]{-1,1}){
            Vector3 p=P(x+side*4,f,6+z*2.2f);
            SchoolDesk(p,2.3f,.9f);
            foreach(int edge in new[]{-1,1}){
                var seat=p+Vector3.forward*(edge*.866f);
                B("급식실 긴 의자",seat+Vector3.up*.44f,new Vector3(2.21f,.071f,.322f),1);
                for(int i=-1;i<=1;i+=2)B("급식 의자 지지대",seat+new Vector3(i*.941f,.21f,0),new Vector3(.067f,.419f,.23f),3);
            }
        }
    }
 }
 static readonly Color creamFood=new Color(.87f,.82f,.65f);
}
}
