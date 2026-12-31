using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] public float maxHealth = 100f;
    [SerializeField] public float currentHealth;
    [SerializeField] Slider healthBar; // Optional health bar UI
    public bool bloodyMaryActive = false;
    [SerializeField] GameObject healVFX;

    [Header("Death Settings")]
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float destroyDelay = 0f;

    [Header("Events")]
    //Event system so health can be called more easily
    //First float is currentHealth, second float is MaxHealth
    public UnityEvent<float, float> OnHealthChanged;
    public UnityEvent OnDeath;

    //Used by miracles, blocks damage
    public delegate bool DamageInterceptor(float damageAmount);
    private DamageInterceptor damageInterceptors;

    //Damage multiplier (Can be used by miracles/arctifacts)
    private float damageMultiplier = 1f;

    private bool isDead = false;
    private GameObject lastAttacker = null;

    private Coroutine activeRegenCoroutine;




    //Public properties
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;
    public float HealthPercentage => maxHealth > 0 ? currentHealth / maxHealth : 0;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    //Subtract health
    public void TakeDamage(float amount, GameObject attacker = null)
    {
        if (isDead) return;
        
        if (attacker != null)
        {
            lastAttacker = attacker;
        }

        //Check for interceptors before taking damage
        if (damageInterceptors != null)
        {
            foreach (DamageInterceptor interceptor in damageInterceptors.GetInvocationList())
            {
                if (interceptor(amount))
                {
                    //Damage was blocked by shield
                    Debug.Log("Damage blocked by shield!");
                    return;
                }
            }
        }

        //Apply damage multiplier (if applicable)
        float finalDamage = amount * damageMultiplier;

        //If no interceptor is found, health is taken
        currentHealth -= finalDamage;
        currentHealth = Mathf.Max(currentHealth, 0);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        if(healthBar != null)
            healthBar.value = HealthPercentage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //Register a damage interceptor
    public void RegisterDamageInterceptor(DamageInterceptor interceptor)
    {
        damageInterceptors += interceptor;
    }

    //Unregister a damage interceptor
    public void UnregisterDamageInterceptor(DamageInterceptor interceptor)
    {
        damageInterceptors -= interceptor;
    }

    //Set damage multiplier
    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0.1f, multiplier);
        Debug.Log($"{gameObject.name} damage multiplier set to {damageMultiplier}x");
    }
    
    //Add to damage multiplier (for stacking debuffs/buffs)
    public void AddDamageMultiplier(float additionalMultiplier)
    {
        damageMultiplier += additionalMultiplier;
        damageMultiplier = Mathf.Max(0.1f, damageMultiplier);
        Debug.Log($"{gameObject.name} damage multiplier increased by {additionalMultiplier}, now {damageMultiplier}x");
    }

    //Reset damage multiplier to default (1x)
    public void ResetDamageMultiplier()
    {
        damageMultiplier = 1f;
    }

    //Get current damage multiplier
    public float GetDamageMultiplier()
    {
        return damageMultiplier;
    }

    //Add health
    public void Heal(float amount)
    {
        if (healVFX != null)
        {
            Vector2 offset = new Vector2(-1.7f, 3f);
            GameObject vfx = Instantiate(healVFX, (Vector2)transform.position + offset, Quaternion.identity, transform);
            Destroy(vfx, 1f);
        }

        if (isDead) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        if (healthBar != null)
            healthBar.value = HealthPercentage;
    }

    //Set the current health
    public void SetHealth(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(amount, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //Set the maximum health and optionally heal to full
    public void SetMaxHealth(float newMaxHealth, bool healToFull = false)
    {
        if (bloodyMaryActive)
        {
            if (newMaxHealth > maxHealth)
            {
                return;
            }
        }

        maxHealth = newMaxHealth;

        if (healToFull)
        {
            currentHealth = maxHealth;
        }
        else
        {
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    //Handle death
    private void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0;
        Debug.Log($"{gameObject.name} reached 0 health and died!");
        OnDeath?.Invoke();
        if (!HellModeInfo.Instance.DeadPlayersToWaveMap.ContainsKey(gameObject) && this.gameObject.CompareTag("Player"))
        {
            HellModeInfo.Instance.DeadPlayersToWaveMap.Add(this.gameObject, Director.Instance.WaveCount);
            Debug.Log($"dead player added {this.gameObject.name}");
            HellModeInfo.Instance.CheckGameOver();
           
        }
            


        if (this.CompareTag("Enemy"))
        {
            Director.Instance.SetChestSpawnPoint(transform.position);
            EnemyBase enemyBase = GetComponent<EnemyBase>();
            enemyBase.ForceStopBurning();
            enemyBase.RemovePoison();
            gameObject.SetActive(false);
        }


        //Destroy GameObject if enabled
        /**if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }**/

        //gameObject.SetActive(false);
    }

    public void ResetIsDead()
    {
        isDead = false;
    }

    //Force destroy (can be called by external scripts)
    public void ForceDestroy(float delay = 0f)
    {
        Destroy(gameObject, delay);
    }

    //Revive with a specific health (-1 revives to max health)
    public void Revive(float reviveHealth = -1)
    {
        isDead = false;
        currentHealth = reviveHealth < 0 ? maxHealth : Mathf.Min(reviveHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    //Get the last attacker
    public GameObject GetLastAttacker()
    {
        return lastAttacker;
    }

    public void StartRegeneration(float amount, float interval)
    {
        StopRegeneration();
        activeRegenCoroutine = StartCoroutine(RegenRoutine(amount, interval));
    }

    public void StopRegeneration()
    {
        if (activeRegenCoroutine != null)
        {
            StopCoroutine(activeRegenCoroutine);
            activeRegenCoroutine = null;
        }
    }

    private IEnumerator RegenRoutine(float amount, float interval)
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(interval);

            if (currentHealth < maxHealth)
            {
                Heal(amount);
            }
        }
    }
}
