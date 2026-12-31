using UnityEngine;

public class UnnerveringDollArtifact : ArtifactBase
{
    [Header("Unnerving Doll Settings")]
    [SerializeField] private float petrifyChance = 0.33f;
    [SerializeField] private float petrifyDuration = 3f;
    [SerializeField] private float jumpscareChance = 0.1f;
    [SerializeField] private Sprite dollScreamSprite;
    
    private AttackBase playerAttack;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Unnerving Doll";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have a {petrifyChance * 100}% chance to petrify enemies.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit += OnEnemyHit;
            Debug.Log($"[Unnerving Doll] Applied to {player.name}. Enemies may be petrified on hit!");
        }
        else
        {
            Debug.LogWarning($"[Unnerving Doll] Player {player.name} has no AttackBase component!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
            Debug.Log($"[Unnerving Doll] Removed from {player.name}.");
        }
        
        playerAttack = null;
    }
    
    private void OnEnemyHit(GameObject enemy)
    {
        if (enemy == null) return;
        
        //Roll for petrify chance
        float roll = Random.value;
        if (roll <= petrifyChance)
        {
            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.ApplyPetrify(petrifyDuration);
                Debug.Log($"[Unnerving Doll] Petrified {enemy.name} for {petrifyDuration}s!");
                
                //Roll for jumpscare
                float jumpscareRoll = Random.value;
                if (jumpscareRoll <= jumpscareChance)
                {
                    TriggerJumpscare();
                }
            }
        }
    }
    
    private void TriggerJumpscare()
    {
        Debug.Log("[Unnerving Doll] THE DOLL SCREAMS!");
        
        if (dollScreamSprite != null)
        {
            JumpscareManager.Instance.ShowJumpscare(dollScreamSprite);
        }
        else
        {
            
            if (sprite != null)
            {
                JumpscareManager.Instance.ShowJumpscare(sprite);
            }
            else
            {
                Debug.LogWarning("[Unnerving Doll] No jumpscare sprite set!");
            }
        }
    }
    
    //Public methods to configure the artifact at runtime
    public void SetPetrifyChance(float chance)
    {
        petrifyChance = Mathf.Clamp01(chance);
    }
    
    public void SetPetrifyDuration(float duration)
    {
        petrifyDuration = Mathf.Max(0f, duration);
    }
    
    public void SetJumpscareChance(float chance)
    {
        jumpscareChance = Mathf.Clamp01(chance);
    }
    
    public void SetDollScreamSprite(Sprite screamSprite)
    {
        dollScreamSprite = screamSprite;
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (playerAttack != null)
        {
            playerAttack.OnEnemyHit -= OnEnemyHit;
        }
    }
}

