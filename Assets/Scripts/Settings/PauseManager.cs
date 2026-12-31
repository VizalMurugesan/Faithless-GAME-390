using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;

    [SerializeField] private GameObject settingsPanel;

    private InputAction pauseAction;
    private bool isPaused = false;

    private EventSystem pauseEventSystem;
    private InputSystemUIInputModule pauseInputModule;

    private readonly string[] nonPauseScenes =
    {
        "Main Menu",
        "Character Select",
        "Game Over",
        "Win Screen"
    };

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupPauseInput();
        SetupPauseEventSystem();

        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Debug.Log("[PauseManager] Initialized and persisting across scenes.");
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
            pauseAction.Dispose();
        }
    }

    private void SetupPauseInput()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");
        pauseAction.performed += OnPausePerformed;
        pauseAction.Enable();
    }

    private void SetupPauseEventSystem()
    {
        GameObject esObj = new GameObject("PauseEventSystem");
        esObj.transform.SetParent(transform);

        pauseEventSystem = esObj.AddComponent<EventSystem>();
        pauseInputModule = esObj.AddComponent<InputSystemUIInputModule>();

        pauseInputModule.AssignDefaultActions();

        esObj.SetActive(false);
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (isPaused)
        {
            isPaused = false;
            if (pausePanel != null) pausePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            SetPauseEventSystemActive(false);
            SetMultiplayerEventSystemsActive(true);
            SetAllPlayerInputsActive(true);
        }
    }

    private bool IsInGameplayScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        for (int i = 0; i < nonPauseScenes.Length; i++)
        {
            if (currentScene == nonPauseScenes[i])
                return false;
        }
        return true;
    }


    public void TogglePause()
    {
        if (!IsInGameplayScene()) return;

        if (isPaused)
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
                return;
            }

            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;

        if (pausePanel != null) pausePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        SetAllPlayerInputsActive(false);

        SetMultiplayerEventSystemsActive(false);

        SetPauseEventSystemActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("[PauseManager] Game paused.");
    }

    public void Resume()
    {
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        SetPauseEventSystemActive(false);

        SetMultiplayerEventSystemsActive(true);

        SetAllPlayerInputsActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("[PauseManager] Game resumed.");
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void QuitToMainMenu()
    {
        isPaused = false;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        SetPauseEventSystemActive(false);
        SetMultiplayerEventSystemsActive(true);
        SetAllPlayerInputsActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("[PauseManager] Returning to Main Menu.");
        SceneManager.LoadScene("Main Menu");
    }

    private void SetPauseEventSystemActive(bool active)
    {
        if (pauseEventSystem != null)
            pauseEventSystem.gameObject.SetActive(active);
    }

    private void SetMultiplayerEventSystemsActive(bool active)
    {
        MultiplayerEventSystem[] systems = FindObjectsByType<MultiplayerEventSystem>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (var mes in systems)
        {
            mes.enabled = active;
        }

        Debug.Log($"[PauseManager] {(active ? "Enabled" : "Disabled")} {systems.Length} MultiplayerEventSystem(s).");
    }

    private void SetAllPlayerInputsActive(bool active)
    {
        PlayerInput[] playerInputs = FindObjectsByType<PlayerInput>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (PlayerInput pi in playerInputs)
        {
            if (active)
                pi.ActivateInput();
            else
                pi.DeactivateInput();
        }

        Debug.Log($"[PauseManager] {(active ? "Activated" : "Deactivated")} input for {playerInputs.Length} player(s).");
    }
}
