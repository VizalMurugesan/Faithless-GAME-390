using UnityEngine;
using System.Collections;

public class GraverobberZombie : EnemyBase
{
    [Header("Detection & Movement")]
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Lunge Attack")]
    [SerializeField] private float lungeRange = 2.5f;
    [SerializeField] private float lungeSpeed = 6f;
    [SerializeField] private float lungeCooldown = 3f;
    [SerializeField] private float lungeDuration = 0.5f;
    [SerializeField] private float postLungeStunDuration = 3f;
    
    [Header("Combat")]
    [SerializeField] private float contactDamage = 15f;
    
    
    [Header("Loot")]
    [SerializeField] private GameObject lanternRestorationItemPrefab;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    //State
    public enum ZombieState
    {
        Idle,
        Chasing,
        Lunging,
        Stunned,
        Attacking
    }
    
    public ZombieState currentState = ZombieState.Idle;
    private bool canLunge = true;
    
    private bool hasStolen = false;
    private Vector2 lungeDirection;
    private bool isBeingKnockedBack = false;
    
    protected override void Awake()
    {
        base.Awake();
        detectionRange = 6f;
    }

    
    
    public override void TakeDecision()
    {
        if (!CanAct()) return;
        
        //State machine
        switch (currentState)
        {
            case ZombieState.Idle:
                HandleIdleState();
                break;
            case ZombieState.Chasing:
                HandleChasingState();
                break;
            case ZombieState.Lunging:
                //Lunging is handled in coroutine
                break;
            case ZombieState.Stunned:
                //Stunned after lunge or being knocked back
                break;
            case ZombieState.Attacking:
                //Attacking cooldown
                break;
        }

        //Movement is handled in FixedUpdate for Rigidbody2D
        //Don't move if being knocked back or stunned
        if (currentState == ZombieState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            Debug.Log($"Moving towards player");
            MoveTowardPlayer();
        }
        else if (currentState == ZombieState.Stunned && !isBeingKnockedBack)
        {
            //Stop all movement during stun (vulnerable to knockback)
            rb.linearVelocity = Vector2.zero;
        }
    }
    
    
    
    private void HandleIdleState()
    {
        //Detect player within range
        //
        Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            //Target closest player
            targetPlayer = detectedPlayers[0].gameObject;
            currentState = ZombieState.Chasing;
            Debug.Log($"{gameObject.name} detected {targetPlayer.name}!");
        }
        //

        if (isAggroed) { currentState = ZombieState.Chasing; }
    }
    
    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = ZombieState.Idle;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        //Check if out of detection range
        if (distanceToPlayer > detectionRange * 1.5f)
        {
            //targetPlayer = null;
            currentState = ZombieState.Idle;
            rb.linearVelocity = Vector2.zero;
            Debug.Log($"{gameObject.name} lost track of player.");
            return;
        }
        
        //Check if within lunge range
        if (distanceToPlayer <= lungeRange && canLunge)
        {
            StartCoroutine(PerformLunge());
        }
    }
    
    
    
    private IEnumerator PerformLunge()
    {
        currentState = ZombieState.Lunging;
        canLunge = false;
        
        //Calculate lunge direction
        lungeDirection = (targetPlayer.transform.position - transform.position).normalized;
        
        Debug.Log($"{gameObject.name} lunging toward {targetPlayer.name}!");
        
        //Apply lunge velocity
        float elapsed = 0f;
        while (elapsed < lungeDuration)
        {
            if (rb != null)
            {
                rb.linearVelocity = lungeDirection * lungeSpeed;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        //Stop lunging and enter stunned state
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        currentState = ZombieState.Stunned;
        Debug.Log($"{gameObject.name} stunned for {postLungeStunDuration}s!");
        
        //Wait for stun duration
        yield return new WaitForSeconds(postLungeStunDuration);
        
        //Return to chasing
        currentState = ZombieState.Chasing;
        Debug.Log($"{gameObject.name} recovered from stun!");
        
        //Lunge cooldown
        yield return new WaitForSeconds(lungeCooldown);
        canLunge = true;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Check if we hit a player using layer detection
        if (IsPlayer(collision) && canAttack)
        {
            AttackPlayer(collision.gameObject);
        }
    }
    
    private void AttackPlayer(GameObject player)
    {
        if (!canAttack) return;
        
        canAttack = false;
        currentState = ZombieState.Attacking;
        
        TriggerAttackSlash();
        enemyAnim.SetAttacking(true);
        PlayAttackSFX();

        float finalDamage = ApplyDamageMultiplier(contactDamage);
        
        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(finalDamage);
            Debug.Log($"{gameObject.name} dealt {finalDamage} damage to {player.name}!");
        }
        
        //Steal lantern (only once)
        if (!hasStolen)
        {
            LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
            if (lantern != null)
            {
                lantern.StealLantern();
                hasStolen = true;
                Debug.Log($"{gameObject.name} stole the lantern from {player.name}!");
            }
        }
        
        //Attack cooldown
        StartCoroutine(AttackCooldown());
    }
    
    public override IEnumerator AttackCooldown()
    {
        float finalCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        yield return new WaitForSeconds(finalCooldown);
        enemyAnim.SetAttacking(false);
        canAttack = true;
        currentState = ZombieState.Chasing;
    }
    
    protected override void OnEnemyDeath()
    {
        base.OnEnemyDeath();
        
        Debug.Log($"{gameObject.name} has been defeated!");
        
        //Drop lantern restoration item if we stole the lantern
        if (hasStolen && lanternRestorationItemPrefab != null)
        {
            //Calculate drop position 1 unit away from player (if we know player position)
            Vector2 dropPosition = transform.position;
            
            if (targetPlayer != null)
            {
                //Drop away from player
                Vector2 directionAwayFromPlayer = (transform.position - targetPlayer.transform.position).normalized;
                dropPosition = (Vector2)transform.position + directionAwayFromPlayer * 1f;
            }
            
            Instantiate(lanternRestorationItemPrefab, dropPosition, Quaternion.identity);
            Debug.Log($"{gameObject.name} dropped Lantern Restoration Item!");
        }
    }
    
    protected override void OnKnockbackStart()
    {
        base.OnKnockbackStart();
        
        isBeingKnockedBack = true;
        
        //Transition to stunned state if currently chasing, attacking, or lunging
        if (currentState == ZombieState.Chasing || currentState == ZombieState.Attacking || currentState == ZombieState.Lunging)
        {
            //Stop any ongoing lunge
            StopCoroutine(nameof(PerformLunge));
            currentState = ZombieState.Stunned;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    protected override void OnKnockbackEnd()
    {
        base.OnKnockbackEnd();
        
        isBeingKnockedBack = false;
        
        //Return to chasing if we have a target
        if (targetPlayer != null)
        {
            currentState = ZombieState.Chasing;
        }
        else
        {
            currentState = ZombieState.Idle;
        }
        
        Debug.Log($"{gameObject.name} knockback ended!");
    }
    
    //Editor debug visualization
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        
        //Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        //Lunge range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, lungeRange);
        
        //Direction to player
        if (targetPlayer != null && Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, targetPlayer.transform.position);
        }
    }
}
