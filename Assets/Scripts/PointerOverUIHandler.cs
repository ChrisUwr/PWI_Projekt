using UnityEngine;
using UnityEngine.EventSystems;

public class PointerOverUIHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField, ReadOnly] private bool _isMouseOver;

    public bool isMouseOver { private set => _isMouseOver = value; get => _isMouseOver; }

    private void Awake()
    {
        if(playerInventory == null)
            playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMouseOver = true;

        if(playerInventory != null)
            playerInventory.isMouseOverInventory = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMouseOver = false;

        if(playerInventory != null)
            playerInventory.isMouseOverInventory = false;
    }
}
