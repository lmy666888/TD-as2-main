using UnityEngine;
using UnityEngine.UI;
using System.Collections;


public class Mummy_Mon : MonoBehaviour, IDamageable
{
   
    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 3.5f;
    public float heightOffset = 0f;

    public float maxHealth = 100f;
    private float currentHealth;
    public Slider flood;

    private Animator anim;
    [SerializeField] private string moveStateName = "Move";
    [SerializeField] private string idleStateName = "Idle";
    [SerializeField] private string hitStateName = "Hit";
    [SerializeField] private string dieStateName = "Die";

    private bool isDead = false;
    private bool isMoving = true;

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

        if (anim != null && !string.IsNullOrEmpty(moveStateName))
        {
            anim.Play(moveStateName);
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
            flood.minValue = 0f;
            flood.maxValue = 1f;
            flood.value = Mathf.Clamp01(currentHealth / maxHealth);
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
        isMoving = false;
        if (anim != null && !string.IsNullOrEmpty(idleStateName))
        {
            anim.Play(idleStateName);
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

        if (anim != null && !string.IsNullOrEmpty(hitStateName))
        {
            anim.Play(hitStateName, 0, 0f);
        }

        currentHealth -= damage;
        if (flood != null)
        {
            flood.value = Mathf.Clamp01(currentHealth / maxHealth);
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

        if (anim != null && !string.IsNullOrEmpty(dieStateName))
        {
            anim.Play(dieStateName);
            StartCoroutine(DestroyAfterDeath());
        }
        else
        {
            ImmediateDestroy();
        }
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(1.2f);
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