using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ZombieOLD : MonoBehaviour
{
    [Header("Attack Stats")]
    [SerializeField] float aggroRange = 5f;
    [SerializeField]bool isAggroed = false;

    [SerializeField] float damage = 10f;
    [SerializeField] float attackRange = 1f;
    [SerializeField] float maxAttackCooldown = 1f;
    float attackCooldown;

    [Header("Movement Stats")]
    [SerializeField] float speed = 2f;
    Rigidbody2D rb;
    List<GameObject> players = new List<GameObject>();
    GameObject closestPlayer;
    Vector2 target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));

        rb = GetComponent<Rigidbody2D>();
        attackCooldown = maxAttackCooldown;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!isAggroed)
        {
            // Find the closest player
            foreach (GameObject player in players)
            {
                if (player == null) continue;
                float distance = Vector2.Distance(transform.position, player.transform.position);
                if (distance < Vector2.Distance(transform.position, target))
                {
                    closestPlayer = player;
                }
            }
        }

        target = closestPlayer.transform.position;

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

        if(Vector2.Distance(transform.position, target) < attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            Attack(closestPlayer);
        }
    }

    void Attack(GameObject player)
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
