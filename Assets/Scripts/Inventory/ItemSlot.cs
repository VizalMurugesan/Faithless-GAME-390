//(RangerD, 2025)
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    //Item Details
    [NonSerialized] public Item item;

    //Item Slot Details
    [NonSerialized] public bool IsFull;
    
    [SerializeField] private Image itemImage;
    [SerializeField] private Image HotKeyImage;
    
    InventoryManager manager;

    [NonSerialized] public bool IsSlotSelected = false;

    [NonSerialized]public Image SelectedIndicator;


    public void Start()
    {
        SelectedIndicator = transform.GetChild(0).GetComponent<Image>();
        if(SelectedIndicator ==  null)
        {
            Debug.Log("selectedIndicator is null");
        }
    }

    public void SetHotKeyImage(Image image)
    {
        HotKeyImage = image;
    }

    public void AddItem(Item item)
    {
        this.item = item;
        IsFull = true;
        itemImage.gameObject.SetActive(true);
        itemImage.sprite = item.sprite;
        HotKeyImage.sprite = item.sprite;
    }

    public void DiscardItemInSlot()
    {

        
        IsFull = false;
        itemImage.sprite = null;
        HotKeyImage.sprite = null;

        item = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsSlotSelected && IsFull)
        {
            SetSlotActive();
        }

        else if (IsSlotSelected)
        {
            DeactivateSlot();
        }
        
    }

    public void SetManager(InventoryManager manager)
    {
        this.manager = manager;
    }

    public void SetSlotActive()
    {
        if (manager == null) { Debug.Log("Inventory manager is null"); }
        if (manager.SelectedItemSlot != null)
        {
            manager.SelectedItemSlot.DeactivateSlot();
        }
        manager.SetSelectedItem(this);
        SelectedIndicator.gameObject.SetActive(true);
        IsSlotSelected =true;
        
        
    }

    public void DeactivateSlot()
    {
        
        IsSlotSelected = false;
        SelectedIndicator.gameObject.SetActive(false);
        manager.ResetSelectedSlotItem();
    }

    public void ResetSlot()
    {
        IsFull = false;
        
        if(manager != null)
        {
            manager.ResetSelectedSlotItem();
            if (HotKeyImage != null && manager.DefaultSprite != null)
            {
                HotKeyImage.sprite = manager.DefaultSprite;
            }
        }
        
        if (itemImage != null)
        {
            itemImage.gameObject.SetActive(false);
        }
        
        if (SelectedIndicator != null)
        {
            SelectedIndicator.gameObject.SetActive(false);
        }
    }

}

//References


//Murugesan, V. 2025. RangerD. GitHub. https://github.com/VizalMurugesan/RangerD/tree/main/Assets/Scripts/UI
