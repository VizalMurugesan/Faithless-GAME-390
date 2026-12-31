using System.Collections.Generic;
using UnityEngine;

public class CodexDatabase : ScriptableObject
{
    public enum CodexCategory
    {
        Artifact,
        Miracle,
        Enemy,
        Archdemon
    }

    [System.Serializable]
    public class CodexEntryData
    {
        public string codexID;
        public CodexCategory category;
        public string displayName;
        [TextArea(2, 5)]
        public string description;
        public Sprite icon;
    }

    [Header("All Codex Entries")]
    public List<CodexEntryData> entries = new List<CodexEntryData>();

    public CodexEntryData GetEntry(string codexID)
    {
        foreach (var entry in entries)
        {
            if (entry.codexID == codexID) return entry;
        }
        return null;
    }

    public List<CodexEntryData> GetEntriesByCategory(CodexCategory category)
    {
        List<CodexEntryData> result = new List<CodexEntryData>();
        foreach (var entry in entries)
        {
            if (entry.category == category) result.Add(entry);
        }
        return result;
    }

    [ContextMenu("Validate Database")]
    public void ValidateDatabase()
    {
        HashSet<string> seenIDs = new HashSet<string>();
        int issues = 0;

        foreach (var entry in entries)
        {
            if (string.IsNullOrEmpty(entry.codexID))
            {
                Debug.LogWarning("[CodexDatabase] Entry with empty codexID found!");
                issues++;
                continue;
            }

            if (seenIDs.Contains(entry.codexID))
            {
                Debug.LogWarning($"[CodexDatabase] Duplicate codexID: {entry.codexID}");
                issues++;
            }
            else
            {
                seenIDs.Add(entry.codexID);
            }

            if (entry.icon == null)
            {
                Debug.LogWarning($"[CodexDatabase] Entry '{entry.codexID}' has no icon assigned!");
                issues++;
            }

            if (string.IsNullOrEmpty(entry.displayName))
            {
                Debug.LogWarning($"[CodexDatabase] Entry '{entry.codexID}' has no display name!");
                issues++;
            }
        }

        if (issues == 0)
        {
            Debug.Log($"[CodexDatabase] Validation passed! {entries.Count} entries registered.");
        }
        else
        {
            Debug.LogWarning($"[CodexDatabase] Validation found {issues} issues across {entries.Count} entries.");
        }
    }
}
