//(RangerD, 2025)
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
//using System.Drawing;


public class InventoryManager : MonoBehaviour
{

    public GameObject InventoryMenu;
    
    //public GameObject SlotInterface;
    public GameObject SelectedSpotSprite;
    public  TMP_Text DescriptionText;
    public TMP_Text NameText;

    [NonSerialized] public bool InventoryActive;
    [NonSerialized] public ItemSlot SelectedItemSlot;

    [NonSerialized] public int MiracleCount;
    [NonSerialized] public int GeneralCount;

    public ItemSlot[] MiracleItemSlots;
    public ItemSlot[] GeneralItemSlots;
    public Image[] hotKeyImages;
    public Image[] miracleHotKeyImages;

    public Sprite DefaultSprite;
    public MultiplayerEventSystem multiplayerEventSystem;
    public GameObject defaultSelect;
    InventoryScreenInfo inventoryScreenInfo;

    public PlayerInput PlayerInput;
    public Vector2 navigationInput;
    public bool greedyBasketMode;
    public GameObject playerRoot;

    bool delay = false;
    #region
    //public TMP_Text SelectedSlotName;
    //public TMP_Text SelectedSlotDescription;
    //public GameObject SelectedSlotImageGameObject;
    //public Image SelectedSlotImage;

    //public GameObject SlotInterface;



    //public Sprite DefaultSelectedSlotSprite;


    //public MessgeToPlayer[] inventoryMessageSlot;
    //public List<string> InventoryMessages = new List<string>();
    //public List<Vector3> InventoryMessageColor = new List<Vector3>();
    //Coroutine invMessage;
    #endregion

    private void Start()
    {

        SetInstanceInSlots();
    }

    private void Update()
    {
      
    }

    public void Initialize(int i)
    {
        inventoryScreenInfo = GameObject.FindWithTag("Inventory").GetComponent<InventoryScreenInfo>();
        InventoryMenu = inventoryScreenInfo.gameObject;
        PlayerManager playerManager = FindAnyObjectByType<PlayerManager>();
        MiracleItemSlots = inventoryScreenInfo.playerInventoryUI[i].miracleInventory;
        GeneralItemSlots = inventoryScreenInfo.playerInventoryUI[i].generalInventory;
        defaultSelect = inventoryScreenInfo.defaultSelectPerPlayer[i];
       // multiplayerEventSystem.playerRoot = playerRoot;
        DescriptionText = inventoryScreenInfo.itemDescription;
        NameText = inventoryScreenInfo.itemName;
        SelectedSpotSprite = inventoryScreenInfo.itemImage;
        inventoryScreenInfo.playerInputs.Add(PlayerInput);
        inventoryScreenInfo.eventSystems.Add(multiplayerEventSystem);
        inventoryScreenInfo.inventoryManagers.Add(this);
        for (int j = 0; j < GeneralItemSlots.Length; j++)
        {
            GeneralItemSlots[j].SetHotKeyImage(hotKeyImages[j]);          
        }

        for(int j = 0; j < MiracleItemSlots.Length; j++)
        {
            MiracleItemSlots[j].SetHotKeyImage(miracleHotKeyImages[j]);
        }
    }

    public void OnNavigate(InputAction.CallbackContext context)
    {
        if(multiplayerEventSystem.currentSelectedGameObject == null)
        {
            return;
        }
        
        Navigation navigation = multiplayerEventSystem.currentSelectedGameObject.GetComponent<Selectable>().navigation;
        navigationInput = context.ReadValue<Vector2>();

        if (context.performed)
        {
            if (navigationInput == Vector2.left)
            {
                if (navigation.selectOnLeft == null) { return; }
                Debug.Log(navigation.selectOnLeft.gameObject.name);
                multiplayerEventSystem.SetSelectedGameObject(navigation.selectOnLeft.gameObject);
            }
            else if (navigationInput == Vector2.right)
            {
                if (navigation.selectOnRight == null) { return; }
                Debug.Log(navigation.selectOnRight.gameObject);
                multiplayerEventSystem.SetSelectedGameObject(navigation.selectOnRight.gameObject);
            }
            else if (navigationInput == Vector2.up)
            {
                if (navigation.selectOnUp == null) { return; }
                Debug.Log(navigation.selectOnUp.gameObject);
                multiplayerEventSystem.SetSelectedGameObject(navigation.selectOnUp.gameObject);
            }
            else if (navigationInput == Vector2.down)
            {
                if (navigation.selectOnDown == null) { return; }
                Debug.Log(navigation.selectOnDown.gameObject);
                multiplayerEventSystem.SetSelectedGameObject(navigation.selectOnDown.gameObject);
            }
        }     
    }

