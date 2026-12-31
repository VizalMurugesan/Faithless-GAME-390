using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("UI Management")]
    [SerializeField] List<PlayerInput> players = new List<PlayerInput>();
    [SerializeField] List<Transform> startingPoints;
    [SerializeField] Canvas UI_Canvas;
    RectTransform CanvasRect;
    [SerializeField] Camera Cam;
    [SerializeField] TMP_Text infoText;




    public int readyPlayers = 0;
    private PlayerInputManager playerInputManager;
    HellModeInfo HM_info;

    private void Awake()
    {
        playerInputManager = FindFirstObjectByType<PlayerInputManager>();
        CanvasRect = UI_Canvas.GetComponent<RectTransform>();
        HM_info = FindFirstObjectByType<HellModeInfo>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        playerInputManager.onPlayerJoined += AddPlayer;
    }

    private void OnDisable()
    {
        playerInputManager.onPlayerJoined -= AddPlayer;
    }

    private void Update()
    {
        if(readyPlayers == players.Count && players.Count != 0)
        {
            SceneManager.LoadScene("Floor 5");
        }
    }

    public void AddPlayer(PlayerInput player)
    {
        if(infoText.isActiveAndEnabled)
        {
            infoText.gameObject.SetActive(false);
        }

        players.Add(player);
        HM_info.readyPlayers.Add(player);
        HM_info.Players.Add(player.gameObject);
        if(player.devices[0] is Gamepad)
        { 
            for(int i = 0; i < HM_info.playerInputMedium.Length; i++)
            {
                if(HM_info.playerInputMedium[i] == 0)
                {
                    HM_info.playerInputMedium[i] = 1;
                    break;
                }
            }
        }
        else
        {
            for (int i = 0; i < HM_info.playerInputMedium.Length; i++)
            {
                if (HM_info.playerInputMedium[i] == 0)
                {
                    HM_info.playerInputMedium[i] = 2;
                    break;
                }
            }                
        }

        //place panel at appropriate position
        RectTransform UI_Element = player.transform.parent.GetChild(0).GetComponent<RectTransform>();

        Vector2 ViewportPosition = Cam.WorldToViewportPoint(startingPoints[players.Count - 1].position);
        Vector2 WorldObject_ScreenPosition = new Vector2(
        ((ViewportPosition.x * CanvasRect.sizeDelta.x) - (CanvasRect.sizeDelta.x * 0.5f)),
        ((ViewportPosition.y * CanvasRect.sizeDelta.y) - (CanvasRect.sizeDelta.y * 0.5f)));

        UI_Element.anchoredPosition = WorldObject_ScreenPosition;

        //Rename panel to match player
        player.gameObject.GetComponent<SelectedCharacter>().SetupPlayerUI(players.Count - 1);
    }
}
