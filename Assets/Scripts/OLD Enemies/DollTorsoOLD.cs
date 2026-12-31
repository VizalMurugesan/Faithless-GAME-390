using System.Collections;
using UnityEngine;

public class DollTorsoOLD : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Combat")]
    [SerializeField] private float freezeDuration = 5f;
    [SerializeField] private float attackRange = 1.5f; //Increased to account for collider sizes
    [SerializeField] private float attackCooldown = 2f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum TorsoState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private TorsoState currentState = TorsoState.Idle;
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
        //Grace period after spawning to prevent instant freeze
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
            case TorsoState.Idle:
                HandleIdleState();
                break;
            case TorsoState.Chasing:
                HandleChasingState();
                break;
            case TorsoState.Attacking:
                break;
        }
    }
    
    void FixedUpdate()
    {
        if (currentState == TorsoState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            MoveTowardPlayer();
        }
        else if (!isBeingKnockedBack && currentState != TorsoState.Chasing)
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
            currentState = TorsoState.Chasing;
        }
    }
    
    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = TorsoState.Idle;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        if (distanceToPlayer <= attackRange && canAttack)
        {
            currentState = TorsoState.Attacking;
            StartCoroutine(PerformAttack());
        }
        else if (distanceToPlayer > detectionRange)
        {
            targetPlayer = null;
            currentState = TorsoState.Idle;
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
            PlayerMovement playerMovement = targetPlayer.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.ActivateFreeze(freezeDuration);
                Debug.Log($"{gameObject.name} froze {targetPlayer.name} for {freezeDuration} seconds!");
            }
        }
        
        yield return new WaitForSeconds(attackCooldown);
        
        canAttack = true;
        
        if (targetPlayer != null)
        {
            currentState = TorsoState.Chasing;
        }
        else
        {
            currentState = TorsoState.Idle;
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
        
        if (currentState == TorsoState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = TorsoState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    //Called when knockback ends
    public void OnKnockbackEnd()
    {
        isBeingKnockedBack = false;
        
        if (targetPlayer != null)
        {
            currentState = TorsoState.Chasing;
        }
        else
        {
            currentState = TorsoState.Idle;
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
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

