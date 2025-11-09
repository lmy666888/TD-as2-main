using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GhostEnemy : MonoBehaviour
{
    // waypoint
    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 3f;
    public float heightOffset = 0f;

    //health
    public float maxHealth = 100f;
    private float currentHealth;
    public Slider flood;

    // ani
    private Animator anim;

    // controll
    private bool isDead = false;
    private bool isMoving = true;

 
    private static readonly int RunAnimation = Animator.StringToHash("ghost_run");
    private static readonly int IdleAnimation = Animator.StringToHash("ghost_idle");
    private static readonly int SurprisedAnimation = Animator.StringToHash("ghost_surp");
    private static readonly int DieAnimation = Animator.StringToHash("ghost_diss");

    void Start()
    {
       
        anim = GetComponentInChildren<Animator>();

        
        currentHealth = maxHealth;

        
        if (wayroad.instance != null)
        {
            Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
            target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
        }

    
        SetupHealthBar();

        // run
        if (anim != null)
        {
            anim.Play(RunAnimation);
        }
    }

    void Update()
    {
        if (isDead || wayroad.instance == null) return;

        if (point < wayroad.instance.GetWaypointCount() && isMoving)
        {
            MoveAlongPath();
        }
    }

    private void SetupHealthBar()
    {
    
        flood = GetComponentInChildren<Slider>();
        if (flood == null)
        {
            Transform canvas = transform.Find("Canvas");
            if (canvas != null)
            {
                flood = canvas.Find("flood")?.GetComponent<Slider>();
            }
        }

        if (flood != null)
        {
            flood.value = currentHealth / maxHealth;
        }
    }

    private void MoveAlongPath()
    {
        // direction
        Vector3 moveDirection = (target - transform.position).normalized;
        float distanceToMove = speed * Time.deltaTime;

        // move
        transform.Translate(moveDirection * distanceToMove, Space.World);

        // freez Y
        if (moveDirection != Vector3.zero)
        {
            Vector3 lookDirection = new Vector3(moveDirection.x, 0, moveDirection.z);
            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        // waypoint?
        if (Vector3.Distance(transform.position, target) < 0.2f)
        {
            point++;
            if (point < wayroad.instance.GetWaypointCount())
            {
                Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
                target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
            }
            else
            {
                // arrive end
                ReachDestination();
            }
        }
    }

    private void ReachDestination()
    {
        isMoving = false;
        if (anim != null)
        {
            anim.Play(IdleAnimation);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnDefeat();
        }
        Destroy(gameObject);
        if (Spawner.instance != null)
        {
            Spawner.instance.deleteenmy();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        // hit
        if (anim != null)
        {
            anim.Play(SurprisedAnimation, 0, 0f);
        }

        // health
        currentHealth -= damage;
        if (flood != null)
        {
            flood.value = currentHealth / maxHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        isMoving = false;

        if (anim != null)
        {
            anim.Play(DieAnimation);
            StartCoroutine(DestroyAfterDeath());
        }
        else
        {
            
            ImmediateDestroy();
        }
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(1.5f);

        ImmediateDestroy();
    }

    private void ImmediateDestroy()
    {
      
        if (build.Instance != null)
        {
            build.Instance.add(build.Instance.killReward);
        }

    
        if (Spawner.instance != null)
        {
            Spawner.instance.deleteenmy();
        }

       
        Destroy(gameObject);
    }
}