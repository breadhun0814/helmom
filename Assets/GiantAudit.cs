#if HELMOM_QA
using System.Collections;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
 IEnumerator GiantAudit(){
    var group=new District.Actor[6];var nav=new PursuitRoutes[6];
    for(int i=0;i<6;i++){group[i]=i==0?mother:District.Mother(Vector3.zero);group[i].Show(true);nav[i]=new PursuitRoutes();}
    foreach(var track in new[]{(0f,57f,0f,71f),(0f,41.8f,0f,54f),(34f,22f,39f,26f)}){
        var origins=new Vector3[6];int n=5;
        for(int i=0;i<6;i++){
            var a=group[i];a.Show(i<n);a.Mutation(0);
            Vector3 p=new Vector3(track.Item1+(i%3-1)*.84f,-1.37f,track.Item2-i/3*.98f);
            if(WalkGrid.Floor(p,out var foot,.31f,1.8f))p=foot;
            a.Pose(p,Vector3.forward,0);a.Mutation(3);origins[i]=p;
        }
        var target=new Vector3(track.Item3,-1.37f,track.Item4);
        int overlaps=0,stuck=0;float min=999;
        var steps=new Vector3[6];
        for(int frame=0;frame<144;frame++){
            if(frame==72){n=6;var p=origins[1]-Vector3.forward*3.5f;
                if(!WalkGrid.Floor(p,out var spawn,.88f,4.86f)){
                    p=origins[1]+Vector3.forward*4.65f;
                    if(!WalkGrid.Floor(p,out spawn,.88f,4.86f))throw new System.InvalidOperationException("Invalid test spawn "+p);
                }
                p=spawn;group[5].Pose(p,Vector3.forward,0);origins[5]=p;group[5].Show(true);}
            for(int i=0;i<n;i++){
                var a=group[i];int stage=n-1;a.Mutation(stage);nav[i].BodySize(a.ActualStage);
                if(frame%6==0)steps[i]=nav[i].Next(a.Root.position,target);
                a.MoveToward(steps[i],4.8f,1/30f);
                for(int j=0;j<i;j++){
                    float gap=FlatDistance(a.Root.position,group[j].Root.position)-a.Root.GetComponent<CapsuleCollider>().radius-group[j].Root.GetComponent<CapsuleCollider>().radius;
                    if(gap<-.001f)overlaps++;
                    min=Mathf.Min(min,gap);
                }
            }
            if(frame%18==0)yield return null;
        }
        int giant=0,crossed=0;string result="";
        for(int i=0;i<n;i++){
            float moved=FlatDistance(origins[i],group[i].Root.position);
            if(group[i].Root.position.z>47.8f)crossed++;
            if(moved<1)stuck++;
            if(group[i].Root.GetComponent<CapsuleCollider>().height>4)giant++;
            result+=" "+moved.ToString("F2");
        }
        Debug.Log("GIANT "+track+" northOfGate="+crossed+" overlaps="+overlaps+" min="+min+" stalled="+stuck+" grown="+giant+" meters"+result);
    }
    for(int i=1;i<6;i++)group[i].Show(false);
 }
 IEnumerator LivePackAudit(){
    ChangeStory(StoryStage.Confront);ChangeStory(StoryStage.Pursuit);
    const float dt=1f/30;
    var order=new[]{0,1,2,3,4};
    keyRun?.Dispose();keyRun=new ChaseKeyRun(order,7);
    Go(Zone.Street,new Vector3(0,-1.37f,70),0);graceTime=40;
    lit=false;cover=null;exitCutscene=0;ResetEchoes();
    mother.Show(true);mother.Mutation(0);
    mother.Pose(new Vector3(0,-1.37f,57),Vector3.forward,0);
    TickEchoes(dt,true);
    for(int i=0;i<3;i++)echoes[i].actor.Pose(new Vector3((i-1)*.88f,-1.37f,56.12f),Vector3.forward,0);
    BeginChase(player.transform.position,"테스트");
    int overlap=0;
    for(int k=0;k<234;k++){
        if(k==0||k==135){
            keyRun.Dispose();keyRun=new ChaseKeyRun(order,k==0?15:31);
            trackingTime=8;trackingTarget=player.transform.position;
        }
        graceTime=20;
        TickSupplies(dt,true);TickEchoes(dt,true);MoveMother(player.transform.position,dt);
        int grown=0;
        string status="";
        for(int i=0;i<=keyRun.Count;i++){
            District.Actor a=i==0?mother:echoes[i-1].actor;
            if(a.ActualStage>=4)grown++;
            if(k%45==0||k==234-1)status+=" "+a.Root.position.ToString("F1");
            for(int j=0;j<i;j++){
                var b=j==0?mother:echoes[j-1].actor;
                if(FlatDistance(a.Root.position,b.Root.position)<a.Root.GetComponent<CapsuleCollider>().radius+b.Root.GetComponent<CapsuleCollider>().radius-.001f)overlap++;
            }
        }
        if(status!="")Debug.Log("PACK frame="+k+" keys="+keyRun.Count+" grown="+grown+" overlap="+overlap+status);
        if(k==45||k==185){
            Vector3 look=k==45?new Vector3(-.4f,.58f,64.5f):new Vector3(0,.6f,69);
            var cam=look+new Vector3(5.2f,9.6f,-6.8f);
            eyes.transform.SetPositionAndRotation(cam,Quaternion.LookRotation(look-cam));
            var rt=eyes.targetTexture;var prev=RenderTexture.active;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            eyes.Render();RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
            RenderTexture.active=prev;
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.dataPath,"..","Preview","Pack"+k+".png"),image.EncodeToPNG());
            Object.Destroy(image);
        }
        if(k%15==0)yield return null;
    }
 }
}
}
#endif