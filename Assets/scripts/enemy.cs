using UnityEngine;
using UnityEngine.UI;

public class enemy : MonoBehaviour, IDamageable
{
    
    private int point = 0;
    private Vector3 target = Vector3.zero;
    public float speed = 4;
    public float heightOffset = 0f;
    public float maxHealth = 100f; 
    private float currentHealth;
    public Slider flood;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize health and first waypoint target
        currentHealth = maxHealth; 
        Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
        target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
        // Cache health bar slider with robust lookup
        Slider slider = GetComponentInChildren<Slider>();
        if (slider == null)
        {
            Transform canvas = transform.Find("Canvas");
            if (canvas != null)
            {
                var floodObj = canvas.Find("flood");
                if (floodObj != null)
                {
                    slider = floodObj.GetComponent<Slider>();
                }
            }
        }
        flood = slider;
        if (flood != null)
        {
            flood.minValue = 0f;
            flood.maxValue = 1f;
            flood.value = Mathf.Clamp01(currentHealth / maxHealth);
        }
        else
        {
            Debug.LogWarning($"Slider not found for enemy '{name}'. Ensure a child Slider exists or Canvas/flood path is correct.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (point < wayroad.instance.GetWaypointCount())
        {
            // Move towards current waypoint target
            transform.Translate((target - transform.position).normalized * speed * Time.deltaTime, Space.World);
            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                point++;
                if (point < wayroad.instance.GetWaypointCount())
                {
                    Vector3 waypointPos = wayroad.instance.GetWaypointPosition(point);
                    target = new Vector3(waypointPos.x, waypointPos.y + heightOffset, waypointPos.z);
                }
                else
                {
         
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
            }
        }
    }
    
   
    public void TakeDamage(float damage)
    {
        // Apply damage and update health bar
        currentHealth -= damage;
        if (flood != null)
        {
            flood.value = Mathf.Clamp01(currentHealth / maxHealth);
        }
        else
        {
            Debug.LogWarning($"Enemy '{name}' took damage but Slider is null. Attach a Slider to display HP.");
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    
    private void Die()
    {
        // Grant kill reward and cleanup
        if(build.Instance != null){
            build.Instance.add(build.Instance.killReward);
        }
        Spawner.instance.deleteenmy(); 
        Destroy(gameObject); 
    }
}
