using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    Vector3 followPoint;
    float maxDistance = 12f;
    public bool mainCam = false;
    public int camID;
    public GameObject target;

    [SerializeField]List<GameObject> players = new List<GameObject>();

    CameraManager c_Man;
    Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = this.GetComponent<Camera>();
        c_Man = GameObject.Find("CameraManager").GetComponent<CameraManager>();
        SetPlayers();
    }

    // Update is called once per frame
    void Update()
    {
        //if (players.Count <= 0)
        //{
        //    SetPlayers();
        //}

        if (mainCam)
        {
            FollowGroup();
        }
        else
        {
            FollowSingle();
        }
    }

    void FollowGroup()
    {       
        Vector3 calVector = Vector3.zero;
        foreach(GameObject player in players)
        {
            calVector += player.transform.position;
        }
        calVector /= players.Count;

        followPoint = new Vector3(calVector.x, calVector.y, 0);

        cam.orthographicSize = Mathf.Clamp(7 + (FindAverageDistance() / 2), 5, maxDistance);
        followPoint.x = Mathf.Clamp(followPoint.x, (followPoint.x - maxDistance), (followPoint.x + maxDistance));
        followPoint.y = Mathf.Clamp(followPoint.y, (followPoint.y - (maxDistance/3)), (followPoint.y + (maxDistance/3)));

        transform.position = new Vector3(followPoint.x, followPoint.y, transform.position.z);
    }

    void FollowSingle()
    {
        if(cam.orthographicSize != 7)
            cam.orthographicSize = 7;
        transform.position = new Vector3(target.transform.position.x, target.transform.position.y, transform.position.z);
    }

    public void SetPlayers()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));  
    }

    float FindAverageDistance()
    {
        float result = 0;

        foreach(GameObject player in players)
        {
            if (player == players[0])
                continue;
            else
            {
                result += Vector2.Distance(players[0].transform.position, player.transform.position);
            }
        }

        return Mathf.Abs(result /= players.Count - 1);
    }
}
