using UnityEngine;
using TMPro;
using UnityEngine.UI;

//UI for an individual save slot
public class SaveSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI slotNumberText;
    [SerializeField] private TextMeshProUGUI characterText;
    [SerializeField] private TextMeshProUGUI sceneText;
    [SerializeField] private TextMeshProUGUI playtimeText;
    [SerializeField] private TextMeshProUGUI timestampText;
    [SerializeField] private GameObject emptySlotPanel;
    [SerializeField] private GameObject filledSlotPanel;
    [SerializeField] private Button selectButton;
    
    [Header("Slot Data")]
    [SerializeField] private int slotNumber;
    
    private SaveData saveData;
    private SavePointUI savePointUI;
    private bool isEmpty = true;
    
    public int SlotNumber => slotNumber;
    public bool IsEmpty => isEmpty;
    public SaveData SaveData => saveData;
    
    private void Awake()
    {
        if (selectButton != null)
        {
            selectButton.onClick.AddListener(OnSlotClicked);
        }
    }
    
    public void Initialize(int slot, SavePointUI parentUI)
    {
        slotNumber = slot;
        savePointUI = parentUI;
        
        if (slotNumberText != null)
        {
            slotNumberText.text = $"Slot {slotNumber}";
        }
        
        RefreshSlotDisplay();
    }
    
    //Refresh the slot display with current save data
    public void RefreshSlotDisplay()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogWarning("[SaveSlotUI] SaveSystem instance not found!");
            return;
        }
        
        saveData = SaveSystem.Instance.GetSaveInfo(slotNumber);
        isEmpty = (saveData == null);
        
        if (isEmpty)
        {
            ShowEmptySlot();
        }
        else
        {
            ShowFilledSlot();
        }
    }
    
    //Shows the "empty" text of the slot
    private void ShowEmptySlot()
    {
        if (emptySlotPanel != null) emptySlotPanel.SetActive(true);
        if (filledSlotPanel != null) filledSlotPanel.SetActive(false);
    }
    
    //Updates the text of each slot
    private void ShowFilledSlot()
    {
        if (emptySlotPanel != null) emptySlotPanel.SetActive(false);
        if (filledSlotPanel != null) filledSlotPanel.SetActive(true);
        
        if (saveData != null)
        {
            if (characterText != null)
            {
                string charName = string.IsNullOrEmpty(saveData.playerData.characterType) 
                    ? "Unknown" 
                    : saveData.playerData.characterType;
                characterText.text = $"Character: {charName}";
            }
            
            if (sceneText != null)
            {
                sceneText.text = $"Location: {saveData.currentSceneName}";
            }
            
            if (playtimeText != null)
            {
                int hours = Mathf.FloorToInt(saveData.playtime / 3600f);
                int minutes = Mathf.FloorToInt((saveData.playtime % 3600f) / 60f);
                playtimeText.text = $"Playtime: {hours}h {minutes}m";
            }
            
            if (timestampText != null)
            {
                timestampText.text = saveData.timestamp;
            }
        }
    }
    
    private void OnSlotClicked()
    {
        if (savePointUI != null)
        {
            savePointUI.OnSlotSelected(this);
        }
    }
    
    public void SetSelected(bool selected)
    {
        if (selectButton != null)
        {
            ColorBlock colors = selectButton.colors;
            colors.normalColor = selected ? new Color(0.8f, 0.9f, 1f) : Color.white;
            selectButton.colors = colors;
        }
    }
}

