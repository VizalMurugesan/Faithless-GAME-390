using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;

public class InventoryScreenInfo : MonoBehaviour
{
    public PlayerInventory[] playerInventoryUI;
    public GameObject[] defaultSelectPerPlayer;
    public TMP_Text itemDescription;
    public TMP_Text itemName;
    public GameObject itemImage;
    //DAFUQ
    public List<PlayerInput> playerInputs = new List<PlayerInput>();
    public List<MultiplayerEventSystem> eventSystems = new List<MultiplayerEventSystem>();
    public List<InventoryManager> inventoryManagers = new List<InventoryManager>();

    public bool canOpenInventory = true;

    public void OpenInventory(InventoryManager iMan)
    {
        Debug.Log("Activate Inventory");
        StartCoroutine(DelayInventoryInitialization(iMan));
    }

    public void CloseInventory()
    {
        for (int i = 0; i < eventSystems.Count; i++)
        {
            if (eventSystems[i] != null)
            {
                eventSystems[i].SetSelectedGameObject(null);
                playerInputs[i].SwitchCurrentActionMap("Gameplay");
            }
        }
    }

    IEnumerator DelayInventoryInitialization(InventoryManager iMan)
    {
        yield return new WaitForSeconds(0.1f);

        for (int i = 0; i < playerInputs.Count; i++)
        {
            playerInputs[i].SwitchCurrentActionMap("UI");
        }

        yield return null;

        for(int i = 0;i < inventoryManagers.Count; i++)
        {
            yield return new WaitForSeconds(.1f);
            if (inventoryManagers[i] != null && inventoryManagers[i] != iMan)
            {
                if(!inventoryManagers[i].InventoryActive)
                    inventoryManagers[i].SetInventoryActive();
            }
        }
    }
}
[System.Serializable]
public struct PlayerInventory
{
    public ItemSlot[] generalInventory;
    public ItemSlot[] miracleInventory;
}
