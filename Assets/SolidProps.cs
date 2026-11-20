using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class SolidProps
    {
        static readonly Color steel=new Color(.37f,.42f,.41f);
        static readonly Color black=new Color(.073f,.085f,.081f);
        static readonly Color[] brands={
            new Color(.74f,.45f,.23f),new Color(.63f,.32f,.26f),new Color(.73f,.72f,.46f),
            new Color(.32f,.46f,.37f),new Color(.43f,.57f,.66f),new Color(.79f,.74f,.64f)
        };

        internal static void GroceryShelf(float x,float z,float floor)
        {
            var body=Box("진열대 이동 충돌",Point(x,z,floor+1.03f),Point(2.92f,.73f,2.06f),steel,ObstacleLayer);
            body.GetComponent<MeshRenderer>().enabled=false;
            Box("진열대 뒤 철판",Point(x,z+.366f,floor+1.06f),Point(2.92f,.051f,2.10f),steel);
            foreach(int side in new[]{-1,1})
            {
                Box("진열대 측판",Point(x+side*1.438f,z,floor+1.042f),Point(.055f,.75f,2.08f),steel);
                DetailModels.Tube("진열대 금속 지지대",Point(x+side*1.427f,z-.37f,floor),
                    Point(x+side*1.427f,z-.37f,floor+2.13f),.036f,steel);
            }
            for(int row=0;row<5;row++)
            {
                float y=floor+.18f+row*.46f;
                Box("진열대 깊은 선반",Point(x,z,y),Point(2.82f,.73f,.037f),steel);
                Box("가격표 레일",Point(x,z-.374f,y-.006f),Point(2.86f,.04f,.05f),new Color(.78f,.78f,.69f));
                if(row==4) continue;
                for(int col=0;col<7;col++){
                    Product(x-1.19f+col*.385f,z-.17f,y+.021f,(col+row*3)%brands.Length,row%3);
                    Product(x-1.19f+col*.385f,z+.13f,y+.021f,(col+row*3)%brands.Length,row%3);
                    if(col%3==0)InteriorFinish.Price(Point(x-1.19f+col*.385f,z-.401f,y-.009f),col+row);
                }
            }
        }

        static void Product(float x,float z,float floor,int brand,int type)
        {
            Color color=brands[brand];
            if(type==0)
            {
                var carton=Box("종이 상자 상품",Point(x,z,floor+.168f),Point(.271f,.229f,.332f),color);
                carton.rotation=Quaternion.Euler(0,(brand-2)*1.9f,0);
                var label=Box("상품 앞면 라벨",Point(x,z-.119f,floor+.17f),Point(.245f,.008f,.299f),Color.white);label.GetComponent<Renderer>().sharedMaterial=InteriorFinish.FrontLabel((brand+Mathf.RoundToInt(floor*3))%8);
                Box("상자 접힘선",Point(x,z+.024f,floor+.336f),Point(.255f,.013f,.003f),darkColor(color));
                return;
            }

            float h=type==1?.223f:.319f;
            var body=Shape(type==1?"캔 상품":"병 상품",PrimitiveType.Cylinder,Point(x,z,floor+h*.50f),
                new Vector3(.173f,h*.50f,.173f),color);
            body.GetComponent<Renderer>().sharedMaterial=InteriorFinish.Label(type==1?3+(brand%3):brand%2==0?3:7);
            if(type==1)
            {
                Shape("캔 금속 윗면",PrimitiveType.Cylinder,Point(x,z,floor+h),
                    new Vector3(.167f,.012f,.167f),steel);
                Box("캔 따개",Point(x,z,floor+h+.015f),Point(.065f,.044f,.008f),steel);
            }
            else
            {
                Shape("병 어깨",PrimitiveType.Sphere,Point(x,z,floor+h-.035f),
                    new Vector3(.17f,.11f,.17f),color);
                Shape("병마개",PrimitiveType.Cylinder,Point(x,z,floor+h+.022f),
                    new Vector3(.089f,.025f,.089f),darkColor(color));
            }
        }

        static Color darkColor(Color c)=>Color.Lerp(c,black,.68f);

        internal static void BinHardware(float x,float z,float y)
        {
            foreach(int side in new[]{-1,1})
            {
                var wheel=Shape("수거함 회전 바퀴",PrimitiveType.Cylinder,Point(x+side*.31f,z+.19f,y+.094f),
                    new Vector3(.169f,.042f,.169f),black);
                wheel.rotation=Quaternion.Euler(0,0,90);
                Box("수거함 손잡이 브래킷",Point(x+side*.25f,z-.319f,y+.866f),Point(.065f,.080f,.095f),black);
                Box("바퀴 고정 철물",Point(x+side*.30f,z+.173f,y+.184f),Point(.058f,.105f,.18f),steel);
            }
            DetailModels.Tube("수거함 앞 손잡이",Point(x-.253f,z-.378f,y+.881f),
                Point(x+.253f,z-.378f,y+.881f),.034f,black,false);
            DetailModels.Tube("뚜껑 경첩",Point(x-.323f,z+.329f,y+1.105f),
                Point(x+.323f,z+.329f,y+1.105f),.041f,black,false);
            Box("수거함 뚜껑 이음선",Point(x,z-.273f,y+1.113f),Point(.74f,.054f,.032f),black);
        }
    }
}
