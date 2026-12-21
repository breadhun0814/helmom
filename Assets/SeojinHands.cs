using UnityEngine;
namespace Sightline {
internal sealed partial class Seojin4 {
    static Mesh drivingMesh;
    // The wheel is fixed in driver coordinates even during the seated breathing cycle.
    // Map the cup of the palm back through the weighted bind pose, once per mesh.
    void WheelPose(){
        if(drivingMesh!=null){body.sharedMesh=drivingMesh;return;}
        var posed=new Mesh();
        body.BakeMesh(posed);
        Vector3[] vertices=posed.vertices;
        Object.Destroy(posed);
        var delta=new Vector3[vertices.Length];
        var weights=mesh.boneWeights;

        var poses=mesh.bindposes;
        for(int i=0;i<poses.Length;i++)
            poses[i]=body.transform.worldToLocalMatrix*bones[i].localToWorldMatrix*poses[i];
        for(int i=0;i<vertices.Length;i++){
            var p=vertices[i];
            if(p.z<.366f || p.z>.63f || Mathf.Abs(p.x)<.073f || Mathf.Abs(p.y-.961f)>.109f)continue;
            float a=p.z-.465f;
            var radial=new Vector3(p.x,p.y-.953f,0);
            var r=radial.magnitude;
            // Blend the sleeve into a relaxed palm, then curve the last phalanges over the rim.
            float follow=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.366f,.469f,p.z));
            float angle=Mathf.Clamp01(a/.038f)*1.91f;
            float inside=.145f+a*.17f+(p.x>0?.003f:0);
            float thickness=Mathf.Max(0,r-inside)*.721f;
            float radius=.0138f+thickness;
            float rr=.18f+radius*Mathf.Cos(angle);
            float forward=a<=0?a:radius*Mathf.Sin(angle)+.014f*Mathf.Clamp01(a/.027f);
            float flex=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.365f,.454f,p.z));
            Vector3 shift=radial.normalized*(rr-r)*flex+Vector3.forward*(forward-a)*follow;
            var w=weights[i];
            Matrix4x4 t=Matrix4x4.zero;
            for(int k=0;k<16;k++)
                t[k]=poses[w.boneIndex0][k]*w.weight0+poses[w.boneIndex1][k]*w.weight1+
                    poses[w.boneIndex2][k]*w.weight2+poses[w.boneIndex3][k]*w.weight3;
            delta[i]=Vector3.ClampMagnitude(t.inverse.MultiplyVector(shift),.061f);
        }
        drivingMesh=Object.Instantiate(mesh);
        drivingMesh.name="한서진 운전 자세";
        drivingMesh.AddBlendShapeFrame("Steering",100,delta,null,null);
        body.sharedMesh=drivingMesh;
    }
}
}