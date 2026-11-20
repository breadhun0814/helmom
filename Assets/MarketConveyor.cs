using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal sealed class MarketConveyor : MonoBehaviour
    {
        internal const float Low=-3.50f, High=2.27f, Rise=2.95f, Speed=.49f;
        static readonly Color metal=new Color(.53f,.56f,.57f);
        static readonly Color black=new Color(.105f,.12f,.13f);
        static readonly Color yellow=new Color(.87f,.67f,.11f);
        Transform[] treads;
        float x,y,direction,phase;

        internal static void Build(float x,float y,int direction)
        {
            var support=Box("에스컬레이터 승강 경사 충돌",Point(x,(Low+High)*.5f,y+1.385f),
                Point(1.13f,6.49f,.17f),metal,9);
            support.rotation=Quaternion.Euler(-27.1f,0,0);
            support.GetComponent<MeshRenderer>().enabled=false;
            var equipment=new GameObject(direction>0?"상행 에스컬레이터":"하행 에스컬레이터");
            equipment.transform.SetParent(BuildParent,false);
            var moving=equipment.AddComponent<MarketConveyor>();
            moving.x=x; moving.y=y; moving.direction=direction;
            moving.treads=new Transform[19];
            foreach(int side in new[]{-1,1})
            {
                float railX=x+side*.56f;
                var p=Box("스테인리스 스커트 가드",Point(railX,(Low+High)*.5f,y+1.39f),
                    Point(.11f,6.53f,.44f),metal,ObstacleLayer);
                p.rotation=Quaternion.Euler(-27.1f,0,0);
                var guard=Box("에스컬레이터 강화유리 난간",Point(railX,(Low+High)*.5f,y+1.92f),
                    Point(.036f,6.52f,.67f),Color.white);
                guard.rotation=Quaternion.Euler(-27.1f,0,0);
                guard.GetComponent<MeshRenderer>().sharedMaterial=EntranceDetails.Glass;
                DetailModels.Tube("고무 핸드레일",Point(railX,Low-.12f,y+.88f),
                    Point(railX,High+.12f,y+Rise+.88f),.079f,black,false);
                for(int end=0;end<=1;end++)
                {
                    float z=end==0?Low:High;
                    float h=end==0?y:y+Rise;
                    var nose=Shape("핸드레일 돌아가는 둥근 끝",PrimitiveType.Sphere,Point(railX,z,h+.61f),
                        new Vector3(.114f,.616f,.52f),black);
                    Box("에스컬레이터 정지 버튼",Point(railX,z+(end==0?-.26f:.26f),h+.47f),
                        Point(.066f,.034f,.052f),new Color(.67f,.09f,.075f));
                }
            }
            foreach(int end in new[]{0,1})
            {
                float z=end==0?Low:High;
                float h=end==0?y:y+Rise;
                Box("에스컬레이터 콤플레이트",Point(x,z,h+.015f),Point(1.01f,.21f,.027f),yellow);
                for(int strip=0;strip<10;strip++)
                    Box("콤플레이트 홈",Point(x+(strip-4.5f)*.093f,z,h+.030f),
                        Point(.011f,.19f,.004f),black);
            }
            for(int i=0;i<moving.treads.Length;i++)
            {
                var step=Box("움직이는 리브 디딤판",Vector3.zero,Point(1.04f,.305f,.15f),black);
                step.SetParent(moving.transform,false);
                moving.treads[i]=step;
                var edge=Box("디딤판 노란 경계선",Vector3.zero,Point(.99f,.031f,.009f),yellow);
                edge.SetParent(step,false);
                // The tread cube's child uses normalized dimensions so the rail stays thin.
                edge.localPosition=new Vector3(0,.506f,.438f);
                edge.localScale=new Vector3(.96f,.06f,.10f);
                for(int line=0;line<8;line++)
                {
                    var rib=Box("디딤판 미끄럼 방지 홈",Vector3.zero,Vector3.one,metal);
                    rib.SetParent(step,false);
                    rib.localPosition=new Vector3((line-3.5f)*.108f,.504f,-.03f);
                    rib.localScale=new Vector3(.009f,.035f,.73f);
                }
            }
            moving.Update();
        }

        void Update()
        {
            if(treads==null) return;
            phase=Mathf.Repeat(phase+Time.deltaTime*Speed*direction/(High-Low),1f);
            for(int i=0;i<treads.Length;i++)
            {
                float t=Mathf.Repeat((float)i/treads.Length+phase,1f);
                treads[i].position=Point(x,Mathf.Lerp(Low,High,t),y+Rise*t-.054f);
            }
        }

        internal static float Push(float center,Vector3 where)
        {
            if(where.z<Low+.08f||where.z>High+.10f) return 0f;
            float across=where.x-center;
            int direction=Mathf.Abs(across-5.39f)<.51f?1:Mathf.Abs(across-6.89f)<.51f?-1:0;
            float floor=Rise*Mathf.Clamp01((where.z-Low)/(High-Low));
            int level=Mathf.RoundToInt((where.y-floor)/Rise);
            bool onBelt=level>=0&&level<2&&Mathf.Abs(where.y-(level*Rise+floor))<.26f;
            return onBelt?direction*Speed:0f;
        }
    }
}
