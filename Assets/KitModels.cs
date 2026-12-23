using UnityEngine;
using System.Collections.Generic;
namespace Sightline {
internal sealed class KitModels {
    const int graphite=0x242B30, rubber=0x11161A, silver=0xACB9BD, enamel=0xEAE6DB, amber=0xF3A12D,
        blue=0x1474C5, cyan=0x58DDDF, berry=0xBF3B6D, green=0x3BC181, red=0xCF4435;
    static readonly Dictionary<int,Material> finishes=new Dictionary<int,Material>();
    static readonly Dictionary<int,GameObject> originals=new Dictionary<int,GameObject>();
    static readonly string[] names={"질주 음료","점프 캡슐","신호 방해기","캔 꾸러미","녹음 미끼","","길찾기 스캐너","빈 캔","손전등"};
    static Color Tint(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    static Material Coat(int id){
        if(finishes.TryGetValue(id,out var m)&&m!=null)return m;
        m=new Material(Shader.Find("Standard")){color=Tint(id),enableInstancing=true};
        m.SetFloat("_Metallic",id==silver?.67f:id==graphite?.31f:.03f);
        m.SetFloat("_Glossiness",id==rubber?.13f:id==silver?.54f:.34f);
        if(id==cyan||id==green){
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",Tint(id)*.53f);
        }
        return finishes[id]=m;
    }
    Transform root;
    Transform Node(string name,float x,float y,float z){
        var t=new GameObject(name).transform;t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);return t;
    }
    Transform MeshPart(string name,Mesh m,int color,float x,float y,float z){
        var t=Node(name,x,y,z);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Coat(color);
        return t;
    }
    Transform Bar(float x,float y,float z,float w,float h,float d,int color,float bevel=.15f){
        var size=new Vector3(w,h,d);
        return MeshPart("성형 부품",SchoolInterior.Rounded(size,Mathf.Min(bevel,Mathf.Min(w,Mathf.Min(h,d))*.38f)),color,x,y,z);
    }
    // Profile pairs are height and radius in centimetres, ordered from base to rim.
    Transform Spin(string name,int color,float x,float y,float z,params float[] profile){
        const int sides=32;
        int count=profile.Length/2;
        var vertices=new Vector3[count*sides];var uv=new Vector2[vertices.Length];
        var triangles=new int[(count-1)*sides*6];int t=0;
        for(int row=0;row<count;row++)for(int i=0;i<sides;i++){
            float a=2*Mathf.PI*i/sides,r=profile[2*row+1];
            int n=row*sides+i;
            vertices[n]=new Vector3(Mathf.Sin(a)*r,profile[row*2],Mathf.Cos(a)*r);
            uv[n]=new Vector2((float)i/sides,(float)row/(count-1));
            if(row==0)continue;
            int j=row*sides+(i+1)%sides;
            triangles[t++]=n-sides;triangles[t++]=j-sides;triangles[t++]=n;
            triangles[t++]=n;triangles[t++]=j-sides;triangles[t++]=j;
        }
        var m=new Mesh{name=name,vertices=vertices,triangles=triangles,uv=uv};
        m.RecalculateNormals();m.RecalculateBounds();
        return MeshPart(name,m,color,x,y,z);
    }
    Transform Ring(float x,float y,float z,float r,float h,int c)=>Spin("테두리",c,x,y,z,0,0,0,r*.93f,.13f*h,r,.87f*h,r,h,r*.93f,h,0);
    void Mark(string label,float x,float y,float z,float size,int c){
        var m=Node(label,x,y,z).gameObject.AddComponent<TextMesh>();
        m.font=District.KoreanFont;m.GetComponent<MeshRenderer>().sharedMaterial=District.WorldText;
        m.anchor=TextAnchor.MiddleCenter;m.fontSize=56;m.characterSize=size/5.6f;
        m.color=Tint(c);m.text=label;
    }
    void Bottle(){
        Spin("스포츠 음료 병",0x2A96CA,0,0,0,0,0,0,2.93f,.42f,3.46f,1.12f,3.57f,3,3.58f,4,3.41f,6,3.4f,9,3.28f,11,3.49f,14,3.54f,15,3.32f,16.71f,2.07f,17.16f,1.68f,18,1.68f,18,0);
        Ring(0,5,0,3.55f,8.8f,blue);
        Ring(0,5,0,3.58f,.48f,enamel);Ring(0,12.69f,0,3.59f,.96f,cyan);
        for(int j=0;j<3;j++)Ring(0,1.4f+j*.68f,0,3.598f,.218f,blue);
        Ring(0,17.15f,0,1.99f,.36f,enamel);Ring(0,17.61f,0,1.989f,1.523f,amber);
        for(int j=0;j<24;j++){
            float a=j*Mathf.PI/12;
            Bar(Mathf.Sin(a)*1.98f,18.38f,Mathf.Cos(a)*1.98f,.125f,1.07f,.131f,amber);
        }
        Mark("RUSH",0,10,-3.61f,1.61f,enamel);Mark("500 ml",0,7.19f,-3.61f,.69f,cyan);
    }
    void Capsule(){
        Spin("캡슐 아래",enamel,0,0,0,0,0,.12f,1.03f,.54f,1.89f,1.33f,2.575f,2.18f,2.925f,3,3,7.23f,3,7.23f,0);
        Spin("캡슐 위",berry,0,0,0,7.15f,0,7.15f,3.04f,7.311f,3.101f,11,3.101f,11.84f,2.98f,12.71f,2.58f,13.46f,1.89f,13.88f,1.02f,14,0);
        Ring(0,7.28f,0,3.13f,.23f,amber);Mark("2X",0,4.71f,-3.03f,2.17f,berry);
        for(int k=0;k<2;k++)foreach(int s in new[]{-1,1})Bar(s*.566f,9.02f+k*1.39f,-3.101f,1.571f,.374f,.105f,enamel).localRotation=Quaternion.Euler(0,0,-s*34);
    }
    void Can(float x,float z,int c){
        Spin("알루미늄 캔",silver,x,0,z,0,0,0,2.51f,.39f,2.68f,.885f,3.28f,11.32f,3.28f,12.19f,2.76f,12.42f,2.75f,12.42f,0);
        Ring(x,.95f,z,3.297f,10.331f,c);
        Ring(x,12.37f,z,2.79f,.187f,silver);
        Ring(x,12.554f,z-.856f,.78f,.054f,rubber);
        Bar(x,12.633f,z+.32f,1.171f,.126f,1.884f,silver,.22f);
        Ring(x,12.696f,z+.655f,.382f,.038f,graphite);
        Ring(x,2,z,3.329f,.314f,enamel);Ring(x,9.11f,z,3.329f,.61f,amber);
        Mark("POP",x,6.37f,z-3.32f,1.94f,enamel);
    }
    void Radio(){
        Bar(0,6.3f,0,8.45f,12.56f,4.34f,graphite,.58f);
        for(int i=-1;i<=1;i++){
            Ring(i*2.73f,12.56f,0,.944f,1.37f,silver);
            Ring(i*2.73f,13.76f,0,.681f,7.3f-i*1.2f,rubber);
            Ring(i*2.73f,19.95f-i*1.2f,0,.699f,.54f,amber);
        }
        Bar(0,8.85f,-2.197f,6.5f,3.641f,.3f,rubber);
        for(int i=0;i<5;i++)Bar(-2.35f+i*1.15f,8.04f+i*.22f,-2.41f,.71f,.62f+.44f*i,.11f,i>2?red:green);
        for(int i=0;i<5;i++)Bar(-.86f,1.829f+i*.813f,-2.2f,4.666f,.346f,.13f,rubber);
        Bar(2.4f,3.8f,-2.38f,1.219f,2.135f,.57f,amber);
    }
    void Recorder(){
        Bar(0,7,0,6.54f,14,3,graphite,.52f);
        foreach(int s in new[]{-1,1}){
            var t=Ring(1.175f*s,13.34f,0,1.295f,3.6f,silver);
            t.localRotation=Quaternion.Euler(0,0,-s*21);
            for(int i=0;i<5;i++){
                var band=Ring(s*(1.51f+i*.17f),14.24f+i*.42f,0,1.306f,.16f,rubber);
                band.localRotation=t.localRotation;
            }
        }
        Bar(0,10.03f,-1.56f,5.365f,4.413f,.21f,0x12464D);
        for(int i=-6;i<=6;i++)Bar(i*.38f,10,-1.69f,.22f,.44f+Mathf.Abs(Mathf.Sin(i*1.24f))*2.48f,.1f,cyan);
        Ring(0,5.19f,-1.48f,1.916f,.345f,silver).localRotation=Quaternion.Euler(-90,0,0);
        Ring(0,5.19f,-1.82f,1.326f,.34f,red).localRotation=Quaternion.Euler(-90,0,0);
        Mark("REC",0,1.465f,-1.531f,1.055f,enamel);
    }
    void Pads(){
        for(int i=0;i<3;i++){
            Bar(0,.87f+1.69f*i,0,12,1.71f,16,i==1?0x657578:graphite,.62f);
            for(int j=-3;j<=3;j++)Bar(j*1.411f,1.701f+1.69f*i,0,.766f,.21f,14.6f,rubber);
        }
        Bar(0,5.29f,0,12.224f,.346f,4.87f,amber);
        foreach(int s in new[]{-1,1})Bar(s*6.11f,2.72f,0,.202f,5.427f,4.87f,amber);
        Bar(0,5.518f,0,5.801f,.144f,2.41f,graphite);
        for(int j=-2;j<=2;j++)Bar(j*.708f,5.62f,0,.327f,.12f,1.9f-.29f*Mathf.Abs(j),enamel);
    }
    void Scanner(){
        Bar(0,7.252f,0,8.72f,14.501f,2.968f,amber,.579f);
        Bar(0,7.251f,-.205f,8.163f,14.133f,3.081f,graphite,.461f);
        Bar(0,8.12f,-1.82f,7.098f,9.12f,.287f,0x13404A);
        for(int j=-2;j<=2;j++){
            Bar(j*1.333f,8.12f,-2.002f,.069f,8.9f,.048f,0x34767E);
            Bar(0,8.12f+j*1.573f,-2.002f,6.87f,.078f,.049f,0x34767E);
        }
        Bar(-1.23f,6.188f,-2.064f,.493f,3.5f,.081f,green);
        Bar(.239f,7.83f,-2.067f,3.4f,.482f,.081f,green);
        Bar(1.675f,9.124f,-2.065f,.478f,3.05f,.086f,green);
        Ring(1.68f,10.989f,-2.07f,.768f,.107f,amber).localRotation=Quaternion.Euler(-90,0,0);
        for(int i=-1;i<=1;i++)Bar(i*2,1.923f,-1.792f,1.58f,1.198f,.267f,i==0?cyan:rubber);
    }
    void Lamp(){
        Ring(0,0,0,2.659f,12.615f,graphite);
        for(int i=0;i<11;i++)Ring(0,1.23f+i*.814f,0,2.739f,.398f,rubber);
        Spin("반사경",graphite,0,0,0,11.3f,2.66f,13.8f,4.25f,17.5f,4.25f,17.6f,3.91f,17.7f,0);
        Ring(0,16.611f,0,4.276f,.68f,amber);
        Ring(0,17.701f,0,3.727f,.12f,silver);
        Ring(0,17.82f,0,2.968f,.081f,cyan);
        Bar(0,11,-2.68f,2,1.781f,.52f,amber);
    }
    internal static GameObject Make(int type,Transform parent,Vector3 pos,float scale=1){
        if(!originals.TryGetValue(type,out var source)||source==null){
            source=new GameObject(names[type]);source.SetActive(false);
            var g=new KitModels{root=source.transform};
            switch(type){
                case 0:g.Bottle();break;case 1:g.Capsule();break;case 2:g.Radio();break;
                case 3:g.Can(-3.48f,0,blue);g.Can(3.48f,0,red);g.Bar(0,11.75f,0,13.38f,.408f,5.8f,amber);break;
                case 4:g.Recorder();break;case 6:g.Scanner();break;
                case 7:g.Can(0,0,red);break;case 8:g.Lamp();break;
            }
            originals[type]=source;
        }
        var obj=Object.Instantiate(source,parent,false);
        obj.transform.localPosition=pos;obj.transform.localScale=Vector3.one*.01f*scale;
        obj.SetActive(true);return obj;
    }
}
}