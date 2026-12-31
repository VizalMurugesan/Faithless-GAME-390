using UnityEngine;
using System.Collections.Generic;

public class FloorExitManager : MonoBehaviour
{
    [Header("Exit Settings")]
    [Tooltip("Prefab with NextLevel script and a trigger collider")]
    [SerializeField] private GameObject exitPrefab;

    [Header("Spawn Points")]
    [Tooltip("Empty GameObjects placed in the scene as potential exit locations")]
    [SerializeField] private List<Transform> exitSpawnPoints = new List<Transform>();

    [Header("Optional Filtering")]
    [Tooltip("If true, spawn points inside SafeZone rooms will be excluded")]
    [SerializeField] private bool excludeSafeZones = true;

    [Header("Debug")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color gizmoColor = Color.green;
    [SerializeField] private float gizmoSize = 1f;

    private GameObject spawnedExit;

    private void Start()
    {
        SpawnExit();
    }

    private void SpawnExit()
    {
        if (exitPrefab == null)
        {
            Debug.LogError("[FloorExitManager] No exit prefab assigned!");
            return;
        }

        if (exitSpawnPoints.Count == 0)
        {
            Debug.LogError("[FloorExitManager] No spawn points assigned!");
            return;
        }

        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in exitSpawnPoints)
        {
            if (point == null) continue;

            if (excludeSafeZones && IsInSafeZone(point.position))
            {
                Debug.Log($"[FloorExitManager] Excluding spawn point '{point.name}' - inside SafeZone.");
                continue;
            }

            validPoints.Add(point);
        }

        if (validPoints.Count == 0)
        {
            Debug.LogWarning("[FloorExitManager] No valid spawn points after filtering! Using all points as fallback.");
            validPoints.AddRange(exitSpawnPoints);
            validPoints.RemoveAll(p => p == null);
        }

        if (validPoints.Count == 0)
        {
            Debug.LogError("[FloorExitManager] No spawn points available at all!");
            return;
        }

        int randomIndex = Random.Range(0, validPoints.Count);
        Transform chosenPoint = validPoints[randomIndex];

        // Instantiate the exit at the chosen position
        spawnedExit = Instantiate(exitPrefab, chosenPoint.position, Quaternion.identity);
        spawnedExit.name = "FloorExit";

        Debug.Log($"[FloorExitManager] Exit spawned at '{chosenPoint.name}' (position: {chosenPoint.position})");
    }

    private bool IsInSafeZone(Vector3 position)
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

            if (room.roomType == Room.RoomType.SafeZone && room.ContainsPosition(position))
            {
                return true;
            }
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || exitSpawnPoints == null) return;

        foreach (Transform point in exitSpawnPoints)
        {
            if (point == null) continue;

            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(point.position, gizmoSize);
            Gizmos.DrawIcon(point.position, "d_winbtn_win_max", true);

            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.3f);
            Gizmos.DrawCube(point.position, new Vector3(1f, 1.5f, 0.1f));
        }
    }
}

