using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class UrbanEdge {
    static readonly Color metal=new Color(.301f,.326f,.332f),graphite=new Color(.115f,.137f,.149f),
        glass=new Color(.222f,.313f,.359f),concrete=new Color(.623f,.633f,.61f),ivory=new Color(.88f,.854f,.776f);
    static Transform Slab(string n,Vector3 p,float w,float h,float d,Color c,int layer=0)=>Box(n,p,new Vector3(w,h,d),c,layer);
    internal static void Flanks(float x,float z,float w,float d,int floors,int kind,int site){
        foreach(int side in new[]{-1,1}){
            var corner=new Vector3(x+side*w*.5f,-1.4f,z+.24f);
            Vector3 At(float u,float v,float h)=>corner+new Vector3(side*u,h,v);
            void Face(string n,float u,float v,float h,float dep,float len,float high,Color c){
                var part=Slab(n,At(u,v,h),dep,high,len,c);if(n=="이중 유리")WindowLight.Fit(part);
            }
            float inset=d*.5f-.69f;
            Face("측면 기단",.026f,0,.329f,.062f,d-.542f,.658f,metal);
            Face("측면 방수 코핑",.027f,0,.663f,.089f,d-.568f,.048f,ivory);
            int count=Mathf.Max(1,Mathf.FloorToInt((d-1.07f)/3.05f));
            for(int level=0;level<floors;level++){
                float y=level*3.15f+1.742f;
                for(int i=0;i<count;i++){
                    float pos=(i-.5f*(count-1))*(d-1.126f)/count;
                    if(i==0&&level==0&&d>8&&kind!=5){
                        Face("관리용 점검문",.038f,pos,1.081f,.082f,1.219f,2.162f,graphite);
                        Face("철제 점검문 안쪽",.084f,pos,1.048f,.025f,1.111f,2.094f,metal);
                        for(int k=0;k<6;k++)Face("환기 루버",.105f,pos,.22f+k*.067f,.05f,.79f,.029f,graphite);
                        Face("비상문 레버",.139f,pos+.371f,1.024f,.076f,.157f,.034f,ivory);
                        Face("점검문 등받이",.113f,pos,2.31f,.27f,.54f,.088f,metal);
                        Face("벽등",.113f,pos,2.252f,.18f,.352f,.04f,ivory);
                        continue;
                    }
                    float len=d<7?2.64f:2.151f;
                    Face("측면 창호 프레임",.033f,pos,y,.08f,len,1.475f,graphite);
                    Face("이중 유리",.076f,pos,y,.025f,len-.096f,1.371f,(site+level+i)%4==0?new Color(.362f,.432f,.45f):glass);
                    Face("상하 창호 분할",.105f,pos,y+.332f,.031f,len-.082f,.048f,metal);
                    Face("창호 중앙 프레임",.105f,pos,y,.039f,.047f,1.376f,metal);
                    Face("석재 물끊기",.11f,pos,y-.778f,.249f,len+.145f,.086f,concrete);
                    if(level==0&&(site+i)%2==1){
                        for(int k=0;k<5;k++)
                            Face("롤 블라인드 하단",.103f,pos-.24f,y+.31f-k*.094f,.011f,len-.75f,.043f,concrete);
                    }
                }
                Face("콘크리트 층띠",.039f,0,y+1.264f,.102f,d-.49f,.169f,concrete);
            }
            var a=At(.117f,inset,.142f);
            DetailModels.Tube("옥상 우수 배관",a,a+Vector3.up*(floors*3.15f-.12f),.105f,metal);
            for(int k=0;k<floors*2;k++)Face("배관 고정구",.081f,inset,.312f+1.55f*k,.189f,.131f,.052f,graphite);
            if(d>9&&site%2==0){
                var p=At(.282f,-inset,2.668f);
                Slab("실외기 케이스",p,.45f,.634f,.88f,ivory);
                var fan=Shape("실외기 팬",PrimitiveType.Cylinder,p+Vector3.right*side*.232f,new Vector3(.478f,.013f,.478f),graphite);
                fan.rotation=Quaternion.Euler(0,0,90);
                for(int k=-4;k<=4;k++)Slab("팬 덮개",p+new Vector3(side*.254f,k*.052f,0),.013f,.009f,.46f,concrete);
                foreach(float delta in new[]{-.253f,.253f})Slab("실외기 받침",p+new Vector3(0,-.34f,delta),.54f,.066f,.062f,metal);
            }
        }
    }
    internal static void North(){
        // All scenery past the rear crossing stays behind the gameplay boundary.
        Slab("도시 끝 차도",new Vector3(0,-1.589f,147),162,.26f,44,metal);
        foreach(int s in new[]{-1,1}){
            var pillar=Slab("후문 문주",new Vector3(s*1.891f,.014f,118.79f),.24f,2.823f,.235f,concrete,8);
            StreetFinish.Wrap(pillar,"concrete_tiles_02",1.452f);
            Slab("후문 설비함",new Vector3(s*1.89f,-.877f,118.64f),.316f,.969f,.14f,metal);
            Slab("후문 기둥 조명",new Vector3(s*1.886f,.351f,118.649f),.114f,.773f,.041f,ivory);
        }
        Slab("후문 차양",new Vector3(0,1.656f,118.746f),4.62f,.166f,.796f,metal);
        for(int j=-5;j<=5;j++){
            float x=j*13.482f,z=136+(j*j%3)*5.113f;
            int stories=3+(j*j+3*j+9)%6;
            float height=stories*3.061f;
            var building=Slab("건너편 주거동",new Vector3(x,height*.5f-1.73f,z),12.277f,height,11.651f,concrete);
            StreetFinish.Wrap(building,j%3==2?"red_bricks_02":"white_plaster_02",3.452f);
            for(int k=0;k<stories;k++){
                float y=k*3.061f;
                Slab("아파트 발코니창",new Vector3(x,y,z-5.885f),10.818f,1.56f,.161f,j%2==0?glass:graphite);
                Slab("베란다 턱",new Vector3(x,y-.85f,z-5.97f),11.028f,.133f,.329f,concrete);
                for(int n=-2;n<=2;n++)
                    Slab("선홈대",new Vector3(x+n*2.122f,y,z-5.995f),n==0?.516f:.122f,1.59f,.132f,ivory);
            }
            Slab("옥상 기계실",new Vector3(x+2.641f,height-1.024f,z),4.64f,1.83f,4.56f,metal);
        }
        for(int j=-7;j<=7;j++){
            float x=j*7.168f;
            if(j==0)continue;
            StreetTree.Build(x,124.875f,-1.396f,4.979f+(j*j%3)*.788f);
        }
    }
}
}
