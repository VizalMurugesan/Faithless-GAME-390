using System.Collections;
using UnityEngine;

public class Vincent : EnemyBase
{

    [SerializeField] private ArchdemonAnim anim;

    [Header("Attack Stats")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float groundPoundRadius = 2f;
    [SerializeField] private float roarRadius = 1f;


    [Header("Movement Stats")]
    [SerializeField] private float speed = 6f;

    [Header("Telegraph effects")]
    [SerializeField] GameObject groundPoundCircle;
    [SerializeField] GameObject roarCircle;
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

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < groundPoundRadius)
        {
            rb.linearVelocity = Vector2.zero;
            if(Random.Range(0, 2) == 0)
            {
                if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
                StartCoroutine(GroundPound());
            }
            else
            {
                if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
                StartCoroutine(PlayTelegraph());
            }
        }
    }

    IEnumerator GroundPound()
    {
        groundPoundCircle.SetActive(true);
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(0);
        float finalDamage = ApplyDamageMultiplier(damage);

        for(int i = 0; i < 3; i++)
        {
            Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, groundPoundRadius, LayerMask.GetMask("Player"));
            foreach (Collider2D playerCollider in hitPlayers)
            {
                HealthSystem playerHealth = playerCollider.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                    Debug.Log($"Vincent ground pounds for {finalDamage} damage!");
                }
            }
            yield return new WaitForSeconds(0.2f);
        }


        attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);

        if (AttackCooldownCoroutine == null)
        {
            groundPoundCircle.SetActive(false);
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    IEnumerator PlayTelegraph()
    {
        if (anim != null) anim.TriggerAttack(1);
        roarEffect.Play();
        roarCircle.SetActive(true);
        yield return new WaitForSeconds(roarEffect.main.duration);
        Roar();
        roarCircle.SetActive(false);
    }

    private void Roar()
    {
        if (attackCooldown <= 0f)
        {
            TriggerAttackSlash();
            PlayAttackSFX();


            float finalDamage = ApplyDamageMultiplier(damage);


            Collider2D[] playersInScream = Physics2D.OverlapCircleAll(transform.position, roarRadius, LayerMask.GetMask("Player"));

            foreach (Collider2D player in playersInScream)
            {
                HealthSystem playerHealth = player.gameObject.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                    Debug.Log($"{gameObject.name} attacks for {finalDamage} damage!");
                }

                PlayerMovement playerMovement = player.gameObject.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.ActivateFreeze(1f);
                }
            }

            attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        }
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());

        }
    }

    private void Attack()
    {
        if (attackCooldown <= 0f)
        {
            float finalDamage = ApplyDamageMultiplier(damage);

            if (targetPlayer != null)
            {
                HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                    Debug.Log($"Zombie attacks for {finalDamage} damage!");
                }
            }

            attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        }
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }



    private void OnDrawGizmos()
    {

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, groundPoundRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, roarRadius);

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
