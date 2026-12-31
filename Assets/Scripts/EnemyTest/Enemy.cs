using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif
using UnityEngine;
public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public Transform target;
    public float stopDistance = 0.1f;

    [Header("Leader")]
    public bool IsLeader = false;
    public Color leaderGizmoColor = Color.yellow;

    [Header("Stuff For Director")]
    public float PressureValue;
    public enum EnemyStateEnum { Chilling, RunningToSpawn, Chasing, Attacking, None, Flock }
    public EnemyStateEnum state = EnemyStateEnum.None;

    public Rigidbody2D rb;

    Coroutine move;
    

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        
        
    }

    

    

    /**void Update()
    {
        // If no target assigned, find the player
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
        }

        HandleMovement();
    }

    void FixedUpdate()
    {
        if (target != null)
        {
            Vector2 current = rb.position;
            Vector2 destination = target.position;
            Vector2 dir = destination - current;
            float dist = dir.magnitude;

            // Move toward target until within stop distance
            if (dist > stopDistance)
            {
                Vector2 move = dir.normalized * speed * Time.fixedDeltaTime;
                if (move.magnitude > dist) move = dir;
                rb.MovePosition(current + move);
            }
        }
    }

    void HandleMovement()
    {
        // Flip the sprite to face movement direction
        if (target != null)
        { 
            Vector3 diff = target.position - transform.position;
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && Mathf.Abs(diff.x) > 0.01f)
                sr.flipX = diff.x < 0f;
        }
    }

    public void SetLeader(bool isLeader)
    {
        IsLeader = isLeader;
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = IsLeader ? Color.red : Color.white;
        }
    }

    public void AcquireTarget(Transform newTarget)
    {
        target = newTarget;
    }
    **/
    // kill enemy
    public void Die()
    {
        /**Debug.Log($"{name} has been killed.");
        if (EnemyManager.Exists)
        {
            EnemyManager.Instance.OnEnemyDied(this);
        }
        else
        {
            AssignNewLeaderSimple();
        }

        Destroy(gameObject);
        **/
        gameObject.SetActive(false);

    }
    /**
    // Assign a new leader manually if no manager exists
    void AssignNewLeaderSimple()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Enemy best = null;
        float bestDist = float.MaxValue;

        foreach (var go in enemies)
        {
            if (go == null || go == this.gameObject) continue;
            Enemy e = go.GetComponent<Enemy>();
            if (e == null) continue;

            float d = (e.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = e;
            }
        }

        if (best != null)
        {
            best.SetLeader(true);
            Debug.Log($"New leader (simple search): {best.name}");
        }
    }

    void OnDrawGizmos()
    {
        if (IsLeader)
        {
            Gizmos.color = leaderGizmoColor;
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
    }
    **/
    public void ChasePlayer(Team team)
    {
        //Debug.Log("ChasingPlayer");
        Vector3 targetPos = team.GetMidpoint();
        Vector3 startPos = gameObject.transform.position;
        if (HellModeInfo.Instance.pathFinder == null) { Debug.Log("pathfinder null"); }
        List<Node> path = HellModeInfo.Instance.pathFinder.FindPath(startPos, targetPos);
        if (move != null) { StopCoroutine(move); }
        if(path== null) return;
        move = StartCoroutine(Move(path));
    }

    public IEnumerator Move(List<Node> path, float speed = 3f)
    {
        foreach (Node node in path)
        {
            Vector2 start = rb.position;
            Vector2 end = node.WorldPos;
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * speed;
                rb.MovePosition(Vector2.Lerp(start, end, t));
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }


}
