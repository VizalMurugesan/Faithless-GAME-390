using UnityEngine;

public class CorruptedCloakArtifact : ArtifactBase
{
    [Header("Corrupted Cloak Settings")]
    [SerializeField] private float poisonChance = 0.2f;
    [SerializeField] private float poisonDamagePerSecond = 1.5f;
    [SerializeField] private float poisonDuration = 5f;
    
    private AttackBase playerAttack;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Corrupted Cloak";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have a {poisonChance * 100}% chance to poison enemies.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit += OnEnemyHit;
            Debug.Log($"[Corrupted Cloak] Applied to {player.name}. Enemies may be poisoned on hit!");
        }
        else
        {
            Debug.LogWarning($"[Corrupted Cloak] Player {player.name} has no AttackBase component!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
            Debug.Log($"[Corrupted Cloak] Removed from {player.name}.");
        }
        
        playerAttack = null;
    }
    
    private void OnEnemyHit(GameObject enemy)
    {
        if (enemy == null) return;
        
        float roll = Random.value;
        if (roll <= poisonChance)
        {
            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.ApplyPoison(poisonDamagePerSecond, poisonDuration);
                Debug.Log($"[Corrupted Cloak] Poisoned {enemy.name} for {poisonDuration}! ({poisonDamagePerSecond} DPS)");
            }
        }
    }
    
    public void SetPoisonChance(float chance)
    {
        poisonChance = Mathf.Clamp01(chance);
    }
    
    public void SetPoisonDamage(float damagePerSecond)
    {
        poisonDamagePerSecond = Mathf.Max(0f, damagePerSecond);
    }
    
    public void SetPoisonDuration(float duration)
    {
        poisonDuration = Mathf.Max(0f, duration);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
        }
    }
}


