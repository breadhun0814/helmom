#if HELMOM_QA
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator DoorLab(){
        enabled=false;AudioListener.volume=0;
        ChangeStory(StoryStage.Confront);BeginFollowup(5);
        var w=followWorld;schoolGrace=100000;
        int passed=0,failed=0;
        const float dt=.025f;
        bool film=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-film")>=0;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=film?24:60;
        if(film){
            eyes.enabled=true;eyes.targetTexture=new RenderTexture(960,540,24);
            foreach(var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))c.enabled=false;
        }
        void Verify(bool ok,string item){
            if(ok)passed++;else failed++;
            Debug.Log("DOOR "+(ok?"PASS ":"FAIL ")+item);
        }
        bool Walk(Vector3 target){
            for(int i=0;i<310;i++){
                var p=player.transform.position;
                var u=target-p;u.y=0;
                if(u.magnitude<.065f){walkingVelocity=Vector3.zero;return true;}
                DrivePlayer(Mathf.Min(dt,u.magnitude/WalkPace),false,u.normalized,false);
                w.TickFixtures(dt);
            }
            return false;
        }
        int tests=0;var visited=new HashSet<int>();
        foreach(var door in w.Fixtures){
            if(!door.Sliding)continue;
            int index=-1;float closest=1000;
            for(int i=0;i<w.KeyCandidates.Count;i++){
                var candidate=w.KeyCandidates[i];
                if(Mathf.Abs(candidate.y-door.Closed.y)>.45f)continue;
                float diff=Mathf.Abs(candidate.x-door.Closed.x);
                if(diff<closest){index=i;closest=diff;}
            }
            if(index<0){Verify(false,"no key site "+door.Label);continue;}
            if(w.StaffSite(index)){
                w.ResetFixtures();w.GateOffice(false);
                Verify(door.Locked&&!door.On,"office reserved for five-key story transition");
                continue;
            }
            tests++;visited.Add(index);
            w.ResetFixtures();Physics.SyncTransforms();
            schoolMask=0;ClearCampusPursuit();mother.Show(false);
            schoolSites[0]=index;
            var unique=new List<int>{index};
            for(int n=0;n<w.KeyCandidates.Count&&unique.Count<5;n++)if(!w.StaffSite(n)&&index!=n&&Mathf.Abs(w.KeyCandidates[index].y-w.KeyCandidates[n].y)>1)unique.Add(n);
            schoolSites=unique.ToArray();BuildSchoolKeys(false);
            Verify(schoolSites[0]==index,"key site retained "+index);
            var key=w.KeyCandidates[index];
            var hall=door.Closed+Vector3.back*1.23f;var inside=door.Closed+Vector3.forward*1.27f;
            var lane=new Vector3(door.Closed.x,key.y,key.z);
            PlaceFollowPlayer(hall,0);
            var found=w.NearestFixture(player.transform.position);
            bool opened=found==door&&UseSchoolFixture(found,hall);
            w.TickFixtures(.7f);Physics.SyncTransforms();
            bool there=opened&&Walk(inside)&&Walk(lane)&&Walk(key);
            CollectSchoolKeys(player.transform.position);
            bool grabbed=(schoolMask&1)!=0;
            var at=player.transform.position;
            bool back=there&&Walk(lane)&&Walk(inside)&&Walk(hall);
            string tag=door.Label+" site "+index+" "+w.RoomNames[index];
            Verify(there&&grabbed&&back,"walk "+tag+" open "+opened+" key "+grabbed+" return "+back+" at "+at);
            // All six hunters should be able to go through a closed door under pursuit.
            schoolMask=31;SyncShadows();mother.Show(true);schoolHidden=false;
            for(int reversed=0;reversed<2;reversed++){
                lastReportTime=schoolSoundTime=0;
                var goal=reversed==0?key:hall+Vector3.back*1.2f;
                PlaceFollowPlayer(goal,reversed==0?180:0);
                int reached=0;
                for(int i=0;i<6;i++){
                    var brain=i==0?lead:shadows[i-1];
                    var actor=i==0?mother:brain.actor;
                    var start=reversed==0?hall+Vector3.back*(.14f+i*.631f):inside+Vector3.forward*(.077f+i*.35f);
                    brain.Start(goal);actor.Pose(start,goal-start,0);
                }
                w.ResetFixtures();Physics.SyncTransforms();
                int tick=0;
                for(;tick<960&&reached!=63;tick++){
                    RunCampusPursuit(dt,goal);w.TickFixtures(dt);
                    for(int i=0;i<6;i++){
                        var actor=i==0?mother:shadows[i-1].actor;
                        var p=actor.Root.position;
                        if((reversed==0?p.z>door.Closed.z+.44f:p.z<door.Closed.z-.44f)&&Mathf.Abs(p.y-key.y)<.35f)reached|=1<<i;
                    }
                    if(film&&tick%3==0){
                        Vector3 focus=door.Closed-player.transform.position;
                        yaw=Mathf.Atan2(focus.x,focus.z)*Mathf.Rad2Deg;pitch=4;RenderView(dt);
                        yield return null;
                    }else if(tick%95==0)yield return null;
                }
                Verify(reached==63,(reversed==0?"enter ":"exit ")+tag+" crossed "+reached+" ticks "+tick);
                if(reached!=63)for(int i=0;i<6;i++)if((reached&(1<<i))==0){
                    var brain=i==0?lead:shadows[i-1];
                    var actor=i==0?mother:brain.actor;
                    Debug.Log("JAM "+actor.Root.position+" next "+(brain.index<brain.path.Count?brain.path[brain.index]:brain.goal)+" goal "+brain.goal+" closed "+door.Closed);
                }
            }
            yield return null;
        }
        Debug.Log("DOOR COMPLETE "+tests+" doors "+visited.Count+" sites "+passed+" pass "+failed+" fail");
        Application.Quit();
    }
}
}
#endif