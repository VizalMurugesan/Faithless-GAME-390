using UnityEngine;

public class LuckyBulletArtifact : ArtifactBase
{
    [Header("Lucky Bullet Settings")]
    [SerializeField] private float healChance = 0.2f;
    [SerializeField] private float healthRestored = 20f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Lucky Bullet";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Kills have a {healChance * 100}% chance to restore {healthRestored} HP.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled += OnEnemyKilled;
        Debug.Log($"[Lucky Bullet] Applied to {player.name}. Kills may restore {healthRestored} HP!");
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
        Debug.Log($"[Lucky Bullet] Removed from {player.name}.");
    }
    
    private void OnEnemyKilled(GameObject enemy, GameObject killer)
    {
        if (killer == null || killer != currentPlayer) return;
        
        float roll = Random.value;
        if (roll <= healChance)
        {
            HealthSystem killerHealth = killer.GetComponent<HealthSystem>();
            if (killerHealth != null && !killerHealth.IsDead)
            {
                killerHealth.Heal(healthRestored);
                Debug.Log($"[Lucky Bullet] Lucky! {killer.name} restored {healthRestored} HP from killing {enemy.name}!");
            }
        }
    }
    
    public void SetHealChance(float chance)
    {
        healChance = Mathf.Clamp01(chance);
    }
    
    public void SetHealthRestored(float amount)
    {
        healthRestored = Mathf.Max(0f, amount);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
    }
}


