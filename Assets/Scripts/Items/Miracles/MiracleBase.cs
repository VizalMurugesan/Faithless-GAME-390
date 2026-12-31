using FMODUnity;
using UnityEngine;

//Abstract Base class for all miracles
public abstract class MiracleBase : MonoBehaviour
{
    [Header("Miracle Info")]
    [SerializeField] protected string miracleName = "Unnamed Miracle";
    [SerializeField] protected Sprite icon;
    [SerializeField] protected string description = "";
    
    [Header("Miracle Settings")]
    [SerializeField] protected float hpCost = 10f;
    [SerializeField] protected float cooldownTime = 10f;
    [SerializeField] protected EventReference activateSound;

    [Header("Pickup Settings")]
    [SerializeField] protected LayerMask playerLayer;
    
    protected bool isPickedUp = false;
    protected bool isOnCooldown = false;
    protected float cooldownTimer = 0f;
    protected HealthSystem playerHealth;
    
    protected CircleCollider2D pickupCollider;
    protected SpriteRenderer spriteRenderer;
    [SerializeField] GameObject pickupEffect;

    protected virtual void Awake()
    {
        //Pickup setup
        pickupCollider = GetComponent<CircleCollider2D>();

        if (pickupCollider == null)
        {
            pickupCollider = gameObject.AddComponent<CircleCollider2D>();
            pickupCollider.isTrigger = true;
            pickupCollider.radius = 0.5f;
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    //Cooldown
    protected virtual void Update()
    {
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                isOnCooldown = false;
                cooldownTimer = 0f;
                OnCooldownComplete();
            }
        }
    }
    
    //-----------------------
    //Abstract class methods
    //-----------------------

    //Used to apply miracle's individual effects
    protected abstract void ApplyEffect(GameObject player);
    

    //Called when cooldown is done
    protected virtual void OnCooldownComplete()
    {
        Debug.Log($"{miracleName} cooldown complete!");
    }
    
    //-----------------------------
    //Method for inventory systems
    //-----------------------------

    //Called when player picks up a miracle
    public virtual void PickUp(GameObject player)
    {
        if (isPickedUp) return;
        
        isPickedUp = true;
        //Used to drain the Radiance
        playerHealth = player.GetComponent<HealthSystem>();
        
        CodexEntry codexEntry = GetComponent<CodexEntry>();
        if (codexEntry != null && CodexManager.Instance != null)
            CodexManager.Instance.UnlockEntry(codexEntry.codexID);
        
        if (playerHealth == null)
        {
            Debug.LogError($"{miracleName}: Player has no HealthSystem!");
        }
        
        //Hide visuals
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        if (pickupCollider != null)
        {
            pickupCollider.enabled = false;
        }
        if (pickupEffect != null)
        {
            pickupEffect.SetActive(false);
        }

        //Parent to player
        transform.SetParent(player.transform);
        transform.localPosition = Vector3.zero;
        SFXManager.Instance.PlaySFX(activateSound);

        Debug.Log($"{miracleName} picked up!");
    }
    

    //Used for dropping the miracle
    public virtual void Drop(Vector2 position)
    {
        if (!isPickedUp) return;
        
        isPickedUp = false;
        playerHealth = null;
        
        //Unparent from player
        transform.SetParent(null);
        transform.position = position;
        
        //Show visuals again
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
        if (pickupCollider != null)
        {
            pickupCollider.enabled = true;
        }
        
        Debug.Log($"{miracleName} dropped at {position}");
    }
    

    //Used when the player activates the miracle
    public virtual void Activate(GameObject player)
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
        
        //Apply Miracle
        ApplyEffect(player);
        
        //Start cooldown
        StartCooldown();
    }
    

    //Check if miracle can be activated
    public virtual bool CanActivate()
    {
        if (isOnCooldown) return false;
        if (playerHealth == null) return false;
        if (playerHealth.CurrentHealth <= hpCost) return false;
        return true;
    }
    

    //Debug
    public virtual string GetBlockReason()
    {
        if (isOnCooldown) return $"On cooldown ({cooldownTimer:F1}s remaining)";
        if (playerHealth == null) return "No player";
        if (playerHealth.CurrentHealth <= hpCost) return "Not enough HP";
        return "Ready";
    }
    

    //Cooldown timer
    protected void StartCooldown()
    {
        isOnCooldown = true;
        cooldownTimer = cooldownTime;
    }
    
    //For save system: restore cooldown state
    public void SetCooldown(float remainingTime)
    {
        if (remainingTime > 0)
        {
            isOnCooldown = true;
            cooldownTimer = remainingTime;
        }
        else
        {
            isOnCooldown = false;
            cooldownTimer = 0f;
        }
    }
    
    //---------------------------
    //Getters for Inventory & UI
    //---------------------------

    public string GetName() => miracleName;
    public Sprite GetIcon() => icon;
    public string GetDescription() => description;
    public float GetHPCost() => hpCost;
    public float GetCooldownTime() => cooldownTime;
    public bool IsOnCooldown() => isOnCooldown;
    public float GetRemainingCooldown() => cooldownTimer;
    public bool IsPickedUp() => isPickedUp;
    
    //-------------------------------------
    //Miracle data structure for Inventory
    //-------------------------------------

    public MiracleData GetData()
    {
        return new MiracleData
        {
            name = miracleName,
            icon = icon,
            description = description,
            hpCost = hpCost,
            cooldownTime = cooldownTime,
            isOnCooldown = isOnCooldown,
            remainingCooldown = cooldownTimer,
            miracleInstance = this
        };
    }
}

[System.Serializable]
public struct MiracleData
{
    public string name;
    public Sprite icon;
    public string description;
    public float hpCost;
    public float cooldownTime;
    public bool isOnCooldown;
    public float remainingCooldown;
    public MiracleBase miracleInstance;
}

