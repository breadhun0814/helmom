using UnityEngine;
using System.IO;
namespace Sightline {
internal static class ScenarioMedia {
    static string FileAt(string file)=>Path.Combine(Application.streamingAssetsPath,"Scenario",file);
    internal static string Script(){
        var p=FileAt("Story.txt");
        return File.Exists(p)?File.ReadAllText(p):Resources.Load<TextAsset>("Story").text;
    }
    internal static string[] Lines(string file="Lines.tsv"){
        var p=FileAt(file);
        return File.Exists(p)?File.ReadAllLines(p):System.Array.Empty<string>();
    }
    internal static AudioClip Voice(string id){
        var p=FileAt(id+".wav");
        if(!File.Exists(p))return null;
        using var r=new BinaryReader(File.OpenRead(p));
        if(r.ReadUInt32()!=0x46464952)return null;
        r.ReadInt32();if(r.ReadUInt32()!=0x45564157)return null;
        int rate=0;
        while(r.BaseStream.Position+8<=r.BaseStream.Length){
            uint code=r.ReadUInt32();int len=r.ReadInt32();
            long stop=r.BaseStream.Position+len;
            if(len<0||stop>r.BaseStream.Length)return null;
            if(code==0x20746d66){
                if(len<16||r.ReadUInt16()!=1||r.ReadUInt16()!=1)return null;
                rate=r.ReadInt32();r.ReadInt32();r.ReadInt16();if(r.ReadInt16()!=16)return null;
            }else if(code==0x61746164&&rate>0&&len>=2){
                byte[] bytes=r.ReadBytes(len);
                float[] samples=new float[len/2];
                for(int i=0;i<samples.Length;i++)samples[i]=(short)(bytes[2*i]|bytes[i*2+1]<<8)/32768f;
                var clip=AudioClip.Create(id,samples.Length,1,rate,false);
                if(clip.SetData(samples,0))return clip;
                Object.Destroy(clip);return null;
            }
            r.BaseStream.Position=stop+(len&1);
        }
        return null;
    }
}
}