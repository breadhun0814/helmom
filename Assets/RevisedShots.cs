using UnityEngine;
namespace Sightline {
public sealed partial class Chapter2 {
    string ShotTime(){
        if(storyStage==StoryStage.ReturnEnding&&storyBeat>=2)return storyBeat==2?"목요일 아침 · 은하중학교":"목요일 오후 4:10 · 조수석";
        if(storyStage==StoryStage.AfterClass&&storyBeat==2)return "목요일 저녁 · 식탁 앞";
        return StoryPlaces[(int)storyStage];
    }
    void HomeFocus(){
        Vector3 target=storyBeat==0?new Vector3(1246.02f,.98f,3.48f):storyBeat==1?new Vector3(1252.54f,.87f,-.12f):
            storyBeat<4?new Vector3(1252,1.29f,3.91f):new Vector3(1248,.537f,-2.96f);
        var delta=target-player.transform.position-Vector3.up*1.52f;
        aimYaw=yaw+Mathf.DeltaAngle(yaw,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        aimPitch=Mathf.Min(65,Mathf.Asin(-delta.normalized.y)*Mathf.Rad2Deg);
        if(storyBeat==4)Phone("보호자 설정","보호자 설정이 갱신되었습니다.");
    }
    void RevisedShot(){
        int b=storyBeat;
        void Look(float horizontal,float vertical){aimYaw=yaw+Mathf.DeltaAngle(yaw,horizontal);aimPitch=vertical;}
        switch(storyStage){
            case StoryStage.School:
                if(b==1)Look(2,32);
                if(b==2)Look(19,3);
                if(b==3)Look(47,2);
                if(b==8)Look(31,33);
                if(b==9)Look(44,1);
                break;
            case StoryStage.CarRide:
                if(b==0)Look(-32,31);
                if(b==1)Look(-81,2);
                if(b==10)Phone("민재","네 자리 비워 둘게.  ·  은하분식  5:30");
                break;
            case StoryStage.WalkTalk:
                if(b==1)Phone("민재","봉투 애들한테 들키지 마 ㅋㅋ 다 모이면 뜯을 거야.");
                if(b==2)Phone("엄마","통화 중");
                break;
            case StoryStage.Briefing:
                if(b==2)Phone("민재","야, 너 나랑 얘기하기 싫다고 했어? 아까는 아무 말도 안 했잖아.");
                if(b==4)Phone("도윤","엄마, 생일에 못 간다는 건 내가 말하려고 했어.  ·  읽음");
                if(b==5)Phone("엄마","수업 끝나고 차에서 얘기해.");
                break;
            case StoryStage.DeskTalk:
                if(b==3||b==7)Look(-5,44);
                if(b==4||b==8||b==9)Look(0,3);
                break;
            case StoryStage.PhoneLeave:
                if(b==0)Phone("엄마","수신 전화");
                if(b==1)Phone("위치 공유","보호자에게 현재 위치를 전송했습니다.");
                break;
            case StoryStage.Reunion:
                if(b==0)Look(90,15);
                if(b==2)Look(90,1);
                if(b==7||b==10)Look(62,0);
                if(b==8){mother.Show(true);mother.Pose(new Vector3(143.4f,.03f,-3.68f),Vector3.forward,0);Look(159,0);}
                if(b==9)Look(90,0);
                break;
            case StoryStage.UncleEnding:
                storySet.SetUncle(b>=6,new Vector3(143.94f,.03f,1.87f));
                mother.Show(b>=4);
                mother.Pose(new Vector3(145.59f,.03f,.99f),Vector3.forward,0);
                minjae.Show(true);
                if(b==0)Look(37,27);
                if(b==2)Look(36,1);
                if(b==4)Look(156,0);
                if(b==6)Look(266,1);
                if(b==10)Look(253,14);
                break;
            case StoryStage.TalkEnding:
                mother.Sit(true);
                mother.Pose(new Vector3(142.35f,.016f,.76f),new Vector3(-.4f,0,1),0);
                if(b==0){Look(90,19);Phone("민재가 보낸 문자","봉투 애들한테 들키지 마 ㅋㅋ 다 모이면 뜯을 거야.");}
                if(b==1||b==8)Look(127,0);
                if(b==7)Look(105,20);
                break;
            case StoryStage.Pencil:
                if(b==0||b==3)Look(-29,31);
                if(b==1||b==4)Look(-60,1);
                break;
            case StoryStage.AfterClass:
                if(b==2){
                    storySet.Show("home");minjae.Show(false);
                    Go(Zone.AcademyHall,StorySet.HomeStart+new Vector3(-1.32f,0,2.08f),-35);
                    mother.Pose(new Vector3(1246.88f,0,1.04f),Vector3.right,0);mother.Show(true);
                }
                break;
        }
    }
}
}