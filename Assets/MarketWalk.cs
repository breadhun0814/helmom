using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class MarketWalk {
 const float grade=-1.358f;
 static readonly Color green=new Color(.101f,.234f,.19f),charcoal=new Color(.127f,.16f,.17f),
    bone=new Color(.94f,.894f,.778f),oak=new Color(.524f,.299f,.152f),clay=new Color(.639f,.275f,.163f),
    golden=new Color(.94f,.691f,.235f);
 static Transform Stone(string name,Vector3 c,Vector3 size,string map,int layer=0){
    var t=Box(name,c,size,bone,layer);StreetFinish.Wrap(t,map,2.36f);return t;
 }
 static void TreeWell(float z){
    var p=new Vector3(-12.5f,grade,z);
    Stone("가로수 화강석 보호틀",p+Vector3.up*.169f,new Vector3(2.29f,.342f,1.66f),"concrete_tiles_02",8);
    Box("가로수 흙",p+Vector3.up*.341f,new Vector3(2.079f,.024f,1.448f),new Color(.218f,.161f,.117f));
    StreetTree.Hedge(p+Vector3.up*.501f,new Vector3(1.98f,.454f,1.28f));
    var m=new SchoolMillwork(p);
    for(int i=0;i<3;i++){
        float a=i*2.0944f;
        Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        m.Rod(p+d*.624f+Vector3.up*.33f,p+d*.127f+Vector3.up*1.52f,.039f,oak,9);
    }
    m.Rod(p+Vector3.up*1.4f,p+Vector3.up*1.486f,.174f,charcoal,16);
    m.Done("가로수 삼각 지주",BuildParent);
 }
 static void BusStop(){
    var o=new Vector3(-14.159f,grade,54.56f);
    var shelter=SceneProps.Put("metal-bus-stop-shelter",o,2.53f,-90);
    Bounds bounds=shelter.GetComponent<Renderer>().bounds;
    shelter.position+=new Vector3(o.x-bounds.center.x,grade-bounds.min.y,o.z-bounds.center.z);
    // Keep the road-facing approach open.
    bounds=shelter.GetComponent<Renderer>().bounds;
    Box("승강장 긴의자 경계",o+new Vector3(.27f,.507f,0),new Vector3(.695f,1.013f,bounds.size.z-.07f),charcoal,8).GetComponent<Renderer>().enabled=false;
    Box("승강장 안내판 경계",o+new Vector3(0,1.11f,bounds.extents.z-.047f),new Vector3(bounds.size.x,2.22f,.094f),green,8).GetComponent<Renderer>().enabled=false;
    var sign=new Vector3(-14.57f,grade,51.635f);
    DetailModels.Tube("정류소 표지 기둥",sign,sign+Vector3.up*2.619f,.079f,charcoal);
    Box("정류소 받침",sign+Vector3.up*.114f,new Vector3(.21f,.228f,.21f),charcoal,8);
    Box("정류소 패널",sign+Vector3.up*1.78f,new Vector3(.68f,1.534f,.093f),green);
    Box("버스 노선도",sign+new Vector3(0,1.528f,-.061f),new Vector3(.614f,.96f,.04f),bone);
    foreach(int f in new[]{-1,1}){
        StreetRepair.Letter("은하마트",sign+new Vector3(0,2.307f,f*.06f),.53f,.129f,bone,f>0);
        StreetRepair.Letter("03 - 127",sign+new Vector3(0,2.131f,f*.06f),.392f,.067f,bone,f>0);
    }
    Box("정류소 후면 안내",sign+new Vector3(0,1.527f,.056f),new Vector3(.61f,.96f,.026f),bone);
    for(int i=0;i<3;i++){
        float y=1.851f-i*.296f;
        StreetRepair.Letter(i==0?"721":i==1?"369":"15",sign+new Vector3(0,y,.081f),.525f,.136f,i==0?green:i==1?charcoal:clay,true);
        StreetRepair.Letter(i==0?"근린공원":i==1?"중앙역":"달빛미술관",sign+new Vector3(0,y-.117f,.081f),.492f,.059f,charcoal,true);
    }
    var m=new SchoolMillwork(sign);
    for(int i=0;i<3;i++){
        float v=1.84f-i*.31f;
        m.Piece(sign,.042f,v,-.087f,.414f,.016f,.014f,i==0?green:i==1?charcoal:clay);
        for(int j=0;j<4;j++)m.Piece(sign,-.149f+j*.116f,v,-.097f,.038f,.037f,.016f,oak);
        StreetRepair.Letter(i==0?"721    근린공원":i==1?"369    중앙역":"15    달빛미술관",sign+new Vector3(0,v-.105f,-.099f),.493f,.059f,charcoal);
    }
    for(int i=0;i<4;i++){
        float z=52.232f+i*.325f;
        m.Piece(Vector3.zero,-15.18f,grade+.006f,z,.304f,.012f,.302f,golden);
        for(int j=0;j<9;j++)m.Piece(Vector3.zero,-15.18f+(j%3-1)*.091f,grade+.016f,z+(j/3-1)*.09f,.038f,.01f,.038f,oak);
    }
    m.Done("승강장 점자 블록과 노선도",BuildParent);
 }
 // Individual branching stems and flower heads in one mesh for the front stand.
 static void Bouquet(SchoolMillwork m,Vector3 p,int id){
    var rng=new System.Random(id+981);
    Color petals=id%3==0?new Color(.839f,.277f,.304f):id%3==1?bone:golden;
    m.Rod(p,p+Vector3.up*.286f,.131f,id%2==0?clay:green,12);
    m.Rod(p+Vector3.up*.237f,p+Vector3.up*.274f,.146f,id%2==0?oak:charcoal,12);
    for(int j=0;j<7;j++){
        float a=j*2.398f+id*.67f;
        var d=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
        var end=p+d*(j==0?0:.149f)+Vector3.up*(.557f+.153f*(float)rng.NextDouble());
        m.Rod(p+Vector3.up*.276f,end,.008f,green,5);
        m.Rod(end-Vector3.up*.186f,end-Vector3.up*.091f+d*.096f,.027f,new Color(.23f,.406f,.145f),6);
        for(int k=0;k<5;k++){
            float b=k*1.2566f;
            m.Rod(end,end+new Vector3(Mathf.Sin(b)*.047f,.034f,Mathf.Cos(b)*.047f),.028f,petals,6);
        }
        m.Rod(end,end+Vector3.up*.049f,.023f,oak,6);
    }
 }

 static void Florist(){
    var o=new Vector3(-9.034f,grade,57.63f);
    var m=new SchoolMillwork(o);
    void Part(float x,float y,float z,float w,float h,float d,Color color)=>m.Piece(o,x,y,z,w,h,d,color,.004f);
    void Wood(float x,float y,float z,float w,float h,float d,int layer=0)=>
        Stone("꽃가게 삼목 마감",o+new Vector3(x,y,z),new Vector3(w,h,d),"oak_veneer_02",layer);
    Wood(0,1.37f,1.02f,3.922f,2.74f,.139f,8);
    Wood(1.89f,1.37f,-.043f,.144f,2.74f,1.986f,8);
    Wood(0,.391f,-.897f,3.814f,.782f,.429f,8);
    Wood(-1.89f,.396f,.074f,.135f,.792f,1.719f,8);
    Wood(0,.089f,0,3.73f,.178f,1.979f,9);
    for(int s=-1;s<=1;s+=2){
        Part(s*1.889f,1.551f,-.966f,.127f,1.65f,.142f,green);
        Part(s*1.875f,2.764f,-.093f,.236f,.074f,2.386f,green);
    }
    Part(0,2.883f,0,4.323f,.152f,2.596f,charcoal);
    Part(0,2.529f,-1.045f,4.063f,.548f,.16f,green);
    Part(0,2.74f,-1.133f,4.036f,.023f,.031f,golden);
    StreetRepair.Letter("꽃   이   핀   날",o+new Vector3(-.61f,2.504f,-1.144f),1.789f,.258f,bone);
    StreetRepair.Letter("FLOWERS   &   PLANTS",o+new Vector3(1.072f,2.514f,-1.144f),1.233f,.089f,bone);
    for(int j=0;j<17;j++){
        float x=(j-8)*.241f;
        Box("천막 스트라이프",o+new Vector3(x,2.177f,-1.492f),new Vector3(.241f,.03f,1.011f),j%2==0?clay:bone).rotation=Quaternion.Euler(-14,0,0);
        Part(x,1.989f,-1.975f,.241f,.132f,.028f,j%2==0?clay:bone);
    }
    Part(0,.826f,-.945f,4.02f,.09f,.595f,green);
    for(int j=-3;j<=3;j++)Bouquet(m,o+new Vector3(j*.481f,.871f,-1),j+3);
    Wood(0,.192f,-1.617f,3.22f,.384f,.613f,8);
    for(int i=-2;i<=2;i++)Bouquet(m,o+new Vector3(i*.566f,.384f,-1.636f),i+12);
    for(int j=0;j<2;j++){
        float h=.901f+j*.726f;
        Wood(-.166f,h,.681f,3.28f,.065f,.462f);
        for(int i=-2;i<=2;i++)SceneProps.Put("potted-pilea-plant",o+new Vector3(i*.609f-.17f,h+.036f,.699f),.46f+.061f*((i+2+j)%3),i*46);
    }
    for(int k=-1;k<=1;k++){
        Part(k*.85f,.26f,-1.933f,.384f,.161f,.024f,charcoal);
        StreetRepair.Letter(k<0?"장미  4,000":k==0?"소국  3,000":"프리지아  5,000",o+new Vector3(k*.85f,.26f,-1.953f),.316f,.073f,bone);
    }
    for(int i=-8;i<=8;i++)Part(i*.223f,1.277f,1.109f,.045f,2.55f,.057f,oak);
    Part(0,1.71f,1.172f,2.621f,.674f,.083f,green);
    StreetRepair.Letter("꽃이 핀 날",o+new Vector3(0,1.808f,1.236f),1.58f,.25f,bone,true);
    StreetRepair.Letter("FLOWERS   &   PLANTS",o+new Vector3(0,1.569f,1.236f),1.469f,.091f,bone,true);
    Wood(0,.243f,1.433f,3.927f,.481f,.593f,8);
    StreetTree.Hedge(o+new Vector3(0,.641f,1.431f),new Vector3(3.751f,.533f,.597f));
    m.Done("꽃이 핀 날 · 꽃다발과 천막",BuildParent);
 }
 internal static void Build(){
    Stone("은하마트 맞은편 석판",new Vector3(-10.83f,grade-.076f,62.87f),new Vector3(9.66f,.152f,30.48f),"concrete_tiles_02",9);
    foreach(float z in new[]{49,61.7f,74.4f})TreeWell(z);
    BusStop();Florist();
    var rack=new Vector3(-9.963f,grade,70.48f);
    var rail=new SchoolMillwork(rack);
    for(int i=-2;i<=2;i++){
        var post=rack+Vector3.right*(i*1.057f);
        var bar=post+Vector3.left*.34f;
        rail.Rod(bar+Vector3.back*.712f,bar+Vector3.back*.712f+Vector3.up*.762f,.037f,charcoal,12);
        rail.Rod(bar,bar+Vector3.up*.762f,.037f,charcoal,12);
        rail.Rod(bar+Vector3.up*.762f,bar+Vector3.back*.712f+Vector3.up*.762f,.037f,charcoal,12);
        if(i==1)continue;
        SceneProps.Put("city-commuter-bicycle",post,1.081f+i*.018f,i*3,false);
    }
    Box("자전거 거치대 경계",rack+Vector3.up*.538f,new Vector3(5.199f,1.08f,1.884f),green,8).GetComponent<Renderer>().enabled=false;
    rail.Done("공원 앞 자전거 거치대",BuildParent);
    SceneProps.Put("slatted-park-bench",new Vector3(-9.62f,grade,63.3f),.87f,180,true);
    var m=new SchoolMillwork(new Vector3(-15.5f,grade,63));
    for(int i=0;i<19;i++){
        float z=48.35f+i*1.599f;
        if(Mathf.Abs(z-48.8f)<1.7f||Mathf.Abs(z-66.5f)<1.7f||Mathf.Abs(z-77)<1.7f)continue;
        m.Piece(Vector3.zero,-15.707f,grade-.018f,z,.104f,.095f,1.578f,bone,.008f);
    }
    m.Done("승강장 경계석",BuildParent);
 }
}
}