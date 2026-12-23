using UnityEngine;

namespace Sightline
{
    internal static class StoryDrawing
    {
        static Texture2D drawing;
        internal static Texture2D Cartoon
        {
            get
            {
                if(drawing!=null)return drawing;
                var file=System.IO.Path.Combine(Application.streamingAssetsPath,"Scenario","Doyun.png");
                if(System.IO.File.Exists(file)){
                    var scan=new Texture2D(2,2,TextureFormat.RGBA32,true);
                    if(scan.LoadImage(System.IO.File.ReadAllBytes(file),true)){
                        scan.filterMode=FilterMode.Trilinear;scan.wrapMode=TextureWrapMode.Clamp;
                        return drawing=scan;
                    }
                    Object.Destroy(scan);
                }
                const int width=600,height=300;
                var pixels=new Color32[width*height];
                for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(230,225,207,255);
                void Stroke(int x0,int y0,int x1,int y1)
                {
                    int count=Mathf.Max(Mathf.Abs(x1-x0),Mathf.Abs(y1-y0));
                    for(int step=0;step<=count;step++)
                    {
                        float t=count==0?0:(float)step/count;
                        int x=Mathf.RoundToInt(Mathf.Lerp(x0,x1,t)),y=Mathf.RoundToInt(Mathf.Lerp(y0,y1,t));
                        for(int dy=-1;dy<=1;dy++)
                        for(int dx=-1;dx<=1;dx++)
                            if(x+dx>=0&&x+dx<width&&y+dy>=0&&y+dy<height)
                                pixels[(y+dy)*width+x+dx]=new Color32(55,65,62,255);
                    }
                }
                void Circle(int x,int y,int radius)
                {
                    for(int i=0;i<32;i++)
                    {
                        float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;
                        Stroke(x+Mathf.RoundToInt(Mathf.Cos(a)*radius),y+Mathf.RoundToInt(Mathf.Sin(a)*radius),
                            x+Mathf.RoundToInt(Mathf.Cos(b)*radius),y+Mathf.RoundToInt(Mathf.Sin(b)*radius));
                    }
                }
                void Person(int x,int y,bool asleep)
                {
                    Circle(x,y,12);
                    Stroke(x-15,y-17,x+15,y-17);Stroke(x,y-12,x,y-42);
                    if(asleep){Stroke(x-6,y+1,x-1,y+1);Stroke(x+3,y+1,x+8,y+1);}
                    else {Circle(x-5,y+2,1);Circle(x+5,y+2,1);}
                }
                for(int cell=0;cell<4;cell++)
                {
                    int x=8+(cell%2)*300,y=8+(cell/2)*150;
                    Stroke(x,y,x+280,y);Stroke(x,y,x,y+130);Stroke(x+280,y,x+280,y+130);Stroke(x,y+130,x+280,y+130);
                    if(cell==2)
                    {
                        Stroke(x+35,y+90,x+130,y+90);Stroke(x+130,y+90,x+145,y+65);
                        Stroke(x+145,y+65,x+162,y+60);
                        Stroke(x+160,y+60,x+180,y+65);
                    }
                    else if(cell==3)
                    {
                        Stroke(x+145,y+93,x+156,y+77);Stroke(x+152,y+97,x+164,y+81);
                        Stroke(x+60,y+30,x+220,y+30);
                        Stroke(x+132,y+53,x+144,y+47);Stroke(x+147,y+62,x+154,y+49);
                    }
                    else
                    {
                        Person(x+70,y+90,false);Person(x+145,y+90,false);Person(x+222,y+52,cell==1);
                        Stroke(x+35,y+53,x+105,y+53);Stroke(x+112,y+53,x+181,y+53);
                        Stroke(x+184,y+40,x+257,y+40);
                        if(cell==1)
                        {
                            Stroke(x+228,y+88,x+239,y+88);Stroke(x+239,y+88,x+229,y+77);
                            Stroke(x+229,y+77,x+240,y+77);
                        }
                    }
                }
                drawing=new Texture2D(width,height,TextureFormat.RGBA32,false){name="도윤이 그린 분필 네 컷"};
                drawing.SetPixels32(pixels);drawing.Apply(false,true);
                return drawing;
            }
        }
    }
}
