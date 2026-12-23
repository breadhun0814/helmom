using UnityEngine;
namespace Sightline {
internal sealed partial class Seojin4 {
    static float Bell(float u,float v)=>Mathf.Exp(-u*u-v*v);
    static void BuildIndoorFace(Texture2D atlas, Vector3[] vertices, Vector2[] uv, int[] triangles){
        // Project the eye treatment once in bind space so it follows the skinned face, including UV islands.
        int w=atlas.width,h=atlas.height;
        var original=atlas.GetPixels32();var dst=(Color32[])original.Clone();
        Vector2 UV(int i)=>new Vector2(uv[i].x*w-.5f,uv[i].y*h-.5f);
        float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        for(int j=0;j<triangles.Length;j+=3){
            int a=triangles[j],b=triangles[j+1],c=triangles[j+2];
            Vector3 v=vertices[a];
            if(v.y<1.36f||v.y>1.57f||v.z<.029f||Mathf.Abs(v.x)>.102f)continue;
            var u=UV(a);var t=UV(b);var r=UV(c);
            float area=Cross(t-u,r-u);
            if(Mathf.Abs(area)<.001f)continue;
            int xmin=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(u.x,t.x,r.x))),xmax=Mathf.Min(w-1,Mathf.CeilToInt(Mathf.Max(u.x,t.x,r.x)));
            int ymin=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(u.y,t.y,r.y))),ymax=Mathf.Min(h-1,Mathf.CeilToInt(Mathf.Max(u.y,t.y,r.y)));
            for(int y=ymin;y<=ymax;y++)for(int x=xmin;x<=xmax;x++){
                var d=new Vector2(x,y)-u;
                float f=Cross(d,r-u)/area,g=Cross(t-u,d)/area;
                if(f<-.03f||g<-.03f||f+g>1.03f)continue;
                var p=v+(vertices[b]-v)*f+(vertices[c]-v)*g;
                int i=y*w+x;
                dst[i]=Pigment(p,original[i]);
            }
        }
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);
        tex.SetPixels32(dst);tex.Apply(true,true);
        indoorSkin=new Material(skin){mainTexture=tex,color=new Color(.8f,.83f,.85f)};
    }
    static Color Pigment(Vector3 p,Color src){
        float x=Mathf.Abs(p.x)*1000,y=p.y*1000;
        if(y<1462||y>1537||x>64||p.z<.058f)return src;
        float u=x-(p.x<0?31.8f:31.4f);
        float v=y-1498.25f+.065f*u+.003f*u*u;
        float shade=.43f*Bell(u/21,v/10)+.15f*Bell(u/17,(v+11)/13);
        Color c=src*new Color(1-shade,1-shade,1-shade*.86f);
        float lid=u*u/201+v*v/(v>0?23:18);
        float rim=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.63f,.92f,lid));
        c=Color.Lerp(c,new Color(.108f,.071f,.066f),rim*.8f);
        float eye=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.11f,.705f,lid));
        float sheen=.685f+.216f*Bell(u/10,(v+1)/4)-.15f*Mathf.Clamp01(v/4);
        float iris=Mathf.Sqrt((u+1)*(u+1)+v*v);
        sheen-=.121f*Bell((iris-4.45f)/.73f,0)+.108f*Bell(iris/2,0);
        sheen+=.21f*Bell((u+2)/1.25f,(v-1)/.86f);
        return Color.Lerp(c,new Color(.93f*sheen,.985f*sheen,sheen),eye);
    }
}
}
