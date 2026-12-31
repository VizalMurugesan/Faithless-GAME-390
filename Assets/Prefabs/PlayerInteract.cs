using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public Interactable currentInteractable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (context.performed)
            currentInteractable?.Activate();
    }

    public void AltInteract(InputAction.CallbackContext context)
    {
        //if (context.performed)
        //{
        //    InventoryManager inventoryManager = GameObject.Find("PlayerUI").GetComponent<InventoryManager>();
        //    foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
        //    {
        //        if (slot.IsFull && slot.item.itemType == "Key")
        //        {
        //            currentInteractable?.ToggleLock(slot.item.gameObject.GetComponent<Key>().GetKeyID());
        //        }              
        //    }
        //}
    }
}
