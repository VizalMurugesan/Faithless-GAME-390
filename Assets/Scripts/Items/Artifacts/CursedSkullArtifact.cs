using UnityEngine;

public class CursedSkullArtifact : ArtifactBase
{
    [Header("Cursed Skull Settings")]
    [SerializeField] private float healthCostPerAttack = 2f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDamage = 15f;
    
    [Header("Explosion VFX (Optional)")]
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private float explosionVFXDuration = 0.5f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask enemyLayer;
    
    private AttackBase playerAttack;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Cursed Skull";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Enemies explode on death, but attacks consume {healthCostPerAttack} HP.";
        }
        
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask("Enemy");
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled += OnEnemyKilled;
        
        playerAttack = player.GetComponent<AttackBase>();
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed += OnPlayerAttacked;
            Debug.Log($"[Cursed Skull] Applied to {player.name}. Attacks cost {healthCostPerAttack} HP, enemies explode on death!");
        }
        else
        {
            Debug.LogWarning($"[Cursed Skull] Could not find AttackBase on {player.name}!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
        
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed -= OnPlayerAttacked;
        }
        
        playerAttack = null;
        
        Debug.Log($"[Cursed Skull] Removed from {player.name}.");
    }
    
    private void OnPlayerAttacked()
    {
        if (currentPlayer == null) return;
        
        HealthSystem playerHealth = currentPlayer.GetComponent<HealthSystem>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(healthCostPerAttack);
            Debug.Log($"[Cursed Skull] {currentPlayer.name} lost {healthCostPerAttack} HP from attacking!");
        }
    }
    
    private void OnEnemyKilled(GameObject enemy, GameObject killer)
    {
        if (killer == null || killer != currentPlayer) return;
        if (enemy == null) return;
        
        Vector3 explosionPosition = enemy.transform.position;
        
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(explosionPosition, explosionRadius, enemyLayer);
        
        int enemiesHit = 0;
        
        foreach (var enemyCollider in enemiesInRange)
        {
            if (enemyCollider.gameObject == enemy) continue;
            
            HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                enemyHealth.TakeDamage(explosionDamage);
                enemiesHit++;
                Debug.Log($"[Cursed Skull Explosion] {enemyCollider.name} took {explosionDamage} damage from explosion!");
            }
        }
        
        if (enemiesHit > 0)
        {
            Debug.Log($"[Cursed Skull] {enemy.name} exploded and hit {enemiesHit} enemies!");
        }
        
        //Handle VFX
        if (explosionVFXPrefab != null)
        {
            GameObject vfx = Instantiate(explosionVFXPrefab, explosionPosition, Quaternion.identity);
            
            ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            
            Destroy(vfx, explosionVFXDuration);
        }
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
        
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed -= OnPlayerAttacked;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || currentPlayer == null) return;
        
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
        Gizmos.DrawWireSphere(currentPlayer.transform.position, explosionRadius);
    }
}

