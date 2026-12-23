using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StairDetails(){
        var frame=new Color(.32f,.361f,.38f);
        var oak=new Color(.54f,.315f,.16f);
        var frosted=new Texture2D(192,384,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        var seed=new System.Random(47);
        for(int v=0;v<384;v++)for(int u=0;u<192;u++){
            float ht=v/383f;
            float margin=Mathf.Min(Mathf.Min(u,191-u),Mathf.Min(v,383-v));
            float glow=.83f+.17f*Mathf.SmoothStep(0,1,margin/18f);
            float mist=Mathf.PerlinNoise(u*.019f,v*.017f)*.064f;
            var light=Color.Lerp(new Color(.58f,.675f,.71f),new Color(.92f,.97f,1),Mathf.SmoothStep(0,1,ht*1.45f));
            var c=light*(glow+mist+(float)seed.NextDouble()*.048f);c.a=1;
            frosted.SetPixel(u,v,c);
        }
        frosted.Apply(true,true);
        var glass=new Material(Shader.Find("Standard")){mainTexture=frosted};
        glass.SetTexture("_EmissionMap",frosted);
        glass.color=new Color(.73f,.79f,.85f);glass.SetFloat("_Glossiness",.04f);
        glass.EnableKeyword("_EMISSION");
        glass.SetColor("_EmissionColor",new Color(.85f,.9f,.93f));
        foreach(float x in new[]{-45f,45f,-3.56f}){
            bool middle=x>-10&&x<10;
            float s=middle?-1:1,entry=middle?-19.1f:1.1f;
            var start=P(x,0,entry);
            var g=new SchoolMillwork(start);
            Vector3 At(float dx,float h,float forward)=>start+new Vector3(dx,h,s*forward);
            void Wall(float dx,float h,float z,float width,float height,float depth){
                var part=B("계단실 미장벽",At(dx,h,z),new Vector3(width/SchoolScale,height,depth/SchoolScale));
                StreetFinish.Wrap(part,"white_plaster_02",3.75f);
            }
            // Both runs share a 1.8 m landing, with walls flush to the sides.
            Wall(0,7.08f,5.47f,4.16f,14.16f,.16f);
            foreach(float side in new[]{-1f,1f}){
                bool open=middle?side>0:Mathf.Sign(x)!=side;
                float rear=open?0:-3.28f;
                Wall(1.996f*side,7.08f,(rear+5.39f)/2,.16f,14.16f,5.39f-rear);
            }
            Wall(0,7.08f,-3.36f,4.16f,14.16f,.16f);
            if(middle){
                // Keep the ground floor passage out to the yard open.
                Wall(5.65f,7.08f,-2.32f,.16f,14.16f,3.68f);
                Wall(3.868f,8.81f,.08f,3.584f,10.55f,.16f);

                Wall(2.115f,7.08f,-3.04f,.33f,14.16f,.48f);
                Wall(3.82f,3.38f,12.93f,3.73f,.15f,25.85f);
                Wall(3.82f,3.405f,.082f,3.68f,.266f,.16f);
            }
            for(int floor=0;floor<4;floor++){
                float y=floor*FloorHeight;
                if(middle)Wall(3.83f,y+3.22f,-1.4f,3.72f,.15f,2.85f);
                Wall(0,y+3.22f,-1.64f,3.93f,.15f,3.28f);
                if(floor==3)Wall(0,y+3.222f,2.695f,3.93f,.15f,5.39f);
                if(floor==0||floor==3){
                    float cx=(floor==0?-s:s)*.97f;
                    Wall(cx,y+1.65f,.084f,1.94f,3.31f,.172f);
                    g.Piece(At(cx,y,0),0,.079f,-s*.016f,1.92f,.156f,.041f,frame);
                    g.Piece(At(cx,y,0),0,1.58f,-s*.022f,.73f,.89f,.052f,steelBlue);
                    FacingSign(At(cx,y+1.59f,-.055f),(floor+1)+"F",.104f,s<0?180:0);
                }
                g.Piece(At(0,y,-3.26f),0,.07f,0,3.83f,.14f,.045f,frame);
                g.Piece(At(0,y,-3.24f),0,1.72f,0,1.59f,.49f,.062f,steelBlue);
                FacingSign(At(0,y+1.72f,-3.193f),(floor+1)+"F    "+(middle?"중앙 계단":x<0?"서쪽 계단":"동쪽 계단"),.053f,s>0?180:0);
                LightingStrip(At(0,y+3.043f,-1.67f),1.3f);
                var light=new GameObject("계단실 천장등").AddComponent<Light>();
                light.transform.SetParent(School.transform,true);
                light.transform.position=At(0,y+2.64f,-1.31f);
                light.range=6.8f;light.intensity=1.58f;light.color=new Color(1,.968f,.928f);
                if(floor==3)continue;
                float h=y+1.8f;
                var sill=At(0,h,5.31f);
                var accent=middle?new Color(.27f,.514f,.48f):x<0?new Color(.651f,.38f,.35f):new Color(.32f,.458f,.589f);
                foreach(float wallSide in new[]{-1f,1f}){
                    float sideX=wallSide*1.91f;
                    float end=wallSide==s?y:y+3.6f;
                    var p=At(sideX,end,0);var q=At(sideX,h,3.6f);var r=At(sideX,h,5.25f);
                    for(int i=0;i<3;i++){
                        float baseY=i==0?.035f:i==1?1.232f:1.357f;
                        float thick=i==0?.134f:i==1?.099f:.023f;
                        var tone=i==0?frame:i==1?accent:oak;
                        var up=Vector3.up*baseY;
                        g.WallStripe(p+up,q+up,thick,-wallSide,tone);
                        g.WallStripe(q+up,r+up,thick,-wallSide,tone);
                    }
                    for(int k=0;k<2;k++){
                        var handle=At(wallSide*(.81f+k*.163f),h+1.59f,5.241f);
                        g.Piece(handle,0,0,0,.039f,.164f,.037f,frame,.006f);
                        g.Rod(handle,handle+Vector3.back*s*.057f,.012f,satin);
                        g.Rod(handle+Vector3.back*s*.057f,handle+Vector3.back*s*.057f+Vector3.up*.113f,.014f,satin);
                    }
                    for(int k=0;k<4;k++){
                        var plate=At(sideX,Mathf.Lerp(end,h,.09f+.27f*k)+.84f,.324f+.972f*k);
                        g.Rod(plate,plate-Vector3.right*wallSide*.023f,.053f,frame,16);
                        g.Rod(plate,plate-Vector3.right*wallSide*.121f,.014f,satin,12);
                    }
                }
                g.Piece(sill,0,.55f,0,3.82f,1.1f,.106f,new Color(.79f,.795f,.774f));
                g.Piece(sill,0,.93f,-s*.101f,3.78f,.08f,.224f,frame);
                for(int j=0;j<4;j++){
                    var pane=ColorPart("계단참 채광 유리",At((j-1.5f)*.9f,h+2.025f,5.303f),new Vector3(.87f,2.08f,.036f),chalkWhite);
                    pane.GetComponent<Renderer>().sharedMaterial=glass;
                }
                for(int j=-2;j<=2;j++)g.Piece(sill,j*.9f,2.025f,-s*.046f,.05f,2.16f,.098f,frame);
                foreach(float height in new[]{.966f,2.38f,3.09f})g.Piece(sill,0,height,-s*.05f,3.64f,.055f,.104f,frame);
                for(int j=-6;j<=6;j++)g.Rod(At(j*.287f,h,5.02f),At(j*.287f,h+1.047f,5.02f),.015f,satin,10);
                g.Rod(At(-1.86f,h+1.06f,5.02f),At(1.86f,h+1.06f,5.02f),.035f,oak,12);
                var bounce=new GameObject("계단참 채광").AddComponent<Light>();bounce.transform.SetParent(School.transform,true);
                bounce.transform.position=At(0,h+2.04f,4.54f);bounce.range=7.15f;bounce.intensity=1.46f;bounce.color=new Color(.89f,.963f,1);
                foreach(int edge in new[]{-1,1})for(int j=-2;j<=2;j++){
                    var pad=At(.97f*edge+j*.298f,y+(edge==s?0:3.6f),-.395f);
                    g.Piece(pad,0,.007f,0,.294f,.011f,.293f,honey);
                    for(int u=-2;u<=2;u++)for(int n=-2;n<=2;n++)g.Cup(pad+new Vector3(u*.056f,.012f,n*.056f),.0145f,.011f,.005f,oak,6);
                }
            }
            g.Done("학교 계단실 창호와 보호 난간",School.transform);
        }
    }
}
}