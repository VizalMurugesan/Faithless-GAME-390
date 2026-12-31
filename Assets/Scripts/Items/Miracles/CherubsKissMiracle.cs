using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class CherubsKissMiracle : MiracleBase
{
    [Header("Cherub's Kiss Settings")]
    [SerializeField] private float bonusDamage = 30f;
    [SerializeField] private float explosionDamage = 15f;
    [SerializeField] private float explosionRadius = 5f;
    
    [Header("Charge Particles")]
    [SerializeField] private Color chargeColor = new Color(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private float chargeParticleRate = 20f;
    [SerializeField] private Vector3 chargeOffset = new Vector3(0.5f, 0f, 0f);
    
    [Header("Explosion VFX (Optional)")]
    [SerializeField] private GameObject explosionVFXPrefab;
    [SerializeField] private float explosionVFXDuration = 1.5f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask enemyLayer;
    
    private bool isCharged = false;
    private AttackBase playerAttack;
    private GameObject currentPlayer;
    private GameObject chargeParticleObject;
    private ParticleSystem chargeParticles;
    private Light2D chargeLight;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Cherub's Kiss";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = $"Charge next attack with holy energy for +{bonusDamage} damage. Kills cause explosions.";
        }
        
        cooldownTime = 20f;
        hpCost = 15f;
        
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask("Enemy");
        }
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
        
        playerAttack = player.GetComponent<AttackBase>();
        if (playerAttack == null)
        {
            Debug.LogError($"{miracleName}: Cannot find AttackBase!");
            return;
        }
        
        currentPlayer = player;
        
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        ApplyEffect(player);
    }
    
    //Detect attack and hits
    protected override void ApplyEffect(GameObject player)
    {
        isCharged = true;
        
        playerAttack.OnEnemyHit += OnEnemyHit;
        playerAttack.OnAttackPerformed += OnAttackPerformed;
        
        CreateChargeParticles(player.transform);
        
        Debug.Log($"{miracleName} charged! Next attack deals +{bonusDamage} damage.");
    }
    
    private void CreateChargeParticles(Transform playerTransform)
    {
        chargeParticleObject = new GameObject("CherubsKissCharge");
        chargeParticleObject.transform.SetParent(playerTransform);
        chargeParticleObject.transform.localPosition = chargeOffset;
        
        chargeParticles = chargeParticleObject.AddComponent<ParticleSystem>();
        
        var main = chargeParticles.main;
        main.startColor = chargeColor;
        main.startSize = 0.15f;
        main.startLifetime = 0.5f;
        main.startSpeed = 1f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 50;
        
        var emission = chargeParticles.emission;
        emission.rateOverTime = chargeParticleRate;
        
        var shape = chargeParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;
        
        var colorOverLifetime = chargeParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(chargeColor, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = gradient;
        
        var renderer = chargeParticleObject.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.sortingOrder = 10;
        
        //Light
        chargeLight = chargeParticleObject.AddComponent<Light2D>();
        chargeLight.lightType = Light2D.LightType.Point;
        chargeLight.color = chargeColor;
        chargeLight.intensity = 0.8f;
        chargeLight.pointLightOuterRadius = 1.5f;
        
        chargeParticles.Play();
        
        Debug.Log($"{miracleName} charge particles active!");
    }
    
    private void DestroyChargeParticles()
    {
        if (chargeParticleObject != null)
        {
            Destroy(chargeParticleObject);
            chargeParticleObject = null;
            chargeParticles = null;
            chargeLight = null;
        }
    }
    
    private void OnEnemyHit(GameObject enemy)
    {
        if (!isCharged) return;
        if (enemy == null) return;
        
        HealthSystem enemyHealth = enemy.GetComponent<HealthSystem>();
        if (enemyHealth == null || enemyHealth.IsDead) return;
        
        //Postition before dying
        Vector3 enemyPosition = enemy.transform.position;
        string enemyName = enemy.name;
        bool wasAlive = !enemyHealth.IsDead;
        
        try
        {
            enemyHealth.TakeDamage(bonusDamage, currentPlayer);
            Debug.Log($"{miracleName} dealt +{bonusDamage} bonus damage to {enemyName}!");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"{miracleName} caught exception during damage: {e.Message}");
        }

        if (wasAlive && enemyHealth.IsDead)
        {
            TriggerExplosion(enemyPosition, enemy);
        }
    }
    
    private void OnAttackPerformed()
    {
        if (!isCharged) return;
        
        StartCoroutine(ConsumeChargeEndOfFrame());
    }
    
    private IEnumerator ConsumeChargeEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        ConsumeCharge();
    }
    
    private void ConsumeCharge()
    {
        if (!isCharged) return;
        
        isCharged = false;
        
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
            playerAttack.OnAttackPerformed -= OnAttackPerformed;
        }
        
        DestroyChargeParticles();
        
        StartCooldown();
        
        Debug.Log($"{miracleName} charge consumed! Cooldown: {cooldownTime}s");
    }
    
    private void TriggerExplosion(Vector3 position, GameObject sourceEnemy)
    {
        Debug.Log($"{miracleName} triggered explosion at {sourceEnemy.name}'s position!");
        
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(position, explosionRadius, enemyLayer);
        
        int enemiesHit = 0;
        
        foreach (var enemyCollider in enemiesInRange)
        {
            if (enemyCollider.gameObject == sourceEnemy) continue;
            
            HealthSystem enemyHealth = enemyCollider.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                enemyHealth.TakeDamage(explosionDamage);
                enemiesHit++;
                Debug.Log($"{miracleName} explosion hit {enemyCollider.name} for {explosionDamage} damage!");
            }
        }
        
        if (enemiesHit > 0)
        {
            Debug.Log($"{miracleName} explosion hit {enemiesHit} enemies!");
        }
        
        //Handle VFX
        if (explosionVFXPrefab != null)
        {
            GameObject vfx = Instantiate(explosionVFXPrefab, position, Quaternion.identity);
            Debug.Log($"{miracleName} spawned explosion VFX at {position}");
            
            ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            
            Destroy(vfx, explosionVFXDuration);
        }
        else
        {
            Debug.LogWarning($"{miracleName} explosion VFX prefab is not assigned!");
        }
    }
    
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;
        if (isCharged) return false;
        return true;
    }
    
    public override string GetBlockReason()
    {
        if (isCharged) return "Already charged";
        return base.GetBlockReason();
    }
    
    public override void Drop(Vector2 position)
    {
        if (isCharged)
        {
            isCharged = false;
            
            if (playerAttack != null)
            {
                playerAttack.OnEnemyHit -= OnEnemyHit;
                playerAttack.OnAttackPerformed -= OnAttackPerformed;
            }
            
            DestroyChargeParticles();
        }
        
        playerAttack = null;
        
        base.Drop(position);
    }
    
    //Getters for UI
    public bool IsCharged() => isCharged;
    
    void OnDestroy()
    {
        if (isCharged && playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
            playerAttack.OnAttackPerformed -= OnAttackPerformed;
        }
        
        DestroyChargeParticles();
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.8f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}

