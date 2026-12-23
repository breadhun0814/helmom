using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
 void CampusHall(){
    for(int f=0;f<4;f++){
        Color level=new[]{new Color(.214f,.397f,.36f),new Color(.239f,.351f,.489f),new Color(.528f,.369f,.192f),new Color(.308f,.325f,.421f)}[f];
        foreach(float z in new[]{2.921f,-.94f,-11.04f}){
            ColorPart("복도 테라조 인레이",P(0,f,z)+Vector3.up*.004f,new Vector3(82*SchoolScale,.006f,.078f),level);
        }
        for(int k=0;k<10;k++){
            float u=-36+k*8;
            var p=P(u,f,1.785f);
            LightingStrip(p+Vector3.up*3.027f,1.779f);
            var lamp=new GameObject("교실 앞 반사광").AddComponent<Light>();
            lamp.transform.SetParent(School.transform,true);lamp.transform.position=p+Vector3.up*2.414f;
            lamp.color=new Color(.963f,.96f,.912f);lamp.range=6.911f;lamp.intensity=.677f;
        }
        for(int i=0;i<4;i++){
            int x=-32+16*i;
            if(i==2)continue;
            B("사물함 뒤 휴게실 칸막이",P(x,f,-4.52f)+Vector3.up*1.579f,new Vector3(5.28f,3.16f,.16f),0);
            B("사물함 상부 몰딩",P(x,f,-4.29f)+Vector3.up*1.84f,new Vector3(3.79f,.09f,.93f),1,0);
            var tag=P(x,f,-4.4f)+Vector3.up*2.23f;
            ColorPart("홈베이스 안내판",tag,new Vector3(2.52f,.383f,.067f),navy);
            Words((f+1)+(x==-16?"층   청소도구함":"층   개인 사물함"),tag+Vector3.forward*.042f,.031f,true);
            School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
            Cabinet(P(x,f,-3.98f),x==-16?"청소도구함":"개인 사물함",x==-16?new Color(.295f,.464f,.425f):new Color(.413f,.506f,.575f));
            for(int j=-3;j<=3;j++){
                if(Mathf.Abs(j)<=1)continue;
                SceneProps.Put("metal-school-locker",P(x+j*.511f,f,-4.07f),1.772f,0,true);
            }
            SceneProps.Put("fire-extinguisher",P(x-2.1f,f,-3.79f),.571f,0,true);
            ColorPart("개인 사물함 배면",P(x,f,-4.413f)+Vector3.up*.88f,new Vector3(4.51f,1.76f,.061f),navy,true);
        }
        for(int side=-1;side<=1;side+=2){
            DrinkingBay(f,side,level);
            var p=P(9*side,f,-8);
            SceneProps.Put("office-water-cooler",p,1.21f,0,true);
            Fixture("정수기 물 마시기",SchoolFixtureKind.Cooler,p+Vector3.forward*.688f);
            SceneProps.Put("potted-pilea-plant",p+Vector3.right*(side*1.14f),.944f);
            var machine=P(side*11.62f,f,-8);
            SceneProps.Put("outdoor-vending-machine",machine,1.83f,0,true);
            Fixture("자판기 동전 소리 내기",SchoolFixtureKind.Alarm,machine+Vector3.forward*.832f,null,"동전이 쏟아진다.");
        }
        foreach(int x in new[]{-36,-26,-16,-6,6,16,26,36}){
            if(f==3&&x>20)continue;
            Vector3 p=P(x,f,-6.14f);
            var lamp=new GameObject("복도 창가 반사광").AddComponent<Light>();
            lamp.transform.SetParent(School.transform,true);lamp.transform.position=p+Vector3.up*2.33f;
            lamp.color=new Color(.87f,.937f,1f);lamp.range=10.7f;lamp.intensity=.86f;
            LightingStrip(p+Vector3.up*3.043f,1.61f);
        }
    }
    foreach(int s in new[]{-1,1}){
        SceneProps.Put("driveway-basketball-hoop",P(58+s*9.76f,0,-33),3.93f,-90*s,true);
        B("체육관 입구 양옆 벽",P(58+s*7,0,-21)+Vector3.up*3.5f,new Vector3(10,7,.14f));
        B("체육관 코트 옆선",P(58,0,-33+s*5.84f)+Vector3.up*.009f,new Vector3(17,.01f,.069f),0,0);
        B("체육관 엔드라인",P(58+s*8.5f,0,-33)+Vector3.up*.009f,new Vector3(.069f,.01f,11.68f),0,0);
    }
    B("체육관 입구 상부",P(58,0,-21)+Vector3.up*4.9f,new Vector3(4,4.2f,.141f));
    foreach(int side in new[]{-1,1}){
        Cabinet(P(58+side*1.58f,0,-44.22f),"체육용품함",new Color(.252f,.374f,.505f));
        Cabinet(P(side*28,0,-66.75f),"운동장 비품함",new Color(.3f,.43f,.354f));
    }
    var court=new GameObject("체육관 조명").AddComponent<Light>();court.transform.SetParent(School.transform,true);
    court.transform.position=P(58,0,-33)+Vector3.up*5.78f;court.range=22;court.intensity=1.36f;
    for(int i=-4;i<=4;i++){var p=P(i*9,0,22);StreetTree.Build(p.x,p.z,-.07f,7.6f+Mathf.Cos(i*41));}
 }
}
}
