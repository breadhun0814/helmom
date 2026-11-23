using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class InteriorDetails {
 static Transform Part(string name,Vector3 p,Vector3 size,int finish=1,int layer=0){var t=Box(name,p,size,Color.white,layer);StoryMaterials.Apply(t,finish);return t;}
 internal static void Trim(float x){foreach(int side in new[]{-1,1}){Part("실내 걸레받이",new Vector3(x+side*7.87f,.075f,0),new Vector3(.045f,.15f,14.5f),1);for(int z=-4;z<=2;z+=6){Part("벽면 콘센트",new Vector3(x+side*7.77f,.32f,z),new Vector3(.025f,.13f,.09f),3);for(int hole=-1;hole<=1;hole+=2)Box("콘센트 구멍",new Vector3(x+side*7.75f,.32f,z+hole*.019f),new Vector3(.01f,.025f,.014f),new Color(.16f,.18f,.18f));}}
 Part("실내 뒷벽 걸레받이",new Vector3(x,.075f,7.36f),new Vector3(15.5f,.15f,.04f));Part("실내 벽걸이 공조기",new Vector3(x+3.8f,2.43f,7.15f),new Vector3(1.1f,.28f,.26f),3);for(int i=0;i<6;i++)Part("공조기 토출구",new Vector3(x+3.42f+i*.15f,2.34f,7.0f),new Vector3(.10f,.025f,.025f),3);
 }
 internal static void StationeryShelf(float x,float y,float z){Part("문구 진열대 이동 충돌",new Vector3(x,y+.85f,z),new Vector3(1.95f,1.7f,.56f),1,8);for(int row=0;row<4;row++){Part("문구 진열 선반",new Vector3(x,y+.2f+row*.4f,z-.31f),new Vector3(2,.045f,.7f));for(int col=0;col<7;col++){var color=col%3==0?new Color(.38f,.5f,.66f):col%3==1?new Color(.72f,.4f,.31f):new Color(.74f,.68f,.49f);var p=new Vector3(x-.79f+col*.26f,y+.34f+row*.4f,z-.42f);var book=Box(row%2==0?"공책과 노트":"필기구 포장 상자",p,new Vector3(.18f,.24f,.16f),color);if(row%2==0)Box("노트 종이 단면",p+new Vector3(.088f,0,0),new Vector3(.012f,.20f,.14f),new Color(.89f,.88f,.8f));}}}
 internal static void LaundryRack(float x,float y,float z){foreach(int side in new[]{-1,1})Part("세탁물 행거 기둥",new Vector3(x+side*.84f,y+.85f,z),new Vector3(.04f,1.7f,.04f),3,8);Part("행거 가로봉",new Vector3(x,y+1.68f,z),new Vector3(1.76f,.045f,.045f),3);for(int j=0;j<5;j++){Vector3 p=new Vector3(x-.64f+j*.32f,y+1.55f,z);DetailModels.Tube("옷걸이",p+new Vector3(-.13f,-.13f,0),p,.012f,new Color(.5f,.5f,.46f));DetailModels.Tube("옷걸이",p,p+new Vector3(.13f,-.13f,0),.012f,new Color(.5f,.5f,.46f));var shirt=Box("세탁 완료 의류",p+Vector3.down*.38f,new Vector3(.26f,.5f,.09f),Color.white);shirt.GetComponent<Renderer>().sharedMaterial=PlayerBody.Fabric(PhotoArt.Wear[j%3],j%2==0?new Color(.77f,.8f,.76f):new Color(.48f,.57f,.63f));}}
}
}
