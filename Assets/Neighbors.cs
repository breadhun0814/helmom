using UnityEngine;
namespace Sightline
{
    public sealed partial class Chapter2
    {
        void PlaceNeighbors()
        {
            void Place(string role,int variant,float x,float z,float yaw)
            {
                var feet=new Vector3(x,-1.366f,z);
                if(Physics.CheckCapsule(feet+Vector3.up*.4f,feet+Vector3.up*1.5f,.37f,1<<District.ObstacleLayer)) return;
                var t=new GameObject("동네 주민 "+role).transform;
                t.SetPositionAndRotation(feet,Quaternion.Euler(0,yaw,0));
                var rig=new FigureRig(t,role,Color.gray,false,variant);
                rig.Pose(0,0,0,default);
                Debug.Log("Neighbor "+feet);
            }
            Place("목격한 아이",0,26.8f,42,65);
            Place("목격한 아이",1,27.9f,42.5f,-115);
            Place("건물 직원",11,-26.4f,50.43f,32);
            Place("건물 직원",17,-25.75f,51.335f,-148);
            Place("건물 직원",12,27.5f,68.8f,154);
            Place("건물 직원",14,-26.1f,76.8f,-68);
        }
    }
}
