using UnityEngine;
namespace Sightline {
internal static class PortraitFit {
    // Fit each profile in metres while preserving the frontal eye and mouth registration.
    internal static void Apply(Mesh mesh,string key,float height){
        bool seated=key.StartsWith("StudentSeated");
        bool fringe=key.StartsWith("StudentSeatedGirls")||key=="StaffTurnaround30"||key=="SnackOwner0";
        bool teacher=key=="StaffTurnaround30",owner=key=="SnackOwner0",market=key=="MarketEmployee0",math=key=="MathTeacher1";
        var v=mesh.vertices;var uv=mesh.uv;
        const int slices=128;
        float[] far=new float[slices+1],near=new float[slices+1],wide=new float[slices+1];
        float cut=seated?.808f:.849f;
        int Band(float y)=>Mathf.Clamp(Mathf.RoundToInt((y/height-.76f)*slices/.24f),0,slices);
        float Ease(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
        for(int i=0;i<=slices;i++){far[i]=1;near[i]=-1;}
        foreach(var p in v){
            if(p.y<height*.76f)continue;
            int k=Band(p.y);
            far[k]=Mathf.Min(far[k],p.z);near[k]=Mathf.Max(near[k],p.z);
            wide[k]=Mathf.Max(wide[k],Mathf.Abs(p.x));
        }
        float Average(float[] values,int i,int width){
            float sum=0,weight=0;
            for(int j=Mathf.Max(0,i-width);j<=Mathf.Min(slices,i+width);j++){
                if(wide[j]==0)continue;
                float d=1f-Mathf.Abs(i-j)/(width+1f);
                sum+=values[j]*d;weight+=d;
            }
            return sum/Mathf.Max(.001f,weight);
        }
        var central=new float[slices+1];var forward=new float[slices+1];var radius=new float[slices+1];
        for(int k=0;k<=slices;k++){
            forward[k]=Average(near,k,9);
            central[k]=.5f*(forward[k]+Average(far,k,8));
            radius[k]=Mathf.Max(.032f,Average(wide,k,6));
        }
        // Tip depth on each source profile and vertical offset below the crown (metres).
        var (right,left,drop)=key switch {
            "StaffTurnaround30"=>(.161f,.115f,.175f),
            "SnackOwner0"=>(.019f,.026f,.169f),
            "EstateCaretaker0"=>(.108f,.106f,.151f),
            "MathTeacher1"=>(.109f,.107f,.146f),
            "Students1"=>(.193f,.194f,.154f),
            "StudentSeatedGirls0"=>(-.082f,-.086f,.146f),
            "StudentSeatedGirls1"=>(-.066f,-.077f,.15f),
            "StudentSeatedBoys0"=>(-.066f,-.055f,.15f),
            "StudentSeatedBoys1"=>(-.042f,-.022f,.143f),
            "UncleTurnaround0"=>(.121f,.12f,.164f),
            "MarketEmployee0"=>(.111f,.109f,.155f),
            "StaffTurnaround10"=>(.113f,.111f,.159f),
            "StaffTurnaround12"=>(.104f,.097f,.15f),
            "StaffTurnaround13"=>(.105f,.118f,.158f),
            "StaffTurnaround21"=>(.15f,.15f,.187f),
            "StaffTurnaround23"=>(.158f,.145f,.18f),
            _=>(0f,0f,0f)
        };
        var prev=mesh.normals;
        var weights=new float[v.Length];
        for(int i=0;i<v.Length;i++){
            var p=v[i];float h=p.y/height;
            if(h<cut-.018f)continue;
            float a=Mathf.Clamp((h-.76f)*slices/.24f,0,slices-.001f);
            int j=(int)a;
            float Sample(float[] values)=>Mathf.Lerp(values[j],values[j+1],a-j);
            float r=Sample(radius),d=Sample(central),f=Sample(forward);
            float x=Mathf.Abs(p.x)/r,depth=(p.z-d)/Mathf.Max(.036f,f-d);
            float blend=Ease(cut-.018f,cut+.017f,h)*(1-Ease(.958f,.991f,h));
            float mask=blend*Ease(.04f,.56f,depth);
            float noseLevel=seated?.89f:key=="StaffTurnaround30"?.899f:.902f;
            float nose=Mathf.Exp(-Mathf.Pow((h-noseLevel)/.017f,2)-Mathf.Pow(p.x/.016f,2));
            float cheek=Mathf.Sqrt(Mathf.Max(.012f,1-.93f*Mathf.Min(1,x*x)));
            float contour=d+(f-d)*cheek+(teacher?.008f:.014f)*nose-.006f*Ease(.5f,.86f,depth);
            v[i].z=Mathf.Lerp(p.z,contour,mask*.78f);
            float dz=(v[i].z-d)/Mathf.Max(.035f,f-d);
            // One continuous face island, with the ears and rear hair in side views.
            float seam=Mathf.Min(dz-(fringe?.44f:.48f),(teacher?.601f:fringe?.658f:.745f)-x);
            uv[i].x=Mathf.Lerp(uv[i].x,Mathf.Clamp(.378f+2.14f*seam,fringe&&dz>-.75f?.225f:-.86f,1),blend);
            float hair=fringe?d-(teacher?.056f:.039f)+.302f*(v[i].z-d):d+.017f+.42f*(v[i].z-d);
            uv[i].y=Mathf.Lerp(uv[i].y,Mathf.Min(v[i].z,hair),blend);
            if(drop>0){
                float tip=Mathf.Max(right,left);
                float t=height-p.y-drop;
                float Ridge(float offset,float spread)=>Mathf.Exp(-Mathf.Pow((t-offset)/spread,2));
                float center=tip-.115f;
                float sideDepth=p.x>0?right:left;
                float faceBand=Ease(-.113f,-.059f,t)*(1-Ease(.065f,.095f,t));
                float frontWeight=Ease(center-.018f,center+.065f,p.z);
                float distance=Mathf.Abs(p.x);
                float u=distance/Mathf.Min(.092f,r);
                float arc=.096f*Mathf.Sqrt(Mathf.Max(.045f,1-Mathf.Min(1,u*u)*.90f));
                float bridge=(math?.026f:.019f)*Ridge(-.003f,.022f)*Mathf.Exp(-p.x*p.x/.00029f);
                float lips=(.005f*Ridge(.026f,.013f)+.002f*Ridge(.056f,.014f))*Mathf.Exp(-p.x*p.x/.0011f);
                float outline=center+arc+bridge+lips-.011f*Ease(.047f,.074f,t);
                v[i].z=Mathf.Lerp(v[i].z,outline,faceBand*frontWeight*.94f);
                float front=v[i].z-center;
                float edge=Mathf.Min(front-(owner?.022f:.049f),(owner?.071f:market?.063f:.05f)-distance);
                float alpha=Mathf.Clamp01(.5f+edge*14);
                float sideSample=sideDepth+Mathf.Min(front-.115f,-.052f+.19f*(front-.063f));
                if(fringe){
                    float hairEdge=Ease(.052f,.088f,distance);
                    sideSample-=hairEdge*(teacher?.058f:owner?.041f:.067f)*Ease(-.07f,.034f,front);
                    v[i].x*=1-(owner?.052f:.15f)*hairEdge*blend;
                    if(owner)alpha=Mathf.Max(alpha,Ease(-.021f,.042f,front)* (1-Ease(.071f,.097f,distance)));
                }
                if(market)sideSample=hair;
                if(teacher){
                    // Both side photographs contain a white matte outside the hair silhouette.
                    float back=Mathf.Min(0,p.z-.01f);
                    v[i].z-=.28f*back*Ease(.715f,.84f,h);
                    sideSample=Mathf.Max(-.082f,sideSample);
                    sideSample=Mathf.Lerp(sideSample,-.068f,Ease(.008f,-.074f,front));
                }
                float fit=Ease(cut-.018f,cut+.014f,h)*(1-Ease(.96f,.989f,h));
                uv[i].x=Mathf.Lerp(uv[i].x,Mathf.Lerp(-.42f,.222f+.334f*alpha,teacher?Ease(-.121f,-.074f,front):Ease(-.094f,-.058f,front)),fit);
                uv[i].y=Mathf.Lerp(uv[i].y,sideSample,fit);
            }
            weights[i]=blend;
        }
        mesh.vertices=v;mesh.uv=uv;mesh.RecalculateNormals();
        var normals=mesh.normals;
        for(int i=0;i<v.Length;i++){
            if(weights[i]<=0){normals[i]=prev[i];continue;}
            int k=Band(v[i].y);
            var soft=new Vector3(v[i].x*.86f,(v[i].y-height*.914f)*.47f,v[i].z-central[k]).normalized;
            if(fringe&&soft.z>0&&Mathf.Abs(v[i].x)>radius[k]*.58f)soft.x*=1.11f;
            if(teacher&&soft.z<0)soft.z*=.84f;
            normals[i]=Vector3.Lerp(prev[i],Vector3.Lerp(normals[i],soft,.88f),weights[i]).normalized;
        }
        mesh.normals=normals;mesh.RecalculateBounds();
    }
}
}