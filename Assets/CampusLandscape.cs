using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void CampusLandscape(){
        var greens=new Color(.264f,.349f,.243f);
        var metal=new Color(.182f,.227f,.231f);
        var stone=new Color(.584f,.571f,.496f);
        var clay=new Color(.586f,.321f,.198f);
        // Outside the playable perimeter, so that even the upper landings have a horizon.
        var soil=ColorPart("학교 주변 완충 녹지",P(0,0,-29)+Vector3.down*.41f,new Vector3(285,.46f,253),greens);
        StreetFinish.Wrap(soil,"grass_path_2",4.48f);
        foreach(int s in new[]{-1,1}){
            var street=ColorPart("정문 외곽 생활도로",P(0,0,s<0?-79:29)+Vector3.down*.219f,new Vector3(246,.14f,9),grout);
            StreetFinish.Wrap(street,"asphalt_01",3.1f);
            for(int i=0;i<5;i++){
                float x=-97+i*46+(s>0?11:0);
                var block=SceneProps.Put("apartment-tower-block",P(x,0,s<0?-106-(i%2)*16:56+(i%2)*19)+Vector3.down*2.6f,
                    21.7f+(i*11%5)*3.66f,s<0?0:180);
                var bounds=block.GetComponent<Renderer>().bounds;
                if(bounds.size.x>43)block.localScale*=43/bounds.size.x;
                for(int j=0;j<6;j++)
                    StreetTree.Build(P(x-13+j*6.4f,0,0).x,P(0,0,s<0?-85:36).z,-.21f,5.8f+Mathf.Abs(i-j)*.79f);
            }
            for(int j=0;j<3;j++)SceneProps.Put("apartment-tower-block",P(s<0?-89:104,0,-71+j*39),22.8f+4*j,s*90);
            // Cap the blank concrete faces of the projecting stair tower.
            var side=P(s*6.42f,0,-29);
            var bay=new SchoolMillwork(side);
            for(int j=0;j<7;j++){
                float dz=(j-3)*4.23f;
                var wall=ColorPart("계단동 외장 벽돌",side+new Vector3(0,7.06f,dz),new Vector3(.154f,14.12f,4.18f),clay);
                StreetFinish.Wrap(wall,"red_bricks_02",2.05f);
                bay.Piece(side,s*.112f,7.009f,dz-2.1f,.202f,14.02f,.138f,stone,.011f);
                for(int f=0;f<4;f++){
                    var p=side+new Vector3(.11f*s,FloorHeight*f+1.929f,dz);
                    bay.Piece(p,0,0,0,.105f,1.769f,2.49f,metal);
                    for(int j2=-1;j2<=1;j2++){
                        bay.Piece(p,s*.056f,0,.796f*j2,.041f,1.618f,.743f,new Color(.204f,.298f,.327f));
                        bay.Piece(p,s*.08f,.349f,.796f*j2,.021f,.046f,.75f,satin);
                    }
                    bay.Piece(p,s*.042f,-.918f,0,.36f,.088f,2.723f,stone,.008f);
                }
            }
            for(int f=0;f<5;f++)bay.Piece(side,s*.056f,f*3.527f,0,.31f,.135f,30.13f,stone,.012f);
            bay.Done("계단동 창호와 층간 띠",School.transform);
            for(int j=0;j<2;j++){
                float z=s<0?-27.25f-j*27f:-50.69f-j*11.38f;
                float length=s<0?27f:11.38f;
                var place=P(s*49.75f,0,z);
                var plinth=B("운동장 측면 옹벽",place+Vector3.up*.398f,new Vector3(.305f,.785f,length),2);
                StreetFinish.Wrap(plinth,"concrete_tiles_02",2.34f);
                var fence=new SchoolMillwork(place);
                int count=(int)length*4;
                for(int k=0;k<=count;k++){
                    float dz=(k/(float)count-.5f)*length*SchoolScale;
                    bool post=k%8==0;
                    fence.Piece(place,0,1.47f,dz,post?.116f:.033f,1.518f,post?.104f:.033f,metal);
                }
                foreach(float y in new[]{.845f,1.529f,2.177f})
                    fence.Piece(place,0,y,0,.071f,.06f,length*SchoolScale,metal);
                fence.Done("운동장 철제 난간",School.transform);
            }
            for(int j=0;j<9;j++){
                var p=P(s<0?-53:76,0,-21-j*5.85f);
                StreetTree.Build(p.x,p.z,-.07f,5.48f+((j*3)%5)*.661f);
            }
            var wings=P(s*48,0,-13.86f);
            var cladding=ColorPart("양쪽 계단실 외부 벽돌",wings+Vector3.up*7.057f,new Vector3(12.45f*SchoolScale,14.116f,.095f),clay);
            StreetFinish.Wrap(cladding,"red_bricks_02",2.13f);
            for(int f=0;f<4;f++){
                var p=wings+Vector3.up*(1.87f+FloorHeight*f);
                ColorPart("계단참 바깥 창틀",p+Vector3.back*.09f,new Vector3(6.6f,1.7f,.13f),metal);
                for(int k=-3;k<=3;k++)ColorPart("계단참 창 유리",p+new Vector3(k*.913f,0,-.164f),new Vector3(.852f,1.561f,.026f),new Color(.29f,.373f,.389f));
            }
            var threshold=P(s*20,0,-14.14f);
            var canopy=new SchoolMillwork(threshold);
            canopy.Piece(threshold,0,2.91f,-1.21f,5.07f,.146f,2.634f,metal,.015f);
            canopy.Piece(threshold,0,2.825f,-2.455f,5.111f,.127f,.074f,satin,.01f);
            for(int i=-1;i<=1;i++)canopy.Piece(threshold,i*1.492f,2.812f,-1.31f,.909f,.038f,.238f,warmWhite);
            for(int i=0;i<18;i++)for(int j=0;j<3;j++){
                Vector3 dot=threshold+new Vector3((i-8.5f)*.087f,.007f,-2.49f-j*.085f);
                canopy.Cup(dot,.024f,.021f,.008f,butter,8);
            }
            canopy.Piece(threshold,0,.004f,-2.574f,1.638f,.006f,.312f,new Color(.801f,.575f,.135f));
            canopy.Done("현관 캐노피와 점형 유도블록",School.transform);
        }
        var stage=P(-34,0,-24);
        var trim=new SchoolMillwork(stage);
        for(int i=0;i<5;i++){
            float h=.16f*(i+1);
            var p=stage+new Vector3(0,h*.5f,-3.029f+i*.313f);
            B("구령대 앞 디딤돌",p,new Vector3(2.08f,h,.29f),2,8);
            trim.Piece(p,0,h*.5f+.007f,-.114f,2.2f,.012f,.057f,grout);
        }
        var face=School.transform.Find("구령대");
        if(face!=null)StreetFinish.Wrap(face,"concrete_tiles_02",1.69f);
        var cap=ColorPart("구령대 상부 석재",stage+Vector3.up*.809f,new Vector3(6.538f,.036f,3.29f),stone);
        StreetFinish.Wrap(cap,"terrazzo_tiles",1.844f);
        StageHardware(trim,stage);
        for(int i=-3;i<=3;i++)trim.Piece(stage,i,1.341f,1.476f,.057f,1.078f,.057f,satin,.006f);
        foreach(float y in new[]{1.345f,1.849f})trim.Piece(stage,0,y,1.476f,6.11f,.059f,.062f,satin,.005f);
        ColorPart("구령대 연단",stage+new Vector3(0,1.32f,.072f),new Vector3(.673f,.993f,.459f),grout,true);
        trim.Piece(stage,0,1.829f,.072f,.86f,.06f,.532f,maple,.012f);
        trim.Done("구령대 연단과 보호 난간",School.transform);
    }
}
}