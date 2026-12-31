using UnityEngine;
using System.Collections;

public class HolyBlastMiracle : MiracleBase
{
    [Header("Holy Blast Settings")]
    [SerializeField] private float projectileDamage = 25f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private int maxShots = 3;
    [SerializeField] private float fireDelay = 1f;
    
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 1f;
    [SerializeField] private float knockbackDuration = 0.2f;
    
    [Header("Projectile Visuals")]
    [SerializeField] private Sprite projectileSprite;
    [SerializeField] private Color projectileColor = new Color(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private float projectileSize = 1.5f;
    
    [Header("Layer Settings")]
    [SerializeField] private LayerMask enemyLayer;
    
    private int remainingShots = 0;
    private bool canFire = true;
    private bool isActive = false;
    private bool hpConsumed = false;
    private GameObject currentPlayer;
    private AttackBase playerAttack;
    
    protected override void Awake()
    {
        base.Awake();
        miracleName = "Holy Blast";
        description = "Fires holy projectiles. 3 shots before cooldown.";
    }
    
    public override void PickUp(GameObject player)
    {
        base.PickUp(player);
        currentPlayer = player;
        playerAttack = player.GetComponent<AttackBase>();
    }
    
    public override void Drop(Vector2 position)
    {
        remainingShots = 0;
        isActive = false;
        hpConsumed = false;
        canFire = true;
        currentPlayer = null;
        playerAttack = null;
        
        base.Drop(position);
    }
    
    public override void Activate(GameObject player)
    {
        if (isActive && remainingShots > 0 && canFire)
        {
            FireProjectile();
            return;
        }
        
        if (!CanActivate())
        {
            Debug.Log($"Cannot activate {miracleName}: {GetBlockReason()}");
            return;
        }
        
        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<HealthSystem>();
        }
        
        if (playerHealth == null)
        {
            Debug.LogError($"{miracleName}: Cannot find HealthSystem!");
            return;
        }
        
        if (!hpConsumed)
        {
            playerHealth.TakeDamage(hpCost);
            hpConsumed = true;
            Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        }
        
        currentPlayer = player;
        if (playerAttack == null)
        {
            playerAttack = player.GetComponent<AttackBase>();
        }
        
        ApplyEffect(player);
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        if (!isActive)
        {
            isActive = true;
            remainingShots = maxShots;
            Debug.Log($"{miracleName} ready! {remainingShots} shots available.");
        }
        
        FireProjectile();
    }
    
    private void FireProjectile()
    {
        if (remainingShots <= 0 || !canFire) return;
        
        remainingShots--;
        canFire = false;
        
        Vector2 fireDirection = GetPlayerFacingDirection();
        Vector2 firePosition = currentPlayer.transform.position;
        
        CreateProjectile(firePosition, fireDirection);
        
        Debug.Log($"{miracleName} fired! {remainingShots} shots remaining.");
        
        if (remainingShots <= 0)
        {
            isActive = false;
            hpConsumed = false;
            StartCooldown();
            Debug.Log($"{miracleName} all shots used! Cooldown started: {cooldownTime}s");
        }
        else
        {
            StartCoroutine(FireDelayCoroutine());
        }
    }
    
    private IEnumerator FireDelayCoroutine()
    {
        yield return new WaitForSeconds(fireDelay);
        canFire = true;
    }
    
    private Vector2 GetPlayerFacingDirection()
    {
        if (playerAttack != null)
        {
            var field = typeof(AttackBase).GetField("lastMoveDirection", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                Vector2 dir = (Vector2)field.GetValue(playerAttack);
                if (dir.magnitude > 0.1f)
                {
                    return dir.normalized;
                }
            }
        }
        
        return Vector2.right;
    }
    
    private void CreateProjectile(Vector2 position, Vector2 direction)
    {
        GameObject projectile = new GameObject("HolyBlastProjectile");
        projectile.transform.position = position;
        
        SpriteRenderer sr = projectile.AddComponent<SpriteRenderer>();
        if (projectileSprite != null)
        {
            sr.sprite = projectileSprite;
        }
        else
        {
            sr.sprite = CreateCircleSprite();
        }
        sr.color = projectileColor;
        sr.sortingOrder = 100;
        projectile.transform.localScale = Vector3.one * projectileSize;
        
        Rigidbody2D rb = projectile.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.linearVelocity = direction * projectileSpeed;
        
        CircleCollider2D col = projectile.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;
        
        HolyBlastProjectile projScript = projectile.AddComponent<HolyBlastProjectile>();
        projScript.Initialize(projectileDamage, enemyLayer, currentPlayer, knockbackForce, knockbackDuration);
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        Destroy(projectile, projectileLifetime);
    }
    
    private Sprite CreateCircleSprite()
    {
        int size = 32;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        
        float center = size / 2f;
        float radius = size / 2f - 1;
        
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist <= radius)
                {
                    float intensity = 1f - (dist / radius) * 0.5f;
                    pixels[y * size + x] = new Color(intensity, intensity, intensity, 1f);
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
    
    public override bool CanActivate()
    {
        if (isActive && remainingShots > 0)
        {
            return canFire;
        }
        
        if (isOnCooldown) return false;
        if (playerHealth == null) return false;
        if (playerHealth.CurrentHealth <= hpCost) return false;
        return true;
    }
    
    public override string GetBlockReason()
    {
        if (isOnCooldown) return $"On cooldown ({cooldownTimer:F1}s remaining)";
        if (isActive && remainingShots > 0 && !canFire) return $"Fire delay ({fireDelay}s between shots)";
        if (playerHealth == null) return "No player";
        if (playerHealth.CurrentHealth <= hpCost) return "Not enough HP";
        return "Ready";
    }
    
    protected override void OnCooldownComplete()
    {
        base.OnCooldownComplete();
        canFire = true;
    }
}

