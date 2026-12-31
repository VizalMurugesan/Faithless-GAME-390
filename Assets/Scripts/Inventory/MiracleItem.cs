using UnityEngine;

//Adapter class that bridges the Item system with the MiracleBase system
//Needed in every miracle

[RequireComponent(typeof(MiracleBase))]
public class MiracleItem : Item
{
    private MiracleBase miracleBase;
    private GameObject currentPlayer;
    private bool hasBeenPickedUp = false;
    
    private void Awake()
    {
        miracleBase = GetComponent<MiracleBase>();
        
        if (miracleBase == null)
        {
            Debug.LogError($"MiracleItem on {gameObject.name} requires a MiracleBase component!");
            return;
        }
        
        SyncWithMiracleBase();
    }
    
    //Sync with Miracle Base class
    private void SyncWithMiracleBase()
    {
        if (miracleBase != null)
        {
            MiracleData data = miracleBase.GetData();
            ItemName = data.name;
            sprite = data.icon;
            Description = data.description;
        }
    }
    
    //Override OnTriggerEnter2D
    private new void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasBeenPickedUp) return;
        
        if (collision.gameObject.CompareTag("Player"))
        {
            InventoryManager manager = collision.gameObject.GetComponentInChildren<InventoryManager>();
            
            if (manager == null)
            {
                Debug.LogWarning($"MiracleItem: Player has no InventoryManager component!");
                return;
            }
            
            if (manager.MiracleCount >= manager.MiracleItemSlots.Length)
            {
                Debug.Log($"Cannot pick up {ItemName}: Miracle inventory is full!");
                return;
            }
            
            hasBeenPickedUp = true;
            
            //We call method from the Miracle base Class
            miracleBase.PickUp(collision.gameObject);
            currentPlayer = collision.gameObject;
            
            manager.AddItemToMiracleInventory(this);
            
            Debug.Log($"Picked up miracle: {ItemName}");
        }
    }
    
    //Override OnUse
    public override void OnUse()
    {
        if (miracleBase == null)
        {
            Debug.LogError($"MiracleItem: MiracleBase is null!");
            return;
        }
        
        if (currentPlayer == null)
        {
            Debug.LogError($"MiracleItem: No player reference!");
            return;
        }
        
        if (!miracleBase.CanActivate())
        {
            Debug.Log($"Cannot activate {ItemName}: {miracleBase.GetBlockReason()}");
            return;
        }
        
        //Call method from miracle Base
        miracleBase.Activate(currentPlayer);
        Debug.Log($"Activated miracle: {ItemName}");
    }
    
    public void Drop(Vector2 position)
    {
        if (miracleBase == null) return;
        
        //Called from miracle base
        miracleBase.Drop(position);
        currentPlayer = null;
        
        // Reset flag so it can be picked up again
        hasBeenPickedUp = false;
        
        Debug.Log($"Dropped miracle: {ItemName} at {position}");
    }
    
    public MiracleBase GetMiracleBase()
    {
        return miracleBase;
    }
    
    //Checks for Method in Miracle Base
    public bool CanActivate()
    {
        return miracleBase != null && miracleBase.CanActivate();
    }
    
    public string GetBlockReason()
    {
        return miracleBase != null ? miracleBase.GetBlockReason() : "No miracle";
    }
    

    public MiracleData GetMiracleData()
    {
        return miracleBase != null ? miracleBase.GetData() : default;
    }
}

