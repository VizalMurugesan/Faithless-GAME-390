using System.Collections.Generic;
using UnityEngine;

public class NapalmZombieOLD : MonoBehaviour
{
    [Header("Attack Stats")]
    [SerializeField] float aggroRange = 5f;
    [SerializeField] bool isAggroed = false;

    [SerializeField] float damage = 30f;
    [SerializeField] float jumpRange = 1f;
    [SerializeField] float explosionRange = 1f;

    [Header("Movement Stats")]
    [SerializeField] float speed = 10f;
    [SerializeField] float jumpSpeed = 20f;
    bool jumping = false;
    Rigidbody2D rb;
    List<GameObject> players = new List<GameObject>();
    GameObject closestPlayer;
    Vector2 target;
    float jumpTimer = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));

        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!jumping)
        {
            foreach (GameObject player in players)
            {
                if (player == null) continue;
                float distance = Vector2.Distance(transform.position, player.transform.position);
                if (distance < Vector2.Distance(transform.position, target))
                {
                    target = player.transform.position;
                    closestPlayer = player;
                }
            }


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
        Move();

        if(Vector2.Distance(transform.position, target) < jumpRange)
        {
            jumping = true;
            Attack();
        }
    }

    void Attack()
    {
        rb.linearVelocity = (target - rb.position).normalized * jumpSpeed;
        jumpTimer -= Time.fixedDeltaTime;
        if (Vector2.Distance(transform.position, target) < 0.1f || jumpTimer <= 0)
        {
            // Deal damage to player
            Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, explosionRange);

            foreach (Collider2D collider in hit)
            {
                if (collider.CompareTag("Player"))
                {
                    collider.GetComponent<HealthSystem>()?.TakeDamage(damage);
                    collider.GetComponent<PlayerMovement>()?.ActivateFreeze(3f);
                }
                else if (collider.CompareTag("Enemy"))
                {
                    collider.GetComponent<HealthSystem>()?.TakeDamage(damage);
                }
            }

            Debug.Log("Napalm Zombie explodes for " + damage + " damage!");

            Destroy(gameObject);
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
        Gizmos.DrawWireSphere(transform.position, jumpRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}
