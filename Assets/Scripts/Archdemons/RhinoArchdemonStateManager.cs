using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Burst.CompilerServices;

public class RhinoArchdemonStateManager : MonoBehaviour
{
    //FOR TESTING PURPOSES ONLY - REMOVE LATER
    public SpriteRenderer sr;

    // Current state of the Rhino Archdemon
    RhinoArchdemonBaseState currentState;
    // Instances of each state
    public RhinoArchdemonLurkState LurkState = new RhinoArchdemonLurkState();
    public RhinoArchdemonStalkState StalkState = new RhinoArchdemonStalkState();
    public RhinoArchdemonChaseState ChaseState = new RhinoArchdemonChaseState();
    public RhinoArchdemonRetreatState RetreatState = new RhinoArchdemonRetreatState();

    // Player Tracking Variables
    public GameObject player;
    [HideInInspector] public Vector2 playerAssumedLocation;
    [HideInInspector] public Vector2 playerActualLocation;
    

    //Movement Variables
    public Rigidbody2D rb;
    public PathFinder p_Find;
    [HideInInspector] public List<Node> currentPath;
     public Vector3 targetNode;
    [HideInInspector] public float currentSpeed;


    //Attack Variables
    [Header("Attack Stats")]
    [SerializeField]float attackRange = 1.5f;
    float attackCooldown = 0;
    [SerializeField] float maxAttackCooldown = 2f;
    [SerializeField]bool canAttack = true;
    [SerializeField]int attackDamage = 60;

    // Room Checking Variables
    public GameObject[] availableRooms = new GameObject[6];
    [SerializeField]float fearFactor;
    float maxFearFactor = 100f;

    [Header("Sensitivity")]
    [SerializeField] float pinpointMeter;
    float pMeterIncreaseRate = 3f;
    float pMeterSensitiveIncreaceRate = 10f;
    [SerializeField] float stalkThreshold = 20f;
    [SerializeField] float chaseThreshhold = 40f;

    [Header("Detection Stats")]
    public float hearingRadius = 20f;
    public float sensitiveHearingRadius = 10f;

    [Header("Lurk Stats")]
    public float lurkSpeed;

    [Header("Stalk Stats")]
    public float stalkSpeed;

    [Header("Chase Stats")]
    public float chaseSpeed;

    [Header("Retreat Stats")]
    public float retreatSpeed;
    public bool Stunned;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        availableRooms = GameObject.FindGameObjectsWithTag("Room");
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        currentState = LurkState;
        player = GameObject.FindGameObjectWithTag("Player");
        p_Find = GameObject.FindWithTag("Grid Manager").GetComponent<PathFinder>();
        currentState.EnterState(this);

        CodexEntry codexEntry = GetComponent<CodexEntry>();
        if (codexEntry != null && CodexManager.Instance != null)
            CodexManager.Instance.UnlockEntry(codexEntry.codexID);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(currentState == RetreatState)
        {
            fearFactor = 0;
        }
        else if(currentState == LurkState)
        {
            fearFactor -= 1f * Time.fixedDeltaTime;
            if (fearFactor < 0)
            {
                fearFactor = 50;
                LurkState.GetSpecificRoom(FindClosestRoomToPlayer(), this);
            }
        }
        else if(currentState == StalkState)
        {
            fearFactor += 10f * Time.fixedDeltaTime;
            if (fearFactor > maxFearFactor)
            {
                fearFactor = maxFearFactor;
                SwitchState(LurkState);
            }
        }

        if(!player.GetComponent<PlayerMovement>().hiding)
            playerActualLocation = player.transform.position;

        //Pinpoint Meter Logic
        if (player.GetComponent<PlayerMovement>().moving || !player.GetComponent<PlayerMovement>().hiding)
        {
            if (Vector3.Distance(this.transform.position, playerActualLocation) <= sensitiveHearingRadius)
            {
                pinpointMeter += pMeterSensitiveIncreaceRate * Time.fixedDeltaTime;
               
            }
            else if (Vector3.Distance(this.transform.position, playerActualLocation) <= hearingRadius)
            {
                pinpointMeter += pMeterIncreaseRate * Time.fixedDeltaTime;
                
            }
        }     
        else
        {
            pinpointMeter -= pMeterIncreaseRate * Time.fixedDeltaTime;
        }

