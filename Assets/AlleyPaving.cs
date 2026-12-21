using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class AlleyPaving {
    internal static void Run(float x,float front,float width,int site){
        // Broad, flush approach paths leave the movement plane intact.
        if(site!=4&&site!=5&&site!=6&&site!=7&&site!=8&&site!=9&&site!=18&&site!=19&&site!=20&&site!=21)return;
        var gray=new Color(.286f,.309f,.312f);
        var edge=new Color(.576f,.556f,.512f);
        var stone=Box("상가 앞 보행 포장",new Vector3(x,-1.405f,front-2.043f),new Vector3(width,.033f,4.08f),edge);
        StreetFinish.Wrap(stone,"herringbone_pavement_02",2.872f);
        var line=Box("바닥 배수로",new Vector3(x,-1.392f,front-4.16f),new Vector3(width,.031f,.15f),gray);
        Box("석재 보행 경계",new Vector3(x,-1.401f,front-4.339f),new Vector3(width,.044f,.183f),edge);
        for(int s=-1;s<=1;s+=2){
            Box("배수로 철제 레일",new Vector3(x,-1.373f,front-4.16f+.069f*s),new Vector3(width,.006f,.011f),edge);
            Box("석재 단면",new Vector3(x+s*(width*.5f-.081f),-1.396f,front-2.035f),new Vector3(.161f,.033f,4.064f),edge);
        }
        for(int i=1;i<width;i+=2){
            Box("우수구 덮개",new Vector3(x-width*.5f+i,-1.375f,front-4.16f),new Vector3(.371f,.009f,.118f),gray);
            Box("경계석 줄눈",new Vector3(x-width*.5f+i,-1.378f,front-4.339f),new Vector3(.012f,.003f,.178f),gray);
        }
        foreach(int side in new[]{-1,1}){
            var at=new Vector3(x+side*(width*.5f-.611f),.986f,front-.131f);
            Box("출입로 조명 등기구",at,new Vector3(.32f,.134f,.206f),gray);
            var bulb=Box("조명 아크릴",at-Vector3.up*.078f,new Vector3(.262f,.029f,.174f),Color.white);
            var mat=TexturedMaterial(null,Color.white);
            mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",new Color(.593f,.512f,.378f));
            bulb.GetComponent<Renderer>().sharedMaterial=mat;
        }
    }
}
}