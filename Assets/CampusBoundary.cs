using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void CampusBoundary(){
        // Close the gaps between the gym, school and perimeter without crossing the entrance.
        void Segment(float x,float z,float width,float depth,bool brick){
            var center=P(x,0,z);
            if(brick){
                var wall=B("교정 벽돌 담장",center+Vector3.up*1.1f,new Vector3(width,2.2f,depth),2,8);
                StreetFinish.Wrap(wall,"red_bricks_02",1.94f);
                ColorPart("담장 석재 두겁",center+Vector3.up*2.241f,new Vector3(width*SchoolScale+(width>depth?-.064f:.063f),.086f,depth*SchoolScale+.063f),satin);
            }
            var edge=new GameObject("교정 추락 방지 경계");
            edge.layer=8;edge.transform.SetParent(School.transform,true);edge.transform.position=center+Vector3.up*2.23f;
            edge.AddComponent<BoxCollider>().size=new Vector3(width*SchoolScale,4.94f,depth*SchoolScale);
        }
        Segment(0,-67.72f,99.8f,.32f,false);
        Segment(-49.75f,-40.7f,.29f,54.1f,false);
        Segment(49.75f,-56.35f,.29f,22.8f,false);
        Segment(53.87f,-16.36f,.31f,5.24f,true);
        Segment(57.105f,-18.95f,6.16f,.27f,true);
        Segment(60.32f,-19.89f,.27f,2.07f,true);
    }
}
}