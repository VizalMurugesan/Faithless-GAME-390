using System.Collections;
using UnityEngine;

public class NapalmZombie : EnemyBase
{
    [Header("Attack Stats")]
    [SerializeField] private float damage = 30f;
    [SerializeField] private float jumpRange = 1f;
    [SerializeField] private float explosionRange = 1f;
    
    [Header("Movement Stats")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jumpSpeed = 20f;
    private bool jumping = false;

    [Header("Effects")]
    [SerializeField] GameObject explosionCircle;
    [SerializeField] GameObject explosionEffect;
    
    private Vector2 target;

    public void Start()
    {
       
    }
    
    protected override void Awake()
    {
        base.Awake();
    }

    public override void TakeDecision()
    {
        if (!CanAct()) return;
        
        if (!jumping && targetPlayer != null)
        {
            target = targetPlayer.transform.position;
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
        
    }

    private void Aggro()
    {
        MoveTowardPlayer();

        if (Vector2.Distance(transform.position, target) < jumpRange)
        {
            jumping = true;
            if (canAttack) { Attack(); }
        }
    }
    

    private void Attack()
    {
        canAttack = false;
        enemyAnim.SetAttacking(true);
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
        target = targetPlayer.transform.position;
        StartCoroutine(LerpJumpToTarget());

        //rb.linearVelocity = (target - rb.position).normalized * jumpSpeed;

        
    }

    private IEnumerator LerpJumpToTarget()
    {
        jumping = true;

        Vector2 start = transform.position;
        Vector2 end = target;

        float elapsed = 0f;

        explosionCircle.SetActive(true);

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        float jumpDuration = 1f / jumpSpeed;
        Vector3 baseScale = transform.localScale;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / jumpDuration;

            transform.position = Vector2.Lerp(start, end, t);
            float arc = Mathf.PingPong(t * 2f, 1f);
            float scale = Mathf.Lerp(1f, 1.25f, arc);
            transform.localScale = baseScale * scale;

            //if (Vector2.Distance(transform.position, targetPlayer.transform.position) < 2f)
            //{
            //    Debug.Log($"{gameObject.name} AttackingPlayer");
            //    Explode();
            //    yield break;
            //}

            yield return null;
        }

        jumping = false;
        canAttack = true;
        Explode();
        explosionCircle.SetActive(false);
    }

    private void Explode()
    {
        TriggerAttackSlash();
        PlayAttackSFX();

        float finalDamage = ApplyDamageMultiplier(damage);

        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, explosionRange);

        foreach (Collider2D collider in hit)
        {
            if (IsPlayer(collider))
            {
                HealthSystem playerHealth = collider.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(finalDamage);
                }

                PlayerMovement playerMovement = collider.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.ActivateFreeze(1f);
                }
            }
            else if (collider.gameObject.layer == gameObject.layer)
            {
                HealthSystem enemyHealth = collider.GetComponent<HealthSystem>();
                if (enemyHealth != null && collider.gameObject != gameObject)
                {
                    enemyHealth.TakeDamage(finalDamage);
                }
            }
        }
        Debug.Log($"Napalm Zombie explodes for {finalDamage} damage!");

        jumping = false;
        canAttack = true;
        StopAllCoroutines();
        base.StopAllCoroutines();
        GameObject exp = Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(exp, 2f);
        gameObject.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, jumpRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
}
