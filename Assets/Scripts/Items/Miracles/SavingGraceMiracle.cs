using UnityEngine;
using System.Collections;

public class SavingGraceMiracle : MiracleBase
{
    [Header("Buff Settings")]
    [SerializeField] private float buffDuration = 20f;
    [SerializeField] private float speedMultiplier = 1.5f;
    
    private bool isBuffActive = false;
    private AttackBase playerAttack;
    private PlayerMovement playerMovement;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Saving Grace";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = "Increases movement and attack speeds by 50% for 20 seconds.";
        }
    }
    
    //Override Activate to control cooldown timing
    public override void Activate(GameObject player)
    {
        if (!CanActivate())
        {
            Debug.Log($"Cannot activate {miracleName}: {GetBlockReason()}");
            return;
        }
        
        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<HealthSystem>();
        }
        
        if (playerHealth == null)
        {
            Debug.LogError($"{miracleName}: Cannot find HealthSystem!");
            return;
        }
        
        //Drain HP
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        //Apply miracle's effect
        ApplyEffect(player);
    }
    
    //Apply the Saving Grace effect
    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        playerMovement = player.GetComponent<PlayerMovement>();
        
        if (playerAttack == null)
        {
            Debug.LogWarning($"{miracleName}: Player has no AttackBase component!");
        }
        
        if (playerMovement == null)
        {
            Debug.LogWarning($"{miracleName}: Player has no PlayerMovement component!");
        }
        
        ActivateBuff();
        
        StartCoroutine(BuffDurationTimer());
    }
    
    //Activate the speed buffs
    private void ActivateBuff()
    {
        isBuffActive = true;
        
        //Apply attack speed buff
        if (playerAttack != null)
        {
            playerAttack.SetAttackSpeedMultiplier(speedMultiplier);
            Debug.Log($"Attack speed increased to {speedMultiplier}x!");
        }
        
        //Apply movement speed buff
        if (playerMovement != null)
        {
            playerMovement.SetSpeedMultiplier(speedMultiplier);
            Debug.Log($"Movement speed increased to {speedMultiplier}x!");
        }
        
        Debug.Log($"Saving Grace buff active for {buffDuration}s!");
    }
    
    //Deactivate the speed buffs
    private void DeactivateBuff()
    {
        if (!isBuffActive) return;
        
        isBuffActive = false;
        
        Debug.Log("Saving Grace buff expired!");
        
        if (playerAttack != null)
        {
            playerAttack.SetAttackSpeedMultiplier(1f);
        }
        
        if (playerMovement != null)
        {
            playerMovement.ResetSpeedMultiplier();
        }
    }
    
    //Buff duration timer
    private IEnumerator BuffDurationTimer()
    {
        yield return new WaitForSeconds(buffDuration);
        
        DeactivateBuff();
        
        Debug.Log("Buff expired! Starting cooldown...");
        StartCooldown();
    }
    
    //Override CanActivate
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;
        
        if (isBuffActive) return false;
        
        return true;
    }
    
    //Override GetBlockReason
    public override string GetBlockReason()
    {
        if (isBuffActive) return "Buff already active";
        return base.GetBlockReason();
    }
    
    //Override Drop to deactivate buff if active
    public override void Drop(Vector2 position)
    {
        if (isBuffActive)
        {
            DeactivateBuff();
        }
        
        base.Drop(position);
    }
    
    //Check if buff is currently active
    public bool IsBuffActive()
    {
        return isBuffActive;
    }
    
    //Get remaining buff duration for UI purposes
    public float GetRemainingBuffDuration()
    {
        return isBuffActive ? buffDuration : 0f;
    }
}



