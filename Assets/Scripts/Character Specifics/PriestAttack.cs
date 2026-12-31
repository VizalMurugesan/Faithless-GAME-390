using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PriestAttack : AttackBase
{
    [Header("Attack Settings")]
    public float damage = 10f;
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackArc = 100f;
    public float attackCooldown = 1.5f;
    
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 8f;
    [SerializeField] private float knockbackDuration = 0.2f;
    
    [Header("Stomp VFX")]
    [SerializeField] private GameObject stompParticlePrefab;
    [SerializeField] private int particleCount = 8;
    [SerializeField] private float particleSpread = 0.8f;
    [SerializeField] private float particleSpeed = 3f;
    [SerializeField] private float particleLifetime = 0.5f;
    [SerializeField] private Color particleColor = new Color(0.6f, 0.5f, 0.4f, 1f);
    
    [Header("References")]
    [SerializeField] private Transform attackPoint;
    
    private bool canAttack = true;
    
    protected override void Awake()
    {
        base.Awake();
        
        //Create an attack point
        if (attackPoint == null)
        {
            GameObject attackPointObj = new GameObject("AttackPoint");
            attackPoint = attackPointObj.transform;
            attackPoint.parent = transform;
            attackPoint.localPosition = new Vector3(0, -0.5f, 0);
        }
    }
    
    protected override void Update()
    {
        base.Update();
    }
    
    //Called by the input system
    public override void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (canAttack)
        {
            PlayAtttackSFX();
            PerformAoEAttack();
        }
    }
    
    private void PerformAoEAttack()
    {
        canAttack = false;
        if(anim != null)
            anim.TriggerAttacking();

        //Trigger attack performed event for artifacts
        TriggerAttackPerformed();
        
        //Spawn stomp VFX
        SpawnStompParticles();
        
        //Get the angle of the player's direction
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        
        //Apply range multiplier from items
        float currentRange = ApplyRangeMultiplier(attackRange);
        
        //Find all enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, currentRange, enemyLayer);
        
        int enemiesHit = 0;
        
        //Apply damage multiplier from items
        float currentDamage = ApplyDamageMultiplier(damage);
        
        foreach (var enemyCollider in hitEnemies)
        {
            Vector2 directionToEnemy = (enemyCollider.transform.position - attackPoint.position).normalized;
            float angleToEnemy = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg;
            
            float angleDifference = Mathf.DeltaAngle(facingAngle, angleToEnemy);
            
            if (Mathf.Abs(angleDifference) <= attackArc / 2f)
            {
                //Deal damage
                HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
                if (enemyHealth != null && !enemyHealth.IsDead)
                {
                    enemyHealth.TakeDamage(currentDamage, gameObject);
                    enemiesHit++;
                    Debug.Log($"Priest hit {enemyCollider.name} for {currentDamage} damage!");
                    
                    //Trigger on-hit event for artifacts
                    TriggerEnemyHit(enemyCollider.gameObject);
                    
                    //Knockback effect and hit flash
                    ApplyKnockback(enemyCollider, directionToEnemy);
                    
                    EnemyBase enemyBase = enemyCollider.GetComponent<EnemyBase>();
                    if (enemyBase != null)
                    {
                        enemyBase.TriggerHitFlash();
                    }
                }
            }
        }
        
        if (enemiesHit > 0)
        {
            Debug.Log($"Priest attack hit {enemiesHit} enemies!");
        }
        
        //Start cooldown
        StartCoroutine(AttackCooldown());
    }
    
    private void ApplyKnockback(Collider2D enemy, Vector2 knockbackDirection)
    {
        EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
        
        if (enemyBase != null)
        {
            //Apply knockback multiplier from items
            float currentKnockbackForce = ApplyKnockbackMultiplier(knockbackForce);
            
            enemyBase.ApplyKnockback(knockbackDirection, currentKnockbackForce, knockbackDuration);
            Debug.Log($"Knocked back {enemy.name} with force {currentKnockbackForce}!");
        }
        else
        {
            Debug.LogWarning($"{enemy.name} has no EnemyBase - cannot apply knockback!");
        }
    }
    
    private IEnumerator AttackCooldown()
    {
        //Apply attack speed multiplier from items (faster attack speed = shorter cooldown)
        float currentCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        yield return new WaitForSeconds(currentCooldown);
        canAttack = true;
    }
    
    //Uses a prefab for stomp VFX or create one
    private void SpawnStompParticles()
    {
        if (stompParticlePrefab != null)
        {
            Vector3 spawnPos = attackPoint.position + (Vector3)(lastMoveDirection.normalized * 0.5f);
            GameObject particles = Instantiate(stompParticlePrefab, spawnPos, Quaternion.identity);
            Destroy(particles, particleLifetime + 0.5f);
        }
        else
        {
            Vector3 basePos = attackPoint.position;
            float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
            
            for (int i = 0; i < particleCount; i++)
            {
                GameObject particle = new GameObject("StompParticle");
                
                //Spread particles in an arc matching the attack cone
                float angleOffset = Random.Range(-50f, 50f);
                float finalAngle = (facingAngle + angleOffset) * Mathf.Deg2Rad;
                
                //Start near the attack point
                float startDistance = Random.Range(0.2f, 0.5f);
                Vector3 startOffset = new Vector3(Mathf.Cos(finalAngle), Mathf.Sin(finalAngle), 0) * startDistance;
                particle.transform.position = basePos + startOffset;
                
                SpriteRenderer sr = particle.AddComponent<SpriteRenderer>();
                sr.sprite = CreateParticleSprite();
                sr.color = new Color(
                    particleColor.r + Random.Range(-0.1f, 0.1f),
                    particleColor.g + Random.Range(-0.1f, 0.1f),
                    particleColor.b + Random.Range(-0.1f, 0.1f),
                    1f
                );
                sr.sortingOrder = 50;
                
                float size = Random.Range(0.1f, 0.25f);
                particle.transform.localScale = Vector3.one * size;
                
                //No gravity for top-down, just move outward
                Rigidbody2D rb = particle.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                
                //Launch outward in the attack direction arc
                Vector2 launchDir = new Vector2(Mathf.Cos(finalAngle), Mathf.Sin(finalAngle));
                rb.linearVelocity = launchDir * particleSpeed * Random.Range(0.7f, 1.3f);
                
                //Slow down over time
                rb.linearDamping = 3f;
                
                //Start fading coroutine
                StartCoroutine(FadeAndDestroyParticle(particle, sr, particleLifetime));
            }
        }
    }
    
    private IEnumerator FadeAndDestroyParticle(GameObject particle, SpriteRenderer sr, float lifetime)
    {
        float elapsed = 0f;
        Color startColor = sr.color;
        Vector3 startScale = particle.transform.localScale;
        
        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lifetime;
            
            //Fade out alpha
            if (sr != null)
            {
                sr.color = new Color(startColor.r, startColor.g, startColor.b, 1f - t);
            }
            
            //Shrink slightly
            if (particle != null)
            {
                particle.transform.localScale = startScale * (1f - t * 0.5f);
            }
            
            yield return null;
        }
        
        if (particle != null)
        {
            Destroy(particle);
        }
    }
    
    //Particles
    private Sprite CreateParticleSprite()
    {
        int size = 8;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    //Editor visual debug
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos || attackPoint == null) return;
        
        //Show current range with multipliers applied
        float currentRange = ApplyRangeMultiplier(attackRange);
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(attackPoint.position, currentRange);
        
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        Vector3 leftBound = Quaternion.Euler(0, 0, facingAngle - attackArc / 2f) * Vector3.right * currentRange;
        Vector3 rightBound = Quaternion.Euler(0, 0, facingAngle + attackArc / 2f) * Vector3.right * currentRange;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + leftBound);
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + rightBound);
    }
}
