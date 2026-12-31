using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TouchOfDeathArtifact : ArtifactBase
{
    private static Dictionary<GameObject, List<TouchOfDeathArtifact>> playerStacks = new Dictionary<GameObject, List<TouchOfDeathArtifact>>();
    private static Dictionary<GameObject, Coroutine> playerTimers = new Dictionary<GameObject, Coroutine>();
    private static Dictionary<GameObject, MonoBehaviour> playerCoroutineRunners = new Dictionary<GameObject, MonoBehaviour>();
    private static Dictionary<GameObject, List<EnemyGlowData>> playerSelectedEnemies = new Dictionary<GameObject, List<EnemyGlowData>>();
    
    [Header("Touch of Death Settings")]
    [SerializeField] private float baseKillInterval = 30f;
    [SerializeField] private float cooldownReductionPerStack = 2f;
    [SerializeField] private float selectionWarningTime = 2f;
    [SerializeField] private float detectionRadius = 20f;
    [SerializeField] private int maxStacks = 5;
    
    [Header("Visual Effects")]
    [SerializeField] private Color deathGlowColor = Color.red;
    [SerializeField] private GameObject deathVFXPrefab;
    [SerializeField] private float vfxDuration = 1f;
    [SerializeField] private float glowPulseSpeed = 3f;
    
    [Header("Layers")]
    [SerializeField] private LayerMask enemyLayer;
    
    private class EnemyGlowData
    {
        public GameObject enemy;
        public SpriteRenderer spriteRenderer;
        public Color originalColor;
    }
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Touch of Death";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "Every 30s kills a random nearby enemy. Stacks up to 5x, each stack kills +1 enemy and reduces cooldown by 2s.";
        }
        
        if (enemyLayer == 0)
        {
            enemyLayer = LayerMask.GetMask("Enemy");
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        if (!playerStacks.ContainsKey(player))
        {
            playerStacks[player] = new List<TouchOfDeathArtifact>();
        }
        
        if (!playerSelectedEnemies.ContainsKey(player))
        {
            playerSelectedEnemies[player] = new List<EnemyGlowData>();
        }
        
        if (!playerCoroutineRunners.ContainsKey(player))
        {
            MonoBehaviour runner = player.GetComponent<MonoBehaviour>();
            if (runner != null)
            {
                playerCoroutineRunners[player] = runner;
            }
        }
        
        if (playerStacks[player].Count >= maxStacks)
        {
            Debug.Log($"[Touch of Death] {player.name} already has max stacks ({maxStacks})!");
            return;
        }
        
        playerStacks[player].Add(this);
        int stackCount = playerStacks[player].Count;
        
        Debug.Log($"[Touch of Death] Applied to {player.name}. Stack count: {stackCount}/{maxStacks}");
        
        RestartTimer(player);
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (!playerStacks.ContainsKey(player)) return;
        
        ClearSelectedEnemies(player);
        
        playerStacks[player].Remove(this);
        int stackCount = playerStacks[player].Count;
        
        Debug.Log($"[Touch of Death] Removed from {player.name}. Stack count: {stackCount}/{maxStacks}");
        
        if (stackCount == 0)
        {
            StopTimer(player);
            playerStacks.Remove(player);
            playerSelectedEnemies.Remove(player);
            playerCoroutineRunners.Remove(player);
        }
        else
        {
            RestartTimer(player);
        }
    }
    
    private void RestartTimer(GameObject player)
    {
        StopTimer(player);
        
        if (playerStacks.ContainsKey(player) && playerStacks[player].Count > 0)
        {
            if (playerCoroutineRunners.ContainsKey(player) && playerCoroutineRunners[player] != null)
            {
                TouchOfDeathArtifact firstArtifact = playerStacks[player][0];
                MonoBehaviour runner = playerCoroutineRunners[player];
                Coroutine timer = runner.StartCoroutine(firstArtifact.DeathTimerCoroutine(player));
                playerTimers[player] = timer;
            }
        }
    }
    
    private void StopTimer(GameObject player)
    {
        if (playerTimers.ContainsKey(player) && playerTimers[player] != null)
        {
            if (playerCoroutineRunners.ContainsKey(player) && playerCoroutineRunners[player] != null)
            {
                playerCoroutineRunners[player].StopCoroutine(playerTimers[player]);
            }
            playerTimers.Remove(player);
        }
    }
    
    private IEnumerator DeathTimerCoroutine(GameObject player)
    {
        while (true)
        {
            if (!playerStacks.ContainsKey(player) || playerStacks[player].Count == 0)
                yield break;
            
            int stackCount = playerStacks[player].Count;
            float killInterval = baseKillInterval - (cooldownReductionPerStack * (stackCount - 1));
            float waitBeforeSelection = killInterval - selectionWarningTime;
            
            Debug.Log($"[Touch of Death] Timer started. Interval: {killInterval}s, Enemies to kill: {stackCount}");
            
            yield return new WaitForSeconds(waitBeforeSelection);
            
            if (!playerStacks.ContainsKey(player) || playerStacks[player].Count == 0)
                yield break;
            
            stackCount = playerStacks[player].Count;
            SelectEnemiesForDeath(player, stackCount);
            
            Debug.Log($"[Touch of Death] Selection phase started. Glowing for {selectionWarningTime}s...");
            
            float glowTime = 0f;
            while (glowTime < selectionWarningTime)
            {
                UpdateGlowEffect(player, glowTime);
                glowTime += Time.deltaTime;
                yield return null;
            }
            
            if (!playerStacks.ContainsKey(player) || playerStacks[player].Count == 0)
            {
                ClearSelectedEnemies(player);
                yield break;
            }
            
            ExecuteSelectedEnemies(player);
        }
    }
    
    private void SelectEnemiesForDeath(GameObject player, int count)
    {
        ClearSelectedEnemies(player);
        
        if (!playerSelectedEnemies.ContainsKey(player))
        {
            playerSelectedEnemies[player] = new List<EnemyGlowData>();
        }
        
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(player.transform.position, detectionRadius, enemyLayer);
        
        Debug.Log($"[Touch of Death] Found {enemiesInRange.Length} colliders in range {detectionRadius}");
        
        List<GameObject> validEnemies = new List<GameObject>();
        foreach (var col in enemiesInRange)
        {
            HealthSystem health = col.GetComponent<HealthSystem>();
            if (health != null && !health.IsDead)
            {
                validEnemies.Add(col.gameObject);
            }
        }
        
        Debug.Log($"[Touch of Death] Found {validEnemies.Count} valid enemies to select from");
        
        int enemiesToSelect = Mathf.Min(count, validEnemies.Count);
        
        for (int i = 0; i < enemiesToSelect; i++)
        {
            int randomIndex = Random.Range(0, validEnemies.Count);
            GameObject enemy = validEnemies[randomIndex];
            validEnemies.RemoveAt(randomIndex);
            
            SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
            if (sr == null) sr = enemy.GetComponentInChildren<SpriteRenderer>();
            
            if (sr != null)
            {
                EnemyGlowData data = new EnemyGlowData
                {
                    enemy = enemy,
                    spriteRenderer = sr,
                    originalColor = sr.color
                };
                playerSelectedEnemies[player].Add(data);
                
                Debug.Log($"[Touch of Death] Selected {enemy.name} for death!");
            }
        }
    }
    
    private void UpdateGlowEffect(GameObject player, float time)
    {
        if (!playerSelectedEnemies.ContainsKey(player)) return;
        
        var selectedEnemies = playerSelectedEnemies[player];
        float pulse = (Mathf.Sin(time * glowPulseSpeed * Mathf.PI * 2) + 1f) / 2f;
        
        for (int i = selectedEnemies.Count - 1; i >= 0; i--)
        {
            var data = selectedEnemies[i];
            if (data.enemy == null || data.spriteRenderer == null)
            {
                selectedEnemies.RemoveAt(i);
                continue;
            }
            
            data.spriteRenderer.color = Color.Lerp(data.originalColor, deathGlowColor, pulse);
        }
    }
    
    private void ExecuteSelectedEnemies(GameObject player)
    {
        if (!playerSelectedEnemies.ContainsKey(player)) return;
        
        var selectedEnemies = playerSelectedEnemies[player];
        
        foreach (var data in selectedEnemies)
        {
            if (data.enemy == null) continue;
            
            HealthSystem health = data.enemy.GetComponent<HealthSystem>();
            if (health != null && !health.IsDead)
            {
                Vector3 deathPosition = data.enemy.transform.position;
                
                if (data.spriteRenderer != null)
                {
                    data.spriteRenderer.color = data.originalColor;
                }
                
                health.TakeDamage(99999f, player);
                
                Debug.Log($"[Touch of Death] Executed {data.enemy.name}!");
                
                SpawnDeathVFX(deathPosition);
            }
        }
        
        selectedEnemies.Clear();
    }
    
    private void SpawnDeathVFX(Vector3 position)
    {
        if (deathVFXPrefab != null)
        {
            GameObject vfx = Instantiate(deathVFXPrefab, position, Quaternion.identity);
            ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            Destroy(vfx, vfxDuration);
        }
    }
    
    private void ClearSelectedEnemies(GameObject player)
    {
        if (!playerSelectedEnemies.ContainsKey(player)) return;
        
        var selectedEnemies = playerSelectedEnemies[player];
        foreach (var data in selectedEnemies)
        {
            if (data.spriteRenderer != null && data.enemy != null)
            {
                data.spriteRenderer.color = data.originalColor;
            }
        }
        selectedEnemies.Clear();
    }
    
    protected override void OnDestroy()
    {
        if (currentPlayer != null && playerStacks.ContainsKey(currentPlayer))
        {
            ClearSelectedEnemies(currentPlayer);
            playerStacks[currentPlayer].Remove(this);
            
            if (playerStacks[currentPlayer].Count == 0)
            {
                StopTimer(currentPlayer);
                playerStacks.Remove(currentPlayer);
                playerSelectedEnemies.Remove(currentPlayer);
                playerCoroutineRunners.Remove(currentPlayer);
            }
        }
        
        base.OnDestroy();
    }
    
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || currentPlayer == null) return;
        
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawWireSphere(currentPlayer.transform.position, detectionRadius);
    }
    
    public static int GetStackCount(GameObject player)
    {
        if (playerStacks.ContainsKey(player))
        {
            return playerStacks[player].Count;
        }
        return 0;
    }
}

