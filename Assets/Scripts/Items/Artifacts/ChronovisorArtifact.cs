using UnityEngine;

public class ChronovisorArtifact : ArtifactBase
{
    [Header("Chronovisor Settings")]
    [SerializeField] private float reviveHealthPercentage = 0.5f;
    
    [Header("Respawn VFX (Optional)")]
    [SerializeField] private GameObject respawnVFXPrefab;
    [SerializeField] private float respawnVFXDuration = 1f;
    
    private HealthSystem playerHealth;
    private Vector3 originalSpawnPosition;
    private bool hasBeenUsed = false;
    
    protected override void Awake()
    {
        base.Awake();
        
        originalSpawnPosition = transform.position;
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Chronovisor";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Prevents death once, reviving you with {reviveHealthPercentage * 100}% HP. Consumed on use.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        hasBeenUsed = false;
        
        playerHealth = player.GetComponent<HealthSystem>();
        
        if (playerHealth != null)
        {
            playerHealth.RegisterDamageInterceptor(OnDamageIntercepted);
            Debug.Log($"[Chronovisor] Applied to {player.name}. You will be revived once if you die!");
        }
        else
        {
            Debug.LogWarning($"[Chronovisor] Could not find HealthSystem on {player.name}!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (playerHealth != null)
        {
            playerHealth.UnregisterDamageInterceptor(OnDamageIntercepted);
            Debug.Log($"[Chronovisor] Damage interceptor unregistered from {player.name}.");
        }
        
        playerHealth = null;
        currentPlayer = null;
    }
    
    private bool OnDamageIntercepted(float damageAmount)
    {
        if (hasBeenUsed) return false;
        if (playerHealth == null) return false;
        
        float healthAfterDamage = playerHealth.CurrentHealth - damageAmount;
        
        if (healthAfterDamage <= 0)
        {
            Debug.Log($"[Chronovisor] Fatal damage detected! Activating second chance...");
            
            hasBeenUsed = true;
            
            float reviveHealth = playerHealth.MaxHealth * reviveHealthPercentage;
            
            playerHealth.UnregisterDamageInterceptor(OnDamageIntercepted);
            Debug.Log($"[Chronovisor] Damage interceptor unregistered.");
            
            playerHealth.SetHealth(reviveHealth);
            
            Debug.Log($"[Chronovisor] {currentPlayer.name} revived with {reviveHealth} HP!");
            
            if (respawnVFXPrefab != null && currentPlayer != null)
            {
                GameObject vfx = Instantiate(respawnVFXPrefab, currentPlayer.transform.position, Quaternion.identity);
                ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    ps.Play();
                }
                Destroy(vfx, respawnVFXDuration);
            }
            
            RemoveFromInventoryAndRespawn();
            
            return true;
        }
        
        return false;
    }
    
    private void RemoveFromInventoryAndRespawn()
    {
        if (currentPlayer == null) return;
        
        GameObject playerToRemoveFrom = currentPlayer;
        InventoryManager inventoryManager = playerToRemoveFrom.GetComponentInChildren<InventoryManager>();
        
        isActive = false;
        currentPlayer = null;
        playerHealth = null;
        
        if (inventoryManager != null)
        {
            foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
            {
                if (slot.IsFull && slot.item == this)
                {
                    slot.DiscardItemInSlot();
                    slot.ResetSlot();
                    inventoryManager.GeneralCount--;
                    
                    Debug.Log($"[Chronovisor] Removed from {playerToRemoveFrom.name}'s inventory.");
                    break;
                }
            }
        }
        
        hasBeenUsed = false;
        
        gameObject.SetActive(true);
        transform.position = originalSpawnPosition;
        
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.enabled = true;
        }
        
        SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
        if (sceneManager != null)
        {
            sceneManager.RegisterGroundItem(this);
            Debug.Log($"[Chronovisor] Respawned at original location: {originalSpawnPosition}");
        }
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (playerHealth != null)
        {
            playerHealth.UnregisterDamageInterceptor(OnDamageIntercepted);
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && currentPlayer != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, originalSpawnPosition);
            Gizmos.DrawWireSphere(originalSpawnPosition, 0.5f);
        }
        else
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}

