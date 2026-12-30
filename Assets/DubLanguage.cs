using UnityEngine;
namespace Sightline {
internal static class DubLanguage {
    const string Pref="Helmom.AudioLanguage";
    static int current=-1;
    internal static int Current {
        get {
            if(current<0)current=Mathf.Clamp(PlayerPrefs.GetInt(Pref,0),0,3);
            return current;
        }
    }
    internal static string Folder(int language)=>language==1?"en":language==2?"ja":"zh-CN";
    internal static void Set(int language){
        if(language<0||language>3||Current==language)return;
        current=language;
        PlayerPrefs.SetInt(Pref,language);
        PlayerPrefs.Save();
    }
}
}
