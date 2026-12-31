
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using FMODUnity;


public class HellModeInfo: MonoBehaviour
{
    public static HellModeInfo Instance { get; private set; }

    public PathFinder pathFinder;

    public List<GameObject> Players;

    public Dictionary<GameObject, int> DeadPlayersToWaveMap;
    public GameObject gameOverCanvas;

    public List<int> availableLevels = new List<int>();
    public Button button;


    List<Node> currentPath;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        Players = new List<GameObject>();
        DeadPlayersToWaveMap = new Dictionary<GameObject, int>();
    }

    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "Character Select")
            return;
        
        
    }
    public GameObject[] selectedCharacters = new GameObject[4];
    public List<PlayerInput> readyPlayers = new List<PlayerInput>();
    public int[] playerInputMedium = {0,0,0,0};

    public void CheckForRevivals(int currentWave)
    {
        List<GameObject> toRevive = new List<GameObject>();

        foreach (var kvp in DeadPlayersToWaveMap)
        {
            GameObject player = kvp.Key;
            int diedAtWave = kvp.Value;

            
            if (currentWave - diedAtWave >= 1)
            {
                toRevive.Add(player);
            }
        }

        foreach(GameObject obj in toRevive)
        {
            if(obj.GetComponent<HealthSystem>() != null)
            {
                obj.SetActive(true);
                obj.GetComponent<HealthSystem>().Revive();
            }
        }
    }

    public void BackToMenu()
    {
        RuntimeManager.CoreSystem.release();
        SceneManager.LoadScene("Character Select");
    }

    public void CheckGameOver()
    {
        int deadPlayers = DeadPlayersToWaveMap.Count;
        deadPlayers++;
        if (deadPlayers >= Players.Count)
        {
            RuntimeManager.CoreSystem.release();
            SceneManager.LoadScene("Game Over");
        }
    }
}
