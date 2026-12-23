using System.Collections.Generic;
using UnityEngine;
using static Sightline.Chapter2;
using static Sightline.District;

namespace Sightline
{
    internal static class PlaygroundEquipment
    {
        static readonly Color zinc=new Color(.51f,.54f,.53f);
        static readonly Color rubber=new Color(.13f,.16f,.15f);
        static readonly Color concrete=new Color(.51f,.48f,.43f);

        internal static void Swing(float x,float z,float floor,int seats,Color enamel)
        {
            float half=seats==1?.98f:1.20f;
            float beam=floor+2.28f;
            foreach(int side in new[]{-1,1})
            {
                float px=x+side*half;
                foreach(int end in new[]{-1,1})
                {
                    Vector3 foot=Point(px,z+end*.70f,floor+.04f);
                    Vector3 top=Point(px,z+end*.049f,beam-.04f);
                    DetailModels.Tube("그네 사선 강관",foot,top,.089f,enamel,false);
                    var collision=Box("그네 기둥 충돌",Vector3.Lerp(foot,top,.5f),
                        new Vector3(.09f,(top-foot).magnitude,.09f),enamel,ObstacleLayer);
                    collision.rotation=Quaternion.FromToRotation(Vector3.up,top-foot);
                    collision.GetComponent<MeshRenderer>().enabled=false;
                    Box("콘크리트 기초",Point(px,z+end*.70f,floor+.021f),Point(.25f,.25f,.048f),concrete);
                    Box("기초 고정판",Point(px,z+end*.70f,floor+.055f),Point(.15f,.16f,.024f),zinc);
                    foreach(int bolt in new[]{-1,1})
                        Bolt(Point(px+bolt*.056f,z+end*.72f,floor+.076f));
                }
                DetailModels.Tube("그네 보강재",Point(px,z-.43f,floor+.87f),Point(px,z+.43f,floor+.87f),.048f,enamel,false);
            }
            DetailModels.Tube("그네 상부 강관",Point(x-half-.09f,z,beam),Point(x+half+.09f,z,beam),.103f,enamel,false);
            for(int seat=0;seat<seats;seat++)
            {
                float cx=x+(seat-(seats-1)*.5f)*1.03f;
                foreach(int side in new[]{-1,1})
                {
                    float sx=cx+side*.232f;
                    Shape("그네 베어링 하우징",PrimitiveType.Sphere,Point(sx,z,beam-.041f),
                        new Vector3(.088f,.103f,.101f),zinc);
                    Chain(sx,z,beam-.069f,floor+.51f);
                    DetailModels.Tube("그네 하부 연결 고리",Point(sx,z,floor+.478f),Point(sx,z,floor+.561f),.027f,zinc);
                    Shape("좌판 고정 와셔",PrimitiveType.Cylinder,Point(sx,z,floor+.499f),new Vector3(.061f,.005f,.061f),zinc);
                    Bolt(Point(sx,z,floor+.503f));
                }
                Shape("그네 압연 고무 좌석",PrimitiveType.Cube,Point(cx,z,floor+.482f),
                    new Vector3(.53f,.027f,.243f),rubber);
                DetailModels.Tube("그네 좌석 둥근 전면",Point(cx-.257f,z-.117f,floor+.483f),
                    Point(cx+.257f,z-.117f,floor+.483f),.032f,rubber,false);
                DetailModels.Tube("그네 좌석 둥근 뒤쪽",Point(cx-.257f,z+.117f,floor+.483f),
                    Point(cx+.257f,z+.117f,floor+.483f),.032f,rubber,false);
            }
        }

        static void Bolt(Vector3 p) => Shape("볼트 머리",PrimitiveType.Cylinder,p,
            new Vector3(.024f,.009f,.024f),zinc);

        static void Chain(float x,float z,float top,float bottom)
        {
            const int links=32,rings=16,sides=8;
            float pitch=(top-bottom)/links;
            float half=pitch*.5f+.0067f;
            var vertices=new List<Vector3>(links*rings*sides);
            var triangles=new List<int>(links*rings*sides*6);
            for(int link=0;link<links;link++)
            {
                float y=Mathf.Lerp(bottom,top,(link+.5f)/links);
                Vector3 side=link%2==0?Vector3.right:Vector3.forward;
                Vector3 depth=Vector3.Cross(side,Vector3.up);
                for(int i=0;i<rings;i++)
                {
                    float t=i*2*Mathf.PI/rings;
                    Vector3 radial=side*Mathf.Cos(t)+Vector3.up*Mathf.Sin(t);
                    Vector3 center=Point(x,z,y)+side*(.016f*Mathf.Cos(t))+Vector3.up*(half*Mathf.Sin(t));
                    for(int j=0;j<sides;j++)
                    {
                        float a=j*2*Mathf.PI/sides;
                        vertices.Add(center+.0064f*(radial*Mathf.Cos(a)+depth*Mathf.Sin(a)));
                        int start=link*rings*sides;
                        int here=start+i*sides+j;
                        int along=start+((i+1)%rings)*sides+j;
                        int around=start+i*sides+(j+1)%sides;
                        int opposite=start+((i+1)%rings)*sides+(j+1)%sides;
                        triangles.Add(here);triangles.Add(along);triangles.Add(around);
                        triangles.Add(along);triangles.Add(opposite);triangles.Add(around);
                    }
                }
            }
            CreateMesh("맞물린 아연 도금 그네 사슬",vertices,triangles,zinc,.45f,false);
        }

