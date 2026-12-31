using UnityEngine;

public class RosaryArtifact : ArtifactBase
{
    [Header("Rosary Settings")]
    [SerializeField] private float damageBonus = 0.2f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Rosary";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Increases damage by {damageBonus * 100}%.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        AttackBase attack = player.GetComponent<AttackBase>();
        
        if (attack != null)
        {
            attack.AddDamageMultiplier(damageBonus);
            Debug.Log($"[Rosary] Applied +{damageBonus * 100}% damage to {player.name}. New multiplier: {attack.GetDamageMultiplier()}x");
        }
        else
        {
            Debug.LogWarning($"[Rosary] Player {player.name} has no AttackBase component!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        AttackBase attack = player.GetComponent<AttackBase>();
        
        if (attack != null)
        {
            attack.AddDamageMultiplier(-damageBonus);
            Debug.Log($"[Rosary] Removed +{damageBonus * 100}% damage from {player.name}. New multiplier: {attack.GetDamageMultiplier()}x");
        }
        else
        {
            Debug.LogWarning($"[Rosary] Player {player.name} has no AttackBase component!");
        }
    }
}

