using System.Collections.Generic;
using UnityEngine;

//Data base matching item names to the object, used to respawn back items
[CreateAssetMenu(fileName = "ItemDatabase", menuName = "ScriptableObjects/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [System.Serializable]
    public class ItemEntry
    {
        [Tooltip("The unique name of the item")]
        public string itemID;
        
        [Tooltip("The prefab for this item")]
        public GameObject prefab;
    }
    
    [Header("All Items in the Game")]
    public List<ItemEntry> allItems = new List<ItemEntry>();
    
    //Get a prefab by its ID
    public GameObject GetPrefab(string itemID)
    {
        if (string.IsNullOrEmpty(itemID))
        {
            Debug.LogWarning("[ItemDatabase] Cannot get prefab for null or empty itemID!");
            return null;
        }
        
        foreach (var entry in allItems)
        {
            if (entry.itemID == itemID && entry.prefab != null)
            {
                return entry.prefab;
            }
        }
        
        Debug.LogWarning($"[ItemDatabase] No prefab found for item ID: {itemID}");
        return null;
    }
    
    //Check if an item exists in the database
    public bool HasItem(string itemID)
    {
        foreach (var entry in allItems)
        {
            if (entry.itemID == itemID && entry.prefab != null)
            {
                return true;
            }
        }
        return false;
    }
    
    //Validate the database
    [ContextMenu("Validate Database")]
    public void ValidateDatabase()
    {
        HashSet<string> seenIDs = new HashSet<string>();
        int duplicates = 0;
        int missingPrefabs = 0;
        
        foreach (var entry in allItems)
        {
            if (string.IsNullOrEmpty(entry.itemID))
            {
                Debug.LogWarning("[ItemDatabase] Found entry with empty itemID!");
                continue;
            }
            
            if (entry.prefab == null)
            {
                Debug.LogWarning($"[ItemDatabase] Item '{entry.itemID}' has no prefab assigned!");
                missingPrefabs++;
                continue;
            }
            
            if (seenIDs.Contains(entry.itemID))
            {
                Debug.LogWarning($"[ItemDatabase] Duplicate itemID found: {entry.itemID}");
                duplicates++;
            }
            else
            {
                seenIDs.Add(entry.itemID);
            }
        }
        
        if (duplicates == 0 && missingPrefabs == 0)
        {
            Debug.Log($"[ItemDatabase] Validation passed! {allItems.Count} items registered.");
        }
        else
        {
            Debug.LogWarning($"[ItemDatabase] Validation found {duplicates} duplicates and {missingPrefabs} missing prefabs.");
        }
    }
}

