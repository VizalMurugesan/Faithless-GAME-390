using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CodexUI : MonoBehaviour
{
    [Header("Category Navigation")]
    [SerializeField] private TMP_Text categoryLabel;
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private TMP_Text counterText;

    [Header("Entry Grid")]
    [SerializeField] private Transform gridContainer;
    [SerializeField] private GameObject entrySlotPrefab;

    [Header("Grid Cell Sizes")]
    [SerializeField] private Vector2 itemCellSize = new Vector2(100, 100);
    [SerializeField] private Vector2 creatureCellSize = new Vector2(80, 120);

    [Header("Detail Panel - Unlocked")]
    [SerializeField] private GameObject unlockedDetailPanel;
    [SerializeField] private Image detailIcon;
    [SerializeField] private TMP_Text detailName;
    [SerializeField] private TMP_Text detailDescription;

    [Header("Detail Panel - Locked")]
    [SerializeField] private GameObject lockedDetailPanel;

    [Header("Locked Settings")]
    [SerializeField] private Sprite lockedIcon;

    [Header("Panel Root")]
    [SerializeField] private GameObject codexPanel;

    [Header("Close")]
    [SerializeField] private Button closeButton;

    private readonly CodexDatabase.CodexCategory[] categoryOrder =
    {
        CodexDatabase.CodexCategory.Artifact,
        CodexDatabase.CodexCategory.Miracle,
        CodexDatabase.CodexCategory.Enemy,
        CodexDatabase.CodexCategory.Archdemon
    };

    private readonly string[] categoryNames =
    {
        "Artifacts",
        "Miracles",
        "Enemies",
        "Archdemons"
    };

    private int currentCategoryIndex;
    private List<CodexEntrySlot> activeSlots = new List<CodexEntrySlot>();
    private CodexEntrySlot selectedSlot;

    private void Awake()
    {
        if (leftArrowButton != null)
            leftArrowButton.onClick.AddListener(PreviousCategory);

        if (rightArrowButton != null)
            rightArrowButton.onClick.AddListener(NextCategory);

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        if (codexPanel != null)
            codexPanel.SetActive(true);

        currentCategoryIndex = 0;
        RefreshCategory();
        ClearDetail();
    }

    public void Close()
    {
        if (codexPanel != null)
            codexPanel.SetActive(false);
    }

    public void NextCategory()
    {
        currentCategoryIndex = (currentCategoryIndex + 1) % categoryOrder.Length;
        RefreshCategory();
        ClearDetail();
    }

    public void PreviousCategory()
    {
        currentCategoryIndex--;
        if (currentCategoryIndex < 0)
            currentCategoryIndex = categoryOrder.Length - 1;

        RefreshCategory();
        ClearDetail();
    }

    private void RefreshCategory()
    {
        CodexDatabase.CodexCategory category = categoryOrder[currentCategoryIndex];

        if (categoryLabel != null)
            categoryLabel.text = categoryNames[currentCategoryIndex];

        GridLayoutGroup grid = gridContainer.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            bool isCreature = category == CodexDatabase.CodexCategory.Enemy
                           || category == CodexDatabase.CodexCategory.Archdemon;
            grid.cellSize = isCreature ? creatureCellSize : itemCellSize;
        }

        foreach (var slot in activeSlots)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        activeSlots.Clear();
        selectedSlot = null;

        if (CodexManager.Instance == null)
        {
            Debug.LogWarning("[CodexUI] CodexManager not found!");
            return;
        }

        List<CodexDatabase.CodexEntryData> entries = CodexManager.Instance.GetEntriesByCategory(category);

        if (counterText != null)
        {
            int unlocked = CodexManager.Instance.GetUnlockedCount(category);
            counterText.text = $"{unlocked}/{entries.Count}";
        }

        foreach (var entry in entries)
        {
            GameObject slotObj = Instantiate(entrySlotPrefab, gridContainer);
            CodexEntrySlot slot = slotObj.GetComponent<CodexEntrySlot>();

            bool unlocked = CodexManager.Instance.IsUnlocked(entry.codexID);
            slot.Setup(entry, unlocked, lockedIcon, this);
            activeSlots.Add(slot);
        }
    }

    public void OnEntrySelected(CodexEntrySlot slot, CodexDatabase.CodexEntryData entry, bool unlocked)
    {
        if (selectedSlot != null)
            selectedSlot.SetSelected(false);

        selectedSlot = slot;
        slot.SetSelected(true);

        if (unlocked)
            ShowUnlockedDetail(entry);
        else
            ShowLockedDetail();
    }

    private void ShowUnlockedDetail(CodexDatabase.CodexEntryData entry)
    {
        if (unlockedDetailPanel != null) unlockedDetailPanel.SetActive(true);
        if (lockedDetailPanel != null) lockedDetailPanel.SetActive(false);

        if (detailIcon != null)
        {
            detailIcon.sprite = entry.icon;
            detailIcon.preserveAspect = true;
            detailIcon.color = Color.white;
        }

        if (detailName != null)
            detailName.text = entry.displayName;

        if (detailDescription != null)
            detailDescription.text = entry.description;
    }

    private void ShowLockedDetail()
    {
        if (unlockedDetailPanel != null) unlockedDetailPanel.SetActive(false);
        if (lockedDetailPanel != null) lockedDetailPanel.SetActive(true);
    }

    private void ClearDetail()
    {
        if (unlockedDetailPanel != null) unlockedDetailPanel.SetActive(false);
        if (lockedDetailPanel != null) lockedDetailPanel.SetActive(true);
    }
}
