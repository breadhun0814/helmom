using UnityEngine;
using static Sightline.Chapter2;

namespace Sightline
{
    internal sealed class PursuitRoutes
    {
        // Corners around the shop, both chase lanes, and the two ends of the stairs.
        readonly Vector3[] corners = {
            Point(-7.5f,-8.8f), Point(-8,-5.35f), Point(-5.3f,-3.6f), Point(-3.6f,-2f),
            Point(-3.65f,2.55f), Point(-5.5f,4.1f), Point(-6,7.8f), Point(-4.35f,11.4f),
            Point(-4.6f,14.6f), Point(0,16.55f), Point(4,15.25f), Point(4,10.9f),
            Point(4,4.53f), Point(3.45f,2.55f), Point(3.45f,-2.1f), Point(0,3.87f),
            Point(-6,-6.6f), Point(3.7f,13.5f), Point(0,21.1f), Point(-3.1f,26.4f),
            Point(3.2f,26.85f), Point(7.1f,28.9f), Point(-7.1f,28.8f), Point(-4.55f,32.5f),
            Point(.13f,32.2f), Point(5.4f,34.2f), Point(-3.9f,37.9f), Point(1.05f,38.8f),
            Point(0,43.4f), Point(0,46.2f), Point(6.9f,41.8f), Point(-7.7f,40.8f),
            Point(-20.6f,24f), Point(-20.9f,31f), Point(-21.1f,39f), Point(-19.5f,44.7f),
            Point(20.6f,23.6f), Point(20.8f,33.2f), Point(21.0f,40f), Point(20f,45.6f),
            Point(0,49), Point(0,56), Point(0,64), Point(0,72), Point(0,80), Point(0,88),
            Point(0,96), Point(0,104), Point(0,112), Point(0,119),
            Point(-7,50), Point(-14,50), Point(-21,50), Point(-25,56), Point(-25,64),
            Point(-25,72), Point(-25,80), Point(-25,88), Point(-25,96), Point(-25,104), Point(-25,112),
            Point(7,50), Point(14,50), Point(21,50), Point(25,56), Point(25,64),
            Point(25,72), Point(25,80), Point(25,88), Point(25,96), Point(25,104), Point(25,112),
            Point(-8,72), Point(-16,72), Point(8,88), Point(16,88), Point(-8,112), Point(-16,112), Point(8,112), Point(16,112),
            // Both sides of the estate wall connect through the pedestrian gates or the north exit.
            Point(-23.45f,45.98f),Point(-16,45.98f),Point(-8,45.98f),Point(0,45.98f),
            Point(8,45.98f),Point(16,45.98f),Point(23.45f,45.98f),
            Point(-23.45f,38),Point(-23.45f,29),Point(-26.65f,29),Point(-26.65f,37),Point(-26.65f,45),Point(-26.65f,50),
            Point(23.45f,38),Point(23.45f,29),Point(26.65f,29),Point(26.65f,37),Point(26.65f,45),Point(26.65f,50),
            Point(0,23.6f),Point(8.65f,26),Point(8.65f,34),Point(8.65f,43.5f),
            Point(-8.85f,26),Point(-8.85f,34),Point(-8.85f,41),Point(0,34.5f),Point(0,44.1f)
        };
        readonly float[,] links;
        readonly float[] length;
        readonly bool[] visited;
        readonly int[] first;
        readonly float[] finish;
        float bodyRadius=.29f,bodyHeight=1.62f;
        int bodyStage=-1;
        internal void BodySize(int stage){
            if(bodyStage==stage)return;
            bodyStage=stage;recovery=null;stalled=0;recentPositions.Clear();
            bodyRadius=stage>=4?.86f:.29f*(1+Mathf.Clamp01(stage/5f)*.3f);bodyHeight=stage>=4?4.86f:1.62f*(1+Mathf.Clamp01(stage/5f)*.2f);}
        System.Collections.Generic.List<Vector3> recovery;int recoveryIndex,stalled;Vector3 observed,observedGoal,recoveryGoal;
        readonly System.Collections.Generic.Queue<Vector3> recentPositions=new System.Collections.Generic.Queue<Vector3>();

        internal PursuitRoutes()
        {
            int count = corners.Length;
            links = new float[count,count];
            length = new float[count];
            visited = new bool[count];
            first = new int[count];
            finish = new float[count];
            for (int i = 0; i < count; i++)
            for (int j = i+1; j < count; j++)
            {
                float d = FlatDistance(corners[i],corners[j]);
                if (d <= 9.5f && Clear(corners[i],corners[j]))
                    links[i,j] = links[j,i] = d;
            }
        }

