using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class EntranceDetails {
    // Keep the original solid collider so navigation and E interactivity stay in sync.
    internal static void SideCut(Transform shell,float z,float floor,float width,int side,bool apartment){
        var r=shell.GetComponent<Renderer>();
        var b=r.bounds;
        float roof=Mathf.Min(b.max.y,floor+2.31f);
        if(roof<=b.min.y||floor>b.max.y)return;
        r.enabled=false;
        void Strip(float x,float y,float center,float d,float h,float w){
            if(Mathf.Min(d,h,w)<.0005f)return;
            var piece=Box(shell.name+" 출입구 마감",new Vector3(x,y,center),new Vector3(d,h,w),opal);
            if(apartment && h>.52f)EstateFinish.Apply(piece,3);
            else StreetFinish.Wrap(piece,h<.52f?"concrete_tiles_02":"white_plaster_02",2.8f);
        }
        float a=z-width*.5f,c=z+width*.5f;
        Strip(b.center.x,b.center.y,(a+b.min.z)*.5f,b.size.x,b.size.y,a-b.min.z);
        Strip(b.center.x,b.center.y,(c+b.max.z)*.5f,b.size.x,b.size.y,b.max.z-c);
        Strip(b.center.x,(b.max.y+roof)*.5f,z,b.size.x,b.max.y-roof,width);
        Strip(b.center.x-side*1.44f,(roof+b.min.y)*.5f,z,b.size.x-2.88f,roof-b.min.y,width);
    }
    internal static void Passage(string label,Vector3 door,int side,bool apartment,bool shop=false){
        Vector3 A(float along,float y,float inside)=>door+new Vector3(-side*inside,y,along);
        Transform Detail(string n,float u,float y,float d,float w,float h,float depth,Color c)
            =>Box(n,A(u,y,d),new Vector3(depth,h,w),c);
        const float width=1.77f;
        var tile=Detail("전실 바닥",0,-.021f,1.442f,width+.05f,.06f,2.982f,opal);
        StreetFinish.Wrap(tile,"terrazzo_tiles",2.7f);
        Detail("전실 천장",0,2.254f,1.42f,width+.08f,.08f,2.912f,opal);
        foreach(int j in new[]{-1,1}){
            var wall=Detail("현관 석재",j*.916f,1.107f,1.437f,.071f,2.235f,2.89f,opal);
            StreetFinish.Wrap(wall,"beige_wall_001",2.131f);
            Detail("하부 보호대",j*.872f,.119f,1.45f,.023f,.221f,2.86f,frame);
            Detail("상부 간접등",j*.746f,2.183f,1.5f,.053f,.025f,2.8f,Color.white);
        }
        var mat=Detail("발매트",0,.018f,.627f,1.48f,.018f,1.05f,seal);
        InteriorFinish.Apply(mat,0);
        var wallEnd=Detail("현관 안쪽 벽",0,1.124f,2.822f,1.849f,2.294f,.086f,opal);
        StreetFinish.Wrap(wallEnd,shop?"oak_veneer_02":"concrete_tiles_02",2.57f);
        Detail("현관 등기구",0,2.161f,1.581f,.409f,.039f,.391f,frame);
        var light=Detail("현관 조명",0,2.133f,1.581f,.36f,.026f,.34f,Color.white);
        var m=TexturedMaterial(null,opal); m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor",new Color(.92f,.848f,.701f));
        light.GetComponent<Renderer>().sharedMaterial=m;
        if(shop){
            for(int row=0;row<4;row++){
                float y=.52f+.327f*row;
                Detail("매장 진열 선반",0,y,2.522f,1.55f,.04f,.426f,wood);
                for(int j=0;j<8;j++){
                    float h=.15f+.019f*((row+j)%6);
                    Detail("진열 상품",(j-3.5f)*.177f,y+.02f+h*.5f,2.49f,.153f,h,.266f,
                        Color.HSVToRGB((row*.314f+j*.043f)%1,.431f,.83f));
                    Detail("상품 띠",(j-3.5f)*.177f,y+.101f,2.352f,.152f,.049f,.009f,opal);
                }
            }
        }else{
            Detail("우편함 바탕",0,1.111f,2.632f,1.432f,1.006f,.284f,frame);
            for(int row=0;row<5;row++)for(int col=-1;col<=1;col++){
                float y=.726f+row*.192f;
                Detail("우편함",col*.466f,y,2.479f,.457f,.183f,.032f,new Color(.61f,.602f,.552f));
                Detail("투입구",col*.466f,y+.041f,2.459f,.355f,.032f,.01f,seal);
                Detail("호수판",col*.466f-.093f,y-.036f,2.454f,.162f,.057f,.014f,opal);
                Detail("우편함 잠금쇠",col*.466f+.155f,y-.037f,2.452f,.037f,.037f,.014f,frame);
            }
        }
        void Plaque(float y,float d,string text,float w,float h){
            Detail("출입구 표지판",0,y,d,w,h,.064f,shop?wood:frame);
            var t=new GameObject(label+" 글씨").AddComponent<TextMesh>();
            t.transform.SetParent(BuildParent,false);
            t.transform.position=A(0,y,d-.038f);
            t.transform.rotation=Quaternion.Euler(0,-side*90,0);
            t.font=KoreanFont;t.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
            t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=64;
            t.characterSize=h*.528f/6.4f;t.color=Color.white;
        }
        Plaque(1.882f,2.696f,shop?"생활용품":label+"  우편함",1.404f,.244f);
        Plaque(2.37f,-.463f,label,1.776f,.224f);
    }
}
}