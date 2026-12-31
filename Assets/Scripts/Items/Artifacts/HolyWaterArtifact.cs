using UnityEngine;

public class HolyWaterArtifact : ArtifactBase
{
    [SerializeField] float healChance = 0.05f;
    [SerializeField] float healAmount = 10f;
    [SerializeField] float healRange = 20f;


    protected override void Awake()
    {
        base.Awake();

        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Holy Water";
        }

        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have a {healChance * 100}% chance to you and those nearby.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled += OnEnemyKilled;
        Debug.Log($"[Holy Water] Applied to {player.name}. Killing enemies restores {healAmount} HP!");
    }

    protected override void RemoveEffect(GameObject player)
    {
        EnemyKillTracker.OnEnemyKilled -= OnEnemyKilled;
        Debug.Log($"[Holy Water] Removed from {player.name}.");
    }

    private void OnEnemyKilled(GameObject enemy, GameObject killer)
    {
        if (killer == null || killer != currentPlayer) return;

        float roll = Random.value;
        if(roll > healChance) return;

        HealthSystem[] allies = FindObjectsOfType<HealthSystem>();
        foreach (HealthSystem ally in allies)
        {
            float distance = Vector3.Distance(killer.transform.position, ally.transform.position);
            if (distance <= healRange && !ally.IsDead)
            {
                ally.Heal(healAmount);
                Debug.Log($"[Holy Water] {ally.gameObject.name} restored {healAmount} HP from {killer.name}'s kill!");
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
