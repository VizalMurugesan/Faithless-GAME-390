using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DisarmingLoveMiracle : MiracleBase
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 4.5f;
    [SerializeField] private float detectionDuration = 1.5f;
    
    [Header("Mark Settings")]
    [SerializeField] private float markDuration = 30f;
    [SerializeField] private float damageMultiplier = 2f;
    
    [Header("Visual Settings")]
    [SerializeField] private Color markColor = new Color(1f, 0.3f, 0.3f, 0.6f);
    [SerializeField] private float markLightIntensity = 0.5f;
    
    [Header("References")]
    [SerializeField] private LayerMask enemyLayer;
    
    private List<EnemyMarker> activeMarkers = new List<EnemyMarker>();
    private bool isDetecting = false;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Disarming Love";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = "Marks enemies to take double damage for 30 seconds.";
        }
    }
    

    //Override Activate to control cooldown timing
    public override void Activate(GameObject player)
    {
        if (!CanActivate())
        {
            Debug.Log($"Cannot activate {miracleName}: {GetBlockReason()}");
            return;
        }
        
        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<HealthSystem>();
        }
        
        if (playerHealth == null)
        {
            Debug.LogError($"{miracleName}: Cannot find HealthSystem!");
            return;
        }
        
        //Drain HP
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        //Apply miracle specific effect
        ApplyEffect(player);
    }
    
    //Starts detection and marking of enemies
    protected override void ApplyEffect(GameObject player)
    {
        StartCoroutine(DetectAndMarkEnemies(player.transform.position));
    }
    
    //Detect enemies within radius for a short duration, then marks them
    private IEnumerator DetectAndMarkEnemies(Vector3 centerPosition)
    {
        isDetecting = true;
        
        Debug.Log($"Disarming Love detection active for {detectionDuration}s...");
        
        //Wait for detection duration
        yield return new WaitForSeconds(detectionDuration);
        
        isDetecting = false;
        
        //Store all enemies in radius
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(centerPosition, detectionRadius, enemyLayer);
        
        int markedCount = 0;
        
        foreach (var enemyCollider in hitEnemies)
        {
            HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                //Check if enemy is already marked
                EnemyMarker existingMarker = enemyCollider.GetComponent<EnemyMarker>();
                if (existingMarker != null)
                {
                    Debug.Log($"{enemyCollider.name} already marked!");
                    continue;
                }
                
                //Mark the enemy
                MarkEnemy(enemyCollider.gameObject);
                markedCount++;
            }
        }
        
        //Starts cooldown after enemies marks expire
        if (markedCount > 0)
        {
            Debug.Log($"Disarming Love marked {markedCount} enemies!");
            StartCoroutine(WaitForMarksToExpire());
        }
        else
        {
            Debug.Log("Disarming Love: No enemies marked. Starting cooldown...");
            StartCooldown();
        }
    }
    
    //Mark an enemy to take increased damage
    //Initialize from EnemyMarker script
    private void MarkEnemy(GameObject enemy)
    {
        EnemyMarker marker = enemy.AddComponent<EnemyMarker>();
        marker.Initialize(markDuration, damageMultiplier, markColor, markLightIntensity);
        
        activeMarkers.Add(marker);
        
        Debug.Log($"Marked {enemy.name} for {markDuration}s!");
    }
    
    //Wait for all marks to expire before starting cooldown
    private IEnumerator WaitForMarksToExpire()
    {
        yield return new WaitForSeconds(markDuration);

        activeMarkers.RemoveAll(marker => marker == null);
        
        Debug.Log("All marks expired! Starting cooldown...");
        StartCooldown();
    }
    
    //Override CanActivate
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;

        if (isDetecting) return false;
        
        return true;
    }
    
    //Override GetBlockReason
    public override string GetBlockReason()
    {
        if (isDetecting) return "Currently detecting enemies";
        return base.GetBlockReason();
    }
    
    //Override Drop, removes all active marks
    public override void Drop(Vector2 position)
    {
        foreach (var marker in activeMarkers)
        {
            if (marker != null)
            {
                marker.ForceRemove();
            }
        }
        
        activeMarkers.Clear();
        
        base.Drop(position);
    }
    
    //Get number of enemies currently marked for UI purposes
    public int GetMarkedEnemyCount()
    {
        activeMarkers.RemoveAll(marker => marker == null);
        return activeMarkers.Count;
    }
    
    //Get remaining duration of longest active mark for UI purposes
    public float GetLongestMarkDuration()
    {
        float longest = 0f;
        
        foreach (var marker in activeMarkers)
        {
            if (marker != null && marker.IsActive())
            {
                float duration = marker.GetRemainingDuration();
                if (duration > longest)
                {
                    longest = duration;
                }
            }
        }
        
        return longest;
    }

    //Debug for editor
    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f); // Red semi-transparent
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}


