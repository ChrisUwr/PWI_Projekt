using UnityEngine;
using UnityEngine.Events;

public class ProximityInteraction : MonoBehaviour
{
    [SerializeField] private Collider2D proximityCollider;
    [SerializeField] private string[] allowedTags;

    private GameObject triggeredObject;

    public UnityEvent OnEnterEvent;
    public UnityEvent OnExitEvent;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(Utils.CompareTags(col.gameObject, allowedTags))
        {
            triggeredObject = col.gameObject;
            OnEnterEvent?.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject == triggeredObject)
        {
            triggeredObject = null;
            OnExitEvent?.Invoke();
        }
    }
}
