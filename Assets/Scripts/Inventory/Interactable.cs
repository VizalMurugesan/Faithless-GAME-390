using UnityEngine;

//Base interface for all interactable objects
public interface IInteractable
{
    void Interact(GameObject player);
    bool CanInteract();
    string GetInteractionPrompt();
}

