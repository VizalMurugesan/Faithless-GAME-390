using UnityEngine;

public class WraithOLD : MonoBehaviour
{
    [Header("Attack Stats")]
    [SerializeField] float aggroRange = 10f;
    [SerializeField] bool isAggroed = false;

    [SerializeField] float damage = 10f;
    [SerializeField] float attackRange = 6f;
    [SerializeField] float maxAttackCooldown = 5f;
    float attackCooldown;

    [Header("Movement Stats")]
    [SerializeField] float speed = 2f;
    Rigidbody2D rb;
    GameObject player;
    Vector2 target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");

        rb = GetComponent<Rigidbody2D>();
        attackCooldown = maxAttackCooldown;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        target = player.transform.position;
        if (isAggroed)
        {
            Aggro();
        }
        else
        {
            Idle();
        }
    }

    void Idle()
    {
        // Check for player in aggro range
        if (Vector2.Distance(transform.position, target) < aggroRange)
        {
            isAggroed = true;
        }
    }

    void Aggro()
    {
        // Check if player is out of aggro range
        if (Vector2.Distance(transform.position, target) > aggroRange * 1.5f)
        {
            rb.linearVelocity = Vector2.zero;
            isAggroed = false;
            return;
        }

        Move();

        if (Vector2.Distance(transform.position, target) < attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            Attack();
        }
    }

    void Attack()
    {
        if (attackCooldown <= 0f)
        {
            // Deal damage to player
            Debug.Log("Wraith attacks for " + damage + " damage!");
            player.GetComponent<HealthSystem>()?.TakeDamage(damage);
            player.GetComponent<PlayerMovement>()?.ActivateFreeze(1f);
            attackCooldown = maxAttackCooldown;
        }
        else
        {
            attackCooldown -= Time.fixedDeltaTime;
        }
    }

    private void Move()
    {
        rb.linearVelocity = (target - rb.position).normalized * speed;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
