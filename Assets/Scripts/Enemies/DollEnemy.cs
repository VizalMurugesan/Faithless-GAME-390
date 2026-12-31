using System.Collections;
using UnityEngine;

public class DollEnemy : EnemyBase
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    
    [Header("Combat")]
    [SerializeField] private float attackDamage = 3f;
    [SerializeField] private float attackRange = 1.5f;
    
    
    [Header("Split Mechanic")]
    [SerializeField] private GameObject dollTorsoPrefab;
    [SerializeField] private GameObject dollLegsPrefab;
    [SerializeField] [Range(0f, 1f)] private float splitChance = 0.33f;
    [SerializeField] private float splitDistance = 2f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    private enum DollState
    {
        Idle,
        Chasing,
        Attacking
    }
    
    private DollState currentState = DollState.Idle;
    
    private bool isBeingKnockedBack = false;
    
    protected override void Awake()
    {
        base.Awake();
        detectionRange = 5f;
    }

    public void Start()
    {
        attackCooldown = 1.5f;
    }

    public override void TakeDecision()
    {
        if (!CanAct() || isBeingKnockedBack) return;
        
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
        /**Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            targetPlayer = detectedPlayers[0].gameObject;
            currentState = DollState.Chasing;
        }**/
        if (isAggroed) { currentState = DollState.Chasing; }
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
            //targetPlayer = null;
            currentState = DollState.Idle;
        }
    }
    
    
    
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
            currentState = DollState.Chasing;
        }
        else
        {
            currentState = DollState.Idle;
        }
    }
    
    //Handles splitting chance
    protected override void OnEnemyDeath()
    {
        base.OnEnemyDeath();
        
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
        torso.layer = gameObject.layer;
        Debug.Log($"Spawned {torso.name} at {leftPos}");
        
        GameObject legs = Instantiate(dollLegsPrefab, rightPos, Quaternion.identity);
        legs.layer = gameObject.layer;
        Debug.Log($"Spawned {legs.name} at {rightPos}");
    }
    
    protected override void OnKnockbackStart()
    {
        base.OnKnockbackStart();
        
        isBeingKnockedBack = true;

        if (currentState == DollState.Attacking)
        {
            StopAllCoroutines();
            canAttack = true;
            currentState = DollState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    protected override void OnKnockbackEnd()
    {
        base.OnKnockbackEnd();
        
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

