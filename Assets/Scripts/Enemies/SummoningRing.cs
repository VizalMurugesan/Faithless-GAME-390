using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SummoningRing : MonoBehaviour
{
    [Header("Ring Settings")]
    [SerializeField] private float ringDuration = 30f;
    [SerializeField] private float ringRadius = 2f;
    
    [Header("Enemy Spawning")]
    [SerializeField] private GameObject wraithPrefab;
    [SerializeField] private GameObject phantomPrefab;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxSpawns = 5;
    Horde horde;
    //public EnemyManager enemyManager {  get; private set; }
    
    [Header("Visual")]
    [SerializeField] private Color ringColor = new Color(0.5f, 0f, 1f, 0.5f);
    
    private SpriteRenderer spriteRenderer;
    private CircleCollider2D triggerCollider;
    private int currentSpawnCount = 0;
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
        Debug.Log($"Summoning Ring created at {transform.position}");
        
        StartCoroutine(SpawnEnemies());
        
        StartCoroutine(RingDurationTimer());
    }

    private void Update()
    {
        if (lich == null) return;

        if (!lich.isActiveAndEnabled)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator SpawnEnemies()
    {
        while (currentSpawnCount < maxSpawns)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            if (this == null) yield break;
            
            SpawnEnemy();
            currentSpawnCount++;
        }
        
        Debug.Log($"Summoning Ring reached max spawns ({maxSpawns})");
    }
    
    //Chooses randomly between wraith and phantom
    private void SpawnEnemy()
    {
        GameObject enemyPrefab = Random.Range(0, 2) == 0 ? wraithPrefab : phantomPrefab;
        
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy prefab not assigned to Summoning Ring!");
            return;
        }
        
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 spawnOffset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ringRadius;
        Vector2 spawnPosition = (Vector2)transform.position + spawnOffset;
        
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        Debug.Log($"{enemy.transform.position}");

        if(horde == null)
        {
            Debug.Log("horde is null");
        }
        else if(enemy.GetComponent<EnemyParent>() == null)
        {
            Debug.Log("enemy parent is null");
        }
        List<EnemyParent> newHordeEnemies = new List<EnemyParent> { enemy.GetComponent<EnemyParent>() };

        Horde newHorde = new Horde(
            newHordeEnemies,
            Director.Instance.CohesiveStrength,
            Director.Instance.SeperationStrength,
            Director.Instance.SeperationRadius,
            null
        );
        Director.Instance.Hordes.Add(newHorde);

        Debug.Log($"Summoning Ring spawned {enemy.name} at {spawnPosition}");
    }
    
    private IEnumerator RingDurationTimer()
    {
        yield return new WaitForSeconds(ringDuration);
        
        Debug.Log("Summoning Ring duration expired");
        Destroy(gameObject);
    }

    public void  SetHorde(Horde horde)
    {
        this.horde = horde;
        Debug.Log($"horde set for {gameObject.name}");
    }
    
    //Visual debug
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.5f, 0f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, ringRadius);
    }
}

