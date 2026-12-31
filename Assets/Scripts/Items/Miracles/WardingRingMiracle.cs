using UnityEngine;

public class WardingRingMiracle : MiracleBase
{
    [Header("Warding Ring Settings")]
    [SerializeField] private GameObject wardingRingPrefab;
    [SerializeField] private float damagePerSecond = 5f;
    [SerializeField] private float fieldDuration = 15f;
    [SerializeField] private float fieldRadius = 3f;
    [SerializeField] private float spawnDistance = 2f;
    
    [Header("Visual Settings")]
    [SerializeField] private Color ringColor = new Color(0.5f, 0.8f, 1f, 0.6f);
    [SerializeField] private float lightIntensity = 0.8f;
    
    private WardingRingField activeField = null;
    
    protected override void Awake()
    {
        base.Awake();
        
        //Set default values if not set in inspector
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Warding Ring";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = "Placeable circle-shaped field that damages enemies over time.";
        }
    }
    
    //Override Activate to control cooldown timing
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
        
        //Drain HP
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        //Apply effect (spawn field)
        ApplyEffect(player);
        
    }
    
    //Override Apply the Warding Ring effect, spawn damage field
    protected override void ApplyEffect(GameObject player)
    {
        //Calculate spawn position
        Vector3 spawnPosition = player.transform.position;
        
        //Try to get the player's last facing direction
        AttackBase playerAttack = player.GetComponent<AttackBase>();
        if (playerAttack != null)
        {
            //Use reflection to access the protected lastMoveDirection field
            var field = typeof(AttackBase).GetField("lastMoveDirection", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                Vector2 facingDirection = (Vector2)field.GetValue(playerAttack);
                spawnPosition += (Vector3)facingDirection.normalized * spawnDistance;
            }
        }
        
        //Spawn the field
        SpawnWardingRing(spawnPosition);
    }
    
    //Spawn the warding ring damage field
    private void SpawnWardingRing(Vector3 position)
    {
        //If there's already an active field, destroy it first
        if (activeField != null)
        {
            Destroy(activeField.gameObject);
            activeField = null;
        }
        
        GameObject fieldObject;
        
        //If prefab is assigned, instantiate it
        if (wardingRingPrefab != null)
        {
            fieldObject = Instantiate(wardingRingPrefab, position, Quaternion.identity);
        }
        //Creates a field in case one was not assigned
        else
        {
            fieldObject = new GameObject("Warding Ring Field");
            fieldObject.transform.position = position;
            
            SpriteRenderer sr = fieldObject.AddComponent<SpriteRenderer>();
            sr.color = ringColor;
            sr.sortingOrder = -1;    
        }
        
        //Get or add the WardingRingField component
        activeField = fieldObject.GetComponent<WardingRingField>();
        if (activeField == null)
        {
            activeField = fieldObject.AddComponent<WardingRingField>();
        }
        
        //Initialize the field with settings and set callback for when it expires
        activeField.Initialize(damagePerSecond, fieldDuration, fieldRadius, ringColor, lightIntensity, OnFieldExpired);
        
        Debug.Log($"Warding Ring spawned at {position}!");
    }
    
    //Starts cooldown when field expires
    private void OnFieldExpired()
    {
        Debug.Log("Field expired! Starting cooldown...");
        activeField = null;
        StartCooldown();
    }
    
    //Override CanActivate to add field-specific checks
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;
        
        if (activeField != null) return false;
        
        return true;
    }
    
    //Ovveride to include specific reasons
    public override string GetBlockReason()
    {
        if (activeField != null) return "Field already active";
        return base.GetBlockReason();
    }
    
    //Override Drop to deactivate the field if active
    public override void Drop(Vector2 position)
    {
        if (activeField != null)
        {
            Destroy(activeField.gameObject);
            activeField = null;
        }
        
        base.Drop(position);
    }
    
    //Check if field is currently active
    public bool IsFieldActive()
    {
        return activeField != null;
    }
    
    //Get remaining field duration for UI purposes
    public float GetRemainingFieldDuration()
    {
        if (activeField != null)
        {
            return activeField.GetRemainingDuration();
        }
        return 0f;
    }
}

