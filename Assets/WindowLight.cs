using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Sightline {
internal static class WindowLight {
    static readonly List<Vector3> points=new List<Vector3>();
    static readonly List<Vector2> coords=new List<Vector2>();
    static readonly List<Color32> shades=new List<Color32>();
    static readonly List<int> indices=new List<int>();
    static Mesh panels;
    static Color32[] working;
    static readonly Color[] bulbs={
        new Color(.92f,.716f,.444f),new Color(.50f,.64f,.69f),new Color(.70f,.556f,.415f),
        new Color(.84f,.701f,.54f),new Color(.64f,.531f,.42f),new Color(.838f,.813f,.69f)};
    internal static void Prepare(){
        points.Clear();coords.Clear();shades.Clear();indices.Clear();panels=null;
    }
    internal static void Fit(Transform t,bool fixedLight=false){
        var p=t.position;var dim=t.lossyScale;
        bool side=dim.x<dim.z;
        Vector3 offset=(side?Vector3.right:Vector3.forward)*(.004f+Mathf.Min(dim.x,dim.z)*.5f);
        int code=Mathf.Abs(Mathf.RoundToInt(p.x*79+p.z*53+p.y*151));
        if(!fixedLight&&code%10<5)return;
        for(int d=-1;d<=1;d+=2)Pane(p+d*offset,offset.normalized*d,Mathf.Max(dim.x,dim.z)-.047f,dim.y-.046f,fixedLight?5:code/10%bulbs.Length);
    }
    internal static void Pane(Vector3 center,Vector3 normal,float w,float h,int style){
        var right=Vector3.Cross(Vector3.up,normal)*(.5f*w);var up=Vector3.up*(.5f*h);
        int n=points.Count;
        points.Add(center-right-up);points.Add(center+right-up);points.Add(center+right+up);points.Add(center-right+up);
        coords.Add(Vector2.zero);coords.Add(Vector2.right);coords.Add(Vector2.one);coords.Add(Vector2.up);
        for(int i=0;i<4;i++)shades.Add(bulbs[Mathf.Abs(style%bulbs.Length)]*(i<2?.53f:1));
        indices.Add(n);indices.Add(n+1);indices.Add(n+2);indices.Add(n);indices.Add(n+2);indices.Add(n+3);
    }
    static void Make(){
        const int size=128;
        var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){
            float u=x/(float)size,v=y/(float)size;
            float edge=Mathf.Clamp01(Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v))*17);
            float light=(.69f+.23f*v+.034f*Mathf.Sin(u*6))*edge;
            light*=1-.23f*Mathf.Pow(.5f+.5f*Mathf.Cos(v*110),5);
            if(u<.13f||u>.79f)light*=.63f+.12f*Mathf.Cos(u*88);
            pixels[y*size+x]=new Color32(255,255,255,(byte)(255*light));
        }
        tex.SetPixels32(pixels);tex.Apply(true,true);
        working=shades.ToArray();
        panels=new Mesh{name="점포와 아파트의 저녁 불빛",vertices=points.ToArray(),uv=coords.ToArray(),triangles=indices.ToArray()};
        var r=FamilySedan.Skin(null,panels,new Material(District.WorldText){mainTexture=tex,renderQueue=2520}).GetComponent<Renderer>();
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
    }
    internal static void Set(float strength){
        if(panels==null)Make();
        for(int i=0;i<working.Length;i+=4){
            float start=.085f+.07f*((i/4)%6);
            float k=Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,start+.33f,strength));
            for(int j=i;j<i+4;j++)working[j].a=(byte)(shades[j].a*k);
        }
        panels.colors32=working;
    }
}
}