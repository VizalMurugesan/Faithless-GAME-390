using System.Collections;
using UnityEngine;

public class PhantomEnemy : EnemyBase
{
    [Header("Detection & Movement")]
    [SerializeField] private float moveSpeed = 1f;
    
    [Header("Combat")]
    [SerializeField] private float contactDamage = 10f;

    [SerializeField] [Range(0f, 1f)] private float lanternDisableChance = 0.1f;
    
    [Header("Invisibility")]
    [SerializeField] private float invisibleAlpha = 0.15f;
    [SerializeField] private float visibleAlpha = 1f;
    [SerializeField] private float alphaTransitionSpeed = 3f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    //State
    private enum PhantomState
    {
        Idle,
        Chasing,
        Attacking,
        Stunned
    }
    
    private PhantomState currentState = PhantomState.Idle;
    public LanternBehaviour targetLantern;
    private bool isInLight = false;
    private float currentAlpha;
    private bool isBeingKnockedBack = false;
    
    protected override void Awake()
    {
        base.Awake();
        detectionRange = 6f;
        currentAlpha = invisibleAlpha;
    }

    public void Start()
    {

        attackCooldown = 2f;
        //Starts invisible since its not on light
        UpdateVisibility(false);
    }
    
    public override void TakeDecision()
    {
        if (!CanAct()) return;
        
        //Constantly checks for phantom if on light
        CheckLightVisibility();
        
        //Smooth transition to being visible
        //UpdateAlphaTransition();
        
        //State machine
        switch (currentState)
        {
            case PhantomState.Idle:
                HandleIdleState();
                break;
            case PhantomState.Chasing:
                HandleChasingState();
                break;
            case PhantomState.Attacking:
                break;
            case PhantomState.Stunned:
                break;
        }

        if (currentState == PhantomState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);

            if (distanceToPlayer < 1.5f)
            {
                if (moveCoroutine != null)
                {
                    StopCoroutine(moveCoroutine);
                }
                Vector2 dir = (targetPlayer.transform.position - transform.position).normalized;
                float finalDashSpeed = ApplyMoveSpeedMultiplier(moveSpeed * 4f);
                rb.linearVelocity = dir * finalDashSpeed;
            }
            else
            {
                MoveTowardPlayer();
            }
        }
        else if (currentState == PhantomState.Stunned)
        {
            
        }
    }

    private void Update()
    {
        UpdateAlphaTransition();
    }

    private void CheckLightVisibility()
    {
        targetLantern = targetPlayer?.GetComponentInChildren<LanternBehaviour>();
        if (targetLantern == null || !targetLantern.IsLit)
        {
            isInLight = false;
            return;
        }
        
        //Checks if phantom is in lightcone
        isInLight = targetLantern.IsInLightCone(transform.position);
    }
    
    //Create a smooth transition of the srpite
    private void UpdateAlphaTransition()
    {
        if (spriteRenderer == null) return;
        
        float targetAlpha = isInLight ? visibleAlpha : invisibleAlpha;
        
        currentAlpha = Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * alphaTransitionSpeed);

        Color color = spriteRenderer.color;
        color.a = currentAlpha;
        spriteRenderer.color = color;
    }
    
    private void UpdateVisibility(bool visible)
    {
        if (spriteRenderer == null) return;
        
        Color color = spriteRenderer.color;
        color.a = visible ? visibleAlpha : invisibleAlpha;
        spriteRenderer.color = color;
        currentAlpha = color.a;
    }

    private void HandleIdleState()
    {
        //Detect player within range
        /**Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            targetPlayer = detectedPlayers[0].gameObject;
            
            targetLantern = targetPlayer.GetComponentInChildren<LanternBehaviour>();
            
            currentState = PhantomState.Chasing;
            Debug.Log($"{gameObject.name} detected {targetPlayer.name}!");
        }**/

        if (isAggroed) { currentState = PhantomState.Chasing; }
    }

    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = PhantomState.Idle;
            targetLantern = null;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        if (distanceToPlayer > detectionRange * 1.5f)
        {
            //targetPlayer = null;
            //targetLantern = null;
            currentState = PhantomState.Idle;
            rb.linearVelocity = Vector2.zero;
            Debug.Log($"{gameObject.name} lost track of player.");
        }
    }
    
    
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsPlayer(collision) && canAttack)
        {
            AttackPlayer(collision.gameObject);
            if (AttackCooldownCoroutine == null)
            {
                AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
            }
        }
    }
    
    private void AttackPlayer(GameObject player)
    {
        if (!canAttack) return;
        PlayAttackSFX();

        canAttack = false;
        currentState = PhantomState.Attacking;
        
        enemyAnim.SetAttacking(true);
        TriggerAttackSlash();

        float finalDamage = ApplyDamageMultiplier(contactDamage);
        
        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(finalDamage);
            Debug.Log($"{gameObject.name} dealt {finalDamage} damage to {player.name}!");
        }
        
        //10% chance to disable lantern
        float roll = Random.Range(0f, 1f);
        if (roll <= lanternDisableChance)
        {
            LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
            if (lantern != null && lantern.IsLit && !lantern.IsStolen)
            {
                lantern.TurnOff(true);
                Debug.Log($"{gameObject.name} disabled the lantern! ({roll:F2} <= {lanternDisableChance})");
            }
        }
        else
        {
            Debug.Log($"{gameObject.name} failed to disable lantern ({roll:F2} > {lanternDisableChance})");
        }

        StartCoroutine(AttackCooldown());
    }
    
    public override IEnumerator AttackCooldown()
    {
        float finalCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        yield return new WaitForSeconds(finalCooldown);
        canAttack = true;
        currentState = PhantomState.Chasing;
    }
    
    protected override void OnEnemyDeath()
    {
        base.OnEnemyDeath();
        
        Debug.Log($"{gameObject.name} has been defeated!");
        
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = visibleAlpha;
            spriteRenderer.color = color;
        }
    }
    
    //Public getter for UI/other systems
    public bool IsVisible()
    {
        return isInLight;
    }
    
    protected override void OnKnockbackStart()
    {
        base.OnKnockbackStart();
        
        isBeingKnockedBack = true;
        
        if (currentState == PhantomState.Chasing || currentState == PhantomState.Attacking)
        {
            currentState = PhantomState.Stunned;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    protected override void OnKnockbackEnd()
    {
        base.OnKnockbackEnd();
        
        isBeingKnockedBack = false;
        
        if (targetPlayer != null)
        {
            currentState = PhantomState.Chasing;
        }
        else
        {
            currentState = PhantomState.Idle;
        }
        
        Debug.Log($"{gameObject.name} knockback ended!");
    }
    
    //Editor debug visualization
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        if (targetPlayer != null && Application.isPlaying)
        {
            Gizmos.color = isInLight ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, targetPlayer.transform.position);
            
            if (isInLight)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(transform.position, 0.3f);
            }
        }
    }
}

