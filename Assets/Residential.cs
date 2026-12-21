using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class Residential {
    static readonly Color basalt=new Color(.121f,.144f,.152f),linen=new Color(.872f,.844f,.773f),steel=new Color(.56f,.572f,.554f);
    static readonly Color[] palette={new Color(.286f,.398f,.359f),new Color(.309f,.356f,.443f),new Color(.365f,.271f,.228f),new Color(.428f,.463f,.46f)};
    internal static void SuiteWing(float x,int site){
        Color door=palette[site%4];
        void Part(string name,float u,float y,float z,float w,float h,float d,Color tint,bool solid=false,int material=-1){
            var obj=Box(name,new Vector3(x+u,y,z),new Vector3(w,h,d),tint,solid?8:0);
            if(material>=0)obj.GetComponent<MeshRenderer>().sharedMaterial=SchoolMaterials.Get(material);
        }
        void Label(string word,Vector3 at,float size){
            var text=new GameObject(word).AddComponent<TextMesh>();text.transform.SetParent(BuildParent,false);
            text.transform.SetPositionAndRotation(at,Quaternion.Euler(0,-90,0));
            text.font=KoreanFont;text.fontSize=64;text.characterSize=size/6.4f;
            text.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
            text.anchor=TextAnchor.MiddleCenter;text.color=Color.white;text.text=word;
        }
        const float wall=-4.23f;
        float last=-7.43f;
        void Bay(float start,float end){
            float pos=(start+end)*.5f,len=end-start;
            Part("세대 외벽",wall,1.454f,pos,.181f,2.91f,len,linen,true);
            Part("공용부 보호판",wall+.093f,.491f,pos,.016f,.982f,len,door);
            Part("보호판 상단",wall+.111f,.994f,pos,.032f,.036f,len,steel);
            Part("복도 걸레받이",wall+.111f,.066f,pos,.033f,.132f,len,basalt);
        }
        for(int i=0;i<3;i++){
            float z=-5+i*4.98f;
            Bay(last,z-.655f);last=z+.655f;
            if(i>0)Part("세대 경계벽",-6.09f,1.45f,z-2.49f,3.715f,2.904f,.156f,linen,true);
            Part("세대 출입구 상부",wall,2.548f,z,.18f,.717f,1.31f,linen,true);
            for(int side=-1;side<=1;side+=2)
                Part("방화문 프레임",wall,1.102f,z+side*.626f,.22f,2.206f,.06f,basalt,true);
            Part("방화문 상단",wall,2.174f,z,.226f,.066f,1.211f,basalt);
            Part("현관 문짝",-4.944f,1.06f,z-.62f,1.19f,2.12f,.076f,door,true);
            foreach(int face in new[]{-1,1}){
                Part("문틀 채움 고무",-4.343f,1.056f,z-.62f+face*.045f,.044f,2.096f,.019f,basalt);
                Part("레버 사각 베이스",-5.417f,1.046f,z-.62f+face*.051f,.073f,.144f,.024f,basalt);
                Part("현관 레버",-5.336f,1.042f,z-.62f+face*.108f,.202f,.035f,.041f,steel);
                Part("잠금장치",-5.42f,1.045f,z-.62f+face*.075f,.035f,.034f,.065f,steel);
                Part("도어뷰어",-4.955f,1.522f,z-.62f+face*.043f,.035f,.035f,.015f,basalt);
                Part("도어뷰어 렌즈",-4.955f,1.522f,z-.62f+face*.052f,.016f,.016f,.009f,steel);
            }
            foreach(float y in new[]{.22f,1.1f,1.956f}){
                Part("문 경첩",-4.342f,y,z-.583f,.03f,.113f,.052f,steel);
                Part("경첩 핀",-4.343f,y,z-.559f,.026f,.141f,.028f,basalt);
            }
            Part("도어 클로저",-4.514f,2.01f,z-.547f,.276f,.102f,.069f,steel);
            Part("방화문 문턱",-4.23f,.013f,z,.219f,.024f,1.188f,steel);
            Part("복도등 케이스",wall+.147f,2.443f,z,.128f,.179f,.426f,basalt);
            Part("세대 조명",wall+.212f,2.446f,z,.022f,.133f,.347f,linen);
            Part("도어록 단말기",-5.425f,1.23f,z-.681f,.114f,.214f,.043f,basalt);
            for(int button=0;button<9;button++)
                Part("현관 키패드",-5.457f+button%3*.032f,1.197f+button/3*.032f,z-.706f,.021f,.015f,.009f,steel);
            Part("호수 명판",wall+.129f,1.656f,z+.976f,.059f,.19f,.43f,basalt);
            Label((101+i).ToString(),new Vector3(x+wall+.163f,1.656f,z+.976f),.119f);
            Part("공동 인터폰",wall+.13f,1.376f,z+.978f,.063f,.247f,.165f,basalt);
            Part("호출 버튼",wall+.17f,1.328f,z+.978f,.024f,.043f,.051f,steel);
            Part("현관 매트",-4.925f,.013f,z,1.062f,.015f,1.056f,door);
            Part("내부 마루",-6.096f,.006f,z,3.431f,.01f,4.778f,linen,false,0);
            Part("세대 창호",-7.862f,1.629f,z,.109f,1.534f,2.153f,basalt);
            for(int pane=-1;pane<=1;pane+=2)Part("방충망 안쪽 반투명 유리",-7.791f,1.644f,z+.517f*pane,.042f,1.403f,.953f,new Color(.563f,.66f,.698f));
            for(int k=0;k<6;k++)Part("롤스크린",-7.716f,2.357f-k*.068f,z,.071f,.055f,2.152f,linen);
            Part("세대 간접등",-6.127f,2.831f,z,.83f,.087f,.557f,Color.white);
            var lamp=new GameObject("세대 생활 조명").AddComponent<Light>();lamp.transform.SetParent(BuildParent,true);
            lamp.transform.position=new Vector3(x-6.23f,2.252f,z);lamp.range=3.41f;lamp.intensity=.54f;lamp.color=new Color(1,.867f,.694f);
            void Model(string key,float u,float v,float height,float yaw,bool solid=true,float y=.011f){
                SceneProps.Put(key,new Vector3(x+u,y,z+v),height,yaw,solid);
            }
            switch((i+site)%3){
                case 0:
                    Model("double-bed-with-headboard",-6.54f,1.187f,.939f,180);
                    Model("sliding-door-wardrobe",-6.356f,-1.955f,1.92f,0);
                    break;
                case 1:
                    Model("modern-gray-sofa",-6.247f,1.73f,.796f,180);
                    Model("tv-stand-cabinet",-6.358f,-1.985f,.528f,0);
                    Part("거실 모니터",-6.35f,1.164f,z-2.235f,1.324f,.796f,.083f,basalt);
                    Model("potted-pilea-plant",-7.256f,-1.117f,.733f,25,false);
                    break;
                case 2:
                    Model("wooden-shoe-cabinet",-6.606f,1.997f,.878f,180);
                    Model("office-desk-chair",-6.301f,-.648f,.958f,0);
                    Part("서재 책상",-6.302f,.747f,z-1.655f,1.842f,.069f,.743f,linen,true,1);
                    for(int s=-1;s<=1;s+=2)Part("책상 다리",-6.302f+s*.821f,.358f,z-1.655f,.081f,.717f,.68f,basalt,true);
                    Model("bedside-table-lamp",-6.899f,-1.704f,.449f,0,false,.784f);
                    break;
            }
        }
        Bay(last,7.411f);
    }
}
}
