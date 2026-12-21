using UnityEngine;
using System.IO;
namespace Sightline
{
    public sealed partial class Chapter2
    {
        bool castPreview;
        int previewFrame;
        float previewClock;
        string captureFolder;
        FigureRig runner;
        readonly System.Collections.Generic.List<FigureRig> models=new System.Collections.Generic.List<FigureRig>();
        bool gallery;
        int page, selection=-1;
        float previewYaw, zoom=2.24f;
        void SetupGallery()
        {
            void Add(string role,int variant=0){
                var root=new GameObject(role).transform;
                models.Add(new FigureRig(root,role,Color.gray,role=="수업 중인 학생",variant));
                root.gameObject.SetActive(false);
            }
            Add("분식집 사장님");Add("수학 선생님");Add("단지 관리인");
            Add("외삼촌");Add("경찰관");Add("박은주");
            Add("윤민재");Add("이도윤");Add("건물 직원",4);
            for(int i=5;i<=21;i++) if(i!=15&&i!=18) Add("건물 직원",i);
            Add("목격한 아이",0);Add("목격한 아이",1);
            for(int i=0;i<4;i++)Add("수업 중인 학생",i);
            eyes.clearFlags=CameraClearFlags.SolidColor;
            eyes.backgroundColor=new Color(.27f,.31f,.34f);
        }
        void ShowGallery(bool audit)
        {
            if(audit) page=(previewFrame/8)%13;
            else {
                int before=page;
                if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.RightArrow))page=(page+1)%13;
                if(Input.GetKeyDown(KeyCode.LeftArrow))page=(page+12)%13;
                if(before!=page||Input.GetKeyDown(KeyCode.Space)){selection=-1;previewYaw=0;zoom=2.24f;}
                for(int k=0;k<(page<8?3:2);k++) if(Input.GetKeyDown(KeyCode.Alpha1+k))selection=k;
                if(Input.GetMouseButton(0))previewYaw-=Input.GetAxis("Mouse X")*5;
                zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.18f,.72f,3.6f);
            }
            bool classroom=page>=11;
            eyes.fieldOfView=classroom?51:16;
            for(int i=0;i<models.Count;i++){
                var model=models[i];
                int group=i<24?i/3:i<26?8:9+(i-26)/2;
                model.Root.gameObject.SetActive(group==page&&(selection<0||i%(group<8?3:2)==selection));
                if(group!=page)continue;
                float x=group<8?(1-i%3)*.98f:(.5f-i%2)*1.1f;
                model.Root.position=new Vector3(selection<0?x:0,100,0);
                model.Root.rotation=Quaternion.Euler(0,audit?previewFrame/104*90:previewYaw,0);
                model.Pose(0,0,0,default);
            }
            if(classroom){
                var person=followWorld.People[page-11];person.Animate();
                var focus=person.Root.position+new Vector3(0,.73f,.1f);
                eyes.transform.position=focus+Quaternion.Euler(0,previewYaw,0)*new Vector3(1.38f,.45f,page==11?1.29f:.62f);
                eyes.transform.LookAt(focus);
            } else {
                eyes.transform.position=new Vector3(0,100+(page>=9?.67f:.9f)+Mathf.Max(0,2.15f-zoom)*.43f,zoom*3.4f);
                eyes.transform.rotation=Quaternion.Euler(0,180,0);
            }
        }
        void BeginCastPreview()
        {
            castPreview=true;
            LockMouse(false);
            Time.timeScale=1;
            Application.runInBackground=true;
            foreach(var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) canvas.enabled=false;
            storySet.Show("");
            followWorld=new FollowupWorld();
            followWorld.School.SetActive(true);
            mother.Show(false);
            gallery=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-people")>=0;
            if(gallery)SetupGallery();
            else runner=new FigureRig(new GameObject("달리기 미리보기").transform,"한서진",Color.black,false);
            RenderSettings.ambientLight=new Color(.54f,.55f,.57f);
            eyes.fieldOfView=51;
            eyes.nearClipPlane=.025f;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-cast-audit")>=0)
            {
                captureFolder=Path.Combine(Application.dataPath,"..","Preview");
                Directory.CreateDirectory(captureFolder);
            }
        }
        void TickCastPreview()
        {
            if(Input.GetKeyDown(KeyCode.Escape)){Application.Quit();return;}
            if(Input.GetKeyDown(KeyCode.Tab)) previewClock=(Mathf.Floor(previewClock/6)+1)*6;
            previewClock+=Mathf.Min(.04f,Time.unscaledDeltaTime);
            bool audit=captureFolder!=null;
            float t=audit ? previewFrame/30f : previewClock;
            int shot=audit?previewFrame/40:Mathf.FloorToInt(t/6)%4;
            Vector3 p=FollowupWorld.P(0,0,-5)+Vector3.right*(audit?0:Mathf.Repeat(t*4.75f,28.5f)-14.25f);
            if(gallery){ShowGallery(audit);shot=audit?previewFrame/8:page;}
            else {
            runner.Root.position=p;
            runner.Root.rotation=Quaternion.LookRotation(Vector3.right);
            runner.Pose(0,1,t*11.78f,default);
            bool run=shot<2;
            if(!run)followWorld.People[shot==2?0:1].Animate();
            Vector3 target=run?p+Vector3.up*.88f:followWorld.People[shot==2?0:1].Root.position+new Vector3(0,.73f,.10f);
            Vector3 offset=shot switch {
                0=>new Vector3(2.47f,.25f,.86f),
                1=>new Vector3(1.35f,.18f,2.18f),
                2=>new Vector3(1.36f,.58f,1.32f),
                _=>new Vector3(1.66f,.26f,.62f)};
            eyes.transform.position=target+offset;
            eyes.transform.LookAt(target);
            }
            if(audit && (gallery?previewFrame%8==6:previewFrame%40==33))
            {
                var rt=RenderTexture.GetTemporary(1152,720,24);
                var old=RenderTexture.active;
                eyes.targetTexture=rt;
                eyes.Render();
                RenderTexture.active=rt;
                var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(captureFolder,(gallery?"people":"cast")+shot+".png"),tex.EncodeToPNG());
                Destroy(tex); eyes.targetTexture=null; RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(rt);
            }
            previewFrame++;
            if(audit && previewFrame>=(gallery?312:160)) Application.Quit();
        }
    }
}
