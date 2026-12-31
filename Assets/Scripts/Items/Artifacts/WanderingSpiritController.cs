using UnityEngine;
using System.Collections;

public class WanderingSpiritController : MonoBehaviour
{
    public enum SpiritType
    {
        Blue, Red, Green
    }

    [Header("Spirit Settings")]
    [SerializeField] private SpiritType spiritType = SpiritType.Blue;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float effectChance = 0.25f;
    
    [Header("Freeze Settings (Blue Spirit)")]
    [SerializeField] private float freezeDuration = 3f;
    [SerializeField] private float freezeInterval = 0.5f;
    [SerializeField] private float freezeDamage = 2f;
    
    [Header("Poison Settings (Green Spirit)")]
    [SerializeField] private float poisonDamagePerSecond = 5f;
    [SerializeField] private float poisonDuration = 4f;
    
    [Header("Burn Settings (Red Spirit)")]
    [SerializeField] private float burnDuration = 3f;
    [SerializeField] private float burnInterval = 0.5f;
    [SerializeField] private float burnDamage = 3f;
    
    [Header("Wandering Settings")]
    [SerializeField] private float wanderRadius = 3f;
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float newTargetInterval = 1.5f;
    
    [Header("Detection & Combat")]
    [SerializeField] private float detectionRadius = 4f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private LayerMask enemyLayer;
    
    [Header("Visual")]
    [SerializeField] private Color spiritColor = new Color(0.3f, 0.7f, 1f, 0.8f);
    
    private Transform playerTransform;
    private HealthSystem playerHealth;
    private Vector2 currentWanderTarget;
    private float nextWanderTime;
    private float nextAttackTime;
    private GameObject currentTarget;
    private SpriteRenderer spriteRenderer;
    private bool isChasing = false;
    
    private enum SpiritState
    {
        Wandering,
        Chasing,
        Attacking
    }
    private SpiritState currentState = SpiritState.Wandering;

    public void Initialize(Transform player, HealthSystem health)
    {
        playerTransform = player;
        playerHealth = health;
        
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask("Enemy");
        }
        
        SetNewWanderTarget();
        
