using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    [Header("Panel Root")]
    [SerializeField] private GameObject tutorialPanel;

    [Header("Pages")]
    [Tooltip("Drag all 5 page GameObjects here in order: Overview, Journalist, Cop, Priest, Urban Explorer")]
    [SerializeField] private GameObject[] pages;

    [Header("Navigation")]
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private Button closeButton;

    private int currentPage;

    private void Awake()
    {
        if (leftArrowButton != null)
            leftArrowButton.onClick.AddListener(PreviousPage);
        else
            Debug.LogWarning("[TutorialUI] leftArrowButton is null!");

        if (rightArrowButton != null)
            rightArrowButton.onClick.AddListener(NextPage);
        else
            Debug.LogWarning("[TutorialUI] rightArrowButton is null!");

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);
        else
            Debug.LogWarning("[TutorialUI] closeButton is null!");
    }

    public void Open()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        currentPage = 0;
        ShowPage(currentPage);
    }

    public void Close()
    {
        Debug.Log("[TutorialUI] Close() called");
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    public void NextPage()
    {
        Debug.Log("[TutorialUI] NextPage() called");
        if (pages == null || pages.Length == 0) return;
        currentPage = (currentPage + 1) % pages.Length;
        ShowPage(currentPage);
    }

    public void PreviousPage()
    {
        Debug.Log("[TutorialUI] PreviousPage() called");
        if (pages == null || pages.Length == 0) return;
        currentPage--;
        if (currentPage < 0)
            currentPage = pages.Length - 1;
        ShowPage(currentPage);
    }

    private void ShowPage(int index)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == index);
        }
    }
}