        // Advance immediately on arrival. Back off if the planner has no usable waypoint.
        bool waiting;
        internal void Guide(Vector3 start,Vector3 goal,ref Vector3 step,ref float timer,float dt){
            timer-=dt;
            if(timer>0&&!waiting&&FlatDistance(goal,step)<1.5f&&FlatDistance(start,goal)<16&&
                Mathf.Abs(goal.y-start.y)<.24f&&WalkGrid.Link(start,goal,bodyRadius,bodyHeight))step=goal;
            if(timer>0&&(waiting||FlatDistance(start,step)>.039f||FlatDistance(start,goal)<.28f))return;
            step=Next(start,goal);
            waiting=FlatDistance(start,step)<.04f;
            timer=waiting?.16f:.25f;
        }
        internal Vector3 Next(Vector3 start, Vector3 goal)
        {
            if (Clear(start,goal)){recovery=null;stalled=0;recentPositions.Clear();observed=start;observedGoal=goal;return goal;}
            if(FlatDistance(goal,observedGoal)>1)recentPositions.Clear();
            bool cycling=false;if(recentPositions.Count>=8)cycling=FlatDistance(start,recentPositions.Dequeue())<.6f;recentPositions.Enqueue(start);
            stalled=FlatDistance(start,observed)<.16f&&FlatDistance(goal,observedGoal)<1&&FlatDistance(start,goal)>1?stalled+1:0;observed=start;observedGoal=goal;
            if(recovery!=null&&FlatDistance(goal,recoveryGoal)>1)recovery=null;
            if(stalled>=2||cycling){recovery=WalkGrid.Find(start,goal,7000,bodyRadius,bodyHeight);recoveryGoal=goal;recoveryIndex=0;stalled=0;recentPositions.Clear();}
            if(recovery!=null){
                while(recoveryIndex<recovery.Count&&FlatDistance(start,recovery[recoveryIndex])<.04f)recoveryIndex++;
                for(int j=Mathf.Min(recoveryIndex+5,recovery.Count-1);j>=recoveryIndex;j--)
                    if(Clear(start,recovery[j])){recoveryIndex=j;return recovery[j];}
                recovery=null;
            }

            int count = corners.Length;
            int bestFirst = -1;
            float best = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                visited[i] = false;
                float approach = FlatDistance(start,corners[i]);
                first[i] = approach<.04f?-1:i;
                length[i] = approach <= 9f && Clear(start,corners[i]) ? approach : float.PositiveInfinity;
                float ending = FlatDistance(corners[i],goal);
                finish[i] = ending <= 10f && Clear(corners[i],goal) ? ending : float.PositiveInfinity;
            }

            for (int visit = 0; visit < count; visit++)
            {
                int current = -1;
                float distance = best;
                for (int i = 0; i < count; i++)
                {
                    if (visited[i] || length[i] >= distance) continue;
                    current = i;
                    distance = length[i];
                }
                if (current < 0) break;
                visited[current] = true;
                float complete = distance + finish[current];
                if (complete < best)
                {
                    best = complete;
                    bestFirst = first[current]<0?-2:first[current];
                }
                for (int i = 0; i < count; i++)
                {
                    float edge = links[current,i];
                    if (edge <= 0 || visited[i] || distance + edge >= length[i]) continue;
                    length[i] = distance + edge;
                    first[i] = first[current]<0?i:first[current];
                }
            }
            if (bestFirst == -2) return goal;
            if (bestFirst >= 0) return corners[bestFirst];

            float nearest = FlatDistance(start,goal);
            int fallback = -1;
            for (int i = 0; i < count; i++)
            {
                float remaining = FlatDistance(corners[i],goal);
                if (remaining + .15f >= nearest || FlatDistance(start,corners[i]) < .28f || FlatDistance(start,corners[i]) > 12f ||
                    !Clear(start,corners[i])) continue;
                fallback = i;
                nearest = remaining;
            }
            return fallback >= 0 ? corners[fallback] : Point(start.x,start.z);
        }

        bool Clear(Vector3 a, Vector3 b)
        {
            a.y = b.y = 0;
            int count = Mathf.Max(1,Mathf.CeilToInt(FlatDistance(a,b)/.45f));
            float lastY = Floor(a);
            Vector3 last = a + Vector3.up*lastY;
            for (int i = 1; i <= count; i++)
            {
                Vector3 next = Vector3.Lerp(a,b,(float)i/count);
                float ground = Floor(next);
                if (Mathf.Abs(ground-lastY) > .34f) return false;
                next.y = ground;
                if(Physics.CheckCapsule(next+Vector3.up*(bodyRadius+.02f),next+Vector3.up*(bodyHeight-bodyRadius),bodyRadius,1<<District.ObstacleLayer,QueryTriggerInteraction.Ignore))return false;
                Vector3 travel = next-last;
                if (travel.sqrMagnitude > .0001f &&
                    Physics.CapsuleCast(last+Vector3.up*(bodyRadius+.02f),last+Vector3.up*(bodyHeight-bodyRadius),bodyRadius,travel.normalized,out _,travel.magnitude,
                    1 << District.ObstacleLayer,QueryTriggerInteraction.Ignore))
                    return false;
                last = next;
                lastY = ground;
            }
            return true;
        }

        static float Floor(Vector3 p)
        {
            return Physics.Raycast(p + Vector3.up*4f,Vector3.down,out var hit,9f,1<<9)
                ? hit.point.y : -10f;
        }
    }
}
