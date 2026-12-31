using System.Collections;
using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed Stats")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    float moveSpeed;
    Rigidbody2D rb;
    [HideInInspector] public Vector2 movement;
    
    //Speed multiplier (Can be used by miracles/artifacts)
    private float speedMultiplier = 1f;

    [Header("Stamina Stats")]
    [SerializeField] float maxStamina = 5f;
    [SerializeField] float staminaRegenRate = 1f;
    [SerializeField] float currentStamina;
    [SerializeField] Slider staminaBar;
    bool isSprinting = false;

    bool freeze = false;
    public bool hiding = false;
    float freezeDuration;

    SpriteRenderer sRend;
    Color defaultColor;
    Color freezeColor = Color.cyan;

    public bool moving = false;
    public bool safe = false;

    [Header("Animations")]
    [SerializeField] Sprite[] movementSprites;

    [Header("Audio")]
    [SerializeField] private EventReference walkAudio;
    [SerializeField] private EventReference sprintAudio;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStamina = maxStamina;
        moveSpeed = walkSpeed;
        sRend = GetComponent<SpriteRenderer>();
        defaultColor = sRend.color;
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        if(movement.magnitude < 0.1f)
        {
            if(isSprinting)
                SFXManager.Instance.StopSingleSFX(this.name + "Sprint");
            else
                SFXManager.Instance.StopSingleSFX(this.name + "Walk");
        }
    }

    public Vector2 GetMovementVector()
    {
        return movement;
    }

    public float GetSpeed()
    {
        return moveSpeed;
    }

    public void Sprint(InputAction.CallbackContext context)
    {
        if (context.started && currentStamina > 0f)
        {
            moveSpeed = sprintSpeed;
            isSprinting = true;
        }
        else if (context.canceled)
        {
            moveSpeed = walkSpeed;
            isSprinting = false;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (movement == Vector2.left)
        {
            sRend.sprite = movementSprites[1];
        }
        else if (movement == Vector2.right)
        {
            sRend.sprite = movementSprites[2];
        }
        else if (movement == Vector2.up)
        {
            sRend.sprite = movementSprites[3];
        }
        else
        {
            sRend.sprite = movementSprites[0];
        }


        if (movement.magnitude > 0.1f)
        {
            moving = true;
        }
        else
        {
            moving = false;
        }

        if (isSprinting && !freeze && !hiding)
        {
            SFXManager.Instance.PlaySingleSFX(sprintAudio, (this.name + "Sprint"));
            currentStamina -= Time.deltaTime;
            staminaBar.value = currentStamina / maxStamina;
            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isSprinting = false;
                moveSpeed = walkSpeed;
            }
        }
        else
        {
            SFXManager.Instance.PlaySingleSFX(walkAudio, (this.name + "Walk"));
            currentStamina += staminaRegenRate * Time.deltaTime;
            staminaBar.value = currentStamina / maxStamina;
            if (currentStamina >= maxStamina)
            {
                currentStamina = maxStamina;
            }
        }

        if (!freeze && !hiding)
        {
            //Apply speed multiplier (from miracles/buffs)
            float finalSpeed = moveSpeed * speedMultiplier;
            rb.linearVelocity = new Vector2(movement.x * finalSpeed, movement.y * finalSpeed);
        } 
        else
        {
            freezeDuration -= Time.deltaTime;
            if (freezeDuration <= 0f)
            {
                freeze = false;
                sRend.color = defaultColor;
            }
        }
    }

    public void ActivateFreeze(float freezeTime)
    {
        freeze = true;
        sRend.color = freezeColor;
        rb.linearVelocity = Vector2.zero;
        freezeDuration = freezeTime;
    }
    
    //Set speed multiplier
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0.1f, multiplier);
        Debug.Log($"{gameObject.name} speed multiplier set to {speedMultiplier}x");
    }
    
    //Add to speed multiplier
    public void AddSpeedMultiplier(float additionalMultiplier)
    {
        speedMultiplier += additionalMultiplier;
        speedMultiplier = Mathf.Max(0.1f, speedMultiplier);
        Debug.Log($"{gameObject.name} speed multiplier increased by {additionalMultiplier}, now {speedMultiplier}x");
    }
    
    //Reset speed multiplier to default (1x)
    public void ResetSpeedMultiplier()
    {
        speedMultiplier = 1f;
    }
    
    //Get current speed multiplier
    public float GetSpeedMultiplier()
    {
        return speedMultiplier;
    }

    public void SetHidingState(bool isHiding)
    {
        hiding = isHiding;
        if (hiding)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    public void Death()
    {
        rb.linearVelocity = Vector2.zero;
        freeze = true;
        sRend.color = freezeColor;
        freezeDuration = 999f;
        rb.linearVelocity = Vector2.zero;
        //TempWaveHandler w_Handle = GameObject.Find("Wave Manager").GetComponent<TempWaveHandler>();
        HellModeInfo.Instance.CheckGameOver();
    }

    public void Revive()
    {
        freeze = false;
        sRend.color = defaultColor;
        freezeDuration = 0f;
    }
}