    public void SetCanOpenInventory(bool b)
    {
        inventoryScreenInfo.canOpenInventory = b;
    }

    public void OnInventoryToggle(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (!inventoryScreenInfo.canOpenInventory) { return; }

        if (delay) return;

        OpenCloseInventory();
    }

    IEnumerator DelayInventoryToggle()
    {
        delay = true;
        yield return new WaitForSeconds(0.5f);
        delay = false;
    }

    public void OpenCloseInventory()
    {
        Debug.Log("Toggling Inventory.");
        if (!InventoryActive)
        {
            StartCoroutine(DelayInventoryToggle());
            SetInventoryActive();         
        }
        else if (InventoryActive)
        {
            StartCoroutine(DelayInventoryToggle());
            SetInventoryInactive();
        }
    }

    public void AddItemToMiracleInventory(Item item)
    {
        if (MiracleCount >= MiracleItemSlots.Length) { return; }

        foreach (ItemSlot slot in MiracleItemSlots)
        {   
            if (!slot.IsFull)
            {
                slot.AddItem(item);
                MiracleCount++;
                break;
            }
        }
    }

    public void AddItemToGeneralInventory(Item item)
    {
        if (GeneralCount >= GeneralItemSlots.Length) { return; }

        foreach (ItemSlot slot in GeneralItemSlots)
        {
            if (!slot.IsFull)
            {
                if (!greedyBasketMode)
                {
                    slot.AddItem(item);
                    GeneralCount++;

                    if (item is ArtifactBase artifact)
                    {
                        artifact.OnPickup(transform.root.gameObject);
                    }
                }
                else
                {
                    if(slot.item.ItemName == "Greedy Communion Basket")
                    {
                        if(item is ArtifactBase artifact)
                        {
                           artifact.GreedyBasketEffect(transform.root.gameObject);
                        }
                    }
                }
                
                break;
            }
        }

        StartCoroutine(RevealHotKeys());
    }

