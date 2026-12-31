using UnityEngine;
using UnityEngine.Events;

public class CrateButtonEvent : MonoBehaviour
{
    public UnityEvent[] onItemPlaced;
    SpriteRenderer sr;
    [SerializeField] Sprite activeSprite;
    [SerializeField] Sprite inactiveSprite;
    bool active;
    [SerializeField] LayerMask interactable;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Crate") && !active)
        {
            sr.sprite = activeSprite;
            onItemPlaced[0].Invoke();
            Debug.Log("Crate placed on button.");
            active = true;
        }        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Crate") && active)
        {
            sr.sprite = inactiveSprite;
            onItemPlaced[1].Invoke();
            Debug.Log("Crate placed on button.");
            active = false;
        }
         
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, transform.localScale.x / 2);
    }
}
