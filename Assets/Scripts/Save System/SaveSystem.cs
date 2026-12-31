using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

//Handles saving and loading game data using JSON

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    
    private string saveDirectory;
    private const string SAVE_FILE_PREFIX = "SaveSlot";
    private const string SAVE_FILE_EXTENSION = ".json";
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        saveDirectory = Application.persistentDataPath + "/Saves/";
        
        if (!Directory.Exists(saveDirectory))
        {
            Directory.CreateDirectory(saveDirectory);
            Debug.Log($"[SaveSystem] Created save directory: {saveDirectory}");
        }
        
        Debug.Log($"[SaveSystem] Initialized. Save directory: {saveDirectory}");
    }
    
    //Save the current game state to a specific slot
    public bool SaveGame(int slotNumber, GameObject player)
    {
        if (slotNumber < 1 || slotNumber > 3)
        {
            Debug.LogError($"[SaveSystem] Invalid slot number: {slotNumber}. Must be 1-3.");
            return false;
        }
        
        try
        {
            SaveData saveData = new SaveData();
            
            saveData.saveSlotNumber = slotNumber;
            saveData.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            saveData.playtime = GameStateManager.Instance.GetPlaytime();
            saveData.currentSceneName = SceneManager.GetActiveScene().name;
            
            saveData.playerData = GatherPlayerData(player);
            
            saveData.allSceneStates = GameStateManager.Instance.GetAllSceneStates();
            
            SceneStateManager currentSceneManager = FindAnyObjectByType<SceneStateManager>();
            if (currentSceneManager != null)
            {
                SceneStateData currentSceneState = currentSceneManager.CaptureSceneState();
                
                bool foundCurrentScene = false;
                for (int i = 0; i < saveData.allSceneStates.Count; i++)
                {
                    if (saveData.allSceneStates[i].sceneName == saveData.currentSceneName)
                    {
                        saveData.allSceneStates[i] = currentSceneState;
                        foundCurrentScene = true;
                        break;
                    }
                }
                
                if (!foundCurrentScene)
                {
                    saveData.allSceneStates.Add(currentSceneState);
                }
            }
            
            //Convert to JSON
            string json = JsonUtility.ToJson(saveData, true);
            
            string filePath = GetSaveFilePath(slotNumber);
            File.WriteAllText(filePath, json);
            
            Debug.Log($"[SaveSystem] Game saved to slot {slotNumber}: {filePath}");
            Debug.Log($"[SaveSystem] Saved {saveData.allSceneStates.Count} scene states");
            
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Failed to save game: {e.Message}");
            return false;
        }
    }
    
    //Load a game
    public SaveData LoadGame(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > 3)
        {
            Debug.LogError($"[SaveSystem] Invalid slot number: {slotNumber}. Must be 1-3.");
            return null;
        }
        
        string filePath = GetSaveFilePath(slotNumber);
        
        if (!File.Exists(filePath))
        {
            Debug.Log($"[SaveSystem] No save file found in slot {slotNumber} (slot is empty)");
            return null;
        }
        
        try
        {
            string json = File.ReadAllText(filePath);
            
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);
            
            Debug.Log($"[SaveSystem] Game loaded from slot {slotNumber}");
            Debug.Log($"[SaveSystem] Scene: {saveData.currentSceneName}, Character: {saveData.playerData.characterType}");
            Debug.Log($"[SaveSystem] Loaded {saveData.allSceneStates.Count} scene states");
            
            return saveData;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Failed to load game: {e.Message}");
            return null;
        }
    }
    
    //Check if a save slot has data
    public bool DoesSaveExist(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > 3) return false;
        
        string filePath = GetSaveFilePath(slotNumber);
        return File.Exists(filePath);
    }
    
    //Get save file info for UI display
    public SaveData GetSaveInfo(int slotNumber)
    {
        return LoadGame(slotNumber);
    }
    
    //Delete a save slot
    public bool DeleteSave(int slotNumber)
    {
        if (slotNumber < 1 || slotNumber > 3) return false;
        
        string filePath = GetSaveFilePath(slotNumber);
        
        if (File.Exists(filePath))
        {
            try
            {
                File.Delete(filePath);
                Debug.Log($"[SaveSystem] Deleted save slot {slotNumber}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Failed to delete save: {e.Message}");
                return false;
            }
        }
        
        return false;
    }
    
    //Get full file path for a save slot
    private string GetSaveFilePath(int slotNumber)
    {
        return saveDirectory + SAVE_FILE_PREFIX + slotNumber + SAVE_FILE_EXTENSION;
    }
    
    //Gather all player data for saving
    private PlayerSaveData GatherPlayerData(GameObject player)
    {
        PlayerSaveData data = new PlayerSaveData();
        
        data.characterType = GameStateManager.Instance.GetCharacterType();
        
        data.position = new Vector2SerializableData(player.transform.position);
        
        HealthSystem healthSystem = player.GetComponent<HealthSystem>();
        if (healthSystem != null)
        {
            data.currentHealth = healthSystem.currentHealth;
            data.maxHealth = healthSystem.maxHealth;
        }
        
        LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
        if (lantern != null)
        {
            data.lanternOil = lantern.currentOil;
            data.maxLanternOil = lantern.maxOil;
        }
        
        InventoryManager inventory = player.GetComponentInChildren<InventoryManager>();
        if (inventory != null)
        {
            foreach (var slot in inventory.MiracleItemSlots)
            {
                if (slot.IsFull && slot.item != null)
                {
                    InventorySlotData slotData = new InventorySlotData();
                    slotData.itemID = slot.item.ItemName;
                    slotData.itemType = "Miracle";
                    
                    MiracleItem miracleItem = slot.item as MiracleItem;
                    if (miracleItem != null)
                    {
                        slotData.cooldownRemaining = miracleItem.GetMiracleData().remainingCooldown;
                    }
                    
                    data.miracleSlots.Add(slotData);
                }
                else
                {
                    data.miracleSlots.Add(null);
                }
            }
            
            foreach (var slot in inventory.GeneralItemSlots)
            {
                if (slot.IsFull && slot.item != null)
                {
                    InventorySlotData slotData = new InventorySlotData();
                    slotData.itemID = slot.item.ItemName;
                    
                    if (slot.item is ArtifactBase)
                    {
                        slotData.itemType = "Artifact";
                    }
                    else
                    {
                        slotData.itemType = "Item";
                    }
                    //else if (slot.item is Key)
                    //{
                    //    slotData.itemType = "Key";
                    //    slotData.keyID = (slot.item as Key).GetKeyID();
                    //}
                    
                    data.generalSlots.Add(slotData);
                }
                else
                {
                    data.generalSlots.Add(null);
                }
            }
        }
        
        return data;
    }
    
    //Apply loaded player data to a player
    public void ApplyPlayerData(GameObject player, PlayerSaveData data)
    {
        if (player == null || data == null) return;
        
        player.transform.position = data.position.ToVector2();
        
        HealthSystem healthSystem = player.GetComponent<HealthSystem>();
        if (healthSystem != null)
        {
            healthSystem.maxHealth = data.maxHealth;
            healthSystem.currentHealth = data.currentHealth;
        }
        
        LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
        if (lantern != null)
        {
            lantern.maxOil = data.maxLanternOil;
            lantern.currentOil = data.lanternOil;
        }
        
        Debug.Log($"[SaveSystem] Applied player data. Health: {data.currentHealth}/{data.maxHealth}, Position: {data.position.ToVector2()}");
    }
}

