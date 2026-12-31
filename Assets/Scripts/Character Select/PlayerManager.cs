using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public List<PlayerInput> players = new List<PlayerInput>();
    [SerializeField] List<Transform> startingPoints;
    List<Gamepad> activeGamepads = new List<Gamepad>();
    Keyboard keyboard = Keyboard.current;
    HellModeInfo HM_info;


    private PlayerInputManager playerInputManager;

    private void Awake()
    {
        HM_info = FindFirstObjectByType<HellModeInfo>();
        playerInputManager = FindFirstObjectByType<PlayerInputManager>();

        activeGamepads = new List<Gamepad>(Gamepad.all);

        int joinedGamepads = 0;

        for (int i = 0; i < HM_info.readyPlayers.Count; i++)
        {
            playerInputManager.playerPrefab = HM_info.selectedCharacters[i]; // Ensure no prefab is set
            if (HM_info.playerInputMedium[i] == 1)
            {
                playerInputManager.JoinPlayer(i, -1, null, activeGamepads[joinedGamepads]);
                joinedGamepads++;
            }
            else if(HM_info.playerInputMedium[i] == 2)
            {
                playerInputManager.JoinPlayer(i, -1, null, keyboard);
            }

        }

      
    }

    private void Start()
    {
        InventoryManager inven_Man = players[0].gameObject.transform.GetChild(1).GetComponent<InventoryManager>();
        inven_Man.InventoryActive = true;
        inven_Man.OpenCloseInventory();
    }

    private void OnEnable()
    {
        playerInputManager.onPlayerJoined += AddPlayer;
    }

    private void OnDisable()
    {
        playerInputManager.onPlayerJoined -= AddPlayer;
    }

    public void AddPlayer(PlayerInput player)
    {
        players.Add(player);
        InventoryManager inven_Man = player.gameObject.transform.GetChild(1).GetComponent<InventoryManager>();
        inven_Man.Initialize(players.IndexOf(player));


        Transform playerParent = player.gameObject.transform;
        playerParent.position = startingPoints[players.Count - 1].position;
    }
}
    