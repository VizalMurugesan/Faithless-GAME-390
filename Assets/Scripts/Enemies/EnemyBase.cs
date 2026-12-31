using UnityEngine;
using System.Collections;
using FMODUnity;

//Abstract base class for all enemies
//Inherits from EnemyParent
public abstract class EnemyBase : EnemyParent
{
    //Modifiers
    private float damageMultiplier = 1f;
    private float moveSpeedMultiplier = 1f;
    private float attackSpeedMultiplier = 1f;
    
    //Effects
    private bool isBurning = false;
    private bool isPetrified = false;
    private bool isFrozen = false;
    private bool isPoisoned = false;
    private float petrifyEndTime = 0f;
    private float poisonDamage = 0f;
    private float poisonTickRate = 1f;
    private float poisonEndTime = 0f;
    private float nextPoisonTick = 0f;
    private Coroutine burnCoroutine;
    private Coroutine stopBurnCoroutine;
    private Coroutine freezeCoroutine;
    private Coroutine stopFreezeCoroutine;
    private Color originalColor = Color.white;
    private Color prePoisonColor = Color.white;
    private Coroutine poisonFlashCoroutine;
    private Coroutine hitFlashCoroutine;
    
    [Header("Hit Effects")]
    [SerializeField] private GameObject hitParticlePrefab;
    [SerializeField] private int hitParticleCount = 5;
    [SerializeField] private float hitParticleLifetime = 0.5f;
    
    [Header("Attack Slash VFX")]
    [SerializeField] private Color attackSlashColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private float attackSlashWidth = 1f;
    [SerializeField] private float attackSlashLength = 1.8f;
    [SerializeField] private float attackSlashFadeTime = 0.3f;
    [SerializeField] private int attackSlashSegments = 10;

    [Header("Layer Detection")]
    [SerializeField] protected LayerMask playerLayer;

    protected HealthSystem healthSystem;
    protected SpriteRenderer spriteRenderer;

    [Header("FX")]
    [SerializeField] EventReference[] attackSFX;
    [SerializeField] GameObject poisonEffect;
    GameObject poisonInstance;
    [SerializeField] GameObject burnEffect;
    GameObject burnInstance;

    [Header("ArchDemon Settings")]
    [SerializeField] protected bool isArchdemon = false;
    [SerializeField] private float takeDecisionInterval = 0.2f; 
    private float decisionTimer;



    protected virtual void Awake()
    {
        gameObject.layer = LayerMask.NameToLayer("Enemy");
        
        if (playerLayer == 0)
        {
            playerLayer = LayerMask.GetMask("Player");
        }
        
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (healthSystem != null)
        {
            healthSystem.OnDeath.AddListener(OnEnemyDeath);
        }

        targetPlayer = HellModeInfo.Instance.Players[0];
        //Debug.Log($"{gameObject.name} 's taget player has been set to {HellModeInfo.Instance.dummyPlayer.name}");
    }
    
    protected virtual void OnEnable()
    {
        CodexEntry codexEntry = GetComponent<CodexEntry>();
        if (codexEntry != null && CodexManager.Instance != null)
            CodexManager.Instance.UnlockEntry(codexEntry.codexID);
    }

    protected virtual void Update()
    {
        HandlePetrify();
        HandlePoison();

        
        if (!isArchdemon) return; 

        
        if (decisionTimer >= takeDecisionInterval)
        {
            isAggroed = true;
            TakeDecision();
            Debug.Log("[ArchDemon] taken decision");
            decisionTimer = 0f;
        }
        decisionTimer += Time.deltaTime;
    }

