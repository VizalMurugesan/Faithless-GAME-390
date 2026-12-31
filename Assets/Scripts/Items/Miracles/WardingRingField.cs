using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using System.Collections.Generic;

//-----------------------------------------------------
//This is the actual Warding ring field not the object
//-----------------------------------------------------

public class WardingRingField : MonoBehaviour
{
    [Header("Field Settings")]
    [SerializeField] private float damagePerSecond = 5f;
    [SerializeField] private float fieldDuration = 15f;
    [SerializeField] private float fieldRadius = 3f;
    
    [Header("Damage Tick Settings")]
    [SerializeField] private float damageTickRate = 1f;
    
    [Header("Visual Settings")]
    [SerializeField] private Color ringColor = new Color(0.5f, 0.8f, 1f, 0.6f);
    [SerializeField] private float lightIntensity = 0.8f;
    
    [Header("References")]
    [SerializeField] private LayerMask enemyLayer;
    
    private CircleCollider2D triggerCollider;
    private Light2D fieldLight;
    private SpriteRenderer spriteRenderer;
    
    private float remainingDuration;
    private float nextDamageTick;
    
    private HashSet<HealthSystem> enemiesInField = new HashSet<HealthSystem>();
    
    private System.Action onFieldExpired;
    
   //Adds some settings on awake in case nothing is assigned
    void Awake()
    {
        //Setup trigger collider
        triggerCollider = GetComponent<CircleCollider2D>();
        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<CircleCollider2D>();
        }
        triggerCollider.isTrigger = true;
        triggerCollider.radius = fieldRadius;
        
        //Setup sprite renderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        //Setup light
        SetupLight();
    }
    
    //Initialize the field with settings from the miracle
    public void Initialize(float damage, float duration, float radius, Color color, float intensity, System.Action onExpired = null)
    {
        damagePerSecond = damage;
        fieldDuration = duration;
        fieldRadius = radius;
        ringColor = color;
        lightIntensity = intensity;
        onFieldExpired = onExpired;
        
        //Apply settings
        if (spriteRenderer != null)
        {
            spriteRenderer.color = ringColor;
            
            //Scale sprite to match radius
            float scale = fieldRadius * 2f;
            transform.localScale = new Vector3(scale, scale, 1f);
        }
        
        if (triggerCollider != null)
        {
            triggerCollider.radius = fieldRadius / transform.localScale.x;
        }
        
        if (fieldLight != null)
        {
            fieldLight.color = ringColor;
            fieldLight.intensity = lightIntensity;
        }
        
        remainingDuration = fieldDuration;
        nextDamageTick = damageTickRate;
        
        Debug.Log($"Warding Ring Field initialized: {damagePerSecond} damage/sec, {fieldDuration}s duration, {fieldRadius} radius");
    }
    
    void Update()
    {
        //Update duration timer
        remainingDuration -= Time.deltaTime;
        
        //Field expires
        if (remainingDuration <= 0f)
        {
            DestroyField();
            return;
        }
        
        //Update damage tick timer
        nextDamageTick -= Time.deltaTime;
        
        //Constant damage
        if (nextDamageTick <= 0f)
        {
            ApplyDamageToEnemies();
            nextDamageTick = damageTickRate;
        }
        
        //Pulsing light indicating end of the field
        if (fieldLight != null && remainingDuration < 3f)
        {
            float pulse = Mathf.Lerp(0.7f, 1f, Mathf.PingPong(Time.time * 2f, 1f));
            fieldLight.intensity = lightIntensity * pulse;
        }
    }
    
    //Setup light coming from ring
    private void SetupLight()
    {
        fieldLight = GetComponent<Light2D>();
        if (fieldLight == null)
        {
            fieldLight = gameObject.AddComponent<Light2D>();
        }
        
        fieldLight.lightType = Light2D.LightType.Point;
        fieldLight.color = ringColor;
        fieldLight.intensity = lightIntensity;
        
        fieldLight.pointLightOuterRadius = fieldRadius;
        fieldLight.pointLightInnerRadius = 0f;
        
        Debug.Log($"Light2D configured: Point light, radius {fieldRadius}, intensity {lightIntensity}");
    }
    

    //Apply damage to all enemies currently in the field
    private void ApplyDamageToEnemies()
    {
        //Remove null/dead enemies from set
        enemiesInField.RemoveWhere(enemy => enemy == null || enemy.IsDead);
        
        //Apply damage to remaining enemies
        foreach (var enemy in enemiesInField)
        {
            if (enemy != null && !enemy.IsDead)
            {
                enemy.TakeDamage(damagePerSecond * damageTickRate);
                Debug.Log($"Warding Ring damaged {enemy.gameObject.name} for {damagePerSecond * damageTickRate} damage");
            }
        }
    }

    //Detect enemies entering the field
    void OnTriggerEnter2D(Collider2D other)
    {
        //Check if it's an enemy
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                enemiesInField.Add(enemyHealth);
                Debug.Log($"{other.gameObject.name} entered Warding Ring field");
            }
        }
    }
    
    //Detect enemies leaving the field
    void OnTriggerExit2D(Collider2D other)
    {
        //Check if it's an enemy
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            HealthSystem enemyHealth = other.GetComponent<HealthSystem>();
            if (enemyHealth != null)
            {
                enemiesInField.Remove(enemyHealth);
                Debug.Log($"{other.gameObject.name} left Warding Ring field");
            }
        }
    }
    
    //Destroy the field (called when duration expires)
    private void DestroyField()
    {
        Debug.Log("Warding Ring field expired!");
        
        //Notify the miracle that field has expired (starts cooldown)
        onFieldExpired?.Invoke();
        
        Destroy(gameObject);
    }
    
    //Get remaining duration for UI purposes
    public float GetRemainingDuration()
    {
        return remainingDuration;
    }
    
    //Get number of enemies currently in field for UI purposes
    public int GetEnemyCount()
    {
        enemiesInField.RemoveWhere(enemy => enemy == null || enemy.IsDead);
        return enemiesInField.Count;
    }
    
    //Debug visualization in editor
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(ringColor.r, ringColor.g, ringColor.b, 0.3f);
        Gizmos.DrawWireSphere(transform.position, fieldRadius);
    }
}

