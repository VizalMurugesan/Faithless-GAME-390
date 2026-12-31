using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class UrbanExplorerAttack : AttackBase
{
    [Header("Attack Settings")]
    public float damage = 15f;
    [SerializeField] private float attackRange = 2f;
    //Degrees of the attack arc
    [SerializeField] private float attackArc = 120f;
    public float attackCooldown = 0.8f;
    
    [Header("Sweep Settings")]
    //Number of "slices" performed
    [SerializeField] private int sweepSteps = 5;
    //Duration of the sweep
    [SerializeField] private float sweepDuration = 0.3f;
    
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 1f;
    [SerializeField] private float knockbackDuration = 0.2f;
    
    [Header("References")]
    [SerializeField] private Transform attackPoint;
    
    //For visualization as of right now, can be removed
    [Header("VFX")]
    [SerializeField] private bool showSlashVFX = true;
    [SerializeField] private Color slashColor = new Color(1f, 1f, 1f, 0.6f);
    [SerializeField] private float slashWidth = 0.12f;
    [SerializeField] private int slashSegments = 18;
    
    private bool canAttack = true;
    private bool isAttacking = false;
    
    protected override void Awake()
    {
        base.Awake();
        
        //Make an attack point in front of the player
        if (attackPoint == null)
        {
            GameObject attackPointObj = new GameObject("AttackPoint");
            attackPoint = attackPointObj.transform;
            attackPoint.parent = transform;
            attackPoint.localPosition = new Vector3(0, -0.5f, 0); //Slightly in front
        }

        //Setup simple slash VFX for visual feedback - We can remove this, I have it here for test purposes
        if (showSlashVFX && slashLine == null)
        {
            GameObject vfxObj = new GameObject("SlashVFX");
            vfxObj.transform.SetParent(transform);
            slashLine = vfxObj.AddComponent<LineRenderer>();
            slashLine.useWorldSpace = true;
            slashLine.material = new Material(Shader.Find("Sprites/Default"));
            slashLine.startWidth = slashWidth;
            slashLine.endWidth = slashWidth;
            slashLine.startColor = slashColor;
            slashLine.endColor = slashColor;
            slashLine.sortingOrder = 1000;
            slashLine.enabled = false;
        }
    }
    
    protected override void Update()
    {
        base.Update(); //Handles TrackFacingDirection()
    }
    
    //Called automatically by PlayerInput when Attack action is triggered
    public override void Attack(InputAction.CallbackContext context)
    {
        //Debug
        Debug.Log("Attack button pressed!");

        if (canAttack && !isAttacking)
        {
            PlayAtttackSFX();
            StartCoroutine(PerformSweepAttack());
        }
    }
    
    private IEnumerator PerformSweepAttack()
    {
        isAttacking = true;
        canAttack = false;
        if (anim != null)
            anim.TriggerAttacking();

        //Trigger attack performed event for artifacts
        TriggerAttackPerformed();
        
        //Get the angle of the player's facing direction
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        
        //Apply range multiplier from items
        float currentRange = ApplyRangeMultiplier(attackRange);
        
        //Show VFX
        StartCoroutine(ShowSlash(facingAngle, currentRange));
        
        //Find all enemies in range
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, currentRange, enemyLayer);
        
        //Filter enemies that are within the attack arc
        List<EnemyHitInfo> enemiesInArc = new List<EnemyHitInfo>();
        
        foreach (var enemyCollider in hitEnemies)
        {
            Vector2 directionToEnemy = (enemyCollider.transform.position - attackPoint.position).normalized;
            float angleToEnemy = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg;
            
            //Calculate angle difference
            float angleDifference = Mathf.DeltaAngle(facingAngle, angleToEnemy);
            
            //Check if enemy is within the attack arc
            if (Mathf.Abs(angleDifference) <= attackArc / 2f)
            {
                enemiesInArc.Add(new EnemyHitInfo
                {
                    collider = enemyCollider,
                    angle = angleDifference
                });
            }
        }
        
        //Sort enemies from left to right (negative angle to positive angle)
        enemiesInArc = enemiesInArc.OrderBy(e => e.angle).ToList();
        
        //Apply damage multiplier from items
        float currentDamage = ApplyDamageMultiplier(damage);
        
        //Apply attack speed multiplier to sweep duration (faster attack speed = shorter duration)
        float currentSweepDuration = ApplyAttackSpeedMultiplier(sweepDuration);
        
        //Perform sweeping damage over time
        if (enemiesInArc.Count > 0)
        {
            float delayBetweenHits = currentSweepDuration / Mathf.Max(enemiesInArc.Count, sweepSteps);
            
            foreach (var enemyInfo in enemiesInArc)
            {
                //Check if enemy still exists (not destroyed mid-sweep)
                if (enemyInfo.collider == null) continue;
                
                //Deal damage to enemy
                HealthSystem enemyHealth = enemyInfo.collider.GetComponent<HealthSystem>();
                if (enemyHealth != null && !enemyHealth.IsDead)
                {
                    enemyHealth.TakeDamage(currentDamage, gameObject);
                    Debug.Log($"Urban Explorer hit {enemyInfo.collider.name} for {currentDamage} damage!");
                    
                    //Trigger on-hit event for artifacts
                    TriggerEnemyHit(enemyInfo.collider.gameObject);
                    
                    //Apply knockback and hit flash
                    EnemyBase enemyBase = enemyInfo.collider.GetComponent<EnemyBase>();
                    if (enemyBase != null)
                    {
                        Vector2 directionToEnemy = (enemyInfo.collider.transform.position - attackPoint.position).normalized;
                        float currentKnockbackForce = ApplyKnockbackMultiplier(knockbackForce);
                        enemyBase.ApplyKnockback(directionToEnemy, currentKnockbackForce, knockbackDuration);
                        enemyBase.TriggerHitFlash();
                    }
                }
                
                //Delay
                yield return new WaitForSeconds(delayBetweenHits);
            }
        }
        
        isAttacking = false;
        
        //Apply attack speed multiplier from items (faster attack speed = shorter cooldown)
        float currentCooldown = ApplyAttackSpeedMultiplier(attackCooldown);
        
        //Start cooldown
        yield return new WaitForSeconds(currentCooldown);
        canAttack = true;
    }
    
    
    //Slash VFX in game
    private LineRenderer slashLine;
    
    private IEnumerator ShowSlash(float facingAngle, float range)
    {
        if (!showSlashVFX || slashLine == null) yield break;
        DrawArcPoints(facingAngle, range);
        slashLine.enabled = true;
        
        //Apply attack speed multiplier to VFX duration
        float currentSweepDuration = ApplyAttackSpeedMultiplier(sweepDuration);
        yield return new WaitForSeconds(currentSweepDuration);
        slashLine.enabled = false;
    }
    
    private void DrawArcPoints(float facingAngle, float range)
    {
        if (slashLine == null || attackPoint == null) return;
        float halfArc = attackArc / 2f;
        slashLine.positionCount = slashSegments + 1;
        for (int i = 0; i <= slashSegments; i++)
        {
            float t = (float)i / slashSegments;
            float angle = facingAngle - halfArc + t * attackArc;
            Vector3 dir = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0f);
            slashLine.SetPosition(i, attackPoint.position + dir * range);
        }
    }
    
    //Helper struct to store enemy info
    private struct EnemyHitInfo
    {
        public Collider2D collider;
        public float angle;
    }
    
    //Visualize attack range in editor
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos || attackPoint == null) return;
        
        //Show current range with multipliers applied
        float currentRange = ApplyRangeMultiplier(attackRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, currentRange);
        
        float facingAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        Vector3 leftBound = Quaternion.Euler(0, 0, facingAngle - attackArc / 2f) * Vector3.right * currentRange;
        Vector3 rightBound = Quaternion.Euler(0, 0, facingAngle + attackArc / 2f) * Vector3.right * currentRange;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + leftBound);
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + rightBound);
    }


}
