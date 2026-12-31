using UnityEngine;

public class ProjectilePickup : MonoBehaviour
{
    [Header("Projectile Settings")]
    private float projectileSpeed = 10f;
    private float projectileLifetime = 5f;
    private float projectileDamage = 15f;
    private float knockbackForce = 1f;
    private float knockbackDuration = 0.2f;
    
    private bool isFlying = true;
    private bool canBePickedUp = false;
    private bool ignorePlayerCollision = true;
    private bool hasHitEnemy = false;
    private Vector2 direction;
    private Rigidbody2D rb;
    private JournalistAttack ownerAttack;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }
    
    public void Initialize(Vector2 throwDirection, JournalistAttack owner, float speed, float lifetime, float damage, float kbForce = 1f, float kbDuration = 0.2f)
    {
        direction = throwDirection.normalized;
        ownerAttack = owner;
        projectileSpeed = speed;
        projectileLifetime = lifetime;
        projectileDamage = damage;
        knockbackForce = kbForce;
        knockbackDuration = kbDuration;
        rb.linearVelocity = direction * projectileSpeed;
        isFlying = true;
        canBePickedUp = false;
        ignorePlayerCollision = true;
        hasHitEnemy = false;
        
        //Stops ignoring player collision
        Invoke(nameof(EnablePlayerCollision), 0.2f);
        
        //Projectile stops travelling
        Invoke(nameof(Land), projectileLifetime);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        //We ignore the player for a brief time
        if (ignorePlayerCollision && other.CompareTag("Player"))
        {
            return;
        }
        
        //Can only be picked up by the journalist
        if (canBePickedUp && other.gameObject == ownerAttack.gameObject)
        {
            Pickup();
            return;
        }
        
        //Damage
        if (isFlying && !hasHitEnemy)
        {
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                GameObject owner = ownerAttack != null ? ownerAttack.gameObject : null;
                enemyHealth.TakeDamage(projectileDamage, owner);
                hasHitEnemy = true;
                Debug.Log($"Projectile hit {other.name} for {projectileDamage} damage!");
                
                //Trigger on-hit event for artifacts through owner
                if (ownerAttack != null)
                {
                    ownerAttack.TriggerProjectileHit(other.gameObject);
                }
                
                //Apply knockback and hit flash
                EnemyBase enemyBase = other.GetComponent<EnemyBase>();
                if (enemyBase != null)
                {
                    enemyBase.ApplyKnockback(direction, knockbackForce, knockbackDuration);
                    enemyBase.TriggerHitFlash();
                }
                
                Land();
                return;
            }
        }
        
        if (isFlying && !other.CompareTag("Player"))
        {
            Land();
        }
    }
    
    private void EnablePlayerCollision()
    {
        ignorePlayerCollision = false;
    }
    
    private void Land()
    {
        if (!isFlying) return;
        
        isFlying = false;
        canBePickedUp = true;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        
        Debug.Log("Projectile landed! Walk over it to pick it up.");
    }
    
    private void Pickup()
    {
        Debug.Log("Projectile picked up!");
        ownerAttack.OnProjectilePickedUp();
        Destroy(gameObject);
    }
}

