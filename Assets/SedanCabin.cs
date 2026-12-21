using UnityEngine;
namespace Sightline {
internal static class SedanCabin {
    static Mesh rim,inner;
    static readonly Color slate=new Color(.082f,.088f,.093f),leather=new Color(.227f,.195f,.165f),
        brown=new Color(.156f,.136f,.113f),chrome=new Color(.458f,.493f,.50f);
    static Mesh Steering(){
        if(rim!=null)return rim;
        const int rings=32,segments=8;
        var v=new Vector3[rings*segments];var tri=new int[v.Length*6];
        for(int i=0;i<rings;i++){
            float a=i*2*Mathf.PI/rings;
            for(int j=0;j<segments;j++){
                int k=i*segments+j;
                float angle=j*2*Mathf.PI/segments,r=.164f+.018f*Mathf.Cos(angle);
                v[k]=new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),.018f*Mathf.Sin(angle));
                int next=i*segments+(j+1)%segments,other=(k+segments)%v.Length,b=(next+segments)%v.Length;
                tri[k*6]=k;tri[k*6+1]=other;tri[k*6+2]=next;
                tri[k*6+3]=next;tri[k*6+4]=other;tri[k*6+5]=b;
            }
        }
        rim=new Mesh{name="가죽 스티어링 휠",vertices=v,triangles=tri};rim.RecalculateNormals();return rim;
    }
    internal static void Fit(Transform car,Transform hinge,Mesh shell){
        if(inner==null){
            inner=Object.Instantiate(shell);inner.name="차체 안감";
            var indices=inner.triangles;System.Array.Reverse(indices);inner.triangles=indices;inner.RecalculateNormals();
        }
        var lining=District.TexturedMaterial(null,new Color(.074f,.088f,.097f));
        var skin=FamilySedan.Skin(car,inner,lining);
        skin.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        Transform Pad(string name,float x,float y,float z,float w,float h,float d,Color tint,float radius=.018f,float rake=0){
            var part=District.Shape(name,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),tint);
            part.SetParent(car,false);part.localRotation=Quaternion.Euler(rake,0,0);
            if(radius>0)InteriorFinish.Round(part,Mathf.Min(radius,Mathf.Min(w,Mathf.Min(d,h))*.45f));
            return part;
        }
        Pad("카펫",0,.299f,.071f,1.474f,.131f,1.97f,slate);
        Pad("승하차 문턱",.753f,.368f,.314f,.129f,.064f,.996f,slate);
        Pad("크롬 발판",.783f,.404f,.285f,.066f,.01f,.706f,chrome);
        Pad("센터 콘솔",0,.558f,.23f,.211f,.352f,.997f,slate);
        Pad("팔걸이",0,.747f,.05f,.204f,.062f,.375f,leather);
        Pad("계기판",0,.809f,.841f,1.498f,.201f,.291f,slate,.064f);
        Pad("후방 좌석",0,.53f,-.722f,1.419f,.252f,.512f,brown,.087f);
        Pad("후방 등받이",0,.782f,-.963f,1.39f,.598f,.18f,brown,.079f,-15);
        foreach(float side in new[]{-1,1}){
            float x=side*.403f;
            Pad("시트 베이스",x,.426f,.235f,.466f,.182f,.527f,slate);
            Pad("가죽 좌방석",x,.539f,.219f,.493f,.127f,.501f,leather,.058f);
            Pad("시트 등받이",x,.817f,-.038f,.463f,.584f,.155f,leather,.061f,-12);
            Pad("헤드레스트",x,1.177f,-.119f,.292f,.191f,.156f,leather,.056f,-9);
            for(int sign=-1;sign<=1;sign+=2){
                Pad("헤드레스트 지지봉",x+sign*.071f,1.09f,-.091f,.014f,.134f,.014f,chrome,0,-12);
                Pad("측면 볼스터",x+sign*.207f,.778f,.002f,.101f,.452f,.205f,brown,.043f,-12);
                Pad("좌방석 볼스터",x+sign*.206f,.579f,.248f,.091f,.111f,.437f,brown,.041f);
            }
        }
        var wheel=FamilySedan.Skin(car,Steering(),lining);wheel.localPosition=new Vector3(.404f,.849f,.538f);
        wheel.localRotation=Quaternion.Euler(-24,0,0);
        Pad("운전대 중앙부",.404f,.846f,.555f,.177f,.128f,.081f,slate,.035f,-24);
        Pad("스티어링 스포크",.404f,.845f,.547f,.337f,.034f,.035f,slate);
        Pad("핸들 축",.404f,.793f,.687f,.061f,.056f,.302f,slate,.017f,23);
        Pad("도어 트림",.766f,.633f,.344f,.091f,.348f,.871f,brown,.036f).SetParent(hinge,true);
        Pad("도어 팔걸이",.71f,.648f,.321f,.089f,.059f,.535f,slate).SetParent(hinge,true);
        Pad("도어 실내 레버",.713f,.751f,.518f,.041f,.026f,.183f,chrome).SetParent(hinge,true);
    }
}
}