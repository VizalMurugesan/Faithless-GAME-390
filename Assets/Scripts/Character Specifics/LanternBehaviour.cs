using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class LanternBehaviour : MonoBehaviour
{
    [Header("Lantern Settings")]
    [SerializeField] public float maxOil = 120f;
    [SerializeField] public float currentOil = 120f;
    [SerializeField] private bool startLit = true;
    
    [Header("Light Configuration")]
    [SerializeField] private float lightRange = 5f;
    [SerializeField] private float lightAngle = 60f;
    [SerializeField] private Color lightColor = new Color(1f, 0.969f, 0.565f);
    [SerializeField] private float lightIntensity = 0.5f;
    
    [Header("Lantern Position")]
    //Distance from the player sideways
    [SerializeField] private float lanternDistance = 0.4f;
    //Used to place on left hand
    [SerializeField] private float lanternAngleOffset = 90f;
    
    [Header("Health Drain")]
    [SerializeField] private float healthDrainPerSecond = 2f;
    [SerializeField] private float healthDrainInterval = 1f;
    
    [Header("Detection")]
    [SerializeField] private LayerMask detectionLayer;
    [SerializeField] private int detectionRayCount = 10;
    
    [Header("Events")]
    public UnityEvent OnLanternLit;
    public UnityEvent OnLanternExtinguished;
    public UnityEvent OnOilDepleted;
    //First float: current, second float: max
    public UnityEvent<float, float> OnOilChanged;
    
    //State management
    private bool isLit = true;
    private bool wasExtinguishedByExternal = false;
    private bool isStolen = false;
    
    private Light2D lanternLight;
    private PlayerInput playerInput;
    private HealthSystem healthSystem;
    
    private float healthDrainTimer = 0f;
    float maxRelightTime = 5f;
    float relightTimer = 0f;

    //Array capped at 20 as a buffer for enemies detected
    private Collider2D[] detectedEnemies = new Collider2D[20];
    
    private Vector2 lastFacingDirection = Vector2.down;
    
    public bool IsLit => isLit;
    public float CurrentOilTime => currentOil;
    public float MaxOilTime => maxOil;
    public float OilPercentage => maxOil > 0 ? currentOil / maxOil : 0;
    public bool HasOil => currentOil > 0;
    public bool IsStolen => isStolen;
    
    void Awake()
    {
        playerInput = GetComponentInParent<PlayerInput>();
        healthSystem = GetComponentInParent<HealthSystem>();
        lanternLight = GetComponentInChildren<Light2D>();
        
        if (lanternLight == null)
        {
            Debug.LogWarning("LanternBehaviour: No Light2D component found!");
        }
        else
        {
            ConfigureLight();
        }
        
        isLit = startLit;
        //We cap the max oil time so it doesn't go over
        currentOil = Mathf.Clamp(currentOil, 0, maxOil);
        lastFacingDirection = Vector2.down;
        
        //Set lantern's position and light direction
        float initialAngle = Mathf.Atan2(lastFacingDirection.y, lastFacingDirection.x) * Mathf.Rad2Deg;
        float initialHandAngle = initialAngle + lanternAngleOffset;
        float initialHandAngleRad = initialHandAngle * Mathf.Deg2Rad;
        transform.localPosition = new Vector3
            (
            Mathf.Cos(initialHandAngleRad) * lanternDistance,
            Mathf.Sin(initialHandAngleRad) * lanternDistance,
            0
            );
        
        if (lanternLight != null)
        {
            lanternLight.transform.rotation = Quaternion.Euler(0, 0, initialAngle - 90);
        }
        
        UpdateLightState();
    }
    
    void Start()
    {
        //Set initial oil amount
        OnOilChanged?.Invoke(currentOil, maxOil);
    }

    void Update()
    {
        //if (isLit && HasOil)
        //{
        //    //Drain oil over time
        //    DrainOil(Time.deltaTime);
        //}
        
        //if (!isLit)
        //{
        //    //Drain health when lantern is off
        //    HandleHealthDrain();
        //}

        if(relightTimer < maxRelightTime)
        {
            relightTimer += Time.deltaTime;
        }
        else
        {
            if (!isLit)
            {
                TurnOn();
            }
        }

            UpdateLightDirection();
        
        //In case 2D light resets
        if (lanternLight != null && isLit)
        {
            lanternLight.color = lightColor;
            lanternLight.intensity = lightIntensity;
        }
    }
    
    private void ConfigureLight()
    {
        if (lanternLight == null) return;
        
        lanternLight.color = lightColor;
        lanternLight.intensity = lightIntensity;
        
        Debug.Log($"Lantern configured, Color: {lightColor}, Intensity: {lightIntensity}");
    }
    
    private void UpdateLightDirection()
    {
        //Get player's facing direction
        if (playerInput != null)
        {
            var moveAction = playerInput.actions["Move"];
            if (moveAction != null)
            {
                //Store last facing direction
                Vector2 moveInput = moveAction.ReadValue<Vector2>();
                if (moveInput.magnitude > 0.1f)
                {
                    lastFacingDirection = moveInput.normalized;
                }
            }
        }
        
        //Calculate last faced angle
        float facingAngle = Mathf.Atan2(lastFacingDirection.y, lastFacingDirection.x) * Mathf.Rad2Deg;
        
        //Locks lantern to left hand
        float handAngle = facingAngle + lanternAngleOffset;
        float handAngleRad = handAngle * Mathf.Deg2Rad;
        Vector3 handOffset = new Vector3
            (
            Mathf.Cos(handAngleRad) * lanternDistance,
            Mathf.Sin(handAngleRad) * lanternDistance,
            0
            );
        transform.localPosition = handOffset;
        
        if (lanternLight != null)
        {
            lanternLight.transform.rotation = Quaternion.Euler(0, 0, facingAngle - 90);
        }
    }
    
    //Method to drain oil (AKA oil timer)
    private void DrainOil(float amount)
    {
        if (currentOil <= 0) return;
        
        currentOil -= amount;
        currentOil = Mathf.Max(currentOil, 0);
        
        OnOilChanged?.Invoke(currentOil, maxOil);
        
        //Turn off lantern when out of oil
        if (currentOil <= 0)
        {
            TurnOff(true);
            OnOilDepleted?.Invoke();
            Debug.Log("Lantern oil depleted!");
        }
    }
    
    //Method to handle the health drain when off
    private void HandleHealthDrain()
    {
        if (healthSystem == null) return;
        
        healthDrainTimer += Time.deltaTime;
        
        if (healthDrainTimer >= healthDrainInterval)
        {
            healthSystem.TakeDamage(healthDrainPerSecond * healthDrainInterval);
            Debug.Log($"Darkness drains {healthDrainPerSecond * healthDrainInterval} health!");
            healthDrainTimer = 0f;
        }
    }
    
    //manage isLit flag
    private void UpdateLightState()
    {
        if (lanternLight != null)
        {
            lanternLight.enabled = isLit;
        }
    }
    
    //--------------------------------------------------------------------------------------
    // Public Methods: used for environmental, item and enemy interactions with the lantern
    //--------------------------------------------------------------------------------------

    //Turns off the lantern
    //if the parameter name "external" is true, its marked as externally extinguished
    public void TurnOff(bool external = false)
    {
        if (!isLit) return;
        
        isLit = false;
        wasExtinguishedByExternal = external;
        UpdateLightState();
        OnLanternExtinguished?.Invoke();
        relightTimer = 0f;

        Debug.Log($"Lantern extinguished! {(external ? "(by external source)" : "")}");
    }

    //Turns on the lantern
    public void TurnOn()
    {
        if (isLit || !HasOil) return;
        
        isLit = true;
        wasExtinguishedByExternal = false;
        UpdateLightState();
        OnLanternLit?.Invoke();
        
        Debug.Log("Lantern lit!");
    }
    
    
    //Ads oil (or time) to the lantern
    public void AddOil(float amount)
    {
        float oldOil = currentOil;
        currentOil += amount;
        currentOil = Mathf.Clamp(currentOil, 0, maxOil);
        
        float actualAdded = currentOil - oldOil;
        
        OnOilChanged?.Invoke(currentOil, maxOil);

        Debug.Log($"Added {actualAdded:F1}s oil. Current: {currentOil:F1}s / {maxOil:F1}s");
    }
    
    
    //Removes oil (time) from the lantern
    public void RemoveOil(float amount)
    {
        DrainOil(amount);
    }
    

    //Checks for objects inside the cone 
    public bool IsInLightCone(Vector2 position)
    {
        if (!isLit) return false;
        
        Vector2 lanternPos = transform.position;
        Vector2 directionToTarget = (position - lanternPos).normalized;
        float distanceToTarget = Vector2.Distance(lanternPos, position);
        
        if (distanceToTarget > lightRange) return false;
        
        Vector2 lightDirection = GetLightDirection();
        
        float angle = Vector2.Angle(lightDirection, directionToTarget);
        return angle <= lightAngle / 2f;
    }
    
    
    //Gets all enemies within the cone range 
    public Collider2D[] GetEnemiesInLight()
    {
        if (!isLit) return new Collider2D[0];
        
        //Perform multiple raycasts (10, but this value is changeable) in a cone shape
        Vector2 lightDirection = GetLightDirection();
        float startAngle = -lightAngle / 2f;
        float angleStep = lightAngle / (detectionRayCount - 1);
        
        //Store number of enemies hit
        int hitCount = 0;
        System.Collections.Generic.HashSet<Collider2D> uniqueHits = new System.Collections.Generic.HashSet<Collider2D>();
        
        for (int i = 0; i < detectionRayCount; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            Vector2 direction = RotateVector(lightDirection, currentAngle);
            
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, lightRange, detectionLayer);
            
            if (hit.collider != null)
            {
                uniqueHits.Add(hit.collider);
            }
        }
        
        Collider2D[] result = new Collider2D[uniqueHits.Count];
        uniqueHits.CopyTo(result);
        return result;
    }
    
    //Gets the last faced position
    private Vector2 GetLightDirection()
    {
        return lastFacingDirection;
    }
    
    //Used to rotate, helps create the cone shape when moving the player
    private Vector2 RotateVector(Vector2 v, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);
        
        return new Vector2(
            cos * v.x - sin * v.y,
            sin * v.x + cos * v.y
        );
    }
    
    //Used to bind the relight key to the input manager
    //Can only relight if the lantern is off, still has oil and was not stolen
    public void Relight(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (isStolen)
        {
            Debug.Log("Cannot relight! Lantern was stolen by Graverobber! Defeat it to recover!");
            return;
        }
        
        if (!isLit && HasOil)
        {
            TurnOn();
        }
        else if (!HasOil)
        {
            Debug.Log("Cannot relight, no oil remaining!");
        }
        else if (isLit)
        {
            Debug.Log("Lantern is already lit.");
        }
    }
    
    //Called by Graverobber
    public void StealLantern()
    {
        if (isStolen) return;
        
        isStolen = true;
        TurnOff(true);
        Debug.Log("Lantern has been stolen by Graverobber!");
    }
    
    //Called when player picks up lantern restoration item
    public void ReturnLantern()
    {
        if (!isStolen) return;
        
        isStolen = false;
        Debug.Log("Lantern has been recovered! You can now relight it.");
        
        //Auto relight if we have oil
        if (HasOil)
        {
            TurnOn();
        }
    }
    
    //Editor debug
    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying && lastFacingDirection == Vector2.zero)
        {
            lastFacingDirection = Vector2.down;
        }
        
        Gizmos.color = isLit ? Color.yellow : Color.gray;
        Vector2 lightDirection = lastFacingDirection;
        
        Vector2 leftBound = RotateVector(lightDirection, -lightAngle / 2f);
        Vector2 rightBound = RotateVector(lightDirection, lightAngle / 2f);
        
        Vector3 origin = transform.position;
        Gizmos.DrawLine(origin, origin + (Vector3)(leftBound * lightRange));
        Gizmos.DrawLine(origin, origin + (Vector3)(rightBound * lightRange));
        
        //Rays debug
        if (isLit)
        {
            float startAngle = -lightAngle / 2f;
            float angleStep = lightAngle / (detectionRayCount - 1);
            
            for (int i = 0; i < detectionRayCount; i++)
            {
                float currentAngle = startAngle + (angleStep * i);
                Vector2 direction = RotateVector(lightDirection, currentAngle);
                
                Gizmos.color = Color.yellow * 0.3f;
                Gizmos.DrawLine(origin, origin + (Vector3)(direction * lightRange));
            }
        }
    }
}
