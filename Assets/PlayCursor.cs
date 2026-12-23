using UnityEngine;
using System;
using System.Runtime.InteropServices;
namespace Sightline {
 internal static class PlayCursor {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [StructLayout(LayoutKind.Sequential)] struct RectI {public int left,top,right,bottom;}
    [StructLayout(LayoutKind.Sequential)] struct Pt {public int x,y;}
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetClipCursor(out RectI r);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out RectI r);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr hwnd,ref Pt pt);
    [DllImport("user32.dll")] static extern bool ClipCursor(ref RectI r);
    [DllImport("user32.dll")] static extern bool ClipCursor(IntPtr none);
    static RectI installed;
    static bool owned;
    static bool Same(RectI a,RectI b)=>a.left==b.left&&a.right==b.right&&a.top==b.top&&a.bottom==b.bottom;
    static bool Client(out RectI r){
        r=default;
        var w=GetForegroundWindow();
        if(w==IntPtr.Zero||GetWindowThreadProcessId(w,out var pid)==0||pid!=GetCurrentProcessId()||!GetClientRect(w,out r)||r.right<8||r.bottom<8)return false;
        Pt pt=default;
        if(!ClientToScreen(w,ref pt))return false;
        r.left=pt.x;r.top=pt.y;r.right+=pt.x;r.bottom+=pt.y;
        return true;
    }
    static bool Inside(RectI clip,RectI r)=>clip.left>=r.left&&clip.top>=r.top&&clip.right<=r.right&&clip.bottom<=r.bottom;
#if HELMOM_QA
    internal static bool Drop()=>Client(out var r)&&ClipCursor(IntPtr.Zero);
    internal static bool InGame(int x,int y)=>Client(out var r)&&x>=r.left&&x<r.right&&y>=r.top&&y<r.bottom;
    internal static bool Confined()=>Client(out var r)&&GetClipCursor(out var clip)&&Inside(clip,r);
#endif
#endif
    internal static void Guard(bool active){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        if(!active&&!owned)return;
        if(!GetClipCursor(out var clip))return;
        owned=owned&&Same(clip,installed);
        if(!active||!Client(out var r)){
            if(owned)ClipCursor(IntPtr.Zero);
            owned=false;
            return;
        }
        // Preserve Unity's tighter lock. Repair a lost OS boundary even if Unity still reports Locked.
        if(Inside(clip,r))return;
        installed=r;
        owned=ClipCursor(ref installed);
#endif
    }
 }
}