using UnityEngine;
using System.Collections.Generic;

public class OrbitingCandleController : MonoBehaviour
{
    [Header("Orbit Settings")]
    [SerializeField] private float orbitRadius = 2f;
    [SerializeField] private float orbitSpeed = 120f;
    [Header("Damage Settings")]
    [SerializeField] private float damage = 2f;
    [SerializeField] private float damageTickRate = 0.1f;
    
    [Header("Visual")]
    [SerializeField] private Color candleColor = new Color(1f, 0.8f, 0.3f, 1f);
    
    private Transform playerTransform;
    private float currentAngle;
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D circleCollider;
    private Dictionary<GameObject, float> enemyDamageTimers = new Dictionary<GameObject, float>();
    private LayerMask enemyLayer;

    public void Initialize(Transform player, float startAngle, float radius, float speed, float dmg, Color color)
    {
        playerTransform = player;
        currentAngle = startAngle;
        orbitRadius = radius;
        orbitSpeed = speed;
        damage = dmg;
        candleColor = color;
        
        enemyLayer = LayerMask.GetMask("Enemy");
        
        SetupVisuals();
        SetupCollider();
        UpdatePosition();
    }

    private void SetupVisuals()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        
        if (spriteRenderer.sprite == null)
        {
            Debug.LogError($"[OrbitingCandleController] No sprite assigned to {gameObject.name}! Please assign a sprite in the prefab.");
        }
        
        spriteRenderer.color = candleColor;
        spriteRenderer.sortingOrder = 100;
    }

    private void SetupCollider()
    {
        circleCollider = GetComponent<CircleCollider2D>();
        if (circleCollider == null)
        {
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
            circleCollider.radius = 0.3f;
        }
        circleCollider.isTrigger = true;
    }

    private void Update()
    {
        if (playerTransform == null) return;
        
        currentAngle += orbitSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;
        
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (playerTransform == null) return;
        
        float angleRad = currentAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(
            Mathf.Cos(angleRad) * orbitRadius,
            Mathf.Sin(angleRad) * orbitRadius,
            0
        );
        
        transform.position = playerTransform.position + offset;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) == 0) return;
        
        HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
        EnemyBase enemyBase = other.GetComponent<EnemyBase>();
        
        if (enemyHealth == null || enemyHealth.IsDead) return;
        
        if (!enemyDamageTimers.ContainsKey(other.gameObject))
        {
            enemyDamageTimers[other.gameObject] = 0f;
        }
        
        if (Time.time >= enemyDamageTimers[other.gameObject])
        {
            enemyHealth.TakeDamage(damage);
            
            if (enemyBase != null)
            {
                enemyBase.TriggerHitFlash();
            }
            
            enemyDamageTimers[other.gameObject] = Time.time + damageTickRate;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemyDamageTimers.ContainsKey(other.gameObject))
        {
            enemyDamageTimers.Remove(other.gameObject);
        }
    }

    public void Despawn()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playerTransform.position, orbitRadius);
        }
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, circleCollider != null ? circleCollider.radius : 0.3f);
    }
}


