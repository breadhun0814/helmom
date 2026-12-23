using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    static Material diffuser;
    Material LampFace(){
        if(diffuser==null){
            diffuser=TexturedMaterial(null,Color.white);
            diffuser.EnableKeyword("_EMISSION");
            diffuser.SetColor("_EmissionColor",new Color(.67f,.71f,.73f));
        }
        return diffuser;
    }
    void LightingStrip(Vector3 p,float length){
        FinishPart("조명 외곽 프레임",p,new Vector3(length,.072f,.42f),SchoolMaterials.Get(5));
        FinishPart("조명 광확산 패널",p+Vector3.down*.045f,new Vector3(length-.079f,.024f,.346f),LampFace());
    }
    void Daylight(int f,float x,float width,string name){
        if(name=="화장실")return;
        foreach(int side in new[]{-1,1}){
            var sun=new GameObject("창가 채광").AddComponent<Light>();
            sun.transform.SetParent(School.transform,true);
            sun.transform.position=P(x+side*width*.367f,f,13.42f)+Vector3.up*2.24f;
            sun.transform.rotation=Quaternion.LookRotation(new Vector3(-side*.281f,-.365f,-1));
            sun.type=LightType.Spot;sun.spotAngle=96;sun.range=12;sun.intensity=1.28f;
            sun.color=new Color(1,.972f,.89f);
            if(width>9)for(int j=0;j<3;j++)LightingStrip(P(x+side*4.83f,f,6.22f+j*2.87f)+Vector3.up*3.04f,1.75f);
        }
        if(width>9){
            foreach(int s in new[]{-1,1}){
                var led=new GameObject("특별실 간접 조명").AddComponent<Light>();
                led.transform.SetParent(School.transform,true);
                led.transform.position=P(x+s*4.82f,f,7.49f)+Vector3.up*2.285f;
                led.range=8;led.intensity=.72f;led.color=new Color(.97f,.98f,1);
            }
        }
    }
    void WashroomFinishes(int f,float x,float center,float width,Light master){
        int dir=center>0?1:-1;
        Vector3 At(float dx,float dz)=>P(x+dx,f,center+dir*dz);
        float wall=width*.5f;
        var mat=FloorFinish.Ceramic(8.44f*SchoolScale,3.08f);
        foreach(int side in new[]{-1,1}){
            var p=At(side*(wall-.116f),.35f)+Vector3.up*1.56f;
            var lining=FinishPart("세면실 도기 타일 벽",p,new Vector3(8.44f,3.07f,.03f),mat);
            lining.rotation=Quaternion.Euler(0,90,0);
            ColorPart("청록색 타일 띠",p+new Vector3(-.027f*side,-.426f,0),new Vector3(.014f,.116f,8.42f*SchoolScale),sea);
            ColorPart("타일 걸레받이",p+new Vector3(-.027f*side,-1.471f,0),new Vector3(.027f,.148f,8.42f*SchoolScale),navy);
        }
        for(int j=0;j<3;j++){
            var p=At(wall-.65f,-2.5f+j*1.65f);
            ColorPart("거울 스테인리스 테두리",p+new Vector3(.538f,1.523f,0),new Vector3(.048f,.99f,1.231f),new Color(.24f,.30f,.317f));
            ColorPart("비누펌프",p+new Vector3(.205f,1.093f,.38f),new Vector3(.111f,.059f,.064f),navy);
            ColorPart("세면대 배수관",p+new Vector3(.316f,.47f,0),new Vector3(.54f,.076f,.076f),chalkWhite);
            var mirrorLight=FinishPart("세면대 거울등",p+new Vector3(.483f,2.067f,0),new Vector3(.089f,.072f,.86f),LampFace());
            mirrorLight.SetParent(master.transform,true);
        }
        for(int j=0;j<3;j++){
            var p=At(-width*.34f+1.125f+j*2.25f,.45f);
            ColorPart("칸막이 상부 빔",p+Vector3.up*2.271f,new Vector3(2.43f,.091f,.15f),navy);
            var badge=p+new Vector3(0,2.46f,-dir*.09f);
            ColorPart("칸 번호",badge,new Vector3(.351f,.296f,.064f),sea);
            Words("0"+(j+1),badge+Vector3.back*dir*.042f,.032f,true);
            if(dir<0)School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
        }
        for(int i=-1;i<=1;i++){
            var p=At(i*width*.291f,-1.36f);
            LightingStrip(p+Vector3.up*3.035f,1.68f);
            if(i==0)continue;
            var light=new GameObject("세면실 반사광").AddComponent<Light>();
            light.transform.SetParent(master.transform,true);light.transform.position=p+Vector3.up*2.221f;
            light.color=new Color(.92f,.98f,1);light.intensity=1.17f;light.range=8.75f;
        }
    }
}
}