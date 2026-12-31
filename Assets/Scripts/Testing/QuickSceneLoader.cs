using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quick scene loader for testing the save system.
/// Press C to cycle through test scenes.
/// Press number keys (1-9) to load specific scenes.
/// </summary>
public class QuickSceneLoader : MonoBehaviour
{
    [Header("Scene List")]
    [SerializeField] private string[] sceneNames = new string[]
    {
        "Testing",
        "Hell Mode",
        "Character Select"
    };
    
    [Header("Key Bindings")]
    [SerializeField] private KeyCode cycleKey = KeyCode.C;
    
    private int currentSceneIndex = 0;
    
    void Start()
    {
        // Find current scene index
        string currentSceneName = SceneManager.GetActiveScene().name;
        for (int i = 0; i < sceneNames.Length; i++)
        {
            if (sceneNames[i] == currentSceneName)
            {
                currentSceneIndex = i;
                break;
            }
        }
        
        Debug.Log($"[QuickSceneLoader] Current scene: {currentSceneName}");
        Debug.Log($"[QuickSceneLoader] Press '{cycleKey}' to cycle through scenes");
        Debug.Log($"[QuickSceneLoader] Press number keys (1-{sceneNames.Length}) to load specific scenes");
    }
    
    void Update()
    {
        // Cycle through scenes with C key
        if (Input.GetKeyDown(cycleKey))
        {
            LoadNextScene();
        }
        
        // Load specific scenes with number keys (1-9)
        for (int i = 0; i < sceneNames.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                LoadScene(i);
            }
        }
    }
    
    private void LoadNextScene()
    {
        currentSceneIndex = (currentSceneIndex + 1) % sceneNames.Length;
        LoadScene(currentSceneIndex);
    }
    
    private void LoadScene(int index)
    {
        if (index < 0 || index >= sceneNames.Length)
        {
            Debug.LogWarning($"[QuickSceneLoader] Invalid scene index: {index}");
            return;
        }
        
        // IMPORTANT: Capture current scene state BEFORE loading new scene
        CaptureCurrentSceneState();
        
        string sceneName = sceneNames[index];
        Debug.Log($"[QuickSceneLoader] Loading scene: {sceneName}");
        
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[QuickSceneLoader] Failed to load scene '{sceneName}': {e.Message}");
            Debug.LogError($"[QuickSceneLoader] Make sure the scene is added to Build Settings!");
        }
    }
    
    /// <summary>
    /// Capture the current scene state before switching scenes
    /// </summary>
    private void CaptureCurrentSceneState()
    {
        if (GameStateManager.Instance == null)
        {
            Debug.LogWarning("[QuickSceneLoader] GameStateManager missing!");
            return;
        }
        
        // Capture scene state (chests, doors, enemies)
        SceneStateManager sceneManager = FindAnyObjectByType<SceneStateManager>();
        if (sceneManager != null)
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneStateData stateData = sceneManager.CaptureSceneState();
            GameStateManager.Instance.SaveSceneState(currentSceneName, stateData);
            
            Debug.Log($"[QuickSceneLoader] Captured scene state for {currentSceneName}");
        }
        else
        {
            Debug.LogWarning("[QuickSceneLoader] Could not capture scene state - SceneStateManager missing!");
        }
        
        // Capture player inventory
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length > 0)
        {
            GameStateManager.Instance.CapturePlayerInventory(players[0]);
            Debug.Log($"[QuickSceneLoader] Captured player inventory before scene switch");
        }
        else
        {
            Debug.LogWarning("[QuickSceneLoader] No player found to capture inventory!");
        }
    }
    
    // Helper method to get all scene names in Build Settings
    [ContextMenu("Print All Scenes in Build Settings")]
    private void PrintBuildScenes()
    {
        Debug.Log("=== Scenes in Build Settings ===");
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            Debug.Log($"[{i}] {sceneName}");
        }
        Debug.Log("================================");
    }
}

