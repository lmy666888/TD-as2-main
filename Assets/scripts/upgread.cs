using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI; 

public class upgread : MonoBehaviour
{
    // Upgrade UI controller (show/hide and button actions)
    private Animator animator;
    public Button up; 
    public Button des; 
    private bool isShowing = false; // Current visibility state
    public bool IsShowing => isShowing; // Exposed read-only state

    private void Start(){
       
        animator = GetComponent<Animator>();
    }
    private void Update(){
       
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isShowing)
            {
                hide();
            }
            else
            {
              
                show(Vector3.zero);
            }
        }
    }
   public void show(Vector3 position){
    transform.position = position;

    animator.SetBool("isshow", true);
    isShowing = true; 

   }
   public void hide(){
    animator.SetBool("isshow", false);
    isShowing = false; 
   }
   public void upclick(){
    // Relay upgrade click to build manager
    build.Instance.upgradeclick();

   }
   public void desclick(){
    // Relay demolish click to build manager
    build.Instance.desclick();

   }

  
   public void refreshupgrade(turret currentTurret, Turdata data)
   {
       if (up == null)
       {
           return;
       }
      
       if (currentTurret == null || data == null)
       {
           up.interactable = false;
           return;
       }

      
       bool isMax = false;
       if (currentTurret.level >= 3)
       {
           isMax = true;
       }

       // Disable upgrade when at max level
       up.interactable = !isMax;
   }
}
