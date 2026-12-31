using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CodexManager : MonoBehaviour
{
    public static CodexManager Instance { get; private set; }

    [SerializeField] private CodexDatabase database;

    private HashSet<string> unlockedIDs = new HashSet<string>();
    private string savePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "codex_unlocks.json");
        LoadUnlocks();
    }

    public void UnlockEntry(string codexID)
    {
        if (string.IsNullOrEmpty(codexID)) return;

        if (unlockedIDs.Add(codexID))
        {
            Debug.Log($"[Codex] Unlocked: {codexID}");
            SaveUnlocks();
        }
    }

    public bool IsUnlocked(string codexID)
    {
        return unlockedIDs.Contains(codexID);
    }

    public CodexDatabase GetDatabase()
    {
        return database;
    }

    public List<CodexDatabase.CodexEntryData> GetEntriesByCategory(CodexDatabase.CodexCategory category)
    {
        if (database == null) return new List<CodexDatabase.CodexEntryData>();
        return database.GetEntriesByCategory(category);
    }

    public int GetUnlockedCount(CodexDatabase.CodexCategory category)
    {
        if (database == null) return 0;

        int count = 0;
        foreach (var entry in database.GetEntriesByCategory(category))
        {
            if (unlockedIDs.Contains(entry.codexID)) count++;
        }
        return count;
    }

    public int GetTotalCount(CodexDatabase.CodexCategory category)
    {
        if (database == null) return 0;
        return database.GetEntriesByCategory(category).Count;
    }

    private void SaveUnlocks()
    {
        CodexSaveData data = new CodexSaveData();
        data.unlockedIDs = new List<string>(unlockedIDs);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
    }

    private void LoadUnlocks()
    {
        if (!File.Exists(savePath)) return;

        try
        {
            string json = File.ReadAllText(savePath);
            CodexSaveData data = JsonUtility.FromJson<CodexSaveData>(json);

            if (data != null && data.unlockedIDs != null)
            {
                unlockedIDs = new HashSet<string>(data.unlockedIDs);
                Debug.Log($"[Codex] Loaded {unlockedIDs.Count} unlocked entries.");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Codex] Failed to load unlocks: {e.Message}");
        }
    }

    [ContextMenu("Unlock All Entries")]
    public void UnlockAll()
    {
        if (database == null) return;
        foreach (var entry in database.entries)
        {
            unlockedIDs.Add(entry.codexID);
        }
        SaveUnlocks();
        Debug.Log("[Codex] All entries unlocked!");
    }

    [ContextMenu("Reset All Unlocks")]
    public void ResetUnlocks()
    {
        unlockedIDs.Clear();
        SaveUnlocks();
        Debug.Log("[Codex] All unlocks reset!");
    }
}
