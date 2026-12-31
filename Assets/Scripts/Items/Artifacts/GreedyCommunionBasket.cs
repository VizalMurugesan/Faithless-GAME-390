using UnityEngine;

public class GreedyCommunionBasket : ArtifactBase
{
    public float healthIncreasePercent = 5f;
    public float speedIncreasePercent = 5f;
    public float damageIncreasePercent = 5f;
    public float attackSpeedIncreasePercent = 2f;

    public override void GreedyBasketEffect(GameObject player)
    {
        int randInt = Random.Range(1, 5);

        switch (randInt)
        {
            case 0:
                HealthSystem hp = player.GetComponent<HealthSystem>();
                float healthIncrease = hp.maxHealth * (healthIncreasePercent / 100f);
                hp.SetMaxHealth(hp.maxHealth + healthIncrease);
                Debug.Log($"[Greedy Communion Basket] Increased Max Health by {healthIncreasePercent}%");
                break;
            case 1:
                PlayerMovement mc = player.GetComponent<PlayerMovement>();
                float speedIncrease = mc.walkSpeed * (speedIncreasePercent / 100f);
                mc.walkSpeed += speedIncrease;
                float runSpeedIncrease = mc.sprintSpeed * (speedIncreasePercent / 100f);
                mc.sprintSpeed += runSpeedIncrease;
                Debug.Log($"[Greedy Communion Basket] Increased Move Speed by {speedIncreasePercent}%");
                break;
            case 2:
                AttackBase attackBaseDamage = player.GetComponent<AttackBase>();
                attackBaseDamage.AddDamageMultiplier((damageIncreasePercent / 100f));
                break;
            case 3:
                AttackBase attackBase = player.GetComponent<AttackBase>();
                attackBase.AddAttackSpeedMultiplier((attackSpeedIncreasePercent / 100f));
                break;

        }
    }

    protected override void RemoveEffect(GameObject player)
    {
        throw new System.NotImplementedException();
    }

    protected override void ApplyEffect(GameObject player)
    {
        throw new System.NotImplementedException();
    }
}
