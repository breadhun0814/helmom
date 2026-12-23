using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
 void TwinDoors(float x,int f,float w,string room,int hall){
    float span=w*.5f, offset=span-1.16f;
    B("교실 사이 내벽",P(x-span,f,9)+Vector3.up*1.61f,new Vector3(.16f,3.22f,10));
    B("복도 쪽 게시 벽",P(x,f,4)+Vector3.up*1.61f,new Vector3(2*offset-1.25f,3.22f,.16f));
    int center=N(P(x,f,9));
    KeyCandidates.Add(P(x,f,9));
    HidePoints.Add(P(x+span-1.3f,f,12.3f));
    foreach(int sign in new[]{-1,1}){
        float dx=x+sign*offset;
        B("문 옆 기둥",P(x+sign*(span-.2675f),f,4)+Vector3.up*1.61f,new Vector3(.535f,3.22f,.16f));
        Frame(P(dx,f,4),1.25f);
        ClassDoor(dx,f,4,room+(sign<0?" 앞":" 뒷"),-sign,1.25f);
        var plaque=P(dx,f,3.84f)+Vector3.up*2.64f;
        FinishPart("법랑 반 표지판",plaque,new Vector3(1.05f,.36f,.064f),TexturedMaterial(null,new Color(.045f,.25f,.26f)));
        Words(room,plaque+Vector3.back*.052f,.041f,true);
        int corner=N(P(dx,f,2)),door=N(P(dx,f,4)),inside=N(P(dx,f,5)),lane=N(P(dx,f,9));
        Link(hall,corner);Link(corner,door);Link(door,inside);Link(inside,lane);Link(lane,center);
    }
    HallDetail(x,f,room);
    B("학급 소식란",P(x,f,4.12f)+Vector3.up*1.6f,new Vector3(2.36f,1.1f,.055f),1,0);
    for(int i=0;i<5;i++){
        var page=B("급식표와 시간표",P(x+(i-2)*.43f,f,4.16f)+Vector3.up*(1.56f+.03f*(i%2)),new Vector3(.34f,.55f,.01f),0,0);
        page.GetComponent<Renderer>().sharedMaterial=TexturedMaterial(null,i%2==0?new Color(.96f,.94f,.82f):new Color(.76f,.89f,.86f));
        Words(new[]{"알림장","시간표","급식표","청소 당번","행사 일정"}[i],page.position+new Vector3(0,.16f,.011f),.012f);
        School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
    }
 }
 void RotateSet(Vector3 p,System.Action make){
    int start=School.transform.childCount;
    make();
    for(int j=start;j<School.transform.childCount;j++)School.transform.GetChild(j).RotateAround(p,Vector3.up,-90);
 }
 void Homeroom(int f,float x,float w,int variant){
    float left=x-w*.5f;
    var board=P(left+.16f,f,9);
    RotateSet(board,()=>{
        B("칠판 알루미늄 외곽",board+Vector3.up*1.65f,new Vector3(4.68f,1.4f,.055f),3,0);
        var face=B("법랑 칠판",board+new Vector3(0,1.65f,-.05f),new Vector3(4.58f,1.30f,.028f),0,0);
        face.GetComponent<Renderer>().sharedMaterial=TexturedMaterial(null,new Color(.067f,.206f,.178f));
        Words("3.  이차함수                         "+(variant+1)+"반\n\ny = (x - 2)² + 1          꼭짓점  (2, 1)",board+new Vector3(-.852f,1.71f,-.084f),.032f,true);
        TeachingWall(board,variant);
        B("분필 홈",board+new Vector3(0,.97f,-.106f),new Vector3(4.7f,.052f,.16f),3,0);
        B("칠판지우개",board+new Vector3(-1.2f,1.03f,-.12f),new Vector3(.16f,.065f,.074f),1,0);
        var desk=board+new Vector3(3.41f,0,-1.15f);
        SchoolDesk(desk,1.12f,.62f);
        B("교탁 가림판",desk+new Vector3(0,.42f,-.32f),new Vector3(1.05f,.52f,.04f),1);
        B("출석부",desk+Vector3.up*.79f,new Vector3(.26f,.04f,.29f),3,0);
    });
    int rows=w<10?3:7;
    for(int row=0;row<rows;row++)for(int col=0;col<4;col++){
        float dx=Mathf.Lerp(-w*.5f+2.7f,w*.5f-2.7f,row/(rows-1f));
        var p=P(x+dx,f,new[]{6.4f,7.85f,10.15f,11.6f}[col]);
        RotateSet(p,()=>{SchoolDesk(p,.78f,.52f,false);StudentWork(p,variant*17+row*4+col,f==3&&variant==0&&row==2&&col==2);SchoolChair(p+Vector3.back*.6f);});
        if((col+row+variant)%2==0 && !(f==3&&variant==0&&row==2&&(col==1||col==2))){
            var pos=p+Vector3.right*.6f;
            var pupil=Person("수업 중인 학생",pos,new Color(.22f,.26f,.32f),(variant+col+row*2)%4);
            pupil.Pose(pos,Vector3.left,0);pupil.Sit(true);pupil.Animate();pupil.Root.SetParent(School.transform,true);People.Add(pupil);
        }
    }
    for(int i=0;i<3;i++)for(int j=0;j<2;j++){
        var pos=P(x+(j-.5f)*w*.46f,f,6.2f+i*2.8f)+Vector3.up*3.03f;
        B("매입 조명 테두리",pos,new Vector3(1.56f,.085f,.39f),3,0);
        var shade=B("LED 확산판",pos-Vector3.up*.05f,new Vector3(1.47f,.02f,.34f),0,0);
        var mat=TexturedMaterial(null,Color.white);mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.65f,.66f,.59f));shade.GetComponent<Renderer>().sharedMaterial=mat;
    }
    var light=new GameObject("교실 반사광").AddComponent<Light>();light.transform.SetParent(School.transform,true);
    light.transform.position=P(x,f,9)+Vector3.up*2.84f;light.range=7.5f;light.intensity=.58f;light.color=new Color(1,.96f,.89f);
    var end=P(x+w*.5f-.42f,f,11.35f);
    RotateSet(end,()=>Shelf(end,"교실 준비물"));
 }
}
}
