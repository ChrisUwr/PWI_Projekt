using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemRenderer : MonoBehaviour, IInteractable
{
    [SerializeField] private Item displayedItem;
    [SerializeField] private SpriteRenderer secondarySr;

    private SpriteRenderer sr;

    private PlayerInventory playerInventory;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if(secondarySr == null && transform.childCount > 0)
            secondarySr = transform.GetChild(0).GetComponent<SpriteRenderer>();

        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    private void Start()
    {
        SetRenderedItem(displayedItem);
    }

    public void SetRenderedItem(Item item)
    {
        displayedItem = item;

        sr.sprite = item.Icon;
        if(item is Potion potion)
        {
            sr.color = potion.Color;
            if(secondarySr != null)
                secondarySr.sprite = potion.SecondaryIcon;
        }
    }

    public void Interact()
    {
        if(playerInventory != null && !playerInventory.isFull && playerInventory.TryAddItem(displayedItem))
        {
            Destroy(gameObject);
        }
    }
}