    IEnumerator RevealHotKeys()
    {
        float alpha = 1f;

        foreach(Image hotKey in hotKeyImages)
        {
            hotKey.color = new Color(hotKey.color.r, hotKey.color.g, hotKey.color.b, alpha);
        }

        yield return new WaitForSeconds(2f);

        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / 2f; // Fade out over 2 seconds
            foreach (Image hotKey in hotKeyImages)
            {
                hotKey.color = new Color(hotKey.color.r, hotKey.color.g, hotKey.color.b, alpha);
            }
            yield return null;
        }
    }


    public void DeselectAllSlots()
    {
        foreach (ItemSlot slot in MiracleItemSlots)
        {
            if (slot.IsSlotSelected)
            {
                slot.IsSlotSelected = false;
                
            }
        }
        foreach (ItemSlot slot in GeneralItemSlots)
        {
            if (slot.IsSlotSelected)
            {
                slot.IsSlotSelected = false;
               
            }
        }
        
        
        SelectedItemSlot = null;
    }

    public void UseSelectedItem()
    {
        if (SelectedItemSlot == null || SelectedItemSlot.item == null) return;
        
        SelectedItemSlot.item.OnUse();
        
        if (SelectedItemSlot.item is MiracleItem)
        {
            SelectedItemSlot.DeactivateSlot();
        }
        else if (SelectedItemSlot.item is ArtifactBase)
        {
            SelectedItemSlot.DeactivateSlot();
        }
        else if (SelectedItemSlot.item is Key)
        {
            Debug.Log("Keys can only be used on doors. Approach a door and press F.");
            SelectedItemSlot.DeactivateSlot();
        }
        else
        {
            SelectedItemSlot.ResetSlot();
            GeneralCount--;
        }
        
        SelectedItemSlot = null;
        InventoryMenu.SetActive(false);
    }

    public void DiscardSelectedItem()
    {
        if (SelectedItemSlot == null || SelectedItemSlot.item == null) return;
        Transform playerTransform = transform.root;
        Vector2 dropPosition = (Vector2)playerTransform.position + Vector2.up * 2f;
        
        Item droppedItem = SelectedItemSlot.item;
        
        if (SelectedItemSlot.item is MiracleItem miracleItem)
        {
            miracleItem.Drop(dropPosition);
            MiracleCount--;
        }
        else
        {
            if (SelectedItemSlot.item is ArtifactBase artifact)
            {
                artifact.OnDrop();
            }
            
            SelectedItemSlot.item.gameObject.SetActive(true);
            SelectedItemSlot.item.transform.position = dropPosition;
            GeneralCount--;
        }
        
        //Register dropped items for save system
        SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
        if (sceneManager != null && droppedItem != null)
        {
            sceneManager.RegisterGroundItem(droppedItem);
            Debug.Log($"[InventoryManager] Registered dropped item '{droppedItem.ItemName}' with SceneStateManager");
        }
        
        SelectedItemSlot.DiscardItemInSlot();
        SelectedItemSlot.ResetSlot();
        SelectedItemSlot = null;
    }
    
    public void OnActivateMiracle1(InputAction.CallbackContext context)
    {
        if (context.performed && MiracleItemSlots.Length > 0)
        {
            ActivateMiracleInSlot(0);
        }
    }
    
    
    public void OnActivateMiracle2(InputAction.CallbackContext context)
    {
        if (context.performed && MiracleItemSlots.Length > 1)
        {
            ActivateMiracleInSlot(1);
        }
    }
    
    private void ActivateMiracleInSlot(int slotIndex)
    {
        Debug.Log($"[{transform.root.name}] Trying to activate miracle in slot {slotIndex}");
        
        if (slotIndex < 0 || slotIndex >= MiracleItemSlots.Length)
        {
            Debug.LogWarning($"Invalid miracle slot index: {slotIndex}");
            return;
        }
        
        ItemSlot slot = MiracleItemSlots[slotIndex];
        
        if (!slot.IsFull)
        {
            Debug.Log($"[{transform.root.name}] Miracle slot {slotIndex} is empty");
            return;
        }
        
        if (slot.item is MiracleItem miracleItem)
        {
            if (miracleItem.CanActivate())
            {
                miracleItem.OnUse();
                Debug.Log($"Activated miracle in slot {slotIndex}: {miracleItem.ItemName}");
            }
            else
            {
                Debug.Log($"Cannot activate miracle: {miracleItem.GetBlockReason()}");
            }
        }
        else
        {
            Debug.LogWarning($"Item in miracle slot {slotIndex} is not a MiracleItem!");
        }
    }
    
    void SetInstanceInSlots()
    {
        foreach (ItemSlot slot in GeneralItemSlots)
        {
            slot.SetManager(this);
        }
        foreach (ItemSlot slot in MiracleItemSlots)
        {
            slot.SetManager(this);
        }
    }

    public void SetSelectedItem(ItemSlot slot)
    {
        SelectedItemSlot = slot;
        SelectedSpotSprite.SetActive(true);
        //SlotInterface.SetActive(true);
        if (slot.item == null) { return; }
        SelectedSpotSprite.GetComponent<Image>().sprite = slot.item.sprite;
        DescriptionText.text = slot.item.Description;
        NameText.text = slot.item.ItemName;

    }

    public void ResetSelectedSlotItem()
    {
        SelectedSpotSprite.GetComponent<Image>().sprite = DefaultSprite;
        DescriptionText.text = "";
        NameText.text = "";
        //SlotInterface.SetActive(false);
        SelectedItemSlot = null;
    }

    public void SetInventoryActive()
    {
        InventoryMenu.SetActive(true);
        inventoryScreenInfo.OpenInventory(this);
        StartCoroutine(DelaySetSelectedObject());

    }

    public void SetInventoryInactive()
    {
        inventoryScreenInfo.CloseInventory();
        PlayerInput.SwitchCurrentActionMap("Gameplay");
        InventoryActive = false;
        if (SelectedItemSlot!=null)
        {
            SelectedItemSlot.DeactivateSlot();

        }
        InventoryMenu.SetActive(false);
    }

    IEnumerator DelaySetSelectedObject()
    {
        yield return new WaitForSeconds(0.1f);
        multiplayerEventSystem.SetSelectedGameObject(defaultSelect);
        Debug.Log($"[InventoryManager] {this.transform.parent.name} set selected GameObject to defaultSelect: {defaultSelect.name}");
        InventoryActive = true;
    }
}


//References

//Murugesan, V. 2025. RangerD. GitHub. https://github.com/VizalMurugesan/RangerD/tree/main/Assets/Scripts/UI