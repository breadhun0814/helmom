using UnityEngine;

namespace Sightline
{
    internal static class StoryMaterials
    {
        static Material[] surfaces;
        internal static Material Surface(int kind)
        {
            if(surfaces==null)
            {
                var atlas=PhotoArt.Load("StorySurfaceAtlas");
                surfaces=new Material[4];
                for(int i=0;i<4;i++)
                {
                    var tile=new Texture2D(atlas.width/2-8,atlas.height/2-8,TextureFormat.RGBA32,true);
                    tile.SetPixels(atlas.GetPixels((i%2)*atlas.width/2+4,(1-i/2)*atlas.height/2+4,tile.width,tile.height));
                    tile.wrapMode=TextureWrapMode.Repeat;tile.anisoLevel=8;tile.Apply(true,true);
                    var mat=new Material(Resources.Load<Shader>("WorldMaterial")){mainTexture=tile};
                    mat.SetFloat("_Scale",i==1?.8f:1f);
                    mat.SetFloat("_Glossiness",i==1?.30f:i==2?.25f:.12f);
                    surfaces[i]=mat;
                }
                Object.Destroy(atlas);
            }
            return surfaces[kind];
        }
        internal static void Apply(Transform target,int kind)=>
            target.GetComponent<MeshRenderer>().sharedMaterial=Surface(kind);
    }
}
