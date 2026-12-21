using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal sealed partial class FollowupWorld {
    void StairDetails(){
        var birch=new Color(.612f,.474f,.327f);
        var dark=new Color(.191f,.217f,.228f);
        var aluminum=new Color(.574f,.617f,.622f);
        var tints=new[]{new Color(.213f,.362f,.296f),new Color(.217f,.351f,.443f),new Color(.515f,.325f,.164f),new Color(.334f,.291f,.379f)};
        void Rail(string name,Vector3 a,Vector3 b,float width,Color c){
            var length=(b-a).magnitude;
            var bar=ColorPart(name,(a+b)*.5f,new Vector3(width,width,length),c);
            bar.rotation=Quaternion.LookRotation(b-a);
        }
        foreach(var path in StairFlights){
            Vector3 first=path[1],last=path[path.Count-2];
            bool middle=Mathf.Abs(first.x-SchoolX)<14;
            float edge=(middle?1.42f:1.41f)*SchoolScale;
            Vector3 origin=Vector3.Lerp(first,last,middle?4/36f:.07f),end=Vector3.Lerp(first,last,middle?32/36f:.93f);
            foreach(float hand in new[]{-edge,edge}){
                Vector3 shift=Vector3.right*hand;
                for(int k=1;k<4;k++){
                    var rail=shift+Vector3.up*(.249f*k);
                    Rail("난간 가로살",origin+rail,end+rail,.022f,aluminum);
                }
                Rail("난간 하부 프레임",origin+shift+Vector3.up*.139f,end+shift+Vector3.up*.139f,.045f,dark);
                Rail("오크 손스침",origin+shift+Vector3.up*1.13f,end+shift+Vector3.up*1.13f,.051f,birch);
                for(int j=0;j<2;j++){
                    var pt=(j==0?origin:end)+shift;
                    if(!middle)ColorPart("난간 끝 기둥",pt+Vector3.up*.54f,new Vector3(.064f,1.139f,.064f),aluminum);
                }
            }
            for(int j=2;j<35;j++){
                Vector3 p=Vector3.Lerp(first,last,j/36f);
                float sign=Mathf.Sign(last.z-first.z);
                ColorPart("디딤판 앞단 미끄럼 방지",p+new Vector3(0,.008f,-sign*(middle?.294f:.326f)),new Vector3(3.42f,.009f,.058f),dark);
                if(j==3||j==33)
                    ColorPart("계단 시작 경계",p+new Vector3(0,.009f,-sign*.225f),new Vector3(3.42f,.009f,.054f),new Color(.866f,.598f,.153f));
            }
        }
        for(int f=0;f<4;f++){
            void Bay(Vector3 at,float sign,string location){
                var wall=at+new Vector3(0,0,-sign*.196f);
                void Detail(string name,float x,float y,float depth,float w,float h,float d,Color c){
                    ColorPart(name,wall+new Vector3(x*sign,y,-sign*depth),new Vector3(w,h,d),c);
                }
                Detail("계단실 걸레받이",0,.092f,0,6.343f,.18f,.061f,dark);
                Detail("계단참 하부 보호벽",0,.578f,0,6.351f,.821f,.042f,tints[f]);
                Detail("계단참 알루미늄 몰딩",0,1.013f,0,6.354f,.048f,.084f,aluminum);
                Detail("층수 표찰",-1.736f,1.86f,0,1.046f,1.275f,.081f,tints[f]);
                void Print(string text,float h,float size){
                    Words(text,wall+new Vector3(-1.736f*sign,h,-sign*.055f),size,true);
                    if(sign<0)School.transform.GetChild(School.transform.childCount-1).rotation=Quaternion.Euler(0,180,0);
                }
                Print((f+1)+"F",1.994f,.116f);Print(location,1.498f,.037f);
                Detail("계단참 단열창",.926f,1.878f,0,3.128f,1.448f,.115f,dark);
                for(int j=-1;j<=1;j++){
                    var pane=ColorPart("계단참 유백색 유리",wall+new Vector3((.926f+j*.985f)*sign,1.876f,-sign*.061f),new Vector3(.934f,1.318f,.04f),aluminum);
                    pane.GetComponent<MeshRenderer>().sharedMaterial=LampFace();
                }
                Detail("채광창 수평살",.926f,2.184f,.096f,3.125f,.043f,.043f,aluminum);
                Detail("창턱",.926f,1.143f,.039f,3.243f,.088f,.251f,birch);
                LightingStrip(at+new Vector3(0,2.963f,-sign*1.157f),1.415f);
                if(location=="중앙 계단"){
                    var light=new GameObject("계단참 반사광").AddComponent<Light>();light.transform.SetParent(School.transform,true);
                    light.transform.position=at+new Vector3(0,2.622f,2.958f);light.range=8;light.intensity=.835f;
                }
            }
            foreach(int edge in new[]{-1,1}){
                foreach(int end in new[]{-1,1})Bay(P(edge*48,f,end*13.7f),end,edge<0?"서쪽 계단":"동쪽 계단");
                if(f>0)Bay(P(edge*3.175f,f,-43),-1,"중앙 계단");
            }
        }
    }
}
}
