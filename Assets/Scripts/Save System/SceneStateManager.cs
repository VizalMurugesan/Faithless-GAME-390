using System.Collections.Generic;
using UnityEngine;

//Manages the state of all objects in a scene
public class SceneStateManager : MonoBehaviour
{
    [Header("Item Database")]
    [SerializeField] private ItemDatabase itemDatabase;
    
    private List<LootChest> registeredChests = new List<LootChest>();
    private List<Door> registeredDoors = new List<Door>();
    private List<Item> registeredGroundItems = new List<Item>();
    private List<GameObject> registeredEnemies = new List<GameObject>();
    
    private void Start()
    {
        Debug.Log($"[SceneStateManager] Initialized in scene: {gameObject.scene.name}");
        
        AutoRegisterObjects();
    }
    
    //Automatically find and register all saveable objects in the scene
    private void AutoRegisterObjects()
    {
        LootChest[] chests = FindObjectsByType<LootChest>(FindObjectsSortMode.None);
        foreach (var chest in chests)
        {
            RegisterChest(chest);
        }
        
        Door[] doors = FindObjectsByType<Door>(FindObjectsSortMode.None);
        foreach (var door in doors)
        {
            RegisterDoor(door);
        }
        
        Item[] items = FindObjectsByType<Item>(FindObjectsSortMode.None);
        foreach (var item in items)
        {
            RegisterGroundItem(item);
        }
        
        Debug.Log($"[SceneStateManager] Found {items.Length} pre-placed items in scene, registered for tracking");
        
        HealthSystem[] healthSystems = FindObjectsByType<HealthSystem>(FindObjectsSortMode.None);
        int enemiesWithTag = 0;
        int enemiesWithID = 0;
        
        foreach (var healthSystem in healthSystems)
        {
            bool hasEnemyTag = healthSystem.CompareTag("Enemy");
            bool hasUniqueID = healthSystem.GetComponent<UniqueID>() != null;
            
            if (hasEnemyTag) enemiesWithTag++;
            if (hasUniqueID) enemiesWithID++;
            
            if (hasEnemyTag && hasUniqueID)
            {
                RegisterEnemy(healthSystem.gameObject);
            }
            else if (hasEnemyTag && !hasUniqueID)
            {
                Debug.LogWarning($"[SceneStateManager] Enemy '{healthSystem.gameObject.name}' has 'Enemy' tag but no UniqueID component!");
            }
        }
        
        Debug.Log($"[SceneStateManager] Auto-registered: {registeredChests.Count} chests, {registeredDoors.Count} doors, " +
                  $"{registeredGroundItems.Count} runtime-spawned items, {registeredEnemies.Count} enemies");
        Debug.Log($"[SceneStateManager] Enemy debug: Found {healthSystems.Length} HealthSystems, {enemiesWithTag} with 'Enemy' tag, {enemiesWithID} with UniqueID");
    }
    
    public void RegisterChest(LootChest chest)
    {
        if (!registeredChests.Contains(chest))
        {
            registeredChests.Add(chest);
        }
    }
    
    public void RegisterDoor(Door door)
    {
        if (!registeredDoors.Contains(door))
        {
            registeredDoors.Add(door);
        }
    }
    
    public void RegisterGroundItem(Item item)
    {
        if (!registeredGroundItems.Contains(item))
        {
            registeredGroundItems.Add(item);
        }
    }
    
    public void RegisterEnemy(GameObject enemy)
    {
        if (!registeredEnemies.Contains(enemy))
        {
            registeredEnemies.Add(enemy);
        }
    }
    
    public void UnregisterChest(LootChest chest)
    {
        registeredChests.Remove(chest);
    }
    
    public void UnregisterDoor(Door door)
    {
        registeredDoors.Remove(door);
    }
    
    public void UnregisterGroundItem(Item item)
    {
        registeredGroundItems.Remove(item);
    }
    
    public void UnregisterEnemy(GameObject enemy)
    {
        registeredEnemies.Remove(enemy);
    }
    