        internal static void Slide(float x,float z,float floor)
        {
            var vertices=new List<Vector3>();
            var triangles=new List<int>();
            // Extruded moulded plastic with rounded side walls and a level run-out.
            var profile=new[]{new Vector2(-.455f,.22f),new Vector2(-.419f,.26f),
                new Vector2(-.38f,.21f),new Vector2(-.334f,.045f),new Vector2(-.296f,.006f),
                new Vector2(0,0),new Vector2(.296f,.006f),new Vector2(.334f,.045f),
                new Vector2(.38f,.21f),new Vector2(.419f,.26f),new Vector2(.455f,.22f),
                new Vector2(.444f,.018f),new Vector2(.376f,-.04f),new Vector2(0,-.052f),
                new Vector2(-.376f,-.04f),new Vector2(-.444f,.018f)};
            const int segments=30;
            for(int i=0;i<=segments;i++)
            {
                float t=(float)i/segments;
                float h=Mathf.Lerp(1.12f,.13f,Mathf.SmoothStep(0,1,t));
                foreach(Vector2 p in profile)
                    vertices.Add(Point(x+p.x,z-2.48f*t,floor+h+p.y));
                if(i==0) continue;
                for(int j=0;j<profile.Length;j++)
                {
                    int a=(i-1)*profile.Length+j,b=(i-1)*profile.Length+(j+1)%profile.Length;
                    int c=a+profile.Length,d=b+profile.Length;
                    triangles.Add(a);triangles.Add(b);triangles.Add(c);
                    triangles.Add(b);triangles.Add(d);triangles.Add(c);
                }
            }
            CreateMesh("곡면 미끄럼판과 손잡이 일체형 플라스틱",vertices,triangles,new Color(.76f,.48f,.14f),.34f,true);
            foreach(int side in new[]{-1,1})
            {
                float px=x+side*.393f;
                DetailModels.Tube("미끄럼판 하단 고정 받침",Point(px,z-2.16f,floor),Point(px,z-2.16f,floor+.248f),.056f,zinc,false);
                Box("미끄럼판 받침 기초",Point(px,z-2.16f,floor+.018f),Point(.20f,.22f,.035f),concrete);
                DetailModels.Tube("미끄럼판 난간 보강 바",Point(x+side*.49f,z+.055f,floor+1.15f),
                    Point(x+side*.49f,z+.055f,floor+1.82f),.049f,zinc);
            }
        }

        internal static void Rider(float x,float z,float floor)
        {
            var blue=new Color(.22f,.46f,.49f);
            Box("스프링 놀이기구 기초",Point(x,z,floor+.021f),Point(.48f,.48f,.044f),concrete);
            Shape("스프링 베이스",PrimitiveType.Cylinder,Point(x,z,floor+.052f),
                new Vector3(.31f,.017f,.31f),zinc);
            for(int corner=0;corner<4;corner++)
                Bolt(Point(x+(corner%2==0?-.103f:.103f),z+(corner<2?-.103f:.103f),floor+.072f));
            Vector3 previous=Point(x+.101f,z,floor+.077f);
            for(int i=1;i<=43;i++)
            {
                float a=i*(8f*Mathf.PI/43);
                Vector3 next=Point(x+Mathf.Cos(a)*.101f,z+Mathf.Sin(a)*.101f,floor+.077f+i*.0076f);
                DetailModels.Tube("스프링 코일",previous,next,.023f,zinc,false);
                previous=next;
            }
            Shape("놀이기구 성형 몸통",PrimitiveType.Sphere,Point(x,z,floor+.548f),
                new Vector3(.30f,.30f,.72f),blue);
            Shape("놀이기구 검정 고무 안장",PrimitiveType.Sphere,Point(x,z+.062f,floor+.684f),
                new Vector3(.254f,.068f,.335f),rubber);
            Shape("놀이기구 성형 머리",PrimitiveType.Sphere,Point(x,z-.266f,floor+.695f),
                new Vector3(.264f,.34f,.30f),blue);
            DetailModels.Tube("놀이기구 손잡이",Point(x-.235f,z-.260f,floor+.742f),
                Point(x+.235f,z-.260f,floor+.742f),.035f,zinc);
            DetailModels.Tube("놀이기구 발받침",Point(x-.235f,z-.017f,floor+.454f),
                Point(x+.235f,z-.017f,floor+.454f),.043f,zinc);
            foreach(int side in new[]{-1,1})
            {
                DetailModels.Tube("놀이기구 미끄럼 방지 손잡이",Point(x+side*.148f,z-.26f,floor+.742f),
                    Point(x+side*.241f,z-.26f,floor+.742f),.049f,rubber,false);
                Shape("놀이기구 원형 눈 마개",PrimitiveType.Sphere,Point(x+side*.119f,z-.313f,floor+.744f),
                    new Vector3(.028f,.037f,.037f),rubber);
            }
        }

        static void CreateMesh(string name,List<Vector3> vertices,List<int> triangles,Color tint,float gloss,bool solid)
        {
            var go=new GameObject(name,typeof(MeshRenderer),typeof(MeshFilter));
            if(BuildParent!=null) go.transform.SetParent(BuildParent,true);
            var model=new Mesh{ name=name };
            model.SetVertices(vertices);
            model.SetTriangles(triangles,0);
            model.RecalculateNormals();
            go.GetComponent<MeshFilter>().sharedMesh=model;
            var material=TexturedMaterial(null,tint);
            material.SetFloat("_Glossiness",gloss);
            go.GetComponent<MeshRenderer>().sharedMaterial=material;
            if(solid)
            {
                go.layer=ObstacleLayer;
                go.AddComponent<MeshCollider>().sharedMesh=model;
            }
        }
    }
}
