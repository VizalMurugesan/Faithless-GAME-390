using Unity.VisualScripting;
using UnityEngine;

public class Totem : Interactable
{
    [SerializeField] GameObject currentGem;
    [SerializeField] GameObject correctGem;
    public bool interactable = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(currentGem != null)
        {
            Instantiate(currentGem, transform.position, Quaternion.identity);
            currentGem.GetComponent<Item>().collectable = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool CheckGem()
    {
        if (currentGem == null || correctGem == null) return false;
        return currentGem.name == correctGem.name;
    }

    public override void Activate()
    {
        if (!interactable) return;
        InventoryManager inventoryManager = GameObject.Find("PlayerUI").GetComponent<InventoryManager>();
        int noGems = 0;
        foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
        {
            if (slot.IsFull && slot.item.itemType == "Gem")
            {
                GameObject swtitchedGem = slot.item.gameObject; 

                if (currentGem != null)
                {
                    Destroy(GameObject.Find(currentGem.name + "(Clone)"));
                    slot.AddItem(currentGem.GetComponent<Item>());
                }
                else
                {
                    slot.DiscardItemInSlot();
                }
                currentGem = swtitchedGem;
                var gem = Instantiate(currentGem, transform.position, Quaternion.identity);
                gem.SetActive(true);
                
                break;
            }
            else if(!slot.IsFull || slot.item.itemType != "Gem")
            {
                noGems++;
            }
        }

        if (noGems == inventoryManager.GeneralItemSlots.Length && currentGem != null)
        {
            inventoryManager.AddItemToGeneralInventory(currentGem.GetComponent<Item>());
            Destroy(GameObject.Find(currentGem.name + "(Clone)"));
            currentGem = null;
        }
    }

    public override void ToggleLock(int i)
    {
        throw new System.NotImplementedException();
    }

   
}
