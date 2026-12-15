using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerInventory : MonoBehaviour
{
    public Item[] Inventory;
    public int currentHotbarSlot;

    [SerializeField] private InventoryUI inventoryUI;
    private void Start(){
        inventoryUI.UpdateInventory(Inventory);
    }
    public void OnInventory(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            inventoryUI.ToggleInventory();
        }
    }
    public bool AddItem(Item item){
        for(int i = 0; i < Inventory.Length; i++){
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
