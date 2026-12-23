using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed class RearDoorModel {
    static readonly Color steel=new Color(.505f,.555f,.557f),edge=new Color(.137f,.168f,.173f),gasket=new Color(.055f,.069f,.069f),white=new Color(.932f,.919f,.853f),lit=new Color(.032f,.401f,.234f);
    static Material green,diode;
    readonly Transform root;
    readonly Color finish;
    readonly RearAccess.Route site;
    RearDoorModel(RearAccess.Route r,bool indoors){
        site=r;
        root=new GameObject(r.label+(indoors?" 비상구":" 외부 후문")).transform;
        if(indoors)root.SetParent(BuildParent,false);
        root.SetPositionAndRotation(indoors?r.inner:r.wall+r.outward*(r.id==17?.35f:.094f),Quaternion.LookRotation(indoors?r.normal:-r.outward));
        finish=r.id switch{
            0 or 1 or 2 or 3 or 15=>new Color(.254f,.314f,.385f),
            4 or 9 or 14=>new Color(.35f,.382f,.375f),
            7 or 21=>new Color(.302f,.46f,.443f),
            19 or 20=>new Color(.31f,.235f,.177f),
            10 or 18 or 22=>new Color(.377f,.459f,.397f),
            _=>new Color(.298f,.342f,.359f)};
    }
    Transform Part(string name,float x,float y,float z,float w,float h,float d,Color c,Transform host=null){
        Transform t=Box(name,Vector3.zero,new Vector3(w,h,d),c);
        t.SetParent(host??root,false);t.localPosition=new Vector3(x,y,z);
        return t;
    }
    void Letters(string s,float x,float y,float z,float size,Color tint,Transform host=null){
        var m=new GameObject(s).AddComponent<TextMesh>();
        m.transform.SetParent(host??root,false);m.transform.localPosition=new Vector3(x,y,z);
        m.font=KoreanFont;m.GetComponent<Renderer>().sharedMaterial=WorldText;
        m.anchor=TextAnchor.MiddleCenter;m.fontSize=64;m.characterSize=size/6.4f;m.color=tint;m.text=s;
    }
    static Material Lamp(ref Material mat,Color tint){
        if(mat==null){
            mat=TexturedMaterial(Texture2D.whiteTexture,tint);
            mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",tint*.86f);
        }
        return mat;
    }
    void Frame(bool inside){
        foreach(int side in new[]{-1,1}){
            Part("절곡 문틀",side*.657f,1.09f,.026f,.107f,2.18f,.205f,edge);
            Part("스테인리스 마감",side*.683f,1.103f,-.088f,.026f,2.206f,.027f,steel);
            Part("방풍 고무",side*.601f,1.078f,-.029f,.016f,2.156f,.043f,gasket);
        }
        Part("문틀 상인방",0,2.162f,.026f,1.422f,.104f,.206f,edge);
        Part("상부 물끊기",0,2.211f,-.093f,1.444f,.027f,.048f,steel);
        Part("문턱",0,.018f,-.005f,1.233f,.036f,.232f,steel);
        for(int j=-2;j<=2;j++)Part("문턱 논슬립 홈",0,.038f,j*.041f,1.197f,.004f,.009f,edge);
        if(inside){
            Part("유도등 하우징",0,2.406f,.022f,.788f,.272f,.132f,white);
            Part("유도등 녹색 아크릴",0,2.406f,-.051f,.749f,.225f,.018f,lit).GetComponent<Renderer>().sharedMaterial=Lamp(ref green,lit);
            Letters("후문   EXIT",.074f,2.404f,-.065f,.102f,Color.white);
            Part("유도등 문틀",-.265f,2.407f,-.066f,.076f,.137f,.006f,white);
            Part("유도등 안쪽",-.259f,2.403f,-.071f,.056f,.124f,.005f,lit);
            Part("진행 화살표",-.247f,2.411f,-.076f,.101f,.012f,.006f,white);
            for(int i=-1;i<=1;i+=2)Part("화살촉",-.211f,2.411f+i*.012f,-.078f,.039f,.012f,.006f,white).localRotation=Quaternion.Euler(0,0,-i*39);
        }else if(site.id==17){
            Part("상가 석재 문설주",0,1.095f,.227f,1.77f,2.205f,.314f,steel);
        }else{
            Part("방수 처마",0,2.384f,-.324f,1.822f,.073f,.91f,edge);
            Part("처마 후레싱",0,2.401f,-.783f,1.852f,.084f,.037f,steel);
            Part("센서등",0,2.32f,-.367f,.451f,.061f,.164f,white).GetComponent<Renderer>().sharedMaterial=Lamp(ref diode,new Color(.92f,.811f,.588f));
            foreach(float s in new[]{-.751f,.751f})
                Part("처마 삼각 지지대",s,2.202f,-.271f,.048f,.044f,.595f,steel).localRotation=Quaternion.Euler(31,0,0);
        }
    }
    void Leaf(bool inside){
        var pivot=new GameObject("경첩 축").transform;
        pivot.SetParent(root,false);pivot.localPosition=new Vector3(-.59f,0,-.018f);
        if(inside)site.door=pivot;
        void L(string name,float x,float y,float z,float w,float h,float d,Color c)=>Part(name,x+.59f,y,z,w,h,d,c,pivot);
        L("강판 문짝",0,1.075f,0,1.183f,2.069f,.066f,finish);
        L("하부 보호판",0,.208f,-.037f,1.133f,.288f,.015f,steel);
        foreach(float x in new[]{-.527f,.527f})foreach(float y in new[]{.088f,.326f})
            L("접시머리 고정 나사",x,y,-.047f,.014f,.014f,.006f,edge);
        foreach(float y in new[]{.294f,1.092f,1.911f})L("강철 경첩",-.593f,y,-.028f,.049f,.134f,.055f,steel);
        L("도어 클로저",-.297f,2.016f,-.091f,.36f,.107f,.115f,steel);
        L("클로저 암",-.152f,2.082f,-.145f,.517f,.023f,.024f,edge);
        L("안내 명판",0,1.548f,-.049f,.811f,.221f,.029f,edge);
        Letters(inside?"비 상 구   /   밀 기":"후 문   ·   출구 전용",.59f,1.548f,-.069f,.081f,white,pivot);
        if(inside){
            foreach(float s in new[]{-.425f,.425f})L("패닉바 지지대",s,.999f,-.111f,.09f,.151f,.143f,edge);
            L("수평 밀대",0,1.016f,-.186f,.929f,.074f,.065f,steel);
            L("밀대 손잡이",0,1.019f,-.222f,.655f,.04f,.013f,edge);
        }else{
            L("잠금장치",.439f,1.032f,-.052f,.102f,.211f,.036f,steel);
            L("실린더",.439f,1.057f,-.078f,.037f,.043f,.021f,edge);
            Letters(site.label,.59f,1.778f,-.054f,.087f,white,pivot);
        }
    }
    internal static void Exterior(RearAccess.Route r){
        var model=new RearDoorModel(r,false);model.Frame(false);model.Leaf(false);
    }
    internal static void Inside(RearAccess.Route r){
        if(r==null||!r.ready)return;
        var model=new RearDoorModel(r,true);model.Frame(true);model.Leaf(true);
        StreetView.Exit(r.inner+r.normal*.045f+Vector3.up*.029f,r.wall+r.outward*.42f+Vector3.up*.029f,r.outward,1.232f,2.1f,false,r.normal);
    }
}
}