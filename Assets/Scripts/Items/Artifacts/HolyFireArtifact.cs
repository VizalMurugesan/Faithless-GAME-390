using UnityEngine;

public class HolyFireArtifact : ArtifactBase
{
    [SerializeField] float burnDuration = 4f;
    [SerializeField] float burnDamagePerTick = 3f;
    [SerializeField] float burnInterval = 1f;
    [SerializeField] float burnChance = 0.30f;

    private AttackBase playerAttack;

    protected override void Awake()
    {
        base.Awake();

        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Holy Fire";
        }

        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have a {burnChance * 100}% chance to set enemies ablaze.";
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

    private void OnEnemyHit(GameObject enemy)
    {
        if (enemy == null) return;

        float roll = Random.value;
        if (roll <= burnChance)
        {
            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.ApplyBurn(burnDuration, burnInterval, burnDamagePerTick);
                Debug.Log($"[Holy Fire] Set {enemy.name} ablaze for {burnDuration}! ({burnDamagePerTick} DPS)");
            }
        }
    }

    public void SetBurnChance(float chance)
    {
        burnChance = Mathf.Clamp01(chance);
    }

    public void SetBurnDamage(float damagePerSecond)
    {
        burnDamagePerTick = Mathf.Max(0f, damagePerSecond);
    }

    public void SetBurnDuration(float duration)
    {
        burnDuration = Mathf.Max(0f, duration);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
        }
    }
}
