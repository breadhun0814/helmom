using UnityEngine;
namespace Sightline {
internal static class LaundryFinish {
    static readonly Color seal=new Color(.044f,.057f,.062f),metal=new Color(.66f,.70f,.71f),
        trim=new Color(.28f,.33f,.35f),glass=new Color(.085f,.145f,.18f),porcelain=new Color(.87f,.88f,.86f),
        lamp=new Color(.2f,.91f,.82f),gold=new Color(.85f,.47f,.12f);
    internal static void Front(float x,float y,float z,bool dryer,int index){
        var p=new Vector3(x,y,z);
        var m=new SchoolMillwork(p);
        float width=dryer?1.32f:1.12f,height=dryer?2.16f:1.08f;
        void B(float a,float b,float d,float w,float h,float depth,Color c){
            m.Piece(p,a,b,-d,w,h,depth,c);
        }
        void Disc(float a,float b,float d,float r,float thickness,Color c){
            var center=p+new Vector3(a,b,-d);
            m.Rod(center,center-Vector3.forward*thickness,r,c,40);
        }
        float cy=dryer?1.12f:.49f,r=dryer?.48f:.344f,panel=dryer?1.9f:.955f;
        B(0,.051f,.009f,width-.052f,.091f,.028f,seal);
        B(0,height-.017f,.012f,width+.006f,.041f,.032f,metal);
        B(0,panel,.023f,width-.043f,.176f,.047f,trim);
        B(0,panel,.05f,width-.075f,.154f,.014f,seal);
        B(-.305f,panel,.062f,.305f,.113f,.019f,metal);
        B(-.305f,panel+.021f,.076f,.214f,.028f,.019f,trim);
        B(.194f,panel,.062f,.227f,.107f,.012f,glass);
        for(int k=0;k<6;k++)B(.113f+.032f*k,panel-.02f,.071f,.021f,.012f,.009f,k<=index+1?lamp:trim);
        for(int k=0;k<3;k++)B(.116f+.061f*k,panel+.018f,.071f,.044f,.016f,.009f,metal);
        Disc(0,panel,.056f,.069f,.026f,metal);Disc(0,panel,.083f,.055f,.014f,trim);
        B(0,panel+.039f,.099f,.009f,.025f,.007f,porcelain);
        Disc(.39f,panel,.057f,.037f,.014f,index%2==0?lamp:gold);
        Disc(0,cy,.004f,r+.018f,.029f,seal);
        Disc(0,cy,.034f,r,.047f,metal);
        Disc(0,cy,.082f,r-.024f,.018f,trim);
        Disc(0,cy,.101f,r-.049f,.017f,seal);
        Disc(0,cy,.119f,r-.071f,.009f,glass);
        var lens=District.Shape("강화 유리 도어",PrimitiveType.Sphere,p+new Vector3(0,cy,-.124f),
            new Vector3(2*r-.16f,2*r-.16f,.079f),glass);
        var renderer=lens.GetComponent<Renderer>();
        renderer.sharedMaterial=Glaze(renderer.sharedMaterial);
        B(-r,cy,.07f,.065f,.19f,.087f,trim);
        B(r-.029f,cy,.123f,.061f,.203f,.086f,seal);
        B(r-.028f,cy,.172f,.046f,.182f,.023f,metal);
        if(dryer){
            for(int n=0;n<9;n++)B(0,.154f+n*.029f,.012f,width-.26f,.012f,.027f,trim);
            B(0,.44f,.024f,width-.17f,.035f,.038f,metal);
        }else{
            B(.419f,.176f,.011f,.153f,.124f,.026f,trim);
            B(.419f,.176f,.026f,.135f,.11f,.008f,metal);
        }
        m.Done(dryer?"건조기 송풍구와 제어반":"세탁기 도어와 제어반",District.BuildParent);
    }
    static Material coated;
    static Material Glaze(Material source){
        if(coated==null){
            coated=new Material(source);
            if(coated.HasProperty("_Glossiness"))coated.SetFloat("_Glossiness",.87f);
            if(coated.HasProperty("_Metallic"))coated.SetFloat("_Metallic",.38f);
        }
        return coated;
    }
}
}