using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
 void HallDetail(float x,int f,string room){
    var jade=TexturedMaterial(null,new Color(.28f,.48f,.44f));
    var pale=TexturedMaterial(null,new Color(.68f,.78f,.73f));
    var enamel=TexturedMaterial(null,new Color(.94f,.94f,.89f));
    var rail=SchoolMaterials.Get(5);
    var baseP=P(x,f,4);
    float span=f==3?4.41f:12.41f;
    FinishPart("복도 벽 보호판",baseP+new Vector3(0,.51f,-.113f),new Vector3(span,1.02f,.014f),pale);
    FinishPart("복도 몰딩",baseP+new Vector3(0,1.04f,-.127f),new Vector3(span,.054f,.028f),jade);
    FinishPart("고무 걸레받이",baseP+new Vector3(0,.067f,-.135f),new Vector3(span,.134f,.024f),rail);
    var at=baseP+new Vector3(0,1.67f,-.185f);
    FinishPart("복도 알림판 목재 테두리",at,new Vector3(1.6f,1.03f,.09f),SchoolMaterials.Get(1));
    FinishPart("펠트 게시판",at+Vector3.back*.065f,new Vector3(1.52f,.94f,.02f),jade);
    Words(room+"   ·   이번 주 소식",at+new Vector3(0,.34f,-.09f),.023f,true);
    for(int i=-1;i<=1;i++){
        var page=at+new Vector3(i*.576f,-.075f,-.096f);
        FinishPart("알림판 가정통신문",page,new Vector3(.374f,.57f,.012f),i==0?pale:enamel);
        Words(new[]{"가정통신문","수행 평가","진로 체험"}[i+1],page+new Vector3(0,.17f,-.016f),.015f);
        for(int k=0;k<6;k++)FinishPart("인쇄 행",page+new Vector3(-.014f,.087f-k*.05f,-.013f),new Vector3(k%3==2?.19f:.27f,.008f,.004f),rail);
        FinishPart("자석",page+new Vector3(0,.26f,-.019f),new Vector3(.03f,.033f,.018f),jade);
    }
    var light=new GameObject("복도 간접 조명").AddComponent<Light>();
    light.transform.SetParent(School.transform,true);light.transform.position=P(x,f,2)+Vector3.up*2.77f;
    light.range=8.8f;light.intensity=1.3f;light.color=new Color(1,.97f,.91f);
    var luminous=TexturedMaterial(null,Color.white);luminous.EnableKeyword("_EMISSION");
    luminous.SetColor("_EmissionColor",new Color(.83f,.84f,.78f));
    for(int j=-1;j<=1;j+=2){
        Vector3 panel=P(x+j*2,f,1.6f)+Vector3.up*3.042f;
        FinishPart("복도 등기구",panel,new Vector3(1.51f,.061f,.39f),rail);
        FinishPart("복도 조명",panel+Vector3.down*.04f,new Vector3(1.44f,.024f,.33f),luminous);
    }
    for(int i=0;i<2;i++){
        var strip=P(x,f,i==0?3.41f:3.31f)+Vector3.up*.005f;
        FinishPart("테라조 경계 띠",strip,new Vector3(f==3?8:16,.006f,i==0?.09f:.022f),jade);
    }
 }
}
}