using System.Collections;
using UnityEngine;

public class DollLegsOLD : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Combat")]
    [SerializeField] private float attackDamage = 2f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum LegsState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private LegsState currentState = LegsState.Idle;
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
    
    void Start()
    {
        StartCoroutine(SpawnGracePeriod());
    }
    
    private IEnumerator SpawnGracePeriod()
    {
        canAttack = false;
        yield return new WaitForSeconds(1.5f);
        canAttack = true;
    }
    
    void Update()
    {
        if (isBeingKnockedBack) return;
        
        switch (currentState)
        {
            case LegsState.Idle:
                HandleIdleState();
                break;
            case LegsState.Chasing:
                HandleChasingState();
                break;
            case LegsState.Attacking:
                break;
        }
    }
    
    void FixedUpdate()
    {
        if (currentState == LegsState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            MoveTowardPlayer();
        }
        else if (!isBeingKnockedBack && currentState != LegsState.Chasing)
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
            currentState = LegsState.Chasing;
        }
    }
    
    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = LegsState.Idle;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        if (distanceToPlayer <= attackRange && canAttack)
        {
            currentState = LegsState.Attacking;
            StartCoroutine(PerformAttack());
        }
        else if (distanceToPlayer > detectionRange)
        {
            targetPlayer = null;
            currentState = LegsState.Idle;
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
            currentState = LegsState.Chasing;
        }
        else
        {
            currentState = LegsState.Idle;
        }
    }
    
    private void OnDeath()
    {
        Debug.Log($"{gameObject.name} died!");
    }
    
    //Called by external knockback effects
    public void OnKnockbackStart()
    {
        isBeingKnockedBack = true;
        
        if (currentState == LegsState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = LegsState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    //Called when knockback ends
    public void OnKnockbackEnd()
    {
        isBeingKnockedBack = false;
        
        if (targetPlayer != null)
        {
            currentState = LegsState.Chasing;
        }
        else
        {
            currentState = LegsState.Idle;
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
    }
}

