using UnityEngine;

public class CommunionBread : ArtifactBase
{
    [Header("Variables")]
    [SerializeField] private float percentageIncrease = 0.40f;

    private float addedHealthAmount;

    protected override void Awake()
    {
        base.Awake();
        artifactName = "Communion Bread";
        artifactDescription = "Increases Max Health by 40%.";
    }

    protected override void ApplyEffect(GameObject player)
    {
        Debug.Log("applied affect");
        HealthSystem health = player.GetComponent<HealthSystem>();

        if (health != null)
        {
            addedHealthAmount = health.MaxHealth * percentageIncrease;
            Debug.Log($"{health.maxHealth}");
            health.SetMaxHealth(health.MaxHealth + addedHealthAmount, false);
            Debug.Log($"{health.maxHealth}");
            //health.Heal(addedHealthAmount);
        }
    }

    protected override void RemoveEffect(GameObject player)
    {
        HealthSystem health = player.GetComponent<HealthSystem>();

        if (health != null)
        {
            health.SetMaxHealth(health.MaxHealth - addedHealthAmount, false);
        }
    }
}