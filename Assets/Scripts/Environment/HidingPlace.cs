using UnityEngine;

public class HidingPlace : Interactable
{
    bool interactable;
    GameObject player;
    SpriteRenderer playerS_Rend;

    bool isHidden = false;
    public Transform pathingPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerS_Rend = player.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Activate()
    {
        if (isHidden)
        {
            isHidden = false;
            player.GetComponent<PlayerMovement>().SetHidingState(false);
            player.GetComponent<Collider2D>().enabled = true;
            Debug.Log("Player is no longer hiding.");
            playerS_Rend.enabled = true;

            return;
        }
        else
        {
            isHidden = true;
            player.GetComponent<PlayerMovement>().SetHidingState(true);
            player.GetComponent<Collider2D>().enabled = false;
            Debug.Log("Player is hiding.");
            playerS_Rend.enabled = false;
        }

        // Additional logic for hiding can be implemented here
    }

    public Vector3 GetPathingPoint()
    {
        if (pathingPoint != null)
            return pathingPoint.position;
        else
            return transform.position;
    }

    public override void ToggleLock(int i)
    {
        //Nothing
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.CompareTag("Player"))
        //{
        //    player = collision.gameObject;
        //    playerS_Rend = player.GetComponent<SpriteRenderer>();
        //    collision.gameObject.GetComponent<PlayerInteract>().currentInteractable = this;
        //    interactable = true;
        //}
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //if (collision.CompareTag("Player"))
        //{
        //    player = null;
        //    playerS_Rend = null;
        //    collision.gameObject.GetComponent<PlayerInteract>().currentInteractable = null;
        //    interactable = false;
        //}
    }
}
