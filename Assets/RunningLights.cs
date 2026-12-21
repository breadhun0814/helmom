using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal static class RunningLights {
    static Mesh strip;
    static Color32[] colors;
    static Light[] low;
    internal static void Fit(Transform root){
        var points=new List<Vector3>();var ix=new List<int>();var tint=new List<Color32>();
        void Rail(Vector3[] path,float half,Color32 color){
            int initial=points.Count;
            for(int i=0;i<path.Length;i++){
                var p=path[i];var v=p.z>0?new Vector3(0,half,-.74f*half):Vector3.up*half;
                points.Add(p-v);points.Add(p+v);tint.Add(color);tint.Add(color);
                if(i==0)continue;
                int a=initial+2*i;
                ix.AddRange(new[]{a-2,a-1,a,a,a-1,a+1,a,a-1,a-2,a+1,a-1,a});
            }
        }
        low=new Light[2];
        for(int side=-1;side<=1;side+=2){
            Vector3 P(float x,float y,float z)=>new Vector3(side*x,y,z);
            Rail(new[]{P(.497f,.712f,2.002f),P(.525f,.681f,1.998f),P(.56f,.675f,1.971f),
                P(.60f,.683f,1.937f),P(.64f,.697f,1.896f),P(.68f,.717f,1.841f),P(.72f,.746f,1.762f)},.0085f,new Color32(224,240,255,255));
            Rail(new[]{P(.57f,.738f,1.928f),P(.6f,.74f,1.90f),P(.63f,.742f,1.871f)},.012f,new Color32(250,253,255,255));
            for(int i=0;i<2;i++){
                float y=.801f+.074f*i;
                Rail(new[]{P(.33f-i*.038f,y,-2.114f),P(.611f,y+.022f,-2.067f),P(.755f,y+.037f,-1.957f)},.006f,new Color32(255,34,15,255));
            }
            var lamp=low[(side+1)/2]=new GameObject("주차등 반사광").AddComponent<Light>();
            lamp.transform.SetParent(root,false);
            lamp.transform.localPosition=P(.58f,.72f,2.04f);
            lamp.transform.localRotation=Quaternion.Euler(17,side*7,0);
            lamp.type=LightType.Spot;lamp.spotAngle=60;lamp.range=6.4f;
            lamp.color=new Color(.823f,.91f,1);lamp.enabled=false;
        }
        colors=tint.ToArray();
        strip=new Mesh{name="세단 주간주행등과 미등",vertices=points.ToArray(),triangles=ix.ToArray(),uv=new Vector2[points.Count]};
        var guide=FamilySedan.Skin(root,strip,new Material(District.WorldText){mainTexture=Texture2D.whiteTexture,renderQueue=2920});
        guide.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        Dim(0);
    }
    internal static void Dim(float value){
        if(strip==null)return;
        float k=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,.79f,value));
        foreach(var l in low){l.intensity=.91f*k;l.enabled=k>.01f;}
        for(int i=0;i<colors.Length;i++)colors[i].a=(byte)(255*k);
        strip.colors32=colors;
    }
}
}