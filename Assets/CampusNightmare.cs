using UnityEngine;
namespace Sightline {
internal sealed partial class Seojin4 {
    int terror=-1;
    static Mesh apparition;
    static Material dusk,indoorSkin;
    static Mesh indoorBody;
    internal void Nightmare(int level){
        if(terror==level)return;
        terror=level;
        if(level<0){
            Land();

            body.sharedMesh=mesh;body.sharedMaterial=skin;
            bones[4].localPosition=rest[4];bones[4].localScale=Vector3.one;
            Scale(0);return;
        }
        Consultation(false);
        if(apparition==null){
            apparition=Object.Instantiate(mesh);
            var pts=apparition.vertices;
            for(int i=0;i<pts.Length;i++){
                Vector3 p=pts[i];float x=Mathf.Abs(p.x);
                if(p.z>.065f&&p.y>1.36f&&x<.09f){
                    float cheek=Mathf.Exp(-Mathf.Pow((x-.046f)/.027f,2)-Mathf.Pow((p.y-1.455f)/.023f,2));
                    float smile=Mathf.Exp(-Mathf.Pow((x-.029f)/.016f,2)-Mathf.Pow((p.y-1.427f)/.018f,2));
                    p.z-=.011f*cheek;p.y+=.009f*smile;
                    p.x+=Mathf.Sign(p.x)*smile*.009f;
                }
                if(x>.215f&&p.y<1.17f&&p.y>.45f)
                    p.y-=.108f*Mathf.InverseLerp(.215f,.29f,x)*Mathf.InverseLerp(1.17f,.74f,p.y);
                pts[i]=p;
            }
            apparition.vertices=pts;apparition.RecalculateNormals();apparition.RecalculateBounds();
            dusk=new Material(skin){color=new Color(.77f,.82f,.86f)};
            indoorBody=Object.Instantiate(mesh);
            var points=mesh.vertices;
            for(int i=0;i<points.Length;i++){
                var v=points[i];float x=Mathf.Abs(v.x);
                if(v.y<1.34f){points[i]=pts[i];continue;}
                if(v.z<.05f)continue;
                float fade=Mathf.InverseLerp(.05f,.085f,v.z);
                float socket=Bell((x-.031f)/.021f,(v.y-1.498f)/.014f);
                float brow=Bell((x-.029f)/.033f,(v.y-1.516f)/.013f);
                float cheek=Bell((x-.042f)/.033f,(v.y-1.458f)/.028f);
                float lip=Bell((x-.024f)/.012f,(v.y-1.426f)/.012f);
                v.z+=fade*(.0015f*brow-.002f*socket-.0023f*cheek);
                v.y+=fade*(.002f*brow-.0025f*lip);
                points[i]=v;
            }
            indoorBody.vertices=points;indoorBody.RecalculateBounds();
        }
        body.sharedMesh=indoorBody;body.sharedMaterial=indoorSkin;
        Assemble();
        root.localScale=new Vector3(1.03f+.028f*level,1.04f+.021f*level,1.04f);
        bones[4].localScale=Vector3.one*1.02f;
        bones[4].localPosition=rest[4]+new Vector3(0,.003f+.0009f*level,.006f);
    }
    void NightmarePose(){
        if(terror<0)return;
        HoverPose();
        bones[2].localRotation*=Quaternion.Euler(5+terror*.45f,0,0);
        bones[4].localRotation*=Quaternion.Euler(-4-terror*.5f,-3,-14-terror*.93f+Mathf.Sin(Time.time*1.13f)*1.35f);
    }
}
}
