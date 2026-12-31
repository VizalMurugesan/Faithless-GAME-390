using UnityEngine;
using System.Collections.Generic;

public class MiracleSpawner : MonoBehaviour
{
    [Header("Miracle Pool")]
    [Tooltip("Prefabs of miracles that can be spawned on this floor")]
    [SerializeField] private List<GameObject> miraclePool = new List<GameObject>();

    [Header("Spawn Settings")]
    [Tooltip("Empty GameObjects placed in the scene as potential miracle locations")]
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();

    [Tooltip("How many miracles to spawn on this floor")]
    [SerializeField] private int miraclesToSpawn = 3;

    [Tooltip("If true, each miracle prefab can only appear once per floor")]
    [SerializeField] private bool uniqueMiraclesOnly = true;

    [Header("Optional Filtering")]
    [Tooltip("If true, spawn points inside Hallway rooms will be excluded")]
    [SerializeField] private bool excludeHallways = true;

    [Header("Debug")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color gizmoColor = new Color(1f, 0.85f, 0f, 1f);
    [SerializeField] private float gizmoSize = 0.5f;

    private List<GameObject> spawnedMiracles = new List<GameObject>();

    private void Start()
    {
        SpawnMiracles();
    }

    private void SpawnMiracles()
    {
        if (miraclePool.Count == 0)
        {
            Debug.LogError("[MiracleSpawner] No miracle prefabs assigned to the pool!");
            return;
        }

        if (spawnPoints.Count == 0)
        {
            Debug.LogError("[MiracleSpawner] No spawn points assigned!");
            return;
        }

        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;

            if (excludeHallways && IsInHallway(point.position))
            {
                Debug.Log($"[MiracleSpawner] Excluding spawn point '{point.name}' - inside Hallway.");
                continue;
            }

            validPoints.Add(point);
        }

        if (validPoints.Count == 0)
        {
            Debug.LogWarning("[MiracleSpawner] No valid spawn points after filtering! Using all points as fallback.");
            validPoints.AddRange(spawnPoints);
            validPoints.RemoveAll(p => p == null);
        }

        int spawnCount = Mathf.Min(miraclesToSpawn, validPoints.Count);
        if (uniqueMiraclesOnly)
        {
            spawnCount = Mathf.Min(spawnCount, miraclePool.Count);
        }

        if (spawnCount == 0)
        {
            Debug.LogWarning("[MiracleSpawner] Nothing to spawn.");
            return;
        }

        List<Transform> shuffledPoints = new List<Transform>(validPoints);
        ShuffleList(shuffledPoints);

        List<GameObject> availableMiracles = new List<GameObject>(miraclePool);

        for (int i = 0; i < spawnCount; i++)
        {
            Transform chosenPoint = shuffledPoints[i];

            int miracleIndex = Random.Range(0, availableMiracles.Count);
            GameObject miraclePrefab = availableMiracles[miracleIndex];

            GameObject spawnedMiracle = Instantiate(miraclePrefab, chosenPoint.position, Quaternion.identity);
            spawnedMiracle.SetActive(true);
            spawnedMiracles.Add(spawnedMiracle);

            Debug.Log($"[MiracleSpawner] Spawned '{miraclePrefab.name}' at '{chosenPoint.name}' (position: {chosenPoint.position})");

            if (uniqueMiraclesOnly)
            {
                availableMiracles.RemoveAt(miracleIndex);

                if (availableMiracles.Count == 0)
                {
                    Debug.Log("[MiracleSpawner] All unique miracles have been placed.");
                    break;
                }
            }
        }

        Debug.Log($"[MiracleSpawner] Total miracles spawned: {spawnedMiracles.Count}");
    }

    private bool IsInHallway(Vector3 position)
    {
        if (HellModeInfo.Instance == null || HellModeInfo.Instance.pathFinder == null ||
            HellModeInfo.Instance.pathFinder.tileManager == null)
        {
            return false;
        }

        List<GameObject> rooms = HellModeInfo.Instance.pathFinder.tileManager.rooms;
        if (rooms == null) return false;

        foreach (GameObject roomObj in rooms)
        {
            if (roomObj == null) continue;

            Room room = roomObj.GetComponent<Room>();
            if (room == null) continue;

            if (room.roomType == Room.RoomType.Hallway && room.ContainsPosition(position))
            {
                return true;
            }
        }

        return false;
    }

    private void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || spawnPoints == null) return;

        foreach (Transform point in spawnPoints)
        {
            if (point == null) continue;

            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(point.position, gizmoSize);

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.4f);
            Gizmos.DrawSphere(point.position, gizmoSize * 0.5f);
        }
    }
}

