using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerInventory : MonoBehaviour
{
    public Item[] Inventory;
    public int currentHotbarSlot;

    [SerializeField] private InventoryUI inventoryUI;

    public void OnInventory(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            inventoryUI.ToggleInventory();
        }
    }
}
