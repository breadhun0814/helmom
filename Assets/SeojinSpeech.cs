using UnityEngine;
namespace Sightline {
internal sealed partial class Seojin4 {
    SkinnedMeshRenderer body;
    float opening,rounding;
    static void FitJaw(Vector3[] restVertices){
        var jaw=new Vector3[restVertices.Length];
        var lips=new Vector3[restVertices.Length];
        // Coordinates in the bind pose of the fourth Seojin mesh, in metres.
        for(int i=0;i<restVertices.Length;i++){
            Vector3 p=restVertices[i];
            if(p.y<1.344f||p.y>1.45f||p.z<.019f)continue;
            float x=Mathf.Abs(p.x),above=p.y-1.427f;
            float front=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.019f,.102f,p.z));
            float jawEdge=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.092f,.018f,x));
            float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.004f,-.006f,above));
            float chin=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.352f,1.397f,p.y));
            float ring=Mathf.Exp(-Mathf.Pow(above/.012f,2)-Mathf.Pow(x/.026f,2));
            jaw[i]=front*jawEdge*chin*new Vector3(0,-.0077f*open+.00122f*ring*(1-open),-.0018f*open);
            lips[i]=front*ring*new Vector3(-.223f*p.x,-.064f*above,.0048f);
        }
        mesh.AddBlendShapeFrame("Jaw",100,jaw,null,null);
        mesh.AddBlendShapeFrame("Rounded",100,lips,null,null);
    }
    void Expression(DialogueVoice.Face speech){
        float ease=1-Mathf.Exp(-31*Time.deltaTime);
        float gate=speech.Speaking?1-Mathf.Clamp01(speech.Closed):0;
        opening=Mathf.Lerp(opening,gate*Mathf.Clamp01(speech.Open),ease);
        rounding=Mathf.Lerp(rounding,gate*Mathf.Clamp01(speech.Round),ease);
        body.SetBlendShapeWeight(0,100*opening);
        body.SetBlendShapeWeight(1,100*rounding);
    }
}
}