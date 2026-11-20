using UnityEngine;
namespace Sightline {
internal static class LegacyPreferences {
 #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
 [System.Runtime.InteropServices.DllImport("advapi32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int RegOpenKeyExW(System.IntPtr parent,string path,uint options,int access,out System.IntPtr key);
 [System.Runtime.InteropServices.DllImport("advapi32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int RegEnumValueW(System.IntPtr key,uint index,System.Text.StringBuilder name,ref uint nameLength,System.IntPtr reserved,out uint type,byte[] data,ref uint dataLength);
 [System.Runtime.InteropServices.DllImport("advapi32.dll")]static extern int RegCloseKey(System.IntPtr key);
 #endif
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void Migrate(){
  if(Application.productName!="헬맘"||PlayerPrefs.HasKey("Helmom.LegacyImported"))return;
  #if UNITY_STANDALONE_WIN && !UNITY_EDITOR
  try{
   System.IntPtr registry;
   if(RegOpenKeyExW(new System.IntPtr(unchecked((int)0x80000001)),"Software\\"+Application.companyName+"\\Sightline - 내가 한 말",0,0x20019,out registry)==0)
   try{for(uint index=0;;index++){
    var name=new System.Text.StringBuilder(512);uint nameLength=512,type,dataLength=65536;var data=new byte[dataLength];int result=RegEnumValueW(registry,index,name,ref nameLength,System.IntPtr.Zero,out type,data,ref dataLength);if(result==259)break;if(result!=0)continue;
    foreach(string key in new[]{"Sightline.Checkpoint.2","Sightline.Settings.1"})if(!PlayerPrefs.HasKey(key)&&(name.ToString()==key||name.ToString().StartsWith(key+"_h"))){
     string value=(type==1||type==2?System.Text.Encoding.Unicode:System.Text.Encoding.UTF8).GetString(data,0,(int)dataLength).TrimEnd('\0');if(!string.IsNullOrEmpty(value))PlayerPrefs.SetString(key,value);
    }
   }}finally{RegCloseKey(registry);}
   PlayerPrefs.SetInt("Helmom.LegacyImported",1);PlayerPrefs.Save();
  }catch(System.Exception e){Debug.LogWarning("기존 저장 가져오기: "+e.Message);}
  #endif
 }
}
}
