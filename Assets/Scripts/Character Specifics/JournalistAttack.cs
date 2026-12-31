using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class JournalistAttack : AttackBase
{
    [Header("Primary Attack Settings (Double Slash)")]
    public float slashDamage = 12f;
    [SerializeField] private float slashRange = 1.5f;
    [SerializeField] private float slashArc = 90f;
    public float timeBetweenSlashes = 0.3f;
    [SerializeField] private float primaryAttackCooldown = 0.6f;
    
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 1f;
    [SerializeField] private float knockbackDuration = 0.2f;
    
    [Header("Secondary Attack Settings (Projectile)")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileDamage = 15f;
    [SerializeField] private float projectileThrowSpeed = 8f;
    [SerializeField] private float projectileDistance = 5f;
    
    [Header("Slash VFX")]
    [SerializeField] private Color slashColor = new Color(1f, 1f, 1f, 0.8f);
    [SerializeField] private float slashWidth = 0.08f;
    [SerializeField] private float slashFadeTime = 0.15f;
    [SerializeField] private int slashSegments = 12;
    
    [Header("References")]
    [SerializeField] private Transform attackPoint;
    
    private bool canPrimaryAttack = true;
    private bool isAttacking = false;
    private bool hasProjectile = true;
    private GameObject activeProjectile;
    
    protected override void Awake()
    {
        base.Awake();
        
        //Create attack point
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
        base.Update(); //Handles TrackFacingDirection()
    }
    
    //Calls main slash
    public override void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (canPrimaryAttack && !isAttacking && hasProjectile)
        {
            StartCoroutine(PerformDoubleSlash());
        }
        else if (!hasProjectile)
        {
            Debug.Log("Cannot attack! Must retrieve projectile first!");
        }
    }
    
    //Calls projectile throwing
    public void SecondaryAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (hasProjectile && !isAttacking && projectilePrefab != null)
        {
            ThrowProjectile();
        }
        else if (!hasProjectile)
        {
            Debug.Log("Projectile already thrown! Retrieve it first!");
        }
    }
    
    private IEnumerator PerformDoubleSlash()
    {
        isAttacking = true;
        canPrimaryAttack = false;

        PlayAtttackSFX();
        PerformSlash(1);
        if (anim != null)
            anim.TriggerAttacking();

        //Apply attack speed multiplier to time between slashes
        float currentTimeBetweenSlashes = ApplyAttackSpeedMultiplier(timeBetweenSlashes);
        yield return new WaitForSeconds(currentTimeBetweenSlashes);

        PlayAtttackSFX();
        PerformSlash(2);
        
        isAttacking = false;
        
        //Apply attack speed multiplier from items (faster attack speed = shorter cooldown)
        float currentCooldown = ApplyAttackSpeedMultiplier(primaryAttackCooldown);
        yield return new WaitForSeconds(currentCooldown);
        canPrimaryAttack = true;
    }
    
    private void PerformSlash(int slashNumber)
    {
        //Trigger attack performed event for artifacts
        TriggerAttackPerformed();
        
        //Spawn slash VFX
        SpawnSlashVFX(slashNumber);
        
        //Get player's angle of where is facing
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        
        //Apply damage and range multipliers from items
        float currentDamage = ApplyDamageMultiplier(slashDamage);
        float currentRange = ApplyRangeMultiplier(slashRange);
        
        //Find enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, currentRange, enemyLayer);
        
        int enemiesHit = 0;
        
        foreach (var enemyCollider in hitEnemies)
        {
            //Check if enemy still exists (not destroyed)
            if (enemyCollider == null) continue;
            
            Vector2 directionToEnemy = (enemyCollider.transform.position - attackPoint.position).normalized;
            float angleToEnemy = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg;
            
            float angleDifference = Mathf.DeltaAngle(facingAngle, angleToEnemy);
            
            //Check if enemy is in range
            if (Mathf.Abs(angleDifference) <= slashArc / 2f)
            {
                HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
                if (enemyHealth != null && !enemyHealth.IsDead)
                {
                    try
                    {
                        enemyHealth.TakeDamage(currentDamage, gameObject);
                        enemiesHit++;
                        Debug.Log($"Journalist slash {slashNumber} hit {enemyCollider.name} for {currentDamage} damage!");
                        
                        TriggerEnemyHit(enemyCollider.gameObject);
                        
                        //Only apply knockback/flash if enemy survived
                        if (!enemyHealth.IsDead)
                        {
                            EnemyBase enemyBase = enemyCollider.GetComponent<EnemyBase>();
                            if (enemyBase != null)
                            {
                                float currentKnockbackForce = ApplyKnockbackMultiplier(knockbackForce);
                                enemyBase.ApplyKnockback(directionToEnemy, currentKnockbackForce, knockbackDuration);
                                enemyBase.TriggerHitFlash();
                            }
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning($"Journalist slash hit caused an exception: {e.Message}");
                    }
                }
            }
        }
        
        if (enemiesHit > 0)
        {
            Debug.Log($"Slash {slashNumber} hit {enemiesHit} enemies!");
        }
    }
    
    //Handles projectile attack
    private void ThrowProjectile()
    {
        //Trigger attack performed event for artifacts
        TriggerAttackPerformed();
        
        Debug.Log("Throwing projectile!");
        
        Vector3 spawnPosition = transform.position + (Vector3)lastMoveDirection * 1.2f;
        activeProjectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        
        ProjectilePickup projectileScript = activeProjectile.GetComponent<ProjectilePickup>();
        if (projectileScript != null)
        {
            //Apply damage and range multipliers from items
            float currentProjectileDamage = ApplyDamageMultiplier(projectileDamage);
            float currentProjectileDistance = ApplyRangeMultiplier(projectileDistance);
            float currentProjectileSpeed = ApplyAttackSpeedMultiplier(projectileThrowSpeed);
            float currentKnockbackForce = ApplyKnockbackMultiplier(knockbackForce);
            
            projectileScript.Initialize(lastMoveDirection, this, currentProjectileSpeed, currentProjectileDistance, currentProjectileDamage, currentKnockbackForce, knockbackDuration);
        }
        
        //Makes sure attack is off until projectile is picked up
        hasProjectile = false;
        canPrimaryAttack = false;
    }
    
    //Method used by ProjectilePickup
    public void OnProjectilePickedUp()
    {
        Debug.Log("Projectile retrieved! Attacks re-enabled!");
        hasProjectile = true;
        canPrimaryAttack = true;
        activeProjectile = null;
    }
    
    //Method used by ProjectilePickup to trigger on-hit events
    public void TriggerProjectileHit(GameObject enemy)
    {
        TriggerEnemyHit(enemy);
    }
    
    private void SpawnSlashVFX(int slashNumber)
    {
        float currentRange = ApplyRangeMultiplier(slashRange);
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        
        //Alternate slash direction for visual variety
        float startAngleOffset = (slashNumber == 1) ? slashArc / 2f : -slashArc / 2f;
        float endAngleOffset = (slashNumber == 1) ? -slashArc / 2f : slashArc / 2f;
        
        //Create slash line object
        GameObject slashObj = new GameObject($"SlashVFX_{slashNumber}");
        slashObj.transform.position = attackPoint.position;
        
        LineRenderer line = slashObj.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startWidth = slashWidth;
        line.endWidth = slashWidth * 0.3f;
        line.startColor = slashColor;
        line.endColor = new Color(slashColor.r, slashColor.g, slashColor.b, 0.3f);
        line.sortingOrder = 100;
        line.positionCount = slashSegments;
        
        for (int i = 0; i < slashSegments; i++)
        {
            float t = (float)i / (slashSegments - 1);
            float currentAngleOffset = Mathf.Lerp(startAngleOffset, endAngleOffset, t);
            float angle = (facingAngle + currentAngleOffset) * Mathf.Deg2Rad;
            
            float radius = currentRange * (0.4f + t * 0.6f);
            
            Vector3 point = attackPoint.position + new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0
            );
            line.SetPosition(i, point);
        }
        
        StartCoroutine(FadeSlashVFX(slashObj, line));
    }
    
    private IEnumerator FadeSlashVFX(GameObject slashObj, LineRenderer line)
    {
        float elapsed = 0f;
        Color startColorBegin = line.startColor;
        Color endColorBegin = line.endColor;
        float startWidthBegin = line.startWidth;
        float endWidthBegin = line.endWidth;
        
        while (elapsed < slashFadeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slashFadeTime;
            
            line.startColor = new Color(startColorBegin.r, startColorBegin.g, startColorBegin.b, startColorBegin.a * (1f - t));
            line.endColor = new Color(endColorBegin.r, endColorBegin.g, endColorBegin.b, endColorBegin.a * (1f - t));
            
            line.startWidth = startWidthBegin * (1f - t * 0.5f);
            line.endWidth = endWidthBegin * (1f - t * 0.5f);
            
            yield return null;
        }
        
        Destroy(slashObj);
    }
    
    //Visual debug on editor
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos || attackPoint == null) return;
        
        float currentSlashRange = ApplyRangeMultiplier(slashRange);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(attackPoint.position, currentSlashRange);
        
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        Vector3 leftBound = Quaternion.Euler(0, 0, facingAngle - slashArc / 2f) * Vector3.right * currentSlashRange;
        Vector3 rightBound = Quaternion.Euler(0, 0, facingAngle + slashArc / 2f) * Vector3.right * currentSlashRange;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + leftBound);
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + rightBound);
        
        if (hasProjectile)
        {
            //Show current projectile distance with multipliers applied
            float currentProjectileDistance = ApplyRangeMultiplier(projectileDistance);
            
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)lastMoveDirection * currentProjectileDistance);
        }
    }
}
