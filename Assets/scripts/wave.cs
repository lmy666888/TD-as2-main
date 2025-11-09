using UnityEngine;
using System;

[System.Serializable]
public class Wave  {
    // Single wave configuration: prefab, count, and spawn rate
    public GameObject enemyPrefab; 
    public int count; 
    public float rate; // Delay between spawns (seconds)
}
