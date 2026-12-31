using UnityEngine;
using System;

public class RhinoArchdemonStalkState : RhinoArchdemonBaseState
{
    Vector2 playerLocation;
    GameObject targetedRoom;
    GameObject[] availableRooms = new GameObject[6];
    GameObject[] closestRooms = new GameObject[3];
    GameObject[] hidingPlacesToCheck = new GameObject[3];

    bool searching;
    bool tracking;
    int checkIndex;
    int nextRoomIndex;
    Vector2 currentHidingPlace;
    float searchTimer;
    float maxSearchTime = 3f;
    bool moving;    

    public override void EnterState(RhinoArchdemonStateManager rhino)
    {
        Debug.Log("Entering Stalk State");
        availableRooms = rhino.availableRooms;
        rhino.currentSpeed = rhino.stalkSpeed;
        nextRoomIndex = 0;
        searching = false;
        tracking = true;
        searchTimer = 0;
        checkIndex = 0;
    }

    public override void UpdateState(RhinoArchdemonStateManager rhino)
    {
        playerLocation = rhino.playerAssumedLocation;
        if (!searching)
        {
            if (tracking)
            {
                if (Vector2.Distance(rhino.currentPath[rhino.currentPath.Count - 1].WorldPos, (Vector2)rhino.transform.position) >= 2)
                {
                    if(!moving)
                    {
                        rhino.SetPath(rhino.transform.position, playerLocation);
                        rhino.Move(true);
                        moving = true;
                    }
                }
                else
                {
                    moving = false;
                    rhino.Move(false);
                    if (searchTimer < maxSearchTime)
                    {
                        searchTimer += Time.fixedDeltaTime;
                        Debug.Log(searchTimer);
                    }
                    else
                    {
                        Debug.Log("Reached Player's Last Known Location, Searching for Hiding Places");
                        FindClosestRooms(rhino);
                        GetHidingPlaces();
                        currentHidingPlace = hidingPlacesToCheck[checkIndex].GetComponent<HidingPlace>().GetPathingPoint();
                        tracking = false;
                    }
                }
            }
            else
            {
                if (!moving)
                {
                    rhino.SetPath(rhino.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter());
                    rhino.Move(true);
                    moving = true;
                }

                if (Vector3.Distance(rhino.rb.transform.position, targetedRoom.GetComponent<Room>().GetRoomCenter()) <= 5)
                {
                   // Debug.Log("Reached Targeted Room, Searching for Hiding Places");
                    GetHidingPlaces();
                    currentHidingPlace = hidingPlacesToCheck[checkIndex].GetComponent<HidingPlace>().GetPathingPoint();
                    searchTimer = 0;
                    moving = false;
                    searching = true;
                }
            }
        }
        else
        {
             // Move to Hiding Places            
            if (Vector3.Distance(rhino.rb.transform.position, currentHidingPlace) >= 1)
            {
                if(!moving)
                {
                   // Debug.Log("Moving to Hiding Place at: " + currentHidingPlace);
                    rhino.SetPath(rhino.transform.position, currentHidingPlace);
                    rhino.Move(true);
                    moving = true;
                }
            }
            else
            {
                moving = false;
                rhino.Move(false);
               // Debug.Log("Reached Hiding Place, Checking for Player");
                Search();
                Debug.Log(nextRoomIndex);
                if(nextRoomIndex >= closestRooms.Length)
                {
                    //Debug.Log("No More Rooms to Check, Return to Lurk");
                    rhino.SwitchState(rhino.LurkState);
                    rhino.sr.color = Color.white;
                }
            }
        }

    }

    void FindClosestRooms(RhinoArchdemonStateManager rhino)
    {
        for (int i = 0; i < closestRooms.Length; i++)
        {
            closestRooms[i] = availableRooms[0];
            foreach (GameObject room in availableRooms)
            {
                if(Vector3.Distance(room.transform.position, rhino.transform.position) < Vector3.Distance(closestRooms[i].transform.position, rhino.transform.position))
                {
                    if(room == closestRooms[0] || room == closestRooms[1])
                    {
                        continue;                      
                    }
                    else
                    {
                        closestRooms[i] = room;
                       // Debug.Log("Closest Room " + i + ": " + closestRooms[i].name);
                    }
                    
                }
            }
        }

        targetedRoom = closestRooms[0];
    }

    void GetHidingPlaces()
    {        
        for (int i = 0; i < hidingPlacesToCheck.Length; i++)
        {
            hidingPlacesToCheck[i] = targetedRoom.GetComponent<Room>().hidingPlaces[UnityEngine.Random.Range(0, targetedRoom.GetComponent<Room>().hidingPlaces.Count)];
            if (i>0 && hidingPlacesToCheck[i] == hidingPlacesToCheck[i - 1])
            {
                i--;
            }
        }
       // Debug.Log("Hiding Places to Check: " + hidingPlacesToCheck[0].name + ", " + hidingPlacesToCheck[1].name + ", " + hidingPlacesToCheck[2].name);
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
               // Debug.Log("No Player Found, Moving to Next Hiding Place");
                checkIndex++;
                currentHidingPlace = hidingPlacesToCheck[checkIndex].GetComponent<HidingPlace>().GetPathingPoint();
                searchTimer = 0;
            }
            else
            {
                checkIndex = 0;
                nextRoomIndex++;
                if(nextRoomIndex < closestRooms.Length)
                {
                    targetedRoom = closestRooms[nextRoomIndex];
                }                
                searchTimer = 0;
                searching = false;
            }
        }
    }
}