        if(pinpointMeter >= stalkThreshold)
        {
            playerAssumedLocation = playerActualLocation;

            if (currentState != ChaseState && currentState != RetreatState)
            {
                if (currentState != StalkState)
                {
                    SwitchState(StalkState);
                    sr.color = Color.yellow; //FOR TESTING PURPOSES ONLY - REMOVE LATER
                }
            }
        }

        if(pinpointMeter > chaseThreshhold)
        {
            pinpointMeter = chaseThreshhold;
            if (currentState != ChaseState && currentState != RetreatState)
            {
                SwitchState(ChaseState);
                sr.color = Color.red; //FOR TESTING PURPOSES ONLY - REMOVE LATER
            }
        }
        else if (pinpointMeter < 0)
        {
            pinpointMeter = 0;
        }

        //Hearing Radius Logic
        if (currentState == StalkState || currentState == ChaseState)
        {
            if (player.GetComponent<PlayerMovement>().safe)
            {
                pinpointMeter = 0;
                fearFactor = 50;
                SwitchState(LurkState);
            }

            sensitiveHearingRadius = hearingRadius;
            Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, attackRange, LayerMask.GetMask("Player"));
            foreach (var player in hitPlayers)
            {
                attackCooldown += Time.fixedDeltaTime;
                if (attackCooldown >= maxAttackCooldown)
                {
                    canAttack = true;
                    attackCooldown = 0;
                }
                else
                {
                    canAttack = false;
                }

                if (canAttack)
                {
                    if (player.gameObject.CompareTag("Player"))
                    {
                        player.gameObject.GetComponent<HealthSystem>().TakeDamage(attackDamage);
                    }
                }
            }
        }
        else
        {
            sensitiveHearingRadius = hearingRadius / 2;
        }
            currentState.UpdateState(this);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Door"))
        {
            Debug.Log("Collided with Locked Door");
            Door doorScript = collision.gameObject.gameObject.GetComponent<Door>();

            if (doorScript.locked)
            {
                if (currentState != LurkState)
                {
                    doorScript.DemonInteract();
                }
                else
                {
                    StartCoroutine(UnlockDoor(doorScript));

                }
            }
            else
            {
                if (!doorScript.isOpen)
                {
                    doorScript.DemonInteract();
                }
            }
        }
        else if (collision.gameObject.CompareTag("Bell"))
        {
            currentState = RetreatState;
            currentState.EnterState(this);
        }
        
        if(collision.gameObject.CompareTag("Gem Door"))
        {
            LurkState.GetSpecificRoom(availableRooms[2], this);
        }
    }

    IEnumerator UnlockDoor(Door d)
    {
        yield return new WaitForSeconds(5);
        d.DemonInteract();
    }

    public void SwitchState(RhinoArchdemonBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    public void HitTest(InputAction.CallbackContext context)
    {
        sr.color = Color.blue; //FOR TESTING PURPOSES ONLY - REMOVE LATER
        SwitchState(RetreatState);
    }

    public void SetPath(Vector3 start, Vector3 target)
    {
       currentPath = p_Find.FindPath(start, target);
       //Debug.Log("Current Pos: " + start + ", Target Pos: " + target + ", Path Set, Length: " + currentPath.Count);
    }

    public void Move(bool move)
    {
        StopAllCoroutines();
        if (move && currentPath != null && currentPath.Count > 1)
        {
            StartCoroutine(FollowPath(currentPath));
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    IEnumerator FollowPath(List<Node> path)
    {
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 targetNode = path[i].WorldPos;

            while (Vector3.Distance(transform.position, targetNode) > .5f)
            {
                Vector3 direction = (targetNode - transform.position).normalized;
                rb.linearVelocity = direction * currentSpeed * Time.fixedDeltaTime;
                yield return null; // Wait for next frame
            }
        }

        rb.linearVelocity = Vector2.zero;
    }

    GameObject FindClosestRoomToPlayer()
    {
        GameObject targetedRoom;
        targetedRoom = availableRooms[0];
        foreach (GameObject room in availableRooms)
        {
            if (Vector3.Distance(room.transform.position, player.transform.position) < Vector3.Distance(targetedRoom.transform.position, player.transform.position))
            {
                targetedRoom = room;
            }
        }

        return targetedRoom;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, sensitiveHearingRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.cyan;
        if (currentPath != null)
        {
            foreach (var node in currentPath)
            {
                Gizmos.DrawCube(node.WorldPos, Vector3.one * .5f);
            }
        }
    }
}
