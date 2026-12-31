using System.Collections;
using UnityEngine;

public class Richter : EnemyBase
{
    [SerializeField] private ArchdemonAnim anim;

    [SerializeField] private float approachRadius = 2f;

    [Header("Hellfire Stats")]
    [SerializeField] GameObject hellFireCircle;
    [SerializeField] private float hellFireDamage = 20f;
    [SerializeField] private float hellFireRadius = 1f;
    [SerializeField] private int hellFireAmount = 3;
    [SerializeField] private float hellFireCooldown = 1f;

    [Header("Fireball Stats")]
    [SerializeField] RichterFireball fireBall;
    [SerializeField] Transform fireballSpawn;

    [Header("Movement Stats")]
    [SerializeField] private float speed = 6f;

    [Header("Telegraph effects")]
    [SerializeField] private ParticleSystem roarEffect;

    private GameObject player;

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
        MoveTowardPlayer();

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < approachRadius)
        {
            rb.linearVelocity = Vector2.zero;
            if (Random.Range(0, 2) == 0)
            {
                if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
                StartCoroutine(SpawnHellfire());
            }
            else
            {
                if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
                StartCoroutine(PlayTelegraph());
            }
        }
    }

    IEnumerator SpawnHellfire()
    {
        if (anim != null) anim.TriggerAttack(1);
        float finalDamage = ApplyDamageMultiplier(hellFireDamage);

        for (int i = 0; i < hellFireAmount; i++)
        {
            PlayAttackSFX();
            GameObject fireCircle = Instantiate(hellFireCircle, targetPlayer.transform.position, Quaternion.identity);
            fireCircle.transform.localScale = new Vector2(hellFireRadius, hellFireRadius);
            Destroy(fireCircle, 2f);
            yield return new WaitForSeconds(1f);

            Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(targetPlayer.transform.position, hellFireRadius, LayerMask.GetMask("Player"));
            foreach (Collider2D playerCollider in hitPlayers)
            {
                HealthSystem playerHealth = playerCollider.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                }
            }
            yield return new WaitForSeconds(hellFireCooldown);
        }

        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
    }

    IEnumerator PlayTelegraph()
    {
        if (anim != null) anim.TriggerAttack(0);
        roarEffect.Play();
        yield return new WaitForSeconds(roarEffect.main.duration);
        FireBall();
    }

    private void FireBall()
    {        
        if (attackCooldown <= 0f)
        {
            if (targetPlayer != null)
            {
                PlayAttackSFX();
                RichterFireball fire =  Instantiate(fireBall, fireballSpawn.position, Quaternion.identity);
                Vector2 dir = targetPlayer.transform.position - this.transform.position;
                fire.Initialize(dir);
            }
        }

        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private void Attack()
    {
        //if (attackCooldown <= 0f)
        //{
        //    float finalDamage = ApplyDamageMultiplier(damage);

        //    if (targetPlayer != null)
        //    {
        //        HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();
        //        if (playerHealth != null)
        //        {
        //            playerHealth.TakeDamage(finalDamage);
        //            Debug.Log($"Zombie attacks for {finalDamage} damage!");
        //        }
        //    }

        //    attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        //}
        //if (AttackCooldownCoroutine == null)
        //{
        //    AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        //}
    }



    private void OnDrawGizmos()
    {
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

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPlayer.transform.position, 0.25f);
        Gizmos.color = Color.blue;
    }
}
