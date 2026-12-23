using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class LocalInteriors {
    static readonly Color frame=new Color(.17f,.201f,.205f),linen=new Color(.946f,.92f,.857f),
        blue=new Color(.155f,.322f,.416f),sage=new Color(.296f,.492f,.444f),oak=new Color(.59f,.428f,.268f);
    static Transform Part(string name,float x,float y,float z,float w,float h,float d,Color color,bool solid=false){
        var v=Box(name,new Vector3(x,y,z),new Vector3(w,h,d),color,solid?8:0);
        if(color==oak)StoryMaterials.Apply(v,1);
        return v;
    }
    static void Letters(string caption,float x,float y,float z,float size,Color ink){
        var text=new GameObject("실내 안내").AddComponent<TextMesh>();
        text.transform.SetParent(BuildParent,true);text.transform.position=new Vector3(x,y,z);
        text.font=KoreanFont;text.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
        text.text=caption;text.characterSize=size/6.4f;text.fontSize=64;text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=ink;
    }
    internal static void Suspend(Transform root){
        foreach(var mesh in root.GetComponentsInChildren<MeshRenderer>(true)){
            if(!mesh.name.EndsWith(" 간판")||mesh.transform.localScale.x<1.22f)continue;
            var b=mesh.bounds;
            if(b.center.z>7.16f||b.center.z< -7.1f||b.center.y<1.52f||b.max.y>2.794f)continue;
            float h=2.888f-b.max.y;
            foreach(float sign in new[]{-1,1})Part("안내판 천장 지지대",b.center.x+b.size.x*.384f*sign,b.max.y+h*.5f,b.center.z,.017f,h,.017f,frame);
        }
    }
    internal static void Academy(float x){
        Part("학원 별관 판서대",x-4.12f,1.665f,7.285f,5.77f,1.514f,.158f,frame);
        Part("분필 칠판",x-4.12f,1.665f,7.191f,5.609f,1.379f,.038f,new Color(.096f,.204f,.174f));
        Part("분필 선반",x-4.12f,.934f,7.093f,5.764f,.08f,.221f,oak);
        Letters("제 3 강     이차방정식의 해",x-4.949f,2.045f,7.166f,.173f,linen);
        Letters("x² − 5x + 6 = 0\n(x − 2)(x − 3) = 0",x-4.711f,1.548f,7.165f,.194f,linen);
        Letters("복습 과제\n교재 42 ~ 45쪽",x-2.493f,1.626f,7.164f,.153f,new Color(1,.872f,.61f));
        Part("교사용 강연대",x-1.913f,.507f,5.372f,1.114f,1.014f,.619f,oak,true);
        Part("교사용 강연대 상판",x-1.913f,1.052f,5.372f,1.2f,.076f,.69f,frame);
        for(int row=0;row<4;row++)for(int col=0;col<3;col++){
            float dx=x-6.302f+col*1.866f,dz=-3.74f+row*2.41f;
            SchoolInterior.Desk(dx,dz,.741f,.866f,.534f);
            SchoolInterior.Chair(dx,dz-.677f);
            var stop=new GameObject("별관 책걸상 충돌");stop.layer=8;stop.transform.SetParent(BuildParent,true);
            stop.transform.position=new Vector3(dx,.39f,dz-.311f);
            stop.AddComponent<BoxCollider>().size=new Vector3(.88f,.78f,1.331f);
            if((row+col)%3==0)continue;
            Part("개인용 연습장",dx-.096f,.776f,dz,.278f,.017f,.334f,linen).rotation=Quaternion.Euler(0,3*row-col*8,0);
            Part("필기구",dx+.194f,.778f,dz,.018f,.018f,.165f,row%2==0?blue:frame).rotation=Quaternion.Euler(0,row*18,0);
        }
        Sign("은하 수학    별관  /  개별 상담",new Vector3(x+4.852f,2.21f,7.31f),.195f,linen,blue,4.669f);
        SceneProps.Put("office-water-cooler",new Vector3(x+6.694f,0,6.197f),1.346f,210,true);
    }
    internal static void Clinic(float x){
        var sections=new[]{new Vector3(x-5.028f,0,3.86f),new Vector3(x-5.028f,0,-2.782f)};
        foreach(var pos in sections){
            Part("진료실 간벽",pos.x,1.32f,pos.z-2.209f,5.706f,2.64f,.131f,linen,true);
            Part("진료실 유리 띠",pos.x,1.601f,pos.z-2.287f,5.716f,.159f,.037f,sage);
            Part("진료실 하단 벽 보호판",pos.x,.56f,pos.z-2.29f,5.706f,1.12f,.035f,sage);
            Part("유리문 고정틀",x-2.202f,1.289f,pos.z-1.552f,.115f,2.579f,1.36f,frame,true);
            for(int i=0;i<2;i++)Part("진료실 안내 용지",pos.x+1.063f+i*.46f,1.477f,pos.z-2.323f,.333f,.477f,.012f,linen);
            string title=pos.z>0?"02   처치실":"01   진료실";
            Letters(title,pos.x-1.265f,1.859f,pos.z-2.328f,.214f,frame);
        }
        SceneProps.Put("adjustable-hospital-bed",new Vector3(x-5.736f,0,3.62f),1.184f,180,true);
        SceneProps.Put("metal-medicine-cabinet",new Vector3(x-6.223f,0,6.814f),1.883f,180,true);
        SceneProps.Put("metal-medicine-cabinet",new Vector3(x-7.212f,0,-2.68f),1.882f,90,true);
        SceneProps.Put("office-desk-chair",new Vector3(x-4.829f,0,-1.76f),1.14f,180,true);
        SceneProps.Put("office-desk-chair",new Vector3(x-4.662f,0,-3.984f),.924f,20,true);
        Part("진찰실 책상",x-4.66f,.759f,-2.874f,2.393f,.074f,.857f,linen,true);
        for(int j=-1;j<=1;j+=2)Part("진찰실 책상 서랍",x-4.66f+j*.94f,.355f,-2.874f,.436f,.71f,.789f,linen,true);
        Part("진료화면 받침대",x-5.012f,.94f,-2.843f,.095f,.306f,.072f,frame);
        Part("의사용 진료화면",x-5.012f,1.208f,-2.843f,.59f,.393f,.067f,frame);
        Part("원무과 창구",x-.454f,.501f,4.709f,2.043f,1.002f,.684f,sage,true);
        Part("원무과 대리석",x-.454f,1.033f,4.709f,2.11f,.061f,.778f,linen);
        Letters("접수    ·    수납",x-.454f,.673f,4.351f,.129f,linen);
        Part("대기 번호판",x-.575f,2.118f,7.277f,2.438f,.773f,.122f,frame);
        Letters("접수   012         진료   008",x-.575f,2.116f,7.209f,.131f,new Color(.933f,.875f,.643f));
    }
}
}