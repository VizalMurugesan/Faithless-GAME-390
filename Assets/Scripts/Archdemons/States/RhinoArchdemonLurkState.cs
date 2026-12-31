using System.Collections;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class RhinoArchdemonLurkState : RhinoArchdemonBaseState
{
    GameObject targetedRoom;
    GameObject[] availableRooms = new GameObject[6];
    GameObject[] hidingPlacesToCheck = new GameObject[3];

    bool searching;
    int checkIndex;
    Vector2 currentHidingPlace;
    float searchTimer;
    float maxSearchTime = 3f;

    bool moving;

    public override void EnterState(RhinoArchdemonStateManager rhino)
    {
        rhino.currentSpeed = rhino.lurkSpeed;
        Debug.Log("Entering Lurk State");
        availableRooms = rhino.availableRooms;
        targetedRoom = availableRooms[Random.Range(0, availableRooms.Length)];
        Debug.Log("Targeted Room: " + targetedRoom.name);
        searchTimer = 0;
        moving = false;
        searching = false;
    }

    public override void UpdateState(RhinoArchdemonStateManager rhino)
    {
        if (!searching)
        {            
            if (Vector3.Distance(rhino.rb.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter()) <= 5)
            {
                Debug.Log("Reached Targeted Room, Searching for Hiding Places");
                GetHidingPlaces();
                currentHidingPlace = hidingPlacesToCheck[checkIndex].GetComponent<HidingPlace>().GetPathingPoint();
                Debug.Log("Moving to Hiding Place: " + currentHidingPlace.normalized);
                moving = false;
                searching = true;
            }
            else if (Vector3.Distance(rhino.rb.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter()) > 5)
            {
                if (!moving)
                {
                    rhino.SetPath(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter());
                    rhino.Move(true);
                    moving = true;
                }
            }
        }
        else
        {
            // Move to Hiding Places            
            if (Vector3.Distance(rhino.rb.transform.position, currentHidingPlace) >= 2.5f)
            {
                if (!moving)
                {
                    rhino.SetPath(rhino.transform.position, currentHidingPlace);
                    rhino.Move(true);
                    moving = true;
                }
            }
            else
            {
                rhino.Move(false);
                moving = false;
                //Debug.Log("Reached Hiding Place, Checking for Player");
                Search();
            }
        }
    }

    //Function to choose 3 random hiding places from the targeted room to search
    void GetHidingPlaces()
    {
        for (int i = 0; i < hidingPlacesToCheck.Length; i++)
        {
            if(targetedRoom.GetComponent<Room>().hidingPlaces.Count == 0)
            {
                //Debug.Log("No Hiding Places in Room, Choosing New Room");
                GetRoom();
                return;
            }
            hidingPlacesToCheck[i] = targetedRoom.GetComponent<Room>().hidingPlaces[Random.Range(0, targetedRoom.GetComponent<Room>().hidingPlaces.Count)];
            if (i > 0 && hidingPlacesToCheck[i] == hidingPlacesToCheck[i - 1])
            {
                i--;
            }
        }
        //Debug.Log("Hiding Places to Check: " + hidingPlacesToCheck[0].name + ", " + hidingPlacesToCheck[1].name + ", " + hidingPlacesToCheck[2].name);
    }

    //Function to choose a new room to lurk in

    public void GetSpecificRoom(GameObject room, RhinoArchdemonStateManager rhino)
    {
        targetedRoom = room;
        rhino.SetPath(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter());
        rhino.Move(true);
        searching = false;
        moving = true;
    }
    public void GetRoom(RhinoArchdemonStateManager rhino)
    {
        GameObject room = availableRooms[Random.Range(0, availableRooms.Length)];
        if (room.name != targetedRoom.name)
        {
            targetedRoom = room;
           // Debug.Log("No Player Found, Moving to New Room: " + targetedRoom.name);
        }
        else
        {
            GetRoom();
        }

        rhino.SetPath(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter());
        rhino.Move(true);
        moving = true;
    }

    public void GetRoom()
    {
        GameObject room = availableRooms[Random.Range(0, availableRooms.Length)];
        if(room.name != targetedRoom.name)
        {
            targetedRoom = room;
           // Debug.Log("No Player Found, Moving to New Room: " + targetedRoom.name);
        }
        else
        {
            GetRoom();
        }
    }

    void Search()
    {
        if (searchTimer < maxSearchTime)
        {
            searchTimer += Time.fixedDeltaTime;
        }
        else
        {
            if (checkIndex < hidingPlacesToCheck.Length - 1)
            {
                //Debug.Log("No Player Found, Moving to Next Hiding Place");
                checkIndex++;
                currentHidingPlace = hidingPlacesToCheck[checkIndex].GetComponent<HidingPlace>().GetPathingPoint();
                searchTimer = 0;
            }
            else
            {
                checkIndex = 0;
                GetRoom();
                searchTimer = 0;
                searching = false;
            }
        }
    }
}
