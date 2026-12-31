using UnityEngine;

public class CommunionWine : ArtifactBase
{
    [Header("Wine Settings")]
    [SerializeField] private float healthPerTick = 0.1f;
    [SerializeField] private float tickInterval = 1f;

    protected override void Awake()
    {
        base.Awake();
        artifactName = "Communion Wine";
        artifactDescription = "Regenerates health over time.";
    }

    protected override void ApplyEffect(GameObject player)
    {
        isActive = true;
        HealthSystem health = player.GetComponent<HealthSystem>();

        if (health != null)
        {
            health.StartRegeneration(healthPerTick, tickInterval);
        }
    }

    protected override void RemoveEffect(GameObject player)
    {
        HealthSystem health = player.GetComponent<HealthSystem>();

        if (health != null)
        {
            health.StopRegeneration();
        }
    }
}