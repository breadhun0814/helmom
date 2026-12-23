using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StageHardware(SchoolMillwork g,Vector3 p){
        Color enamelBlue=new Color(.115f,.207f,.26f);
        Color trim=new Color(.526f,.56f,.571f);
        foreach(int sign in new[]{-1,1}){
            var basePoint=p+new Vector3(2.867f*sign,.828f,1.16f);
            g.Piece(basePoint,0,.093f,0,.297f,.186f,.312f,grout,.012f);
            ColorPart("구령대 지붕 지지대",basePoint+Vector3.up*1.367f,new Vector3(.151f,2.707f,.16f),satin,true);
            g.Piece(basePoint,0,2.676f,-1.124f,.111f,.115f,3.627f,trimMetal);
            g.Rod(basePoint+Vector3.up*1.936f,basePoint+new Vector3(0,2.673f,-1.906f),.041f,steelBlue);
            var speaker=basePoint+new Vector3(0,2.176f,-.262f);
            g.Piece(speaker,0,0,0,.34f,.525f,.347f,navy,.019f);
            for(int j=-7;j<8;j++)g.Piece(speaker,0,.029f*j,-.176f,.294f,.009f,.012f,grout);
            g.Piece(speaker,0,-.218f,-.187f,.062f,.028f,.012f,satin);
            var post=p+new Vector3(1.123f*sign,0,-3.02f);
            for(int j=0;j<3;j++){
                var pt=post+new Vector3(0,.149f+j*.308f,.626f*j);
                g.Cup(pt,.028f,.028f,.837f,satin);
                g.Cup(pt,.071f,.062f,.039f,grout);
            }
            g.Rod(post+new Vector3(0,.953f,-.072f),post+new Vector3(0,1.685f,1.412f),.038f,trimMetal,12);
        }
        g.Piece(p,0,3.591f,0,6.837f,.097f,3.796f,chalkWhite,.009f);
        for(int j=-12;j<=12;j++)g.Piece(p,j*.273f,3.65f,0,.264f,.051f,3.813f,enamelBlue,.004f);
        foreach(int s in new[]{-1,1}){
            g.Piece(p,0,3.578f,1.914f*s,6.919f,.236f,.088f,enamelBlue,.013f);
            g.Piece(p,3.42f*s,3.568f,0,.099f,.242f,3.851f,enamelBlue,.011f);
            g.Piece(p,0,3.487f,1.964f*s,6.91f,.018f,.014f,satin);
        }
        g.Piece(p,0,3.211f,1.165f,5.697f,.409f,.052f,steelBlue,.008f);
        FacingSign(p+new Vector3(0,3.215f,1.129f),"은  하  중  학  교",.066f);
        g.Piece(p,0,1.3f,-.163f,.53f,.82f,.017f,maple);
        FacingSign(p+new Vector3(0,1.417f,-.178f),"은하중",.041f);
        var mic=p+new Vector3(-.216f,1.859f,.106f);
        g.Cup(mic,.075f,.057f,.031f,steelBlue);
        g.Rod(mic,mic+new Vector3(0,.29f,0),.01f,trim);
        g.Rod(mic+new Vector3(0,.29f,0),mic+new Vector3(.203f,.452f,.108f),.011f,trimMetal);
        g.Rod(mic+new Vector3(.181f,.435f,.099f),mic+new Vector3(.24f,.485f,.129f),.026f,navy,12);
        foreach(float dx in new[]{-1.87f,1.87f}){
            var seat=p+new Vector3(dx,0,.56f);
            ColorPart("구령대 벤치 프레임",seat+Vector3.up*1.25f,new Vector3(1.292f,.033f,.349f),trimMetal,true);
            for(int i=-2;i<=2;i++)g.Piece(seat,0,1.282f,i*.079f,1.314f,.04f,.071f,maple,.008f);
            foreach(int s in new[]{-1,1}){
                var foot=seat+Vector3.right*.518f*s;
                g.Piece(foot,0,1.238f,0,.047f,.055f,.39f,trimMetal);
                g.Piece(foot,0,1.035f,0,.061f,.407f,.063f,trimMetal);
                g.Piece(foot,0,.843f,0,.066f,.034f,.38f,grout,.007f);
            }
        }
    }
}
}