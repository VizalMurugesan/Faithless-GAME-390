using UnityEngine;

public class EnemyAnim : MonoBehaviour
{
    [SerializeField] Animator animator;
    Vector3 lastPosition;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (animator == null)
            return;

        Vector3 currentPosition = transform.position;
        Vector3 delta = currentPosition - lastPosition;
        int dir = 0; // 0 = Idle

        if (delta.sqrMagnitude > 0.01f)
        {
            dir = delta.x > 0 ? 1 : 2; // 1 = Right, 2 = Left

            if (Mathf.Abs(delta.x) < Mathf.Abs(delta.y))
            {
                dir = delta.y > 0 ? 3 : 4; // 3 = Up, 4 = Down
            }
        }

        animator.SetInteger("Dir", dir);
        lastPosition = currentPosition;
    }

    public void SetAttacking(bool atk)
    {
        if (animator != null)
            animator.SetBool("Attacking", atk);
    }
}

