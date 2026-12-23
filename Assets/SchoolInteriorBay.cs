using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    // All coordinates in metres, measured from the interior wall face.
    void InteriorBay(int f,float x,float width,string room,int ordinal){
        if(room.Contains("화장실"))return;
        var middle=P(x,f,9);
        bool home=room.EndsWith("반");
        var g=new SchoolMillwork(middle);
        var trim=new Color(.677f,.659f,.595f);
        var color=f==0?new Color(.219f,.372f,.324f):f==1?steelBlue:f==2?new Color(.612f,.357f,.207f):sea;
        var cork=new Color(.583f,.48f,.344f);
        var white=new Color(.884f,.881f,.834f);
        var charcoal=new Color(.19f,.204f,.204f);
        foreach(int side in new[]{-1,1}){
            var at=P(x+side*(width*.5f-.08f),f,9);
            float ins=-side;
            // Skirting, ceiling shadow gap, protective top rail.
            g.Piece(at,.012f*ins,3.073f,0,.084f,.057f,10.57f,trim,.006f);
            g.Piece(at,.041f*ins,3.034f,0,.023f,.022f,10.56f,grout);
            if(!home||side>0)g.Piece(at,.058f*ins,1.067f,0,.044f,.049f,10.57f,trim,.005f);
            if(home&&side<0)continue;
            var socket=at+Vector3.forward*(home?-2.2f:-3.3f);
            g.Piece(socket,ins*.058f,.337f,0,.033f,.122f,.193f,white,.007f);
            for(int j=-1;j<=1;j+=2){
                var q=socket+new Vector3(ins*.074f,.337f,j*.045f);
                g.Rod(q,q+Vector3.right*(.004f*ins),.032f,trim,12);
                for(int a=-1;a<=1;a+=2)g.Piece(q,ins*.005f,0,.012f*a,.004f,.009f,.007f,navy,.001f);
            }
            if(side<0||home){
                var origin=at+new Vector3(0,1.753f,home?-1.164f:0);
                float length=home?2.61f:3.28f;
                void Board(float depth,float y,float u,float span,float height,float thick,Color shade){
                    g.Piece(origin,depth*ins,y,u*ins,thick,height,span,shade);
                }
                void Header(float depth,float y,float u,string message,float size,bool light){
                    Words(message,origin+new Vector3(depth*ins,y,u*ins),size,light);
                    School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,side*90,0);
                }
                Board(.038f,0,0,length,1.11f,.074f,trim);
                Board(.077f,0,0,length-.053f,1.05f,.013f,cork);
                Board(.085f,.414f,0,length-.088f,.156f,.011f,color);
                string theme=room=="급식실"?"이달의 식단과 영양 소식":room=="보건실"?"건강한 학교생활":room=="과학실"?"실험실 안전 수칙":
                    room=="도서실"?"사서 선생님이 추천하는 책":room=="컴퓨터실"?"정보 윤리와 저작권":room=="미술실"?"우리들의 습작":
                    room=="음악실"?"작은 음악회 연주 순서":home?(ordinal+1)+"반 소식   |   이번 주 우리 반":"은하중학교   |   학사 일정";
                Header(.094f,.411f,0,theme,.025f,true);
                for(int i=0;i<5;i++){
                    float dx=(i-2)*length*.185f;
                    float h=.282f+.019f*((i+ordinal)%3);
                    float y=.23f-h-.024f*((i+f)%3);
                    float sheet=length*.146f;
                    Board(.09f,y,dx,sheet,h*2,.009f,i%2==0?white:paperIvory);
                    Board(.098f,y+h-.074f,dx,sheet*.85f,.037f,.003f,i%2==0?steelBlue:color);
                    if(i==1||i==4){
                        for(int row=0;row<6;row++)Board(.097f,y+h-.126f-row*.068f,dx,sheet*.86f,.006f,.003f,satin);
                        for(int col=0;col<6;col++)Board(.097f,y+h-.296f,dx+(col-2.5f)*sheet*.172f,.34f*.017f,.34f,.003f,trim);
                        Board(.1f,y+h-.156f-.068f*(ordinal%4),dx-sheet*.172f*.97f,sheet*.146f,.061f,.003f,honey);
                    }else{
                        for(int row=0;row<6;row++){
                            float l=.79f-.1f*((i+row+ordinal)%3);
                            Board(.097f,y+h-.141f-.041f*row,dx+sheet*(l-.79f)*.5f,sheet*l,.006f,.003f,grout);
                        }
                        for(int b=0;b<7;b++){
                            float bar=.06f+((b*3+i+ordinal)%5)*.018f;
                            Board(.098f,y-h+.048f+bar*.5f,dx+(b-3)*.099f*sheet,sheet*.075f,bar,.003f,b%3==0?berry:color);
                        }
                    }
                    var pin=origin+new Vector3(.095f*ins,y+h-.017f,dx*ins);
                    g.Rod(pin,pin+Vector3.right*.019f*ins,.013f,i%2==0?berry:honey,9);
                }
            }
        }
        // Recessed four-way cassette with a perforated centre grille and thermostat.
        int count=width>10?2:1;
        for(int i=0;i<count;i++){
            var air=middle+new Vector3(count>1?4.16f*(i*2-1):0,3.083f,0);
            g.Piece(air,0,0,0,.951f,.06f,.951f,white,.018f);
            g.Piece(air,0,-.033f,0,.55f,.012f,.55f,grout,.003f);
            for(int k=-12;k<=12;k++)g.Piece(air,k*.021f,-.041f,0,.012f,.006f,.54f,trim);
            for(int s=-1;s<=1;s+=2){
                g.Piece(air,.371f*s,-.034f,0,.091f,.009f,.624f,charcoal);
                g.Piece(air,0,-.034f,.371f*s,.624f,.009f,.091f,charcoal);
                g.Piece(air,.391f*s,-.047f,0,.042f,.027f,.626f,white,.006f);
                g.Piece(air,0,-.047f,.391f*s,.626f,.027f,.042f,white,.006f);
            }
            g.Piece(air,.399f,-.033f,.401f,.076f,.011f,.041f,navy,.004f);
            g.Piece(air,.407f,-.04f,.401f,.019f,.004f,.012f,sea);
        }
        g.Done(room+" 게시판과 천장 냉난방기",School.transform);
    }
}
}