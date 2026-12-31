using UnityEngine;
using System.Collections;

public class UnstableCrystalArtifact : ArtifactBase
{
    [Header("Unstable Crystal Settings")]
    [SerializeField] private float incomingDamageMultiplier = 0.5f;
    [SerializeField] private float speedBoost = 1f;
    [SerializeField] private float damageBoost = 0.5f;
    [SerializeField] private float buffDuration = 5f;
    
    private GameObject playerObject;
    private HealthSystem playerHealth;
    private PlayerMovement playerMovement;
    private AttackBase playerAttack;
    
    private bool buffsActive = false;
    private Coroutine buffCoroutine;
    
    private float previousHealth = 0f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Unstable Crystal";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"+{incomingDamageMultiplier * 100}% incoming damage. On taking damage: +{speedBoost * 100}% speed, +{damageBoost * 100}% damage.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        playerObject = player;
        playerHealth = player.GetComponent<HealthSystem>();
        playerMovement = player.GetComponent<PlayerMovement>();
        playerAttack = player.GetComponent<AttackBase>();
        
        if (playerHealth != null)
        {
            playerHealth.AddDamageMultiplier(incomingDamageMultiplier);
            
            playerHealth.OnHealthChanged.AddListener(OnPlayerHealthChanged);
            previousHealth = playerHealth.CurrentHealth;
            
            Debug.Log($"[Unstable Crystal] Applied to {player.name}. Incoming damage +{incomingDamageMultiplier * 100}%");
        }
        else
        {
            Debug.LogWarning($"[Unstable Crystal] Player {player.name} has no HealthSystem component!");
        }
        
        if (playerMovement == null)
        {
            Debug.LogWarning($"[Unstable Crystal] Player {player.name} has no PlayerMovement component!");
        }
        
        if (playerAttack == null)
        {
            Debug.LogWarning($"[Unstable Crystal] Player {player.name} has no AttackBase component!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        if (playerHealth != null)
        {
            playerHealth.AddDamageMultiplier(-incomingDamageMultiplier);
            
            playerHealth.OnHealthChanged.RemoveListener(OnPlayerHealthChanged);
            
            Debug.Log($"[Unstable Crystal] Removed from {player.name}.");
        }
        
        if (buffsActive)
        {
            RemoveBuffs();
        }
        
        if (buffCoroutine != null && playerMovement != null)
        {
            playerMovement.StopCoroutine(buffCoroutine);
            buffCoroutine = null;
        }
        
        playerObject = null;
        playerHealth = null;
        playerMovement = null;
        playerAttack = null;
    }
    
    private void OnPlayerHealthChanged(float currentHealth, float maxHealth)
    {
        if (currentHealth < previousHealth && !playerHealth.IsDead)
        {
            Debug.Log($"[Unstable Crystal] Player took damage! Activating buffs for {buffDuration}s");
            
            ApplyBuffs();
            
            if (playerMovement != null)
            {
                if (buffCoroutine != null)
                {
                    playerMovement.StopCoroutine(buffCoroutine);
                }
                buffCoroutine = playerMovement.StartCoroutine(BuffDurationCoroutine());
            }
        }
        
        previousHealth = currentHealth;
    }
    
    private void ApplyBuffs()
    {
        if (!buffsActive)
        {
            if (playerMovement != null)
            {
                playerMovement.AddSpeedMultiplier(speedBoost);
                Debug.Log($"[Unstable Crystal] Speed boost applied! +{speedBoost * 100}%");
            }
            
            if (playerAttack != null)
            {
                playerAttack.AddDamageMultiplier(damageBoost);
                Debug.Log($"[Unstable Crystal] Damage boost applied! +{damageBoost * 100}%");
            }
            
            buffsActive = true;
        }
    }
    
    private void RemoveBuffs()
    {
        if (buffsActive)
        {
            if (playerMovement != null)
            {
                playerMovement.AddSpeedMultiplier(-speedBoost);
                Debug.Log($"[Unstable Crystal] Speed boost removed.");
            }
            
            if (playerAttack != null)
            {
                playerAttack.AddDamageMultiplier(-damageBoost);
                Debug.Log($"[Unstable Crystal] Damage boost removed.");
            }
            
            buffsActive = false;
        }
    }
    
    private IEnumerator BuffDurationCoroutine()
    {
        yield return new WaitForSeconds(buffDuration);
        
        Debug.Log($"[Unstable Crystal] Buff duration ended.");
        RemoveBuffs();
        buffCoroutine = null;
    }
    
    public void SetIncomingDamageMultiplier(float multiplier)
    {
        incomingDamageMultiplier = Mathf.Max(0f, multiplier);
    }
    
    public void SetSpeedBoost(float boost)
    {
        speedBoost = Mathf.Max(0f, boost);
    }
    
    public void SetDamageBoost(float boost)
    {
        damageBoost = Mathf.Max(0f, boost);
    }
    
    public void SetBuffDuration(float duration)
    {
        buffDuration = Mathf.Max(0.1f, duration);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged.RemoveListener(OnPlayerHealthChanged);
        }
        
        if (buffCoroutine != null && playerMovement != null)
        {
            playerMovement.StopCoroutine(buffCoroutine);
        }
    }
}

