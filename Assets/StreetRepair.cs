using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class StreetRepair {
    static readonly Color dark=new Color(.115f,.144f,.157f), zinc=new Color(.424f,.471f,.48f),
        ivory=new Color(.91f,.892f,.816f),gold=new Color(.941f,.653f,.181f),stone=new Color(.60f,.591f,.56f);
    static Transform Part(string name,float x,float y,float z,float w,float h,float d,Color c,int layer=0)
        =>Box(name,new Vector3(x,y,z),new Vector3(w,h,d),c,layer);
    internal static void Build(){
        foreach(int s in new[]{-1,1}){
            var curb=Part("남단 화단 옹벽",s*33.85f,-.817f,19.288f,41.46f,1.28f,.376f,stone,8);
            StreetFinish.Wrap(curb,"concrete_tiles_02",2.09f);
            Part("화단 두겁석",s*33.85f,-.155f,19.287f,41.46f,.099f,.462f,ivory);
            var border=Part("측면 난간 기초",s*54.49f,-.98f,69.758f,.352f,1.06f,100.996f,stone,8);
            StreetFinish.Wrap(border,"concrete_tiles_02",2.13f);
            for(int a=0;a<13;a++){
                float x=s*(14.785f+a*3.18f);
                Part("담장 줄눈",x,-.83f,19.482f,.019f,1.223f,.015f,dark);
                if(a>2)StreetTree.Hedge(new Vector3(x,.059f,18.89f),new Vector3(3.1f,.79f,.841f));
                if(a>=6&&a%2==0)StreetTree.Build(x,17.2f,-1.64f,5.22f+a*.146f);
            }
            for(int a=0;a<10;a++){
                float z=24.885f+a*10.41f;
                StreetTree.Hedge(new Vector3(s*55.16f,-.488f,z),new Vector3(1.48f,2.039f,10.48f));
                StreetTree.Build(s*57.09f,z,-1.58f,6.11f+a%3);
                var side=Part("가로변 배경동",s*(64.6f+a%2),4.61f,z,9.67f,13.03f,9.93f,stone);
                StreetFinish.Wrap(side,a%2==1?"red_bricks_02":"white_plaster_02",3.15f);
                for(int j=0;j<4;j++){
                    Part("배경동 창호",s*(59.71f+a%2),.591f+3*j,z,.15f,1.49f,8.32f,dark);
                    for(int k=-1;k<=1;k++)Part("창호 분할",s*(59.61f+a%2),.591f+3*j,z+k*2.09f,.068f,1.518f,.123f,stone);
                }
            }
            for(int a=0;a<3;a++){
                float x=s*(29.6f+10.22f*a),y=6.8f+3*(a%2);
                var shell=Part("담장 너머 다세대",x,y*.5f-1.71f,9.3f,9.57f,y,8.03f,stone);
                StreetFinish.Wrap(shell,a==0?"red_bricks_02":"white_plaster_02",2.164f);
                for(int l=0;l<2+a%2;l++){
                    for(int k=-1;k<=1;k++){
                        float u=x+k*3.04f,v=.2f+l*3;
                        Part("주택 창틀",u,v,13.34f,2.28f,1.68f,.094f,dark);
                        Part("유리",u,v,13.402f,2.148f,1.513f,.049f,new Color(.276f,.37f,.401f));
                        Part("미서기창",u,v,13.444f,.05f,1.523f,.046f,zinc);
                        Part("빗물받이",u,v-.832f,13.402f,2.44f,.074f,.24f,ivory);
                    }
                }
            }
        }
        var end=Part("서쪽 주택 연결 담장",-14.215f,-.04f,15.839f,.419f,2.86f,6.745f,stone,8);
        StreetFinish.Wrap(end,"red_bricks_02",1.946f);
        Part("골목 담장 두겁",-14.215f,1.413f,15.84f,.53f,.119f,6.745f,stone);
        for(int i=0;i<3;i++)Part("벽돌 기둥",-14.163f,.024f,12.7f+i*3.075f,.52f,3.018f,.361f,stone);
        for(int i=0;i<2;i++){
            float x=5.58f+i*3.207f;
            Part("분식집 뒤편 빗물관",x,1.326f,-4.008f,.092f,2.65f,.108f,zinc);
            for(int j=0;j<3;j++)Part("고정구",x,.46f+j*.896f,-3.985f,.156f,.035f,.16f,dark);
        }
        for(int i=0;i<2;i++){
            float x=6.387f+i*1.544f;
            Part("분식 조리실 환기창",x,1.812f,-4.02f,1.297f,.703f,.092f,dark);
            for(int j=0;j<7;j++)Part("알루미늄 환기 날개",x,1.547f+.086f*j,-3.951f,1.217f,.044f,.12f,zinc).Rotate(20,0,0);
            Part("환기구 빗물 차양",x,2.208f,-3.851f,1.409f,.053f,.449f,stone).Rotate(9,0,0);
        }

        Direction(-33.8f,19.29f,"은하로   27길", "←  은하마트    ·    아파트 단지  →");
        Direction(26.9f,19.29f,"은하로   28길","←  중앙 놀이터    ·    미술관  →");
    }
    static void Direction(float x,float z,string line,string sub){
        foreach(int s in new[]{-1,1}){
            Part("도로명 지주",x+s*1.01f,1.069f,z,.071f,2.49f,.068f,zinc);
            Part("지주 받침",x+s*1.01f,-.036f,z,.16f,.136f,.165f,dark);
        }
        var p=new Vector3(x,1.865f,z+.107f);
        Part("노선 표지",x,p.y,p.z,3.257f,.827f,.1f,ivory);
        Part("도로명 반사 시트",x,p.y,p.z+.055f,3.19f,.748f,.018f,new Color(.06f,.221f,.385f));
        Letter(line,p+new Vector3(0,.137f,.073f),2.89f,.272f,ivory,true);
        Letter(sub,p+new Vector3(0,-.182f,.073f),2.84f,.184f,ivory,true);
    }
    internal static void Letter(string label,Vector3 at,float width,float height,Color color,bool reverse=false){
        var text=new GameObject(label).AddComponent<TextMesh>();
        if(BuildParent!=null)text.transform.SetParent(BuildParent,true);
        text.transform.position=at;text.font=KoreanFont;text.fontSize=96;text.characterSize=.035f;text.anchor=TextAnchor.MiddleCenter;
        text.color=color;text.text=label;text.fontStyle=FontStyle.Bold;
        var renderer=text.GetComponent<MeshRenderer>();renderer.sharedMaterial=WorldText;
        var b=renderer.bounds.size;
        text.transform.localScale*=Mathf.Min(width/Mathf.Max(.01f,b.x),height/Mathf.Max(.01f,b.y));
        if(reverse)text.transform.rotation=Quaternion.Euler(0,180,0);
    }
    internal static void Fascia(int id,string name,Vector3 p,Color c){
        float x=p.x,y=p.y,z=p.z;
        Part("절곡 알루미늄 간판",x,y,z,4.734f,.465f,.119f,dark);
        Part("무광 채색 패널",x,y,z-.071f,4.663f,.404f,.029f,c);
        Part("벽면 누수 방지 상판",x,y+.248f,z+.081f,4.776f,.034f,.496f,zinc);
        Part("광원 확산판",x,y-.238f,z+.063f,4.233f,.022f,.109f,ivory);
        string code=id switch{4=>"MARKET",5=>"OFFICE",6=>"LIBRARY",7=>"CLINIC",8=>"LAUNDRY",9=>"STORAGE",10=>"MATH",18=>"GALLERY",19=>"BAKERY",20=>"COFFEE",_=>"PHARMACY"};
        Letter(id==4?"주 출 입 구":name,new Vector3(x-.212f,y,z-.102f),2.74f,.289f,ivory);
        Letter(code,new Vector3(x+1.737f,y,z-.102f),.851f,.126f,ivory);
        Part("분리선",x+1.18f,y,z-.099f,.012f,.257f,.019f,ivory);
        for(int a=0;a<3;a++)Part("상점 문장",x-1.969f+.091f*a,y-.061f+.032f*a,z-.104f,.061f,.11f+.065f*a,.031f,a==2?gold:ivory);
        foreach(int s in new[]{-1,1})Part("후면 앵커",x+s*1.663f,y+.09f,z+.337f,.088f,.114f,.57f,zinc);
    }
}
}