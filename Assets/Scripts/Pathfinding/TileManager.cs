//(RangerD, 2025)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEngine.GraphicsBuffer;





public class TileManager : MonoBehaviour
{
    public Grid grid;

    [SerializeField] public int MapWidth;
    [SerializeField] public int MapHeight;
    
    public Transform mapStart;
    [SerializeField] Tilemap[] Structures;
    public List<GameObject> rooms;
    public Tilemap hallway;
    public Tilemap[] WalkableTileMaps;



    public LayerMask[] layerMask;
    public Tilemap DebugTileMap;
    public TileBase DebugSprite;
    void Awake()
    {
        // Set up neighbour connections for all rooms at the start
        //SetNeighboursForAllRoom();
    }


    // Check if a tile exists at a given position in the given Tilemap
    public bool HasTile(Vector3Int pos, Tilemap grid)
    {
        if (grid.HasTile(pos)) {  return true; }
        return false;
    } //(RangerD, 2025)


    // Check if a tile at a given position is walkable, using physics checks
    public bool IsWalkable(Vector3Int pos, Tilemap grid)
    {
        if (!grid.HasTile(pos)) { return false; }

        //Debug.Log(grid.gameObject.name + " Tile at pos: " + HasTile(pos,grid));
        Vector3Int newPos = pos;
        Vector3 Worldpos = grid.GetCellCenterWorld(newPos);
        foreach (LayerMask mask in layerMask)
        {
            if (Physics2D.OverlapBox(Worldpos, new Vector2(0.9f, 0.9f), 0f, mask) != null) { return false; }
        }
        
        /**foreach (Tilemap tilemap in Structures)
        {
            newPos = pos;
            if(tilemap.transform.localScale.Equals( new Vector3(2, 2, 1))){
                newPos = new Vector3Int(
                    Mathf.FloorToInt(pos.x /2), 
                    Mathf.FloorToInt(pos.y /2), pos.z);
            }
            if (tilemap.HasTile(newPos)) { return false; }
            
        }**/

        return true;
    }  


    // returns if the position is walkable 
    public bool IsWalkable(Vector3Int pos)
    {
        Node node = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos(pos);
        if(node == null) { return false; }
        return node.IsWalkable;
        
    } 


    // Get a random walkable tile within the given room’s Tilemap
    public Vector3Int GetRandomWalkableCell(Tilemap map, Team team)
    {
        Room room = map.gameObject.GetComponent<Room>();
        Vector3Int origin = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos(map.transform.position).Cell;
        //Debug.Log($"origin {origin}");
        //Debug.Log("Started Getting Random Cells within "+ map.name);
        BoundsInt bounds = map.cellBounds;
        int tries = 0;
        bool IsHall = room.roomType.Equals(Room.RoomType.Hallway);
        if (IsHall) { return GetRandomSpawnPositionInHall(bounds, team, map); }
        while (tries < 50)
        {
            
            int x = Random.Range(bounds.xMin+2, bounds.xMax-2) ;
            int y = Random.Range(bounds.yMin+2, bounds.yMax-2) ;
            Vector3Int pos = new Vector3Int(x, y, 0);
            //Debug.Log($"pos: {pos} , Pos+origin: {pos + origin}");

            if (map.HasTile(pos) && IsWalkable(pos+origin))
            {
               // Debug.Log(pos+origin) ;
                return pos+origin;
            }

                

            tries++;
        }
        Debug.Log("fallback triggered");
        return Vector3Int.zero;
    }


    // Get a random spawn position in a hallway, usually near the team's midpoint
    public Vector3Int GetRandomSpawnPositionInHall(BoundsInt bounds, Team team, Tilemap map)
    {
        int tries = 0;

        // If it's a hallway, focus search around the team's midpoint
        if ( team != null && team.Count() > 0)
        {
            Vector3 midpoint = team.GetMidpoint();
            Vector3Int centerTile = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos( midpoint).Cell;
            //Debug.Log("Midpoint check crossed");

            // Shrink bounds to a 10�10 box around the team center
            int range = 20;
            bounds = new BoundsInt(
                centerTile.x - range / 2,
                centerTile.y - range / 2,
                0,
                range,
                range,
                1
            );

            //Debug.Log(bounds);
        }

        while (tries < 100)
        {
            int x = Random.Range(bounds.xMin, bounds.xMax);
            int y = Random.Range(bounds.yMin, bounds.yMax);
            Vector3Int pos = new Vector3Int(x, y, 0);

            if (map.HasTile(pos) && IsWalkable(pos, map))
                return pos;

            tries++;
        }

        // fallback: return the team's center tile
        if (team != null && team.Count() > 0)
        {
            //Debug.Log("Count exceeded");
            return map.WorldToCell(team.GetMidpoint());
            
        }
            

        return Vector3Int.zero;
    }


    // Get a list of all rooms the team’s players are currently in
    public List<Room> GetRoomsTeamIsIn(List<GameObject> teamPlayers)
    {
        List<Room> result = new List<Room>();
        
        foreach (var roomObj in rooms)
        {
            Room room = roomObj.GetComponent<Room>();
            
            if (room.gameObject == null) continue;

            foreach (GameObject player in teamPlayers)
            {
                if (player == null) { Debug.Log("Player is null"); continue; }

                if (room.ContainsPosition(player.transform.position))
                {
                    if (!result.Contains(room))
                        result.Add(room);
                }
                
                
            }
        }
        
        return result;
    }


