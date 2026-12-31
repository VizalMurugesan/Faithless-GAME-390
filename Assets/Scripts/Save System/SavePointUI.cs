using UnityEngine;
using UnityEngine.UI;
using TMPro;

//Manages the UI for the save point
public class SavePointUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject saveMenuPanel;
    [SerializeField] private GameObject confirmationPanel;
    
    [Header("Save Slots")]
    [SerializeField] private SaveSlotUI slot1;
    [SerializeField] private SaveSlotUI slot2;
    [SerializeField] private SaveSlotUI slot3;
    
    [Header("Buttons")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private Button closeButton;
    
    [Header("Confirmation Panel")]
    [SerializeField] private TextMeshProUGUI confirmationText;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;
    
    [Header("Feedback")]
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private float feedbackDisplayTime = 2f;
    
    private SaveSlotUI selectedSlot;
    private GameObject currentPlayer;
    private SavePoint savePoint;
    private float feedbackTimer = 0f;
    
    private enum ConfirmationAction { None, Save, Delete }
    private ConfirmationAction pendingAction = ConfirmationAction.None;
    
    //Initialize basic settings
    private void Awake()
    {
        if (slot1 != null) slot1.Initialize(1, this);
        if (slot2 != null) slot2.Initialize(2, this);
        if (slot3 != null) slot3.Initialize(3, this);
        
        if (saveButton != null) saveButton.onClick.AddListener(OnSaveButtonClicked);
        if (loadButton != null) loadButton.onClick.AddListener(OnLoadButtonClicked);
        if (deleteButton != null) deleteButton.onClick.AddListener(OnDeleteButtonClicked);
        if (closeButton != null) closeButton.onClick.AddListener(OnCloseButtonClicked);
        
        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(OnConfirmYes);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(OnConfirmNo);
        
        if (saveMenuPanel != null) saveMenuPanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }
    
    private void Update()
    {
        if (feedbackTimer > 0)
        {
            feedbackTimer -= Time.deltaTime;
            if (feedbackTimer <= 0 && feedbackText != null)
            {
                feedbackText.gameObject.SetActive(false);
            }
        }
    }
    
    //Open the save menu
    public void OpenMenu(GameObject player, SavePoint point)
    {
        currentPlayer = player;
        savePoint = point;
        
        InventoryManager inventory = player.GetComponentInChildren<InventoryManager>();
        if (inventory != null && inventory.InventoryMenu != null && inventory.InventoryMenu.activeSelf)
        {
            inventory.InventoryMenu.SetActive(false);
        }
        
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(true);
        }
        
        RefreshAllSlots();
        ClearSelection();
        
        Time.timeScale = 0f;
        
        Debug.Log("[SavePointUI] Save menu opened");
    }
    
    //Close the save menu
    public void CloseMenu()
    {
        if (saveMenuPanel != null)
        {
            saveMenuPanel.SetActive(false);
        }
        
        if (confirmationPanel != null)
        {
            confirmationPanel.SetActive(false);
        }
        
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(false);
        }
        
        ClearSelection();
        
        Time.timeScale = 1f;
        
        feedbackTimer = 0f;
        
        Debug.Log("[SavePointUI] Save menu closed");
    }
    
    private void RefreshAllSlots()
    {
        if (slot1 != null) slot1.RefreshSlotDisplay();
        if (slot2 != null) slot2.RefreshSlotDisplay();
        if (slot3 != null) slot3.RefreshSlotDisplay();
    }
    

    //Deselect previous slot and select the current one
    public void OnSlotSelected(SaveSlotUI slot)
    {
        if (selectedSlot != null)
        {
            selectedSlot.SetSelected(false);
        }
        
        selectedSlot = slot;
        selectedSlot.SetSelected(true);
        
        Debug.Log($"[SavePointUI] Slot {slot.SlotNumber} selected");
    }
    

    private void OnSaveButtonClicked()
    {
        if (selectedSlot == null)
        {
            ShowFeedback("Please select a slot first!", Color.red);
            return;
        }
        
        if (selectedSlot.IsEmpty)
        {
            PerformSave();
        }
        //Overwrite message
        else
        {
            pendingAction = ConfirmationAction.Save;
            ShowConfirmation($"Overwrite save in Slot {selectedSlot.SlotNumber}?");
        }
    }
    
    private void OnLoadButtonClicked()
    {
        if (selectedSlot == null)
        {
            ShowFeedback("Please select a slot first!", Color.red);
            return;
        }
        
        if (selectedSlot.IsEmpty)
        {
            ShowFeedback("This slot is empty!", Color.red);
            return;
        }
        
        PerformLoad();
    }
    
    private void OnDeleteButtonClicked()
    {
        if (selectedSlot == null)
        {
            ShowFeedback("Please select a slot first!", Color.red);
            return;
        }
        
        if (selectedSlot.IsEmpty)
        {
            ShowFeedback("This slot is empty!", Color.red);
            return;
        }
        
        //Delete warning
        pendingAction = ConfirmationAction.Delete;
        ShowConfirmation($"Delete save in Slot {selectedSlot.SlotNumber}?");
    }
    
    private void OnCloseButtonClicked()
    {
        CloseMenu();
    }
    
    private void ShowConfirmation(string message)
    {
        if (confirmationPanel != null)
        {
            confirmationPanel.SetActive(true);
        }
        
        if (confirmationText != null)
        {
            confirmationText.text = message;
        }
    }
    
    private void HideConfirmation()
    {
        if (confirmationPanel != null)
        {
            confirmationPanel.SetActive(false);
        }
    }
    
    private void OnConfirmYes()
    {
        HideConfirmation();
        
        if (pendingAction == ConfirmationAction.Save)
        {
            PerformSave();
        }
        else if (pendingAction == ConfirmationAction.Delete)
        {
            PerformDelete();
        }
        
        pendingAction = ConfirmationAction.None;
    }
    
    private void OnConfirmNo()
    {
        HideConfirmation();
        pendingAction = ConfirmationAction.None;
    }
    
    //Do the save
    private void PerformSave()
    {
        if (SaveSystem.Instance == null)
        {
            ShowFeedback("SaveSystem not found!", Color.red);
            return;
        }
        
        if (currentPlayer == null)
        {
            ShowFeedback("Player not found!", Color.red);
            return;
        }
        
        bool success = SaveSystem.Instance.SaveGame(selectedSlot.SlotNumber, currentPlayer);
        
        if (success)
        {
            ShowFeedback($"Game saved to Slot {selectedSlot.SlotNumber}!", Color.green);
            
            if (savePoint != null)
            {
                savePoint.OnSaveComplete(currentPlayer, selectedSlot.SlotNumber);
            }
            
            RefreshAllSlots();
            
            Debug.Log($"[SavePointUI] Game saved to slot {selectedSlot.SlotNumber}");
        }
        else
        {
            ShowFeedback("Save failed!", Color.red);
        }
    }
    
    //Load a file
    private void PerformLoad()
    {
        if (SaveSystem.Instance == null)
        {
            ShowFeedback("SaveSystem not found!", Color.red);
            return;
        }
        
        SaveData loadedData = SaveSystem.Instance.LoadGame(selectedSlot.SlotNumber);
        
        if (loadedData == null)
        {
            ShowFeedback("Load failed!", Color.red);
            return;
        }
        
        ShowFeedback($"Loading Slot {selectedSlot.SlotNumber}...", Color.yellow);
        
        //Load all into the GameStateManager
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.LoadAllSceneStates(loadedData.allSceneStates);
            GameStateManager.Instance.SetPlaytime(loadedData.playtime);
            GameStateManager.Instance.SetCharacterType(loadedData.playerData.characterType);
            GameStateManager.Instance.LoadPlayerData(loadedData.playerData);
        }
        
        CloseMenu();
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(loadedData.currentSceneName);
        
        Debug.Log($"[SavePointUI] Loaded game from slot {selectedSlot.SlotNumber}, loading scene: {loadedData.currentSceneName}");
    }

    //Delete logic
    private void PerformDelete()
    {
        if (SaveSystem.Instance == null)
        {
            ShowFeedback("SaveSystem not found!", Color.red);
            return;
        }
        
        if (selectedSlot == null)
        {
            ShowFeedback("No slot selected!", Color.red);
            return;
        }
        
        int slotNumber = selectedSlot.SlotNumber;
        bool success = SaveSystem.Instance.DeleteSave(slotNumber);
        
        if (success)
        {
            ShowFeedback($"Slot {slotNumber} deleted!", Color.yellow);
            
            Debug.Log($"[SavePointUI] Deleted save slot {slotNumber}");
            
            RefreshAllSlots();
            ClearSelection();
        }
        else
        {
            ShowFeedback("Delete failed!", Color.red);
        }
    }
    
    private void ShowFeedback(string message, Color color)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color;
            feedbackText.gameObject.SetActive(true);
            feedbackTimer = feedbackDisplayTime;
        }
        
        Debug.Log($"[SavePointUI] {message}");
    }
    
    private void ClearSelection()
    {
        if (selectedSlot != null)
        {
            selectedSlot.SetSelected(false);
            selectedSlot = null;
        }
    }
}

