using UnityEngine;

/// <summary>
/// TEMPORARY TEST SCRIPT - Remove when inventory system is implemented
/// Automatically picks up miracles when player walks over them
/// </summary>
public class MiracleTestPickup : MonoBehaviour
{
    [Header("Test Settings")]
    [SerializeField] private KeyCode activateKey = KeyCode.Q; // Press Q to activate miracle
    [SerializeField] private KeyCode dropKey = KeyCode.E; // Press E to drop miracle
    [SerializeField] private float pickupRadius = 1f; // Detection radius
    [SerializeField] private float dropDistance = 2f; // How far to drop miracle
    
    // Currently held miracle
    private DivineBulwarkMiracle heldMiracle = null;
    private float pickupCooldown = 0f;
    private DivineBulwarkMiracle lastDroppedMiracle = null;
    
    void Awake()
    {
        // Verify player has required components
        Collider2D col = GetComponent<Collider2D>();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        
        if (col == null)
        {
            Debug.LogWarning("[TEST] Player needs a Collider2D for trigger detection! Adding one...");
            CircleCollider2D newCol = gameObject.AddComponent<CircleCollider2D>();
            newCol.radius = 0.5f;
        }
        
        if (rb == null)
        {
            Debug.LogWarning("[TEST] Player needs a Rigidbody2D for trigger detection! Adding one...");
            Rigidbody2D newRb = gameObject.AddComponent<Rigidbody2D>();
            newRb.bodyType = RigidbodyType2D.Dynamic;
            newRb.gravityScale = 0;
            newRb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if we collided with a miracle
        DivineBulwarkMiracle miracle = other.GetComponent<DivineBulwarkMiracle>();
        
        if (miracle != null && heldMiracle == null && pickupCooldown <= 0)
        {
            // Don't pick up the one we just dropped
            if (miracle == lastDroppedMiracle)
            {
                return;
            }
            
            // Pick it up
            miracle.PickUp(gameObject);
            heldMiracle = miracle;
            lastDroppedMiracle = null; // Clear the dropped reference
            Debug.Log($"[TEST] Picked up {miracle.GetName()}. Press {activateKey} to activate, {dropKey} to drop.");
        }
    }
    
    void Update()
    {
        // Update pickup cooldown
        if (pickupCooldown > 0)
        {
            pickupCooldown -= Time.deltaTime;
            if (pickupCooldown <= 0)
            {
                // Cooldown expired, allow picking up the dropped miracle again
                lastDroppedMiracle = null;
            }
        }
        
        // Manual pickup detection (fallback if triggers don't work)
        if (heldMiracle == null && pickupCooldown <= 0)
        {
            Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, pickupRadius);
            foreach (var col in nearby)
            {
                DivineBulwarkMiracle miracle = col.GetComponent<DivineBulwarkMiracle>();
                if (miracle != null && miracle != lastDroppedMiracle)
                {
                    miracle.PickUp(gameObject);
                    heldMiracle = miracle;
                    lastDroppedMiracle = null; // Clear the dropped reference
                    Debug.Log($"[TEST] Picked up {miracle.GetName()}. Press {activateKey} to activate, {dropKey} to drop.");
                    break;
                }
            }
        }
        
        if (heldMiracle == null) return;
        
        // Activate miracle
        if (Input.GetKeyDown(activateKey))
        {
            if (heldMiracle.CanActivate())
            {
                heldMiracle.Activate(gameObject);
                Debug.Log($"[TEST] Activated {heldMiracle.GetName()}!");
            }
            else
            {
                Debug.Log($"[TEST] Cannot activate: {heldMiracle.GetBlockReason()}");
            }
        }
        
        // Drop miracle
        if (Input.GetKeyDown(dropKey))
        {
            // Drop with offset so it doesn't instantly pick up again
            Vector2 dropPosition = (Vector2)transform.position + (Vector2)transform.up * dropDistance;
            heldMiracle.Drop(dropPosition);
            Debug.Log($"[TEST] Dropped {heldMiracle.GetName()}");
            
            lastDroppedMiracle = heldMiracle; // Remember what we dropped
            heldMiracle = null;
            pickupCooldown = 1f; // 1 second cooldown before can pickup again
        }
        
        // Debug info (only show every 60 frames to avoid spam)
        if (heldMiracle != null && Time.frameCount % 60 == 0)
        {
            if (heldMiracle.IsActive())
            {
                Debug.Log($"[TEST] Shield Active - Hits: {heldMiracle.GetRemainingHits()}");
            }
            else if (heldMiracle.IsOnCooldown())
            {
                Debug.Log($"[TEST] Shield On Cooldown - {heldMiracle.GetRemainingCooldown():F1}s remaining");
            }
        }
    }
}

