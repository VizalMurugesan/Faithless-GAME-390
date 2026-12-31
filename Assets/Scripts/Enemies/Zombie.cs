using UnityEngine;

public class Zombie : EnemyBase
{
    [Header("Attack Stats")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackRange = 1f;
    

    [Header("Movement Stats")]
    [SerializeField] private float speed = 2f;
    
    private GameObject player;

    public void Start()
    {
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

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            Attack();
        }
    }

    private void Attack()
    {
        if (attackCooldown <= 0f)
        {
            enemyAnim.SetAttacking(true);
            TriggerAttackSlash();
            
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
