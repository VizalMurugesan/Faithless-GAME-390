using UnityEngine;

public class EdwardProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 20f;
    [HideInInspector] public Vector2 direction;
    Rigidbody2D rb; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 dir)
    {
        direction = dir.normalized;
        rb.linearVelocity = direction * speed;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.gameObject.CompareTag("Enemy"))
        {
            // Assume the player has a method to take damage
            collision.gameObject.GetComponent<HealthSystem>()?.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
    }
}