    //Methods for stat Modification
    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0, multiplier);
    }
    
    public void AddDamageMultiplier(float additionalMultiplier)
    {
        damageMultiplier += additionalMultiplier;
        damageMultiplier = Mathf.Max(0, damageMultiplier);
    }
    
    public void SetMoveSpeedMultiplier(float multiplier)
    {
        moveSpeedMultiplier = Mathf.Max(0, multiplier);
    }
    
    public void AddMoveSpeedMultiplier(float additionalMultiplier)
    {
        moveSpeedMultiplier += additionalMultiplier;
        moveSpeedMultiplier = Mathf.Max(0, moveSpeedMultiplier);
    }

    public void SetAttackSpeedMultiplier(float multiplier)
    {
        attackSpeedMultiplier = Mathf.Max(0.1f, multiplier);
    }
    
    public void AddAttackSpeedMultiplier(float additionalMultiplier)
    {
        attackSpeedMultiplier += additionalMultiplier;
        attackSpeedMultiplier = Mathf.Max(0.1f, attackSpeedMultiplier);
    }
    
    public void ResetMultipliers()
    {
        damageMultiplier = 1f;
        moveSpeedMultiplier = 1f;
        attackSpeedMultiplier = 1f;
    }
    
    //Getters
    public float GetDamageMultiplier() => damageMultiplier;
    public float GetMoveSpeedMultiplier() => moveSpeedMultiplier;
    public float GetAttackSpeedMultiplier() => attackSpeedMultiplier;
    
    //Protected methods for child classes
    protected float ApplyDamageMultiplier(float baseDamage)
    {
        return baseDamage * damageMultiplier;
    }
    
    protected float ApplyMoveSpeedMultiplier(float baseSpeed)
    {
        return baseSpeed * moveSpeedMultiplier;
    }
    
    protected float ApplyAttackSpeedMultiplier(float baseTime)
    {
        return baseTime / attackSpeedMultiplier;
    }
    
    protected void PlayAttackSFX()
    {
        if (attackSFX == null || attackSFX.Length == 0) return;
        SFXManager.Instance.PlaySFX(attackSFX[Random.Range(0, attackSFX.Length)]);
    }

    //Use for petrify effect
    protected bool CanAct()
    {
        if (isPetrified || isFrozen) { Debug.Log($"{gameObject.name} cannot atk"); return false; }
        if (healthSystem != null && healthSystem.IsDead) { Debug.Log($"{gameObject.name} cannot atk"); return false; }
        return true;
    }
    

    public void ApplyPetrify(float duration)
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        
        isPetrified = true;
        petrifyEndTime = Time.time + duration;
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.cyan;
        }
        
        OnPetrifyApplied(duration);
    }
    
    private void HandlePetrify()
    {
        if (!isPetrified) return;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.cyan;
        }
        
        if (Time.time >= petrifyEndTime)
        {
            RemovePetrify();
        }
    }
    
    private void RemovePetrify()
    {
        isPetrified = false;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        
        OnPetrifyRemoved();
    }
    
    public bool IsPetrified() => isPetrified;
    
    //Public method to remove petrify externally
    public void RemovePetrifyExternal()
    {
        if (isPetrified)
        {
            RemovePetrify();
        }
    }
    
    //Override in child classes
    protected virtual void OnPetrifyApplied(float duration)
    {

    }
    
    protected virtual void OnPetrifyRemoved()
    {
        
    }

    //Freeze
    public void ApplyFreeze(float FreezeDuration, float freezeInterval, float freezeDamage, HealthSystem playerHealth)
    {
        freezeCoroutine = StartCoroutine(HandleFreeze(freezeInterval, freezeDamage, playerHealth));
        stopFreezeCoroutine = StartCoroutine(StopFreezeAfterDuration(FreezeDuration));
    }

    IEnumerator HandleFreeze(float interval, float damage, HealthSystem playerHP)
    {
        if(rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        while (isFrozen)
        {
            if (healthSystem != null && !healthSystem.IsDead)
            {
                healthSystem.TakeDamage(damage);
                playerHP.Heal(damage);
                if (spriteRenderer != null && !isPetrified)
                    spriteRenderer.color = Color.cyan;
            }
            yield return new WaitForSeconds(interval);
        }
    }

    IEnumerator StopFreezeAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = originalColor;
        isFrozen = false;
        Debug.Log($"[Freeze Ended] {gameObject.name} is no longer frozen.");
    }

    public void ForceStopFreeze()
    {
        isFrozen = false;
        StopCoroutine(freezeCoroutine);
        StopCoroutine(stopFreezeCoroutine);
        Debug.Log($"[Freeze Ended] {gameObject.name} is no longer frozen.");
    }

    //Burn

    public void ApplyBurn(float burnDuration, float burnInterval, float burnDamage)
    {
        burnCoroutine = StartCoroutine(HandleBurn(burnInterval, burnDamage));
        stopBurnCoroutine =  StartCoroutine(StopBurnAfterDuration(burnDuration));

        if(burnInstance == null)
        {
            burnInstance = Instantiate(burnEffect, transform.position, Quaternion.identity, transform);
            burnInstance.transform.parent = transform;
        }

    }

    IEnumerator HandleBurn(float interval, float damage)
    {
        while(isBurning)
        {
            if (healthSystem != null && !healthSystem.IsDead)
            {
                healthSystem.TakeDamage(damage);
                if(spriteRenderer != null && !isPetrified)
                    StartCoroutine(BurnFlashCoroutine());
            }
            yield return new WaitForSeconds(interval);
        }
    }

    IEnumerator StopBurnAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        isBurning = false;
        if (burnInstance != null)
            Destroy(burnInstance);
        Debug.Log($"[Burn Ended] {gameObject.name} is no longer burning.");
    }

    public void ForceStopBurning()
    {
        isBurning = false;

        if(burnCoroutine != null)   
            StopCoroutine(burnCoroutine);

        if (stopBurnCoroutine != null)
            StopCoroutine(stopBurnCoroutine);

        if(burnInstance != null)
            Destroy(burnInstance);

        Debug.Log($"[Burn Ended] {gameObject.name} is no longer burning.");
    }

    private IEnumerator BurnFlashCoroutine()
    {
        spriteRenderer.color = Color.orange;

        yield return new WaitForSeconds(0.4f);

        if (!isPetrified && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    //Poison
    public void ApplyPoison(float damagePerSecond, float duration)
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        
        if (!isPoisoned && spriteRenderer != null)
        {
            prePoisonColor = spriteRenderer.color;
        }
        
        isPoisoned = true;
        poisonDamage = damagePerSecond;
        poisonEndTime = Time.time + duration;
        nextPoisonTick = Time.time + poisonTickRate;

        if(poisonInstance == null)
        {
            poisonInstance = Instantiate(poisonEffect, transform.position, Quaternion.identity, transform);
            poisonInstance.transform.parent = transform;
        }


        Debug.Log($"[Poison] {gameObject.name} has been poisoned! {damagePerSecond} DPS for {duration}");
        
        OnPoisonApplied(damagePerSecond, duration);
    }
    
    private void HandlePoison()
    {
        if (!isPoisoned) return;
        
        if (Time.time >= poisonEndTime)
        {
            RemovePoison();
            return;
        }
        
        if (Time.time >= nextPoisonTick)
        {
            if (healthSystem != null && !healthSystem.IsDead)
            {
                float damage = poisonDamage * poisonTickRate;
                healthSystem.TakeDamage(damage);
                
                Debug.Log($"[Poison Tick] {gameObject.name} took {damage} poison damage!");
                
                if (spriteRenderer != null && !isPetrified)
                {
                    if (poisonFlashCoroutine != null)
                    {
                        StopCoroutine(poisonFlashCoroutine);
                    }
                    
                    poisonFlashCoroutine = StartCoroutine(PoisonFlashCoroutine());
                }
            }
            nextPoisonTick = Time.time + poisonTickRate;
        }
    }
    
    //Green flash feedback
    private IEnumerator PoisonFlashCoroutine()
    {
        if (spriteRenderer == null)
        {
            poisonFlashCoroutine = null;
            yield break;
        }
        
        spriteRenderer.color = Color.green;
        
        yield return new WaitForSeconds(0.4f);
        
        if (!isPetrified && spriteRenderer != null)
        {
            spriteRenderer.color = prePoisonColor;
        }
        
        poisonFlashCoroutine = null;
    }
    
    public void RemovePoison()
    {
        isPoisoned = false;
        
        if (poisonFlashCoroutine != null)
        {
            StopCoroutine(poisonFlashCoroutine);
            poisonFlashCoroutine = null;
        }
        
        if (spriteRenderer != null && !isPetrified)
        {
            spriteRenderer.color = prePoisonColor;
        }

        if(poisonInstance != null)
            Destroy(poisonInstance);

        Debug.Log($"[Poison Ended] {gameObject.name} is no longer poisoned.");
        OnPoisonRemoved();
    }
    
    public bool IsPoisoned() => isPoisoned;
    

    //Override
    protected virtual void OnPoisonApplied(float damagePerSecond, float duration)
    {
        
    }
    
    protected virtual void OnPoisonRemoved()
    {
        
    }
    
    //Hit Flash System
    public void TriggerHitFlash()
    {
        if (spriteRenderer == null || healthSystem == null || healthSystem.IsDead) return;
        
        if (isPetrified) return;
        
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }
        
        hitFlashCoroutine = StartCoroutine(HitFlashCoroutine());
        
        SpawnHitParticles();
    }
    
    private void SpawnHitParticles()
    {
        if (hitParticlePrefab != null)
        {
            GameObject particles = Instantiate(hitParticlePrefab, transform.position, Quaternion.identity);
            Destroy(particles, hitParticleLifetime);
        }
        else
        {
            for (int i = 0; i < hitParticleCount; i++)
            {
                GameObject particle = new GameObject("HitParticle");
                particle.transform.position = transform.position;
                
                SpriteRenderer particleRenderer = particle.AddComponent<SpriteRenderer>();
                particleRenderer.sprite = CreateCircleSprite();
                particleRenderer.color = new Color(1f, 0.3f, 0.3f, 1f);
                particleRenderer.sortingOrder = spriteRenderer.sortingOrder + 1;
                
                Rigidbody2D particleRb = particle.AddComponent<Rigidbody2D>();
                particleRb.gravityScale = 2f;
                particleRb.linearVelocity = new Vector2(
                    UnityEngine.Random.Range(-2f, 2f),
                    UnityEngine.Random.Range(1f, 3f)
                );
                
                particle.transform.localScale = Vector3.one * 0.1f;
                
                Destroy(particle, hitParticleLifetime);
            }
        }
    }
    
    private Sprite CreateCircleSprite()
    {
        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(16, 16));
                pixels[y * 32 + x] = distance < 8 ? Color.white : Color.clear;
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f));
    }
    
    private IEnumerator HitFlashCoroutine()
    {
        if (spriteRenderer == null)
        {
            hitFlashCoroutine = null;
            yield break;
        }
        
        Color currentColor = spriteRenderer.color;
        spriteRenderer.color = new Color(1f, 0.3f, 0.3f, 1f);
        
        yield return new WaitForSeconds(0.1f);
        
        if (!isPetrified && spriteRenderer != null)
        {
            spriteRenderer.color = currentColor;
        }
        
        hitFlashCoroutine = null;
    }
    
    //Attack Slash VFX
    public void TriggerAttackSlash(Vector2 attackDirection)
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        
        SpawnAttackSlashVFX(attackDirection.normalized);
    }
    
    //Overload that attacks toward the target player
    public void TriggerAttackSlash()
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        if (targetPlayer == null) return;
        
        Vector2 directionToPlayer = ((Vector2)targetPlayer.transform.position - (Vector2)transform.position).normalized;
        SpawnAttackSlashVFX(directionToPlayer);
    }
    
    //Create slash VFX
    private void SpawnAttackSlashVFX(Vector2 direction)
    {
        float facingAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float slashArc = 60f;
        
        GameObject slashObj = new GameObject("EnemyAttackSlash");
        slashObj.transform.position = transform.position;
        
        Destroy(slashObj, attackSlashFadeTime + 0.1f);
        
        LineRenderer line = slashObj.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startWidth = attackSlashWidth;
        line.endWidth = attackSlashWidth * 0.4f;
        line.startColor = attackSlashColor;
        line.endColor = new Color(attackSlashColor.r, attackSlashColor.g, attackSlashColor.b, 0.4f);
        line.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 100;
        line.positionCount = attackSlashSegments;
        
        Vector3 slashOrigin = transform.position + (Vector3)(direction * 0.3f);
        
        for (int i = 0; i < attackSlashSegments; i++)
        {
            float t = (float)i / (attackSlashSegments - 1);
            float currentAngleOffset = Mathf.Lerp(slashArc / 2f, -slashArc / 2f, t);
            float angle = (facingAngle + currentAngleOffset) * Mathf.Deg2Rad;
            
            float radius = attackSlashLength * (0.5f + t * 0.5f);
            
            Vector3 point = slashOrigin + new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0
            );
            line.SetPosition(i, point);
        }
        
        StartCoroutine(FadeAttackSlashVFX(slashObj, line));
    }
    
    private IEnumerator FadeAttackSlashVFX(GameObject slashObj, LineRenderer line)
    {
        float elapsed = 0f;
        Color startColorBegin = line.startColor;
        Color endColorBegin = line.endColor;
        float startWidthBegin = line.startWidth;
        float endWidthBegin = line.endWidth;
        
        while (elapsed < attackSlashFadeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / attackSlashFadeTime;
            
            line.startColor = new Color(startColorBegin.r, startColorBegin.g, startColorBegin.b, startColorBegin.a * (1f - t));
            line.endColor = new Color(endColorBegin.r, endColorBegin.g, endColorBegin.b, endColorBegin.a * (1f - t));
            
            line.startWidth = startWidthBegin * (1f - t * 0.3f);
            line.endWidth = endWidthBegin * (1f - t * 0.3f);
            
            yield return null;
        }
        
        Destroy(slashObj);
    }
    
    //Knockback System
    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        if (rb == null) return;
        if (healthSystem != null && healthSystem.IsDead) return;
        
        if(this.isActiveAndEnabled)
            StartCoroutine(KnockbackCoroutine(direction, force, duration));
    }
    
    private IEnumerator KnockbackCoroutine(Vector2 direction, float force, float duration)
    {
        OnKnockbackStart();
        IsBeingKnockedBack = true;
        rb.linearVelocity = direction.normalized * force;
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (rb == null || healthSystem == null || healthSystem.IsDead) yield break;
            
            float remainingTime = duration - elapsed;
            float slowdownFactor = remainingTime / duration;
            rb.linearVelocity = direction.normalized * force * slowdownFactor;
            Debug.Log("knocking back");
            elapsed += Time.deltaTime;
            IsBeingKnockedBack = true;
            yield return null;
        }
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        IsBeingKnockedBack = false;
        OnKnockbackEnd();
    }
    
    //Override
    protected virtual void OnKnockbackStart()
    {
        
    }
    
    protected virtual void OnKnockbackEnd()
    {
        
    }
    
    //Death Handling
    protected virtual void OnEnemyDeath()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        //Disable colliders so dead enemies don't block attacks
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }
        
        StopAllCoroutines();
        gameObject.SetActive(false);
    }
    
    protected virtual void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.RemoveListener(OnEnemyDeath);
        }
    }
    
    //Helper Methodds for detection
    protected bool IsPlayer(GameObject obj)
    {
        return ((1 << obj.layer) & playerLayer) != 0;
    }
    
    protected bool IsPlayer(Collider2D collider)
    {
        return ((1 << collider.gameObject.layer) & playerLayer) != 0;
    }
    
    protected bool IsPlayer(Collision2D collision)
    {
        return ((1 << collision.gameObject.layer) & playerLayer) != 0;
    }
}
