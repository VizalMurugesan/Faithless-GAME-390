using System;
using System.Collections.Generic;
using UnityEngine;

//Main save file data structure
[Serializable]
public class SaveData
{
    public int saveSlotNumber;
    public string timestamp;
    public float playtime;
    public string currentSceneName;
    
    public PlayerSaveData playerData;
    public List<SceneStateData> allSceneStates;
    
    public SaveData()
    {
        allSceneStates = new List<SceneStateData>();
        playerData = new PlayerSaveData();
    }
}

//Player-specific data
[Serializable]
public class PlayerSaveData
{
    public string characterType;
    public Vector2SerializableData position;
    public float currentHealth;
    public float maxHealth;
    public float lanternOil;
    public float maxLanternOil;
    
    public List<InventorySlotData> miracleSlots;
    public List<InventorySlotData> generalSlots;
    
    public PlayerSaveData()
    {
        miracleSlots = new List<InventorySlotData>();
        generalSlots = new List<InventorySlotData>();
    }
}

//Inventory slot data
[Serializable]
public class InventorySlotData
{
    public string itemID;
    public string itemType;
    public float cooldownRemaining;
    public int keyID;
}

//Scene Specifics
[Serializable]
public class SceneStateData
{
    public string sceneName;
    
    public List<ChestStateData> chests;
    public List<DoorStateData> doors;
    public List<GroundItemData> groundItems;
    public List<EnemyStateData> enemies;
    
    public SceneStateData()
    {
        chests = new List<ChestStateData>();
        doors = new List<DoorStateData>();
        groundItems = new List<GroundItemData>();
        enemies = new List<EnemyStateData>();
    }
}

//Chest specifics
[Serializable]
public class ChestStateData
{
    public string uniqueID;
    public bool isOpened;
}

//Door specifics
[Serializable]
public class DoorStateData
{
    public string uniqueID;
    public int doorID;
    public bool isOpen;
    public bool isLocked;
}

//Item on the ground
[Serializable]
public class GroundItemData
{
    public string uniqueID;
    public string itemType;
    public string itemName;
    public Vector2SerializableData position;
    public int keyID;
}

//Enemy specific
[Serializable]
public class EnemyStateData
{
    public string uniqueID;
    public string enemyType;
    public Vector2SerializableData position;
    public float currentHealth;
    public bool isDead;
}

//For serialization purposes to JSON
[Serializable]
public class Vector2SerializableData
{
    public float x;
    public float y;
    
    public Vector2SerializableData() { }
    
    public Vector2SerializableData(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
    
    public Vector2SerializableData(Vector2 vector)
    {
        this.x = vector.x;
        this.y = vector.y;
    }
    
    public Vector2 ToVector2()
    {
        return new Vector2(x, y);
    }
}



