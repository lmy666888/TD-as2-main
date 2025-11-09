using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class turret : MonoBehaviour
{
    // Turret that tracks enemies in range and fires shells
    public int level = 1; // Upgrade level (1-3)
    public List<GameObject> enemies = new List<GameObject>(); // Tracked enemies in range
    public float attackrate = 1f; 
    public float nextattacktime = 0f; 
    public GameObject shellprefab; 
    public Transform shellpos; 
    public Transform ro; 

    private void Start(){
        ro = transform.Find("Ro");
    }

    private void Update()
    {
        
        CleanUpDestroyedEnemies();
        
                if(enemies.Count>0){
                    if(Time.time>=nextattacktime){
                        nextattacktime = Time.time + attackrate;
                        // Fire at the first enemy in list
                        GameObject shell = Instantiate(shellprefab, shellpos.position, shellpos.rotation);
                        shell.GetComponent<shell>().target = enemies[0].transform;
                        
                    }
                }
                Direction();
            }
    private void Direction(){
        GameObject tar = null;
        if(enemies.Count>0){
            tar = enemies[0];
            if(tar==null){
                return;
            }
            // Aim rotating part towards target
            Vector3 direction = (tar.transform.position - transform.position).normalized;
            ro.rotation = Quaternion.LookRotation(direction);
        }
    }
    
    private void CleanUpDestroyedEnemies()
    {
       // Remove null entries from tracked enemies
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        enter(other);
    }
    
  
    private void OnTriggerExit(Collider other)
    {
        exit(other);
    }
    
    private void enter(Collider target)
    {
        // Add enemies entering the turret range
        if(target.tag=="enemy"){
            enemies.Add(target.gameObject);
        }
    }
    
    private void exit(Collider target)
    {
        // Remove enemies leaving the turret range
        if(target.tag=="enemy"){
            enemies.Remove(target.gameObject);
        }
    }
}
