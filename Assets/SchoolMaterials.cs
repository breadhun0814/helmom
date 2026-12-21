using UnityEngine;
namespace Sightline {
internal static class SchoolMaterials {
 static Material[] materials;
 internal static Material Get(int kind){
  if(materials==null){
   materials=new Material[7];var atlas=PhotoArt.Load("ClassroomNaturalAtlas");
   for(int i=0;i<5;i++){
    int tileIndex=i==4?2:i;Texture2D tile;
    if(i==4){materials[i]=new Material(StoryMaterials.Surface(2));materials[i].SetColor("_Color",new Color(.63f,.65f,.63f));materials[i].SetFloat("_Glossiness",.38f);continue;}
    tile=new Texture2D(atlas.width/2-12,atlas.height/2-12,TextureFormat.RGBA32,true);tile.SetPixels(atlas.GetPixels((tileIndex%2)*atlas.width/2+6,(1-tileIndex/2)*atlas.height/2+6,tile.width,tile.height));tile.wrapMode=TextureWrapMode.Repeat;tile.anisoLevel=8;tile.Apply(true,true);
    var m=new Material(Resources.Load<Shader>("SchoolMaterial")){mainTexture=tile};m.SetFloat("_Scale",i==0?.8f:i==1?1.3f:i==2?.7f:2);m.SetFloat("_Glossiness",i==1?.37f:i==3?.29f:.12f);materials[i]=m;
   }
   var floorShader=Resources.Load<Shader>("SchoolTerrazzo");
   if(floorShader!=null) materials[4]=new Material(floorShader);
   materials[5]=District.TexturedMaterial(null,new Color(.44f,.48f,.46f));materials[5].SetFloat("_Metallic",.18f);materials[5].SetFloat("_Glossiness",.32f);
   var ceilingShader=Resources.Load<Shader>("SchoolCeiling");
   materials[6]=ceilingShader!=null?new Material(ceilingShader):District.TexturedMaterial(null,new Color(.82f,.83f,.82f));
   Object.Destroy(atlas);
  }return materials[kind];
 }
 internal static void Apply(Transform target,int kind){target.GetComponent<Renderer>().sharedMaterial=Get(kind);}
}
}
