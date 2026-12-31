using FMODUnity;
using UnityEngine;

public class MovableCrate : Interactable
{
    [SerializeField] EventReference moveSound;
    bool movable;
    Vector2 moveDir;
    float moveSpeed;
    PlayerMovement p_Mov;
    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        p_Mov = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

        if (movable)
        {
            SFXManager.Instance.PlaySingleSFX(moveSound, this.name + "Moving");
        }
        //if (movable)
        //{
        //    moveDir = p_Mov.GetMovementVector();
        //    moveSpeed = p_Mov.GetSpeed();
        //    rb.linearVelocity = moveDir * moveSpeed;
        //}
        //else
        //{
        //    rb.linearVelocity = Vector2.zero;
        //    moveSpeed = 0f;
        //}
    }

    public override void Activate()
    {
        movable = !movable;
        Debug.Log("Crate movable state toggled. Movable: " + movable);
    }

    public void ToggleParent(GameObject obj)
    {
        if (movable)
        {
            transform.SetParent(obj.transform);
        }
        else
        {
            transform.SetParent(null);
        }
    }

    public override void ToggleLock(int i)
    {
        // Crates cannot be locked or unlocked, so this can be left empty or provide feedback
        Debug.Log("Crates cannot be locked or unlocked.");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.CompareTag("Player"))
        //{
        //    if(collision.gameObject.GetComponent<PlayerInteract>().currentInteractable == null)
        //        collision.gameObject.GetComponent<PlayerInteract>().currentInteractable = this;
        //}
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //if (collision.CompareTag("Player"))
        //{
        //    PlayerInteract p_Interact = collision.gameObject.GetComponent<PlayerInteract>();
        //    movable = false;
        //    if (p_Interact.currentInteractable == this)
        //    {
        //        p_Interact.currentInteractable = null;
        //    }
        //}
    }
}
