using UnityEngine;

public class KeymastersRingArtifact : ArtifactBase
{
    [Header("Keymaster's Ring Settings")]
    [SerializeField] private float healChance = 0.30f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Keymaster's Ring";
        }
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "Opening doors has a 30% chance to heal all allies to 100% health.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        Door.OnDoorOpened -= OnDoorOpened;
        Door.OnDoorOpened += OnDoorOpened;
        Debug.Log($"[Keymaster's Ring] Applied to {player.name}. Doors may heal all allies!");
    }

    protected override void RemoveEffect(GameObject player)
    {
        Door.OnDoorOpened -= OnDoorOpened;
        Debug.Log($"[Keymaster's Ring] Removed from {player.name}.");
    }

    private void OnDoorOpened(GameObject playerWhoOpened)
    {
        if (playerWhoOpened != currentPlayer) return;
        
        float roll = Random.value;
        Debug.Log($"[Keymaster's Ring] Door opened! Roll: {roll:F2} (need < {healChance:F2})");
        
        if (roll < healChance)
        {
            HealAllAllies();
        }
    }

    private void HealAllAllies()
    {
        Debug.Log("[Keymaster's Ring] Heal triggered! Healing all allies to full health!");
        
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (var player in players)
        {
            HealthSystem health = player.GetComponent<HealthSystem>();
            if (health != null && !health.IsDead)
            {
                health.Heal(health.MaxHealth);
                Debug.Log($"[Keymaster's Ring] Healed {player.name} to full health!");
            }
        }
    }

    protected override void OnDestroy()
    {
        Door.OnDoorOpened -= OnDoorOpened;
        base.OnDestroy();
    }
}

