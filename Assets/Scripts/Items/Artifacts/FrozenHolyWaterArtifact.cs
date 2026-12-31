using UnityEngine;

public class FrozenHolyWaterArtifact : ArtifactBase
{
    [SerializeField] float freezeChance = 0.30f;
    [SerializeField] float freezeDuration = 3f;
    [SerializeField] float lifeStealAmountPerTick = 5f;
    [SerializeField] float lifeStealTickInterval = 1f;
    HealthSystem healthSystem;

    private AttackBase playerAttack;

    protected override void Awake()
    {
        base.Awake();

        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Frozen Holy Water";
        }

        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have a {freezeChance * 100}% chance to freeze enemies and steal their life force.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();

        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit += OnEnemyHit;
            Debug.Log($"[Holy Fire] Applied to {player.name}. Enemies may be set ablaze on hit!");
        }
        else
        {
            Debug.LogWarning($"[Holy Fire] Player {player.name} has no AttackBase component!");
        }
    }

    protected override void RemoveEffect(GameObject player)
    {
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
            Debug.Log($"[Holy Fire] Removed from {player.name}.");
        }

        playerAttack = null;
    }

    void OnEnemyHit(GameObject enemy)
    {
        if (enemy == null) return;

        float roll = Random.value;
        if (roll <= freezeChance)
        {
            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.ApplyFreeze(freezeDuration, lifeStealTickInterval, lifeStealAmountPerTick, healthSystem);
                Debug.Log($"[Frozen Holy Water] froze {enemy.name} for {freezeDuration}! ({lifeStealAmountPerTick} DPS)");
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthSystem = currentPlayer.GetComponent<HealthSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
