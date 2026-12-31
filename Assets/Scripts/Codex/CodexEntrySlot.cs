using UnityEngine;
using UnityEngine.UI;

public class CodexEntrySlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;
    [SerializeField] private GameObject selectedIndicator;

    private CodexDatabase.CodexEntryData entryData;
    private bool isUnlocked;
    private CodexUI codexUI;

    public void Setup(CodexDatabase.CodexEntryData data, bool unlocked, Sprite lockedIcon, CodexUI ui)
    {
        entryData = data;
        isUnlocked = unlocked;
        codexUI = ui;

        iconImage.preserveAspect = true;

        if (unlocked)
        {
            iconImage.sprite = data.icon;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.sprite = lockedIcon;
            iconImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClicked);

        SetSelected(false);
    }

    private void OnClicked()
    {
        codexUI.OnEntrySelected(this, entryData, isUnlocked);
    }

    public void SetSelected(bool selected)
    {
        if (selectedIndicator != null)
            selectedIndicator.SetActive(selected);
    }
}
