using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using TMPro;

public class GabrielsGiftMiracle : MiracleBase
{
    [Header("Gabriel's Gift Settings")]
    [SerializeField] private float setupTime = 6f;
    [SerializeField] private float fieldDuration = 15f;
    [SerializeField] private float stunDuration = 5f;
    [SerializeField] private float fieldRadius = 4f;
    
    [Header("Light Settings")]
    [SerializeField] private Color lightColor = new Color(1f, 0.9f, 0.6f, 1f);
    [SerializeField] private float lightIntensity = 1.2f;
    
    [Header("Countdown UI")]
    [SerializeField] private Vector3 countdownOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private float countdownFontSize = 5f;
    [SerializeField] private Color countdownColor = Color.white;
    
    [Header("Detection")]
    [SerializeField] private LayerMask enemyLayer;
    
    private bool isSettingUp = false;
    private bool isFieldActive = false;
    private bool setupInterrupted = false;
    private GameObject countdownUI;
    private TextMeshPro countdownText;
    private PlayerMovement playerMovement;
    private AttackBase playerAttack;
    private GabrielsGiftField activeField;
    private GameObject currentPlayer;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Gabriel's Gift";
        }
        
        if (string.IsNullOrEmpty(description))
        {
            description = "Placeable trap that stuns enemies within its range and produces persistent light.";
        }
        
        cooldownTime = 10f;
    }
    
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
        
        currentPlayer = player;
        playerMovement = player.GetComponent<PlayerMovement>();
        playerAttack = player.GetComponent<AttackBase>();
        
        playerHealth.TakeDamage(hpCost);
        Debug.Log($"{miracleName} activated! HP cost: {hpCost}");
        
        ApplyEffect(player);
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        StartCoroutine(SetupPhase(player));
    }
    
    //Setup phase
    private IEnumerator SetupPhase(GameObject player)
    {
        isSettingUp = true;
        setupInterrupted = false;
        Vector3 setupPosition = player.transform.position;
        
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed += OnPlayerAttacked;
        }
        
        CreateCountdownUI(player.transform);
        
        Debug.Log($"{miracleName} setup started! Stand still for {setupTime}s...");
        
        float remainingTime = setupTime;
        //Cancel setup on interruption
        while (remainingTime > 0f)
        {
            if (playerMovement != null && playerMovement.moving)
            {
                Debug.Log($"{miracleName} setup interrupted! Player moved.");
                InterruptSetup();
                yield break;
            }
            
            if (setupInterrupted)
            {
                Debug.Log($"{miracleName} setup interrupted! Player attacked.");
                InterruptSetup();
                yield break;
            }
            
            if (countdownText != null)
            {
                countdownText.text = Mathf.Ceil(remainingTime).ToString("0");
            }
            
            remainingTime -= Time.deltaTime;
            yield return null;
        }
        
        CleanupSetup();
        
        isSettingUp = false;
        
        SpawnField(setupPosition);
        
        Debug.Log($"{miracleName} setup complete! Field active for {fieldDuration}s");
    }
    
    private void OnPlayerAttacked()
    {
        if (isSettingUp)
        {
            setupInterrupted = true;
        }
    }
    
    private void InterruptSetup()
    {
        CleanupSetup();
        isSettingUp = false;
        
        Debug.Log($"{miracleName} can be activated again to retry setup.");
    }
    
    private void CleanupSetup()
    {
        if (playerAttack != null)
        {
            playerAttack.OnAttackPerformed -= OnPlayerAttacked;
        }

        DestroyCountdownUI();
    }
    
    //UI for countdown
    private void CreateCountdownUI(Transform playerTransform)
    {
        countdownUI = new GameObject("GabrielsGiftCountdown");
        countdownUI.transform.SetParent(playerTransform);
        countdownUI.transform.localPosition = countdownOffset;
        
        countdownText = countdownUI.AddComponent<TextMeshPro>();
        countdownText.text = Mathf.Ceil(setupTime).ToString("0");
        countdownText.fontSize = countdownFontSize;
        countdownText.color = countdownColor;
        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.sortingOrder = 100;
        
        Light2D countdownLight = countdownUI.AddComponent<Light2D>();
        countdownLight.lightType = Light2D.LightType.Point;
        countdownLight.color = lightColor;
        countdownLight.intensity = 0.5f;
        countdownLight.pointLightOuterRadius = 1f;
    }
    
    private void DestroyCountdownUI()
    {
        if (countdownUI != null)
        {
            Destroy(countdownUI);
            countdownUI = null;
            countdownText = null;
        }
    }
    
    private void SpawnField(Vector3 position)
    {
        if (activeField != null)
        {
            Destroy(activeField.gameObject);
            activeField = null;
        }
        
        GameObject fieldObject = new GameObject("Gabriel's Gift Field");
        fieldObject.transform.position = position;
        
        SpriteRenderer sr = fieldObject.AddComponent<SpriteRenderer>();
        sr.color = new Color(lightColor.r, lightColor.g, lightColor.b, 0.3f);
        sr.sortingOrder = -1;
        
        activeField = fieldObject.AddComponent<GabrielsGiftField>();
        activeField.Initialize(fieldDuration, fieldRadius, stunDuration, lightColor, lightIntensity, enemyLayer, OnFieldExpired);
        
        isFieldActive = true;
    }
    
    private void OnFieldExpired()
    {
        Debug.Log($"{miracleName} field expired! Starting cooldown...");
        activeField = null;
        isFieldActive = false;
        StartCooldown();
    }
    
    public override bool CanActivate()
    {
        if (!base.CanActivate()) return false;
        if (isSettingUp) return false;
        if (isFieldActive) return false;
        return true;
    }
    
    public override string GetBlockReason()
    {
        if (isSettingUp) return "Currently setting up";
        if (isFieldActive) return "Field already active";
        return base.GetBlockReason();
    }
    
    public override void Drop(Vector2 position)
    {
        if (isSettingUp)
        {
            StopAllCoroutines();
            CleanupSetup();
            isSettingUp = false;
        }

        if (activeField != null)
        {
            Destroy(activeField.gameObject);
            activeField = null;
            isFieldActive = false;
        }
        
        base.Drop(position);
    }
    
    //Getters for UI
    public bool IsSettingUp() => isSettingUp;
    public bool IsFieldActive() => isFieldActive;
    public float GetSetupTime() => setupTime;
    
    void OnDestroy()
    {
        CleanupSetup();
    }
}
