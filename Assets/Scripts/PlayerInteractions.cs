using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
   private void OnTriggerEnter2D(Collider2D col){
    if(TryGetComponent<IInteractable>(out IInteractable interactable)){
        interactable.Interact();

    }
   }
}
