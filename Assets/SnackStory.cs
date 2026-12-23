using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class StorySet {
    Transform birthday,thirdChair,carKeys,burnerPhone,plaster,shopPhone;
    void SnackPieces(){
        birthday=Group("은하분식 · 남겨 둔 한 자리",new Vector3(142.35f,.803f,1.43f));
        Transform saved=BuildParent;BuildParent=birthday;
        thirdChair=Group("사장님이 당긴 의자",new Vector3(142.35f,.016f,.76f));
        Piece(thirdChair,"주황색 좌판",0,.421f,0,.42f,.064f,.412f,new Color(.74f,.296f,.138f));
        Piece(thirdChair,"등받이",0,.696f,-.199f,.408f,.219f,.043f,new Color(.74f,.296f,.138f));
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Piece(thirdChair,"의자 강관",i*.165f,j<0?.33f:.2f,j*.179f,.022f,j<0?.66f:.4f,.022f,ink);
        var dish=birthday.position+new Vector3(.057f,.006f,.123f);
        void Oval(string id,Vector3 pos,float w,float h,float d,Color color){
            Shape(id,PrimitiveType.Sphere,pos,new Vector3(w,h,d),color);
        }
        Oval("분식 접시",dish,.316f,.038f,.195f,cream);
        Oval("고추장 양념",dish+Vector3.up*.012f,.291f,.034f,.158f,new Color(.631f,.09f,.03f));
        for(int i=0;i<9;i++){
            var a=dish+new Vector3(.072f*(i%3-1),.033f+.005f*Mathf.Sin(i),.039f*(i/3-1));
            Shape("쌀떡",PrimitiveType.Capsule,a,new Vector3(.026f,.037f,.026f),new Color(.893f,.261f,.067f)).rotation=Quaternion.Euler(6,i*17,90);
            if(i%2==1)Piece(birthday,"대파",a.x-birthday.position.x,.059f,a.z-birthday.position.z,.021f,.003f,.007f,teal).Rotate(0,i*13,0);
        }
        Piece(birthday,"선물 봉투",-.308f,.004f,-.105f,.229f,.008f,.145f,new Color(.807f,.656f,.412f));
        Piece(birthday,"봉투 접힘",-.308f,.009f,-.151f,.226f,.002f,.048f,new Color(.869f,.739f,.491f));
        Ink(birthday,"민재야, 생일 축하해",-.308f,.012f,-.084f,.15f,.022f,ink);
        plaster=Group("밴드와 포장지",birthday.position+new Vector3(-.153f,.002f,-.194f));
        Piece(plaster,"멸균 포장",0,.001f,0,.11f,.002f,.041f,cream);
        Piece(plaster,"밴드",0,.003f,0,.086f,.002f,.023f,new Color(.84f,.61f,.402f));
        Piece(plaster,"거즈",0,.005f,0,.022f,.002f,.022f,cream);
        carKeys=Group("내려놓은 차 열쇠",birthday.position+new Vector3(.031f,.011f,-.204f));
        Piece(carKeys,"스마트 키",0,0,0,.046f,.02f,.079f,ink);
        for(int i=-1;i<=1;i++)Piece(carKeys,"잠금 버튼",0,.011f,.018f*i,.029f,.003f,.011f,i<0?new Color(.61f,.136f,.1f):new Color(.61f,.63f,.649f));
        Piece(carKeys,"열쇠 날",.005f,0,.061f,.012f,.005f,.047f,brass);
        carKeys.localRotation=Quaternion.Euler(0,31,0);
        burnerPhone=Group("민재가 내민 문자",birthday.position+new Vector3(.201f,.007f,-.104f));
        Piece(burnerPhone,"휴대폰",0,0,0,.087f,.013f,.166f,ink);
        Piece(burnerPhone,"문자 화면",0,.007f,0,.081f,.001f,.156f,cream);
        Ink(burnerPhone,"도윤\n\n봉투 애들한테\n들키지 마 ㅋㅋ\n다 모이면\n뜯을 거야.",0,.008f,0,.069f,.123f,ink);
        burnerPhone.localRotation=Quaternion.Euler(0,90,0);
        BuildParent=saved;
        shopPhone=Object.Instantiate(phoneGrip.parent);
        shopPhone.name="은하분식 유선 전화기";shopPhone.position=new Vector3(145.813f,1.037f,2.849f);
        SnackBeat("",0);
    }
    internal void SnackBeat(string stage,int b){
        bool talk=stage=="TalkEnding";
        bool meal=talk||stage=="Reunion"||stage=="Decision"||stage=="UncleEnding";
        birthday.gameObject.SetActive(meal);
        carKeys.gameObject.SetActive(talk&&b>=7);
        thirdChair.gameObject.SetActive(meal&&(stage!="Reunion"||b>=9));
        burnerPhone.gameObject.SetActive(talk);
        bool washed=meal&&(stage!="Reunion"||b>=7);
        plaster.gameObject.SetActive(washed);shopPhone.gameObject.SetActive(washed);
    }
}
}