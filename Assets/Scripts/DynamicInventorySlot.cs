using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class DynamicInventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Inventory Properties")]
    [SerializeField] private int slotId;
    [SerializeField] private Vector2 dragPositionOffset;
    [SerializeField, ReadOnly] private Vector2 startPosition;
    [SerializeField, ReadOnly] private bool isMouseOver;

    [Header("References")]
    [SerializeField] private Image primaryImage;
    [SerializeField] private Image secondaryImage;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private InventoryUI inventoryUI;

    private RectTransform rectTransform;
    private Transform startParent;
    private Canvas canvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        if(playerInventory == null)
            playerInventory = FindFirstObjectByType<PlayerInventory>();

        if(inventoryUI == null)
            inventoryUI = FindFirstObjectByType<InventoryUI>();
    }

    private void Start()
    {
        startPosition = rectTransform.anchoredPosition;
        startParent = transform.parent;
    }

    public void UpdateSlotItem(Sprite primarySprite, Sprite secondarySprite = null, Color? primarySpriteColor = null)
    {
        if(primaryImage != null)
        {
            primaryImage.enabled = primarySprite != null;
            primaryImage.sprite = primarySprite;

            if(primarySpriteColor.HasValue)
                primaryImage.color = primarySpriteColor.Value;
            else
                primaryImage.color = Color.white;
        }

        if(secondaryImage != null)
        {
            secondaryImage.enabled = secondarySprite != null;
            secondaryImage.sprite = secondarySprite;
        }
    }

    public void OnDropItem(InputAction.CallbackContext ctx)
    {
        if(ctx.performed && isMouseOver)
        {
            playerInventory.DropItem(slotId);
        }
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

    public void OnBeginDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)rectTransform.parent,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );

        dragPositionOffset = rectTransform.anchoredPosition - localPoint;

        // Unparent and set to to top of canvas
        transform.SetParent(startParent.parent);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)rectTransform.parent,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );

        rectTransform.anchoredPosition = localPoint + dragPositionOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(inventoryUI != null)
        {
            int overlapId = inventoryUI.GetOverlappingSlotId(rectTransform);
            if(overlapId >= 0)
            {
                playerInventory.SwapItems(slotId, overlapId);
            }
        }

        // Restore parent
        transform.SetParent(startParent);

        rectTransform.anchoredPosition = startPosition;
    }
}