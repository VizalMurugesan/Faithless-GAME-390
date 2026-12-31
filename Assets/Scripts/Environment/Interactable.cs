using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public abstract void Activate();
    public abstract void ToggleLock(int i);
}
