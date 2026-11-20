using UnityEngine;

namespace Sightline
{
    // Cue times are in seconds on the shipped Korean recordings.
    internal readonly struct SpeechGesture
    {
        internal readonly float Nod, Tilt, Reach, Lift, Palm;
        SpeechGesture(float nod,float tilt,float reach,float lift,float palm)
        { Nod=nod; Tilt=tilt; Reach=reach; Lift=lift; Palm=palm; }

        static SpeechGesture Beat(float time,float start,float accent,float end,
            float nod,float tilt,float reach,float lift,float palm)
        {
            float t=time<accent?Mathf.InverseLerp(start,accent,time):1f-Mathf.InverseLerp(accent,end,time);
            t=Mathf.SmoothStep(0f,1f,t);
            return new SpeechGesture(nod*t,tilt*t,reach*t,lift*t,palm*t);
        }

        static SpeechGesture Combine(SpeechGesture a,SpeechGesture b) =>
            new SpeechGesture(a.Nod+b.Nod,a.Tilt+b.Tilt,a.Reach+b.Reach,a.Lift+b.Lift,a.Palm+b.Palm);

        internal static SpeechGesture At(string line,float seconds) => line switch
        {
            // Teacher: sit down, resume the lesson, ask a question, wait for the board.
            "v009"=>Beat(seconds,.86f,1.32f,1.98f,7,-2,.10f,.13f,-26),
            "v010"=>Combine(Beat(seconds,.10f,.48f,1.09f,-4,4,.065f,.08f,20),
                Beat(seconds,3.47f,4.27f,5.31f,4,-2,.095f,.12f,28)),
            "v011"=>Combine(Beat(seconds,.08f,.52f,1.12f,-3,-6,.045f,.065f,20),
                Beat(seconds,1.75f,2.51f,3.35f,4,3,.125f,.16f,34)),
            "v012"=>Beat(seconds,1.48f,2.02f,2.82f,4,-3,.09f,.11f,20),
            // Mother: check in, indicate the car, block, lean in, demand an answer.
            "v013"=>Combine(Beat(seconds,.86f,1.34f,1.91f,4,-8,.079f,.07f,26),
                Beat(seconds,2.43f,3.60f,4.55f,4,-4,.13f,.10f,31)),
            "v014"=>Beat(seconds,1.68f,2.37f,3.49f,-2,5,.105f,.14f,35),
            "v015"=>Beat(seconds,.90f,1.39f,1.95f,6,-2,.19f,.24f,-34),
            "v016"=>Beat(seconds,.85f,1.27f,1.99f,3,7,.065f,.045f,16),
            "v017"=>Beat(seconds,.10f,.52f,1.22f,9,-5,.119f,.12f,-21),
            _=>default
        };
    }
}
