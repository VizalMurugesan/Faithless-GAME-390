using UnityEngine;

public class AccelerantSpiritsArtifact : ArtifactBase
{
    [Header("Accelerant Spirits Settings")]
    [SerializeField] private float attackSpeedBonus = 0.25f;
    
    private AttackBase playerAttack;

    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Accelerant Spirits";
        }
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "Provides +25% attack speed.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        
        if (playerAttack != null)
        {
            playerAttack.AddAttackSpeedMultiplier(attackSpeedBonus);
        }
    }

    protected override void RemoveEffect(GameObject player)
    {
        if (playerAttack != null)
        {
            playerAttack.AddAttackSpeedMultiplier(-attackSpeedBonus);
            Debug.Log($"[Accelerant Spirits] Removed attack speed bonus from {player.name}");
            playerAttack = null;
        }
    }
}

