using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using System.Collections.Generic;

public class DivinePresenceMiracle : MiracleBase
{
    [Header("Divine Presence Settings")]
    [SerializeField] private float presenceRadius = 5f;
    [SerializeField] private float presenceDuration = 5f;
    [SerializeField] private float stunDuration = 5f;
    
    [Header("Light Settings")]
    [SerializeField] private Color lightColor = new Color (1f, 0.95f, 0.7f, 1f);
    [SerializeField] private float lightIntensity = 1f;
    
    [Header("Detection")]
    [SerializeField] private LayerMask enemyLayer;
    
    private Light2D presenceLight;
    private CircleCollider2D presenceTrigger;
    private bool isPresenceActive = false;
    private HashSet<EnemyBase> stunnedEnemies = new HashSet<EnemyBase>();
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Divine Presence";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = "Shine with otherworldly light that stuns nearby enemies for 5 seconds.";
        }
        
        cooldownTime = 10f;
        
        SetupPresenceComponents();
    }
    
    //Basic Setup
    private void SetupPresenceComponents()
    {
        GameObject lightObj = new GameObject("PresenceLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.zero;
        
        presenceLight = lightObj.AddComponent<Light2D>();
        presenceLight.lightType = Light2D.LightType.Point;
        presenceLight.color = lightColor;
        presenceLight.intensity = lightIntensity;
        presenceLight.pointLightOuterRadius = presenceRadius;
        presenceLight.pointLightInnerRadius = presenceRadius * 0.3f;
        presenceLight.enabled = false;
        
        GameObject triggerObj = new GameObject("PresenceTrigger");
        triggerObj.transform.SetParent(transform);
        triggerObj.transform.localPosition = Vector3.zero;
        triggerObj.layer = gameObject.layer;
        
        presenceTrigger = triggerObj.AddComponent<CircleCollider2D>();
        presenceTrigger.isTrigger = true;
        presenceTrigger.radius = presenceRadius;
        presenceTrigger.enabled = false;
        
        DivinePresenceTrigger triggerHandler = triggerObj.AddComponent<DivinePresenceTrigger>();
        triggerHandler.Initialize(this, enemyLayer);
    }
    
    public override void Activate(GameObject player)
    {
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
        
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        ApplyEffect(player);
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        ActivatePresence();
        StartCoroutine(PresenceDurationTimer());
    }
    
    private void ActivatePresence()
    {
        isPresenceActive = true;
        stunnedEnemies.Clear();
        
        if (presenceLight != null)
        {
            presenceLight.enabled = true;
        }
        
        if (presenceTrigger != null)
        {
            presenceTrigger.enabled = true;
        }
        
        StunEnemiesInRange();
        
        Debug.Log($"{miracleName} presence active! Radius: {presenceRadius}, Duration: {presenceDuration}s");
    }
    
    private void DeactivatePresence()
    {
        if (!isPresenceActive) return;
        
        isPresenceActive = false;
        
        if (presenceLight != null)
        {
            presenceLight.enabled = false;
        }
        
        if (presenceTrigger != null)
        {
            presenceTrigger.enabled = false;
        }
        
        stunnedEnemies.Clear();
        
        Debug.Log($"{miracleName} presence ended!");
        
        StartCooldown();
    }
    
    private IEnumerator PresenceDurationTimer()
    {
        float elapsed = 0f;
        while (elapsed < presenceDuration)
        {
            if (presenceLight != null)
            {
                float pulse = Mathf.Lerp(0.8f, 1.2f, Mathf.PingPong(Time.time * 2f, 1f));
                presenceLight.intensity = lightIntensity * pulse;
            }
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        DeactivatePresence();
    }
    
    //Stun enemies
    private void StunEnemiesInRange()
    {
        if (presenceTrigger == null) return;
        
        Vector2 center = presenceTrigger.transform.position;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(center, presenceRadius, enemyLayer);
        
        foreach (var enemyCollider in hitEnemies)
        {
            TryStunEnemy(enemyCollider.gameObject);
        }
    }
    
    public void OnEnemyEnterPresence(GameObject enemyObj)
    {
        if (!isPresenceActive) return;
        
        TryStunEnemy(enemyObj);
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
        
        Debug.Log($"{miracleName} stunned {enemyObj.name} for {stunDuration}s!");
    }
    
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;
        if (isPresenceActive) return false;
        return true;
    }
    
    public override string GetBlockReason()
    {
        if (isPresenceActive) return "Presence already active";
        return base.GetBlockReason();
    }
    
    public override void Drop(Vector2 position)
    {
        if (isPresenceActive)
        {
            DeactivatePresence();
        }
        
        base.Drop(position);
    }
    
    //Getters for UI
    public bool IsPresenceActive() => isPresenceActive;
    public float GetPresenceRadius() => presenceRadius;
    
    void OnDestroy()
    {
        if (isPresenceActive)
        {
            isPresenceActive = false;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.95f, 0.7f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, presenceRadius);
    }
}

//Helper for trigger detection
public class DivinePresenceTrigger : MonoBehaviour
{
    private DivinePresenceMiracle parentMiracle;
    private LayerMask enemyLayer;
    
    public void Initialize(DivinePresenceMiracle miracle, LayerMask layer)
    {
        parentMiracle = miracle;
        enemyLayer = layer;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (parentMiracle == null) return;
        
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            parentMiracle.OnEnemyEnterPresence(other.gameObject);
        }
    }
}

