using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DamageRing : MonoBehaviour
{
    [Header("Ring Settings")]
    [SerializeField] private float ringDuration = 30f;
    [SerializeField] private float ringRadius = 2f;
    
    [Header("Damage Settings")]
    [SerializeField] private float damagePerSecond = 3f;
    [SerializeField] private float damageInterval = 1f;
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Visual")]
    [SerializeField] private Color ringColor = new Color(1f, 0f, 0f, 0.5f);
    
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D triggerCollider;
    private HashSet<GameObject> playersInRing = new HashSet<GameObject>();
    private float damageTimer = 0f;

    LichEnemy lich;

    public void Initialize(LichEnemy lichParent)
    {
        lich = lichParent;
    }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        
        spriteRenderer.color = ringColor;
        spriteRenderer.sortingOrder = -1;
        
        triggerCollider = GetComponent<CircleCollider2D>();
        if (triggerCollider == null)
        {
            triggerCollider = gameObject.AddComponent<CircleCollider2D>();
        }
        triggerCollider.isTrigger = true;
        
        transform.localScale = Vector3.one * ringRadius * 2f;
        
        triggerCollider.radius = ringRadius / transform.localScale.x;
    }
    
    void Start()
    {
        Debug.Log($"Damage Ring created at {transform.position}");
        
        StartCoroutine(RingDurationTimer());
    }
    
    void Update()
    {
        if (playersInRing.Count > 0)
        {
            damageTimer += Time.deltaTime;
            
            if (damageTimer >= damageInterval)
            {
                DamagePlayersInRing();
                damageTimer = 0f;
            }
        }

        if(lich == null) return;
        if (!lich.isActiveAndEnabled)
        {
            Destroy(gameObject);
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            playersInRing.Add(other.gameObject);
            Debug.Log($"{other.gameObject.name} entered Damage Ring");
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            playersInRing.Remove(other.gameObject);
            Debug.Log($"{other.gameObject.name} left Damage Ring");
        }
    }
    
    private void DamagePlayersInRing()
    {
        List<GameObject> playersToRemove = new List<GameObject>();
        
        foreach (GameObject player in playersInRing)
        {
            if (player == null)
            {
                playersToRemove.Add(player);
                continue;
            }
            
            HealthSystem playerHealth = player.GetComponent<HealthSystem>();
            if (playerHealth != null && !playerHealth.IsDead)
            {
                float damageThisTick = damagePerSecond * damageInterval;
                playerHealth.TakeDamage(damageThisTick);
                Debug.Log($"Damage Ring dealt {damageThisTick} damage to {player.name}");
            }
            else
            {
                playersToRemove.Add(player);
            }
        }
        
        foreach (GameObject player in playersToRemove)
        {
            playersInRing.Remove(player);
        }
    }
    
    private IEnumerator RingDurationTimer()
    {
        yield return new WaitForSeconds(ringDuration);
        
        Debug.Log("Damage Ring duration expired");
        Destroy(gameObject);
    }
    
    void OnDestroy()
    {
        playersInRing.Clear();
    }
    
    //Visual debug
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, ringRadius);
    }
}

