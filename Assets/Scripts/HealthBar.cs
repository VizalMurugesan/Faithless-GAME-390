using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private Image fillImage;
    //Optional
    [SerializeField] private bool hideWhenFull = false;
    
    [Header("Visual Settings")]
    [SerializeField] private Color fullHealthColor = Color.green;
    [SerializeField] private Color midHealthColor = Color.yellow;
    [SerializeField] private Color lowHealthColor = Color.red;
    [SerializeField] private float lowHealthThreshold = 0.3f;
    [SerializeField] private float midHealthThreshold = 0.6f;
    
    private CanvasGroup canvasGroup;
    
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null && hideWhenFull)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }
    
    void Start()
    {
        //Add a listener to communicate with HealthSystem
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.AddListener(UpdateHealthBar);
            UpdateHealthBar(healthSystem.CurrentHealth, healthSystem.MaxHealth);
        }
        else
        {
            Debug.LogWarning("HealthSystem not assigned to HealthBar on " + gameObject.name);
        }
    }
    
    void OnDestroy()
    {
        //Remove listener if healthbar is gone
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.RemoveListener(UpdateHealthBar);
        }
    }
    
    //Update the health bar visual
    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (fillImage == null)
        {
            Debug.LogWarning("Fill Image not assigned to HealthBar on " + gameObject.name);
            return;
        }
        
        float healthPercentage = maxHealth > 0 ? currentHealth / maxHealth : 0;
        fillImage.fillAmount = healthPercentage;
        
        //Update color
        UpdateHealthColor(healthPercentage);
        
        if (hideWhenFull && canvasGroup != null)
        {
            canvasGroup.alpha = healthPercentage >= 1f ? 0f : 1f;
        }
    }
    
    //Update the health bar color
    private void UpdateHealthColor(float healthPercentage)
    {
        if (fillImage == null) return;
        
        if (healthPercentage <= lowHealthThreshold)
        {
            fillImage.color = lowHealthColor;
        }
        else if (healthPercentage <= midHealthThreshold)
        {
            float t = (healthPercentage - lowHealthThreshold) / (midHealthThreshold - lowHealthThreshold);
            fillImage.color = Color.Lerp(lowHealthColor, midHealthColor, t);
        }
        else
        {
            float t = (healthPercentage - midHealthThreshold) / (1f - midHealthThreshold);
            fillImage.color = Color.Lerp(midHealthColor, fullHealthColor, t);
        }
    }
    
    public void SetHealthSystem(HealthSystem newHealthSystem)
    {
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.RemoveListener(UpdateHealthBar);
        }
        
        healthSystem = newHealthSystem;
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.AddListener(UpdateHealthBar);
            UpdateHealthBar(healthSystem.CurrentHealth, healthSystem.MaxHealth);
        }
    }
}

