using System.Collections;
using UnityEngine;

public class DollTorso : EnemyBase
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Combat")]
    [SerializeField] private float freezeDuration = 5f;
    [SerializeField] private float attackRange = 1.5f;
    
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum TorsoState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private TorsoState currentState = TorsoState.Idle;
    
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
        
        if (targetPlayer != null)
        {
            PlayerMovement playerMovement = targetPlayer.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.ActivateFreeze(freezeDuration);
                Debug.Log($"{gameObject.name} froze {targetPlayer.name} for {freezeDuration} seconds!");
            }
        }
        
        float finalCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        yield return new WaitForSeconds(finalCooldown);
        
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
    
    protected override void OnEnemyDeath()
    {
        base.OnEnemyDeath();
        Debug.Log($"{gameObject.name} died!");
    }
    
    protected override void OnKnockbackStart()
    {
        base.OnKnockbackStart();
        
        isBeingKnockedBack = true;
        
        if (currentState == TorsoState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = TorsoState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    protected override void OnKnockbackEnd()
    {
        base.OnKnockbackEnd();
        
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

