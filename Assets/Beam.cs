using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    Light beam;
    bool lit,beamLatch;
    bool TossKey=>!journalOpen&&selectedSupply==6&&Input.GetKeyDown(KeyCode.F);
    void BeamControls(){
        bool available=InRun&&!journalOpen&&(SchoolRun?!schoolHidden:cover==null);
        if(!available)beamLatch=false;
        AimBeam(available,beamLatch);
    }
    int held;
    void AimBeam(bool active,bool button){
        held=0;
        lit=active&&button;
        if(lit&&beam==null){
            beam=new GameObject("도윤 손전등").AddComponent<Light>();
            beam.transform.SetParent(eyes.transform,false);
            beam.transform.localPosition=new Vector3(.105f,-.115f,.015f);
            beam.type=LightType.Spot;
            beam.spotAngle=44;beam.innerSpotAngle=19;
            beam.range=16;
            beam.color=new Color(.81f,.91f,1);
            beam.renderMode=LightRenderMode.ForcePixel;
            beam.shadows=LightShadows.Soft;
            beam.shadowBias=.025f;beam.shadowNormalBias=.2f;
            beam.shadowNearPlane=.17f;
        }
        if(beam==null)return;
        beam.enabled=lit;
        if(lit){
            var aim=beam.transform;
            float reach=Physics.Raycast(aim.position,aim.forward,out var hit,16,1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore)?hit.distance:16;
            float power=Mathf.Lerp(.28f,2.15f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,10,reach)));
            if(!SchoolRun){
                foreach(var e in echoes){
                    if(e==null||!e.active)continue;
                    var d=e.actor.Root.position+Vector3.up*e.actor.BeamHeight-aim.position;
                    if(d.sqrMagnitude<14&&Vector3.Dot(d.normalized,aim.forward)>.91f)
                        power=Mathf.Min(power,Mathf.Lerp(.32f,1.52f,Mathf.InverseLerp(1,3.72f,d.magnitude)));
                }
            }
            beam.intensity=power;
        }
    }
    static bool Illuminated(Vector3 from,Vector3 direction,Vector3 target){
        Vector3 d=target-from;
        return d.sqrMagnitude<=144f&&Vector3.Dot(direction,d.normalized)>.969f
            &&!Physics.CheckSphere(from,.012f,1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore)
            &&!Physics.Linecast(from,target,1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore);
    }
    bool HoldEcho(Echo e){
        if(!lit||e.lure>0)return false;
        var lamp=beam.transform;
        var chest=e.actor.Root.position+Vector3.up*e.actor.BeamHeight;
        if(!Illuminated(lamp.position,lamp.forward,chest))return false;
        held++;e.path=0;
        return true;
    }
}
}