    // Find the room that contains a specific world position
    public Room GetRoomThePosIsIn(Vector3 pos)
    {
        foreach (var roomObj in rooms)
        {
            Room room = roomObj.GetComponent<Room>();
            if (room.gameObject == null) { Debug.Log($"Room is null"); }
            if (room.ContainsPosition(pos))
            {
                return room;
            }
        }
        Debug.Log($"{pos} is not in any room");
        return null;
    }


    // Connect all rooms by setting their neighbour lists by checking common door.
    public void SetNeighboursForAllRoom()
    {
        foreach (var roomObj in rooms)
        {
            Room room = roomObj.GetComponent<Room>();
            room.FindNeighbours(rooms);
        }
        //Debug.Log("Set Neighbours for all rooms");
        
        foreach (var roomObj in rooms)
        {
            Room room = roomObj.GetComponent<Room>();
            //Debug.Log("Room Name : " + room.name);
            foreach (var neighbour in room.GetNeighbours())
            {
                //Debug.Log("Neighbour Name : " + neighbour.name);
            }
        }
        
    }


    // Find the connecting door GameObject shared between two rooms
    public GameObject FindConnectingDoor(Room a, Room b)
    {
        foreach (GameObject door in a.Doors)
        {
            if (door != null && b.Doors.Contains(door))
                return door;
        }
        return null;
    }


    // Find the shortest path of rooms between two given rooms using A*
    public List<Room> FindRoomPath(Room startRoom, Room targetRoom)
    {
        List<Room> path = new List<Room>();
        if (startRoom == null || targetRoom == null) return path;

        PriorityQueue<Room, float> openSet = new PriorityQueue<Room, float>();
        Dictionary<Room, float> gScore = new Dictionary<Room, float>(); 
        Dictionary<Room, float> fScore = new Dictionary<Room, float>(); 
        Dictionary<Room, Room> cameFrom = new Dictionary<Room, Room>();

        openSet.Enqueue(startRoom, 0f);
        gScore[startRoom] = 0f;
        fScore[startRoom] = GetRoomDistance(startRoom, targetRoom);
        int iterationCount = 0;

        while (openSet.Count > 0)
        {

            Room current = openSet.Dequeue();
            iterationCount++;
           

            if (current == targetRoom)
            {
                Room temp = current;
                while (cameFrom.ContainsKey(temp))
                {
                    path.Add(temp);
                    temp = cameFrom[temp];
                }
                path.Add(startRoom);
                path.Reverse();
                return path;
            }

            foreach (Room neighbor in current.GetNeighbours())
            {
                if (neighbor == null) continue;

                float tentativeG = gScore[current] + GetRoomDistance(current, neighbor);

                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    gScore[neighbor] = tentativeG;
                    cameFrom[neighbor] = current;
                    fScore[neighbor] = tentativeG + GetRoomDistance(neighbor, targetRoom);
                    openSet.Enqueue(neighbor, fScore[neighbor]);
                }
            }
        }

        return path; 
    }


    // Calculate the distance between the centers of two rooms
    private float GetRoomDistance(Room a, Room b)
    {
        Vector3 aPos = a.transform.position + new Vector3(a.GetComponent<Room>().roomWidth / 2f, a.GetComponent<Room>().roomHeight / 2f);
        Vector3 bPos = b.transform.position + new Vector3(b.GetComponent<Room>().roomWidth / 2f, b.GetComponent<Room>().roomHeight / 2f);

        return Vector3.Distance(aPos, bPos);
    }


    // Check if a hallway tile is walkable
    public bool CheckhallwayWakable(Vector3Int pos)
    {
        if(!hallway.HasTile(pos)) { return false; }
        return true;
    }
    public Vector3Int GetOppositeDirectionTile(Room room, Vector3 enemyPos, Vector3 playerPos, float distance = 6f)
    {
        if (room == null)
        {
            Debug.LogWarning("Room is null — cannot find opposite direction tile.");
            return Vector3Int.zero;
        }

        // Get direction away from player
        Vector3 awayDir = (enemyPos - playerPos).normalized;

        // Start searching outward in the opposite direction
        Vector3 targetWorldPos = enemyPos + awayDir * distance;
        Vector3Int candidate = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos(targetWorldPos).Cell;

        // Clamp within room bounds
       /** BoundsInt bounds = room.GetComponent<Tilemap>().cellBounds;
        candidate.x = Mathf.Clamp(candidate.x, bounds.xMin, bounds.xMax - 1);
        candidate.y = Mathf.Clamp(candidate.y, bounds.yMin, bounds.yMax - 1);

        // If not walkable, try nearby cells in that direction
        int attempts = 0;
        while (attempts < 15)
        {
            if (IsWalkable(candidate))
                return candidate;

            // Spread out slightly around that direction
            Vector3Int offset = new Vector3Int(
                Random.Range(-1, 2),
                Random.Range(-1, 2),
                0
            );
            candidate += offset;

            attempts++;
        }

        // Fallback: random walkable cell in same room
        Debug.Log("Falling back to random walkable cell in opposite direction search.");
        return GetRandomWalkableCell(room.GetComponent<Tilemap>(), null);**/

        return candidate;
    }

}



//References

//Murugesan, V. 2025. RangerD. GitHub. https://github.com/VizalMurugesan/RangerD/tree/main/Assets/Scripts/Pathfinding
