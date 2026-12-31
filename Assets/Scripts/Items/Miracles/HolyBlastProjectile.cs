using UnityEngine;

public class HolyBlastProjectile : MonoBehaviour
{
    private float damage;
    private LayerMask enemyLayer;
    private GameObject owner;
    private bool hasHit = false;
    private Vector2 moveDirection;
    private float knockbackForce = 1f;
    private float knockbackDuration = 0.2f;
    
    public void Initialize(float projectileDamage, LayerMask layer, GameObject projectileOwner, float kbForce = 1f, float kbDuration = 0.2f)
    {
        damage = projectileDamage;
        enemyLayer = layer;
        owner = projectileOwner;
        knockbackForce = kbForce;
        knockbackDuration = kbDuration;
    }
    
    void Update()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null && rb.linearVelocity.magnitude > 0.1f)
        {
            moveDirection = rb.linearVelocity.normalized;
        }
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
                    Debug.Log($"Holy Blast hit {other.name} for {damage} damage!");
                    
                    if (!enemyHealth.IsDead)
                    {
                        EnemyBase enemyBase = other.GetComponent<EnemyBase>();
                        if (enemyBase != null)
                        {
                            enemyBase.TriggerHitFlash();
                            enemyBase.ApplyKnockback(moveDirection, knockbackForce, knockbackDuration);
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Holy Blast hit caused an exception: {e.Message}");
                }
                finally
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}

