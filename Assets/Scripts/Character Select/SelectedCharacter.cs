using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedCharacter : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] List<GameObject> characters = new List<GameObject>();
    [SerializeField] TMP_Text characterNameText;
    public int playerNum;
    int currentIndex = 0;

    [Header("UI Elements")]
    [SerializeField] Button nextButton;
    [SerializeField] Button previousButton;
    [SerializeField] TextMeshProUGUI readyText;
    bool ready;
    [SerializeField] Image playerNumImage;
    [SerializeField] Image backgroundImage;


    [Header("Player UI Options")]
    [SerializeField] Sprite[] panelSprites;
    [SerializeField] Sprite[] playerTitleSprites;

    [SerializeField] Image preview;
    [SerializeField] Sprite[] characterPreview;

    [SerializeField] CharacterSelectManager cs_Man;
    HellModeInfo HM_info;

    private void Start()
    {
        cs_Man = FindFirstObjectByType<CharacterSelectManager>();
        HM_info = FindFirstObjectByType<HellModeInfo>();
        characterNameText.text = characters[currentIndex].name;
        preview.sprite = characterPreview[currentIndex];
    }

    public void SetupPlayerUI(int pNum)
    {
        playerNum = pNum;
        playerNumImage.sprite = playerTitleSprites[playerNum];
        backgroundImage.sprite = panelSprites[playerNum];
    }

    public void NextCharacter()
    {
        if (currentIndex < characters.Count -1)
        {
            currentIndex++;     
            characterNameText.text = characters[currentIndex].name;
            preview.sprite = characterPreview[currentIndex];
        }
        else
        {
            currentIndex = 0;
            characterNameText.text = characters[currentIndex].name;
            preview.sprite = characterPreview[currentIndex];
        }
        Debug.Log(characters[currentIndex].name);
    }

    public void PreviousCharacter()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            characterNameText.text = characters[currentIndex].name;
            preview.sprite = characterPreview[currentIndex];
        }
        else
        {
            currentIndex = characters.Count - 1;
            characterNameText.text = characters[currentIndex].name;
            preview.sprite = characterPreview[currentIndex];
        }
        Debug.Log(characters[currentIndex].name);
    }

    public void ConfirmCharacter()
    {
        if (!ready)
        {
            readyText.gameObject.SetActive(true);
            characterNameText.gameObject.SetActive(false);
            nextButton.interactable = false;
            previousButton.interactable = false;
            cs_Man.readyPlayers++;
            HM_info.selectedCharacters[playerNum] = characters[currentIndex];
            ready = true;
        }
        else
        {
            readyText.gameObject.SetActive(false);
            characterNameText.gameObject.SetActive(true);
            nextButton.interactable = true;
            previousButton.interactable = true;
            cs_Man.readyPlayers--;
            ready = false;
        }
    
    }

}
