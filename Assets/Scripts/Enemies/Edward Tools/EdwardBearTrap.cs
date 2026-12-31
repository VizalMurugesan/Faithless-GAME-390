using UnityEngine;

public class EdwardBearTrap : MonoBehaviour
{
    [SerializeField] private float damage = 30f;
    [SerializeField] private float trapDuration = 5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Assume the player has a method to take damage
            collision.gameObject.GetComponent<HealthSystem>()?.TakeDamage(damage);
            collision.gameObject.GetComponent<PlayerMovement>()?.ActivateFreeze(trapDuration);
            // Optionally, you can add logic to immobilize the player for trapDuration
            Destroy(gameObject, trapDuration);
        }
    }
}
