using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class DetailModels
    {
        internal static readonly Color Steel = new Color(.37f,.40f,.38f);

        internal static Transform Tube(string name,Vector3 a,Vector3 b,float diameter,Color color,bool bareMetal = true)
        {
            Vector3 path=b-a;
            var item=Shape(name,PrimitiveType.Cylinder,(a+b)*.5f,
                new Vector3(diameter,path.magnitude*.5f,diameter),color);
            item.rotation=Quaternion.FromToRotation(Vector3.up,path.normalized);
            if (bareMetal) FinishDetail(item,3,new Color(.72f,.74f,.72f));
            return item;
        }

        internal static void ChairLegs(float x,float z,float floor,float seat,float spanX,float spanZ)
        {
            foreach (int side in new[]{-1,1})
            foreach (int end in new[]{-1,1})
            {
                Vector3 top=Point(x+side*spanX,z+end*spanZ,floor+seat);
                Vector3 bottom=Point(x+side*(spanX+.034f),z+end*(spanZ+.036f),floor+.018f);
                Tube("의자 철제 다리",bottom,top,.031f,Steel);
                Shape("의자 다리 고무발",PrimitiveType.Cylinder,bottom,
                    new Vector3(.052f,.022f,.052f),new Color(.12f,.15f,.14f));
            }
        }

        internal static void FinishDetail(Transform target,int tile,Color tint)
        {
            var image=PhotoArt.Details[tile];
            if(image==null) return;
            target.GetComponent<MeshRenderer>().sharedMaterial=TexturedMaterial(image,tint);
        }

        internal static void WalkwayDetails()
        {
            Drain(-5.72f,-6.09f,.02f);
            Drain(5.06f,-7.89f,.02f);
            Drain(-2.10f,22.18f,-1.36f);
            Drain(6.42f,27.58f,-1.36f);
            Drain(-4.83f,41.23f,-1.35f);
            ParkingCurb(-23.5f,24.65f);
            ParkingCurb(-23.5f,27.15f);
            ParkingCurb(23.6f,29.6f);
            ParkingCurb(23.6f,38.02f);
            Bollard(-3.8f,20.5f,-1.4f);
            Bollard(3.8f,20.5f,-1.4f);
            Bollard(7.13f,26.30f,-1.4f);
            Bollard(7.13f,28.06f,-1.4f);
        }

        static void Drain(float x,float z,float surface)
        {
            var frame=Box("배수구 테두리",Point(x,z,surface+.01f),Point(.58f,.39f,.021f),Steel);
            FinishDetail(frame,3,Color.white);
            var grate=Box("보행로 배수구 덮개",Point(x,z,surface+.025f),Point(.515f,.325f,.014f),
                new Color(.13f,.16f,.16f));
            FinishDetail(grate,4,Color.white);
        }

        static void Bollard(float x,float z,float ground)
        {
            Tube("차량 진입 방지봉",Point(x,z,ground),Point(x,z,ground+.73f),.104f,Steel);
            Shape("안전 반사띠",PrimitiveType.Cylinder,Point(x,z,ground+.57f),
                new Vector3(.109f,.038f,.109f),new Color(.83f,.72f,.33f));
        }

        static void ParkingCurb(float x,float z)
        {
            Box("주차 바퀴 멈춤턱",Point(x,z,-1.346f),Point(.21f,1.43f,.10f),new Color(.13f,.15f,.15f));
            for(int n=0;n<3;n++)
                Box("멈춤턱 반사면",Point(x,z-.39f+n*.39f,-1.291f),Point(.18f,.22f,.01f),
                    new Color(.82f,.63f,.25f));
        }
    }
}
