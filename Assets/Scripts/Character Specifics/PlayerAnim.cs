using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnim : MonoBehaviour
{
    private PlayerMovement playerMovement;
    [SerializeField] private Animator animator;
    [SerializeField] float attackAnimDuration = 0.5f;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (playerMovement == null || animator == null)
            return;

        Vector2 movement = playerMovement.movement;
        int dir = 0; // 0 = Idle

        if (movement.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                dir = movement.x > 0 ? 1 : 2; // 1 = Right, 2 = Left
            }
            else
            {
                dir = movement.y > 0 ? 3 : 4; // 3 = Up, 4 = Down
            }
        }

        animator.SetInteger("Dir", dir);
    }

    public void TriggerAttacking()
    {
        StartCoroutine(HandleAttackAnim());
    }

    IEnumerator HandleAttackAnim()
    {
        animator.SetBool("Attacking", true);
        yield return new WaitForSeconds(attackAnimDuration);
        animator.SetBool("Attacking", false);
    }
}
