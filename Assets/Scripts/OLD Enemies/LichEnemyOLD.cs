using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LichEnemyOLD : MonoBehaviour
{
    [Header("Detection & Movement")]
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float moveSpeed = 0.8f;
    [SerializeField] private LayerMask playerLayer;
    
    [Header("Ring Summoning")]
    [SerializeField] private GameObject summoningRingPrefab;
    [SerializeField] private GameObject damageRingPrefab;
    [SerializeField] private float ringSummonCooldown = 15f;
    [SerializeField] private float ringSpawnDistance = 5f;
    [SerializeField] private float minDistanceBetweenRings = 4f;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugGizmos = true;
    
    //State
    private enum LichState
    {
        Idle,
        Chasing,
        Summoning
    }
    
    private LichState currentState = LichState.Idle;
    private GameObject targetPlayer;
    private Rigidbody2D rb;
    private HealthSystem healthSystem;
    private bool canSummonRing = true;
    private List<GameObject> activeRings = new List<GameObject>();
    private bool isBeingKnockedBack = false;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        
        if (rb == null)
        {
            Debug.LogError($"{gameObject.name}: Lich needs a Rigidbody2D!");
        }
        
        if (healthSystem == null)
        {
            Debug.LogError($"{gameObject.name}: Lich needs a HealthSystem!");
        }
    }
    
    void Start()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.AddListener(OnDeath);
        }
    }
    
    void Update()
    {
        if (healthSystem != null && healthSystem.IsDead) return;
        
        switch (currentState)
        {
            case LichState.Idle:
                HandleIdleState();
                break;
            case LichState.Chasing:
                HandleChasingState();
                break;
            case LichState.Summoning:
                break;
        }
    }
    
    void FixedUpdate()
    {
        if (currentState == LichState.Chasing && targetPlayer != null && !isBeingKnockedBack)
        {
            MoveTowardPlayer();
        }
    }
    
    private void HandleIdleState()
    {
        Collider2D[] detectedPlayers = Physics2D.OverlapCircleAll(transform.position, detectionRange, playerLayer);
        
        if (detectedPlayers.Length > 0)
        {
            targetPlayer = detectedPlayers[0].gameObject;
            currentState = LichState.Chasing;
            Debug.Log($"{gameObject.name} detected {targetPlayer.name}!");
        }
    }
    
    private void HandleChasingState()
    {
        if (targetPlayer == null)
        {
            currentState = LichState.Idle;
            return;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.transform.position);
        
        if (distanceToPlayer > detectionRange * 2f)
        {
            targetPlayer = null;
            currentState = LichState.Idle;
            rb.linearVelocity = Vector2.zero;
            Debug.Log($"{gameObject.name} lost track of player.");
            return;
        }
        
        if (canSummonRing)
        {
            StartCoroutine(SummonRing());
        }
    }
    
    private void MoveTowardPlayer()
    {
        if (targetPlayer == null) return;
        
        Vector2 direction = (targetPlayer.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }
    
    private IEnumerator SummonRing()
    {
        currentState = LichState.Summoning;
        canSummonRing = false;
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        //Choose random ring type
        GameObject ringPrefab = Random.Range(0, 2) == 0 ? summoningRingPrefab : damageRingPrefab;
        string ringType = ringPrefab == summoningRingPrefab ? "Summoning" : "Damage";
        
        if (ringPrefab == null)
        {
            Debug.LogWarning($"{gameObject.name}: Ring prefab not assigned!");
            currentState = LichState.Chasing;
            yield break;
        }
        
        Vector2 spawnPosition = FindValidRingPosition();
        
        GameObject ring = Instantiate(ringPrefab, spawnPosition, Quaternion.identity);
        activeRings.Add(ring);
        
        Debug.Log($"{gameObject.name} summoned {ringType} Ring at {spawnPosition}!");
        
        currentState = LichState.Chasing;

        yield return new WaitForSeconds(ringSummonCooldown);
        canSummonRing = true;
    }
    
    private Vector2 FindValidRingPosition()
    {
        int maxAttempts = 10;
        int attempts = 0;
        
        while (attempts < maxAttempts)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 potentialPosition = (Vector2)transform.position + direction * ringSpawnDistance;
            
            //Check if position is far enough from existing rings
            bool validPosition = true;
            foreach (GameObject ring in activeRings)
            {
                if (ring != null)
                {
                    float distance = Vector2.Distance(potentialPosition, ring.transform.position);
                    if (distance < minDistanceBetweenRings)
                    {
                        validPosition = false;
                        break;
                    }
                }
            }
            
            if (validPosition)
            {
                return potentialPosition;
            }
            
            attempts++;
        }
        
        //If no position is found, we spawn at a random angle
        float fallbackAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 fallbackDirection = new Vector2(Mathf.Cos(fallbackAngle), Mathf.Sin(fallbackAngle));
        return (Vector2)transform.position + fallbackDirection * ringSpawnDistance;
    }
    
    private void OnDeath()
    {
        Debug.Log($"{gameObject.name} has been defeated!");
        
        foreach (GameObject ring in activeRings)
        {
            if (ring != null)
            {
                Destroy(ring);
                Debug.Log($"Destroyed ring: {ring.name}");
            }
        }
        activeRings.Clear();
        
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        StopAllCoroutines();
    }
    
    void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath.RemoveListener(OnDeath);
        }
    }
    
    void LateUpdate()
    {
        activeRings.RemoveAll(ring => ring == null);
    }
    
    //Called by external knockback effects
    public void OnKnockbackStart()
    {
        isBeingKnockedBack = true;
        
        if (currentState == LichState.Summoning)
        {
            StopCoroutine(nameof(SummonRing));
            currentState = LichState.Chasing;
        }
        
        Debug.Log($"{gameObject.name} is being knocked back!");
    }
    
    //Called when knockback ends
    public void OnKnockbackEnd()
    {
        isBeingKnockedBack = false;
        
        if (targetPlayer != null)
        {
            currentState = LichState.Chasing;
        }
        else
        {
            currentState = LichState.Idle;
        }
        
        Debug.Log($"{gameObject.name} knockback ended!");
    }
    
    //Editor debug visualization
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos) return;
        
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, ringSpawnDistance);
        
        if (targetPlayer != null && Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, targetPlayer.transform.position);
        }
        
        if (Application.isPlaying)
        {
            foreach (GameObject ring in activeRings)
            {
                if (ring != null)
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(transform.position, ring.transform.position);
                }
            }
        }
    }
}

