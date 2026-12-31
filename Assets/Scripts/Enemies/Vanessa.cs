using System.Collections;
using UnityEngine;

public class Vanessa : EnemyBase
{
    [SerializeField] private ArchdemonAnim anim;

    [Header("Kidnap Attack")]
    [SerializeField] private float kidnapRadius = 2f;
    [SerializeField] private float kidnapDuration = 3f;
    [SerializeField] private float kidnapDamageInterval = 0.5f;
    [SerializeField] private float kidnapDamage = 8f;

    [Header("Doll Spawn Attack")]
    [SerializeField] private GameObject dollPrefab;
    [SerializeField] private int minDollsToSpawn = 3;
    [SerializeField] private int maxDollsToSpawn = 6;
    [SerializeField] private float dollSpawnRadius = 4f;
    [SerializeField] private float dollSpawnConeAngle = 90f;
    [SerializeField] private float dollSpawnCooldown = 8f;

    [Header("Movement Stats")]
    [SerializeField] private float speed = 4f;

    private bool isKidnapping = false;
    private bool isSpawningDolls = false;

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
        if (isKidnapping || isSpawningDolls) return;

        MoveTowardPlayer();

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < kidnapRadius)
        {
            rb.linearVelocity = Vector2.zero;
            if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }

            if (Random.Range(0, 2) == 0)
            {
                StartCoroutine(KidnapPlayer());
            }
            else
            {
                StartCoroutine(SpawnDolls());
            }
        }
    }

    IEnumerator KidnapPlayer()
    {
        isKidnapping = true;
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(1);

        if (targetPlayer == null) { isKidnapping = false; yield break; }

        PlayerMovement playerMovement = targetPlayer.GetComponent<PlayerMovement>();
        HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();

        if (playerMovement == null || playerHealth == null) { isKidnapping = false; yield break; }

        playerMovement.ActivateFreeze(kidnapDuration);

        float elapsed = 0f;
        while (elapsed < kidnapDuration)
        {
            if (targetPlayer == null || playerHealth.IsDead) break;
            if (healthSystem != null && healthSystem.IsDead) break;

            TriggerAttackSlash();

            float finalDamage = ApplyDamageMultiplier(kidnapDamage);
            playerHealth.TakeDamage(finalDamage);

            yield return new WaitForSeconds(kidnapDamageInterval);
            elapsed += kidnapDamageInterval;
        }

        isKidnapping = false;

        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    IEnumerator SpawnDolls()
    {
        isSpawningDolls = true;
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(0);

        if (dollPrefab == null)
        {
            Debug.LogWarning($"{gameObject.name}: Doll prefab not assigned!");
            isSpawningDolls = false;
            yield break;
        }

        yield return new WaitForSeconds(0.5f);

        int dollCount = Random.Range(minDollsToSpawn, maxDollsToSpawn + 1);

        Vector2 directionToPlayer = Vector2.right;
        if (targetPlayer != null)
        {
            directionToPlayer = ((Vector2)targetPlayer.transform.position - (Vector2)transform.position).normalized;
        }

        float halfCone = dollSpawnConeAngle / 2f;

        for (int i = 0; i < dollCount; i++)
        {
            float angleOffset = Random.Range(-halfCone, halfCone) * Mathf.Deg2Rad;
            float distance = Random.Range(dollSpawnRadius * 0.4f, dollSpawnRadius);

            Vector2 spawnDir = RotateVector(directionToPlayer, angleOffset);
            Vector2 spawnPos = (Vector2)transform.position + spawnDir * distance;

            GameObject doll = Instantiate(dollPrefab, spawnPos, Quaternion.identity);
            doll.layer = gameObject.layer;

            EnemyBase dollEnemy = doll.GetComponent<EnemyBase>();
            if (dollEnemy != null)
            {
                dollEnemy.isAggroed = true;
                dollEnemy.targetPlayer = targetPlayer;
            }
        }

        Debug.Log($"{gameObject.name} spawned {dollCount} dolls!");

        isSpawningDolls = false;

        attackCooldown = ApplyAttackSpeedMultiplier(dollSpawnCooldown);
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private Vector2 RotateVector(Vector2 v, float angleRad)
    {
        float cos = Mathf.Cos(angleRad);
        float sin = Mathf.Sin(angleRad);
        return new Vector2(
            v.x * cos - v.y * sin,
            v.x * sin + v.y * cos
        );
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, kidnapRadius);

        Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, dollSpawnRadius);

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

