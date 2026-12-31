using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RhinoArchdemonChaseState : RhinoArchdemonBaseState
{
    TileManager tileManager;
    Vector3 playerLocation;
    float chaseTimer;
    float maxChaseTime = 5f;
    float recal;
    float maxRecal = 4;
    bool moving;

    public override void EnterState(RhinoArchdemonStateManager rhino)
    {
        chaseTimer = 0f;
        Debug.Log("Entering Chase State");
        //playerLocation = rhino.playerAssumedLocation;
        rhino.currentSpeed = rhino.chaseSpeed;
        tileManager = GameObject.FindWithTag("Grid Manager").GetComponent<TileManager>();
    }

    public override void UpdateState(RhinoArchdemonStateManager rhino)
    {     
        if (Vector3.Distance(rhino.playerActualLocation, rhino.transform.position) > rhino.hearingRadius)
        {
            chaseTimer += Time.deltaTime;
            if (chaseTimer >= maxChaseTime || Vector3.Distance(rhino.transform.position, playerLocation) <= 1
                && Vector3.Distance(rhino.transform.position, rhino.playerActualLocation) > rhino.hearingRadius)
            {
                Debug.Log("Lost Player, Switching to Stalk State");
                rhino.sr.color = Color.yellow;
                rhino.SwitchState(rhino.StalkState);
            }
        }
        else
        {
            chaseTimer = 0f;
            if(playerLocation != (Vector3)rhino.playerActualLocation)
            {
                playerLocation = rhino.playerActualLocation;
                recal++;
                if(playerLocation != null && CheckPlayerPos(rhino.availableRooms)  && recal > maxRecal)
                {
                    rhino.SetPath(rhino.transform.position, playerLocation);
                    rhino.Move(true);
                    recal = 0;
                }
            }
                
            
            if (!moving)
            {
                rhino.Move(true);
                moving = true;
            }
        }       
    }

    bool CheckPlayerPos(GameObject[] rooms)
    {
        foreach (var room in rooms)
        {
            if (room == null) continue;
            Tilemap roomMap = room.GetComponent<Tilemap>();
            Vector3Int playerTilePos = roomMap.WorldToCell(playerLocation);
            if (tileManager.IsWalkable(playerTilePos, roomMap))
            {
                Debug.Assert(true, "Player position is walkable in room: " + room.name);
                return true;
            }
        }

        return false;
    }
}
