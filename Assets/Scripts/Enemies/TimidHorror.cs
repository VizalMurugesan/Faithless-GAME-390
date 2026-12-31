using UnityEngine;

public class TimidHorror : EnemyBase
{
    [Header("Attack Stats")]
    [SerializeField] private float aggroRange = 10f;
    [SerializeField] private float damage = 50f;
    [SerializeField] private float attackRange = 2f;
    

    [Header("Movement Stats")]
    [SerializeField] private float speed = 2f;
    
    private Vector2 target;
    private bool isSeen = false;

    protected override void Awake()
    {
        base.Awake();
    }

    public void Start()
    {
        maxAttackCooldown = 1f;
        attackCooldown = maxAttackCooldown;
    }

    public override void TakeDecision()
    {
        if (!CanAct()) return;
        
        if (targetPlayer != null)
        {
            target = targetPlayer.transform.position;
            
            LanternBehaviour lantern = targetPlayer.GetComponentInChildren<LanternBehaviour>();
            isSeen = lantern != null && lantern.IsInLightCone(transform.position);
        }
        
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
        if (targetPlayer != null && Vector2.Distance(transform.position, target) < aggroRange)
        {
            isAggroed = true;
        }
    }

    private void Aggro()
    {
        if (targetPlayer == null || Vector2.Distance(transform.position, target) > aggroRange * 1.5f)
        {
            rb.linearVelocity = Vector2.zero;
            isAggroed = false;
            return;
        }

        if (!isSeen)
        {
            Move();

            if (Vector2.Distance(transform.position, target) < attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                Attack();
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Attack()
    {
        if (attackCooldown <= 0f)
        {
            TriggerAttackSlash();
            
            float finalDamage = ApplyDamageMultiplier(damage);
            
            if (targetPlayer != null)
            {
                HealthSystem playerHealth = targetPlayer.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                    Debug.Log($"Timid Horror attacks for {finalDamage} damage!");
                }
            }
            
            attackCooldown = ApplyAttackSpeedMultiplier(maxAttackCooldown);
        }
        if (AttackCooldownCoroutine == null)
        {
            AttackCooldownCoroutine = StartCoroutine(AttackCooldown());
        }
    }

    private void Move()
    {
        float finalSpeed = ApplyMoveSpeedMultiplier(speed);
        rb.linearVelocity = (target - rb.position).normalized * finalSpeed;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
