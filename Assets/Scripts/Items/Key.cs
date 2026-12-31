using FMODUnity;
using UnityEngine;

public class Key : MonoBehaviour
{
    public int amount;
    [SerializeField] private EventReference pickupSound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            InteractionManager interact = collision.GetComponentInChildren<InteractionManager>();
            interact.AddKeys(amount);
            SFXManager.Instance.PlaySFX(pickupSound);
            Destroy(this.gameObject);
        }
    }
}