    //CCurrent state of objects in the scene
    public SceneStateData CaptureSceneState()
    {
        SceneStateData stateData = new SceneStateData();
        stateData.sceneName = gameObject.scene.name;
        
        foreach (var chest in registeredChests)
        {
            if (chest == null) continue;
            
            UniqueID uniqueID = chest.GetComponent<UniqueID>();
            if (uniqueID != null)
            {
                ChestStateData chestData = new ChestStateData();
                chestData.uniqueID = uniqueID.GetID();
                chestData.isOpened = chest.HasBeenOpened();
                stateData.chests.Add(chestData);
                
                Debug.Log($"[SceneStateManager] Captured chest {uniqueID.GetID().Substring(0, 8)}...: isOpened={chestData.isOpened}");
            }
        }
        
        foreach (var door in registeredDoors)
        {
            if (door == null) continue;
            
            UniqueID uniqueID = door.GetComponent<UniqueID>();
            if (uniqueID != null)
            {
                DoorStateData doorData = new DoorStateData();
                doorData.uniqueID = uniqueID.GetID();
                doorData.doorID = door.GetDoorID();
                doorData.isOpen = door.isOpen;
                doorData.isLocked = door.locked;
                stateData.doors.Add(doorData);
            }
        }
        
        foreach (var item in registeredGroundItems)
        {
            if (item == null || !item.gameObject.activeInHierarchy) continue;
            
            UniqueID uniqueID = item.GetComponent<UniqueID>();
            if (uniqueID != null)
            {
                GroundItemData itemData = new GroundItemData();
                itemData.uniqueID = uniqueID.GetID();
                itemData.itemName = item.ItemName;
                itemData.position = new Vector2SerializableData(item.transform.position);
                
                if (item is MiracleItem)
                {
                    itemData.itemType = "Miracle";
                }
                else if (item is ArtifactBase)
                {
                    itemData.itemType = "Artifact";
                }
                else
                {
                    itemData.itemType = "Item";
                }
                //else if (item is Key)
                //{
                //    itemData.itemType = "Key";
                //    itemData.keyID = (item as Key).GetKeyID();
                //}
                
                stateData.groundItems.Add(itemData);
            }
        }
        
        foreach (var enemy in registeredEnemies)
        {
            if (enemy == null) continue;
            
            UniqueID uniqueID = enemy.GetComponent<UniqueID>();
            HealthSystem healthSystem = enemy.GetComponent<HealthSystem>();
            
            if (uniqueID != null && healthSystem != null)
            {
                EnemyStateData enemyData = new EnemyStateData();
                enemyData.uniqueID = uniqueID.GetID();
                enemyData.enemyType = enemy.name.Replace("(Clone)", "").Trim();
                enemyData.position = new Vector2SerializableData(enemy.transform.position);
                enemyData.currentHealth = healthSystem.currentHealth;
                enemyData.isDead = (healthSystem.currentHealth <= 0);
                
                stateData.enemies.Add(enemyData);
            }
        }
        
        Debug.Log($"[SceneStateManager] Captured state: {stateData.chests.Count} chests, {stateData.doors.Count} doors, " +
                  $"{stateData.groundItems.Count} ground items, {stateData.enemies.Count} enemies");
        
        return stateData;
    }
    
    public void RestoreSceneState(SceneStateData stateData)
    {
        if (stateData == null)
        {
            Debug.LogWarning("[SceneStateManager] Cannot restore null state data!");
            return;
        }
        
        Debug.Log($"[SceneStateManager] Restoring state for scene: {stateData.sceneName}");
        
        foreach (var chestData in stateData.chests)
        {
            LootChest chest = FindChestByID(chestData.uniqueID);
            if (chest != null)
            {
                Debug.Log($"[SceneStateManager] Restoring chest {chestData.uniqueID.Substring(0, 8)}...: isOpened={chestData.isOpened}");
                chest.RestoreState(chestData.isOpened);
            }
            else
            {
                Debug.LogWarning($"[SceneStateManager] Could not find chest with ID {chestData.uniqueID.Substring(0, 8)}... to restore!");
            }
        }
        
        foreach (var doorData in stateData.doors)
        {
            Door door = FindDoorByID(doorData.uniqueID);
            if (door != null)
            {
                door.RestoreState(doorData.isOpen, doorData.isLocked);
            }
        }
        
        RestoreGroundItems(stateData.groundItems);
        
        RestoreEnemies(stateData.enemies);
        
        Debug.Log($"[SceneStateManager] State restored!");
    }
    
    //Find a chest
    private LootChest FindChestByID(string uniqueID)
    {
        foreach (var chest in registeredChests)
        {
            if (chest == null) continue;
            
            UniqueID id = chest.GetComponent<UniqueID>();
            if (id != null && id.GetID() == uniqueID)
            {
                return chest;
            }
        }
        return null;
    }
    
    //Find a door
    private Door FindDoorByID(string uniqueID)
    {
        foreach (var door in registeredDoors)
        {
            if (door == null) continue;
            
            UniqueID id = door.GetComponent<UniqueID>();
            if (id != null && id.GetID() == uniqueID)
            {
                return door;
            }
        }
        return null;
    }
    
