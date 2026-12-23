using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class StreetTree {
 static Material leaves,bark;
 internal static void Evening(float amount){
  if(leaves!=null)leaves.SetColor("_Tint",Color.Lerp(new Color(.91f,.96f,.85f),new Color(.409f,.53f,.632f),amount));
 }
 static Mesh quad;
 static CombineInstance Card(Vector3 offset,Quaternion facing,Vector3 size){
  if(quad==null){
   var temp=GameObject.CreatePrimitive(PrimitiveType.Quad);quad=temp.GetComponent<MeshFilter>().sharedMesh;
   temp.SetActive(false);Object.Destroy(temp);
  }
  return new CombineInstance{mesh=quad,transform=Matrix4x4.TRS(offset,facing,size)};
 }
 static void Cluster(Transform parent,Vector3 center,CombineInstance[] cards){
  var mesh=new Mesh{name="수관과 잎"};mesh.CombineMeshes(cards);mesh.UploadMeshData(true);
  var t=FamilySedan.Skin(parent,mesh,leaves);t.position=center;
 }
 internal static void Hedge(Vector3 center,Vector3 size){
  var rng=new System.Random(Mathf.RoundToInt(center.x*83+center.z*193));
  var cards=new CombineInstance[36];
  for(int i=0;i<36;i++){
   Vector3 offset=new Vector3((float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f,(float)rng.NextDouble()-.5f);cards[i]=Card(Vector3.Scale(offset,size*.74f),Quaternion.Euler((float)rng.NextDouble()*80-40,i*137.5f,0),new Vector3(.48f,.42f,1));
  }
  Cluster(BuildParent,center,cards);
 }
 static readonly System.Collections.Generic.List<Vector4> crowns=new System.Collections.Generic.List<Vector4>();
 static int treeScene=-1;
 internal static bool AirClear(Vector3 from,Vector3 end,float radius){
  Vector2 p=new Vector2(from.x,from.z);
  Vector2 dir=new Vector2(end.x,end.z)-p;
  foreach(var tree in crowns){
   if(Mathf.Abs(tree.y-from.y)>2)continue;
   var offset=new Vector2(tree.x,tree.z)-p;
   float t=Mathf.Clamp01(Vector2.Dot(offset,dir)/Mathf.Max(.01f,dir.sqrMagnitude));
   if((offset-dir*t).sqrMagnitude<(radius+tree.w)*(radius+tree.w))return false;
  }
  return true;
 }
 internal static void Build(float x,float z,float floor,float height){
  int scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
  if(scene!=treeScene){crowns.Clear();treeScene=scene;}
  crowns.Add(new Vector4(x,floor,z,height*.208f));
  if(leaves==null){leaves=new Material(Resources.Load<Shader>("CharacterCutout")){mainTexture=PhotoArt.Load("ZelkovaLeafCluster")};leaves.SetFloat("_Cutoff",.4f);leaves.SetColor("_Tint",new Color(.91f,.96f,.85f));bark=new Material(Resources.Load<Shader>("WorldMaterial")){mainTexture=PhotoArt.GetSurface(PhotoArt.Surface.Concrete)};bark.SetColor("_Color",new Color(.42f,.32f,.22f));bark.SetFloat("_Scale",2);}
  var previous=BuildParent;var root=new GameObject("입체 가로수").transform;if(previous!=null)root.SetParent(previous,true);root.position=new Vector3(x,floor,z);BuildParent=root;
  var trunk=DetailModels.Tube("가로수 주간",new Vector3(x,floor,z),new Vector3(x+.05f,floor+height*.66f,z),height*.055f,new Color(.3f,.24f,.18f),false);trunk.gameObject.layer=8;trunk.GetComponent<Renderer>().sharedMaterial=bark;
  var rng=new System.Random(Mathf.RoundToInt(x*271+z*71+height*43));
  for(int branch=0;branch<7;branch++){
   float angle=branch*Mathf.PI*2/7;Vector3 start=new Vector3(x,floor+height*(.43f+branch*.018f),z);Vector3 end=new Vector3(x+Mathf.Cos(angle)*height*.22f,floor+height*(.7f+branch%3*.035f),z+Mathf.Sin(angle)*height*.22f);
   var wood=DetailModels.Tube("가로수 분지",start,end,height*.021f,new Color(.3f,.24f,.18f),false);wood.GetComponent<Renderer>().sharedMaterial=bark;
  }
  var cards=new CombineInstance[36];
  for(int cluster=0;cluster<36;cluster++){
   float az=cluster*2.39996f;float elevation=1-2*(cluster+.5f)/36;float radial=Mathf.Sqrt(1-elevation*elevation);Vector3 center=new Vector3(x+Mathf.Cos(az)*radial*height*.21f,floor+height*.73f+elevation*height*.18f,z+Mathf.Sin(az)*radial*height*.21f);
   var rot=Quaternion.Euler((float)rng.NextDouble()*70-35,cluster*137.5f,(float)rng.NextDouble()*30-15);
   float span=height*(.22f+(float)rng.NextDouble()*.05f);
   cards[cluster]=Card(center-root.position,rot,new Vector3(span,span,1));
  }
  Cluster(root,root.position,cards);
  BuildParent=previous;
 }
}
}