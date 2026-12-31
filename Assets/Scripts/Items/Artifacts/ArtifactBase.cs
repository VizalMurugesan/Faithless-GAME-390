using FMODUnity;
using UnityEngine;

//Base class for artifacts
public abstract class ArtifactBase : Item
{
    [Header("Artifact Settings")]
    [SerializeField] protected string artifactName;
    [SerializeField] protected string artifactDescription;
    [SerializeField] protected EventReference activateSound;

    protected GameObject currentPlayer;
    protected bool isActive = false;
    
    protected virtual void Awake()
    {
        if (!string.IsNullOrEmpty(artifactName))
        {
            ItemName = artifactName;
        }
        
        if (!string.IsNullOrEmpty(artifactDescription))
        {
            Description = artifactDescription;
        }
    }
    
    //Called on pickup
    public virtual void OnPickup(GameObject player)
    {
        if (isActive)
        {
            Debug.LogWarning($"{artifactName}: Already active!");
            return;
        }
        
        currentPlayer = player;
        isActive = true;
        
        CodexEntry codexEntry = GetComponent<CodexEntry>();
        if (codexEntry != null && CodexManager.Instance != null)
            CodexManager.Instance.UnlockEntry(codexEntry.codexID);
        
        ApplyEffect(player);
        SFXManager.Instance.PlaySFX(activateSound);

        Debug.Log($"[{artifactName}] Picked up by {player.name}. Effect applied!");
    }
    
    //Called when dropped
    public virtual void OnDrop()
    {
        if (!isActive || currentPlayer == null)
        {
            Debug.LogWarning($"{artifactName}: Not active or no player!");
            return;
        }
        
        RemoveEffect(currentPlayer);
        
        Debug.Log($"[{artifactName}] Dropped by {currentPlayer.name}. Effect removed!");
        
        isActive = false;
        currentPlayer = null;
    }

    public virtual void GreedyBasketEffect(GameObject player)
    {
        // Default implementation does nothing
    }

    //Apply effect
    protected abstract void ApplyEffect(GameObject player);
    
    //Remove effect
    protected abstract void RemoveEffect(GameObject player);
    
    public override void OnUse()
    {
        Debug.Log($"{artifactName} is a passive artifact and cannot be used directly.");
    }
    
    public string GetArtifactName()
    {
        return artifactName;
    }
    
    public string GetArtifactDescription()
    {
        return artifactDescription;
    }
    
    public bool IsActive()
    {
        return isActive;
    }

    protected virtual void OnDestroy()
    {
        if (isActive && currentPlayer != null)
        {
            RemoveEffect(currentPlayer);
        }
    }
}

