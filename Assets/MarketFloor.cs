using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class MarketFloor
    {
        static readonly Color frame=new Color(.31f,.36f,.36f),tile=new Color(.82f,.82f,.78f);
        static readonly Color blue=new Color(.18f,.33f,.41f),steel=new Color(.56f,.58f,.57f);
        static Texture2D porcelain;
        internal static Texture2D Porcelain
        {
            get
            {
                if(porcelain!=null) return porcelain;
                const int n=128;
                porcelain=new Texture2D(n,n,TextureFormat.RGBA32,true){name="마트 포세린 타일과 줄눈"};
                var pixels=new Color32[n*n];
                for(int z=0;z<n;z++)
                for(int x=0;x<n;x++)
                {
                    float shade=.81f+Mathf.PerlinNoise(x*.094f,z*.095f)*.095f;
                    if(x<2||z<2) shade*=.70f;
                    pixels[z*n+x]=new Color(shade,shade,shade*.97f);
                }
                porcelain.SetPixels32(pixels);
                porcelain.Apply(true,true);
                return porcelain;
            }
        }

        internal static void Fit(float x,float y,int floor)
        {
            string aisle=floor==0?"신선식품 · 음료":floor==1?"가공식품 · 과자":"생활용품";
            Sign(aisle,Point(x-1.3f,1.04f,y+2.34f),.25f,Color.white,blue,3.56f);
            for(int row=0;row<2;row++)
            for(int col=0;col<2;col++)
            {
                if(floor==0&&row==0) continue;
                SolidProps.GroceryShelf(x-5.36f+col*3.74f,1.05f+row*2.35f,y);
            }
            if(floor!=0)
            {
                SolidProps.GroceryShelf(x-5.36f,-2.29f,y);
                SolidProps.GroceryShelf(x-1.62f,-2.29f,y);
            }
            else
            {
                Produce(x-5.55f,.70f,y);
                Produce(x-2.85f,.70f,y);
                Sign("과일 · 채소",Point(x-4.18f,-.17f,y+1.77f),.15f,Color.white,blue,1.64f);
                Sign("우유 · 냉장식품",Point(x-3.57f,6.27f,y+2.37f),.20f,Color.white,blue,2.64f);
                for(int cooler=0;cooler<3;cooler++) Cooler(x-6.24f+cooler*2.50f,6.63f,y);
                for(int checkout=0;checkout<2;checkout++) Checkout(x+.12f+checkout*2.19f,-3.55f,y);
                Sign("계산대 · 나가는 곳",Point(x+1.34f,-3.66f,y+2.38f),.21f,Color.white,blue,2.69f);
            }
            for(int i=0;i<3;i++)
            {
                float z=-4.65f+i*4.05f;
                Box("마트 LED 직부 조명",Point(x-5.28f,z,y+2.84f),Point(3.06f,.12f,.055f),Color.white);
                Box("마트 천장 공조구",Point(x+1.1f,z,y+2.85f),Point(.59f,.62f,.031f),steel);
            }
        }

        static void Produce(float x,float z,float y)
        {
            var wood=new Color(.47f,.34f,.22f);
            Box("농산 매대 받침",Point(x,z,y+.33f),Point(2.10f,.89f,.65f),frame,ObstacleLayer);
            Box("농산물 진열 상판",Point(x,z,y+.679f),Point(2.16f,.94f,.11f),wood);
            for(int bin=0;bin<3;bin++)
            {
                float cx=x+(bin-1)*.70f;
                Box("농산 출하 상자",Point(cx,z,y+.755f),Point(.65f,.83f,.11f),wood);
                var fruit=bin==0?new Color(.62f,.12f,.082f):bin==1?new Color(.87f,.42f,.07f):new Color(.29f,.46f,.12f);
                for(int i=0;i<16;i++)
                {
                    float r=.84f+Mathf.PerlinNoise(i*.894f,bin*4.29f)*.26f;
                    Shape("낱개 농산물",PrimitiveType.Sphere,
                        Point(cx+(i%4-1.5f)*.142f,z+(i/4-1.5f)*.162f,y+.88f+(i%3)*.019f),
                        new Vector3(.145f,.122f,.136f)*r,Color.Lerp(fruit,tile,(i%4)*.034f));
                }
                Box("농산물 가격표",Point(cx,z-.455f,y+.745f),Point(.118f,.014f,.06f),tile);
            }
        }

        static void Cooler(float x,float z,float y)
        {
            Box("냉장 쇼케이스 본체",Point(x,z,y+1.01f),Point(2.39f,.82f,2.02f),frame,ObstacleLayer)
                .GetComponent<MeshRenderer>().enabled=false;
            Box("냉장 쇼케이스 뒤판",Point(x,z+.38f,y+1.1f),Point(2.4f,.065f,2.19f),steel);
            Box("냉장 쇼케이스 냉기 커튼",Point(x,z-.35f,y+2.04f),Point(2.38f,.112f,.142f),frame);
            for(int level=0;level<4;level++)
            {
                float fy=y+.21f+level*.452f;
                Box("냉장 쇼케이스 선반",Point(x,z,fy),Point(2.37f,.75f,.06f),tile);
                for(int i=0;i<7;i++)
                {
                    float xx=x+(i-3)*.296f;
                    Box("냉장 유제품 종이팩",Point(xx,z-.098f,fy+.159f),Point(.187f,.205f,.255f),
                        (i+level)%3==0?blue:tile);
                    var label=Box("유제품 인쇄띠",Point(xx,z-.205f,fy+.155f),Point(.17f,.008f,.23f),Color.white);label.GetComponent<Renderer>().sharedMaterial=InteriorFinish.FrontLabel(i%3==0?3:4);
                    if(i%3==0)InteriorFinish.Price(Point(xx,z-.383f,fy-.015f),i+level);
                }
            }
            EntranceDetails.GlassPanel("냉장고 강화유리",Point(x,z-.405f,y+1.11f),Point(2.39f,.016f,1.88f));
            for(int i=-1;i<=1;i++)
                Box("냉장 문 프레임",Point(x+i*1.16f,z-.438f,y+1.096f),Point(.047f,.075f,1.93f),frame);
        }

        static void Checkout(float x,float z,float y)
        {
            var body=Box("계산대 본체",Point(x,z,y+.433f),Point(.78f,2.72f,.84f),blue,ObstacleLayer);InteriorFinish.Round(body,.035f);
            Box("계산대 상품 벨트",Point(x,z-.32f,y+.872f),Point(.66f,1.63f,.041f),new Color(.14f,.15f,.15f));
            Box("바코드 스캐너",Point(x,z+.67f,y+.87f),Point(.59f,.35f,.055f),steel);
            Box("스캐너 유리창",Point(x,z+.67f,y+.902f),Point(.28f,.22f,.012f),new Color(.12f,.2f,.2f));
            Box("스캐너 적색 스캔선",Point(x,z+.67f,y+.91f),Point(.23f,.006f,.003f),new Color(.63f,.12f,.08f));
            Box("계산대 모니터 받침",Point(x+.28f,z+.74f,y+1.047f),Point(.098f,.114f,.31f),frame);
            Box("계산대 모니터",Point(x+.28f,z+.73f,y+1.18f),Point(.32f,.085f,.24f),frame);
            Box("결제 표시 패널",Point(x+.28f,z+.681f,y+1.18f),Point(.27f,.016f,.179f),new Color(.24f,.46f,.38f));
        }
    }
}
