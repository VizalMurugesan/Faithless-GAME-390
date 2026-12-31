using UnityEngine;
using System.Collections;

public class PhantomEnemyOLD : MonoBehaviour
{
    [Header("Detection & Movement")]
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Combat")]
    [SerializeField] private float contactDamage = 10f;
    [SerializeField] private float attackCooldown = 2f;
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
    private GameObject targetPlayer;
    private LanternBehaviour targetLantern;
    private Rigidbody2D rb;
    private HealthSystem healthSystem;
    private SpriteRenderer spriteRenderer;
    private bool canAttack = true;
    private bool isInLight = false;
    private float currentAlpha;
    private bool isBeingKnockedBack = false;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (rb == null)
        {
            Debug.LogError($"{gameObject.name}: Phantom needs a Rigidbody2D!");
        }
        
        if (healthSystem == null)
        {
            Debug.LogError($"{gameObject.name}: Phantom needs a HealthSystem!");
        }
        
        if (spriteRenderer == null)
        {
            Debug.LogError($"{gameObject.name}: Phantom needs a SpriteRenderer!");
        }
        
        currentAlpha = invisibleAlpha;
    }
    
    void Start()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.AddListener(OnDeath);
        }
        
        //Starts invisible since its not on light
        UpdateVisibility(false);
    }
    
    void Update()
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        
        //Constntly checks for phantom if on light
        CheckLightVisibility();
        
        //Smooth transition to being visible
        UpdateAlphaTransition();
        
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
    }
    
    //Handles movement
    void FixedUpdate()
    {
        if (currentState == PhantomState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            MoveTowardPlayer();
        }
        else if (currentState == PhantomState.Stunned)
        {

        }
    }
    
    private void CheckLightVisibility()
    {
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
        Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            targetPlayer = detectedPlayers[0].gameObject;
            
            targetLantern = targetPlayer.GetComponentInChildren<LanternBehaviour>();
            
            currentState = PhantomState.Chasing;
            Debug.Log($"{gameObject.name} detected {targetPlayer.name}!");
        }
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
            targetPlayer = null;
            targetLantern = null;
            currentState = PhantomState.Idle;
            rb.linearVelocity = Vector2.zero;
            Debug.Log($"{gameObject.name} lost track of player.");
        }
    }
    
    private void MoveTowardPlayer()
    {
        if (targetPlayer == null) return;
        
        Vector2 direction = (targetPlayer.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & playerLayer) != 0 && canAttack)
        {
            AttackPlayer(collision.gameObject);
        }
    }
    
    private void AttackPlayer(GameObject player)
    {
        if (!canAttack) return;
        
        canAttack = false;
        currentState = PhantomState.Attacking;

        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(contactDamage);
            Debug.Log($"{gameObject.name} dealt {contactDamage} damage to {player.name}!");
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
    
    private IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
        currentState = PhantomState.Chasing;
    }
    
    private void OnDeath()
    {
        Debug.Log($"{gameObject.name} has been defeated!");
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        StopAllCoroutines();
        
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = visibleAlpha;
            spriteRenderer.color = color;
        }
    }
    
    void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.RemoveListener(OnDeath);
        }
    }
    
    //Public getter for UI/other systems
    public bool IsVisible()
    {
        return isInLight;
    }
    
    //Called by the priest's knockback effect
    //Handles a transition to stunned, if currently chasing or attacking
    public void OnKnockbackStart()
    {
        isBeingKnockedBack = true;
        
        if (currentState == PhantomState.Chasing || currentState == PhantomState.Attacking)
        {
            currentState = PhantomState.Stunned;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    //Called when knockback ends
    public void OnKnockbackEnd()
    {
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

