using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class ClassFurniture {
    static Material fabric,backPanel;
    static Mesh bent;
    static readonly Color steel=new Color(.301f,.327f,.325f),rubber=new Color(.103f,.117f,.125f);
    static readonly Color[] covers={new Color(.139f,.245f,.28f),new Color(.593f,.241f,.161f),new Color(.363f,.445f,.319f),new Color(.753f,.597f,.247f)};
    static int Seed(float x,float z)=>Mathf.Abs(Mathf.RoundToInt(x*23)+Mathf.RoundToInt(z*13)*7);
    static void Upholster(Transform piece,bool back){
        InteriorFinish.Round(piece,back?.026f:.024f);
        StreetFinish.Veneer(piece,"rough_linen",.396f);
        var renderer=piece.GetComponent<Renderer>();
        if(fabric==null){
            fabric=new Material(renderer.sharedMaterial){color=new Color(.423f,.52f,.549f)};
            fabric.SetFloat("_BumpScale",.311f);
            backPanel=new Material(fabric){color=new Color(.268f,.339f,.356f)};
        }
        renderer.sharedMaterial=back?backPanel:fabric;
        if(!back)return;
        var filter=piece.GetComponent<MeshFilter>();
        if(bent==null){
            bent=Object.Instantiate(filter.sharedMesh);
            var vertices=bent.vertices;
            for(int i=0;i<vertices.Length;i++){
                var v=vertices[i];
                v.z+=.428f*v.x*v.x-.286f*v.y*v.y;
                v.x*=1-.103f*Mathf.InverseLerp(.073f,.154f,Mathf.Abs(v.y));
                v.y-=.179f*v.x*v.x;
                vertices[i]=v;
            }
            bent.vertices=vertices;bent.RecalculateNormals();bent.RecalculateTangents();bent.RecalculateBounds();
        }
        filter.sharedMesh=bent;
    }
    internal static void Academy(float x,float z,bool playerSeat){
        int seed=Seed(x,z);
        var seat=Box("학원 쿠션 좌판",new Vector3(x,.431f,z-.663f),new Vector3(.454f,.063f,.366f),rubber,playerSeat?0:8);
        Upholster(seat,false);
        var back=Box("허리 곡선 등받이",new Vector3(x,.735f,z-.923f),new Vector3(.46f,.308f,.056f),rubber);
        back.rotation=Quaternion.Euler(-5,0,0);Upholster(back,true);
        var basePlate=Box("성형 좌판 하부",new Vector3(x,.396f,z-.66f),new Vector3(.458f,.026f,.368f),rubber);
        InteriorFinish.Round(basePlate,.012f);
        foreach(int s in new[]{-1,1}){
            float px=x+s*.175f;
            DetailModels.Tube("등받이 강관",new Vector3(px,.383f,z-.809f),new Vector3(px,.691f,z-.933f),.025f,steel);
            DetailModels.Tube("좌판 하부 프레임",new Vector3(px,.381f,z-.81f),new Vector3(px,.381f,z-.515f),.026f,steel);
            foreach(int way in new[]{-1,1}){
                var bottom=new Vector3(x+s*.189f,.021f,z-.663f+way*.164f);
                DetailModels.Tube("분체도장 의자 다리",bottom,new Vector3(px,.391f,z-.661f+way*.132f),.025f,steel);
                Shape("미끄럼 방지 캡",PrimitiveType.Cylinder,bottom,new Vector3(.033f,.022f,.033f),rubber);
                var foot=new Vector3(x+s*.48f,.015f,z+way*.23f);
                Shape("책상 수평 조절발",PrimitiveType.Cylinder,foot,new Vector3(.052f,.017f,.052f),rubber);
            }
            foreach(float y in new[]{.646f,.731f})
                Shape("강관 고정 리벳",PrimitiveType.Sphere,new Vector3(px,y,z-.937f),new Vector3(.013f,.013f,.01f),steel);
        }
        var edge=Box("마감 띠",new Vector3(x,.721f,z),new Vector3(1.125f,.019f,.576f),rubber);
        InteriorFinish.Round(edge,.008f);
        DetailModels.Tube("책상 보강 강관",new Vector3(x-.48f,.294f,z+.23f),new Vector3(x+.48f,.294f,z+.23f),.025f,steel);
        if(!playerSeat&&x<104&&seed%3!=0){
            float side=seed%2==0?-1:1;
            SceneProps.Put("school-backpack",new Vector3(x+side*.361f,.004f,z-.065f),.414f,147+seed%42);
        }
        if(x<104){
            PencilCase(new Vector3(x+(seed%2==0?.414f:-.428f),.761f,z-.058f),seed);
            if(seed%3==0)Drink(new Vector3(x+.473f,.76f,z+.179f),seed);
        }
    }
    internal static void PencilCase(Vector3 p,int seed){
        var obj=Box("지퍼 필통",p+Vector3.up*.026f,new Vector3(.079f,.05f,.201f),covers[seed%4]);
        InteriorFinish.Round(obj,.02f);
        obj.rotation=Quaternion.Euler(0,-13+seed%29,0);
        var a=obj.TransformPoint(0,.025f,-.081f);var b=obj.TransformPoint(0,.025f,.081f);
        DetailModels.Tube("필통 지퍼",a,b,.004f,steel,false);
        DetailModels.Tube("지퍼 고리",a,a+obj.forward*.024f+Vector3.up*.004f,.008f,steel,true);
    }
    internal static void Drink(Vector3 p,int seed){
        var color=covers[(seed+1)%4];
        Shape("보온병",PrimitiveType.Cylinder,p+Vector3.up*.097f,new Vector3(.073f,.097f,.073f),color);
        Shape("스테인리스 테두리",PrimitiveType.Cylinder,p+Vector3.up*.196f,new Vector3(.074f,.004f,.074f),steel);
        Shape("보온병 뚜껑",PrimitiveType.Cylinder,p+Vector3.up*.217f,new Vector3(.073f,.018f,.073f),rubber);
    }
}
}