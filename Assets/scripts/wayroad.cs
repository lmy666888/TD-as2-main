using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class wayroad : MonoBehaviour
{
   // Waypoint path manager (singleton)
   public static wayroad instance{get; private set;}
    private void Awake()
    {
       
       instance = this;
       Init();
    }
    [SerializeField] private List<Transform> waypoints; // Ordered path points
  
    void Init()
    {
        // Collect child transforms as waypoints (skip root)
        Transform[] transforms = transform.GetComponentsInChildren<Transform>();
        waypoints = new List<Transform>(transforms);
        waypoints.RemoveAt(0);
    }
    public int GetWaypointCount()
    {
        // Total number of waypoints
        return waypoints.Count;
    }
    public Vector3 GetWaypointPosition(int index)
    {
        // World position for waypoint at index
        return waypoints[index].position;
    }

}
