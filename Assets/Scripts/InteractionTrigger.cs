using UnityEngine;
using UnityEngine.Events;

public class InteractionTrigger : MonoBehaviour, IInteractable
{
    public UnityEvent OnInteraction;

    public void Interact()
    {
        OnInteraction?.Invoke();
    }
}
