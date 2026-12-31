using UnityEngine;
using TMPro;
using System;

public class Door : Interactable
{
    // Static event fired when any door is opened, passes the player who opened it
    public static event Action<GameObject> OnDoorOpened;
    
    [SerializeField] int doorID;
    [SerializeField] Collider2D doorCollider;
    [SerializeField] int keysRequiredToUnlock = 10;
    [SerializeField] TMP_Text doorKeyText;
    [SerializeField] GameObject keyImage;

    //[SerializeField]bool interactable;
    public bool locked = true;
    //public bool startLocked;
    public bool isOpen = false;
    
    public int GetDoorID()
    {
        return doorID;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorKeyText.text = keysRequiredToUnlock.ToString();
        doorKeyText.enabled = false;
        keyImage.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReduceRequiredKeys(GameObject player = null)
    {
        if (keysRequiredToUnlock > 1)
        {
            keysRequiredToUnlock--;
            doorKeyText.text = keysRequiredToUnlock.ToString();
            Debug.Log("Door " + doorID + " requires " + keysRequiredToUnlock + " more keys to unlock.");
        }
        else
        {
            keysRequiredToUnlock = 0;
            this.gameObject.SetActive(false);
            Debug.Log("Door " + doorID + " is now unlocked!");
            
            // Fire the door opened event
            if (player != null)
            {
                OnDoorOpened?.Invoke(player);
            }
        }
    }

    //Toggle door open/close state
    public override void Activate()
    {
        if (isOpen)
        {
            isOpen = false;
            doorCollider.enabled = true;
        }
        else
        {
            if(!locked)
            {
                isOpen = true;
                doorCollider.enabled = false;
            }
        }
        Debug.Log("Door " + doorID + " activated. Open State: " + isOpen);
    }

    //Toggle lock state of the door if the correct keyID is provided
    public override void ToggleLock(int keyID)
    {
        
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            doorKeyText.enabled = true;
            keyImage.SetActive(true);
        }

        //if (collision.CompareTag("Player"))
        //{
        //    collision.gameObject.GetComponent<PlayerInteract>().currentInteractable = this;
        //    Debug.Log("Player in range of door " + doorID);
        //}
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            doorKeyText.enabled = false;
            keyImage.SetActive(false);
        }
        //if (collision.CompareTag("Player"))
        //{
        //    collision.gameObject.GetComponent<PlayerInteract>().currentInteractable = null;
        //    Debug.Log("Player out of range of door " + doorID);
        //}

        if (collision.CompareTag("Demon"))
        {
            DemonInteract();
        }
    }

    public void DemonInteract()
    {
        if (isOpen)
        {          
            isOpen = false;
            doorCollider.enabled = true;
        }
        else
        {
            locked = false;
            isOpen = true;
            doorCollider.enabled = false;
        }
        Debug.Log("Demon interacted with door " + doorID + ". Open State: " + isOpen);
    }

    public void DemonBreakdown()
    {
        Destroy(this.gameObject);
    }
    
    //Save system methods
    public void RestoreState(bool wasOpen, bool wasLocked)
    {
        isOpen = wasOpen;
        locked = wasLocked;
        
        if (doorCollider != null)
        {
            doorCollider.enabled = !isOpen;
        }
        
        Debug.Log($"[Door {doorID}] Restored state: isOpen={wasOpen}, locked={wasLocked}");
    }
}
