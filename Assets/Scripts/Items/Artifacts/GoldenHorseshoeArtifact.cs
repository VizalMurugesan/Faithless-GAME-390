using UnityEngine;

public class GoldenHorseshoeArtifact : ArtifactBase
{
    [Header("Golden Horseshoe Settings")]
    [SerializeField] private float healthPerKill = 5f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Golden Horseshoe";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Restore {healthPerKill} HP for each enemy killed.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled += OnEnemyKilled;
        Debug.Log($"[Golden Horseshoe] Applied to {player.name}. Killing enemies restores {healthPerKill} HP!");
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
        Debug.Log($"[Golden Horseshoe] Removed from {player.name}.");
    }
    
    private void OnEnemyKilled(GameObject enemy, GameObject killer)
    {
        if (killer == null || killer != currentPlayer) return;
        
        HealthSystem killerHealth = killer.GetComponent<HealthSystem>();
        if (killerHealth != null && !killerHealth.IsDead)
        {
            killerHealth.Heal(healthPerKill);
            Debug.Log($"[Golden Horseshoe] {killer.name} restored {healthPerKill} HP from killing {enemy.name}!");
        }
    }
    
    public void SetHealthPerKill(float amount)
    {
        healthPerKill = Mathf.Max(0f, amount);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
    }
}

