using UnityEngine;

public class LanternRestorationItem : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private float pickupRadius = 1f;
    
    [Header("Visual")]
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.3f;
    
    private Vector3 startPosition;
    private CircleCollider2D pickupCollider;
    
    void Awake()
    {
        pickupCollider = GetComponent<CircleCollider2D>();
        if (pickupCollider == null)
        {
            pickupCollider = gameObject.AddComponent<CircleCollider2D>();
        }
        
        pickupCollider.isTrigger = true;
        pickupCollider.radius = pickupRadius;
    }
    
    void Start()
    {
        startPosition = transform.position;
    }
    
    //Make item bob up and down
    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            PickUpItem(other.gameObject);
        }
    }
    
    private void PickUpItem(GameObject player)
    {
        LanternBehaviour lantern = player.GetComponentInChildren<LanternBehaviour>();
        
        if (lantern != null)
        {
            if (lantern.IsStolen)
            {
                lantern.ReturnLantern();
                Debug.Log($"{player.name} recovered their stolen lantern!");
                
                Destroy(gameObject);
            }
            else
            {
                Debug.Log($"{player.name} picked up Lantern Restoration Item, but lantern wasn't stolen!");
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning($"{player.name} has no lantern to restore!");
        }
    }
    
    //Debug
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}


