using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class TutorFinish {
    static readonly Color chalk=new Color(.902f,.898f,.834f),pine=new Color(.116f,.228f,.233f),silver=new Color(.637f,.673f,.664f),ink=new Color(.115f,.143f,.155f);
    static void Letter(string str, Vector3 at,float yaw,float h,Color tint){
        var caption=new GameObject("강의실 "+str).AddComponent<TextMesh>();
        caption.transform.SetParent(BuildParent,true);
        caption.transform.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));
        caption.anchor=TextAnchor.MiddleCenter;caption.font=KoreanFont;caption.fontSize=64;
        caption.characterSize=h/6.4f;caption.text=str;caption.color=tint;
        caption.GetComponent<Renderer>().sharedMaterial=WorldText;
    }
    internal static void Window(float z,float drop){
        const float x=104.27f;
        var pane=Box("복층창 안쪽",new Vector3(x+.01f,1.87f,z),new Vector3(.086f,1.343f,2.44f),silver);
        var cloudy=TexturedMaterial(null,new Color(.705f,.815f,.838f));
        cloudy.EnableKeyword("_EMISSION");cloudy.SetColor("_EmissionColor",new Color(.197f,.261f,.292f));
        pane.GetComponent<Renderer>().sharedMaterial=cloudy;
        EntranceDetails.GlassPanel("학원 복층 유리",new Vector3(x-.082f,1.869f,z),new Vector3(.017f,1.25f,2.382f));
        foreach(int side in new[]{-1,1}){
            Box("학원 창호",new Vector3(x-.076f,1.87f,z+side*1.19f),new Vector3(.138f,1.386f,.069f),silver);
            Box("상하 창틀",new Vector3(x-.076f,1.87f+side*.651f,z),new Vector3(.141f,.055f,2.395f),silver);
            Box("유리 고무패킹",new Vector3(x-.103f,1.87f,z+side*1.146f),new Vector3(.019f,1.265f,.022f),ink);
            Box("창문 손잡이",new Vector3(x-.17f,1.705f,z+side*1.151f),new Vector3(.056f,.216f,.031f),ink);
        }
        Box("창문 가운데 틀",new Vector3(x-.093f,1.87f,z),new Vector3(.131f,1.299f,.055f),silver);
        var sill=Box("창대석",new Vector3(x-.153f,1.165f,z),new Vector3(.377f,.074f,2.572f),chalk);
        StreetFinish.Wrap(sill,"terrazzo_tiles",2.491f);
        Box("블라인드 헤드레일",new Vector3(x-.246f,2.612f,z),new Vector3(.092f,.083f,2.496f),silver);
        int count=Mathf.RoundToInt(drop/.045f);
        for(int i=0;i<count;i++){
            var slat=Box("알루미늄 블라인드",new Vector3(x-.239f,2.551f-.045f*i,z),new Vector3(.062f,.005f,2.376f),chalk);
            slat.rotation=Quaternion.Euler(0,0,31);
        }
        Box("블라인드 하단 레일",new Vector3(x-.242f,2.561f-.045f*count,z),new Vector3(.071f,.017f,2.388f),silver);
        foreach(float dz in new[]{-.934f,.934f,1.211f}){
            float len=dz>1?1:drop;
            Box("조절끈",new Vector3(x-.267f,2.56f-.5f*len,z+dz),new Vector3(.005f,len,.007f),silver);
        }
        Box("조절 손잡이",new Vector3(x-.267f,1.528f,z+1.211f),new Vector3(.022f,.073f,.024f),ink);
    }
    internal static void Classroom(){
        Window(2.53f,.433f);Window(-.72f,.981f);
        SceneProps.Put("potted-pilea-plant",new Vector3(104.09f,1.203f,3.383f),.281f,42);
        Box("수학 자료 게시판",new Vector3(95.746f,1.804f,1.06f),new Vector3(.096f,1.111f,2.741f),silver);
        Box("압축 펠트",new Vector3(95.806f,1.804f,1.06f),new Vector3(.028f,1.056f,2.676f),pine);
        Letter("중등 수학    /    이차함수",new Vector3(95.836f,2.196f,1.06f),-90,.107f,chalk);
        for(int j=-1;j<=1;j++){
            float z=1.06f+j*.834f;
            Box("그래프 학습 자료",new Vector3(95.827f,1.731f,z),new Vector3(.006f,.691f,.634f),chalk);
            Letter(j==0?"y = x²":j<0?"y = −x²":"y = 2x²",new Vector3(95.845f,2.009f,z),-90,.069f,ink);
            Box("좌표 세로축",new Vector3(95.842f,1.661f,z),new Vector3(.003f,.463f,.006f),ink);
            Box("좌표 가로축",new Vector3(95.842f,1.648f,z),new Vector3(.003f,.006f,.54f),ink);
            Vector3 Sample(int i){
                float u=i/9f;
                return new Vector3(95.848f,1.648f+u*u*(j<0?-.19f:.213f),z+u*(j>0?.137f:.196f));
            }
            for(int i=-9;i<9;i++)DetailModels.Tube("포물선",Sample(i),Sample(i+1),.011f,new Color(.725f,.181f,.104f),false);
        }
        Vector3 center=new Vector3(96.391f,2.044f,5.347f);
        Transform Disc(float size,float d,Color col){
            var piece=Shape("교실 시계",PrimitiveType.Cylinder,center-Vector3.forward*d,new Vector3(size,.018f,size),col);
            piece.rotation=Quaternion.Euler(90,0,0);return piece;
        }
        Disc(.435f,0,ink);Disc(.399f,.021f,chalk);
        void Needle(float rad,float length,float width,float offset,float depth,Color tint){
            var p=center+new Vector3(Mathf.Sin(rad)*offset,Mathf.Cos(rad)*offset,-depth);
            Box("시계 눈금",p,new Vector3(width,length,.006f),tint).rotation=Quaternion.Euler(0,0,-rad*Mathf.Rad2Deg);
        }
        for(int i=0;i<12;i++)Needle(i*Mathf.PI/6,.034f,.009f,.167f,.042f,ink);
        Needle(5.5f*Mathf.PI/6,.114f,.017f,.052f,.049f,ink);
        Needle(Mathf.PI,.163f,.009f,.075f,.058f,ink);
        Disc(.026f,.064f,new Color(.672f,.112f,.077f));
    }
}
}