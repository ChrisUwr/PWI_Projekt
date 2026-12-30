using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(PlayerAttack))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory Properties")]
    [SerializeField] private float dropRange;
    // Inventory: slots 0-15
    // Crafting: slots 16-18
    public Item[] Inventory;
    [ReadOnly] public int currentHotbarSlot;
    [ReadOnly] public bool isMouseOverInventory;

    public bool isFull { get {
            for(int i = 0; i < Inventory.Length; i++)
                if(Inventory[i] == null)
                    return false;
            return true;
        }
    }

    [Header("References")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private InventoryUI inventoryUI;
    
    private PlayerAttack playerAttack;
    private PlayerMovement playerMovement;

    private const float DROP_BEHIND_PLAYER = -1f;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        inventoryUI.UpdateInventory(Inventory);
        playerAttack.SetEquippedItem(Inventory[currentHotbarSlot]);
    }

    public void OnSetHotbar(InputAction.CallbackContext ctx, int i)
    {
        if(!ctx.performed)
            return;

        if(i < 0 || i > 3)
        {
            Debug.LogError("Incorrect hotbar index.");
            return;
        }

        currentHotbarSlot = i;
        playerAttack.SetEquippedItem(Inventory[i]);
        inventoryUI.UpdateHotbarSlot(i);
    }

    public void OnSetHotbar0(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 0);
    public void OnSetHotbar1(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 1);
    public void OnSetHotbar2(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 2);
    public void OnSetHotbar3(InputAction.CallbackContext ctx) => OnSetHotbar(ctx, 3);

    public void OnInventory(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            inventoryUI.ToggleInventory();
        }
    }

    public Item[] GetCraftingItems()
    {
        return new Item[3] { Inventory[16], Inventory[17], Inventory[18] };
    }

    public void CraftItem(Item craftedItem)
    {
        Inventory[16] = null;
        Inventory[17] = craftedItem;
        Inventory[18] = null;
        inventoryUI.UpdateInventory(Inventory);
    }

    public void DropAllCraftingItems()
    {
        DropItem(16, DROP_BEHIND_PLAYER);
        DropItem(17, DROP_BEHIND_PLAYER);
        DropItem(18, DROP_BEHIND_PLAYER);
    }

    public void DiscardCurrentItem()
    {
        if(Inventory != null)
        {
            Inventory[currentHotbarSlot] = null;
            playerAttack.SetEquippedItem(Inventory[currentHotbarSlot]);
            inventoryUI.UpdateInventory(Inventory);
        }
    }

    public void DropItem(int id, float dropDirectionMultiplier = 1f)
    {
        if(Inventory[id] == null)
            return;

        if(itemPrefab == null)
        {
            Debug.LogError("No item prefab attached.");
            return;
        }

        Vector2 dropVector = (Vector2)transform.position + playerMovement.FacingDirection * dropRange * dropDirectionMultiplier;
        GameObject droppedItem = Instantiate(itemPrefab, dropVector, Quaternion.identity);
        ItemRenderer renderer = droppedItem.GetComponent<ItemRenderer>();

        if(renderer == null)
        {
            Debug.LogError("No ItemRenderer attached.");
            return;
        }

        renderer.SetRenderedItem(Inventory[id]);

        Inventory[id] = null;
        playerAttack.SetEquippedItem(Inventory[currentHotbarSlot]);
        inventoryUI.UpdateInventory(Inventory);
    }

    public void CombineItems(int id1, int id2, Item newItem)
    {
        Inventory[id1] = null;
        Inventory[id2] = newItem;
        playerAttack.SetEquippedItem(Inventory[currentHotbarSlot]);
        inventoryUI.UpdateInventory(Inventory);
    }

    public void SwapItems(int id1, int id2)
    {
        Item temp = Inventory[id1];
        Inventory[id1] = Inventory[id2];
        Inventory[id2] = temp;
        playerAttack.SetEquippedItem(Inventory[currentHotbarSlot]);
        inventoryUI.UpdateInventory(Inventory);
    }

    public bool TryAddItem(Item item)
    {
        for(int i = 0; i < Inventory.Length; i++)
        {
            if(Inventory[i] == null)
            {
                Inventory[i] = item;
                inventoryUI.UpdateInventory(Inventory);
                return true;
            }
        }
        return false;
    }
}
