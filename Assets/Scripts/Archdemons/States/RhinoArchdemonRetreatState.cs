using UnityEngine;

public class RhinoArchdemonRetreatState : RhinoArchdemonBaseState
{
    GameObject targetedRoom;
    GameObject[] availableRooms = new GameObject[6];
    Vector2 rhinoPos;
    float retreatTimer;
    float maxRetreatTime = 10f;

    bool moving;
    public override void EnterState(RhinoArchdemonStateManager rhino)
    {
        availableRooms = rhino.availableRooms;
        FindFurthestRoom();
        Debug.Log("Entering Retreat State");
        rhino.currentSpeed = rhino.retreatSpeed;
    }

    public override void UpdateState(RhinoArchdemonStateManager rhino)
    {
        rhinoPos = rhino.transform.position;
        if (Vector3.Distance(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter()) >= 1)
        {
            if(!moving)
            {
                rhino.SetPath(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter());
                rhino.Move(true);
                moving = true;
            }
        }
        else
        {
            moving = false;
            rhino.Move(false);
            retreatTimer += Time.fixedDeltaTime;
            if (retreatTimer >= maxRetreatTime)
            {
                Debug.Log("Finished Retreating, Switching to Lurk State");
                rhino.sr.color = Color.white;
                rhino.SwitchState(rhino.LurkState);
            }
        }
    }

    void FindFurthestRoom()
    {
        float furthestDistance = 0f;
        foreach (GameObject room in availableRooms)
        {
            float distanceToRoom = Vector2.Distance(room.GetComponent<Room>().GetRoomCenter(), rhinoPos);
            if (distanceToRoom > furthestDistance)
            {
                furthestDistance = distanceToRoom;
                targetedRoom = room;
            }
        }
        Debug.Log("Furthest Room Found: " + targetedRoom.name);
    }
}