    //Restore ground items
    private void RestoreGroundItems(List<GroundItemData> itemDataList)
    {
        System.Collections.Generic.HashSet<string> savedItemIDs = new System.Collections.Generic.HashSet<string>();
        foreach (var itemData in itemDataList)
        {
            savedItemIDs.Add(itemData.uniqueID);
        }
        
        foreach (var item in registeredGroundItems.ToArray())
        {
            if (item == null) continue;
            
            UniqueID uniqueID = item.GetComponent<UniqueID>();
            if (uniqueID != null)
            {
                string itemID = uniqueID.GetID();
                
                if (!savedItemIDs.Contains(itemID))
                {
                    Debug.Log($"[SceneStateManager] Removing picked-up item: {item.ItemName} (ID: {itemID})");
                    registeredGroundItems.Remove(item);
                    Destroy(item.gameObject);
                }
            }
        }
        
        foreach (var itemData in itemDataList)
        {
            Item existingItem = FindItemByID(itemData.uniqueID);
            if (existingItem == null)
            {
                SpawnGroundItem(itemData);
            }
            else
            {
                existingItem.transform.position = itemData.position.ToVector2();
                Debug.Log($"[SceneStateManager] Pre-placed item '{itemData.itemName}' still on ground at {itemData.position.ToVector2()}");
            }
        }
    }
    
    //Find an item by its unique ID
    private Item FindItemByID(string uniqueID)
    {
        foreach (var item in registeredGroundItems)
        {
            if (item == null) continue;
            
            UniqueID id = item.GetComponent<UniqueID>();
            if (id != null && id.GetID() == uniqueID)
            {
                return item;
            }
        }
        return null;
    }
    
    //Spawn a ground item
    private void SpawnGroundItem(GroundItemData itemData)
    {
        if (itemDatabase == null)
        {
            Debug.LogWarning("[SceneStateManager] ItemDatabase is not assigned! Cannot spawn ground items.");
            return;
        }
        
        GameObject itemPrefab = itemDatabase.GetPrefab(itemData.itemName);
        if (itemPrefab == null)
        {
            Debug.LogWarning($"[SceneStateManager] No prefab found for ground item '{itemData.itemName}' in ItemDatabase!");
            return;
        }
        
        GameObject spawnedItem = Instantiate(itemPrefab, itemData.position.ToVector2(), Quaternion.identity);
        
        Item item = spawnedItem.GetComponent<Item>();
        if (item == null)
        {
            Debug.LogWarning($"[SceneStateManager] Spawned ground item '{itemData.itemName}' has no Item component!");
            Destroy(spawnedItem);
            return;
        }
        
        //if (itemData.itemType == "Key" && item is Key)
        //{
        //    Key key = item as Key;
        //    key.SetKeyID(itemData.keyID);
        //}
        
        UniqueID uniqueID = spawnedItem.GetComponent<UniqueID>();
        if (uniqueID != null)
        {
            uniqueID.SetID(itemData.uniqueID);
        }
        else
        {
            uniqueID = spawnedItem.AddComponent<UniqueID>();
            uniqueID.SetID(itemData.uniqueID);
        }
        
        RegisterGroundItem(item);
        
        Debug.Log($"[SceneStateManager] Spawned ground item '{itemData.itemName}' (type: {itemData.itemType}) at {itemData.position.ToVector2()}");
    }
    
    //Restore enemies
    private void RestoreEnemies(List<EnemyStateData> enemyStates)
    {
        System.Collections.Generic.HashSet<string> aliveEnemyIDs = new System.Collections.Generic.HashSet<string>();
        
        foreach (var enemyData in enemyStates)
        {
            if (!enemyData.isDead)
            {
                aliveEnemyIDs.Add(enemyData.uniqueID);
            }
        }
        
        foreach (var enemy in registeredEnemies.ToArray())
        {
            if (enemy == null) continue;
            
            UniqueID uniqueID = enemy.GetComponent<UniqueID>();
            if (uniqueID == null) continue;
            
            string enemyID = uniqueID.GetID();
            
            if (!aliveEnemyIDs.Contains(enemyID))
            {
                Debug.Log($"[SceneStateManager] Removing dead enemy: {enemy.name} (ID: {enemyID})");
                registeredEnemies.Remove(enemy);
                Destroy(enemy);
            }
        }
        
        foreach (var enemyData in enemyStates)
        {
            if (enemyData.isDead) continue;
            
            GameObject enemy = FindEnemyByID(enemyData.uniqueID);
            if (enemy != null)
            {
                enemy.transform.position = enemyData.position.ToVector2();
                
                HealthSystem healthSystem = enemy.GetComponent<HealthSystem>();
                if (healthSystem != null)
                {
                    healthSystem.currentHealth = enemyData.currentHealth;
                }
                
                Debug.Log($"[SceneStateManager] Restored enemy: {enemyData.enemyType} at {enemyData.position.ToVector2()}, HP: {enemyData.currentHealth}");
            }
            else
            {
                Debug.Log($"[SceneStateManager] TODO: Spawn enemy {enemyData.enemyType} at {enemyData.position.ToVector2()}");
            }
        }
    }
    
    private GameObject FindEnemyByID(string uniqueID)
    {
        foreach (var enemy in registeredEnemies)
        {
            if (enemy == null) continue;
            
            UniqueID id = enemy.GetComponent<UniqueID>();
            if (id != null && id.GetID() == uniqueID)
            {
                return enemy;
            }
        }
        return null;
    }
}

