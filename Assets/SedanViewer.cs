using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
namespace Sightline {
internal sealed partial class DemoHud {
    internal static Text CarViewerBar(){
        var panel=new GameObject("차량 관찰",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        var canvas=panel.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=32000;
        var scale=panel.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=.28f;
        var baseColor=new Color(.025f,.044f,.051f,.902f);
        var header=Plate(panel.transform,"차량 이름",new Vector2(0,1),new Vector2(175,-55),new Vector2(290,65),baseColor);
        Label(header,"제목","헬맘    /    한서진의 세단",Vector2.one*.5f,Vector2.zero,new Vector2(271,52),21,Color.white,TextAnchor.MiddleCenter,true);
        var controls=Plate(panel.transform,"관찰 조작",new Vector2(.5f,0),new Vector2(0,55),new Vector2(1160,75),baseColor);
        Label(controls,"키 설명","드래그·방향키  회전      휠  확대·축소      E  운전석 문      T  낮·저녁      Space  자동 회전      R  원위치      Esc  메인 화면",Vector2.one*.5f,new Vector2(0,-12),new Vector2(1150,30),17,Color.white);
        return Label(controls,"현재 각도","",Vector2.one*.5f,new Vector2(0,15),new Vector2(1090,26),16,new Color(.95f,.777f,.45f),TextAnchor.MiddleCenter,true);
    }
}
public sealed partial class Chapter2 {
    static bool viewerConsumed;
    bool viewingCar,runAudit;
    Text carStatus;
    bool openCar,orbitCar,evening;
    float carAzimuth,carElevation,doorDegrees,carZoom;
    Transform sedan;
    Vector3[] shellPoints,doorPoints;
    Transform doorSkin;
    void InitViewer(){
        viewerConsumed=true;viewingCar=true;runAudit=true;
        ChangeStory(StoryStage.Confront);
        mother.Consultation(false);mother.Show(false);minjae.Show(false);voice.Stop();LockMouse(false);
        var body=player.transform.Find("도윤의 1인칭 입체 몸체");
        if(body!=null)body.gameObject.SetActive(false);
        foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))canvas.enabled=false;
        sedan=District.MainSedan;
        var exterior=sedan.Find("세단 외장");
        doorSkin=sedan.Find("운전석 도어 힌지/운전석 도어");
        shellPoints=exterior.GetComponent<MeshFilter>().sharedMesh.vertices;
        doorPoints=doorSkin.GetComponent<MeshFilter>().sharedMesh.vertices;
        carStatus=DemoHud.CarViewerBar();
        ResetOrbit();DrawOrbit();
    }
    void ResetOrbit(){
        evening=false;carAzimuth=39;carElevation=12;carZoom=1;openCar=false;orbitCar=false;doorDegrees=0;
    }
    void ViewerFrame(){
        float dt=Mathf.Min(Time.unscaledDeltaTime,.06f);
        if(Input.GetKeyDown(KeyCode.Escape)){
            viewingCar=false;SceneManager.LoadScene("Chapter2");return;
        }
        if(Input.GetKeyDown(KeyCode.Space))orbitCar=!orbitCar;
        if(Input.GetKeyDown(KeyCode.T))evening=!evening;
        if(Input.GetKeyDown(KeyCode.E))openCar=!openCar;
        if(Input.GetKeyDown(KeyCode.R))ResetOrbit();
        bool drag=Input.GetMouseButton(0);
        float dx=(Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.LeftArrow)?1:0);
        float dy=(Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.DownArrow)?1:0);
        if(drag||dx!=0||dy!=0)orbitCar=false;
        carAzimuth+=dt*(orbitCar?18:dx*67)+(drag?Input.GetAxisRaw("Mouse X")*3:0);
        carElevation=Mathf.Clamp(carElevation+dy*dt*40-(drag?Input.GetAxisRaw("Mouse Y")*2:0),-4,60);
        carZoom=Mathf.Clamp(carZoom-Input.mouseScrollDelta.y*.074f,.53f,1.13f);
        doorDegrees=Mathf.MoveTowards(doorDegrees,openCar?58f:0,dt*105);
        DrawOrbit();
    }
    void DrawOrbit(){
        carAzimuth=Mathf.Repeat(carAzimuth,360);
        var middle=sedan.position+new Vector3(.164f*(doorDegrees/58f),.747f,0);
        var view=Quaternion.Euler(-carElevation,carAzimuth,0)*Vector3.forward;
        var distance=3.61f;
        var pos=middle+view*distance;
        eyes.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(middle-pos));
        District.DriverDoor(doorDegrees);
        float minU=0,maxU=0,minV=0,maxV=0;
        void Scan(Vector3[] points,Transform part){
            var local=eyes.transform.worldToLocalMatrix*part.localToWorldMatrix;
            for(int n=0;n<points.Length;n+=6){
                var q=local.MultiplyPoint3x4(points[n]);
                float u=q.x/q.z,v=q.y/q.z;
                minU=Mathf.Min(minU,u);maxU=Mathf.Max(maxU,u);
                minV=Mathf.Min(minV,v);maxV=Mathf.Max(maxV,v);
            }
        }
        Scan(shellPoints,sedan);Scan(doorPoints,doorSkin);
        float f=Mathf.Max(.414f,Mathf.Max((maxV-minV)*.789f,(maxU-minU)*.605f/eyes.aspect));
        float offsetX=(Mathf.Atan(minU)+Mathf.Atan(maxU))*.5f;
        float offsetY=(Mathf.Atan(minV)+Mathf.Atan(maxV))*.5f-.084f*f;
        eyes.transform.rotation*=Quaternion.Euler(-offsetY*Mathf.Rad2Deg,offsetX*Mathf.Rad2Deg,0);
        eyes.fieldOfView=2*Mathf.Atan(f*carZoom)*Mathf.Rad2Deg;
        BlueHour.Tick(eyes,true,evening?5:0,Mathf.Min(Time.unscaledDeltaTime,.06f)*5);
        carStatus.text=(evening?"저녁":"낮")+"      ·      "+Mathf.RoundToInt(carAzimuth)+"°      ·      "+(openCar?"문 열기":"문 닫기")+"   "+Mathf.RoundToInt(doorDegrees)+"°      ·      "+(orbitCar?"자동 회전 중":"직접 조작");
    }
}
}