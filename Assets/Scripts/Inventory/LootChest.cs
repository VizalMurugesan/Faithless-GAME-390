using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.InputSystem.UI;
using Unity.VisualScripting;

public class LootChest : MonoBehaviour
{   
    List<GameObject> currentPlayers = new List<GameObject>();
    public List<GameObject> currentInteractingPlayers = new List<GameObject>();

    [Header("Loot Settings")]
    [SerializeField] private GameObject[] possibleLoot;
    [SerializeField] private GameObject[] rolledLoot = new GameObject[4];
    [SerializeField] private float searchDuration = 3f;
    //[SerializeField] private float dropOffset = 1.5f;
    [SerializeField] private float interactionRadius = 2f;
    int selections = 0;

    [Header("Chest State")]
    [SerializeField] private bool isOpened = false;
    [SerializeField] private bool isBeingSearched = false;
    List<GameObject> playerBlacklist = new List<GameObject>();


    private void Start()
    {
        for (int i = 0; i < rolledLoot.Length; i++)
        {
            int randomIndex = Random.Range(0, possibleLoot.Length);
            rolledLoot[i] = possibleLoot[randomIndex];
        }

        currentPlayers.AddRange(GameObject.FindGameObjectsWithTag("Player"));
        foreach (GameObject player in currentPlayers)
        {
            player.GetComponent<InteractionManager>().chestsAvailable++;
        }
    }

    //Called by InteractionManager
    public bool CanInteract()
    {
        return !isOpened && !isBeingSearched && possibleLoot.Length > 0;
    }
    
    public void InteractWith(GameObject player, InteractionManager interactionManager)
    {
        if(CheckPlayerBlacklist(player)) return;

        if (!CanInteract())
        {
            if (isOpened)
            {
                Debug.Log("Chest is already empty!");
            }
            return;
        }

        interactionManager.looting = true;
        interactionManager.SetChest(this);
        interactionManager.ResetFirstSelected();
        
        currentInteractingPlayers.Add(player);
        interactionManager.SetSelectionPrompt();
        interactionManager.inventoryManager.SetCanOpenInventory(false);
        SearchChest(player, interactionManager.lootCanvas, interactionManager.multiplayerEventSystem);
        playerBlacklist.Add(player);
    }
    
    private void SearchChest(GameObject player, GameObject lootCanvas, MultiplayerEventSystem eventSystem)
    {
        GameObject[] buttonObjects = new GameObject[4];
        Button[] lootOptionButtons = lootCanvas.transform.GetComponentsInChildren<Button>();
        lootCanvas.SetActive(true);

        for(int i = 0; i < lootCanvas.transform.childCount; i++)
        {
            buttonObjects[i] = lootCanvas.transform.GetChild(i).gameObject;

            if(rolledLoot[i] == null)
            {
                Debug.LogWarning("LootChest: Rolled loot contains null item!");
                buttonObjects[i].SetActive(false);
                continue;
            }
            buttonObjects[i].GetComponent<Image>().sprite = rolledLoot[i].GetComponent<SpriteRenderer>().sprite;
            buttonObjects[i].SetActive(true);
        }

        eventSystem.SetSelectedGameObject(buttonObjects[0]);

        foreach (Button button in lootOptionButtons)
        {
            button.interactable = true;
        }          
    }

    public void ChooseLoot(int lootIndex, GameObject lootCanvas)
    {
        GameObject[] buttonObjects = new GameObject[4];
        for (int i = 0; i < lootCanvas.transform.childCount; i++)
        {
            buttonObjects[i] = lootCanvas.transform.GetChild(i).gameObject;
        }

        //Spawn selected loot
        selections++;        
        SpawnLoot(rolledLoot[lootIndex], lootCanvas.transform.parent.position);

        //Disable chosen loot option
        rolledLoot[lootIndex] = null;
        for(int i = 0; i < currentInteractingPlayers.Count; i++)
        {
            currentInteractingPlayers[i].transform.GetChild(2).GetChild(1).GetChild(lootIndex).gameObject.SetActive(false);
        }

        //Disable looting UI for this player
        foreach (GameObject button in buttonObjects)
        {
            button.SetActive(false);
        }

        lootCanvas.SetActive(false);


        currentInteractingPlayers.Remove(lootCanvas.transform.parent.gameObject);
        InteractionManager interactionManager = lootCanvas.transform.parent.parent.GetComponent<InteractionManager>();
        interactionManager.inventoryManager.SetCanOpenInventory(true);
        if (selections == currentPlayers.Count)
        {
            Destroy(gameObject);
        }
    }
    
    private void SpawnLoot(GameObject lootPrefab, Vector2 spawnPos)
    {   
        GameObject spawnedLoot = Instantiate(lootPrefab, spawnPos, Quaternion.identity);
        
        spawnedLoot.SetActive(true);
        
        ////Save system
        //SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
        //Item item = spawnedLoot.GetComponent<Item>();
        //if (sceneManager != null && item != null)
        //{
        //    sceneManager.RegisterGroundItem(item);
        //    Debug.Log($"Registered spawned item {spawnedLoot.name} with SceneStateManager");
        //}
    }
    
    //For save system
    public bool HasBeenOpened()
    {
        return isOpened;
    }
    
    public bool IsBeingSearched()
    {
        return isBeingSearched;
    }

    //For save system
    public void RestoreState(bool wasOpened)
    {
        isOpened = wasOpened;
        Debug.Log($"[LootChest] Restored state: isOpened={wasOpened}");
    }
    
    //Visual debug
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isOpened ? Color.gray : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1f);
        
        //Gizmos.color = Color.green;
        //Gizmos.DrawWireSphere((Vector2)transform.position + Vector2.up * dropOffset, 0.3f);
    }

    public bool CheckPlayerBlacklist(GameObject player)
    {
        return playerBlacklist.Contains(player);
    }

}

