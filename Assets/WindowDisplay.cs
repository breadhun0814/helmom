using UnityEngine;
using System.Collections.Generic;
using static Sightline.District;
namespace Sightline {
internal sealed class WindowDisplay {
    readonly Dictionary<Color,List<CombineInstance>> parts=new Dictionary<Color,List<CombineInstance>>();
    static Mesh cube;
    static readonly Color brass=new Color(.645f,.541f,.369f),graphite=new Color(.108f,.147f,.153f),steel=new Color(.409f,.462f,.47f),pale=new Color(.86f,.846f,.774f),green=new Color(.132f,.381f,.29f),tan=new Color(.515f,.339f,.212f),berry=new Color(.536f,.184f,.095f);
    internal void Pane(float x,float y,float z,float w,int index,int bay){
        if(cube==null){
            var temp=GameObject.CreatePrimitive(PrimitiveType.Cube);temp.SetActive(false);
            cube=temp.GetComponent<MeshFilter>().sharedMesh;Object.Destroy(temp);
        }
        Vector3 At(float u,float v,float d)=>new Vector3(x+u,y+v,z+d);
        void Solid(float u,float v,float d,float width,float h,float depth,Color c,float tilt=0){
            if(!parts.TryGetValue(c,out var group))parts[c]=group=new List<CombineInstance>();
            group.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(At(u,v,d),Quaternion.Euler(tilt,0,0),new Vector3(width,h,depth))});
        }
        Color trim=index switch{4=>berry,19=>tan,21=>green,_=>graphite};
        var backing=Box("쇼윈도 안쪽 마감",At(0,1.59f,.432f),new Vector3(w+.042f,1.971f,.026f),pale);
        StreetFinish.Wrap(backing,index==19||index==20?"oak_veneer_02":"beige_wall_001",1.837f);
        EntranceDetails.GlassPanel("상가 복층 유리",At(0,1.62f,-.043f),new Vector3(w,.001f+1.87f,.014f));
        foreach(int s in new[]{-1,1}){
            Solid(s*(w*.5f-.024f),1.608f,.177f,.061f,1.965f,.598f,steel);
            Solid(0,1.606f+s*.932f,.171f,w,.084f,.582f,graphite);
            Solid(s*(w*.5f-.066f),1.608f,-.064f,.018f,1.907f,.018f,graphite);
        }
        Solid(0,2.234f,-.084f,w,.054f,.088f,steel);
        Solid(.073f*w,1.615f,-.082f,.047f,1.806f,.076f,steel);
        Solid(0,2.354f,.295f,w-.111f,.163f,.052f,trim);
        Solid(0,.729f,.186f,w-.089f,.068f,.436f,trim);
        Solid(0,.648f,-.089f,w+.053f,.086f,.186f,steel);
        if(index==18){
            // Window models of the neighbourhood, with three layers of buildings.
            Solid(0,.838f,.185f,w-.16f,.146f,.366f,tan);
            for(int layer=0;layer<3;layer++)for(int i=0;i<8;i++){
                int key=(i*37+layer*17+bay*11+53)%23;
                float u=(i-3.5f)*(w-.32f)/8+(layer-1)*.048f;
                float h=.22f+.299f*layer+.314f*key/22;
                float d=.062f+.123f*layer;
                Solid(u,.911f+h*.5f,d,(w-.54f)/8,h,.083f,layer==0?graphite:layer==1?tan:pale);
                if(layer==0||key%3==1)
                    Solid(u,.846f+h,d-.048f,.136f,.041f,.017f,layer==0?pale:graphite);
            }
        }else if(index==19){
            for(int row=0;row<2;row++){
                float level=.845f+.462f*row;
                Solid(0,level,.175f,w-.157f,.057f,.356f,tan);
                for(int k=-1;k<=1;k++){
                    float u=k*w*.281f;
                    Solid(u,level+.039f,.173f,w*.254f,.026f,.282f,pale);
                    SceneProps.Put("crusty-bread-loaf",At(u,level+.055f,.17f),.111f+.013f*((bay+row+k+6)%3),k*6+row*7);
                    Solid(u,level+.049f,.005f,.132f,.06f,.013f,graphite,-15);
                }
            }
        }else if(index==20){
            Solid(0,.951f,.19f,w-.143f,.069f,.369f,tan);
            if(bay%2==0)SceneProps.Put("electric-coffee-grinder",At(-w*.185f,.988f,.205f),.441f,185);
            else SceneProps.Put("potted-pilea-plant",At(-w*.197f,.988f,.193f),.483f,51);
            for(int j=0;j<3;j++){
                float px=.035f+j*.179f;
                Solid(px,1.138f,.222f,.138f,.301f,.14f,j==1?tan:graphite);
                Solid(px,1.149f,.149f,.077f,.11f,.009f,pale);
                Solid(px,1.296f,.219f,.131f,.019f,.123f,brass);
            }
        }else if(index==4||index==6||index==9||index==21){
            bool drug=index==21;
            int count=drug?8:9;
            for(int row=0;row<3;row++){
                float line=.834f+row*.387f;
                Solid(0,line,.211f,w-.129f,.048f,.338f,drug?pale:tan);
                Solid(0,line-.021f,.027f,w-.128f,.036f,.029f,trim);
                for(int k=0;k<count;k++){
                    float width=(w-.263f)/count,u=(k-(count-1)*.5f)*width;
                    int n=(row+k/2+bay+6)%5;
                    float h=.172f+n*.026f;
                    Color col=n switch {0=>green,1=>berry,2=>brass,3=>steel,_=>graphite};
                    Solid(u,line+.026f+h*.5f,.182f,width*.876f,h,.198f,drug?pale:col);
                    Solid(u,line+.073f,.078f,width*.882f,.042f,.014f,drug?col:pale);
                    if(drug)Solid(u,line+.136f,.079f,width*.538f,.016f,.012f,graphite);
                }
            }
        }else{
            int n=bay%2==0?10:16;
            for(int j=0;j<n;j++)Solid(0,2.408f-.094f*j,.104f,w-.127f,.019f,.119f,pale,31);
            foreach(float s in new[]{-.355f,.355f})Solid(w*s,2.455f-.047f*n,.044f,.007f,.094f*n,.012f,steel);
            if(n==10)SceneProps.Put("potted-pilea-plant",At(w*.203f,.767f,.187f),.428f,34*bay);
        }
    }
    internal void Finish(){
        foreach(var part in parts){
            var node=new GameObject("쇼윈도 진열 집기",typeof(MeshFilter),typeof(MeshRenderer));
            node.transform.SetParent(BuildParent,true);
            var mesh=new Mesh();mesh.CombineMeshes(part.Value.ToArray());
            node.GetComponent<MeshFilter>().sharedMesh=mesh;
            node.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(null,part.Key);
        }
        parts.Clear();
    }
}
}