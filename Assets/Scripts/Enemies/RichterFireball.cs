using UnityEngine;

public class RichterFireball : MonoBehaviour
{
    [SerializeField] float damage = 30f;
    [SerializeField] float speed = 1.0f;
     Vector2 dir = Vector2.zero;
    Rigidbody2D rb;

    [Header("Spawning Stats")]
    [SerializeField] bool spawner;
    [SerializeField] RichterFireball fireball;
    [SerializeField] int numToSpawn;

    public void Initialize(Vector2 trajectory)
    {
        rb = GetComponent<Rigidbody2D>();
        dir = trajectory;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(dir != Vector2.zero)
            rb.linearVelocity = dir * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Wall"))
        {
            if (spawner)
                SpawnChildren();

            if(collision.gameObject.CompareTag("Player"))
            {
                HealthSystem playerHealth = collision.gameObject.GetComponent<HealthSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }

            Destroy(gameObject);
        }      
    }

    void SpawnChildren()
    {
        float angleStep = 360f / 8;
        float angle = 0f;
        for (int i = 0; i < 8; i++)
        {
            float projectileDirXPosition = transform.position.x + Mathf.Sin((angle * Mathf.PI) / 180);
            float projectileDirYPosition = transform.position.y + Mathf.Cos((angle * Mathf.PI) / 180);
            Vector3 projectileVector = new Vector3(projectileDirXPosition, projectileDirYPosition, 0);
            Vector3 projectileMoveDirection = (projectileVector - transform.position).normalized;
            RichterFireball tmpObj = Instantiate(fireball, transform.position, Quaternion.identity);
            tmpObj.Initialize(projectileVector);
            angle += angleStep;
        }
    }
}
