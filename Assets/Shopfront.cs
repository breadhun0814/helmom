using UnityEngine;
using System.Collections.Generic;
using static Sightline.District;
namespace Sightline {
internal static class Shopfront {
    static readonly Color basalt=new Color(.18f,.205f,.21f), steel=new Color(.45f,.49f,.47f), chalk=new Color(.91f,.90f,.83f), pine=new Color(.105f,.26f,.24f);
    static readonly Color[] glass={new Color(.22f,.31f,.34f),new Color(.315f,.391f,.405f),new Color(.29f,.35f,.37f),new Color(.54f,.49f,.37f)};
    static readonly Color[] board={new Color(.41f,.19f,.13f),pine,new Color(.16f,.22f,.31f),new Color(.25f,.32f,.33f),new Color(.48f,.32f,.16f)};
    static readonly string[] labels={"도담   인테리어","푸른길   부동산","은하 빌딩    01","윤슬   사진관","바른   세무사무소"};
    // Group opaque trim by material, keeping interactive leaves and text independent.
    internal static void Build(){
        var buckets=new Dictionary<Color,List<CombineInstance>>();
        var template=GameObject.CreatePrimitive(PrimitiveType.Cube);
        template.SetActive(false);var cube=template.GetComponent<MeshFilter>().sharedMesh;
        void Add(Color color,float x,float y,float z,float w,float h,float d,float pitch=0){
            if(!buckets.TryGetValue(color,out var list))buckets[color]=list=new List<CombineInstance>();
            list.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(new Vector3(x,y,z),Quaternion.Euler(pitch,0,0),new Vector3(w,h,d))});
        }
        void Pane(float x,float y,float z,float w,float h,int style){
            Add(basalt,x,y,z,w,h,.083f);
            Add(glass[style%4],x,y,z+.052f,w-.082f,h-.102f,.032f);
            int bay=Mathf.RoundToInt(x/6.1f)+2;
            if(y<2?bay!=2:bay%2==0)WindowLight.Pane(new Vector3(x,y,z+.0695f),Vector3.forward,w-.091f,h-.114f,bay+(y>2?1:0));
            Add(steel,x,y-h*.5f,z+.055f,w+.08f,.052f,.17f);
            Add(basalt,x,y+h*.239f,z+.081f,w,.032f,.026f);
            if(style%3==0)for(int l=0;l<5;l++)Add(steel,x,y+h*(.411f-l*.036f),z+.077f,w-.107f,.019f,.027f);
        }
        for(int i=0;i<5;i++){
            float x=(i-2)*6.1f;
            Add(basalt,x,.152f,-15.899f,6.09f,.35f,.17f);
            for(int k=0;k<6;k++){
                float px=x+(k-2.5f)*.89f;
                if((i!=2||k<2||k>3)&&!(i==0&&(k==3||k==4)))Pane(px,1.247f,-15.879f,.891f,1.84f,(i+2*k)%3);
                Pane(px,4.07f,-15.917f,.893f,1.39f,k+i);
            }
            Add(board[i],x,2.61f,-15.84f,5.82f,.81f,.27f);
            Sign(labels[i],new Vector3(x,2.61f,-15.652f),.296f,chalk,board[i],5.71f,true);
            Add(steel,x,3.136f,-15.789f,6.1f,.097f,.49f);
            Add(basalt,x,3.056f,-15.827f,6.1f,.058f,.275f);
            Add(basalt,x,5.18f,-15.941f,6.085f,.032f,.067f);
            if(i==1||i==3){
                Add(board[i],x,2.177f,-15.47f,5.54f,.086f,.917f,13);
                Add(board[i],x,2.015f,-15.046f,5.532f,.159f,.065f);
                for(int k=0;k<10;k++)Add(chalk,x-2.54f+k*.55f,2.218f,-15.457f,.064f,.02f,.925f,13);
            }
            if(i!=2){
                Add(steel,x+2.09f,5.89f,-17.05f,1.43f,.72f,.92f);
                for(int k=0;k<7;k++)Add(basalt,x+2.09f,5.636f+k*.084f,-16.58f,1.28f,.02f,.04f);
            }
        }
        for(int i=0;i<6;i++){
            float x=-15.25f+i*6.1f;
            Add(steel,x,2.77f,-15.86f,.34f,5.54f,.286f);
            for(int k=0;k<8;k++)Add(basalt,x,.51f+k*.581f,-15.71f,.34f,.015f,.02f);
        }
        // Terraced skyline behind the map boundary.
        for(int i=0;i<10;i++){
            float x=-48+i*10.7f,z=-26.8f-i%3*4.6f;
            int floors=3+(i*7)%5;
            Add(i%2==0?steel:chalk,x,floors*1.32f-1,z,10.45f,floors*2.64f+2,7);
            Add(basalt,x,floors*2.64f,z,10.62f,.22f,7.18f);
            Add(steel,x-2,floors*2.64f+.81f,z,3.34f,1.65f,3.25f);
            for(int f=0;f<floors;f++)for(int k=-2;k<=2;k++){
                float px=x+k*1.88f;
                Add(glass[(i+k+f+5)%3],px,f*2.64f+1.3f,z+3.53f,1.51f,1.52f,.12f);
                Add(basalt,px,f*2.64f+1.3f,z+3.63f,.059f,1.5f,.091f);
            }
        }
        foreach(int side in new[]{-1,1})for(int i=0;i<3;i++){
            float x=side*(21+i*9.4f);
            Add(steel,x,3,-19,9.2f,9.4f,7);
            Add(basalt,x,7.73f,-19,9.36f,.24f,7.16f);
            for(int f=0;f<3;f++)for(int k=-2;k<=2;k++)Pane(x+k*1.61f,1.14f+f*2.64f,-15.46f,1.53f,1.74f,i+f);
        }
        // Render a recessed return on the otherwise blank west wall.
        for(int j=0;j<6;j++){
            float z=-6.96f+j*3.44f;
            for(int f=0;f<2;f++){
                // Both ground floor door bays must be left clear, including the projecting sill.
                if(f==0&&(j==0||j==2))continue;
                float y=1.33f+f*2.11f;
                Add(basalt,-13.22f,y,z,.1f,1.29f,2.18f);
                Add(glass[j%3],-13.152f,y,z,.035f,1.2f,2.09f);
                Add(steel,-13.121f,y,z,.07f,1.21f,.047f);
                Add(steel,-13.145f,y-.63f,z,.26f,.06f,2.35f);
            }
        }
        foreach(var batch in buckets){
            var node=new GameObject("은하빌딩 창호와 배경동",typeof(MeshFilter),typeof(MeshRenderer));
            var mesh=new Mesh();mesh.CombineMeshes(batch.Value.ToArray());
            node.GetComponent<MeshFilter>().sharedMesh=mesh;
            node.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(null,batch.Key);
        }
        Object.Destroy(template);
    }
}
}
