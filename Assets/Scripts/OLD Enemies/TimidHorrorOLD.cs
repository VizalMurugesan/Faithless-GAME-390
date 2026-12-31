using UnityEngine;

public class TimidHorrorOLD : MonoBehaviour
{
    [Header("Attack Stats")]
    [SerializeField] float aggroRange = 10f;
    [SerializeField] bool isAggroed = false;

    [SerializeField] float damage = 50f;
    [SerializeField] float attackRange = 2f;
    [SerializeField] float maxAttackCooldown = 1f;
    float attackCooldown;

    [Header("Movement Stats")]
    [SerializeField] float speed = 2f;
    Rigidbody2D rb;
    GameObject player;
    Vector2 target;

    bool isSeen = false;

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
        isSeen = player.transform.GetChild(0).GetComponent<LanternBehaviour>().IsInLightCone(transform.position);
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

    void Attack()
    {
        if (attackCooldown <= 0f)
        {
            // Deal damage to player
            Debug.Log("Zombie attacks for " + damage + " damage!");
            player.GetComponent<HealthSystem>()?.TakeDamage(damage);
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
