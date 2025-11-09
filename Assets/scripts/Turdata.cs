using UnityEngine;
[System.Serializable]
public class Turdata 
{
 // Defines turret prefabs, build cost, and upgrade data
 public GameObject turPrefab; 
 public int cost; 
 public GameObject UpPrefab1; 
 public int costUp1; 
 public GameObject UpPrefab2; 
 public int costUp2; 
 public TurType type; // Turret type identifier
}
public enum TurType
{
    turret1,
    turret2,
   turret3,
   turret4
}