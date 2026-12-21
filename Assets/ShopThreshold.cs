using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class EntranceDetails {
 // Split only the visible shell. Keep its original collision footprint for the street chase.
 internal static void Recess(Transform shell,float cx,float width,float height,float depth,bool reverse=false){
    var render=shell.GetComponent<Renderer>();
    var bounds=render.bounds;
    float face=reverse?bounds.max.z:bounds.min.z;
    int f=reverse?-1:1;
    float h=Mathf.Min(height,bounds.size.y);
    float d=Mathf.Min(depth,bounds.size.z-.01f);
    render.enabled=false;
    void Tile(float x,float y,float z,float w,float tall,float deep){
        if(w<.001f||tall<.001f||deep<.001f)return;
        var slab=Box(shell.name+" 마감",new Vector3(x,y,z),new Vector3(w,tall,deep),opal);
        StreetFinish.Wrap(slab,shell.name.Contains("기단")?"concrete_tiles_02":shell.name.Contains("분식")?"red_bricks_02":"white_plaster_02",2.633f);
    }
    float left=cx-width*.5f,right=cx+width*.5f;
    Tile((left+bounds.min.x)*.5f,bounds.center.y,bounds.center.z,left-bounds.min.x,bounds.size.y,bounds.size.z);
    Tile((right+bounds.max.x)*.5f,bounds.center.y,bounds.center.z,bounds.max.x-right,bounds.size.y,bounds.size.z);
    Tile(cx,bounds.min.y+(h+bounds.size.y)*.5f,bounds.center.z,width,bounds.size.y-h,bounds.size.z);
    Tile(cx,bounds.min.y+h*.5f,face+f*(bounds.size.z+d)*.5f,width,h,bounds.size.z-d);
 }
 static void Counter(System.Func<float,float,float,Vector3> at,float width,bool hot){
    var ledge=Box("테이크아웃 계산대",at(0,.49f,1.97f),new Vector3(width-.122f,.973f,.563f),wood);
    StreetFinish.Wrap(ledge,"oak_veneer_02",1.784f);
    Box("조리대 상판",at(0,1,1.963f),new Vector3(width-.06f,.039f,.628f),trim);
    foreach(float s in new[]{-1f,1f}){
        float u=s*width*.21f;
        Box("조리 용기",at(u,1.063f,1.936f),new Vector3(width*.36f,.077f,.397f),trim);
        if(hot){
           Box("떡볶이 국물",at(u,1.103f,1.936f),new Vector3(width*.334f,.006f,.359f),s<0?new Color(.652f,.124f,.035f):new Color(.649f,.413f,.178f));
           for(int i=0;i<8;i++){
               var pos=at(u+(i%4-1.5f)*.079f,1.114f,1.837f+(i/4)*.158f);
               if(s<0)DetailModels.Tube("밀떡",pos,pos+new Vector3(.043f,.001f,.081f),.027f,new Color(.91f,.329f,.073f),false);
               else DetailModels.Tube("어묵 꼬치",pos,pos+new Vector3(.031f*i-.097f,.261f+.016f*(i%3),.021f),.009f,brass,false);
           }
        }else SceneProps.Put("crusty-bread-loaf",at(u,1.102f,1.94f),.133f,19*s);
    }
    GlassPanel("조리대 위생 유리",at(0,1.268f,1.668f),new Vector3(width-.13f,.492f,.018f));
    Box("조리대 가드",at(0,1.519f,1.668f),new Vector3(width-.095f,.023f,.03f),trim);
 }
 internal static void Foyer(string name,Vector3 at,float width,bool reverse=false){
    float f=reverse?-1:1;
    Vector3 A(float x,float y,float z)=>at+new Vector3(x,y,z*f);
    Color accent=Accent(name);
    var floor=Box("매장 진입 바닥",A(0,-.018f,1.24f),new Vector3(width+.13f,.055f,2.56f),opal);
    StreetFinish.Wrap(floor,"terrazzo_tiles",2.26f);
    Box("진입부 천장",A(0,2.27f,1.24f),new Vector3(width+.131f,.092f,2.52f),opal);
    var recess=Box("안쪽 안내 벽",A(0,1.127f,2.441f),new Vector3(width+.113f,2.28f,.108f),opal);
    StreetFinish.Wrap(recess,"beige_wall_001",2.485f);
    foreach(float s in new[]{-1f,1f}){
        var jamb=Box("출입구 안쪽 석재",A(s*(width*.5f+.042f),1.106f,1.216f),new Vector3(.087f,2.242f,2.42f),trim);
        StreetFinish.Wrap(jamb,"concrete_tiles_02",2.641f);
        Box("전실 금속 몰딩",A(s*(width*.5f-.015f),.091f,1.242f),new Vector3(.027f,.18f,2.405f),frame);
    }
    var rug=Box("흡수 매트",A(0,.025f,.752f),new Vector3(width*.81f,.025f,1.093f),seal);
    InteriorFinish.Apply(rug,0);
    var lip=Box("들어서는 곳 천장등",A(0,2.208f,1.386f),new Vector3(width*.52f,.025f,.28f),opal);
    var light=TexturedMaterial(null,opal);light.EnableKeyword("_EMISSION");light.SetColor("_EmissionColor",new Color(.762f,.711f,.651f));
    lip.GetComponent<Renderer>().sharedMaterial=light;
    bool display=name.Contains("마트")||name.Contains("분식")||name.Contains("제과")||name.Contains("약국")||name.Contains("문방구");
    if(name.Contains("분식")||name.Contains("제과")){
        Counter(A,width,name.Contains("분식"));
    }else if(display){
        Box("입구 진열장",A(0,.388f,2.128f),new Vector3(width*.884f,.747f,.456f),accent);
        for(int i=0;i<2;i++){
            var shelf=Box("진열대",A(0,.786f+i*.337f,2.085f),new Vector3(width*.919f,.043f,.572f),frame);
            StreetFinish.Wrap(shelf,"white_maple_veneer",1.2f);
            for(int j=0;j<5;j++){
                float x=(j-2)*width*.152f;
                float h=.197f+.042f*Mathf.Sin(i+j);
                var box=Box("진열 상품",A(x,.809f+i*.337f+h*.5f,2.009f),new Vector3(.136f,h,.124f),opal);
                if(name.Contains("약국"))Box("의약품 띠",A(x,.896f+i*.337f,1.943f),new Vector3(.137f,.053f,.009f),accent);
                else box.GetComponent<Renderer>().sharedMaterial=InteriorFinish.Label((j+3*i)%8);
            }
        }
    }else{
        var desk=Box("로비 안내대",A(0,.461f,2.105f),new Vector3(width*.774f,.91f,.473f),accent);
        StreetFinish.Wrap(desk,"oak_veneer_02",1.63f);
        Box("안내대 상판",A(0,.936f,2.09f),new Vector3(width*.82f,.059f,.536f),opal);
        Box("모니터 목",A(-.22f,1.049f,2.101f),new Vector3(.068f,.188f,.053f),frame);
        Box("접수 모니터",A(-.22f,1.211f,2.101f),new Vector3(.469f,.275f,.059f),frame);
        SceneProps.Put("potted-pilea-plant",A(.313f,.966f,2.111f),.333f,23);
    }
    Sign(name=="수학 학원"?"출결 안내  ·  상담":name,A(0,1.772f,2.317f),.147f,opal,accent,width*.874f,reverse);
 }
}
}