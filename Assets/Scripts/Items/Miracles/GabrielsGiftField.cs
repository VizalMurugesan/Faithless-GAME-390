using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public class GabrielsGiftField : MonoBehaviour
{
    [Header("Field Settings")]
    [SerializeField] private float fieldDuration = 15f;
    [SerializeField] private float fieldRadius = 4f;
    [SerializeField] private float stunDuration = 5f;
    
    [Header("Light Settings")]
    [SerializeField] private Color lightColor = new Color(1f, 0.9f, 0.6f, 1f);
    [SerializeField] private float lightIntensity = 1.2f;
    
    [Header("Detection")]
    [SerializeField] private LayerMask enemyLayer;
    
    private Light2D fieldLight;
    private CircleCollider2D triggerCollider;
    private SpriteRenderer spriteRenderer;
    
    private float remainingDuration;
    private bool isActive = false;
    private HashSet<EnemyBase> stunnedEnemies = new HashSet<EnemyBase>();
    private System.Action onFieldExpired;
    
    void Awake()
    {
        triggerCollider = GetComponent<CircleCollider2D>();
        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<CircleCollider2D>();
        }
        triggerCollider.isTrigger = true;
        triggerCollider.radius = fieldRadius;
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        SetupLight();
    }
    
    public void Initialize(float duration, float radius, float stun, Color color, float intensity, LayerMask layer, System.Action onExpired = null)
    {
        fieldDuration = duration;
        fieldRadius = radius;
        stunDuration = stun;
        lightColor = color;
        lightIntensity = intensity;
        enemyLayer = layer;
        onFieldExpired = onExpired;
        
        if (triggerCollider != null)
        {
            triggerCollider.radius = fieldRadius;
        }
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(lightColor.r, lightColor.g, lightColor.b, 0.3f);
            float scale = fieldRadius * 2f;
            transform.localScale = new Vector3(scale, scale, 1f);
            
            if (triggerCollider != null)
            {
                triggerCollider.radius = fieldRadius / transform.localScale.x;
            }
        }
        
        if (fieldLight != null)
        {
            fieldLight.color = lightColor;
            fieldLight.intensity = lightIntensity;
            fieldLight.pointLightOuterRadius = fieldRadius;
        }
        
        remainingDuration = fieldDuration;
        isActive = true;
        
        StunEnemiesInRange();
        
        Debug.Log($"Gabriel's Gift Field active: {fieldDuration}s duration, {fieldRadius} radius");
    }
    
    void Update()
    {
        if (!isActive) return;
        
        remainingDuration -= Time.deltaTime;
        
        if (remainingDuration <= 0f)
        {
            DestroyField();
            return;
        }
        
        if (fieldLight != null && remainingDuration < 3f)
        {
            float pulse = Mathf.Lerp(0.6f, 1f, Mathf.PingPong(Time.time * 3f, 1f));
            fieldLight.intensity = lightIntensity * pulse;
        }
    }
    
    private void SetupLight()
    {
        fieldLight = GetComponent<Light2D>();
        if (fieldLight == null)
        {
            fieldLight = gameObject.AddComponent<Light2D>();
        }
        
        fieldLight.lightType = Light2D.LightType.Point;
        fieldLight.color = lightColor;
        fieldLight.intensity = lightIntensity;
        fieldLight.pointLightOuterRadius = fieldRadius;
        fieldLight.pointLightInnerRadius = 0f;
    }
    
    private void StunEnemiesInRange()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, fieldRadius, enemyLayer);
        
        foreach (var enemyCollider in hitEnemies)
        {
            TryStunEnemy(enemyCollider.gameObject);
        }
    }
    
    private void TryStunEnemy(GameObject enemyObj)
    {
        EnemyBase enemy = enemyObj.GetComponent<EnemyBase>();
        if (enemy == null) return;
        
        if (stunnedEnemies.Contains(enemy)) return;
        
        HealthSystem enemyHealth = enemyObj.GetComponent<HealthSystem>();
        if (enemyHealth != null && enemyHealth.IsDead) return;
        
        enemy.ApplyPetrify(stunDuration);
        stunnedEnemies.Add(enemy);
        
        Debug.Log($"Gabriel's Gift stunned {enemyObj.name} for {stunDuration}s!");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;
        
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            TryStunEnemy(other.gameObject);
        }
    }
    
    private void DestroyField()
    {
        Debug.Log("Gabriel's Gift field expired!");
        
        isActive = false;
        
        ReleaseStunnedEnemies();
        
        stunnedEnemies.Clear();
        
        onFieldExpired?.Invoke();
        
        Destroy(gameObject);
    }
    
    private void ReleaseStunnedEnemies()
    {
        foreach (EnemyBase enemy in stunnedEnemies)
        {
            if (enemy != null && enemy.IsPetrified())
            {
                enemy.RemovePetrifyExternal();
                Debug.Log($"Gabriel's Gift released {enemy.gameObject.name} from stun");
            }
        }
    }
    
    //Getters for UI
    public float GetRemainingDuration() => remainingDuration;
    public bool IsActive() => isActive;
    public int GetStunnedCount() => stunnedEnemies.Count;
    
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(lightColor.r, lightColor.g, lightColor.b, 0.3f);
        Gizmos.DrawWireSphere(transform.position, fieldRadius);
    }
}

