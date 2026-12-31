using UnityEngine;

public class BloodyMary : ArtifactBase
{
    public float healthReductionPercent = .5f;
    public float damageIncreaseMultiplier = 1.5f;
    protected override void ApplyEffect(GameObject player)
    {
        HealthSystem healthSystem = player.GetComponent<HealthSystem>();
        healthSystem.bloodyMaryActive = true;
        healthSystem.SetMaxHealth(healthSystem.maxHealth * healthReductionPercent);
        AttackBase playerAttack = player.GetComponent<AttackBase>();
        playerAttack.AddDamageMultiplier(damageIncreaseMultiplier);
    }

    protected override void RemoveEffect(GameObject player)
    {
        throw new System.NotImplementedException();
    }
}