        SetupVisuals();
    }
    

    public void Configure(
        SpiritType type,
        float dmg,
        float atkCooldown,
        float effectProc,
        float wanderRad,
        float detectRad,
        float atkRange,
        Color color,
        float freezeDur = 3f,
        float freezeInt = 0.5f,
        float freezeDmg = 2f,
        float poisonDps = 5f,
        float poisonDur = 4f,
        float burnDur = 3f,
        float burnInt = 0.5f,
        float burnDmg = 3f)
    {
        spiritType = type;
        damage = dmg;
        attackCooldown = atkCooldown;
        effectChance = effectProc;
        wanderRadius = wanderRad;
        detectionRadius = detectRad;
        attackRange = atkRange;
        spiritColor = color;
        freezeDuration = freezeDur;
        freezeInterval = freezeInt;
        freezeDamage = freezeDmg;
        poisonDamagePerSecond = poisonDps;
        poisonDuration = poisonDur;
        burnDuration = burnDur;
        burnInterval = burnInt;
        burnDamage = burnDmg;
    }

    private void SetupVisuals()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        
        if (spriteRenderer.sprite == null)
        {
            Debug.LogError($"[WanderingSpiritController] No sprite assigned to {gameObject.name}! Please assign a sprite in the prefab.");
        }
        
        spriteRenderer.color = spiritColor;
        spriteRenderer.sortingOrder = 100;
    }

    private void Update()
    {
        if (playerTransform == null) return;
        
        switch (currentState)
        {
            case SpiritState.Wandering:
                UpdateWandering();
                CheckForEnemies();
                break;
                
            case SpiritState.Chasing:
                UpdateChasing();
                break;
                
            case SpiritState.Attacking:
                UpdateAttacking();
                break;
        }
        
        float bob = Mathf.Sin(Time.time * 3f) * 0.1f;
        transform.position = new Vector3(transform.position.x, transform.position.y + bob * Time.deltaTime, transform.position.z);
    }

    private void UpdateWandering()
    {
        if (Time.time >= nextWanderTime)
        {
            SetNewWanderTarget();
        }
        
        Vector2 direction = (currentWanderTarget - (Vector2)transform.position).normalized;
        float distanceToTarget = Vector2.Distance(transform.position, currentWanderTarget);
        
        if (distanceToTarget > 0.3f)
        {
            transform.position += (Vector3)(direction * wanderSpeed * Time.deltaTime);
        }
        else
        {
            SetNewWanderTarget();
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        if (distanceToPlayer > wanderRadius * 1.5f)
        {
            Vector2 toPlayer = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            transform.position += (Vector3)(toPlayer * wanderSpeed * Time.deltaTime);
        }
    }

    private void SetNewWanderTarget()
    {
        Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;
        currentWanderTarget = (Vector2)playerTransform.position + randomOffset;
        nextWanderTime = Time.time + newTargetInterval;
    }

    private void CheckForEnemies()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayer);
        
        if (enemies.Length > 0)
        {
            System.Collections.Generic.List<GameObject> validEnemies = new System.Collections.Generic.List<GameObject>();
            
            foreach (var enemy in enemies)
            {
                HealthSystem enemyHealth = enemy.GetComponent<HealthSystem>();
                if (enemyHealth != null && !enemyHealth.IsDead)
                {
                    validEnemies.Add(enemy.gameObject);
                }
            }
            
            if (validEnemies.Count > 0)
            {
                int randomIndex = Random.Range(0, validEnemies.Count);
                currentTarget = validEnemies[randomIndex];
                currentState = SpiritState.Chasing;
            }
        }
    }

    private void UpdateChasing()
    {
        if (currentTarget == null || !currentTarget.activeInHierarchy)
        {
            ReturnToWandering();
            return;
        }
        
        HealthSystem targetHealth = currentTarget.GetComponent<HealthSystem>();
        if (targetHealth == null || targetHealth.IsDead)
        {
            ReturnToWandering();
            return;
        }
        
        Vector2 direction = ((Vector2)currentTarget.transform.position - (Vector2)transform.position).normalized;
        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.transform.position);
        
        if (distanceToTarget > attackRange)
        {
            transform.position += (Vector3)(direction * chaseSpeed * Time.deltaTime);
        }
        else
        {
            currentState = SpiritState.Attacking;
        }
    }

    private void UpdateAttacking()
    {
        if (currentTarget == null || !currentTarget.activeInHierarchy)
        {
            ReturnToWandering();
            return;
        }
        
        HealthSystem targetHealth = currentTarget.GetComponent<HealthSystem>();
        if (targetHealth == null || targetHealth.IsDead)
        {
            ReturnToWandering();
            return;
        }
        
        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.transform.position);
        
        if (distanceToTarget > attackRange * 1.5f)
        {
            currentState = SpiritState.Chasing;
            return;
        }
        
        if (Time.time >= nextAttackTime)
        {
            PerformAttack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void PerformAttack()
    {
        if (currentTarget == null) return;
        
        HealthSystem enemyHealth = currentTarget.GetComponent<HealthSystem>();
        EnemyBase enemyBase = currentTarget.GetComponent<EnemyBase>();
        
        if (enemyHealth == null || enemyHealth.IsDead) return;
        
        enemyHealth.TakeDamage(damage);
        
        if (enemyBase != null)
        {
            enemyBase.TriggerHitFlash();
        }
        
        if (Random.value < effectChance)
        {
            ApplyEffect(enemyBase);
        }
        
        StartCoroutine(AttackPulse());
    }

    private void ApplyEffect(EnemyBase enemyBase)
    {
        if (enemyBase == null) return;
        
        switch (spiritType)
        {
            case SpiritType.Blue:
                enemyBase.ApplyFreeze(freezeDuration, freezeInterval, freezeDamage, playerHealth);
                Debug.Log($"[Blue Spirit] Froze {enemyBase.gameObject.name}!");
                break;
                
            case SpiritType.Red:
                enemyBase.ApplyBurn(burnDuration, burnInterval, burnDamage);
                Debug.Log($"[Red Spirit] Set {enemyBase.gameObject.name} ablaze!");
                break;
                
            case SpiritType.Green:
                enemyBase.ApplyPoison(poisonDamagePerSecond, poisonDuration);
                Debug.Log($"[Green Spirit] Poisoned {enemyBase.gameObject.name}!");
                break;
        }
    }

    private IEnumerator AttackPulse()
    {
        Vector3 originalScale = transform.localScale;
        transform.localScale = originalScale * 1.3f;
        
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
            
            yield return new WaitForSeconds(0.1f);
            
            spriteRenderer.color = originalColor;
        }
        else
        {
            yield return new WaitForSeconds(0.1f);
        }
        
        transform.localScale = originalScale;
    }

    private void ReturnToWandering()
    {
        currentTarget = null;
        currentState = SpiritState.Wandering;
        SetNewWanderTarget();
    }

    public void Despawn()
    {
        StartCoroutine(DespawnAnimation());
    }

    private IEnumerator DespawnAnimation()
    {
        float duration = 0.5f;
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Color startColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            transform.localScale = startScale * (1f - t);
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * (1f - t));
            }
            
            yield return null;
        }
        
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        if (playerTransform != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(playerTransform.position, wanderRadius);
        }
    }
}

