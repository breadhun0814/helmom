using UnityEngine;
using UnityEngine.Rendering;
namespace Sightline {
 internal static class Daylight {
    internal static Color Fill;
    internal static void Set(Color fill) {Fill=fill;Gradient(fill);}
    internal static void Gradient(Color fill) {
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=fill*new Color(1.02f,1.04f,1.09f);
        RenderSettings.ambientEquatorColor=fill*new Color(.95f,.927f,.90f);
        RenderSettings.ambientGroundColor=fill*new Color(.72f,.63f,.56f);
    }
 }
}