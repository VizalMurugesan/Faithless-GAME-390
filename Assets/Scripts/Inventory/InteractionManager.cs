using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class InteractionManager : MonoBehaviour
{
    //We will add more interactions here

    [SerializeField] private float interactionRadius = 2f;
    [SerializeField] int keys;
    [SerializeField] TMP_Text keyCountText;
    public bool looting = false;
    public int chestsAvailable;

    [SerializeField] private LootChest nearbyChest;
    [SerializeField] GameObject interactionPrompt;
    public Sprite[] selectionSprites; //0 - keyboard, 1 - gamepad
    public Sprite[] interactionSprites; //0 - keyboard, 1 - gamepad
    int controlScheme = 0; //0 - keyboard, 1 - gamepad
    public GameObject lootCanvas;
    private Door nearbyDoor;
    private SavePoint nearbySavePoint;
    [HideInInspector]public InventoryManager inventoryManager;
    private MovableCrate nearbyCrate;
    private Totem nearbyTotem;
    public PlayerInput PlayerInput;
    public MultiplayerEventSystem multiplayerEventSystem;
    public GameObject selectedButton;
  

    private void Awake()
    {
        controlScheme = PlayerInput.currentControlScheme == "Gamepad" ? 1 : 0;
        inventoryManager = GetComponentInChildren<InventoryManager>();
        PlayerInput = GetComponent<PlayerInput>();

        if (inventoryManager == null)
        {
            Debug.LogError("InteractionManager: No InventoryManager found in children!");
        }
    }
    
    private void Update()
    {
        if (!looting)
        {
            FindNearbyInteractables();

            if (nearbyChest != null || nearbyCrate != null || nearbyDoor != null || nearbySavePoint != null)
            {
                if(interactionPrompt.activeSelf == false)
                    SetInteractionPrompt(true);
            }
            else
            {
                if(interactionPrompt.activeSelf == true)
                    SetInteractionPrompt(false);
            }
        }
           
    }

    public void SetInteractionPrompt(bool b)
    {
        interactionPrompt.GetComponent<Image>().sprite = interactionSprites[controlScheme];
        interactionPrompt.SetActive(b);
    }

    public void SetSelectionPrompt()
    {
        interactionPrompt.GetComponent<Image>().sprite = selectionSprites[controlScheme];
    }

    public void ClearKeys()
    {
        keys = 0;
        keyCountText.text = keys.ToString();
    }

    public void SetChest(LootChest chest)
    {
        nearbyChest = chest;
    }

    public void ResetFirstSelected()
    {
        multiplayerEventSystem.firstSelectedGameObject = selectedButton;
    }
    
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        Debug.Log($"[{transform.root.name}] F pressed! Nearby chest: {(nearbyChest != null ? "Yes" : "No")}, " +
                  $"Nearby door: {(nearbyDoor != null ? "Yes" : "No")}, Nearby save point: {(nearbySavePoint != null ? "Yes" : "No")}");
        
        //Priority: Save points first, then chests, then doors
        if (nearbySavePoint != null && nearbySavePoint.CanInteract())
        {
            nearbySavePoint.InteractWith(gameObject);
            return;
        }
        
        if (nearbyChest != null && nearbyChest.CanInteract() && chestsAvailable > 0)
        {
            if (inventoryManager.GeneralCount >= inventoryManager.GeneralItemSlots.Length) { return; }
            nearbyChest.InteractWith(gameObject, this);
            PlayerInput.SwitchCurrentActionMap("UI");
            return;
        }
        
        if (nearbyDoor != null)
        {
            if(keys > 0)
            {
                nearbyDoor.ReduceRequiredKeys(gameObject);
                RemoveKeys();
            }          
            //TryUnlockDoor(nearbyDoor);
        }
        else
        {
            Debug.Log($"[{transform.root.name}] No interactable nearby!");
        }

        if (nearbyCrate != null)
        {
            nearbyCrate.Activate();
            nearbyCrate.ToggleParent(gameObject);
        }

        if (nearbyTotem != null)
        {
            nearbyTotem.Activate();
        }
    }

    public void ChooseLoot(int index)
    {
       // Debug.Log($"[{transform.root.name}] Choosing loot index {index} from nearby chest");
        nearbyChest.ChooseLoot(index, lootCanvas);
        PlayerInput.SwitchCurrentActionMap("Gameplay");
        nearbyChest = null;
        looting = false;
    }
    
    private void FindNearbyInteractables()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, interactionRadius);
        
        LootChest closestChest = null;
        Door closestDoor = null;
        SavePoint closestSavePoint = null;
        MovableCrate closestMovableCrate = null;
        Totem closestToem = null;
        float closestChestDistance = float.MaxValue;
        float closestDoorDistance = float.MaxValue;
        float closestSavePointDistance = float.MaxValue;
        float closestCrateDistance = float.MaxValue;
        float closestTotemDistance = float.MaxValue;

        int doorsFound = 0;
        
        foreach (var col in nearby)
        {
            //Find closest save point
            SavePoint savePoint = col.GetComponent<SavePoint>();
            if (savePoint != null && savePoint.CanInteract())
            {
                float distance = Vector2.Distance(transform.position, savePoint.transform.position);
                if (distance < closestSavePointDistance)
                {
                    closestSavePointDistance = distance;
                    closestSavePoint = savePoint;
                }
            }
            
            //Find closest chest
            LootChest chest = col.GetComponent<LootChest>();
            if (chest != null)
            {
                float distance = Vector2.Distance(transform.position, chest.transform.position);
                if (distance < closestChestDistance)
                {
                    closestChestDistance = distance;
                    closestChest = chest;
                }
            }
            
            //Find closest door
            Door door = col.GetComponent<Door>();
            if (door != null)
            {
                doorsFound++;
                float distance = Vector2.Distance(transform.position, door.transform.position);
                if (distance < closestDoorDistance)
                {
                    closestDoorDistance = distance;
                    closestDoor = door;
                }
            }

            //Find closest movable crate
            MovableCrate crate = col.GetComponent<MovableCrate>();
            if (crate != null)
            {
                float distance = Vector2.Distance(transform.position, crate.transform.position);
                if (distance < closestCrateDistance)
                {
                    closestCrateDistance = distance;
                    closestMovableCrate = crate;
                }
            }

            //Find closest Totem
            Totem totem = col.GetComponent<Totem>();
            if(totem != null)
            {
                float distance = Vector2.Distance(transform.position, totem.transform.position);
                if (distance < closestTotemDistance)
                {
                    closestTotemDistance = distance;
                    closestToem = totem;
                }
            }
        }

        //Debug
        if ((closestDoor != null && nearbyDoor == null) || (closestDoor == null && nearbyDoor != null))
        {
            if (closestDoor != null)
            {
                Debug.Log($"[{transform.root.name}] Door detected! ID: {closestDoor.GetDoorID()}, Distance: {closestDoorDistance:F2}");
            }
            else
            {
                Debug.Log($"[{transform.root.name}] No longer near door");
            }
        }
        
        nearbyChest = closestChest;
        nearbyDoor = closestDoor;
        nearbySavePoint = closestSavePoint;
        nearbyCrate = closestMovableCrate;
        nearbyTotem = closestToem;
    }

    public void AddKeys(int amountToAdd)
    {
        keys += amountToAdd;
        keyCountText.text = keys.ToString();
    }

    public void RemoveKeys() 
    {
        keys--;
        keyCountText.text = keys.ToString();
    }
    
    //Handles unlocking doors
    //private void TryUnlockDoor(Door door)
    //{
    //    if (inventoryManager == null)
    //    {
    //        Debug.LogError("Cannot unlock door: No InventoryManager!");
    //        return;
    //    }
        
    //    int doorID = door.GetDoorID();
    //    Debug.Log($"[{transform.root.name}] Interacting with Door ID {doorID}. Locked: {door.locked}, Open: {door.isOpen}");
        
    //    //If door is already unlocked we can open/close it
    //    if (!door.locked)
    //    {
    //        Debug.Log($"[{transform.root.name}] Door is already unlocked. Toggling open/close...");
    //        door.Activate();
    //        return;
    //    }
        
    //    //Search for matching key in general inventory
    //    Debug.Log($"[{transform.root.name}] Searching for Key ID {doorID} in inventory...");
    //    Key matchingKey = FindMatchingKeyInInventory(door);
        
    //    if (matchingKey != null)
    //    {
    //        Debug.Log($"[{transform.root.name}] Found matching Key ID {matchingKey.GetKeyID()}! Unlocking...");
            
    //        door.ToggleLock(matchingKey.GetKeyID());
            
    //        door.Activate();
            
    //        RemoveKeyFromInventory(matchingKey);
            
    //        Debug.Log($"[{transform.root.name}] Door unlocked and opened with Key ID {matchingKey.GetKeyID()}!");
    //    }
    //    else
    //    {
    //        Debug.Log($"[{transform.root.name}] Door is locked! You need Key ID {doorID}.");
    //    }
    //}
    
    ////Finds key in inventory
    //private Key FindMatchingKeyInInventory(Door door)
    //{
    //    int doorID = door.GetDoorID();
    //    int keysFound = 0;
        
    //    foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
    //    {
    //        if (slot.IsFull && slot.item is Key key)
    //        {
    //            keysFound++;
    //            Debug.Log($"[{transform.root.name}] Found Key ID {key.GetKeyID()} in inventory (looking for {doorID})");
                
    //            if (key.GetKeyID() == doorID)
    //            {
    //                Debug.Log($"[{transform.root.name}] Key ID {key.GetKeyID()} matches door!");
    //                return key;
    //            }
    //        }
    //    }
        
    //    if (keysFound == 0)
    //    {
    //        Debug.Log($"[{transform.root.name}] No keys found in general inventory!");
    //    }
    //    else
    //    {
    //        Debug.Log($"[{transform.root.name}] Found {keysFound} keys, but none match Door ID {doorID}");
    //    }
        
    //    return null;
    //}
    
    //Handle removing key from inventory
    //private void RemoveKeyFromInventory(Key key)
    //{
    //    foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
    //    {
    //        if (slot.IsFull && slot.item == key)
    //        {
    //            Debug.Log($"[{transform.root.name}] Removing Key {key.GetKeyID()} from slot. IsFull: {slot.IsFull}");
                
    //            slot.ResetSlot();
                
    //            slot.item = null;
    //            slot.IsFull = false;
                
    //            inventoryManager.GeneralCount--;
                
    //            Destroy(key.gameObject);
                
    //            Debug.Log($"[{transform.root.name}] Key {key.GetKeyID()} consumed! GeneralCount now: {inventoryManager.GeneralCount}");
    //            return;
    //        }
    //    }
        
    //    Debug.LogWarning($"[{transform.root.name}] Could not find Key {key.GetKeyID()} in inventory to remove!");
    //}
    
    //Visual debug
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
        
        if (nearbyDoor != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nearbyDoor.transform.position);
        }
    }
}

