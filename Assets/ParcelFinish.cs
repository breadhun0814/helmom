using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class ParcelFinish {
    internal static Transform Tie(Vector3 p){
        var group=new GameObject("민재에게 줄 선물 포장").transform;
        group.SetParent(BuildParent,true);group.position=p;
        var red=new Color(.495f,.079f,.136f);
        void Wrap(string name,float x,float y,float z,float w,float h,float d,Color c){
            Box(name,p+new Vector3(x,y,z),new Vector3(w,h,d),c).SetParent(group,true);
        }
        Wrap("크라프트 상자 뚜껑",0,.016f,0,.385f,.023f,.284f,new Color(.707f,.538f,.355f));
        Wrap("새틴 띠",0,.029f,.017f,.388f,.002f,.024f,red);
        Wrap("포장 리본",-.047f,.031f,0,.021f,.002f,.289f,red);
        foreach(int s in new[]{-1,1}){
            Wrap("측면 리본",.193f*s,.001f,.017f,.003f,.057f,.024f,red);
            Wrap("측면 리본",-.047f,.001f,.143f*s,.021f,.057f,.003f,red);
            Vector3 Loop(float a)=>p+new Vector3(-.047f+s*.029f*(1-Mathf.Cos(a)),.05f-.013f*Mathf.Cos(a)+.008f*Mathf.Sin(a),.017f+.014f*Mathf.Sin(a));
            for(int i=0;i<16;i++){
                var a=Loop(i*Mathf.PI/8);var b=Loop((i+1)*Mathf.PI/8);
                var ribbon=Box("리본 고리",(a+b)*.5f,new Vector3(.012f,.002f,Vector3.Distance(a,b)+.002f),red);
                ribbon.rotation=Quaternion.LookRotation(b-a,Vector3.up);ribbon.SetParent(group,true);
            }
        }
        var knot=Shape("리본 매듭",PrimitiveType.Sphere,p+new Vector3(-.047f,.041f,.017f),new Vector3(.022f,.017f,.017f),red);
        knot.SetParent(group,true);
        var tag=Box("선물 카드",p+new Vector3(.109f,.034f,-.058f),new Vector3(.093f,.002f,.054f),new Color(.985f,.928f,.793f));
        tag.SetParent(group,true);
        var text=new GameObject("받는 사람").AddComponent<TextMesh>();text.transform.SetParent(group,true);
        text.transform.SetPositionAndRotation(tag.position+Vector3.up*.0025f,Quaternion.Euler(90,0,0));
        text.font=KoreanFont;text.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
        text.anchor=TextAnchor.MiddleCenter;text.fontSize=64;text.characterSize=.00205f;text.color=red;text.text="민재에게";
        group.gameObject.SetActive(false);
        return group;
    }
}
}