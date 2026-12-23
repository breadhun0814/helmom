using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class BackgroundRefinement {
 static readonly Color chalk=new Color(.882f,.859f,.797f),iron=new Color(.207f,.217f,.22f),mid=new Color(.484f,.495f,.46f),teal=new Color(.169f,.274f,.249f);
 static Vector3 H(float x,float y,float z)=>new Vector3(1250+x,y,z);
 static Transform Panel(string n,Vector3 pos,Vector3 size,Color c,int layer=0){
    var p=Box(n,pos,size,c,layer);
    InteriorFinish.Round(p,.014f);return p;
 }
 static Transform Oak(string n,Vector3 pos,Vector3 size,int layer=0){
    var p=Panel(n,pos,size,chalk,layer);StreetFinish.Veneer(p,"white_maple_veneer",1.39f);return p;
 }
 static void Bulb(Vector3 pos,float radius,float intensity,Color colour,bool shadows=false){
    var t=new GameObject("주거 조명").AddComponent<Light>();
    t.transform.SetParent(BuildParent,true);t.transform.position=pos;
    t.type=LightType.Point;t.range=radius;t.color=colour;t.intensity=intensity;
    if(shadows){t.shadows=LightShadows.Soft;t.shadowStrength=.64f;t.shadowBias=.017f;t.shadowNormalBias=.06f;t.renderMode=LightRenderMode.ForcePixel;}
 }
 static void Fixture(float x,float z,float w,float d,bool lit){
    Panel("방등 몰딩",H(x,3.131f,z),new Vector3(w+.044f,.08f,d+.044f),mid);
    var shade=Panel("방등 확산판",H(x,3.084f,z),new Vector3(w,.045f,d),chalk);
    var mat=TexturedMaterial(null,chalk);
    mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",chalk*(lit?.62f:.105f));shade.GetComponent<Renderer>().sharedMaterial=mat;
    if(lit)Bulb(H(x,2.88f,z),6.1f,.84f,new Color(1,.861f,.705f),true);
 }
 internal static void Home(){
    foreach(var mesh in BuildParent.GetComponentsInChildren<MeshRenderer>()){
        if(mesh.name.StartsWith("실내 측벽")||mesh.name.StartsWith("거실 창 주변")||mesh.name=="실내 앞뒤 벽")
            StreetFinish.Wrap(mesh.transform,"beige_wall_001",2.72f);
    }
    Fixture(-2.03f,-2.54f,1.38f,.638f,true);
    Fixture(-2.04f,3.48f,1.31f,.294f,true);
    Fixture(3.44f,-2.08f,.72f,.72f,false);
    Fixture(2.44f,2.386f,1.11f,.457f,false);
    Bulb(H(2.072f,2.28f,3.89f),5.6f,.68f,new Color(.69f,.793f,1));
    for(int s=-1;s<=1;s+=2){
        Panel("천장 몰딩",H(5.382f*s,3.126f,0),new Vector3(.086f,.082f,9.89f),chalk);
        Panel("천장 몰딩",H(0,3.126f,4.88f*s),new Vector3(10.79f,.082f,.085f),chalk);
    }
    Kitchen();
    Living();
    Bedroom();
    Lookout();
    HomeTrim();
 }
 static void Kitchen(){
    SceneProps.Put("white-top-freezer-refrigerator",H(-3.952f,.002f,3.935f),1.975f,180,true);
    SceneProps.Put("kitchen-gas-stove",H(-.41f,0,4.469f),.96f,180,true);
    SceneProps.Put("stainless-steel-kitchen-sink",H(-1.427f,.757f,4.471f),.611f,180);
    SceneProps.Put("toaster-oven",H(-2.915f,.939f,4.467f),.406f,180);
    SceneProps.Put("electric-coffee-grinder",H(-2.32f,.939f,4.518f),.335f,161);
    Panel("주방 걸레받이",H(-2.104f,.059f,4.537f),new Vector3(2.43f,.118f,.642f),iron);
    Panel("주방 하부장",H(-2.104f,.429f,4.502f),new Vector3(2.493f,.657f,.748f),teal,8);
    // Leave the bowl open through the stone and the top of the base cabinet.
    Panel("조리대 좌측",H(-2.612f,.907f,4.48f),new Vector3(1.537f,.063f,.822f),chalk);
    Panel("조리대 우측",H(-1.035f,.907f,4.48f),new Vector3(.415f,.063f,.822f),chalk);
    foreach(float z in new[]{4.163f,4.798f})Panel("싱크볼 둘레",H(-1.543f,.907f,z),new Vector3(.607f,.063f,.19f),chalk);
    for(int i=0;i<5;i++){
        float x=-3.103f+i*.498f;
        var front=Panel("수납 가구 무광 도어",H(x,.497f,4.108f),new Vector3(.489f,.78f,.034f),teal);
        DetailModels.Tube("황동 손잡이",H(x-.113f,.803f,4.069f),H(x+.113f,.803f,4.069f),.017f,mid);
        Panel("상부장 몸체",H(x,2.075f,4.729f),new Vector3(.495f,.865f,.374f),mid);
        Oak("상부장 무늬목",H(x,2.075f,4.514f),new Vector3(.49f,.86f,.044f));
        Panel("상부장 손잡이",H(x,1.709f,4.477f),new Vector3(.227f,.015f,.042f),iron);
    }
    Panel("타일 줄눈",H(-1.725f,1.298f,4.898f),new Vector3(3.321f,.842f,.018f),mid);
    for(int row=0;row<4;row++)for(int col=0;col<11;col++)
        Panel("주방 벽타일",H(-3.233f+col*.299f,1.026f+row*.177f,4.879f),new Vector3(.296f,.173f,.021f),chalk);
    Box("간접 조명 바",H(-2.098f,1.636f,4.604f),new Vector3(2.244f,.02f,.044f),Color.white);
    Bulb(H(-2.14f,1.509f,4.282f),2.22f,.527f,new Color(1,.798f,.546f));
    Panel("스테인리스 레인지후드",H(-.404f,1.886f,4.631f),new Vector3(.79f,.103f,.548f),iron);
    Panel("레인지후드 배기",H(-.405f,2.515f,4.733f),new Vector3(.362f,1.278f,.329f),mid);
    SceneProps.Put("oak-dining-table",H(-2,.002f,1.441f),.765f,0,true);
    foreach(float x in new[]{-2.412f,-1.579f}){
        SceneProps.Put("wooden-dining-chair",H(x,0,.69f),.898f,x<-2?-8:4,true);
        SceneProps.Put("wooden-dining-chair",H(x,0,2.13f),.898f,180,true);
    }
    SceneProps.Put("potted-pilea-plant",H(-1.48f,.768f,1.665f),.282f,19);
    SceneProps.Put("crusty-bread-loaf",H(-2.492f,.782f,1.308f),.089f,27);
    Shape("빵 접시",PrimitiveType.Cylinder,H(-2.486f,.776f,1.308f),new Vector3(.325f,.008f,.292f),chalk);
    DetailModels.Tube("펜던트 조명 전선",H(-2,3.17f,1.44f),H(-2,2.095f,1.44f),.009f,iron);
    var dome=Shape("유백색 식탁등",PrimitiveType.Sphere,H(-2,2.035f,1.44f),new Vector3(.381f,.326f,.381f),chalk);
    var m=TexturedMaterial(null,chalk);m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",new Color(.62f,.478f,.32f));dome.GetComponent<Renderer>().sharedMaterial=m;
    Bulb(H(-2,1.799f,1.44f),2.542f,.636f,new Color(1,.78f,.524f));
 }
 static void Living(){
    InteriorFinish.Furniture("직조 러그",H(-2,.013f,-3.126f),new Vector3(3.12f,.026f,1.818f),2);
    SceneProps.Put("modern-gray-sofa",H(-2,0,-4.218f),.976f,0,true);
    SceneProps.Put("tv-stand-cabinet",H(-2,.004f,-.48f),.587f,180,true);
    SceneProps.Put("flat-screen-tv",H(-2,.597f,-.48f),.946f,0);
    SceneProps.Put("potted-pilea-plant",H(-3.772f,0,-.625f),1.067f,42);
    Oak("소파 옆 협탁",H(-3.733f,.288f,-4.027f),new Vector3(.615f,.572f,.564f),8);
    SceneProps.Put("bedside-table-lamp",H(-3.736f,.575f,-4.024f),.531f);
    Bulb(H(-3.72f,1.031f,-3.967f),2.119f,.58f,new Color(1,.729f,.461f));
    Oak("거실 탁자",H(-2,.487f,-2.973f),new Vector3(1.274f,.058f,.581f),8);
    foreach(float x in new[]{-2.54f,-1.46f})foreach(float z in new[]{-3.191f,-2.759f})
        Oak("탁자 다리",H(x,.242f,z),new Vector3(.066f,.432f,.061f));
    var handset=Box("충전 중인 휴대폰",H(-2,.526f,-2.963f),new Vector3(.088f,.018f,.17f),iron);
    var displayGlass=Box("잠금 화면",H(-2,.537f,-2.963f),new Vector3(.081f,.004f,.159f),new Color(.044f,.101f,.119f));
    HandsetModel.Detail(handset,displayGlass,"19:04");
    DetailModels.Tube("충전선",H(-2,.527f,-3.048f),H(-1.95f,.527f,-3.288f),.005f,chalk,false);
    DetailModels.Tube("충전선",H(-1.95f,.527f,-3.288f),H(-1.85f,.051f,-3.357f),.005f,chalk,false);
    SceneProps.Put("stack-of-books",H(-2.396f,.519f,-2.991f),.215f,11);
    SceneProps.Put("wall-air-conditioner",H(-2,2.519f,-4.686f),.404f);
    SceneProps.Put("wooden-shoe-cabinet",H(-5.073f,.002f,-1.651f),.983f,90,true);
    SceneProps.Put("potted-pilea-plant",H(-5.063f,.99f,-2.103f),.377f,55);
    Panel("현관 방화문",H(-5.39f,1.098f,-.061f),new Vector3(.066f,2.183f,1.101f),teal);
    Panel("전자 도어록",H(-5.332f,1.079f,.336f),new Vector3(.074f,.315f,.1f),iron);
    Panel("현관 손잡이",H(-5.26f,1.021f,.263f),new Vector3(.059f,.043f,.181f),mid);
 }
}
}
