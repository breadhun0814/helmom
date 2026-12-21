using System.IO;
using UnityEngine;
namespace Sightline {
internal static class FamilySedan {
    static Mesh shell,leaf,liner;
    static Material finish;
    internal static Mesh Read(BinaryReader r,string name){
        int n=r.ReadInt32(),count=r.ReadInt32();
        var v=new Vector3[n];var normal=new Vector3[n];var uv=new Vector2[n];
        for(int i=0;i<n;i++){
            v[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            normal[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()).normalized;
            uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
        }
        var ix=new int[count];for(int i=0;i<count;i++)ix[i]=r.ReadInt32();
        var mesh=new Mesh{name=name,vertices=v,normals=normal,uv=uv,triangles=ix};
        mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
    }
    internal static Texture2D Map(BinaryReader r,int index){
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,true,index!=0);
        if(!ImageConversion.LoadImage(tex,r.ReadBytes(r.ReadInt32())))throw new InvalidDataException("Sedan PBR");
        if(index>0){
            var p=tex.GetPixels32();
            for(int i=0;i<p.Length;i++){
                var c=p[i];
                p[i]=index==1?new Color32((byte)(c.b*.45f),c.r,0,(byte)(218-c.g*.68f)):new Color32(c.r,c.g,c.b,255);
            }
            var decoded=tex;
            tex=new Texture2D(decoded.width,decoded.height,TextureFormat.RGBA32,true,true);
            Object.Destroy(decoded);
            tex.SetPixels32(p);
        }
        tex.anisoLevel=6;tex.Apply(true,true);return tex;
    }
    static void Load(){
        if(finish!=null)return;
        using(var r=new BinaryReader(File.OpenRead(Path.Combine(Application.streamingAssetsPath,"FamilySedan.bytes")))){
            shell=Read(r,"세단 외장");leaf=Read(r,"운전석 도어");
            liner=Object.Instantiate(leaf);
            var t=liner.triangles;System.Array.Reverse(t);liner.triangles=t;liner.RecalculateNormals();
            var color=Map(r,0);var orm=Map(r,1);var normal=Map(r,2);
            finish=new Material(Shader.Find("Standard")){mainTexture=color};
            finish.SetTexture("_MetallicGlossMap",orm);finish.EnableKeyword("_METALLICGLOSSMAP");
            finish.SetTexture("_OcclusionMap",orm);finish.SetFloat("_OcclusionStrength",.42f);
            finish.SetTexture("_BumpMap",normal);finish.EnableKeyword("_NORMALMAP");finish.SetFloat("_BumpScale",.48f);
            finish.SetFloat("_GlossMapScale",.75f);finish.color=new Color(1.2f,1.2f,1.2f);
        }
    }
    internal static Transform Skin(Transform parent,Mesh mesh,Material mat){
        var g=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
        g.transform.SetParent(parent,false);g.GetComponent<MeshFilter>().sharedMesh=mesh;
        g.GetComponent<MeshRenderer>().sharedMaterial=mat;return g.transform;
    }
    internal static Transform Make(Vector3 at,Color tint,out Transform hinge){
        Load();
        var car=new GameObject("중형 세단").transform;car.position=at;
        var paint=new Material(finish){color=Color.Lerp(Color.white,tint,.24f)*1.34f};
        Skin(car,shell,paint);
        hinge=new GameObject("운전석 도어 힌지").transform;hinge.SetParent(car,false);
        hinge.localPosition=new Vector3(.838f,0,.839f);
        Skin(hinge,leaf,paint).localPosition=-hinge.localPosition;
        Skin(hinge,liner,District.TexturedMaterial(null,new Color(.11f,.126f,.14f))).localPosition=-hinge.localPosition;
        void Trim(string name,Vector3 pos,Vector3 size,PrimitiveType shape,Color c){
            var part=District.Shape(name,shape,pos,size,c);part.SetParent(car,false);
        }
        var dark=new Color(.059f,.064f,.068f);
        if(Mathf.Abs(at.x+9f)<.01f&&Mathf.Abs(at.z+9f)<.01f)SedanCabin.Fit(car,hinge,shell);
        void Shadow(float x,float z,float width,float length){
            var shadow=FloorFinish.Contact();if(shadow==null)return;
            var pad=GameObject.CreatePrimitive(PrimitiveType.Quad);
            pad.name="차량 접지 그림자";pad.transform.SetParent(car,false);
            pad.transform.localPosition=new Vector3(x,.012f,z);
            pad.transform.localRotation=Quaternion.Euler(90,0,0);pad.transform.localScale=new Vector3(width,length,1);
            var renderer=pad.GetComponent<Renderer>();renderer.sharedMaterial=shadow;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            pad.GetComponent<Collider>().enabled=false;Object.Destroy(pad.GetComponent<Collider>());
        }
        Shadow(0,0,3.1f,6.42f);
        for(int i=-1;i<=1;i+=2){Shadow(.702f*i,-1.361f,.92f,1.25f);Shadow(.702f*i,1.396f,.92f,1.25f);}
        var silver=new Color(.575f,.59f,.61f);
        void Band(string label,Vector3 a,Vector3 b,float h,float depth,Color col){
            var obj=District.Shape(label,PrimitiveType.Cube,(a+b)*.5f,new Vector3((b-a).magnitude+.003f,h,depth),col);
            obj.SetParent(car,false);
            obj.localRotation=Quaternion.FromToRotation(Vector3.right,b-a);
        }
        for(int side=-1;side<=1;side+=2){
            Vector3 P(float x,float y,float z)=>new Vector3(side*x,y,-z);
            Band("트렁크 몰딩",P(0,.879f,2.108f),P(.37f,.879f,2.087f),.016f,.015f,silver);
            var lens=new Color(.39f,.027f,.029f);
            var led=new Color(.93f,.075f,.047f);
            for(int j=0;j<3;j++){
                float y=.801f+j*.037f;
                float x=.33f-j*.019f;
                Band("테일 램프 렌즈",P(x,y,2.091f),P(.61f,y+.022f,2.044f),.04f,.025f,lens);
                Band("테일 램프 측면",P(.61f,y+.022f,2.044f),P(.742f,y+.037f,1.94f),.04f,.022f,lens);
                if(j==1)continue;
                Band("후미등 라인",P(x,y,2.106f),P(.61f,y+.022f,2.059f),.011f,.008f,led);
                Band("후미등 측면 라인",P(.61f,y+.022f,2.059f),P(.748f,y+.037f,1.949f),.011f,.008f,led);
            }
            Band("후방 반사판",P(.51f,.413f,2.122f),P(.686f,.423f,2.063f),.036f,.041f,lens);
        }
        Trim("트렁크 번호판 받침",new Vector3(0,.746f,-2.105f),new Vector3(.552f,.143f,.041f),PrimitiveType.Cube,dark);
        Trim("반사식 번호판",new Vector3(0,.746f,-2.128f),new Vector3(.517f,.111f,.009f),PrimitiveType.Cube,new Color(.899f,.913f,.886f));
        Trim("번호판 청색 띠",new Vector3(-.239f,.746f,-2.134f),new Vector3(.035f,.11f,.005f),PrimitiveType.Cube,new Color(.055f,.199f,.474f));
        var number=new GameObject("차량 등록번호").AddComponent<TextMesh>();
        number.transform.SetParent(car,false);number.transform.localPosition=new Vector3(.017f,.749f,-2.138f);
        number.font=District.KoreanFont;number.GetComponent<MeshRenderer>().sharedMaterial=District.WorldText;
        number.anchor=TextAnchor.MiddleCenter;number.fontSize=64;number.characterSize=.013f;
        number.text="128하 "+(1000+Mathf.Abs(Mathf.RoundToInt(at.x*731+at.z*131))%9000);number.color=dark;
        Trim("전면 번호판 받침",new Vector3(0,.421f,2.17f),new Vector3(.552f,.143f,.05f),PrimitiveType.Cube,dark);
        Trim("전면 번호판",new Vector3(0,.421f,2.196f),new Vector3(.517f,.111f,.009f),PrimitiveType.Cube,new Color(.899f,.913f,.886f));
        Trim("전면 청색 띠",new Vector3(.239f,.421f,2.202f),new Vector3(.035f,.11f,.005f),PrimitiveType.Cube,new Color(.055f,.199f,.474f));
        var front=Object.Instantiate(number,car,false);
        front.transform.localPosition=new Vector3(-.017f,.424f,2.205f);
        front.transform.localRotation=Quaternion.Euler(0,180,0);
        car.gameObject.layer=8;var box=car.gameObject.AddComponent<BoxCollider>();
        box.center=new Vector3(0,.47f,0);box.size=new Vector3(1.79f,.82f,4.24f);
        return car;
    }
}
}
