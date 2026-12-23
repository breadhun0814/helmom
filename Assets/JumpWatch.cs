#if HELMOM_QA
using UnityEngine;
using System.Collections;
using System.Runtime.InteropServices;
namespace Sightline {
 public sealed partial class Chapter2 {
    bool jumpWatchAuto;
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Vector2Int point);
    IEnumerator JumpWatch(){
        ChangeStory(StoryStage.Confront);BeginFollowup(5);
        schoolGrace=300;PlaceFollowPlayer(FollowupWorld.P(0,0,-65),0);
        var end=new WaitForEndOfFrame();
        float limit=Time.realtimeSinceStartup+150;
        while(Time.realtimeSinceStartup<limit){
            yield return end;
            if(!Input.GetKeyDown(KeyCode.T))continue;
            jumpWatchAuto=true;
            var pos=player.transform.position;
            Debug.Log("JTEST auto="+jumpWatchAuto+" W="+Input.GetKeyDown(KeyCode.W)+" shift="+Input.GetKeyDown(KeyCode.LeftShift)+" space="+Input.GetKeyDown(KeyCode.Space)+" y="+pos.y+" vy="+fallSpeed);
            int count=0,unlocked=0,unbound=0,outside=0,off=0;float maxY=pos.y,speed=0;
            float t=Time.time;int presses=0;
            do{
                if(Input.GetKeyDown(KeyCode.Space)){presses++;speed=walkingVelocity.magnitude;Debug.Log("JUMP speed="+speed+" shift="+SprintKey+" W="+Input.GetKeyDown(KeyCode.W)+" time="+(Time.time-t)+" vy="+fallSpeed);}
                if(player.transform.position.z>FollowupWorld.P(0,0,-47).z)PlaceFollowPlayer(FollowupWorld.P(0,0,-65),0);
                if(!Application.isFocused)off++;
                if(Cursor.lockState!=CursorLockMode.Locked||Cursor.visible)unlocked++;
                if(!PlayCursor.Confined())unbound++;
                if(!GetCursorPos(out var pt)||!PlayCursor.InGame(pt.x,pt.y))outside++;
                maxY=Mathf.Max(maxY,player.transform.position.y);count++;
                yield return end;
            }while(Time.time-t<12f&&Time.realtimeSinceStartup<limit);
            Debug.Log("JTEST jumps="+presses+" frames="+count+" height="+(maxY-pos.y)+" sprintSpeed="+speed+" unlocked="+unlocked+" unbound="+unbound+" outside="+outside+" unfocused="+off);
            jumpWatchAuto=false;PlaceFollowPlayer(FollowupWorld.P(0,0,-61),0);
        }
        Application.Quit();
    }
 }
}
#endif