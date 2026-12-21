using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static partial class EntranceDetails {
 static readonly Color opal=new Color(.817f,.861f,.849f),seal=new Color(.067f,.084f,.082f),brass=new Color(.704f,.593f,.438f);
 static Color Accent(string name){
    if(name.Contains("마트")||name.Contains("분식"))return new Color(.591f,.163f,.091f);
    if(name.Contains("의원")||name.Contains("약국"))return new Color(.067f,.473f,.338f);
    if(name.Contains("카페")||name.Contains("제과"))return new Color(.476f,.291f,.181f);
    return new Color(.083f,.232f,.263f);
 }
 static void Track(Vector3 p,float width){
    foreach(float s in new[]{-1f,1f}){
        Box("알루미늄 가이드 홈",p+new Vector3(0,.027f,s*.058f),new Vector3(width+.069f,.005f,.01f),seal);
        Box("자동문 상부 덮개",p+new Vector3(0,2.192f,s*.089f),new Vector3(width+.124f,.112f,.022f),trim);
        Box("자동문 안전 센서",p+new Vector3(0,2.174f,s*.123f),new Vector3(.214f,.064f,.056f),seal);
        Box("센서 표시등",p+new Vector3(.066f,2.17f,s*.153f),new Vector3(.017f,.009f,.005f),new Color(.11f,.851f,.386f));
        Box("세로 프레임 고무패킹",p+new Vector3(s*(width*.5f+.003f),1.066f,0),new Vector3(.021f,2.099f,.145f),seal);
    }
 }
 static void Lift(Vector3 floor){
    Frame("엘리베이터",floor,1.21f,false);
    foreach(float side in new[]{-1f,1f}){
        Box("승강기 문",floor+new Vector3(side*.305f,1.023f,0),new Vector3(.6f,1.981f,.069f),trim);

    }
    Box("승강기 문 이음",floor+new Vector3(0,1.023f,.002f),new Vector3(.011f,1.981f,.064f),seal);
    Box("승강기 호출 패널",floor+new Vector3(.769f,1.135f,-.091f),new Vector3(.163f,.46f,.039f),frame);
    var press=Shape("호출 버튼",PrimitiveType.Cylinder,floor+new Vector3(.769f,1.117f,-.115f),new Vector3(.066f,.006f,.066f),trim);
    press.rotation=Quaternion.Euler(90,0,0);
 }
 static void ClassroomDoor(string name,Vector3 floor){
    Frame(name,floor,1.19f,false);
    var leaf=new GameObject(name+" 목재 문짝").transform;
    leaf.SetParent(BuildParent,false);leaf.position=floor;
    Transform Piece(string label,float x,float y,float z,float w,float h,float t,Color color,bool veneer=false){
       var part=Box(label,floor+new Vector3(x,y,z),new Vector3(w,h,t),color);
       if(veneer){
           InteriorFinish.Round(part,.006f);StreetFinish.Veneer(part,"oak_veneer_02",1.79f);
       }
       part.SetParent(leaf,true);return part;
    }
    Piece("하부 목심",0,.595f,0,1.156f,1.142f,.055f,wood,true);
    Piece("상부 목심",0,1.924f,0,1.156f,.183f,.055f,wood,true);
    Piece("안전유리",0,1.5f,0,.778f,.677f,.012f,opal).GetComponent<Renderer>().sharedMaterial=Glass;
    for(int side=-1;side<=1;side+=2){
       Piece("관찰창 세로 목심",side*.482f,1.499f,0,.195f,.676f,.055f,wood,true);
       Piece("세로 몰딩",side*.38f,1.498f,0,.026f,.716f,.072f,frame);
       Piece("가로 몰딩",0,1.501f+side*.337f,0,.778f,.027f,.072f,frame);
       Piece("세로 고무 실링",side*.362f,1.5f,0,.012f,.654f,.032f,seal);
       Piece("가로 고무 실링",0,1.5f+side*.319f,0,.715f,.012f,.032f,seal);
       Piece("매입형 손잡이 테두리",.471f,1.031f,side*.032f,.084f,.248f,.009f,trim);
       Piece("매입형 손잡이 홈",.471f,1.031f,side*.038f,.055f,.202f,.005f,seal);
       Piece("스테인리스 킥 플레이트",0,.114f,side*.031f,1.148f,.156f,.008f,trim);
       Piece("관찰창 필름 띠",0,1.323f+side*.018f,0,.718f,.012f,.016f,opal);
       foreach(float x in new[]{-.517f,.517f})Piece("플레이트 나사",x,.146f,side*.039f,.009f,.009f,.006f,frame);
       Box("미닫이문 상단 주행 레일",floor+new Vector3(-.52f,2.043f,.069f*side),new Vector3(2.356f,.069f,.044f),trim);
    }
    leaf.gameObject.AddComponent<SlidingLeaf>().StartAt(floor,-1.153f);
 }
 // Keep the original interaction plane at the threshold. The corridor beyond it is visible from the room.
 internal static void ReturnHall(Vector3 p,int direction,float width,bool wooden){
    float half=width*.5f;
    var depth=wooden?.418f:1.95f;
    Vector3 Place(float x,float y,float d)=>p+new Vector3(x,y,d*direction);
    var tile=Box("출입문 너머 바닥",Place(0,-.054f,depth*.5f),new Vector3(width+.09f,.101f,depth),trim);
    StreetFinish.Wrap(tile,"terrazzo_tiles",2.81f);
    Box("출입문 너머 천장",Place(0,2.334f,depth*.5f),new Vector3(width+.15f,.16f,depth),opal);
    foreach(int side in new[]{-1,1}){
        var wall=Box("출입문 측벽",Place(side*(half+.052f),1.121f,depth*.5f),new Vector3(.097f,2.26f,depth),opal);
        StreetFinish.Wrap(wall,"beige_wall_001",2.4f);
        Box("현관 하부 걸레받이",Place(side*half,.06f,depth*.5f),new Vector3(.04f,.118f,depth),frame);
    }
    var rear=Box("전실 끝벽",Place(0,1.134f,depth),new Vector3(width+.204f,2.315f,.122f),opal);
    StreetFinish.Wrap(rear,wooden?"beige_wall_001":"concrete_tiles_02",2.23f);
    var mat=Box("전실 먼지 매트",Place(0,.009f,wooden?.172f:.566f),new Vector3(width-.208f,.015f,wooden?.267f:.784f),frame);InteriorFinish.Apply(mat,0);
    if(wooden){
        var toHall=direction<0;
        var destination=toHall?new Vector3(112,0,4.79f):new Vector3(103.10f,0,-5.221f);
        StreetView.Exit(Place(0,0,depth-.102f),destination,Vector3.forward*direction,width+.035f,2.234f,!toHall);
    }else{
        Vector3 outward=p.x>160?Vector3.left:Vector3.back;
        Vector3 landing=p.x>160?EstateExterior.LobbyDoor:p.x>130?new Vector3(7.18f,0,-7.61f):new Vector3(-9,0,-5.08f);
        StreetView.Exit(Place(0,0,depth-.092f),landing+outward*.172f,outward,width+.04f,2.281f);
    }
    var light=Box("전실 센서등",Place(0,2.227f,wooden?.198f:.874f),new Vector3(.435f,.039f,.31f),opal);
    var m=TexturedMaterial(null,opal);m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",opal*.65f);light.GetComponent<Renderer>().sharedMaterial=m;
    var stop=Box("E 이동 경계",Place(0,1.116f,.177f),new Vector3(width,2.236f,.09f),seal,8);
    stop.GetComponent<Renderer>().enabled=false;
 }
}
}