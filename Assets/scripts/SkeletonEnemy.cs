using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SkeletonEnemy : MonoBehaviour, IDamageable
{

    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 2f;           
    public float heightOffset = 1.5f;  

    public float maxHealth = 150f;
    private float currentHealth;
    public Slider flood;           

    private Animator anim;

    private bool isDead = false;
    private bool isMoving = true;

    private static readonly string SpeedParam = "Speed";
    private static readonly string IsDeadParam = "IsDead";
    private static readonly string HitParam = "Hit";

    void Start()
    {

        anim = GetComponentInChildren<Animator>();
        EnsureCorrectHeight();

        currentHealth = maxHealth;
        if (wayroad.instance != null)
        {
            Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
            target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
        }

        SetupHealthBar();
    }

    void Update()
    {
        if (isDead || wayroad.instance == null) return;

        if (anim != null)
        {
            anim.SetFloat(SpeedParam, isMoving ? 1f : 0f);
        }

        if (point < wayroad.instance.GetWaypointCount() && isMoving)
        {
            MoveAlongPath();
        }
    }

    private void EnsureCorrectHeight()
    {
        
        float targetHeight = 1.5f;
        transform.position = new Vector3(transform.position.x, targetHeight, transform.position.z);
    }

    private void SetupHealthBar()
    {
        
        flood = GetComponentInChildren<Slider>();
        if (flood == null)
        {
            Transform canvas = transform.Find("Canvas");
            if (canvas != null)
            {
                flood = canvas.Find("Slider")?.GetComponent<Slider>();
            }
        }

        if (flood != null)
        {
            
            flood.minValue = 0f;
            flood.maxValue = 0.9f;
            flood.value = 0.9f; 
        }
    }

    private void MoveAlongPath()
    {
      
        Vector3 moveDirection = (target - transform.position).normalized;
        float distanceToMove = speed * Time.deltaTime;

        transform.Translate(moveDirection * distanceToMove, Space.World);

        if (moveDirection != Vector3.zero)
        {
            Vector3 lookDirection = new Vector3(moveDirection.x, 0, moveDirection.z);
            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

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
                ReachDestination();
            }
        }
    }

    private void ReachDestination()
    {
        // Stop and remove when reaching the end
        isMoving = false;
      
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

        // Play hit reaction
        if (anim != null)
        {
            anim.SetTrigger(HitParam);
        }

        // Apply damage and update HP bar
        currentHealth -= damage;
        if (flood != null)
        {
            float healthRatio = currentHealth / maxHealth;
            flood.value = healthRatio * 0.9f;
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
            anim.SetBool(IsDeadParam, true);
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