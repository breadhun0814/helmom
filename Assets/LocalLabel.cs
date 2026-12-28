using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sightline {
internal static class Words {
    const string Pref="Helmom.Language";
    static readonly Dictionary<char,List<string[]>> entries=new Dictionary<char,List<string[]>>();
    static bool ready;
    static int language;
    static readonly Font[] fonts=new Font[4];
    internal static int Current { get { Init();return language; } }
    internal static event Action Changed;
    static void Init(){
        if(ready)return;
        ready=true;
        var path=Path.Combine(Application.streamingAssetsPath,"Languages.tsv");
        if(!File.Exists(path))return;
        foreach(string line in File.ReadAllLines(path)){
            var row=line.Split('\t');
            if(row.Length!=4||row[0].Length==0)continue;
            if(!entries.TryGetValue(row[0][0],out var list))entries[row[0][0]]=list=new List<string[]>();
            list.Add(row);
        }
        foreach(var list in entries.Values)list.Sort((a,b)=>b[0].Length.CompareTo(a[0].Length));
        language=Mathf.Clamp(PlayerPrefs.GetInt(Pref,0),0,3);
    }
    internal static void Set(int index){
        Init();if(index<0||index>3||index==language||entries.Count==0)return;
        language=index;PlayerPrefs.SetInt(Pref,index);PlayerPrefs.Save();Changed?.Invoke();
    }
    internal static Font Face {
        get {
            var n=Current;
            if(fonts[n]==null){
                var first=n==2?"Yu Gothic":n==3?"Microsoft YaHei":"Malgun Gothic";
                fonts[n]=Font.CreateDynamicFontFromOSFont(new[]{first,"Meiryo","Microsoft YaHei","Malgun Gothic","Noto Sans CJK JP","Noto Sans CJK SC","Noto Sans CJK KR","Arial"},32);
            }
            return fonts[n]??District.KoreanFont;
        }
    }
    internal static string Render(string s){
        if(Current==0||string.IsNullOrEmpty(s))return s;
        bool hasHangul=false;
        foreach(char c in s)if(c>='가'&&c<='힣'){hasHangul=true;break;}
        if(!hasHangul){
            if(s=="Very High"||s=="High"||s=="Low"||s=="Very Low"||s=="Medium"||s=="Ultra"){
                if(entries.TryGetValue(s[0],out var rows))foreach(var row in rows)if(row[0]==s)return row[language];
            }
            return s;
        }
        if(s.IndexOf('\n')>=0){
            var lines=s.Split('\n');
            for(int i=0;i<lines.Length;i++)lines[i]=Render(lines[i]);
            return string.Join("\n",lines);
        }
        var b=new StringBuilder(s.Length);
        for(int i=0;i<s.Length;){
            string[] match=null;
            if(entries.TryGetValue(s[i],out var choices))
                foreach(var t in choices)if(t[0].Length<=s.Length-i&&string.CompareOrdinal(s,i,t[0],0,t[0].Length)==0){match=t;break;}
            if(match==null){
                if(s[i]>='가'&&s[i]<='힣')return s;
                b.Append(s[i++]);continue;
            }
            string value=match[language];
            if(language==1&&b.Length>0&&char.IsLetterOrDigit(b[b.Length-1])&&char.IsLetter(value[0])&&value!="s"&&value!="F")b.Append(' ');
            b.Append(value);i+=match[0].Length;
        }
        return b.ToString();
    }
}
internal sealed class LocalLabel:Text {
    string source;
    int displayed=-1;
    public override string text {
        get=>base.text;
        set {if(source==value&&displayed==Words.Current)return;source=value;Refresh();}
    }
    protected override void OnEnable(){base.OnEnable();Words.Changed+=Refresh;Refresh();}
    protected override void OnDisable(){Words.Changed-=Refresh;base.OnDisable();}
    void Refresh(){
        bool swap=displayed!=Words.Current;
        displayed=Words.Current;
        if(swap||font==null)font=Words.Face;
        base.text=Words.Render(source??"");
        if(displayed!=0){
            resizeTextMinSize=9;resizeTextMaxSize=Math.Max(10,fontSize);resizeTextForBestFit=true;
        }else if(swap)resizeTextForBestFit=false;
    }
}
}