using UnityEngine;
using UnityEngine.Rendering.Universal;

//-------------------------------------------------------
//Component added to enemies marked by Disarming Love
//Handles damage multiplier, visual effect, and duration
//-------------------------------------------------------
public class EnemyMarker : MonoBehaviour
{
    [Header("Mark Settings")]
    [SerializeField] private float markDuration = 30f;
    [SerializeField] private float damageMultiplier = 2f;
    
    [Header("Visual Effect")]
    [SerializeField] private Color markColor = new Color(1f, 0.3f, 0.3f, 0.6f);
    [SerializeField] private float lightIntensity = 0.5f;
    [SerializeField] private float lightRadius = 1.5f;
    
    private HealthSystem enemyHealth;
    private Light2D markLight;
    private float remainingDuration;
    private bool isActive = false;
    
    //Initialize the marker with specific settings
    public void Initialize(float duration, float multiplier, Color color, float intensity)
    {
        markDuration = duration;
        damageMultiplier = multiplier;
        markColor = color;
        lightIntensity = intensity;
        
        enemyHealth = GetComponent<HealthSystem>();
        if (enemyHealth == null)
        {
            Debug.LogError($"EnemyMarker: {gameObject.name} has no HealthSystem!");
            Destroy(this);
            return;
        }
        
        //Apply damage multiplier on health script
        enemyHealth.SetDamageMultiplier(damageMultiplier);
        
        SetupMarkEffect();
        
        remainingDuration = markDuration;
        isActive = true;
        
        Debug.Log($"{gameObject.name} marked! Takes {damageMultiplier}x damage for {markDuration}s");
    }
    
    //Handles marked duration, as well as removing the marks
    void Update()
    {
        if (!isActive) return;
        
        remainingDuration -= Time.deltaTime;
        
        if (remainingDuration <= 0f)
        {
            RemoveMark();
        }
        
        if (markLight != null && remainingDuration < 5f)
        {
            float pulse = Mathf.Lerp(0.6f, 1f, Mathf.PingPong(Time.time * 3f, 1f));
            markLight.intensity = lightIntensity * pulse;
        }
    }
    
    //Adds a red aura to the enemies marked with a 2D light object
    private void SetupMarkEffect()
    {
        markLight = GetComponent<Light2D>();
        if (markLight == null)
        {
            markLight = gameObject.AddComponent<Light2D>();
        }
        
        markLight.lightType = Light2D.LightType.Point;
        markLight.color = markColor;
        markLight.intensity = lightIntensity;
        markLight.pointLightOuterRadius = lightRadius;
        markLight.pointLightInnerRadius = 0f;
        
        Debug.Log($"Mark visual effect added to {gameObject.name}");
    }
    
    //Remove the mark from enemies
    private void RemoveMark()
    {
        if (!isActive) return;
        
        isActive = false;
        
        Debug.Log($"{gameObject.name} mark expired!");
        
        //Reset damage multiplier to deafult
        if (enemyHealth != null)
        {
            enemyHealth.ResetDamageMultiplier();
        }
        
        if (markLight != null)
        {
            Destroy(markLight);
        }
        
        //Destroys the mark
        Destroy(this);
    }

    //Get remaining mark duration for UI
    public float GetRemainingDuration()
    {
        return remainingDuration;
    }

    //Check if mark is currently active
    public bool IsActive()
    {
        return isActive;
    }
    
    //Force remove mark, for dead enemies
    public void ForceRemove()
    {
        RemoveMark();
    }
    
    void OnDestroy()
    {
        if (enemyHealth != null && isActive)
        {
            enemyHealth.ResetDamageMultiplier();
        }
    }
}

