using UnityEngine;

public class RedWanderingSpiritArtifact : ArtifactBase
{
    [Header("Spirit Settings")]
    [SerializeField] private GameObject spiritPrefab;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float effectChance = 0.25f;
    
    [Header("Burn Settings")]
    [SerializeField] private float burnDuration = 3f;
    [SerializeField] private float burnInterval = 0.5f;
    [SerializeField] private float burnDamage = 3f;
    
    [Header("Movement Settings")]
    [SerializeField] private float wanderRadius = 3f;
    [SerializeField] private float detectionRadius = 4f;
    [SerializeField] private float attackRange = 1f;
    
    [Header("Visual")]
    [SerializeField] private Color spiritColor = new Color(1f, 0.4f, 0.3f, 0.8f);
    
    private GameObject spawnedSpirit;
    private WanderingSpiritController spiritController;

    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Red Wandering Spirit";
        }
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "A spirit that wanders near you, damages enemies and sets them ablaze.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        SpawnSpirit(player);
    }

    protected override void RemoveEffect(GameObject player)
    {
        DespawnSpirit();
    }

    private void SpawnSpirit(GameObject player)
    {
        if (spawnedSpirit != null)
        {
            Destroy(spawnedSpirit);
        }
        
        if (spiritPrefab != null)
        {
            spawnedSpirit = Instantiate(spiritPrefab, player.transform.position + Vector3.up, Quaternion.identity);
        }
        else
        {
            spawnedSpirit = new GameObject("RedWanderingSpirit");
            spawnedSpirit.transform.position = player.transform.position + Vector3.up;
        }
        
        spiritController = spawnedSpirit.GetComponent<WanderingSpiritController>();

        if (spiritController == null)
        {
            spiritController = spawnedSpirit.AddComponent<WanderingSpiritController>();
        }
        
        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        
        ConfigureSpirit(spiritController);
        
        spiritController.Initialize(player.transform, playerHealth);
    }

    private void ConfigureSpirit(WanderingSpiritController controller)
    {
        controller.Configure(
            type: WanderingSpiritController.SpiritType.Red,
            dmg: damage,
            atkCooldown: attackCooldown,
            effectProc: effectChance,
            wanderRad: wanderRadius,
            detectRad: detectionRadius,
            atkRange: attackRange,
            color: spiritColor,
            burnDur: burnDuration,
            burnInt: burnInterval,
            burnDmg: burnDamage
        );
    }

    private void DespawnSpirit()
    {
        if (spiritController != null)
        {
            spiritController.Despawn();
            spiritController = null;
        }
        else if (spawnedSpirit != null)
        {
            Destroy(spawnedSpirit);
        }
        
        spawnedSpirit = null;
    }

    protected override void OnDestroy()
    {
        DespawnSpirit();
        base.OnDestroy();
    }
}