//(RangerD, 2025)
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Tilemaps;

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif
using JetBrains.Annotations;


public class PathFinder : MonoBehaviour
{
    public TileManager tileManager;
    public Grid2D grid;

    private void Awake()
    {
        /**if(HellModeInfo.Instance.pathFinder== null || HellModeInfo.Instance.pathFinder != this)
        {
            HellModeInfo.Instance.pathFinder = this;
        }**/

        if (HellModeInfo.Instance.pathFinder == null)
        {
            HellModeInfo.Instance.pathFinder = this;
        }
        tileManager = GetComponent<TileManager>();
        grid = new Grid2D(tileManager.MapWidth, tileManager.MapHeight);

       
        SetHallGridNodes();
        SetRoomGridNodes();
        MarkNarrowNodes();
        tileManager.rooms.Add(tileManager.hallway.gameObject);
        
    }


    // ------------------------------
    // Initializes walkable nodes for hallway tiles
    // ------------------------------
    public void SetHallGridNodes()
    {
        var hall = tileManager.hallway;
        Room roomScript = hall.GetComponent<Room>();
        int startX = Mathf.FloorToInt(hall.transform.position.x);
        int startY = Mathf.FloorToInt(hall.transform.position.y);

        for (int i = startX; i < (roomScript.roomWidth + startX); i++)
        {
            for (int j = startY; j < (roomScript.roomHeight + startY); j++)
            {

                Vector3Int Cell = new Vector3Int(i, j, 0);
                Vector3 Worldpos = tileManager.grid.CellToWorld(Cell);
                Vector3Int truePos = new Vector3Int(i - startX,
                    j - startY, 0);

                bool walkable = tileManager.IsWalkable(truePos, hall.GetComponent<Tilemap>());
                //Debug.Log(i + ", " + j + ", " + Worldpos + ", " + Cell + ", " + walkable + ", " + hall.name);
                grid.nodes[i, j] = new Node(i, j, Worldpos, Cell, walkable, null);

                if (walkable)
                {
                    tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, tileManager.DebugSprite);
                }
                else
                {
                    tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, null);
                }
            }
        }
    }


    // ------------------------------
    // Initializes walkable nodes for all rooms except hallway
    // ------------------------------
    public void SetRoomGridNodes()
    {
        foreach (var room in tileManager.rooms)
        {
            Room roomScript = room.GetComponent<Room>();
            if(room.GetType().Equals(Room.RoomType.Hallway)) { continue; }
            int startX = Mathf.FloorToInt(room.transform.position.x);
            int startY = Mathf.FloorToInt(room.transform.position.y);

            for (int i = startX; i < (roomScript.roomWidth + startX); i++)
            {
                for (int j = startY; j < (roomScript.roomHeight + startY); j++)
                {

                    Vector3Int Cell = new Vector3Int(i, j, 0);
                    Vector3 Worldpos = tileManager.grid.CellToWorld(Cell);
                    Vector3Int truePos = new Vector3Int(i - startX,
                        j - startY, 0);

                    bool walkable = tileManager.IsWalkable(truePos, room.GetComponent<Tilemap>());   
                    //Debug.Log("Setting Node at: " + i + ", " + j + " Walkable: " + walkable);
                    //Debug.Log(i+", "+ j+", "+ Worldpos+", "+ Cell+", "+ walkable + ", " + room.name );
                    if(tileManager.CheckhallwayWakable(new Vector3Int(i - Mathf.FloorToInt(tileManager.hallway.transform.position.x), j - Mathf.FloorToInt(tileManager.hallway.transform.position.y), 0)))
                    {
                        //Debug.Log("Hallwaywalkable triggered");
                        continue;
                    }

                    grid.nodes[i, j] = new Node(i, j, Worldpos, Cell, walkable, null);

                    if (walkable)
                    {
                        tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, tileManager.DebugSprite);
                    }
                    else
                    {
                        tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, null);
                    }

                }
            }
            //debugNode();
        }
    }


    // ------------------------------
    // ExtraStuff from RangerD for Degubbing purposes
    // ------------------------------
    #region //(RangerD, 2025)
    void DebugNodes()
    {
        for (int i = 0; i < tileManager.MapWidth; i++)
        {
            for (int j = 0; j < tileManager.MapHeight; j++)
            {
                Vector3Int Cell = new Vector3Int(i, j, 0);
                Vector3 Wordpos = tileManager.grid.CellToWorld(Cell);

                bool walkable = tileManager.IsWalkable(Cell);
                //Debug.Log(i+", "+ j+", "+ Wordpos+", "+ Cell+", "+ walkable);
                grid.nodes[i, j] = new Node(i, j, Wordpos, Cell, walkable, null);

                if (walkable)
                {
                    tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, tileManager.DebugSprite);
                }
                else
                {
                    tileManager.DebugTileMap.SetTile(grid.nodes[i, j].Cell, null);
                }
            }
        }
        //debugNode();
    }

    void debugNode()
    {
        int count = 0;
        foreach (var node in grid.nodes)
        {
            count++;
            if (node == null) Debug.Log("null node"+count);
        }
    }

    private IEnumerator Debugwalkable()
    {
        
        //if (grid == null || grid.nodes == null) return;
        
        for (int i = 0; i < tileManager.MapWidth; i++)
        {
            for (int j = 0; j < tileManager.MapHeight; j++)
            {
                
                Node node = grid.nodes[i, j];
                

                if (node.IsWalkable) {
                    
                    tileManager.DebugTileMap.SetTile(node.Cell, tileManager.DebugSprite); 
                }

                
            }
        }
        yield return new WaitForSeconds(4f);
        tileManager.DebugTileMap.ClearAllTiles();
        StartCoroutine(Debugwalkable());
    }
    #endregion


    // ------------------------------
    // Main A* Pathfinding method finds path between two positions within a single grid
    // ------------------------------
    public List<Node> FindPath(Vector3 StartPos, Vector3 TargetPos) //(RangerD, 2025)
    {

        List<Node> path = new List<Node>();

        Node startNode = GetNodeFromWorldPos(StartPos);
        
        Node targetNode = GetNodeFromWorldPos(TargetPos);
        

        int IterationCount = 0;

        PriorityQueue<Node, float> openSet = new PriorityQueue <Node, float>();

        Dictionary<Vector3Int,float> pathCost = new Dictionary<Vector3Int,float>(); //tracks g score
        Dictionary<Vector3Int, float> estimatedtotalCost = new Dictionary<Vector3Int, float>(); // tracks f score
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();

        if (startNode == null)
        {
            Debug.Log($"{StartPos} returns null in grid2d");
            return path;
        }

        openSet.Enqueue(startNode, 0f);
        pathCost.Add(startNode.Cell, 0f);
        estimatedtotalCost.Add(startNode.Cell, GetDistance(startNode, targetNode));

        

        while (openSet.Count > 0)
        {
            
            Node curr = openSet.Dequeue();
            IterationCount++;
            if (curr.Cell.Equals(targetNode.Cell))
            { 
                path = ReconstructPath(cameFrom, curr.Cell);
                
                return path;
            }
            
            
            foreach (Node neighbour in grid.GetNeighbours(curr))
            {
                
                if(neighbour == null) {  continue; }
                if(neighbour.x<0 || neighbour.y < 0) {  continue; }
                if (!grid.GetNode(neighbour.x, neighbour.y).IsWalkable) { continue; }
                
                
                
                float newGcost = pathCost[curr.Cell] + GetCost(neighbour,curr);
                
                
                
                if (!pathCost.ContainsKey(neighbour.Cell))                   
                {
                    
                    pathCost.Add(neighbour.Cell, newGcost);
                    cameFrom.Add(neighbour.Cell, curr.Cell);
                    estimatedtotalCost[neighbour.Cell] = newGcost+ GetDistance(neighbour, targetNode);
                    openSet.Enqueue(neighbour, estimatedtotalCost[neighbour.Cell]);
                }
                else if( newGcost < pathCost[neighbour.Cell])
                {

                    pathCost[neighbour.Cell] = newGcost;
                    cameFrom[neighbour.Cell] = curr.Cell;
                    estimatedtotalCost[neighbour.Cell] = newGcost + GetDistance(neighbour, targetNode);
                    openSet.Enqueue(neighbour, estimatedtotalCost[neighbour.Cell]);
                }
            }
        }


        
        return path;
    }
    public bool IsPathPossible(Vector3 StartPos, Vector3 TargetPos)
    {
        List<Node> path = FindPath(StartPos, TargetPos);

        
        if (path == null || path.Count == 0)
        {
            return false;
        }

        return true;
    }


    // ------------------------------
    // Multi-room pathfinding: connects paths across rooms through doors. This is the new pathfinding method.
    // ------------------------------
    public List<Node> FindPathNew(Vector3 StartPos, Vector3 TargetPos)
    {
        List<Node> path = new List<Node>();

        Room StartRoom = tileManager.GetRoomThePosIsIn(StartPos);
        Room TargetRoom = tileManager.GetRoomThePosIsIn(TargetPos);

        if (StartRoom == TargetRoom)
        {
            return FindPath(StartPos,TargetPos);
        }


        List<Room> roomPath = tileManager.FindRoomPath(StartRoom, TargetRoom);

        List<GameObject> DoorPath = ConvertRoomPathToDoorPath(roomPath);
        //Debug.Log(DoorPath.Count);
        if(DoorPath.Count == 0) 
        {
            Debug.Log(roomPath.Count);
        }

        path.AddRange(FindPath(StartPos, DoorPath[0].transform.position));

        if (DoorPath.Count > 1)
        {
            for (int i = 0; i < DoorPath.Count - 1; i++)
            {
                Vector3 from = DoorPath[i].transform.position;
                Vector3 to = DoorPath[i + 1].transform.position;
                path.AddRange(FindPath(from, to));
            }
        }


        path.AddRange(FindPath(DoorPath[DoorPath.Count - 1].transform.position, TargetPos));

        return path;

    }


    // ------------------------------
    // Converts list of connected rooms into a sequence of connecting doors
    // ------------------------------
    List<GameObject> ConvertRoomPathToDoorPath(List<Room> roomPath)
    {
        List<GameObject> doorPath = new List<GameObject>();

        for (int i = 0; i < roomPath.Count - 1; i++)
        {
            Room current = roomPath[i];
            Room next = roomPath[i + 1];

            // Find the connecting door between the two rooms
            GameObject connectingDoor = tileManager.FindConnectingDoor(current, next);
            if (connectingDoor != null && !doorPath.Contains(connectingDoor))
                doorPath.Add(connectingDoor);
        }

        return doorPath;
    }


    // ------------------------------
    // Converts world position to corresponding grid node
    // ------------------------------
    public Node GetNodeFromWorldPos(Vector3 pos) //(RangerD, 2025)
    {
        Node node = null;
        if (tileManager.grid == null)
        {
           
        }
        Vector3Int posint = tileManager.grid.WorldToCell(pos);
        

        node = grid.GetNode(posint.x, posint.y);

        
        return node;
    }


    // ------------------------------
    // Reconstructs the final path by backtracking from the target node
    // ------------------------------
    private List<Node> ReconstructPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current) //(RangerD, 2025)
    {
        List<Node> path = new List<Node>();
        

        path.Add(grid.GetNode(current.x, current.y));
        
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            //grid.GetNode(current.x, current.y).isReserved = true;
            
            path.Add(grid.GetNode(current.x, current.y));
        }
        path.Reverse();
        path[0].isReserved = false;
        
        path.RemoveAt(0);
        
        return path;
    }

    // ------------------------------
    // Calculates heuristic distance between two nodes (diagonal movement supported)
    // ------------------------------
    private float GetDistance(Node a, Node b) //(RangerD, 2025)
    {
        int dstX = Mathf.Abs(a.Cell.x - b.Cell.x);
        int dstY = Mathf.Abs(a.Cell.y - b.Cell.y);

        if (dstX > dstY)
            return 1.4f * dstY + 1f * (dstX - dstY); // diagonal movement
        return 1.4f * dstX + 1f * (dstY - dstX);
    }

    // ------------------------------
    // Calculates movement cost between two nodes, adding penalty for reserved nodes or diagonal steps
    // ------------------------------
    float GetCost(Node node, Node current) //(RangerD, 2025)
    {
        float Cost = 1f;
        if(node.isReserved) {  Cost+= 5f; }
        //if (IsNeighbourDiagonal(current, node)) { Cost*= 1.5f; }
        Cost += GetWallDistancePenalty(node);
        return Cost;
    }

    // ------------------------------
    // Checks if two nodes are diagonal neighbours
    // ------------------------------
    bool IsNeighbourDiagonal(Node a, Node b) //(RangerD, 2025)
    {
        Vector2Int diff = ((Vector2Int)a.Cell - (Vector2Int)b.Cell);
        return diff.x!=0 && diff.y!=0;
    }

    float GetWallDistancePenalty(Node node)
    {
        int checkRadius = 1;
        float Multiplier = 1.5f;
        float penalty = 0f;

        for (int x = -checkRadius; x <= checkRadius; x++)
        {
            for (int y = -checkRadius; y <= checkRadius; y++)
            {
                if (x == 0 && y == 0) continue;
                int currx = node.x + x;
                int curry = node.y + y;
                if (currx < 0 || curry < 0 || currx >= tileManager.MapWidth || curry >= tileManager.MapHeight)
                    continue;
                
                Node neighbour = grid.GetNode(currx, curry);
                if (neighbour == null) continue;

                if (!neighbour.IsWalkable)
                {
                    float distance = Mathf.Sqrt(x * x + y * y);
                    penalty += Mathf.Max(0, (checkRadius - distance + 1)) * 0.5f;
                }
            }
        }

        return penalty*Multiplier;
    }


    // ------------------------------
    // Checks if a given world position is outside the map or unwalkable
    // ------------------------------
    public bool IsCordOuttaWorld(Vector3 pos)    //(RangerD, 2025)
    {
        Node node = GetNodeFromWorldPos(pos);
        if(node == null) return true;
        // Convert world position to cell position
        Vector3Int cell = node.Cell;
        

        // Check if the cell is outside map bounds
        if (cell.x < 0 || cell.y < 0 ||
            cell.x >= tileManager.MapWidth || cell.y >= tileManager.MapHeight)
        {
            return true; // outside world
        }

       
        if (node == null || !node.IsWalkable)
        {
            return true;
        }

        return false;
    }

    public void MarkNarrowNodes()
    {
        // Loop through every node in your grid
        for (int x = 0; x < tileManager.MapWidth; x++)
        {
            for (int y = 0; y < tileManager.MapHeight; y++)
            {
                Node node = grid.GetNode(x, y);
                if (node == null) continue;
                if (!node.IsWalkable) continue;

                // Check neighbors. If ANY neighbor is a wall, this is a "Narrow" node.
                // You can increase this range (e.g., check 2 tiles out) for earlier shrinking.
                bool wallNearby = false;
                foreach (Node neighbor in grid.GetNeighbours(node))
                {

                    if(neighbor == null) continue;
                    if (!neighbor.IsWalkable)
                    {
                        wallNearby = true;
                        break;
                    }
                }

                node.isNarrowPath = wallNearby;
            }
        }
    }

}

//(RangerD, 2025)
public class PriorityQueue<TElement, TPriority> where TPriority : IComparable<TPriority>
{
    private readonly SortedDictionary<TPriority, Queue<TElement>> _dictionary = new();

    public int Count { get; private set; }

    public void Enqueue(TElement element, TPriority priority)
    {
        if (!_dictionary.ContainsKey(priority))
            _dictionary[priority] = new Queue<TElement>();

        _dictionary[priority].Enqueue(element);
        Count++;
    }

    public TElement Dequeue()
    {
        if (Count == 0)
            throw new InvalidOperationException("The priority queue is empty.");

        var firstPair = _dictionary.First();
        var element = firstPair.Value.Dequeue();

        if (firstPair.Value.Count == 0)
            _dictionary.Remove(firstPair.Key);

        Count--;
        return element;
    }
}
//References

//Murugesan, V. 2025. RangerD. GitHub. https://github.com/VizalMurugesan/RangerD/tree/main/Assets/Scripts/Pathfinding
