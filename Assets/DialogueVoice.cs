using System.Collections.Generic;
using UnityEngine;

namespace Sightline
{
    internal sealed class DialogueVoice
    {
        internal enum Feeling { Neutral, Warm, Concerned, Firm, Question }

        internal readonly struct Face
        {
            internal readonly float Open, Round, Closed, Emphasis, Character;
            internal readonly Feeling Emotion;
            internal readonly Vector3 GazeTarget;
            internal readonly bool Speaking;
            internal readonly SpeechGesture Gesture;
            internal Face(SpeechTiming.Mouth mouth,float emphasis,float character,Feeling emotion,Vector3 gaze,SpeechGesture gesture)
            {
                Open=mouth.Open; Round=mouth.Round; Closed=mouth.Close;
                Emphasis=emphasis; Character=character; Emotion=emotion; GazeTarget=gaze; Speaking=true; Gesture=gesture;
            }
        }

        sealed class Line
        {
            internal string Id;
            internal int Language=-1;
            internal bool Dubbed,Owned;
            internal AudioClip Clip;
            internal float[] Energy, SpokenProgress;
            internal SpeechTiming Timing;
            internal Feeling Emotion;
            internal int[] Vowels;
        }

        readonly AudioSource source;
        readonly Transform listener;
        readonly Dictionary<string,Line> catalog = new Dictionary<string,Line>();
        Line current;
        Transform person;
        float character;


        internal DialogueVoice(Transform listener)
        {
            this.listener=listener;
            source=new GameObject("대사 음성").AddComponent<AudioSource>();
            source.spatialBlend=.78f;
            source.rolloffMode=AudioRolloffMode.Linear;
            source.minDistance=2f;
            source.maxDistance=24f;
            source.dopplerLevel=0f;
            var index=Resources.Load<TextAsset>("Voices/Index");
            if(index==null) return;
            var timings=SpeechTiming.Load();
            var entries=System.Linq.Enumerable.Concat(index.text.Split('\n'),ScenarioMedia.Lines());
            foreach(string entry in System.Linq.Enumerable.Concat(entries,ScenarioMedia.Lines("Tracking.tsv")))
            {
                string[] columns=entry.TrimEnd('\r').Split('\t');
                if(columns.Length!=3) continue;
                timings.TryGetValue(columns[0],out var tracking);
                catalog[Key(columns[1],columns[2].Trim(' ','“','”'))]=new Line {
                    Id=columns[0], Timing=tracking, Emotion=FeelingFor(columns[0],columns[2]), Vowels=Vowels(columns[2]) };
            }
        }

        internal float Play(string caption,Transform speaker,float style)
        {
            if(!Split(caption,out string name,out string words) ||
                !catalog.TryGetValue(Key(name,words),out Line line)) return 0f;
            int language=DubLanguage.Current;
            if(line.Language!=language||line.Clip==null)
            {
                Stop();
                source.clip=null;
                if(line.Owned&&line.Clip!=null)Object.Destroy(line.Clip);
                line.Clip=null;line.Language=language;
                if(language!=0)line.Clip=ScenarioMedia.Voice(DubLanguage.Folder(language)+"/"+line.Id);
                line.Dubbed=line.Clip!=null;
                bool streamed=(line.Id.Length==4 && line.Id[0]=='r' && char.IsDigit(line.Id[1]))
                    || (line.Id.Length==3 && line.Id[0]=='t' && char.IsDigit(line.Id[1]));
                line.Owned=line.Dubbed||streamed;
                if(!line.Dubbed)line.Clip=streamed ? ScenarioMedia.Voice(line.Id) : Resources.Load<AudioClip>("Voices/"+line.Id);
                if(line.Clip==null) return 0f;
                Analyze(line);
            }
            Stop();
            current=line;
            person=speaker;
            character=style;
            Tick();
            source.spatialBlend=speaker==null ? 0f : .78f;
            source.clip=line.Clip;
            source.Play();
            return line.Clip.length;
        }

        internal void TrackingMessage(string message)
        {
            if(!source.isPlaying || (current!=null && current.Id.StartsWith("t")))
                Play("엄마  "+message,null,.87f);
        }

        internal void Stop()
        {
            source.Stop();
            person=null;
            current=null;

        }

