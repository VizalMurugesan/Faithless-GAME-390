using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] Portal targetPortal;
    [SerializeField]Transform targetPosition;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy"))
        {
            collision.transform.position = targetPortal.GetComponent<Portal>().GetTargetPosition();
        }
    }

    public Vector2 GetTargetPosition()
    {
        return targetPosition.transform.position;
    }
}
