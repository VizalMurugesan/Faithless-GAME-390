using UnityEngine;

public class ChaliceProjectile : MonoBehaviour
{
    private float damage;
    private LayerMask enemyLayer;
    private GameObject owner;
    private GameObject target;
    private bool hasHit = false;
    
    [Header("Homing Settings")]
    private float homingStrength = 5f;
    private float maxSpeed = 15f;
    
    private Rigidbody2D rb;
    
    public void Initialize(float projectileDamage, LayerMask layer, GameObject projectileOwner, GameObject projectileTarget)
    {
        damage = projectileDamage;
        enemyLayer = layer;
        owner = projectileOwner;
        target = projectileTarget;
        
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        if (hasHit || target == null || rb == null) return;
        
        HealthSystem targetHealth = target.GetComponent<HealthSystem>();
        if (targetHealth != null && targetHealth.IsDead)
        {
            target = null;
            return;
        }
        
        Vector2 direction = ((Vector2)target.transform.position - (Vector2)transform.position).normalized;
        Vector2 desiredVelocity = direction * maxSpeed;
        Vector2 steering = (desiredVelocity - rb.linearVelocity) * homingStrength * Time.deltaTime;
        
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity + steering, maxSpeed);
        
        float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        if (other.gameObject == owner) return;
        
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                hasHit = true;
                
                try
                {
                    enemyHealth.TakeDamage(damage, owner);
                    Debug.Log($"[Chalice Projectile] Hit {other.name} for {damage} damage!");
                    
                    if (!enemyHealth.IsDead)
                    {
                        EnemyBase enemyBase = other.GetComponent<EnemyBase>();
                        if (enemyBase != null)
                        {
                            enemyBase.TriggerHitFlash();
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[Chalice Projectile] Hit caused an exception: {e.Message}");
                }
                finally
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}

