using UnityEngine;
using UnityEngine.InputSystem;

public class TempPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public InventoryManager inventoryManager;
    
    private Vector2 movement;
    private MutiplayerInput controls; 

    private void Awake()
    {
        controls = new MutiplayerInput();

        
        controls.Gameplay.Move.performed += ctx => movement = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => movement = Vector2.zero;

        // Inventory input
        controls.Gameplay.Inventory.performed += ctx => inventoryManager.OpenCloseInventory();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    private void ToggleInventory()
    {
        if (inventoryManager != null)
        {
            inventoryManager.OpenCloseInventory();
        }
    }
}
