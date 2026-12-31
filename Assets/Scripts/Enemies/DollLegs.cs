using System.Collections;
using UnityEngine;

public class DollLegs : EnemyBase
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Combat")]
    [SerializeField] private float attackDamage = 2f;
    [SerializeField] private float attackRange = 1.5f;
    
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum LegsState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private LegsState currentState = LegsState.Idle;
   
    private bool isBeingKnockedBack = false;
    
    protected override void Awake()
    {
        base.Awake();
        detectionRange = 5f;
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
    
    protected override void Update()
    {
        base.Update();
        
        if (!CanAct() || isBeingKnockedBack) return;
        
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
            //targetPlayer = null;
            currentState = LegsState.Idle;
        }
    }
    
    /**private void MoveTowardPlayer()
    {
        if (targetPlayer == null) return;
        
        float finalSpeed = ApplyMoveSpeedMultiplier(moveSpeed);
        Vector2 direction = (targetPlayer.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * finalSpeed;
    }**/
    
    private IEnumerator PerformAttack()
    {
        canAttack = false;
        
        TriggerAttackSlash();
        
        float finalDamage = ApplyDamageMultiplier(attackDamage);
        
        if (targetPlayer != null)
        {
            HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(finalDamage);
                Debug.Log($"{gameObject.name} dealt {finalDamage} damage to {targetPlayer.name}");
            }
        }
        
        float finalCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        yield return new WaitForSeconds(finalCooldown);
        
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
    
    protected override void OnEnemyDeath()
    {
        base.OnEnemyDeath();
        Debug.Log($"{gameObject.name} died!");
    }
    
    protected override void OnKnockbackStart()
    {
        base.OnKnockbackStart();
        
        isBeingKnockedBack = true;
        
        if (currentState == LegsState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = LegsState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    protected override void OnKnockbackEnd()
    {
        base.OnKnockbackEnd();
        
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

