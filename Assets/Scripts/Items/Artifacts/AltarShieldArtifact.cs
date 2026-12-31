using UnityEngine;

public class AltarShieldArtifact : ArtifactBase
{
    [Header("Candle Settings")]
    [SerializeField] private GameObject candlePrefab;
    [SerializeField] private int candleCount = 2;
    [SerializeField] private float orbitRadius = 2f;
    [SerializeField] private float orbitSpeed = 120f;
    
    [Header("Damage Settings")]
    [SerializeField] private float damage = 2f;
    
    [Header("Visual")]
    [SerializeField] private Color candleColor = new Color(1f, 0.8f, 0.3f, 1f);
    
    private GameObject[] spawnedCandles;
    private OrbitingCandleController[] candleControllers;

    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Altar Shield";
        }
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = "Spawns orbiting candles that deal damage on contact.";
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        SpawnCandles(player);
    }

    protected override void RemoveEffect(GameObject player)
    {
        DespawnCandles();
    }

    private void SpawnCandles(GameObject player)
    {
        DespawnCandles();
        
        spawnedCandles = new GameObject[candleCount];
        candleControllers = new OrbitingCandleController[candleCount];
        
        float angleStep = 360f / candleCount;
        
        for (int i = 0; i < candleCount; i++)
        {
            float startAngle = i * angleStep;
            
            GameObject candle;
            if (candlePrefab != null)
            {
                candle = Instantiate(candlePrefab, player.transform.position, Quaternion.identity);
            }
            else
            {
                candle = new GameObject($"OrbitingCandle_{i}");
                candle.transform.position = player.transform.position;
            }
            
            OrbitingCandleController controller = candle.GetComponent<OrbitingCandleController>();
            if (controller == null)
            {
                controller = candle.AddComponent<OrbitingCandleController>();
            }
            
            controller.Initialize(
                player.transform,
                startAngle,
                orbitRadius,
                orbitSpeed,
                damage,
                candleColor
            );
            
            spawnedCandles[i] = candle;
            candleControllers[i] = controller;
        }
    }

    private void DespawnCandles()
    {
        if (candleControllers != null)
        {
            foreach (var controller in candleControllers)
            {
                if (controller != null)
                {
                    controller.Despawn();
                }
            }
        }
        
        if (spawnedCandles != null)
        {
            foreach (var candle in spawnedCandles)
            {
                if (candle != null)
                {
                    Destroy(candle);
                }
            }
        }
        
        spawnedCandles = null;
        candleControllers = null;
    }

    protected override void OnDestroy()
    {
        DespawnCandles();
        base.OnDestroy();
    }
}


