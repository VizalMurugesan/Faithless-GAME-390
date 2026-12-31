using UnityEngine;

//Interactable save point
public class SavePoint : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float interactionRadius = 2f;
    [SerializeField] private bool healOnSave = true;
    [SerializeField] private bool refillLanternOnSave = true;
    
    [Header("UI Reference")]
    [SerializeField] private SavePointUI savePointUI;
    
    private GameObject nearbyPlayer;
    
    //Called by InteractionManager
    public void InteractWith(GameObject player)
    {
        nearbyPlayer = player;
        
        Debug.Log("[SavePoint] Player interacted with save point!");
        
        if (savePointUI != null)
        {
            savePointUI.OpenMenu(player, this);
        }
        else
        {
            Debug.LogWarning("[SavePoint] SavePointUI is not assigned! Falling back to test save.");
            TestSaveGame(player);
        }
    }
    
    private void TestSaveGame(GameObject player)
    {
        if (SaveSystem.Instance != null)
        {
            bool success = SaveSystem.Instance.SaveGame(1, player);
            
            if (success)
            {
                Debug.Log("[SavePoint] Game saved successfully!");
                
                if (healOnSave)
                {
                    HealPlayer(player);
                }
                
                if (refillLanternOnSave)
                {
                    RefillLantern(player);
                }
            }
            else
            {
                Debug.LogError("[SavePoint] Failed to save game!");
            }
        }
        else
        {
            Debug.LogError("[SavePoint] SaveSystem instance not found!");
        }
    }
    
    //Called after successful save
    public void OnSaveComplete(GameObject player, int slotNumber)
    {
        Debug.Log($"[SavePoint] Save complete to slot {slotNumber}!");
        
        if (healOnSave)
        {
            HealPlayer(player);
        }
        
        if (refillLanternOnSave)
        {
            RefillLantern(player);
        }
    }
    
    private void HealPlayer(GameObject player)
    {
        HealthSystem healthSystem = player.GetComponent<HealthSystem>();
        if (healthSystem != null)
        {
            healthSystem.Heal(healthSystem.MaxHealth);
            Debug.Log("[SavePoint] Player healed to full health!");
        }
    }
    
    private void RefillLantern(GameObject player)
    {
        LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
        if (lantern != null)
        {
            lantern.currentOil = lantern.maxOil;
            Debug.Log("[SavePoint] Lantern refilled!");
        }
    }
    
    public bool CanInteract()
    {
        return true;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}



