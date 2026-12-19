using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemRenderer : MonoBehaviour, IInteractable
{
   public Item item;

    private SpriteRenderer sr;

    private PlayerInventory playerInventory;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }
    private void Start()
    {
        sr.sprite = item.Icon;
    }

    public void Interact()
    {
        if(playerInventory != null && !playerInventory.isFull && playerInventory.TryAddItem(item))
        {
            Destroy(gameObject);
        }
    }
}
