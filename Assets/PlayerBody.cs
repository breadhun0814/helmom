using UnityEngine;

namespace Sightline
{
    internal sealed class PlayerBody
    {
        readonly Transform anchor;
        readonly WalkLeg left,right;
        readonly ClothLimb jacket;
        readonly Transform lap;
        float phase;
        internal float Cycle => phase;
        Vector3 direction=Vector3.forward;

        internal PlayerBody(Transform player)
        {
            anchor=new GameObject("도윤의 1인칭 입체 몸체").transform;
            anchor.SetParent(player,false);
            var wear=PhotoArt.Wear;
            var pants=Fabric(wear[0],new Color(.47f,.49f,.51f));
            var uniform=Fabric(wear[1],new Color(.63f,.66f,.72f));
            var upper=Fabric(wear[2],new Color(.88f,.875f,.80f));
            var sole=Fabric(wear[5],new Color(.77f,.76f,.73f));
            lap=GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            lap.name="착석한 교복 바지 허리";
            lap.SetParent(anchor,false);
            lap.GetComponent<Collider>().enabled=false;
            Object.Destroy(lap.GetComponent<Collider>());
            lap.GetComponent<Renderer>().sharedMaterial=pants;
            lap.localScale=new Vector3(.363f,.181f,.257f);
            lap.localPosition=new Vector3(0,.554f,-.017f);
            lap.gameObject.SetActive(false);
            left=new WalkLeg(anchor,-1,pants,upper,sole);
            right=new WalkLeg(anchor,1,pants,upper,sole);
            jacket=new ClothLimb(anchor,"교복 상의와 자락",uniform,
                new[]{.148f,.172f,.168f,.144f},new[]{.080f,.114f,.121f,.103f});
        }

        internal bool UpdatePose(float speed, Vector3 velocity, float dt, bool seated, bool airborne,bool covered,bool fixedSeat=false)
        {
            if(lap.gameObject.activeSelf!=seated)lap.gameObject.SetActive(seated);
            anchor.localRotation=fixedSeat?Quaternion.Inverse(anchor.parent.rotation):Quaternion.identity;
            if (velocity.sqrMagnitude>.024f)
                direction=Vector3.Slerp(direction,anchor.InverseTransformDirection(velocity).normalized,
                    1f-Mathf.Exp(-15f*dt));
            float before=phase;
            float full=phase+speed*dt/(1.23f+speed*.275f);
            phase=Mathf.Repeat(full,1f);
            float hip=seated?.55f:covered?.51f:.895f-.070f*Mathf.InverseLerp(2.3f,Chapter2.RunPace,speed);
            Vector3 motion=covered?Vector3.forward:direction;
            left.Pose(phase,speed,hip,motion,seated||covered,airborne&&!covered,anchor);
            right.Pose(phase,speed,hip,motion,seated||covered,airborne&&!covered,anchor);
            float tilt=Mathf.InverseLerp(2.8f,Chapter2.RunPace,speed)*.073f;
            jacket.Pose(new Vector3(0,hip+.22f,seated?-.068f:-.154f+tilt),new Vector3(0,hip+.09f,seated?-.03f:-.09f),
                new Vector3(0,hip-(seated?.012f:.075f),seated?-.016f:-.06f));
            float swing=WalkLeg.SwingPortion(speed);
            return speed>.85f&&!seated&&!airborne&&!covered&&
                (Mathf.Floor(before-swing)<Mathf.Floor(full-swing)||
                 Mathf.Floor(before+.5f-swing)<Mathf.Floor(full+.5f-swing));
        }

        internal static Material Fabric(Texture2D texture,Color tint)
        {
            var mat=District.TexturedMaterial(texture,tint);
            mat.SetFloat("_Glossiness",.20f);
            return mat;
        }
    }
}