        internal void Tick()
        {
            source.volume=PauseMenu.VoiceVolume;
            source.transform.position=person!=null ? person.position+Vector3.up*1.43f : listener.position;
        }

        internal Face Expression(Transform speaker)
        {
            if(speaker==null || person!=speaker || current==null || !source.isPlaying)
                return default;
            float time=(float)source.timeSamples/current.Clip.frequency;
            float frame=time*50;
            int sample=Mathf.Clamp((int)frame,0,current.Energy.Length-1);
            float energy=Mathf.Lerp(current.Energy[sample],
                current.Energy[Mathf.Min(sample+1,current.Energy.Length-1)],frame-sample);
            var mouth=current.Dubbed?new SpeechTiming.Mouth(energy*.78f):current.Timing!=null?current.Timing.At(time):Fallback(current,sample,energy);
            return new Face(mouth,energy,character,current.Emotion,listener.position,SpeechGesture.At(current.Id,time));
        }

        static SpeechTiming.Mouth Fallback(Line line,int frame,float energy)
        {
            int[] vowels=line.Vowels;
            if(vowels.Length==0) return new SpeechTiming.Mouth(energy*.65f);
            int syllable=Mathf.Clamp((int)(line.SpokenProgress[frame]*vowels.Length),0,vowels.Length-1);
            int vowel=vowels[syllable];
            return new SpeechTiming.Mouth(energy*(vowel==0||vowel==4?.90f:.64f),
                vowel>=8&&vowel<=17?energy*.75f:0f);
        }

        static Feeling FeelingFor(string id,string words) => id switch
        {
            "r015" or "r020" or "r031" or "r035" or "r051" or "r054" or "r060" or "r091" or "r099" => Feeling.Firm,
            "r016" or "r018" or "r064" or "r066" => Feeling.Concerned,
            "r042" or "r044" or "r071" => Feeling.Warm,
            "v009" or "v015" or "v017" => Feeling.Firm,
            "v013" or "v016" => Feeling.Concerned,
            "v010" or "v018" or "v019" => Feeling.Warm,
            "v011" or "v014" => Feeling.Question,
            _ => words.Contains("?")?Feeling.Question:Feeling.Neutral
        };

        internal static bool Split(string caption,out string name,out string words)
        {
            string last=caption.Substring(caption.LastIndexOf('\n')+1);
            int split=last.IndexOf("  ",System.StringComparison.Ordinal);
            if(split<0) { name=words=""; return false; }
            name=last.Substring(0,split);
            words=last.Substring(split+2).Trim(' ','“','”');
            return true;
        }

        static string Key(string name,string words) => name+"\t"+words;

        static int[] Vowels(string words)
        {
            var found=new List<int>();
            foreach(char letter in words)
                if(letter>='가' && letter<='힣') found.Add(((letter-'가')/28)%21);
            return found.ToArray();
        }

        static void Analyze(Line line)
        {
            var pcm=new float[line.Clip.samples*line.Clip.channels];
            bool ok=line.Clip.GetData(pcm,0);
            int frames=Mathf.Max(1,Mathf.CeilToInt(line.Clip.length*50f));
            line.Energy=new float[frames];
            line.SpokenProgress=new float[frames];
            float elapsed=0f;

            int width=Mathf.Max(1,line.Clip.frequency*line.Clip.channels/50);

            for(int f=0;f<frames;f++)
            {
                int begin=f*width, end=Mathf.Min(begin+width,pcm.Length);
                float square=0f;
                for(int i=begin;i<end;i++) square+=pcm[i]*pcm[i];
                float rms=Mathf.Sqrt(square/Mathf.Max(1,end-begin));
                line.Energy[f]=ok ? Mathf.SmoothStep(0,1,Mathf.InverseLerp(.012f,.15f,rms)) : .4f;
                // Estimate vowel timing only across voiced frames. Preserve authored visemes.
                elapsed+=ok?Mathf.InverseLerp(.003f,.024f,rms):1f;
                line.SpokenProgress[f]=elapsed;
            }
            for(int f=0;f<frames;f++){
                line.SpokenProgress[f]/=Mathf.Max(elapsed,.001f);
            }
        }
    }
}
