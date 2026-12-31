//(RangerD, 2025)
using FMODUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] public string ItemName;
    [SerializeField] public Sprite sprite;
    [SerializeField] public string Description;
    [SerializeField] EventReference pickupSound;
    public string itemType;
    public bool collectable = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collectable) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            InventoryManager manager = collision.gameObject.GetComponentInChildren<InventoryManager>();
            
            if (manager == null)
            {
                Debug.LogWarning("Item: Player has no InventoryManager!");
                return;
            }
            
            bool wasPickedUp = false;
            
            if (gameObject.tag.Equals("Miracle"))
            {
                // Check if miracle inventory is full
                if (manager.MiracleCount < manager.MiracleItemSlots.Length)
                {
                    manager.AddItemToMiracleInventory(this);
                    wasPickedUp = true;
                }
                else
                {
                    Debug.Log($"Cannot pick up {ItemName}: Miracle inventory is full!");
                }
            }
            else if (gameObject.tag.Equals("Item"))
            {
                // Check if general inventory is full
                if (manager.GeneralCount < manager.GeneralItemSlots.Length)
                {
                    manager.AddItemToGeneralInventory(this);
                    wasPickedUp = true;
                    SFXManager.Instance.PlaySFX(pickupSound);
                }
                else
                {
                    Debug.Log($"Cannot pick up {ItemName}: General inventory is full!");
                }
            }
            
            // Only deactivate if successfully picked up
            if (wasPickedUp)
            {
                //Save System
                SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
                if (sceneManager != null)
                {
                    sceneManager.UnregisterGroundItem(this);
                }
                
                gameObject.SetActive(false);
            }
        }
    }

    public virtual void OnUse()
    {
        Debug.Log(ItemName+"used");
    }
}
//References


//Murugesan, V. 2025. RangerD. GitHub. https://github.com/VizalMurugesan/RangerD/tree/main/Assets/Scripts/Environment

