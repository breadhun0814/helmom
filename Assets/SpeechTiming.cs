using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Sightline
{
    internal sealed class SpeechTiming
    {
        internal readonly struct Mouth
        {
            internal readonly float Open, Round, Close;
            internal Mouth(float open,float round=0,float close=0) {Open=open;Round=round;Close=close;}
            internal static Mouth Between(Mouth previous,Mouth next,float t) =>
                new Mouth(Mathf.Lerp(previous.Open,next.Open,t),Mathf.Lerp(previous.Round,next.Round,t),
                    Mathf.Lerp(previous.Close,next.Close,t));
        }

        // Microsoft SAPI groups sounds with the same visible articulation.
        static readonly Mouth[] positions={
            new Mouth(0), new Mouth(.74f), new Mouth(.93f), new Mouth(.69f,.62f),
            new Mouth(.51f), new Mouth(.43f,.29f), new Mouth(.32f), new Mouth(.31f,.91f),
            new Mouth(.47f,.85f), new Mouth(.71f,.22f), new Mouth(.51f,.5f),
            new Mouth(.65f), new Mouth(.37f), new Mouth(.32f), new Mouth(.27f),
            new Mouth(.17f), new Mouth(.22f,.39f), new Mouth(.27f), new Mouth(.17f,0,.16f),
            new Mouth(.19f), new Mouth(.21f), new Mouth(.015f,0,1f)
        };

        readonly List<float> times=new List<float>();
        readonly List<int> shapes=new List<int>();

        internal static Dictionary<string,SpeechTiming> Load()
        {
            var result=new Dictionary<string,SpeechTiming>();
            var data=Resources.Load<TextAsset>("Voices/Visemes");
            if(data==null) return result;
            foreach(string row in data.text.Split('\n'))
            {
                var fields=row.TrimEnd('\r').Split('\t');
                if(fields.Length!=2) continue;
                var track=new SpeechTiming();
                foreach(string cue in fields[1].Split(','))
                {
                    int mark=cue.IndexOf(':');
                    if(mark<0||
                        !float.TryParse(cue.Substring(0,mark),NumberStyles.Float,CultureInfo.InvariantCulture,out float time)||
                        !int.TryParse(cue.Substring(mark+1),out int shape)||shape<0||shape>=positions.Length) continue;
                    int last=track.times.Count-1;
                    if(last>=0&&time<=track.times[last])
                    {
                        if(time==track.times[last]) track.shapes[last]=shape;
                        continue;
                    }
                    track.times.Add(time);
                    track.shapes.Add(shape);
                }
                if(track.times.Count>0) result[fields[0]]=track;
            }
            return result;
        }

        internal Mouth At(float seconds)
        {
            int current=times.BinarySearch(seconds);
            if(current<0) current=~current-1;
            if(current<0) return default;
            int next=current+1;
            if(next>=times.Count) return positions[shapes[current]];
            float distance=times[next]-seconds;
            float span=times[next]-times[current];
            float transition=Mathf.Min(shapes[next]==0?.035f:.029f,span*.65f);
            float blend=1f-Mathf.Clamp01(distance/transition);
            return Mouth.Between(positions[shapes[current]],positions[shapes[next]],Mathf.SmoothStep(0f,1f,blend));
        }
    }
}
