using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Tilemaps;


public class Room : MonoBehaviour
{
    public List<GameObject> hidingPlaces = new List<GameObject>();
    
    public int roomWidth;
    public int roomHeight;
    Tilemap tilemap;

    List<Room> Neighbours;
    public List<GameObject> Doors;
    Dictionary<GameObject, GameObject> DoorToNeighbourMapping;
    public enum RoomType { Room, Hallway, SafeZone}
    public RoomType roomType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        Neighbours = new List<Room> ();
        DoorToNeighbourMapping = new Dictionary<GameObject, GameObject>();
        

       
    }

    private void Start()
    {
        FindNeighbours(HellModeInfo.Instance.pathFinder.tileManager.rooms);
    }

    public bool ContainsPosition(Vector3 worldPos)
    {
        if (tilemap == null) return false;

        // Convert the world position to the tilemap�s local cell coordinates
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);

        // Check if that cell is inside the tilemap�s bounds AND actually has a tile
        return tilemap.HasTile(cellPos);
    }

    public List<Room> GetNeighbours()
    {
        return Neighbours;
    }

    public void FindNeighbours(List<GameObject> allRooms)
    {
        // Ensure the dictionary is initialized
        if (DoorToNeighbourMapping == null)
            DoorToNeighbourMapping = new Dictionary<GameObject, GameObject>();

        if (Neighbours == null)
            Neighbours = new List<Room>();

        foreach (var otherGO in allRooms)
        {
            if (otherGO == this.gameObject) continue;

            Room otherRoom = otherGO.GetComponent<Room>();
            if (otherRoom == null || otherRoom.tilemap == null) continue;

            bool areNeighbours = false;
            //Debug.Log($"{this.name} is considering {otherGO.name} as neighbour");

            foreach (var door in Doors)
            {
                if (door == null) continue;

                //Debug.Log($"{this.name} checking door {door.name}");
                if (otherRoom.Doors.Contains(door))
                {
                    //Debug.Log($"door {door.name} connects {this.name} and {otherGO.name}");
                    areNeighbours = true;

                    if (!DoorToNeighbourMapping.ContainsKey(door))
                        DoorToNeighbourMapping.Add(door, otherRoom.gameObject);
                }
            }

            if (areNeighbours && !Neighbours.Contains(otherRoom))
            {
                Neighbours.Add(otherRoom);
                //Debug.Log($"{this.name} is neighbours to {otherGO.name}");
            }
        }

        if (Neighbours.Count == 0)
        {
            //Debug.Log($"{name} has no neighbours found.");
        }
    }


    public int GetConnectedDoorCount(Room other)
    {
        int count = 0;
        foreach (GameObject door in Doors)
        {
            if (door != null && other.Doors.Contains(door))
                count++;
        }
        //Debug.Log("Hehehe : "+ this.name+" "+other.name + " "+count);
        return count;
    }

    public Vector2 GetRoomCenter()
    {
        return new Vector2(transform.position.x + roomWidth/2, transform.position.y + roomHeight/2);
    }
}
