using UnityEngine;

public class ChainedSpiritHuntingGhost : MonoBehaviour
{
    public GameObject targetPlayer;
    public float moveSpeed;
    public Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(targetPlayer != null)
            rb.linearVelocity = (targetPlayer.transform.position - transform.position).normalized * moveSpeed;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject == targetPlayer)
        {
            targetPlayer.GetComponent<HealthSystem>().TakeDamage(50);
        }
    }
}
