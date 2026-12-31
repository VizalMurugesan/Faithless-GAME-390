using UnityEngine;

public class ArchdemonSpawner : MonoBehaviour
{
    [Header("Archdemon Prefabs")]
    [SerializeField] private GameObject[] archdemonPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private int spawnEveryNWaves = 10;

    private int lastWaveSpawned = -1;

    private void Update()
    {
        if (Director.Instance == null) return;

        int currentWave = Director.Instance.WaveCount;

        if (currentWave == 0) return;
        if (currentWave % spawnEveryNWaves != 0) return;
        if (currentWave == lastWaveSpawned) return;
        if (Director.Instance.IsInSafeMode) return;

        lastWaveSpawned = currentWave;
        TrySpawnArchdemon();
    }

    private void TrySpawnArchdemon()
    {
        if (archdemonPrefabs == null || archdemonPrefabs.Length == 0)
        {
            Debug.LogWarning("ArchdemonSpawner: No prefabs assigned.");
            return;
        }

        if (Director.Instance.Teams == null || Director.Instance.Teams.Count == 0)
        {
            Debug.LogWarning("ArchdemonSpawner: No teams found.");
            return;
        }

        Team targetTeam = Director.Instance.Teams[0];
        Vector3 spawnPos = Director.Instance.CalculateSpawnPositionNearTeam(targetTeam);

        int randomIndex = Random.Range(0, archdemonPrefabs.Length);
        Instantiate(archdemonPrefabs[randomIndex], spawnPos, Quaternion.identity);

        Debug.Log($"<color=red>ARCHDEMON SPAWNED at {spawnPos}</color>");
    }
}