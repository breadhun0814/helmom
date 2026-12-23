using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StudentLockerContents(SchoolMillwork m,Vector3 o){
        Color blue=new Color(.216f,.338f,.445f), navy=new Color(.049f,.098f,.174f),
            ivory=new Color(.914f,.858f,.716f), steel=new Color(.609f,.679f,.726f),
            mustard=new Color(.873f,.538f,.134f),red=new Color(.667f,.182f,.13f);
        // The player occupies the left bay. The divider shields the neighbouring door.
        var wall=o+Vector3.right*.003f;
        m.Piece(wall,0,.884f,0,.022f,1.656f,.696f,blue);
        m.Piece(wall,-.016f,.884f,.332f,.017f,1.65f,.037f,steel,.004f);
        var paper=o+new Vector3(-.407f,1.192f,.378f);
        m.Piece(paper,0,0,0,.219f,.153f,.003f,ivory);
        m.Piece(paper,0,.051f,-.002f,.19f,.016f,.001f,blue);
        for(int i=0;i<6;i++){
            m.Piece(paper,-.095f+.038f*i,-.011f,-.002f,.001f,.103f,.001f,blue);
            m.Piece(paper,0,-.063f+.021f*i,-.002f,.19f,.001f,.001f,blue);
            m.Piece(paper,-.076f+.038f*(i%5),-.052f+.021f*(i*3%5),-.002f,.035f,.017f,.001f,i%2==0?mustard:steel);
        }
        foreach(float x in new[]{-.087f,.087f}){
            Vector3 pin=paper+new Vector3(x,.067f,-.002f);
            m.Rod(pin,pin-Vector3.forward*.009f,.011f,red,16);
        }
        // Textbooks on a shallow side rack, spines facing into the compartment.
        var shelf=o+new Vector3(-.655f,1.024f,.027f);
        m.Piece(shelf,.083f,0,0,.186f,.023f,.567f,blue,.004f);
        for(int j=0;j<8;j++){
            var b=shelf+new Vector3(.015f,.012f,-.17f+j*.049f);
            float h=.212f+.021f*(j%3);
            Color cover=new[]{blue,mustard,navy,red}[j%4];
            m.Piece(b,.075f,h/2,0,.145f,h,.039f,ivory);
            m.Piece(b,.15f,h/2,0,.009f,h,.046f,cover,.003f);
            foreach(int side in new[]{-1,1})m.Piece(b,.074f,h/2,.022f*side,.145f,h,.003f,cover);
            m.Piece(b,.155f,h-.04f,0,.002f,.014f,.037f,ivory);
            m.Piece(b,.155f,.033f,0,.002f,.029f,.025f,ivory);
        }
        var hook=o+new Vector3(-.018f,1.594f,.202f);
        m.Rod(hook,hook+new Vector3(-.071f,0,0),.009f,steel,14);
        m.Rod(hook+new Vector3(-.071f,0,0),hook+new Vector3(-.071f,.03f,0),.009f,steel,14);
        // Two woven straps and the student pass in its vinyl sleeve.
        for(int s=-1;s<=1;s+=2){
            var start=hook+new Vector3(-.047f,.012f,0);
            m.Rod(start,start+new Vector3(0,-.163f,.032f*s),.006f,mustard,10);
            m.Rod(start+new Vector3(0,-.163f,.032f*s),start+new Vector3(0,-.34f,0),.006f,mustard,10);
        }
        var pass=hook+new Vector3(-.047f,-.384f,0);
        m.Piece(pass,0,0,0,.012f,.12f,.085f,navy,.004f);
        m.Piece(pass,-.007f,0,0,.003f,.096f,.074f,ivory);
        m.Piece(pass,-.009f,.019f,0,.002f,.039f,.031f,blue);
        for(int i=0;i<3;i++)m.Piece(pass,-.009f,-.012f-.009f*i,0,.002f,.004f,.05f,navy);
    }
}
}