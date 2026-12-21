#if HELMOM_QA
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    IEnumerator SeatAudit(){
        int failed=0,total=0;
        foreach(bool school in new[]{true,false}){
            ChangeStory(school?StoryStage.School:StoryStage.EscapeLesson);
            for(int frame=0;frame<20;frame++)yield return null;
            var people=new List<Transform>();
            var chairs=new List<Renderer>();
            var desks=new List<Renderer>();
            float center=school?1200:100;
            foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){
                if(Mathf.Abs(t.position.x-center)>4.38f)continue;
                if(t.name=="수업 중인 학생")people.Add(t);
                if(t.name==(school?"성형 플라스틱 의자 좌판":"학원 쿠션 좌판"))chairs.Add(t.GetComponent<Renderer>());
                if(t.name==(school?"학교 책상 연녹색 라미네이트 상판":"학생 책상 상판"))desks.Add(t.GetComponent<Renderer>());
            }
            Renderer Nearest(List<Renderer> all,Vector3 pos){
                float best=100;Renderer r=null;
                foreach(var seat in all){
                    float dist=FlatDistance(seat.bounds.center,pos);
                    if(dist<best){r=seat;best=dist;}
                }
                return r;
            }
            var used=new HashSet<Renderer>();
            Debug.Log("CLASS school="+school+" count="+people.Count+" seat="+chairs.Count+" desk="+desks.Count);
            if(people.Count!=(school?10:8))failed++;
            foreach(var person in people){
                Vector3 at=person.position;
                var seat=Nearest(chairs,at);
                var desk=Nearest(desks,at+Vector3.forward*.5f);
                if(seat==null||desk==null||!used.Add(seat)){failed++;Debug.LogError("MISSING contact "+at);continue;}
                var chair=seat.bounds;var top=desk.bounds;
                float gap=10;float floor=10;float behind=0;int chairHits=0,deskHits=0;
                foreach(var filter in person.GetComponentsInChildren<MeshFilter>()){
                    if(!filter.sharedMesh.isReadable)continue;
                    foreach(var p in filter.sharedMesh.vertices){
                        var v=filter.transform.TransformPoint(p);
                        floor=Mathf.Min(floor,v.y);
                        if(v.y>.552f && v.y<.858f)behind=Mathf.Max(behind,at.z-v.z);
                        if(Mathf.Abs(v.z-chair.center.z)<.143f&&Mathf.Abs(v.x-chair.center.x)<.169f&&v.y>.32f)
                            gap=Mathf.Min(gap,v.y-chair.max.y);
                        if(chair.Contains(v)&&v.y<chair.max.y-.016f)chairHits++;
                        if(top.Contains(v)&&v.y<top.max.y-.007f)deskHits++;
                    }
                }
                bool ok=gap<.026f&&gap>-.023f&&floor>-.021f&&floor<.052f&&chairHits==0&&deskHits==0;
                Debug.Log("SEAT "+(ok?"PASS ":"FAIL ")+at+" gap "+gap.ToString("F4")+" floor "+floor.ToString("F4")+" rear "+behind.ToString("F4")+" chair "+chairHits+" desk "+deskHits);
                if(!ok)failed++;total++;
            }
        }
        Debug.Log("SEAT AUDIT "+total+" FAILURES "+failed);Application.Quit();
    }
}
}
#endif