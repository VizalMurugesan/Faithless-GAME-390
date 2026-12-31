using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyParent : MonoBehaviour
{
    public GameObject targetPlayer;
    public float invMovementSpeed;
    public int nodesToIgnore = 1;
    public List<Node> CurrentPath;
    public Node CurrentNode;
    public Coroutine moveCoroutine = null;
    public bool isAggroed = false;
    public Rigidbody2D rb;
    public Horde horde;
    public float detectionRange;
    public float PressureValue;
    public float maxAttackCooldown = 5f;
    public float attackCooldown;
    public Coroutine AttackCooldownCoroutine;
    public bool canAttack = true;
    protected string rank;
    public bool IsBeingKnockedBack;

    [SerializeField] protected EnemyAnim enemyAnim;

    private void Awake()
    {
        enemyAnim = GetComponent<EnemyAnim>();
    }

    public virtual void TakeDecision()
    {
        Debug.Log($"taking decision");
    }
    public virtual IEnumerator AttackCooldown()
    {
        canAttack = false;
        while (attackCooldown > 0f)
        {
            attackCooldown -= Time.deltaTime;
            yield return null;
        }

        if (enemyAnim != null)
            enemyAnim.SetAttacking(false);
        attackCooldown = 0f;
        canAttack = true;
        AttackCooldownCoroutine = null;
    }

    public void MoveTowardPlayer()
    {
        // Debug.Log($"{gameObject.name} movingTowardPlayer");
        if (targetPlayer == null)
        {
            targetPlayer = GetNearestPlayer();
        }
        rb.linearVelocity = Vector3.zero;

        List<Node> path = HellModeInfo.Instance.pathFinder.FindPath(transform.position, targetPlayer.transform.position);

        if (path != null)
        {
            //Debug.Log(path.Count);
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }
            if (!gameObject.activeInHierarchy) { StopAllCoroutines(); }
            CurrentPath = path;
            moveCoroutine = StartCoroutine(Move(nodesToIgnore));
        }
    }

    public IEnumerator Move(int NodesToIgnore)
    {

        CurrentNode = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos(transform.position);
        #region
        int nodesToRemove = Mathf.Min(CurrentPath.Count, NodesToIgnore);
        for (int i = 0; i < nodesToRemove; i++)
        {
            CurrentPath.RemoveAt(CurrentPath.Count - 1);
        }
        #endregion
        foreach (var node in CurrentPath)
        {
            if (!gameObject.activeInHierarchy) { StopAllCoroutines(); }
            yield return MoveToIndividualPos(node.WorldPos);
            CurrentNode = node;
        }
        moveCoroutine = null;
        //manager.idleState = EnemyManager.IdleState.PeakIdle;
    }

    IEnumerator MoveToIndividualPos(Vector3 targetPos)
    {
        float t = 0f;
        Vector3 initialPos = transform.position;
        float speed = invMovementSpeed * Vector2.Distance(initialPos, targetPos);
        while (t < speed)
        {
            transform.position = Vector2.Lerp(initialPos, targetPos, t / speed);
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;
    }

    public void MoveToWorldPosition(Vector3 targetWorldPos)
    {
        if (!gameObject.activeInHierarchy) return;

        List<Node> path = HellModeInfo.Instance.pathFinder.FindPath(transform.position, targetWorldPos);

        if (path != null && path.Count > 0)
        {
            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
            }

            CurrentPath = path;
            moveCoroutine = StartCoroutine(Move(1));
        }
    }

    public GameObject GetNearestPlayer()
    {
        GameObject nearestPlayer = null;
        float minDistanceSqr = Mathf.Infinity;
        Vector3 currentPos = transform.position;
        GameObject[] foundPlayers = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject player in foundPlayers)
        {

            if (player == null || !player.gameObject.activeInHierarchy) continue;


            Vector3 directionToTarget = player.transform.position - currentPos;
            float dSqrToTarget = directionToTarget.sqrMagnitude;


            if (dSqrToTarget < minDistanceSqr)
            {
                minDistanceSqr = dSqrToTarget;
                nearestPlayer = player.gameObject;
            }
        }

        return nearestPlayer;
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        // Draw spheres at path nodes
        if (CurrentPath != null && CurrentPath.Count > 0)
        {
            foreach (Node node in CurrentPath)
            {
                Gizmos.DrawSphere(HellModeInfo.Instance.pathFinder.tileManager.grid.CellToWorld(node.Cell), 0.2f);
            }

            // Draw lines between nodes
            Gizmos.color = Color.yellow;
            for (int i = 0; i < CurrentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(CurrentPath[i].WorldPos, CurrentPath[i + 1].WorldPos);
            }
        }

    }

    

}

