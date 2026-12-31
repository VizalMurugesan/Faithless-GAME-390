using System.Collections;
using UnityEngine;

public class Wraith : EnemyBase
{
    [Header("Attack Stats")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackRange = 6f;
    [SerializeField] GameObject screamCircle;
    [SerializeField] private ParticleSystem telegraphEffect;

    [Header("Movement Stats")]
    [SerializeField] private float speed = 2f;

    public void Start()
    {
        maxAttackCooldown = 3f;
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

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < attackRange && canAttack)
        {
            rb.linearVelocity = Vector2.zero;
            if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
            StartCoroutine(PlayTelegraph());
        }
    }

    IEnumerator PlayTelegraph()
    {
        telegraphEffect.Play();
        screamCircle.SetActive(true);
        yield return new WaitForSeconds(telegraphEffect.main.duration);
        Attack();
        screamCircle.SetActive(false);
    }

    private void Attack()
    {
        if (attackCooldown <= 0f)
        {
            TriggerAttackSlash();
            PlayAttackSFX();
            enemyAnim.SetAttacking(true);


            float finalDamage = ApplyDamageMultiplier(damage);


            Collider2D[] playersInScream = Physics2D.OverlapCircleAll(transform.position, attackRange, LayerMask.GetMask("Player"));

            foreach(Collider2D player in playersInScream)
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

        if(AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
            
        }
    }

    

    
    private void OnDrawGizmos()
    {        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);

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
