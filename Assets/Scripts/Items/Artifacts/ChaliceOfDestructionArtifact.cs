using UnityEngine;

public class ChaliceOfDestructionArtifact : ArtifactBase
{
    [Header("Chalice Settings")]
    [SerializeField] private float procChance = 0.33f;
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float projectileDamage = 20f;
    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float projectileLifetime = 3f;
    
    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    
    [Header("Layers")]
    [SerializeField] private LayerMask enemyLayer;
    
    private AttackBase playerAttack;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Chalice of Destruction";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "Attacks have a 1/3 chance to fire a projectile at the closest enemy.";
        }
        
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask("Enemy");
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed += OnPlayerAttacked;
            Debug.Log($"[Chalice of Destruction] Applied to {player.name}. Attacks may fire homing projectiles!");
        }
        else
        {
            Debug.LogWarning($"[Chalice of Destruction] Could not find AttackBase on {player.name}!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed -= OnPlayerAttacked;
        }
        
        playerAttack = null;
        
        Debug.Log($"[Chalice of Destruction] Removed from {player.name}.");
    }
    
    private void OnPlayerAttacked()
    {
        if (currentPlayer == null) return;
        
        float roll = Random.value;
        if (roll > procChance) return;
        
        GameObject closestEnemy = FindClosestEnemy();
        if (closestEnemy == null) return;
        
        FireProjectile(closestEnemy);
    }
    
    private GameObject FindClosestEnemy()
    {
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(currentPlayer.transform.position, detectionRadius, enemyLayer);
        
        GameObject closest = null;
        float closestDistance = float.MaxValue;
        
        foreach (var enemyCollider in enemiesInRange)
        {
            HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
            if (enemyHealth == null || enemyHealth.IsDead) continue;
            
            float distance = Vector2.Distance(currentPlayer.transform.position, enemyCollider.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemyCollider.gameObject;
            }
        }
        
        return closest;
    }
    
    private void FireProjectile(GameObject target)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("[Chalice of Destruction] No projectile prefab assigned!");
            return;
        }
        
        Vector2 direction = (target.transform.position - currentPlayer.transform.position).normalized;
        Vector3 spawnPosition = currentPlayer.transform.position + (Vector3)(direction * 0.5f);
        
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }
        
        ChaliceProjectile projScript = projectile.GetComponent<ChaliceProjectile>();
        if (projScript != null)
        {
            projScript.Initialize(projectileDamage, enemyLayer, currentPlayer, target);
        }
        
        Destroy(projectile, projectileLifetime);
        
        Debug.Log($"[Chalice of Destruction] Fired projectile at {target.name}!");
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed -= OnPlayerAttacked;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || currentPlayer == null) return;
        
        Gizmos.color = new Color(0.8f, 0.2f, 1f, 0.3f);
        Gizmos.DrawWireSphere(currentPlayer.transform.position, detectionRadius);
    }
}

