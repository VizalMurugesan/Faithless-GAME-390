using System.Collections;
using UnityEngine;

public class DollEnemyOLD : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float moveSpeed = 3.5f;
    
    [Header("Combat")]
    [SerializeField] private float attackDamage = 3f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    
    [Header("Split Mechanic")]
    [SerializeField] private GameObject dollTorsoPrefab;
    [SerializeField] private GameObject dollLegsPrefab;
    [SerializeField] [Range(0f, 1f)] private float splitChance = 0.33f;
    [SerializeField] private float splitDistance = 2f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum DollState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private DollState currentState = DollState.Idle;
    private GameObject targetPlayer;
    private Rigidbody2D rb;
    private HealthSystem healthSystem;
    private bool canAttack = true;
    private bool isBeingKnockedBack = false;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        
        if (healthSystem != null)
        {
            healthSystem.OnDeath.AddListener(OnDeath);
        }
    }
    
    void Update()
    {
        if (isBeingKnockedBack) return;
        
        switch (currentState)
        {
            case DollState.Idle:
                HandleIdleState();
                break;
            case DollState.Chasing:
                HandleChasingState();
                break;  
            case DollState.Attacking:
                break;
        }
    }
    
    void FixedUpdate()
    {
        if (currentState == DollState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            MoveTowardPlayer();
        }
        else if (!isBeingKnockedBack && currentState != DollState.Chasing)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    private void HandleIdleState()
    {
        Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            targetPlayer = detectedPlayers[0].gameObject;
            currentState = DollState.Chasing;
        }
    }
    
    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = DollState.Idle;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        if (distanceToPlayer <= attackRange && canAttack)
        {
            currentState = DollState.Attacking;
            StartCoroutine(PerformAttack());
        }
        else if (distanceToPlayer > detectionRange)
        {
            targetPlayer = null;
            currentState = DollState.Idle;
        }
    }
    
    private void MoveTowardPlayer()
    {
        if (targetPlayer == null) return;
        
        Vector2 direction = (targetPlayer.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }
    
    private IEnumerator PerformAttack()
    {
        canAttack = false;
        
        if (targetPlayer != null)
        {
            HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log($"{gameObject.name} dealt {attackDamage} damage to {targetPlayer.name}");
            }
        }
        
        yield return new WaitForSeconds(attackCooldown);
        
        canAttack = true;
        
        if (targetPlayer != null)
        {
            currentState = DollState.Chasing;
        }
        else
        {
            currentState = DollState.Idle;
        }
    }
    
    //Handles splitting chance
    private void OnDeath()
    {
        Debug.Log($"{gameObject.name} died!");
        
        float roll = Random.value;
        
        if (roll <= splitChance)
        {
            Debug.Log($"{gameObject.name} is splitting! (rolled {roll:F2} <= {splitChance:F2})");
            SpawnParts();
        }
        else
        {
            Debug.Log($"{gameObject.name} did not split (rolled {roll:F2} > {splitChance:F2})");
        }
    }
    
    private void SpawnParts()
    {
        if (dollTorsoPrefab == null || dollLegsPrefab == null)
        {
            Debug.LogWarning($"{gameObject.name} cannot split, prefabs not assigned!");
            return;
        }
        
        Vector2 leftPos = (Vector2)transform.position + Vector2.left * splitDistance;
        Vector2 rightPos = (Vector2)transform.position + Vector2.right * splitDistance;
        
        GameObject torso = Instantiate(dollTorsoPrefab, leftPos, Quaternion.identity);
        Debug.Log($"Spawned {torso.name} at {leftPos}");
        
        GameObject legs = Instantiate(dollLegsPrefab, rightPos, Quaternion.identity);
        Debug.Log($"Spawned {legs.name} at {rightPos}");
    }
    
    //Called by external knockback effects
    public void OnKnockbackStart()
    {
        isBeingKnockedBack = true;

        if (currentState == DollState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = DollState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    //Called when knockback ends
    public void OnKnockbackEnd()
    {
        isBeingKnockedBack = false;
        
        if (targetPlayer != null)
        {
            currentState = DollState.Chasing;
        }
        else
        {
            currentState = DollState.Idle;
        }
        
        Debug.Log($"{gameObject.name} knockback ended!");
    }
    
    void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.RemoveListener(OnDeath);
        }
    }
    
    //Editor debug visualization
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.left * splitDistance, 0.3f);
        Gizmos.DrawWireSphere(transform.position + Vector3.right * splitDistance, 0.3f);
    }
}

