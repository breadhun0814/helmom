using UnityEngine;
namespace Sightline {
internal sealed partial class FollowupWorld {
    internal bool CleanerAt(int index)=>Cabinets.TryGetValue(index,out var name)&&name=="청소도구함";
    internal bool PersonalAt(int index)=>Cabinets.TryGetValue(index,out var name)&&name=="개인 사물함";
    internal bool InteriorAt(int index)=>CleanerAt(index)||PersonalAt(index);
    internal Vector3 CabinetCenter(int index)=>HidePoints[index]-Vector3.forward*.885f;
    void CabinetShell(Vector3 o,Color enamelPaint,bool personal){
        var m=new SchoolMillwork(o);
        var inner=personal?new Color(.147f,.215f,.30f):new Color(.142f,.211f,.199f);
        var steel=new Color(.446f,.493f,.491f);
        var recess=new Color(.056f,.083f,.08f);
        var brass=new Color(.641f,.441f,.24f);
        var sky=new Color(.112f,.364f,.438f);
        var red=new Color(.668f,.185f,.097f);
        var cream=new Color(.775f,.741f,.613f);
        m.Piece(o,0,.915f,-.372f,1.4f,1.82f,.035f,inner);
        foreach(int side in new[]{-1,1}){
            m.Piece(o,.69f*side,.917f,0,.029f,1.814f,.776f,inner,.004f);
            var p=o+new Vector3(.345f*side,0,.405f);
            m.Piece(p,0,.697f,-.017f,.648f,1.303f,.004f,inner);
            m.Piece(p,0,1.721f,-.017f,.648f,.132f,.004f,inner);
            // Four open slots in each leaf. The inside and outside share the same geometry.
            m.Piece(p,0,.69f,0,.681f,1.32f,.029f,enamelPaint,.005f);
            m.Piece(p,0,1.727f,0,.681f,.154f,.029f,enamelPaint,.004f);
            for(int j=-1;j<=1;j+=2){
                m.Piece(p,j*.315f,1.5f,0,.051f,.3f,.029f,enamelPaint,.003f);
                m.Piece(p,j*.312f,1.5f,-.017f,.041f,.302f,.004f,inner);
                m.Piece(p,j*.292f,1.5f,-.018f,.008f,.308f,.013f,steel,.002f);
                m.Piece(p,j*.332f,.938f,-.029f,.015f,1.731f,.028f,inner,.004f);
                foreach(float h in new[]{.19f,1.272f,1.72f}){
                    var bolt=p+new Vector3(.301f*j,h,-.014f);
                    m.Rod(bolt,bolt-Vector3.forward*.007f,.009f,steel,12);
                }
            }
            for(int i=0;i<=4;i++){
                float h=1.35f+.075f*i;
                m.Piece(p,0,h,0,.588f,.018f,.025f,inner,.003f);
                m.Piece(p,0,h+.005f,-.012f,.589f,.006f,.008f,steel,.002f);
                m.Piece(p,0,h-.004f,.017f,.59f,.009f,.014f,enamelPaint,.003f);
                m.Piece(p,0,.167f+i*.041f,.018f,.445f,.017f,.016f,inner,.003f);
            }
            m.Piece(p,-side*.265f,.947f,.028f,.102f,.259f,.026f,inner,.007f);
            m.Piece(p,-side*.265f,.947f,.054f,.024f,.185f,.039f,steel,.007f);
            m.Piece(p,-side*.254f,.963f,-.029f,.13f,.19f,.028f,recess,.005f);
            m.Piece(p,-side*.307f,1.29f,-.035f,.018f,.71f,.016f,steel,.002f);
            foreach(float y in new[]{.29f,1.24f})m.Piece(p,.327f*side,y,.021f,.028f,.127f,.024f,steel);
        }
        m.Piece(o,0,.028f,0,1.391f,.056f,.79f,recess);
        m.Piece(o,0,1.811f,0,1.397f,.038f,.79f,inner);
        m.Piece(o,0,.913f,.384f,.013f,1.768f,.013f,recess);
        m.Piece(o,0,1.719f,-.061f,1.33f,.017f,.579f,steel,.004f);
        if(personal){
            StudentLockerContents(m,o);
            m.Done("개인 사물함 · 통풍구와 학용품",School.transform);
            return;
        }
        // Mop, push broom and long-handled dustpan are tucked to the right of the eye.
        for(int j=0;j<3;j++){
            var foot=o+new Vector3(.084f+j*.202f,.159f,.229f-j*.146f);
            var head=foot+new Vector3(.056f,.0f,0)+Vector3.up*(1.422f-j*.089f);
            var tint=j==0?sky:j==1?red:brass;
            m.Rod(foot,head,.015f,j==2?brass:steel,16);
            m.Rod(head-Vector3.up*.186f,head,.019f,tint,16);
            for(int k=0;k<6;k++)m.Rod(head-Vector3.up*(.024f+k*.012f),head-Vector3.up*(.027f+k*.012f),.020f,recess,12);
            m.Piece(foot,0,-.029f,0,.19f,.053f,.082f,tint,.009f);
            for(int b=0;b<14;b++)m.Rod(foot+new Vector3((b-6)*.012f,-.042f,0),foot+new Vector3((b-6)*.014f,-.102f,.026f*Mathf.Sin(b)),.009f,j==1?brass:cream);
        }
        m.Piece(o,.423f,1.05f,-.205f,.499f,.026f,.289f,steel,.006f);
        foreach(int j in new[]{0,1}){
            var bottle=o+new Vector3(.315f+.198f*j,1.065f,-.208f);
            var color=j==0?sky:cream;
            m.Cup(bottle,.059f,.064f,.173f,color,18);
            m.Cup(bottle+Vector3.up*.173f,.064f,.019f,.06f,color,18);
            m.Cup(bottle+Vector3.up*.042f,.061f,.065f,.087f,j==0?cream:sky,18);
            m.Piece(bottle,0,.247f,.024f,.047f,.04f,.114f,red,.006f);
            m.Piece(bottle,0,.21f,.049f,.021f,.055f,.015f,red,.003f);
        }
        var bucket=o+new Vector3(.31f,.059f,.208f);
        m.Cup(bucket,.113f,.151f,.246f,sky,24);
        m.Cup(bucket+Vector3.up*.246f,.155f,.155f,.01f,steel,24);
        m.Cup(bucket+Vector3.up*.256f,.14f,.14f,.002f,inner,24);
        m.Done("청소함 철제 내벽과 빗자루 · 밀대 · 세제",School.transform);
    }
}
public sealed partial class Chapter2 {
    bool cabinetView;
    float entryYaw,entryPitch,entryClip;
    static Vector3 CabinetEye(float yaw,float pitch,float breath){
        // Lean into the vent while scanning the hall. Pull back to inspect the contents.
        float level=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(12,40,Mathf.Abs(pitch)));
        float turn=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,65,Mathf.Abs(yaw)));
        float peek=level*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(81,112,Mathf.Abs(yaw))));
        float x=Mathf.Lerp(-.263f,-.345f-.123f*turn*Mathf.Sign(yaw),peek);
        return new Vector3(x,1.532f+.003f*breath,Mathf.Lerp(-.038f,.143f+.188f*turn,peek));
    }
    int CabinetIndex=>SchoolRun&&schoolHidden&&schoolHideFixture<=-2&&followWorld.InteriorAt(-schoolHideFixture-2)?-schoolHideFixture-2:-1;
    void SyncCabinet(){
        bool inside=CabinetIndex>=0;
        if(inside==cabinetView)return;
        cabinetView=inside;
        if(inside){entryYaw=yaw;entryPitch=pitch;entryClip=eyes.nearClipPlane;eyes.nearClipPlane=.021f;
            yaw=aimYaw=0;pitch=aimPitch=3;AimBeam(false,false);}
        else {eyes.nearClipPlane=entryClip;if(SchoolRun){yaw=aimYaw=entryYaw;pitch=aimPitch=entryPitch;}}
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(body)body.gameObject.SetActive(!inside);
        if(SchoolRun){
            playerSteps.Stop();
            playerSteps.PlayOneShot(FacilitySound(3),inside?.32f:.23f);
            hud.Transition();
        }
    }
}
}