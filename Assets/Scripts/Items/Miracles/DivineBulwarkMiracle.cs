using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class DivineBulwarkMiracle : MiracleBase
{
    [Header("Shield Settings")]
    [SerializeField] private int maxHits = 3;
    [SerializeField] private float shieldDuration = 15f;
    
    [Header("Light Settings")]
    [SerializeField] private Color shieldLightColor = new Color(0.6f, 0.8f, 1f, 1f);
    [SerializeField] private float shieldLightIntensity = 0.3f;
    [SerializeField] private float shieldLightRadius = 2f;
    
    private bool isActive = false;
    private int remainingHits = 0;
    
    private Light2D shieldLight;
    
    protected override void Awake()
    {
        //Calls Miracle Base Awake setup
        base.Awake();
        
        SetupShieldLight();
    }
    
    //Method for shield light
    private void SetupShieldLight()
    {
        GameObject lightObj = new GameObject("ShieldLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.zero;
        
        shieldLight = lightObj.AddComponent<Light2D>();
        shieldLight.lightType = Light2D.LightType.Point;
        shieldLight.color = shieldLightColor;
        shieldLight.intensity = shieldLightIntensity;
        shieldLight.pointLightOuterRadius = shieldLightRadius;
        shieldLight.pointLightInnerRadius = shieldLightRadius * 0.5f;
        //Activates once the player activates the miracle
        shieldLight.enabled = false;
    }

    //---------------------------------------
    //Overriding methods from Abstract Class
    //---------------------------------------

    //Apply Bulwark specific effects
    protected override void ApplyEffect(GameObject player)
    {
        ActivateShield();
    }
    
    public override bool CanActivate()
    {
        if (isActive) return false;
        return base.CanActivate();
    }
    
    public override string GetBlockReason()
    {
        if (isActive) return "Shield already active";
        return base.GetBlockReason();
    }
    
    //Deactivates shield if dropped while active
    public override void Drop(Vector2 position)
    {
        if (isActive)
        {
            DeactivateShield();
        }
        base.Drop(position);
    }
    
    //---------------
    //Getters for UI
    //---------------
    public bool IsActive() => isActive;
    public int GetRemainingHits() => remainingHits;


    //------------------
    //Main shield logic
    //------------------
    private void ActivateShield()
    {
        isActive = true;
        remainingHits = maxHits;
        
        //Register damage interceptor in the health script
        if (playerHealth != null)
        {
            playerHealth.RegisterDamageInterceptor(OnDamageReceived);
        }
        
        //Turn on shield light
        if (shieldLight != null)
        {
            shieldLight.enabled = true;
        }
        
        //Starts shield's timer
        StartCoroutine(ShieldDurationTimer());
        
        Debug.Log($"{GetName()} shield activated! {remainingHits} hits remaining, {shieldDuration}s duration");
    }
    
    //Called when shield is off
    private void DeactivateShield()
    {
        if (!isActive) return;
        
        isActive = false;
        
        //Unregister damage interceptor
        if (playerHealth != null)
        {
            playerHealth.UnregisterDamageInterceptor(OnDamageReceived);
        }
        
        //Disable light
        if (shieldLight != null)
        {
            shieldLight.enabled = false;
        }
        
        //Starts cooldown using Base class method
        StartCooldown();
        
        Debug.Log($"{GetName()} shield deactivated! Cooldown: {GetCooldownTime()}s");
    }
    

    //Interceptor, returns true on blocked damage
    private bool OnDamageReceived(float damageAmount)
    {
        if (!isActive || remainingHits <= 0) return false;
        
        //Blocks damage
        remainingHits--;
        Debug.Log($"{GetName()} blocked damage! Hits remaining: {remainingHits}");
        
        //After certain hits, shield is off
        if (remainingHits <= 0)
        {
            DeactivateShield();
        }
        
        //damage was blocked
        return true;
    }
    
    //Shield timer
    private IEnumerator ShieldDurationTimer()
    {
        yield return new WaitForSeconds(shieldDuration);
        
        if (isActive)
        {
            Debug.Log($"{GetName()} shield expired after {shieldDuration}s");
            DeactivateShield();
        }
    }
    
    void OnDestroy()
    {
        if (isActive && playerHealth != null)
        {
            playerHealth.UnregisterDamageInterceptor(OnDamageReceived);
        }
    }
}

