using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//Singleton that will handle scene states even when changing
//Auto saves scenes
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    
    private Dictionary<string, SceneStateData> sceneStates = new Dictionary<string, SceneStateData>();
    
    [Header("Item Database")]
    [SerializeField] private ItemDatabase itemDatabase;
    
    [Header("Character & Session Data")]
    [SerializeField] private string selectedCharacterType = "";
    [SerializeField] private float playtimeSeconds = 0f;
    private float sessionStartTime;
    
    private PlayerSaveData persistentPlayerData = null;
    
    //Singleton
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        sessionStartTime = Time.time;
        
        Debug.Log("[GameStateManager] Initialized and persisting across scenes.");
    }
    
    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    //Track playtime if we want to
    private void Update()
    {
        playtimeSeconds += Time.deltaTime;
    }
    
    //Called when a scene is about to unload, saving its state
    private void OnSceneUnloaded(Scene scene)
    {
        Debug.Log($"[GameStateManager] Scene unloaded: {scene.name}");
    }
    
    //Called when a scene finishes loading, restoring its state
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[GameStateManager] Scene loaded: {scene.name}");
        
        StartCoroutine(RestoreSceneStateCoroutine(scene.name));
    }
    
    //Wait timer to ensure proper load
    private System.Collections.IEnumerator RestoreSceneStateCoroutine(string sceneName)
    {
        yield return null;
        
        //Restore the scene state
        if (HasSceneState(sceneName))
        {
            Debug.Log($"[GameStateManager] Restoring state for {sceneName}");
            
            SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
            if (sceneManager != null)
            {
                SceneStateData stateData = GetSceneState(sceneName);
                sceneManager.RestoreSceneState(stateData);
            }
            else
            {
                Debug.LogWarning($"[GameStateManager] No SceneStateManager found in {sceneName} to restore state!");
            }
        }
        else
        {
            Debug.Log($"[GameStateManager] No saved state for {sceneName} - fresh scene.");
        }
        
        if (persistentPlayerData != null)
        {
            float timeout = 5f;
            float elapsed = 0f;
            
            while (elapsed < timeout)
            {
                GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
                if (players.Length > 0)
                {
                    Debug.Log($"[GameStateManager] Player found after {elapsed:F2}s, restoring inventory...");
                    yield return new WaitForSeconds(0.1f);
                    RestorePlayerInventory();
                    break;
                }
                
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.1f;
            }
            
            if (elapsed >= timeout)
            {
                Debug.LogWarning("[GameStateManager] Timeout waiting for player to spawn! Inventory not restored.");
            }
        }
    }
    
    //Restore player inventory
    private void RestorePlayerInventory()
    {
        if (itemDatabase == null)
        {
            Debug.LogError("[GameStateManager] ItemDatabase is not assigned! Cannot restore inventory.");
            return;
        }
        
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        
        if (players.Length == 0)
        {
            Debug.LogWarning("[GameStateManager] No player found to restore inventory!");
            return;
        }
        
        GameObject player = players[0];
        InventoryManager inventory = player.GetComponentInChildren<InventoryManager>();
        
        if (inventory == null)
        {
            Debug.LogWarning("[GameStateManager] Player has no InventoryManager!");
            return;
        }
        
        Debug.Log($"[GameStateManager] Restoring inventory: {persistentPlayerData.miracleSlots.Count} miracle slots, {persistentPlayerData.generalSlots.Count} general slots");
        
        inventory.MiracleCount = 0;
        inventory.GeneralCount = 0;
        
        for (int i = 0; i < persistentPlayerData.miracleSlots.Count && i < inventory.MiracleItemSlots.Length; i++)
        {
            InventorySlotData slotData = persistentPlayerData.miracleSlots[i];
            if (slotData != null && !string.IsNullOrEmpty(slotData.itemID))
            {
                GameObject itemPrefab = itemDatabase.GetPrefab(slotData.itemID);
                if (itemPrefab != null)
                {
                    GameObject spawnedItem = Instantiate(itemPrefab, player.transform.position, Quaternion.identity);
                    spawnedItem.SetActive(false);
                    
                    Item item = spawnedItem.GetComponent<Item>();
                    if (item != null)
                    {
                        inventory.MiracleItemSlots[i].AddItem(item);
                        inventory.MiracleCount++;
                        
                        MiracleItem miracleItem = item as MiracleItem;
                        if (miracleItem != null)
                        {
                            MiracleBase miracleBase = miracleItem.GetMiracleBase();
                            if (miracleBase != null)
                            {
                                miracleBase.SetCooldown(slotData.cooldownRemaining);
                            }
                        }
                        
                        Debug.Log($"[GameStateManager] Restored miracle '{slotData.itemID}' to slot {i}");
                    }
                    else
                    {
                        Debug.LogWarning($"[GameStateManager] Spawned miracle prefab '{slotData.itemID}' has no Item component!");
                        Destroy(spawnedItem);
                    }
                }
                else
                {
                    Debug.LogWarning($"[GameStateManager] No prefab found for miracle '{slotData.itemID}' in ItemDatabase!");
                }
            }
        }
        
        for (int i = 0; i < persistentPlayerData.generalSlots.Count && i < inventory.GeneralItemSlots.Length; i++)
        {
            InventorySlotData slotData = persistentPlayerData.generalSlots[i];
            if (slotData != null && !string.IsNullOrEmpty(slotData.itemID))
            {
                GameObject itemPrefab = itemDatabase.GetPrefab(slotData.itemID);
                if (itemPrefab != null)
                {
                    GameObject spawnedItem = Instantiate(itemPrefab, player.transform.position, Quaternion.identity);
                    spawnedItem.SetActive(false);
                    
                    Item item = spawnedItem.GetComponent<Item>();
                    if (item != null)
                    {
                        //if (slotData.itemType == "Key" && item is Key)
                        //{
                        //    Key key = item as Key;
                        //    key.SetKeyID(slotData.keyID);
                        //}
                        
                        inventory.GeneralItemSlots[i].AddItem(item);
                        inventory.GeneralCount++;
                        
                        if (item is ArtifactBase)
                        {
                            ArtifactBase artifact = item as ArtifactBase;
                            artifact.OnPickup(player);
                        }
                        
                        Debug.Log($"[GameStateManager] Restored item '{slotData.itemID}' (type: {slotData.itemType}) to slot {i}");
                    }
                    else
                    {
                        Debug.LogWarning($"[GameStateManager] Spawned item prefab '{slotData.itemID}' has no Item component!");
                        Destroy(spawnedItem);
                    }
                }
                else
                {
                    Debug.LogWarning($"[GameStateManager] No prefab found for item '{slotData.itemID}' in ItemDatabase!");
                }
            }
        }
        
        Debug.Log($"[GameStateManager] Inventory restoration complete! Miracles: {inventory.MiracleCount}, General: {inventory.GeneralCount}");
    }
    
    //Load player data from save file (called when loading a save)
    public void LoadPlayerData(PlayerSaveData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[GameStateManager] Cannot load null player data!");
            return;
        }
        
        persistentPlayerData = data;
        Debug.Log($"[GameStateManager] Loaded player data: {data.miracleSlots.Count} miracles, {data.generalSlots.Count} general items");
    }
    
    //Gets player's inventory before scene change
    public void CapturePlayerInventory(GameObject player)
    {
        if (player == null) return;
        
        InventoryManager inventory = player.GetComponentInChildren<InventoryManager>();
        if (inventory == null)
        {
            Debug.LogWarning("[GameStateManager] Cannot capture inventory - player has no InventoryManager!");
            return;
        }
        
        if (persistentPlayerData == null)
        {
            persistentPlayerData = new PlayerSaveData();
        }
        
        persistentPlayerData.miracleSlots.Clear();
        persistentPlayerData.generalSlots.Clear();
        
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
                
                persistentPlayerData.miracleSlots.Add(slotData);
                Debug.Log($"[GameStateManager] Captured miracle: {slotData.itemID}");
            }
            else
            {
                persistentPlayerData.miracleSlots.Add(null);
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
                
                persistentPlayerData.generalSlots.Add(slotData);
                Debug.Log($"[GameStateManager] Captured item: {slotData.itemID} (type: {slotData.itemType})");
            }
            else
            {
                persistentPlayerData.generalSlots.Add(null);
            }
        }
        
        Debug.Log($"[GameStateManager] Captured player inventory: {inventory.MiracleCount} miracles, {inventory.GeneralCount} general items");
    }
    
    //Save a scene's state to the dictionary
    public void SaveSceneState(string sceneName, SceneStateData stateData)
    {
        if (sceneStates.ContainsKey(sceneName))
        {
            sceneStates[sceneName] = stateData;
            Debug.Log($"[GameStateManager] Updated state for scene: {sceneName}");
        }
        else
        {
            sceneStates.Add(sceneName, stateData);
            Debug.Log($"[GameStateManager] Saved new state for scene: {sceneName}");
        }
    }
    
    //Get a scene's state
    public SceneStateData GetSceneState(string sceneName)
    {
        if (sceneStates.ContainsKey(sceneName))
        {
            return sceneStates[sceneName];
        }
        return null;
    }
    
    //Check if a scene has saved state
    public bool HasSceneState(string sceneName)
    {
        return sceneStates.ContainsKey(sceneName);
    }
    
    //Get all scene states
    public List<SceneStateData> GetAllSceneStates()
    {
        List<SceneStateData> allStates = new List<SceneStateData>();
        foreach (var kvp in sceneStates)
        {
            allStates.Add(kvp.Value);
        }
        return allStates;
    }
    
    //Load all scene states
    public void LoadAllSceneStates(List<SceneStateData> states)
    {
        sceneStates.Clear();
        foreach (var state in states)
        {
            sceneStates[state.sceneName] = state;
        }
        Debug.Log($"[GameStateManager] Loaded {states.Count} scene states from save file.");
    }
    
    //Clear all scene states
    public void ClearAllSceneStates()
    {
        sceneStates.Clear();
        playtimeSeconds = 0f;
        sessionStartTime = Time.time;
        Debug.Log("[GameStateManager] Cleared all scene states for new game.");
    }
    
    //Character and playtime management
    public void SetCharacterType(string characterType)
    {
        selectedCharacterType = characterType;
    }
    
    public string GetCharacterType()
    {
        return selectedCharacterType;
    }
    
    public float GetPlaytime()
    {
        return playtimeSeconds;
    }
    
    public void SetPlaytime(float seconds)
    {
        playtimeSeconds = seconds;
    }
}

