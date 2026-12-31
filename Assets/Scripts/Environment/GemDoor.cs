using Unity.VisualScripting;
using UnityEngine;

public class GemDoor : Interactable
{
    public GameObject[] totems;
    int matchNum;
    [SerializeField] Collider2D doorCollider;
    bool open = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        matchNum = totems.Length;
    }

    // Update is called once per frame
    void Update()
    {
        CheckTotems();
    }

    public override void Activate()
    {
        if (open) return;
        int matched = 0;
        foreach (var totem in totems)
        {
            Totem totemScript = totem.GetComponent<Totem>();
            if (totemScript != null)
            {
                if(totemScript.CheckGem())
                {
                    matched++;
                }
            }
        }

        if (matched >= matchNum)
        {
            // Open the door
            Debug.Log("Door opened!");
            doorCollider.enabled = false;
            foreach(var totem in totems)
            {
                Totem totemScript = totem.GetComponent<Totem>();
                if (totemScript != null)
                {
                    totemScript.interactable = false;
                }
            }
        }
        else
        {
            Debug.Log("Not all totems matched.");
        }
    }

    void CheckTotems()
    {
        int matched = 0;

        foreach (var totem in totems)
        {
            Totem totemScript = totem.GetComponent<Totem>();
            if (totemScript != null)
            {
                if (totemScript.CheckGem())
                {
                    matched++;
                }
                else
                {
                    break;
                }
            }
        }

        if (matched >= matchNum)
        {
            // Open the door
            Debug.Log("Door opened!");
            foreach (var totem in totems)
            {
                Totem totemScript = totem.GetComponent<Totem>();
                if (totemScript != null)
                {
                    totemScript.interactable = false;
                }
            }
            this.gameObject.SetActive(false);
        }
    }

    public override void ToggleLock(int i)
    {
        throw new System.NotImplementedException(); 
    }

   
}
