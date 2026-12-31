using System.Collections;
using UnityEngine;

public class ArchdemonAnim : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float attackAnimDuration = 0.5f;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void TriggerAttack(int attackIndex = 0)
    {
        if (animator == null) return;
        StartCoroutine(HandleAttackAnim(attackIndex));
    }

    private IEnumerator HandleAttackAnim(int attackIndex)
    {
        animator.SetInteger("AttackIndex", attackIndex);
        animator.SetBool("Attacking", true);
        yield return new WaitForSeconds(attackAnimDuration);
        animator.SetBool("Attacking", false);
    }
}
