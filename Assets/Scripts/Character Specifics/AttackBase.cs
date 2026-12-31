using UnityEngine;
using UnityEngine.InputSystem;
using System;
using FMODUnity;

//----------------------------------------------------------------------------------------------------
//Base class for all player attacks. Provides a standardized interface for items
//to modify attack stats (damage, range, cooldown, attack speed) without touching individual scripts.
//----------------------------------------------------------------------------------------------------
public abstract class AttackBase : MonoBehaviour
{


    #region Events
    
    //Event triggered when an enemy is hit by this attack
    //Passes the enemy GameObject that was hit
    public event Action<GameObject> OnEnemyHit;
    
    //Event triggered whenever the player performs an attack
    public event Action OnAttackPerformed;
    
    #endregion
    
    #region Stat Modifiers (Modified by Items/Power-ups)
    
    private float damageMultiplier = 1f;
    private float rangeMultiplier = 1f;
    private float cooldownMultiplier = 1f;
    private float attackSpeedMultiplier = 1f;
    private float knockbackMultiplier = 1f;
    
    #endregion
    
    #region Public Methods for Item System
    
    //Set damage multiplier (e.g., 2.0 = double damage, 0.5 = half damage)
    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0, multiplier);
        OnStatsModified();
    }
    
    //Set range multiplier (e.g., 1.5 = 50% more range)
    public void SetRangeMultiplier(float multiplier)
    {
        rangeMultiplier = Mathf.Max(0, multiplier);
        OnStatsModified();
    }
    
    //Set cooldown multiplier (e.g., 0.5 = half cooldown time, 2.0 = double cooldown time)
    public void SetCooldownMultiplier(float multiplier)
    {
        cooldownMultiplier = Mathf.Max(0, multiplier);
        OnStatsModified();
    }
    
    //Set attack speed multiplier (e.g., 2.0 = attacks twice as fast)
    //Note: This reduces time-based values (lower = faster)
    public void SetAttackSpeedMultiplier(float multiplier)
    {
        attackSpeedMultiplier = Mathf.Max(0.1f, multiplier);
        OnStatsModified();
    }
    
    //Add to existing damage multiplier (stacking, e.g., +0.5 = +50% damage)
    public void AddDamageMultiplier(float additionalMultiplier)
    {
        damageMultiplier += additionalMultiplier;
        damageMultiplier = Mathf.Max(0, damageMultiplier);
        OnStatsModified();
    }
    
    //Add to existing range multiplier (stacking)
    public void AddRangeMultiplier(float additionalMultiplier)
    {
        rangeMultiplier += additionalMultiplier;
        rangeMultiplier = Mathf.Max(0, rangeMultiplier);
        OnStatsModified();
    }
    
    //Add to existing cooldown multiplier (stacking)
    public void AddCooldownMultiplier(float additionalMultiplier)
    {
        cooldownMultiplier += additionalMultiplier;
        cooldownMultiplier = Mathf.Max(0, cooldownMultiplier);
        OnStatsModified();
    }
    
    //Add to existing attack speed multiplier (stacking)
    public void AddAttackSpeedMultiplier(float additionalMultiplier)
    {
        attackSpeedMultiplier += additionalMultiplier;
        attackSpeedMultiplier = Mathf.Max(0.1f, attackSpeedMultiplier);
        OnStatsModified();
    }
    
    //Reset all multipliers to default (1.0)
    public void ResetMultipliers()
    {
        damageMultiplier = 1f;
        rangeMultiplier = 1f;
        cooldownMultiplier = 1f;
        attackSpeedMultiplier = 1f;
        OnStatsModified();
    }
    
    //Get current damage multiplier
    public float GetDamageMultiplier() => damageMultiplier;
    
    //Get current range multiplier
    public float GetRangeMultiplier() => rangeMultiplier;
    
    //Get current cooldown multiplier
    public float GetCooldownMultiplier() => cooldownMultiplier;
    
    //Get current attack speed multiplier
    public float GetAttackSpeedMultiplier() => attackSpeedMultiplier;
    
    //Set knockback multiplier
    public void SetKnockbackMultiplier(float multiplier)
    {
        knockbackMultiplier = Mathf.Max(0, multiplier);
        OnStatsModified();
    }
    
    //Add to existing knockback multiplier (stacking)
    public void AddKnockbackMultiplier(float additionalMultiplier)
    {
        knockbackMultiplier += additionalMultiplier;
        knockbackMultiplier = Mathf.Max(0, knockbackMultiplier);
        OnStatsModified();
    }
    
    //Get current knockback multiplier
    public float GetKnockbackMultiplier() => knockbackMultiplier;
    
    #endregion
    
    #region Protected Helper Methods (For Child Classes)
    
    //Apply damage multiplier to a base damage value
    //Usage: float finalDamage = ApplyDamageMultiplier(baseDamage);
    protected float ApplyDamageMultiplier(float baseDamage)
    {
        return baseDamage * damageMultiplier;
    }
    
    //Apply range multiplier to a base range value
    //Usage: float finalRange = ApplyRangeMultiplier(baseRange);
    protected float ApplyRangeMultiplier(float baseRange)
    {
        return baseRange * rangeMultiplier;
    }

    //Apply cooldown multiplier to a base cooldown value
    //Usage: float finalCooldown = ApplyCooldownMultiplier(baseCooldown);
    protected float ApplyCooldownMultiplier(float baseCooldown)
    {
        return baseCooldown * cooldownMultiplier;
    }
    
    //Apply attack speed multiplier to a base time value (inverted - higher speed = lower time)
    //Usage: float finalDelay = ApplyAttackSpeedMultiplier(baseDelay);
    protected float ApplyAttackSpeedMultiplier(float baseTime)
    {
        return baseTime / attackSpeedMultiplier;
    }
    
    //Apply knockback multiplier to a base knockback value
    //Usage: float finalKnockback = ApplyKnockbackMultiplier(baseKnockback);
    protected float ApplyKnockbackMultiplier(float baseKnockback)
    {
        float result = baseKnockback * knockbackMultiplier;
        return Mathf.Min(result, 16f);
    }
    
    #endregion
    
    #region Common Components
    
    [Header("Common References")]
    [SerializeField] protected LayerMask enemyLayer;
    protected SFXManager SFXManager;
    [SerializeField] EventReference[] attackSFXClips;
    [SerializeField] protected PlayerAnim anim;

    [Header("Debug")]
    [SerializeField] protected bool showDebugGizmos = true;
    
    protected PlayerInput playerInput;
    protected Vector2 lastMoveDirection = Vector2.down;
    
    #endregion
    
    #region Unity Lifecycle & Abstract Methods
    
    protected virtual void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        SFXManager = SFXManager.Instance;
    }

    protected virtual void Update()
    {
        TrackFacingDirection();
    }
    
    //Track player's facing direction based on movement input
    protected void TrackFacingDirection()
    {
        if (playerInput != null)
        {
            var moveAction = playerInput.actions["Move"];
            if (moveAction != null)
            {
                Vector2 moveInput = moveAction.ReadValue<Vector2>();
                if (moveInput.magnitude > 0.1f)
                {
                    lastMoveDirection = moveInput.normalized;
                }
            }
        }
    }
    
    //Main attack method: must be implemented by child classes
    //This is called by the Input System
    public abstract void Attack(InputAction.CallbackContext context);
    
    //Called when stats are modified by items (optional override for child classes)
    protected virtual void OnStatsModified()
    {
        //Child classes can override this to react to stat changes
        // e.g., update UI, play sound effects, etc.
    }
    
    //Invoke the OnEnemyHit event
    protected void TriggerEnemyHit(GameObject enemy)
    {
        OnEnemyHit?.Invoke(enemy);
    }
    
    //Invoke the OnAttackPerformed event
    protected void TriggerAttackPerformed()
    {
        OnAttackPerformed?.Invoke();
    }

    protected void PlayAtttackSFX()
    {
        EventReference clip = attackSFXClips[UnityEngine.Random.Range(0, attackSFXClips.Length)];
        if (SFXManager != null)
        {
            SFXManager.PlaySFX(clip);
        }
    }

    #endregion
}


