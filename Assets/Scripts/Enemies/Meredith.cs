using System.Collections;
using UnityEngine;

public class Meredith : EnemyBase
{
    [SerializeField] private ArchdemonAnim anim;

    [Header("Knockback Scream")]
    [SerializeField] private float screamRadius = 5f;
    [SerializeField] private float screamConeAngle = 60f;
    [SerializeField] private float screamDamage = 20f;
    [SerializeField] private float screamKnockbackForce = 12f;
    [SerializeField] private float screamKnockbackDuration = 0.4f;

    [Header("Spawn Scream")]
    [SerializeField] private GameObject[] spawnableEnemyPrefabs;
    [SerializeField] private int enemiesToSpawn = 3;
    [SerializeField] private float spawnRadius = 3f;

    [Header("Movement Stats")]
    [SerializeField] private float speed = 4f;

    [Header("Attack Ranges")]
    [SerializeField] private float aggroAttackRange = 5f;

    private bool isScreaming = false;
    private bool isSpawning = false;

    public void Start()
    {
        rank = "Archdemon";
        maxAttackCooldown = 1f;
        attackCooldown = maxAttackCooldown;
    }

    protected override void Awake()
    {
        base.Awake();
    }

    public override void TakeDecision()
    {
        if (!CanAct()) return;

        if (isAggroed)
        {
            Aggro();
        }
        else
        {
            Idle();
        }
    }

    private void Idle()
    {

    }

    private void Aggro()
    {
        if (isScreaming || isSpawning) return;

        MoveTowardPlayer();

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < aggroAttackRange)
        {
            rb.linearVelocity = Vector2.zero;
            if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }

            if (Random.Range(0, 2) == 0)
            {
                StartCoroutine(KnockbackScream());
            }
            else
            {
                StartCoroutine(SpawnScream());
            }
        }
    }

    IEnumerator KnockbackScream()
    {
        isScreaming = true;
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(0);

        yield return new WaitForSeconds(0.3f);

        TriggerAttackSlash();

        Vector2 facingDirection = Vector2.right;
        if (targetPlayer != null)
        {
            facingDirection = ((Vector2)targetPlayer.transform.position - (Vector2)transform.position).normalized;
        }

        float halfCone = screamConeAngle / 2f;

        Collider2D[] playersInRange = Physics2D.OverlapCircleAll(transform.position, screamRadius, LayerMask.GetMask("Player"));

        foreach (Collider2D playerCollider in playersInRange)
        {
            Vector2 dirToPlayer = ((Vector2)playerCollider.transform.position - (Vector2)transform.position).normalized;
            float angle = Vector2.Angle(facingDirection, dirToPlayer);

            if (angle > halfCone) continue;

            HealthSystem playerHealth = playerCollider.GetComponent<HealthSystem>();
            if (playerHealth != null && !playerHealth.IsDead)
            {
                float finalDamage = ApplyDamageMultiplier(screamDamage);
                playerHealth.TakeDamage(finalDamage);
                Debug.Log($"{gameObject.name} scream hit {playerCollider.name} for {finalDamage} damage!");
            }

            Rigidbody2D playerRb = playerCollider.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                StartCoroutine(PlayerKnockback(playerRb, dirToPlayer));
            }
        }

        isScreaming = false;

        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private IEnumerator PlayerKnockback(Rigidbody2D playerRb, Vector2 direction)
    {
        float elapsed = 0f;
        while (elapsed < screamKnockbackDuration)
        {
            if (playerRb == null) yield break;

            float remainingTime = screamKnockbackDuration - elapsed;
            float slowdownFactor = remainingTime / screamKnockbackDuration;
            playerRb.linearVelocity = direction.normalized * screamKnockbackForce * slowdownFactor;

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }
    }

    IEnumerator SpawnScream()
    {
        isSpawning = true;
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(1);

        if (spawnableEnemyPrefabs == null || spawnableEnemyPrefabs.Length == 0)
        {
            Debug.LogWarning($"{gameObject.name}: No spawnable enemy prefabs assigned!");
            isSpawning = false;
            yield break;
        }

        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            int randomIndex = Random.Range(0, spawnableEnemyPrefabs.Length);
            GameObject prefab = spawnableEnemyPrefabs[randomIndex];

            if (prefab == null) continue;

            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(spawnRadius * 0.4f, spawnRadius);
            Vector2 spawnPos = (Vector2)transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            enemy.layer = gameObject.layer;

            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.isAggroed = true;
                enemyBase.targetPlayer = targetPlayer;
            }
        }

        Debug.Log($"{gameObject.name} spawn-screamed {enemiesToSpawn} enemies!");

        isSpawning = false;

        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, screamRadius);

        Gizmos.color = new Color(0.5f, 0f, 0.5f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, spawnRadius);

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, aggroAttackRange);

        if (CurrentPath == null || CurrentPath.Count == 0)
            return;

        Gizmos.color = Color.red;

        foreach (Node node in CurrentPath)
        {
            Gizmos.DrawSphere(HellModeInfo.Instance.pathFinder.tileManager.grid.CellToWorld(node.Cell), 0.2f);
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < CurrentPath.Count - 1; i++)
        {
            Gizmos.DrawLine(CurrentPath[i].WorldPos, CurrentPath[i + 1].WorldPos);
        }

        if (targetPlayer != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(targetPlayer.transform.position, 0.25f);
        }
    }
}

