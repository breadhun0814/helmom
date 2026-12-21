using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal sealed partial class ClassicFigure {
    float deskLean,frameWidth=1;
    static readonly Dictionary<int,(Mesh mesh,Material uniform)> outfits=new Dictionary<int,(Mesh,Material)>();
    void DressStudent(int choice,FigureVolume.Pose source){
        int n=choice%8;
        frameWidth=new[]{1f,.986f,1.035f,1.022f,.948f,1.016f,1.074f,.974f}[n];
        deskLean=new[]{.5f,.33f,.068f,.605f,1.46f,.99f,1.177f,1.27f}[n];
        if(n<4)return;
        if(!outfits.TryGetValue(n,out var variant)){
            // Alter only the upper-body proportions. The chair contact line is identical for all sizes.
            float delta=new[]{.041f,-.034f,-.046f,.033f}[n-4];
            float height=1.22f+delta;
            const float waist=.593f;
            var geometry=Object.Instantiate(source.Mesh);
            var verts=geometry.vertices;
            for(int i=0;i<verts.Length;i++){
                var v=verts[i];
                if(v.y>waist){
                    float t=Mathf.InverseLerp(waist,1.22f,v.y);
                    v.y+=t*delta;
                    verts[i]=v;
                }
            }
            geometry.vertices=verts;geometry.RecalculateBounds();
            var mat=new Material(source.Surface);
            mat.SetFloat("_Height",height);
            var tint=new[]{new Color(.61f,.745f,.834f),new Color(.741f,.863f,.936f),new Color(1.358f,1.225f,1.116f),new Color(1.217f,1.136f,.966f)}[n-4];
            foreach(string map in new[]{"_Front","_Right","_Back","_Left"}){
                var original=(Texture2D)source.Surface.GetTexture(map);
                int w=original.width,h=original.height;
                var dst=new Texture2D(w,h,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
                var src=original.GetPixels32();
                var pixels=new Color32[w*h];
                for(int y=0;y<h;y++){
                    float metric=height*y/(h-1);
                    float sy=(metric<waist?metric:waist+(metric-waist)*(1.22f-waist)/(height-waist))/1.22f;
                    int row=Mathf.Clamp(Mathf.RoundToInt(sy*(h-1)),0,h-1);
                    float strength=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.447f,.546f,sy))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.8f,.724f,sy));
                    for(int x=0;x<w;x++){
                        Color p=src[row*w+x];
                        float f=strength*Mathf.InverseLerp(.125f,.01f,p.r-p.b)*Mathf.InverseLerp(.84f,.626f,p.g);
                        pixels[y*w+x]=Color.Lerp(p,p*tint,f);
                    }
                }
                dst.SetPixels32(pixels);dst.Apply(true,true);mat.SetTexture(map,dst);
            }
            variant=(geometry,mat);outfits.Add(n,variant);
        }
        renderer.sharedMaterial=variant.uniform;
        visualRoot.GetComponent<MeshFilter>().sharedMesh=variant.mesh;
    }
}
}