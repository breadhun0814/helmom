using UnityEngine;
using static Sightline.District;
namespace Sightline {
internal static class LobbyFinish {
    static readonly Color ivory=new Color(.898f,.892f,.868f),metal=new Color(.484f,.522f,.513f),ink=new Color(.137f,.154f,.151f);
    static void Type(string label,Vector3 point,float size,Color colour){
        var t=new GameObject("현관 안내 "+label).AddComponent<TextMesh>();
        t.transform.SetParent(BuildParent,true);
        t.transform.SetPositionAndRotation(point,Quaternion.Euler(0,180,0));
        t.anchor=TextAnchor.MiddleCenter;t.text=label;t.color=colour;
        t.font=KoreanFont;t.fontSize=64;t.characterSize=size/6.4f;t.GetComponent<MeshRenderer>().sharedMaterial=WorldText;
    }
    internal static void Add(CityDistrict.BuildingInfo room){
        if(room.FromHall)return;
        float x=room.Inside.x;
        int id=room.SiteIndex;
        var accent=id switch {
           4 or 8 or 16=>new Color(.562f,.204f,.106f),
           7 or 21=>new Color(.093f,.412f,.312f),
           6 or 9 or 13 or 19 or 20=>new Color(.407f,.269f,.164f),
           5 or 10 or 14 or 17 or 18=>new Color(.117f,.228f,.318f),
           _=>new Color(.186f,.286f,.262f)
        };
        var note=id switch {
            4=>("매장 안내","식품  ·  생활용품","계산 후 나가 주세요"),
            5=>("방문 안내","새빛 사무실","방문증 반납은 안내 데스크"),
            6=>("도서 반납","대출 기간  14일","휴관일은 매주 월요일"),
            7=>("진료 안내","내과  ·  소아청소년과","접수 후 기다려 주세요"),
            8=>("세탁물 수령","보관증을 준비해 주세요","일요일 휴무"),
            9=>("출고 안내","창고 출입은 직원만","납품은 데스크에서 접수"),
            10=>("수업 안내","중등 수학  ·  자습실","수업 중에는 조용히"),
            13=>("문구  ·  팬시","학용품  |  준비물","복사와 인쇄는 계산대에서"),
            14=>("택배 접수","보낼 물건을 포장해 주세요","운송장 작성 후 접수"),
            16=>("생활용품","문구류  ·  잡화","교환 시 영수증 지참"),
            17=>("입주사 안내","은하빌딩  안내실","방문 등록 후 입장"),
            18=>("달빛미술관","기획전  ·  우리 동네의 밤","천천히 둘러보세요"),
            19=>("오늘의 빵","소금빵  ·  우유 식빵","갓 구운 빵이 나오는 시간  11시"),
            20=>("COFFEE","아메리카노    3,500","카페라떼    4,000"),
            21=>("조제 안내","처방전은 접수대에","복약 상담은 약사에게"),
            _=>("입주민 알림","공동현관 문단속","택배는 보관함에서 수령")
        };
        Transform B(string n,float u,float y,float z,float w,float h,float d,Color c)=>Box(n,new Vector3(x+u,y,z),new Vector3(w,h,d),c);
        foreach(float s in new[]{-1f,1f}){
            B("입구 걸레받이",s*4.604f,.063f,-7.388f,6.632f,.124f,.037f,metal);
            B("현관 천장 몰딩",s*4.581f,2.831f,-7.379f,6.603f,.09f,.068f,ivory);
            var trim=B("현관 문설주",s*1.397f,1.133f,-7.361f,.169f,2.256f,.139f,ivory);
            StreetFinish.Wrap(trim,room.Kind==-1||id==19||id==20?"oak_veneer_02":"concrete_tiles_02",1.475f);
            B("줄눈",s*1.479f,1.145f,-7.285f,.012f,2.19f,.016f,metal);
        }
        var carpet=B("현관 먼지 제거 매트",0,.014f,-6.863f,2.551f,.016f,1.048f,ink);
        InteriorFinish.Apply(carpet,2);
        for(int k=0;k<13;k++)B("매트 골",0,.0225f,-7.309f+.074f*k,2.49f,.0018f,.009f,ink);
        float u=(id%2==0?-1:1)*(id==4?2.648f:2.267f);
        var background=B("안내판 틀",u,1.539f,-7.367f,1.173f,.949f,.078f,metal);
        InteriorFinish.Round(background,.021f);
        B("안내문",u,1.539f,-7.323f,1.127f,.9f,.016f,ivory);
        B("안내 머리띠",u,1.837f,-7.311f,1.129f,.304f,.011f,accent);
        B("구분선",u,1.428f,-7.308f,.877f,.006f,.006f,metal);
        Type(note.Item1,new Vector3(x+u,1.835f,-7.298f),.13f,ivory);
        Type(note.Item2,new Vector3(x+u,1.542f,-7.297f),.078f,ink);
        Type(note.Item3,new Vector3(x+u,1.302f,-7.296f),.061f,ink);
        foreach(float s in new[]{-1,1})foreach(float t in new[]{-1,1})
            B("안내판 고정 캡",u+.521f*s,1.538f+.411f*t,-7.298f,.019f,.019f,.013f,metal);
        float unit=-Mathf.Sign(u)*1.723f;
        B("방범 장치",unit,1.399f,-7.365f,.172f,.317f,.087f,ink);
        B("상태 표시창",unit,1.462f,-7.317f,.129f,.065f,.018f,new Color(.135f,.533f,.46f));
        for(int row=0;row<3;row++)for(int col=-1;col<=1;col++)
            B("숫자 키",unit+col*.043f,1.303f+.04f*row,-7.315f,.033f,.027f,.018f,metal);
        if(id is 7 or 21 or 6 or 4 or 19 or 20 or 13 or 8){
            float along=unit*2.587f;
            B("외창 틀",along,1.537f,-7.351f,3.472f,1.914f,.1f,metal);
            for(int j=-1;j<=1;j++){
                float section=along+1.128f*j;
                var pane=B("채광창",section,1.537f,-7.285f,1.081f,1.803f,.041f,ivory);
                var frost=TexturedMaterial(null,new Color(.536f,.654f,.677f));
                frost.SetFloat("_Glossiness",.395f);
                frost.EnableKeyword("_EMISSION");frost.SetColor("_EmissionColor",new Color(.041f,.057f,.077f));
                pane.GetComponent<Renderer>().sharedMaterial=frost;
                B("유리창 반투명 시트",section,1.167f,-7.256f,1.077f,.521f,.015f,new Color(.595f,.652f,.639f));
                B("유리창 구분선",section,1.476f,-7.249f,1.078f,.032f,.017f,accent);
                B("창 가로살",section,2.107f,-7.239f,1.123f,.043f,.092f,metal);
            }
            B("석재 창턱",along,.562f,-7.264f,3.54f,.065f,.28f,ivory);
        }
    }
}
}